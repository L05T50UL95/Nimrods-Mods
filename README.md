# NIMRODS Mods by L05T50UL95

A pair of MelonLoader mods for NIMRODS (Fiveamp).

**Requires:** MelonLoader v0.7.3-ci.2524 (Open-Beta) or compatible
→ https://melonwiki.xyz/

Tested against NIMRODS beta (patches through 0.11.24). Since NIMRODS is
actively updated, an internal game update could break these mods without
warning — if something stops working, check for a newer release here or
ping me on Discord.

*You can use either one or both — they're not tied together.*

## NimrodsSpawnMod v1.1.0

Periodically spawns a random mini-boss during a run, on a configurable timer.

### Bosses in the spawn pool
- Split Serpent
- Golemite Bertha
- Circlemerge Child (Carl Jr.)
- Slime Gang Gang Leader
- Vipress
- Puffpuff
- Salshrieker
- Dungbeetle Dingleberry
- Bee Charlie
- Bee Betty
- Arachnia (Barrens)
- Beeswarm Leader
- Sporeswarm Leader

**Not included:** King Slime (forced spawns crash the game — missing a component
normally only attached via its scripted boss-room encounter) and Shroomite
(fails to resolve as a valid spawn target outside its home biome — no crash,
it just silently skips).

Each boss spawns exactly once before the pool reshuffles and starts over,
so you won't see the same boss twice in a row.

### Installation
1. Make sure [MelonLoader v0.7.3-ci.2524 (Open-Beta)](https://melonwiki.xyz/)
   or compatible is installed.
2. Drop `NimrodsSpawnMod.dll` into your `NIMRODS/Mods/` folder.
3. Launch the game once — this generates your config file automatically.

### Configuration
After your first launch, find the settings at:
`NIMRODS/UserData/MelonPreferences.cfg`, under the `[NimrodsSpawnMod]` section.

| Setting | Default | Description |
|---|---|---|
| `Enabled` | `true` | Turns timed mini-boss spawning on/off |
| `SpawnInterval` | `60` | Seconds between mini-boss spawns |
| `BiomeFilter` | `false` | If `true`, only spawns bosses matching your current biome |
| `ShowDebug` | `false` | Logs extra spawn/biome info to the MelonLoader console |
| `DumpBossIds` | `false` | One-time debug dump confirming all boss IDs resolve correctly |

Edit the values directly in the `.cfg` file (with the game closed) and save —
your changes will be used on the next launch.

### Known issues
- Shroomite occasionally fails to spawn if biome data isn't loaded for that
  region; this is handled gracefully (skipped, no crash).

-----------------------------------------------------------------------------------------------------------------
  
  ## NimrodsQoLMod v1.0.0

Small set of quality-of-life tweaks to the gun upgrade screen.

### Features
- **Global Reroll** — unlimited rerolls on the gun upgrade screen (no reroll limit)
- **Gambler Reroll** — unlimited Gambler Pod rerolls/spins, while preserving the
  pod's normal single-item selection behavior
- **Airdrop Capacity** — airdrop pods can hold up to 8 items (up from the base amount)

### Installation
1. Make sure [MelonLoader v0.7.3-ci.2524 (Open-Beta)](https://melonwiki.xyz/)
   or compatible is installed.
2. Drop `NimrodsQoLMod.dll` into your `NIMRODS/Mods/` folder.
3. Launch the game — no configuration needed, all features are always on.

### Known issues
- Collection range and banish-count features were attempted but are not
  currently possible — both are blocked by an IL2CPP limitation where
  `IComponentData`/`IBufferElementData` generic constraints can't be
  satisfied from managed mod code. Not included in this release.
