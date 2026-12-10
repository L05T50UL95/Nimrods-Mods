# NIMRODS Mods by L05T50UL95

A trio of MelonLoader mods for **NIMRODS** (Fiveamp).

**Requires:** MelonLoader **v0.7.4** (Open-Beta) or newer → https://melonwiki.xyz/

**Tested against:** NIMRODS **0.13.1**

NIMRODS is actively updated, so a game update can break these mods without warning. If something stops working, check for a newer release here or ping me on Discord.

You can use any one, two, or all three. They're independent of each other.

---

## ⚠️ MelonLoader 0.7.4 change: `version.dll` → `winhttp.dll`

As of NIMRODS 0.13.x, **MelonLoader 0.7.3 crashes at startup**, even with no mods installed. Upgrade to **0.7.4 or newer**.

MelonLoader 0.7.4 hooks into the game with **`winhttp.dll`** instead of **`version.dll`**. When upgrading:

1. Delete the old **`version.dll`** from your NIMRODS folder (next to `NIMRODS.exe`) so the two loaders don't conflict.
2. Install MelonLoader 0.7.4. **`winhttp.dll`** should now sit next to `NIMRODS.exe`.
3. Launch once and let MelonLoader regenerate its assemblies. This can take a few minutes the first time.

**Windows Defender note:** Defender sometimes flags and quarantines `winhttp.dll`. NIMRODS then launches without MelonLoader and no console window appears. To fix it:

1. Windows Security → **Virus & threat protection** → **Manage settings** → **Exclusions** → add your NIMRODS folder (e.g. `...\steamapps\common\NIMRODS`).
2. **Protection history** → find the `winhttp.dll` entry → **Restore**.

Only exclude the folder if you got MelonLoader from the official LavaGang GitHub.

---

## NimrodsSpawnMod v1.1.1

Periodically spawns a random mini-boss during a run, on a configurable timer.

### Bosses in the spawn pool

- Split Serpent
- Golemite Bertha
- Circlemerge Child (Carl Jr.)
- Slime Gang Gang Leader
- Vipress
- King Slime
- Puffpuff
- Salshrieker
- Dungbeetle Dingleberry
- Bee Charlie
- Bee Betty
- Arachnia (Barrens)
- Beeswarm Leader
- Sporeswarm Leader

**Not included:** Shroomite. It fails to resolve as a valid spawn target outside its home biome, so it was removed from the pool.

The pool works like a shuffled deck: every boss spawns once before it reshuffles, so you won't see repeats until you've seen the whole pool.

### Installation

1. Make sure MelonLoader **v0.7.4** or newer is installed (see the note above).
2. Drop `NimrodsSpawnMod.dll` into your `NIMRODS/Mods/` folder.
3. Launch the game once. This generates your config file automatically.

### Configuration

After your first launch, the settings are in `NIMRODS/UserData/MelonPreferences.cfg`, under the `[NimrodsSpawnMod]` section.

| Setting | Default | Description |
|---|---|---|
| `Enabled` | `true` | Turns timed mini-boss spawning on/off |
| `SpawnInterval` | `120` | Seconds between mini-boss spawns |
| `BiomeFilter` | `true` | If true, only spawns bosses matching your current biome |
| `ShowDebug` | `false` | Logs extra spawn/biome info to the MelonLoader console |
| `DumpBossIds` | `false` | One-time debug dump confirming all boss IDs resolve correctly |

Edit the values with the game closed and save. Your changes apply on the next launch.

### Known issues

- With `BiomeFilter = true`, the new Secret biomes use the full boss pool.

---

## NimrodsQoLMod v1.2.0

A small set of quality-of-life tweaks to the gun upgrade screen.

### Features

- **Global Reroll**: configurable reroll limit on the gun upgrade screen (unlimited, vanilla, or a custom cap)
- **Gambler Reroll**: configurable Gambler Pod rerolls/spins, keeping the pod's normal single-item selection behavior
- **Airdrop Capacity**: optionally override airdrop pod capacity. Vanilla by default.

