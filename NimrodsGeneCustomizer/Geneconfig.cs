// GeneConfig.cs
//
// Config-driven data layer for NimrodsGeneCustomizer (Beta 0.11.24).
// Mirrors TuningConfig's design: one static table of descriptors, one
// MelonPreferences category, one Initialize() that seeds entries and reads
// back whatever's on disk. Every gene gets five tunable fields: Name,
// TargetStat, LogicType, Strength, Shape.
//
// All five fields default to "leave exactly vanilla" (blank string / -1
// float) for every gene -- no mod-forced defaults remain as of 2026-08-09.
// (Magnetism and Fortitude previously carried non-blank baked defaults --
// Triangle shape and forced Percentage LogicType, respectively -- removed
// after confirming they weren't wanted as permanent behavior.)
//
// CONFIRMED VANILLA VALUES (captured live via GeneVanillaDiagnostics, reading
// GeneEntity fields directly BEFORE any patch runs -- these are the real raw
// maxStrengthValue numbers, not tooltip-derived guesses).
//
// IMPORTANT: raw maxStrengthValue != what the Level 12 tooltip displays.
// The game applies a leveling curve; at Level 12 (max quality), the
// displayed/effective value is raw maxStrengthValue x 0.78 (Flat and
// Percentage logic types both follow this -- Percentage additionally x100
// for the % symbol). E.g. Fortitude: raw 50 -> displays "Increases Max
// Health by 39". Multiplier-type genes (Steadyhand) do NOT follow this
// curve. Comments below give the raw value; see the companion Excel sheet
// for both raw and effective numbers side by side.
//
// Also confirmed: whether a stat displays with a "%" suffix is NOT purely
// determined by the gene's LogicType. CritChance/CritMultiplier are
// percentage-natured stats that show "%" even under Flat logic (see
// Morksman below); HealthMaxStat/ArmorStat/DodgeSkill do not, unless the
// gene's LogicType is explicitly forced to Percentage.
//
// Every field remains fully overridable through the config file regardless
// of the defaults or reference comments below.

using System;
using System.Collections.Generic;
using System.Reflection;
using Il2Cpp;
using MelonLoader;

namespace NimrodsGeneCustomizer
{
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
            // CONFIRMED (raw dump): raw maxStrengthValue 0.5 -> effective 39% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_AbilityChargeGain_INDEX",      VanillaDisplayName = "Stimulant Gene",  InferredVanillaStat = "Ability_ChargeGain",       InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.25 -> effective 19.5% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_AbilityDamage_INDEX",          VanillaDisplayName = "Volatility Gene", InferredVanillaStat = "AbilityDamage",            InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.75, Multiplier (does not follow the x0.78 curve; displays as x0.3 bullet spread reduction)
            new GeneDescriptor { IndexFieldName = "GeneEntity_Accuracy_INDEX",               VanillaDisplayName = "Steadyhand Gene", InferredVanillaStat = "GunInaccuracy",            InferredLogicType = "Multiplier" },
            // CONFIRMED (raw dump): raw maxStrengthValue 3 (Flat) -> effective +2.34 at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_AirdropCapacity_INDEX",        VanillaDisplayName = "Windfall Gene",   InferredVanillaStat = "Upgrade_CapacityBoost",    InferredLogicType = "Flat" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.15 -> effective 11.7% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_AreaofEffectSize_INDEX",       VanillaDisplayName = "Radiance Gene",   InferredVanillaStat = "EffectSizeStat",           InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 5 (Flat) -> effective +3.9 at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_Armor_INDEX",                  VanillaDisplayName = "Toughskin Gene",  InferredVanillaStat = "ArmorStat",                InferredLogicType = "Flat" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.75 -> effective 58.5% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_AttackSpeed_INDEX",            VanillaDisplayName = "Frenzy Gene",     InferredVanillaStat = "GunFireRatePerSecond",     InferredLogicType = "Percentage" },

