using System;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(NimrodsQoLMod.NimrodsQoLMain), "NIMRODS QoL Mod", "1.0.0", "L05T50UL95")]
[assembly: MelonGame("Fiveamp", "NIMRODS")]

namespace NimrodsQoLMod
{
    public class NimrodsQoLMain : MelonMod
    {
        public static MelonPreferences_Category _cfg;

        public override void OnInitializeMelon()
        {
            _cfg = MelonPreferences.CreateCategory("NimrodsQoLMod");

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

    // ── Airdrop Capacity 8 ✅ ──────────────────────────────────────────
    [HarmonyPatch(typeof(UIGunUpgradeScreen), "SetupAirdrop")]
    public static class CapacityPatch
    {
        [HarmonyPostfix]
        public static void Postfix(AirdropTypeEntity airdropType)
        {
            try
            {
                if (airdropType != null)
                {
                    MelonLogger.Msg($"[NimrodsQoLMod] Vanilla airdrop baseCapacity was: {airdropType.baseCapacity}");
                    airdropType.baseCapacity = 3;
                }
            }
            catch (Exception ex) { MelonLogger.Error("Capacity: " + ex.Message); }
        }
    }
}