### Installation

1. Make sure MelonLoader **v0.7.4** or newer is installed (see the note above).
2. Drop `NimrodsQoLMod.dll` into your `NIMRODS/Mods/` folder.
3. Launch the game once. This generates your config file automatically.

### Configuration

After your first launch, the settings are in `NIMRODS/UserData/MelonPreferences.cfg`, under the `[NimrodsQoLMod]` section.

| Setting | Default | Description |
|---|---|---|
| `GlobalRerollLimit` | `-1` | `-1` = unlimited, `0` = vanilla, any other number = that many rerolls |
| `GamblerRerollLimit` | `-1` | `-1` = unlimited, `0` = vanilla, any other number = that many spins |
| `AirdropCapacity` | `-1` | Overrides airdrop pod capacity. `-1` = keep vanilla capacity |

### Known issues

- Collection range and banish-count features were attempted but aren't currently possible. Both are blocked by an IL2CPP limitation: the `IComponentData`/`IBufferElementData` generic constraints can't be satisfied from managed mod code. They're not included in this release.

---

## NimrodsGeneCustomizer v0.2

Player-tunable config for all 21 base genes in NIMRODS. You can rename any gene, point it at a different stat, force its bonus to Flat/Percentage/Multiplier, override its strength, and choose which shape (Square/Circle/Triangle) it belongs to. It's all done from a text config file, with no recompiling. Every gene ships fully vanilla; nothing changes until you edit the config yourself.

### Features

- **Rename** any gene's in-game display name
- **Repoint** a gene's bonus to any of the game's ~50 stats
- **Force logic type** (Flat, Percentage, or Multiplier), independent of the gene's vanilla setting
- **Override strength**: set a custom `maxStrengthValue` for any gene
- **Reassign shape**: move any gene into the Square, Circle or Triangle group
- **Accurate tooltips**: tooltip text matches the real in-game numbers. It reads the same final value the Total Bonuses panel uses, not a raw or guessed value.

### Installation

1. Make sure MelonLoader **v0.7.4** or newer is installed (see the note above).
2. Drop `NimrodsGeneCustomizer.dll` into your `NIMRODS/Mods/` folder.
3. Launch the game once. This generates your config file automatically.

### Configuration

After your first launch, the settings are in `NIMRODS/UserData/MelonPreferences.cfg`, under the `[NimrodsGeneCustomizer]` section. Each of the 21 genes gets five entries (`_Name`, `_TargetStat`, `_LogicType`, `_Strength`, `_Shape`), all blank/vanilla by default.

See [`NimrodsGeneCustomizer/README.md`](NimrodsGeneCustomizer/README.md) for the full field reference, valid stat/shape/logic-type names, and vanilla data for every gene. It's also available as a spreadsheet: `NimrodsGeneCustomizer/NIMRODS_Gene_Vanilla_Reference.xlsx`.

### Known limitations

- Changes existing gene slots only. It can't add a 22nd gene, because the game's internal gene array has a fixed size from startup.
- Each gene still boosts exactly one stat; one gene can't grant several separate bonuses.
- The vanilla reference values were recorded before NIMRODS 0.11.32 changed how genes scale with level, so treat the Level 12 numbers in the spreadsheet as approximate.

---

## How these were made (AI disclosure)

I built these mods with the help of AI, specifically Claude by Anthropic. I used it as a coding partner to:

- analyze NIMRODS' IL2CPP game code (decompiled with dnSpy) and figure out which classes and methods to patch,
- write and debug the C# / Harmony patch code,
- track down breakages after game and MelonLoader updates.

I did all the in-game testing, decided what each mod should do, and checked every feature by actually playing the game before releasing it. If you find a bug, report it to me. The AI only helped me build the mods; the bugs are my responsibility.
