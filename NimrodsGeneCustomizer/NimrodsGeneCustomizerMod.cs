// NimrodsGeneCustomizerMod.cs
//
// MelonLoader entrypoint + Harmony patch layer for NimrodsGeneCustomizer
// (Beta 0.11.24). All player-facing config (the 21-gene table, defaults,
// MelonPreferences entries) lives in GeneConfig.cs -- this file only wires
// that config into the game at runtime.
//
// OnLateInitializeMelon does a mandatory warm-up pass (StatEntityLookup.All,
// GeneShapeEntityLookup.All, gene index resolution) BEFORE PatchAll() runs.
// This is required: first-touch IL2Cpp interop calls made from inside a
// Harmony-hooked method throw a fatal CLR error (0x80131506). Pre-resolving
// everything here avoids ever hitting that code path from inside a patch.

using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(NimrodsGeneCustomizer.NimrodsGeneCustomizerMod), "NimrodsGeneCustomizer", "0.2.1", "L05T50UL95")]
[assembly: MelonGame("Fiveamp", "NIMRODS")]
namespace NimrodsGeneCustomizer
{
    public class NimrodsGeneCustomizerMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            GeneConfig.Initialize();
            MelonLogger.Msg("[NimrodsGeneCustomizer] Gene config initialized (21 genes, all player-tunable).");
        }

        public override void OnLateInitializeMelon()
        {
            MelonLogger.Msg("[NimrodsGeneCustomizer] Warming up stat/shape/index lookups...");
            try
            {
                var _ = StatEntityLookup.All;
                var __ = GeneShapeEntityLookup.All;

                foreach (var gene in GeneConfig.Genes)
                {
                    var indexProp = typeof(GeneEntity).GetProperty(gene.IndexFieldName, BindingFlags.Public | BindingFlags.Static);
                    if (indexProp != null)
                        GeneConfig_ApplyPatch.ResolvedIndices[gene.IndexFieldName] = (int)indexProp.GetValue(null);
                }

                MelonLogger.Msg($"[NimrodsGeneCustomizer] Warm-up complete: {StatEntityLookup.All.Count} stats, {GeneShapeEntityLookup.All.Count} shapes, {GeneConfig_ApplyPatch.ResolvedIndices.Count} gene indices resolved.");
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[NimrodsGeneCustomizer] Lookup warm-up FAILED: " + ex);
            }

            MelonLogger.Msg("[NimrodsGeneCustomizer] OnLateInitializeMelon fired, attempting Harmony patches...");
            try
            {
                HarmonyInstance.PatchAll();
                MelonLogger.Msg("[NimrodsGeneCustomizer] Harmony patches applied successfully.");
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[NimrodsGeneCustomizer] Harmony patch FAILED: " + ex);
            }
        }
    }

    [HarmonyPatch(typeof(GeneManager), "Initialize")]
    internal static class GeneConfig_ApplyPatch
    {
        public static Dictionary<string, int> ResolvedIndices = new Dictionary<string, int>();

        static void Postfix()
        {
            int customizedCount = 0;

            foreach (var gene in GeneConfig.Genes)
            {
                if (!ResolvedIndices.TryGetValue(gene.IndexFieldName, out int arrayIndex))
                {
                    MelonLogger.Warning($"[GeneConfig] No cached index for '{gene.IndexFieldName}' — skipping.");
                    continue;
                }

                var geneEntity = GeneEntity.GetGeneEntity(arrayIndex);
                if (geneEntity == null)
                {
                    MelonLogger.Warning($"[GeneConfig] GetGeneEntity({arrayIndex}) returned null for '{gene.IndexFieldName}' — skipping.");
                    continue;
                }

                var entries = GeneConfig.Entries[gene.IndexFieldName];
                bool customized = false;

                if (!string.IsNullOrWhiteSpace(entries.Shape.Value))
                {
                    var resolvedShape = GeneShapeEntityLookup.Resolve(entries.Shape.Value);
                    if (resolvedShape != null)
                    {
                        geneEntity.geneShapeEntity = resolvedShape;
                        customized = true;
                    }
                    else
                    {
                        MelonLogger.Warning($"[GeneConfig] '{entries.Shape.Value}' is not a recognized shape for {gene.IndexFieldName}. Try Square, Circle, or Triangle.");
                    }
                }

                if (!string.IsNullOrWhiteSpace(entries.Name.Value))
                {
                    GeneOverrideState.NameOverrides[arrayIndex] = entries.Name.Value;
                    customized = true;
                }

                if (!string.IsNullOrWhiteSpace(entries.TargetStat.Value))
                {
                    var resolvedStat = StatEntityLookup.Resolve(entries.TargetStat.Value);
                    if (resolvedStat != null)
                    {
                        geneEntity.statEntity = resolvedStat;
                        customized = true;
                    }
                    else
                    {
                        MelonLogger.Warning($"[GeneConfig] '{entries.TargetStat.Value}' is not a recognized stat name for {gene.IndexFieldName}. See README for valid names.");
                    }
                }

                if (!string.IsNullOrWhiteSpace(entries.LogicType.Value))
                {
                    if (Enum.TryParse<StatLogicType>(entries.LogicType.Value, true, out var parsedLogic))
                    {
                        geneEntity.statLogicType = parsedLogic;
                        customized = true;
                    }
                    else
                    {
                        MelonLogger.Warning($"[GeneConfig] '{entries.LogicType.Value}' is not a recognized StatLogicType for {gene.IndexFieldName}. Try Flat or Percentage; see README.");
                    }
                }

                if (entries.Strength.Value >= 0f)
                {
                    geneEntity.maxStrengthValue = entries.Strength.Value;
                    customized = true;
                }

                if (customized)
                {
                    GeneOverrideState.CustomizedIndices.Add(arrayIndex);
                    customizedCount++;
                    MelonLogger.Msg($"[GeneConfig] Applied config to {gene.IndexFieldName} (arrayIndex {arrayIndex}).");
                }
            }

            MelonLogger.Msg($"[GeneConfig] {customizedCount} of {GeneConfig.Genes.Count} genes customized this session.");
        }
    }

    [HarmonyPatch(typeof(FEntity), "get_NameLocalized")]
    internal static class GeneConfig_NamePatch
    {
        static void Postfix(FEntity __instance, ref string __result)
        {
            if (__instance is GeneEntity ge &&
                GeneOverrideState.NameOverrides.TryGetValue(ge.arrayIndex, out var overrideName))
            {
                __result = overrideName;
            }
        }
    }

    [HarmonyPatch(typeof(GeneModel), nameof(GeneModel.GetDescription))]
    internal static class GeneConfig_DescriptionPatch
    {
        static void Postfix(GeneModel __instance, ref string __result)
        {
            var ge = __instance._geneEntity;
            if (ge == null || !GeneOverrideState.CustomizedIndices.Contains(ge.arrayIndex))
                return;

            if (ge.statEntity == null) return;

            var modifier = __instance.GetGeneStatModifier();
            float effectiveValue = modifier != null ? modifier.GetValueForLogicType() : ge.maxStrengthValue;

            string valueString = ge.statEntity.GetStatValueStringForLogicType(ge.statLogicType, effectiveValue);
            __result = $"Increases {ge.statEntity.NamePluralLocalized} by {valueString}";
        }
    }
}