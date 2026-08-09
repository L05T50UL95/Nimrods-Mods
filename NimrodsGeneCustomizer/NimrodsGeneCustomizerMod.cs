// NimrodsGeneCustomizerMod.cs
//
// Full rewrite: ONE unified, player-configurable system covering all 21 base genes in NIMRODS
// (Beta 0.11.24).
//
// Every gene gets five tunable fields: Name, TargetStat, LogicType, Strength, Shape.
// All five default to "leave exactly vanilla" (blank string / -1 float), EXCEPT two genes that
// carry non-blank defaults baked into the GeneDescriptor table below:
//   - Magnetism (CollectionRange): default Shape = Triangle, default Strength = 0.5
//   - Fortitude (HP): default LogicType = Percentage
//
// Every field is still fully overridable through the config file.

using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(NimrodsGeneCustomizer.NimrodsGeneCustomizerMod), "NimrodsGeneCustomizer", "0.2", "L05T50UL95")]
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

    internal class GeneDescriptor
    {
        public string IndexFieldName;
        public string VanillaDisplayName;
        public string InferredVanillaStat;
        public string InferredLogicType;

        public string DefaultName = "";
        public string DefaultTargetStat = "";
        public string DefaultLogicType = "";
        public float DefaultStrength = -1f;
        public string DefaultShape = "";
    }

    internal static class GeneConfig
    {
        public static MelonPreferences_Category Category;

        internal struct GeneEntrySet
        {
            public MelonPreferences_Entry<string> Name;
            public MelonPreferences_Entry<string> TargetStat;
            public MelonPreferences_Entry<string> LogicType;
            public MelonPreferences_Entry<float> Strength;
            public MelonPreferences_Entry<string> Shape;
        }

        public static Dictionary<string, GeneEntrySet> Entries = new Dictionary<string, GeneEntrySet>();

        public static readonly List<GeneDescriptor> Genes = new List<GeneDescriptor>
        {
            new GeneDescriptor { IndexFieldName = "GeneEntity_AbilityChargeGain_INDEX",      VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "Ability_ChargeGain",       InferredLogicType = "Flat" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_AbilityDamage_INDEX",          VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "AbilityDamage",            InferredLogicType = "Flat" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_Accuracy_INDEX",               VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "GunInaccuracy",            InferredLogicType = "Flat" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_AirdropCapacity_INDEX",        VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "Upgrade_CapacityBoost",    InferredLogicType = "Flat" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_AreaofEffectSize_INDEX",       VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "EffectSizeStat",           InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_Armor_INDEX",                  VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "ArmorStat",                InferredLogicType = "Flat" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_AttackSpeed_INDEX",            VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "GunFireRatePerSecond",     InferredLogicType = "Percentage" },

            new GeneDescriptor
            {
                IndexFieldName = "GeneEntity_CollectionRange_INDEX",
                VanillaDisplayName = "Magnetism Gene (CONFIRMED)",
                InferredVanillaStat = "CollectionRange",
                InferredLogicType = "Percentage",
                DefaultShape = "Triangle",
                DefaultStrength = 0.5f,
            },

            new GeneDescriptor { IndexFieldName = "GeneEntity_CritDamage_INDEX",             VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "CritMultiplier",           InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_CritRate_INDEX",               VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "CritChance",               InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_DodgeSkill_INDEX",             VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "DodgeSkill",               InferredLogicType = "Percentage" },

            new GeneDescriptor
            {
                IndexFieldName = "GeneEntity_HP_INDEX",
                VanillaDisplayName = "Fortitude Gene (CONFIRMED)",
                InferredVanillaStat = "HealthMaxStat",
                InferredLogicType = "Flat",
                DefaultLogicType = "Percentage",
            },

            new GeneDescriptor { IndexFieldName = "GeneEntity_HPRegen_INDEX",                VanillaDisplayName = "Mending Gene (CONFIRMED)", InferredVanillaStat = "HealthRegenRatePerSecond", InferredLogicType = "Flat" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_MoveSpeed_INDEX",              VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "CharacterMovementSpeed",   InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_ProjectileDamage_INDEX",       VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "ProjectileDamage",         InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_ProjectileVelocity_INDEX",     VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "ProjectileVelocity",       InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_ReloadSpeed_INDEX",            VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "GunReloadRate",            InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_ResourceCollectionRate_INDEX", VanillaDisplayName = "Greed Gene (CONFIRMED)", InferredVanillaStat = "ResourceGained",         InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_ResourceDropChance_INDEX",     VanillaDisplayName = "Prospector Gene (CONFIRMED)", InferredVanillaStat = "ResourceDropChance", InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_StatusEffectDuration_INDEX",   VanillaDisplayName = "Affliction Gene (CONFIRMED)", InferredVanillaStat = "StatusEffectDurationSeconds", InferredLogicType = "Percentage" },
            new GeneDescriptor { IndexFieldName = "GeneEntity_VisionRange_INDEX",            VanillaDisplayName = "(unconfirmed name)", InferredVanillaStat = "VisionRange",              InferredLogicType = "Percentage" },
        };

        public static void Initialize()
        {
            Category = MelonPreferences.CreateCategory("NimrodsGeneCustomizer");

            foreach (var gene in Genes)
            {
                string key = gene.IndexFieldName;

                var entrySet = new GeneEntrySet
                {
                    Name = Category.CreateEntry(
                        key + "_Name", gene.DefaultName,
                        description: $"Rename this gene. Blank = keep vanilla name. Vanilla: {gene.VanillaDisplayName}"),

                    TargetStat = Category.CreateEntry(
                        key + "_TargetStat", gene.DefaultTargetStat,
                        description: $"Repoint this gene to a different stat by name. Blank = keep vanilla stat (likely {gene.InferredVanillaStat}, unconfirmed). See README for the full valid name list."),

                    LogicType = Category.CreateEntry(
                        key + "_LogicType", gene.DefaultLogicType,
                        description: "Force Flat / Percentage / Multiplier. Blank = keep vanilla (or this mod's default, if one is set below)."),

                    Strength = Category.CreateEntry(
                        key + "_Strength", gene.DefaultStrength,
                        description: "Overrides maxStrengthValue. -1 = keep vanilla (or this mod's default, if one is set below)."),

                    Shape = Category.CreateEntry(
                        key + "_Shape", gene.DefaultShape,
                        description: "Force Square / Circle / Triangle. Blank = keep vanilla shape (or this mod's default, if one is set below)."),
                };

                Entries[key] = entrySet;
            }
        }
    }

    internal static class StatEntityLookup
    {
        private static Dictionary<string, StatEntity> _lookup;

        public static Dictionary<string, StatEntity> All
        {
            get
            {
                if (_lookup == null)
                {
                    _lookup = new Dictionary<string, StatEntity>(StringComparer.OrdinalIgnoreCase);
                    foreach (var prop in typeof(StatEntity).GetProperties(BindingFlags.Public | BindingFlags.Static))
                    {
                        if (prop.PropertyType == typeof(StatEntity))
                        {
                            var value = prop.GetValue(null) as StatEntity;
                            if (value != null)
                                _lookup[prop.Name] = value;
                        }
                    }
                }
                return _lookup;
            }
        }

        public static StatEntity Resolve(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            return All.TryGetValue(name.Trim(), out var stat) ? stat : null;
        }
    }

    internal static class GeneShapeEntityLookup
    {
        private static Dictionary<string, GeneShapeEntity> _lookup;

        public static Dictionary<string, GeneShapeEntity> All
        {
            get
            {
                if (_lookup == null)
                {
                    _lookup = new Dictionary<string, GeneShapeEntity>(StringComparer.OrdinalIgnoreCase);
                    foreach (var prop in typeof(GeneShapeEntity).GetProperties(BindingFlags.Public | BindingFlags.Static))
                    {
                        if (prop.PropertyType == typeof(GeneShapeEntity))
                        {
                            var value = prop.GetValue(null) as GeneShapeEntity;
                            if (value != null)
                            {
                                _lookup[prop.Name] = value;

                                if (prop.Name.IndexOf("Square", StringComparison.OrdinalIgnoreCase) >= 0)
                                    _lookup["Square"] = value;
                                if (prop.Name.IndexOf("Circular", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    prop.Name.IndexOf("Circle", StringComparison.OrdinalIgnoreCase) >= 0)
                                    _lookup["Circle"] = value;
                                if (prop.Name.IndexOf("Triangle", StringComparison.OrdinalIgnoreCase) >= 0)
                                    _lookup["Triangle"] = value;
                            }
                        }
                    }
                }
                return _lookup;
            }
        }

        public static GeneShapeEntity Resolve(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            return All.TryGetValue(name.Trim(), out var shape) ? shape : null;
        }
    }

    internal static class GeneOverrideState
    {
        public static Dictionary<int, string> NameOverrides = new Dictionary<int, string>();
        public static HashSet<int> CustomizedIndices = new HashSet<int>();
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