            // CONFIRMED (raw dump): raw maxStrengthValue 0.5 -> effective 39% at Lvl 12. Shape
            // confirmed vanilla Square. No baked defaults -- fully vanilla out of the box.
            // (Previously forced Shape=Triangle/Strength=0.5 as a mod default; removed
            // permanently 2026-08-09.)
            new GeneDescriptor { IndexFieldName = "GeneEntity_CollectionRange_INDEX",        VanillaDisplayName = "Magnetism Gene",  InferredVanillaStat = "CollectionRange",          InferredLogicType = "Percentage" },

            // CONFIRMED (raw dump): raw maxStrengthValue 1.25 -> effective 97.5% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_CritDamage_INDEX",             VanillaDisplayName = "Deadeye Gene",    InferredVanillaStat = "CritMultiplier",           InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.5, LogicType is Flat (not Percentage) -- CritChance is a percentage-natured stat, displays with % regardless -> effective 39% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_CritRate_INDEX",               VanillaDisplayName = "Morksman Gene",   InferredVanillaStat = "CritChance",               InferredLogicType = "Flat" },
            // CONFIRMED (raw dump): raw maxStrengthValue 40 (Flat) -> effective +31.2 at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_DodgeSkill_INDEX",             VanillaDisplayName = "Evasion Gene",    InferredVanillaStat = "DodgeSkill",               InferredLogicType = "Flat" },

            // CONFIRMED (raw dump): raw maxStrengthValue 50 (Flat) -> effective +39 at Lvl 12.
            // No baked defaults -- fully vanilla out of the box. (Previously forced
            // LogicType=Percentage as a mod default, which -- since maxStrengthValue stayed at
            // vanilla's raw 50 -- displayed as 3900%. Removed permanently 2026-08-09.)
            new GeneDescriptor { IndexFieldName = "GeneEntity_HP_INDEX",                     VanillaDisplayName = "Fortitude Gene",  InferredVanillaStat = "HealthMaxStat",            InferredLogicType = "Flat" },

            // CONFIRMED (raw dump): raw maxStrengthValue 0.1 (Flat) -> effective +0.078 at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_HPRegen_INDEX",                VanillaDisplayName = "Mending Gene",    InferredVanillaStat = "HealthRegenRatePerSecond", InferredLogicType = "Flat" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.2 -> effective 15.6% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_MoveSpeed_INDEX",              VanillaDisplayName = "Swiftness Gene",  InferredVanillaStat = "CharacterMovementSpeed",   InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.15 -> effective 11.7% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_ProjectileDamage_INDEX",       VanillaDisplayName = "Savage Gene",     InferredVanillaStat = "ProjectileDamage",         InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.5 -> effective 39% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_ProjectileVelocity_INDEX",     VanillaDisplayName = "Acceleront Gene", InferredVanillaStat = "ProjectileVelocity",       InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.75 -> effective 58.5% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_ReloadSpeed_INDEX",            VanillaDisplayName = "Tactical Gene",   InferredVanillaStat = "GunReloadRate",            InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.5 -> effective 39% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_ResourceCollectionRate_INDEX", VanillaDisplayName = "Greed Gene",      InferredVanillaStat = "ResourceGained",           InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.5 -> effective 39% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_ResourceDropChance_INDEX",     VanillaDisplayName = "Prospector Gene", InferredVanillaStat = "ResourceDropChance",       InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.25 -> effective 19.5% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_StatusEffectDuration_INDEX",   VanillaDisplayName = "Affliction Gene", InferredVanillaStat = "StatusEffectDurationSeconds", InferredLogicType = "Percentage" },
            // CONFIRMED (raw dump): raw maxStrengthValue 0.1 -> effective 7.8% at Lvl 12
            new GeneDescriptor { IndexFieldName = "GeneEntity_VisionRange_INDEX",            VanillaDisplayName = "Forsight Gene",   InferredVanillaStat = "VisionRange",              InferredLogicType = "Percentage" },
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
}