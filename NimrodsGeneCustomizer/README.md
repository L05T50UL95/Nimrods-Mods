# NimrodsGeneCustomizer

Player-tunable config for all 21 base genes in NIMRODS (Beta 0.11.24): rename any gene, repoint
it to a different stat, force its bonus to Flat/Percentage/Multiplier, override its strength, and
force which shape (Square/Circle/Triangle) it belongs to — all from a text config file, no
recompiling needed.

**Status: fully tested and confirmed working end-to-end** — stat repoint, logic-type flip, and
shape reassignment all verified against real gameplay (Total Bonuses panel and actual in-game HP),
not just tooltip text. Name and description overrides confirmed to match the game's own internal
numbers exactly.

## File structure

Two files, one job each:

- **`GeneConfig.cs`** — the 21-gene data table (`GeneDescriptor`), MelonPreferences registration,
  and the two reflection-based lookups (`StatEntityLookup`, `GeneShapeEntityLookup`). This is the
  only file you touch to change what a gene's *default* config value is.
- **`NimrodsGeneCustomizerMod.cs`** — the MelonMod entrypoint (warm-up + `PatchAll`) and the three
  Harmony patches that actually apply config to the live game (`GeneConfig_ApplyPatch`,
  `GeneConfig_NamePatch`, `GeneConfig_DescriptionPatch`).

Exact confirmed vanilla numbers for every gene (raw `maxStrengthValue` *and* the effective
Level-12 displayed value side by side) live in `NIMRODS_Gene_Vanilla_Reference.xlsx`, captured
directly from `GeneEntity` fields rather than transcribed from tooltips. This README documents
what you can *type into the config*; the spreadsheet documents what vanilla actually *is* — use
whichever one answers your question.

---

## Every gene ships fully vanilla by default

Every one of the 21 genes' five fields (`_Name`, `_TargetStat`, `_LogicType`, `_Strength`,
`_Shape`) defaults to "leave exactly vanilla" — blank string, or `-1` for `_Strength`. Nothing is
customized until you edit the `.cfg` file yourself.

(Earlier builds shipped with two non-blank defaults — Magnetism forced to Triangle shape, and
Fortitude forced to Percentage logic instead of vanilla Flat. Both were removed permanently once
we confirmed vanilla behavior directly — see "Corrections" below for what the Fortitude one
revealed about how tooltip formatting actually works.)

---

## Config fields (five per gene)

Each of the 21 genes gets five entries, named `<GeneIndexFieldName>_<Field>`:

| Field | Type | Default | What it does |
|---|---|---|---|
| `_Name` | string | `""` (blank) | Renames the gene in-game (tooltip title). Blank = keep vanilla name. |
| `_TargetStat` | string | `""` (blank) | Repoints the gene to a different stat by name. Blank = keep vanilla stat. See the stat name list below. |
| `_LogicType` | string | `""` (blank) | Forces the bonus to apply as `Flat`, `Percentage`, or `Multiplier`. Blank = keep vanilla. |
| `_Strength` | float | `-1` (blank) | Overrides the gene's `maxStrengthValue`. `-1` = keep vanilla strength. |
| `_Shape` | string | `""` (blank) | Forces which shape group the gene belongs to: `Square`, `Circle`, or `Triangle`. Blank = keep vanilla shape. |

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
— e.g. Fortitude's vanilla raw value of `50`, tuned for Flat display ("+39" after the game's
Level-12 curve), became "3900%" once forced through the Percentage channel with the same raw
number left in place. Set `_Strength` to something sane for the new channel too, don't just flip
`_LogicType` alone and expect the old number to still make sense.

**Also confirmed:** whether a stat displays with a `%` suffix isn't purely determined by
`_LogicType`. `CritChance` (Marksman) and `CritMultiplier` (Deadeye) are percentage-natured stats
that show `%` even under `Flat` logic; `HealthMaxStat`, `ArmorStat`, and `DodgeSkill` don't, and
only pick up a `%` if you explicitly force `_LogicType=Percentage` on them.

## Valid `_Shape` values

`Square`, `Circle`, `Triangle` (case-insensitive; these are convenience aliases resolved to the
game's actual `SquareOffenseGeneShape` / `CircularDefenseGeneShape` / `TriangleUtilityGeneShape`
singletons). If you want to type the full internal property name instead, that works too.

---

## The 21 genes — all confirmed in-game

All 21 genes below were directly observed in-game and cross-checked against a raw diagnostic dump
of live `GeneEntity` fields (not just tooltip text) — name, target stat, and Flat/Percentage/
Multiplier all confirmed.

