using System;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(NimrodsQoLMod.NimrodsQoLMain), "NIMRODS QoL Mod", "1.1.0", "L05T50UL95")]
[assembly: MelonGame("Fiveamp", "NIMRODS")]

namespace NimrodsQoLMod
{
    public class NimrodsQoLMain : MelonMod
    {
        public static MelonPreferences_Category _cfg;
        public static MelonPreferences_Entry<int> AirdropCapacity;

        public override void OnInitializeMelon()
        {
            _cfg = MelonPreferences.CreateCategory("NimrodsQoLMod");

            AirdropCapacity = _cfg.CreateEntry(
                "AirdropCapacity", -1,
                description: "Overrides airdrop pod capacity. -1 = keep vanilla capacity untouched (default).");

            GameManager.WhenGameStart += new Action(() =>
            {
                MelonLogger.Msg("[CollectionRangeBoost] WhenGameStart fired!");
            });

            MelonLogger.Msg("NIMRODS QoL Mod loaded!");
        }
    }

    // ── Global Reroll ✅ ───────────────────────────────────────────────
    [HarmonyPatch(typeof(UIGunUpgradeScreen), "WhenGlobalReroll")]
    public static class GlobalRerollPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(UIGunUpgradeScreen __instance)
        {
            try
            {
                if (__instance != null)
                    __instance._Setup(__instance._playerModel, __instance._upgradeOption, true, false);
            }
            catch (Exception ex) { MelonLogger.Error("GlobalReroll: " + ex.Message); }
            return false;
        }
    }

    // ── Gambler Reroll ✅ ──────────────────────────────────────────────
    [HarmonyPatch(typeof(UIGunUpgradeScreen), "WhenGamblerReroll")]
    public static class GamblerRerollPatch
    {
        private static int _saved = -1;

        [HarmonyPrefix]
        public static bool Prefix(UIGunUpgradeScreen __instance)
        {
            try { _saved = __instance.gamblerRerollsAvailable; }
            catch (Exception ex) { MelonLogger.Error("GamblerPrefix: " + ex.Message); }
            return true;
        }

        [HarmonyPostfix]
        public static void Postfix(UIGunUpgradeScreen __instance)
        {
            try { if (_saved >= 0) __instance.gamblerRerollsAvailable = _saved; }
            catch (Exception ex) { MelonLogger.Error("GamblerPostfix: " + ex.Message); }
        }
    }

    // ── Airdrop Capacity (configurable, vanilla by default) ──────────
    // Postfix on SetupAirdrop, NOT a Prefix on RollForUpgrades -- that was
    // the original fatal CLR crash fix and must stay this way. -1 (default)
    // means the field is never touched at all; vanilla stays exactly vanilla
    // with zero config set.
    [HarmonyPatch(typeof(UIGunUpgradeScreen), "SetupAirdrop")]
    public static class CapacityPatch
    {
        [HarmonyPostfix]
        public static void Postfix(AirdropTypeEntity airdropType)
        {
            try
            {
                if (airdropType == null) return;

                int configured = NimrodsQoLMain.AirdropCapacity.Value;
                if (configured < 0)
                {
                    // Vanilla -- do not touch baseCapacity at all.
                    return;
                }

                MelonLogger.Msg($"[NimrodsQoLMod] Vanilla airdrop baseCapacity was: {airdropType.baseCapacity}, overriding to {configured}");
                airdropType.baseCapacity = configured;
            }
            catch (Exception ex) { MelonLogger.Error("Capacity: " + ex.Message); }
        }
    }
}