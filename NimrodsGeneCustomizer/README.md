# NimrodsGeneCustomizer

Player-tunable config for all 21 base genes in NIMRODS (Beta 0.11.24): rename any gene, repoint
it to a different stat, force its bonus to Flat/Percentage/Multiplier, override its strength, and
force which shape (Square/Circle/Triangle) it belongs to — all from a text config file, no
recompiling needed.

This is a single self-contained mod file (`NimrodsGeneCustomizerMod.cs`) — no other files needed.

**Status: fully tested and confirmed working end-to-end** — stat repoint, logic-type flip, and
shape reassignment all verified against real gameplay (Total Bonuses panel and actual in-game HP),
not just tooltip text. Name and description overrides confirmed to match the game's own internal
numbers exactly.

## Two baked-in defaults

Every gene defaults to "leave fully vanilla" unless you set a config value — **except two, which
carry mod defaults out of the box** (both still fully overridable, they're just not blank):

- **Magnetism (Collection Range)** — defaults to the **Triangle** shape, with strength set so it
  grants ~39% Collection Range.
- **Fortitude (Max Health)** — defaults to **Percentage** logic instead of vanilla's **Flat**.
  Confirmed in testing: this makes Fortitude grant a real percentage-based Max Health bonus,
  verified against both the Total Bonuses panel and the actual in-game HP bar (tested up to a
  3900% bonus with correctly matching numbers everywhere).

If you don't want either of these defaults, just set that gene's `_Shape` or `_LogicType` entry
back to blank (or to whatever you'd prefer instead).

---

## Config fields (five per gene)

Each of the 21 genes gets five entries, named `<GeneIndexFieldName>_<Field>`:

| Field | Type | Default | What it does |
|---|---|---|---|
| `_Name` | string | `""` (blank, except where noted) | Renames the gene in-game (tooltip title). Blank = keep vanilla name. |
| `_TargetStat` | string | `""` (blank) | Repoints the gene to a different stat by name. Blank = keep vanilla stat. See the stat name list below. |
| `_LogicType` | string | `""` (blank, `"Percentage"` for Fortitude) | Forces the bonus to apply as `Flat`, `Percentage`, or `Multiplier`. |
| `_Strength` | float | `-1` (blank, `0.5` for Magnetism) | Overrides the gene's `maxStrengthValue`. `-1` = keep vanilla/mod-default strength. |
| `_Shape` | string | `""` (blank, `"Triangle"` for Magnetism) | Forces which shape group the gene belongs to: `Square`, `Circle`, or `Triangle`. |

If you type a value that doesn't match a recognized stat/shape/logic-type name, the mod logs a
warning naming the exact bad value and leaves that specific field untouched — it won't crash or
silently fail.

---

## Valid `_TargetStat` names

```
Ability_ChargeGain, Ability_MaxCharge_Character, Ability_MaxCharge_Underbarrel, AbilityDamage,
ArmorPiercing, ArmorStat, BanishStartCount, CharacterMovementSpeed, CollectionRange, CritChance,
CritMultiplier, DamageResistanceMultiplier, DodgeSkill, DroneLevelGainRate, EffectSizeStat,
EnemiesSpawnRateCap, GunFireRatePerSecond, GunInaccuracy, GunMagazineSize,
GunProjectileFireCount, GunRange, GunReloadRate, HealingBonus, HealthMaxStat,
HealthRegenRatePerSecond, KnockbackStrength, MeleeDamage, PartnerXPGainRate,
ProjectileAccelerationRate, ProjectileDamage, ProjectileDamageFalloffReduce,
ProjectileDecelerationMinSpeed, ProjectileDecelerationRate, ProjectileHomingBonus,
ProjectileLifetimeSeconds, ProjectilePenetrationCount, ProjectileSize, ProjectileVelocity,
RerollStartCount, ResourceDropChance, ResourceGained, ShieldMaxStat, ShieldRegenDelay,
ShieldRegenRatePerSecond, StatusEffectDurationSeconds, TeslaChainAmount,
TeslaDamageMultiplier, Upgrade_CapacityBoost, VisionRange, XPDropMultiplier, XPGainRate
```

## Valid `_LogicType` values

All three confirmed via in-game testing: `Flat`, `Percentage`, `Multiplier` (Steadyhand Gene's
"Reduces Bullet Spread by ×0.3" confirmed Multiplier is real and in active use).

**Important:** if you flip a gene's `_LogicType`, its existing `_Strength` number was tuned for
the *old* channel and can produce wildly different (often absurdly large) results in the new one
— e.g. a raw value tuned for "+50 flat" became "+3900%" once reinterpreted as a percentage during
testing. Set `_Strength` to something sane for the new channel too, don't just flip `_LogicType`
alone and expect the old number to still make sense.

## Valid `_Shape` values

`Square`, `Circle`, `Triangle` (case-insensitive; these are convenience aliases resolved to the
game's actual `SquareOffenseGeneShape` / `CircularDefenseGeneShape` / `TriangleUtilityGeneShape`
singletons). If you want to type the full internal property name instead, that works too.

---

## The 21 genes — all confirmed in-game

All 21 genes below were directly observed in-game (name, target stat, and Flat/Percentage/
Multiplier all confirmed from actual tooltips). `InferredVanillaStat` originally started as a
name-matching guess for 15 of these — most guesses were correct, but three had the wrong logic
type and one (Steadyhand/Accuracy) turned out to use a Multiplier channel not previously known to
exist in this game's data at all.

| Index field | Vanilla name | Stat | Logic | Mod default |
|---|---|---|---|---|
| `GeneEntity_AbilityChargeGain_INDEX` | Stimulant Gene | Ability_ChargeGain | Percentage | — |
| `GeneEntity_AbilityDamage_INDEX` | Volatility Gene | AbilityDamage | Percentage | — |
| `GeneEntity_Accuracy_INDEX` | Steadyhand Gene | GunInaccuracy | **Multiplier** | — |
| `GeneEntity_AirdropCapacity_INDEX` | Windfall Gene | Upgrade_CapacityBoost | Flat | — |
| `GeneEntity_AreaofEffectSize_INDEX` | Radiance Gene | EffectSizeStat | Percentage | — |
| `GeneEntity_Armor_INDEX` | Toughskin Gene | ArmorStat | Flat | — |
| `GeneEntity_AttackSpeed_INDEX` | Frenzy Gene | GunFireRatePerSecond | Percentage | — |
| `GeneEntity_CollectionRange_INDEX` | Magnetism Gene | CollectionRange | Percentage | **Shape=Triangle, Strength=0.5** |
| `GeneEntity_CritDamage_INDEX` | Deadeye Gene | CritMultiplier | Percentage | — |
| `GeneEntity_CritRate_INDEX` | Morksman Gene | CritChance | Percentage | — |
| `GeneEntity_DodgeSkill_INDEX` | Evasion Gene | DodgeSkill | **Flat** | — |
| `GeneEntity_HP_INDEX` | Fortitude Gene | HealthMaxStat | Flat | **LogicType=Percentage** |
| `GeneEntity_HPRegen_INDEX` | Mending Gene | HealthRegenRatePerSecond | Flat | — |
| `GeneEntity_MoveSpeed_INDEX` | Swiftness Gene | CharacterMovementSpeed | Percentage | — |
| `GeneEntity_ProjectileDamage_INDEX` | Savage Gene | ProjectileDamage | Percentage | — |
| `GeneEntity_ProjectileVelocity_INDEX` | Acceleront Gene | ProjectileVelocity | Percentage | — |
| `GeneEntity_ReloadSpeed_INDEX` | Tactical Gene | GunReloadRate | Percentage | — |
| `GeneEntity_ResourceCollectionRate_INDEX` | Greed Gene | ResourceGained | Percentage | — |
| `GeneEntity_ResourceDropChance_INDEX` | Prospector Gene | ResourceDropChance | Percentage | — |
| `GeneEntity_StatusEffectDuration_INDEX` | Affliction Gene | StatusEffectDurationSeconds | Percentage | — |
| `GeneEntity_VisionRange_INDEX` | Forsight Gene | VisionRange | Percentage | — |

**Corrections from the original name-matching guesses:** Evasion (flat, not percentage),
Volatility and Stimulant (percentage, not flat). **New discovery:** Steadyhand is the first
confirmed use of the `Multiplier` logic type in this data (`×0.3` bullet spread reduction) —
confirms `Multiplier` is a real, valid value for `_LogicType`, not just a guess.

Note: "Forsight" and "Morksman" are spelled that way in the game's own UI (not typos introduced
here) — worth keeping the exact in-game spelling if you ever reference these by name in your own
notes or Discord posts.

---

## How it works under the hood

- **`GeneConfig_ApplyPatch`** runs as a Harmony **postfix** on `GeneManager.Initialize` (postfix,
  not prefix — a prefix here caused a fatal IL2Cpp/CLR crash on first invocation; postfix lets the
  real method run first, then this applies config on top). For every gene, it resolves each of
  the five fields (falling back to this mod's baked-in default, then to vanilla if that's also
  blank) and applies whichever ones differ from vanilla directly to the live `GeneEntity` object.
- **Warm-up step** — `OnLateInitializeMelon` pre-resolves the stat lookup table, shape lookup
  table, and all 21 gene array indices *before* `HarmonyInstance.PatchAll()` runs. This is
  required: doing that reflection lazily from inside the patched method caused the same fatal
  crash as the prefix issue above (first-invocation IL2Cpp interop calls colliding with
  MonoMod's detour compilation). Don't remove the warm-up step.
- **`GeneConfig_NamePatch`** postfixes `FEntity.get_NameLocalized`. Only overrides genes that
  actually got a non-blank `_Name` — every other gene's name passes through untouched.
- **`GeneConfig_DescriptionPatch`** postfixes `GeneModel.GetDescription()` — confirmed via testing
  to be the real method the UI reads for tooltip text (the more "obvious" candidate,
  `StatEntity.GetStatDescriptionLocalized`, turned out not to be used by the UI at all). Reads the
  effective value via `GeneModel.GetGeneStatModifier().GetValueForLogicType()` — the same
  post-processed number the Total Bonuses panel itself uses — rather than the raw
  `maxStrengthValue`, so the description text always matches the real in-game numbers exactly
  (confirmed: no mismatch across Magnetism, Fortitude, or any other tested gene).
- Untouched genes never enter any of these override paths — they behave exactly as the base
  game intends.

## Known limitations

- This repoints/relabels *existing* gene slots. It cannot add a 22nd gene — the game's internal
  gene array is fixed-size at boot and nothing in the game code resizes it at runtime.
- One gene still boosts exactly one stat at a time. Granting multiple independent stat bonuses
  from a single gene pick would need a different mechanism entirely (hooking wherever gene stat
  modifiers get applied to the player's live stat accumulator) — this mod does not do that.