| Index field | Vanilla name | Stat | Logic |
|---|---|---|---|
| `GeneEntity_AbilityChargeGain_INDEX` | Stimulant Gene | Ability_ChargeGain | Percentage |
| `GeneEntity_AbilityDamage_INDEX` | Volatility Gene | AbilityDamage | Percentage |
| `GeneEntity_Accuracy_INDEX` | Steadyhand Gene | GunInaccuracy | **Multiplier** |
| `GeneEntity_AirdropCapacity_INDEX` | Windfall Gene | Upgrade_CapacityBoost | Flat |
| `GeneEntity_AreaofEffectSize_INDEX` | Radiance Gene | EffectSizeStat | Percentage |
| `GeneEntity_Armor_INDEX` | Toughskin Gene | ArmorStat | Flat |
| `GeneEntity_AttackSpeed_INDEX` | Frenzy Gene | GunFireRatePerSecond | Percentage |
| `GeneEntity_CollectionRange_INDEX` | Magnetism Gene | CollectionRange | Percentage |
| `GeneEntity_CritDamage_INDEX` | Deadeye Gene | CritMultiplier | Percentage |
| `GeneEntity_CritRate_INDEX` | Marksman Gene | CritChance | **Flat** |
| `GeneEntity_DodgeSkill_INDEX` | Evasion Gene | DodgeSkill | Flat |
| `GeneEntity_HP_INDEX` | Fortitude Gene | HealthMaxStat | Flat |
| `GeneEntity_HPRegen_INDEX` | Mending Gene | HealthRegenRatePerSecond | Flat |
| `GeneEntity_MoveSpeed_INDEX` | Swiftness Gene | CharacterMovementSpeed | Percentage |
| `GeneEntity_ProjectileDamage_INDEX` | Savage Gene | ProjectileDamage | Percentage |
| `GeneEntity_ProjectileVelocity_INDEX` | Acceleront Gene | ProjectileVelocity | Percentage |
| `GeneEntity_ReloadSpeed_INDEX` | Tactical Gene | GunReloadRate | Percentage |
| `GeneEntity_ResourceCollectionRate_INDEX` | Greed Gene | ResourceGained | Percentage |
| `GeneEntity_ResourceDropChance_INDEX` | Prospector Gene | ResourceDropChance | Percentage |
| `GeneEntity_StatusEffectDuration_INDEX` | Affliction Gene | StatusEffectDurationSeconds | Percentage |
| `GeneEntity_VisionRange_INDEX` | Forsight Gene | VisionRange | Percentage |

**Corrections from the original name-matching guesses:** Evasion, Fortitude (flat, not
percentage); Volatility and Stimulant (percentage, not flat); **Marksman (flat, not percentage —
confirmed by direct field read, despite displaying with a `%` in-game; see the LogicType note
above)**. **New discovery:** Steadyhand is the first confirmed use of the `Multiplier` logic type
in this data (`×0.3` bullet spread reduction).

Note: "Forsight" is spelled that way in the game's own UI (not a typo introduced here) — worth
keeping the exact in-game spelling if you ever reference it by name in your own notes or Discord
posts. "Marksman" above was corrected from an earlier "Morksman" transcription that turned out to
be a font-legibility misread — confirmed via a direct in-game comparison of the letterform against
Fortitude's genuine "o" (same font, same size): the gene name's letter has a round bowl with a
straight stroke down the right side, the shape of a lowercase "a", not the fully symmetric round
shape Fortitude's real "o" has.

---

## How it works under the hood

- **`GeneConfig_ApplyPatch`** runs as a Harmony **postfix** on `GeneManager.Initialize` (postfix,
  not prefix — a prefix here caused a fatal IL2Cpp/CLR crash on first invocation; postfix lets the
  real method run first, then this applies config on top). For every gene, it resolves each of
  the five fields and applies whichever ones are non-blank directly to the live `GeneEntity`
  object. Blank fields never touch the game — vanilla stays vanilla with zero config set.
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
  `maxStrengthValue`, so the description text always matches the real in-game numbers exactly.
- Untouched genes never enter any of these override paths — they behave exactly as the base
  game intends.

## Known limitations

- This repoints/relabels *existing* gene slots. It cannot add a 22nd gene — the game's internal
  gene array is fixed-size at boot and nothing in the game code resizes it at runtime.
- One gene still boosts exactly one stat at a time. Granting multiple independent stat bonuses
  from a single gene pick would need a different mechanism entirely (hooking wherever gene stat
  modifiers get applied to the player's live stat accumulator) — this mod does not do that.
