// NimrodsSpawnMod - Standalone mini-boss spawn timer mod for NIMRODS
// ALL 15 BOSS IDs CONFIRMED via DumpBossIds tool against live beta (0.11.12)
// Biome filtering uses AirdropSpawnSetupSystem.CurrentBiomeIndex (static)
// and BiomeEntity.Biome_XXX_INDEX constants — no magic numbers.
//
// If BiomeEntity.Biome_XXX_INDEX causes compile errors (not static in your
// assemblies), enable ShowDebug, look for "[BiomeIdx]" in the log during a
// run, then replace the INDEX comparisons with the logged int values.
//
// KING SLIME RE-ENABLED (08/04/26) — Fiveamp patched the underlying crash/
// invincibility bug in 0.11.24 ("Fixed a crash involving King Gloopar III").
// Confirmed working via forced spawn test, no crash observed.
//
// SHROOMITE DISABLED (08/01/26) — FEntityManager.Get<EnemyEntity> consistently
// returns null for 'enemy_miniboss_shroomite' when spawned outside Violet Forest,
// despite the ID resolving correctly via DumpBossIds. Likely a biome-streaming
// issue where the entity data isn't resident unless the player is in/near that
// biome. Unlike King Slime, this fails safely (no crash) — just a null spawn
// attempt that's silently skipped, but it eats a bag draw for nothing.
// Removed from all spawn pools and the DumpBossIds list as of v1.1.1.
//
// v1.1.1 (12/10/26) — NIMRODS 0.13.1 / MelonLoader 0.7.4: UnitModel was renamed
// to HeroModel (fixed by rebuilding), EnemyManager.Spawn now takes an
// EntityManager and returns an Entity, and the spawn timer resets if the run
// clock goes backwards mid-run.
//
// WARM-UP FIX (added): FEntityManager.Get<EnemyEntity> is a generic IL2Cpp
// interop method. Calling it for the first time ever from inside OnUpdate()
// (which runs inside a MonoMod-hooked trampoline) triggers a fatal CLR crash —
// the generic method's interop stub tries to JIT-compile while already inside
// another MonoMod trampoline. Fix: call it once, harmlessly, during
// OnInitializeMelon (a safe, non-hooked context) so the JIT work happens there
// instead. Same root cause/fix pattern as the crash hit in NimrodsGeneCustomizer.
using System;
using System.Collections.Generic;
using Il2Cpp;
using MelonLoader;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
[assembly: MelonInfo(typeof(NimrodsSpawnMod.NimrodsSpawnMod), "NimrodsSpawnMod", "1.1.1", "L05T50UL95")]
[assembly: MelonGame("Fiveamp", "NIMRODS")]
namespace NimrodsSpawnMod
{
    public class NimrodsSpawnMod : MelonMod
    {
        // ── CONFIG ────────────────────────────────────────────────────────
        private static MelonPreferences_Category _cfg;
        public static MelonPreferences_Entry<bool> Enabled;
        public static MelonPreferences_Entry<float> SpawnInterval;
        public static MelonPreferences_Entry<bool> BiomeFilter;   // NEW
        public static MelonPreferences_Entry<bool> ShowDebug;
        public static MelonPreferences_Entry<bool> DumpBossIds;

        // ── BOSS POOLS ────────────────────────────────────────────────────
        private static readonly List<string> ForestBosses = new List<string>
        {
            "enemy_miniboss_splitserpent",
            "enemy_miniboss_golemite_bertha",
            "enemy_miniboss_circlemergechild_carljr",
            "enemy_miniboss_slime_ganggang_leader",
            "enemy_miniboss_vipress",
            "enemy_miniboss_kingslime",
        };
        // desert_01 + bee biomes grouped together — thematically barrens-adjacent
        private static readonly List<string> BarrensBosses = new List<string>
        {
            "enemy_miniboss_dungbeetle_dingleberry",
            "enemy_miniboss_bee_charlie",
            "enemy_miniboss_bee_betty",
            "enemybarrens_miniboss_arachnia",
            "enemy_miniboss_beeswarm_leader",
        };
        private static readonly List<string> VioletForestBosses = new List<string>
        {
            "enemy_miniboss_sporeswarm_leader",
            "enemy_miniboss_puffpuff",
            "enemy_miniboss_salshrieker",
        };
        // Full pool — used when BiomeFilter=false or biome is secret/unknown
        private static readonly List<string> AllBosses = new List<string>
        {
            "enemy_miniboss_splitserpent",
            "enemy_miniboss_golemite_bertha",
            "enemy_miniboss_circlemergechild_carljr",
            "enemy_miniboss_slime_ganggang_leader",
            "enemy_miniboss_vipress",
            "enemy_miniboss_puffpuff",
            "enemy_miniboss_kingslime",
            "enemy_miniboss_salshrieker",
            "enemy_miniboss_dungbeetle_dingleberry",
            "enemy_miniboss_bee_charlie",
            "enemy_miniboss_bee_betty",
            "enemybarrens_miniboss_arachnia",
            "enemy_miniboss_beeswarm_leader",
            "enemy_miniboss_sporeswarm_leader",
        };

        // ── RUNTIME STATE ─────────────────────────────────────────────────
        private static float _lastSpawnTime = 0f;
        private static bool _isSpawning = false;
        private static int _spawnedThisRun = 0;
        private static bool _dumped = false;
        private static List<string> _bossBag = new List<string>();

        // ── LIFECYCLE ─────────────────────────────────────────────────────
        public override void OnInitializeMelon()
        {
            _cfg = MelonPreferences.CreateCategory("NimrodsSpawnMod");
            Enabled = _cfg.CreateEntry("Enabled", true, "Enable timed mini-boss spawning");
            SpawnInterval = _cfg.CreateEntry("SpawnInterval", 120f, "Seconds between mini-boss spawns");
            BiomeFilter = _cfg.CreateEntry("BiomeFilter", true, "Only spawn bosses from the current biome's pool");
            ShowDebug = _cfg.CreateEntry("ShowDebug", false, "Log debug info to console");
            DumpBossIds = _cfg.CreateEntry("DumpBossIds", false, "Test all boss IDs once at run start");

            GameManager.WhenGameStart += new Action(OnGameStart);

            WarmUpInteropCalls();

            MelonLogger.Msg("[NimrodsSpawnMod] Loaded — Interval: " + SpawnInterval.Value
                          + "s  BiomeFilter: " + BiomeFilter.Value);
        }

        // Forces the generic FEntityManager.Get<EnemyEntity> interop stub to JIT-compile
        // here, in a safe non-hooked context, instead of lazily on first real use inside
        // the MonoMod-hooked OnUpdate() — which is what caused the fatal CLR crash.
        private static void WarmUpInteropCalls()
        {
            try
            {
                MelonLogger.Msg("[NimrodsSpawnMod] Warming up FEntityManager.Get<EnemyEntity>...");
                FEntityManager.Get<EnemyEntity>("enemy_miniboss_kingslime");

                MelonLogger.Msg("[NimrodsSpawnMod] Warming up BiomeEntity index lookups...");
                _ = BiomeEntity.Biome_Forest_01_INDEX;
                _ = BiomeEntity.Biome_Forest_02_INDEX;
                _ = BiomeEntity.Biome_ForestMaze_01_INDEX;
                _ = BiomeEntity.Biome_Desert_01_INDEX;
                _ = BiomeEntity.Biome_Bees_01_INDEX;
                _ = BiomeEntity.Biome_Bees_02_INDEX;
                _ = BiomeEntity.Biome_Bzz_01_INDEX;
                _ = BiomeEntity.Biome_VioletForest_01_INDEX;
                _ = BiomeEntity.Biome_VioletForest_02_INDEX;
            }
            catch (Exception ex)
            {
                MelonLogger.Msg("[NimrodsSpawnMod] Warm-up call threw (expected if game isn't loaded yet): " + ex.Message);
            }
        }

        public override void OnDeinitializeMelon()
        {
            GameManager.WhenGameStart -= new Action(OnGameStart);
        }

        private static void OnGameStart()
        {
            _lastSpawnTime = 0f;
            _isSpawning = false;
            _spawnedThisRun = 0;
            _dumped = false;
            _bossBag.Clear();
            if (ShowDebug.Value) MelonLogger.Msg("[NimrodsSpawnMod] Run started — timers reset");
        }

        // ── UPDATE ────────────────────────────────────────────────────────
        public override void OnUpdate()
        {
            if (!GameManager.RunActive) return;
            if (DumpBossIds.Value && !_dumped)
            {
                if (GetTimePassed() > 2f) { DumpMinibossIds(); _dumped = true; }
            }
            if (!Enabled.Value) return;
            float t = GetTimePassed();
            if (t <= 0f) return;
            // Handle the run clock resetting mid-run (e.g. stage change) so spawns don't stall
            if (t < _lastSpawnTime)
            {
                if (ShowDebug.Value)
                    MelonLogger.Msg($"[NimrodsSpawnMod] Run clock went backwards ({_lastSpawnTime:F0}s -> {t:F0}s), resetting spawn timer");
                _lastSpawnTime = t;
            }
            if (t >= _lastSpawnTime + SpawnInterval.Value)
            {
                TrySpawnMiniBoss();
                _lastSpawnTime = t;
            }
        }

        // ── SPAWN ─────────────────────────────────────────────────────────
        private static void TrySpawnMiniBoss()
        {
            if (_isSpawning) return;
            if (PlayerManager.MainPlayerModel == null)
            {
                if (ShowDebug.Value) MelonLogger.Msg("[NimrodsSpawnMod] Skipping — no player model");
                return;
            }
            _isSpawning = true;
            try
            {
                List<string> pool = GetBossPool();
                if (pool.Count == 0) { MelonLogger.Error("[NimrodsSpawnMod] Pool empty!"); return; }
                string bossId = DrawFromBag(pool);
                UnitEntity entity = FEntityManager.Get<EnemyEntity>(bossId);
                if (entity == null)
                {
                    MelonLogger.Error($"[NimrodsSpawnMod] Entity null for '{bossId}'");
                    return;
                }
                float3 playerPos = PlayerManager.MainPlayerModel.LocalTransform.Position;
                float2 offset = math.normalizesafe(
                    new float2(UnityEngine.Random.Range(-1f, 1f),
                               UnityEngine.Random.Range(-1f, 1f)), default(float2)
                ) * UnityEngine.Random.Range(8f, 12f);
                float3 spawnPos = new float3(playerPos.x + offset.x,
                                            playerPos.y + offset.y, playerPos.z);
                var world = World.DefaultGameObjectInjectionWorld;
                if (world == null || !world.IsCreated)
                {
                    MelonLogger.Error("[NimrodsSpawnMod] ECS world not ready — skipping spawn");
                    return;
                }
                Entity spawned = EnemyManager.Spawn(world.EntityManager, entity, spawnPos);
                if (spawned != Entity.Null)
                {
                    _spawnedThisRun++;
                    MelonLogger.Msg($"[NimrodsSpawnMod] Spawned '{bossId}' (run total: {_spawnedThisRun})");
                }
                else
                    MelonLogger.Error($"[NimrodsSpawnMod] Spawn returned Entity.Null for '{bossId}'");
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[NimrodsSpawnMod] TrySpawnMiniBoss: " + ex.Message);
            }
            finally { _isSpawning = false; }
        }

        private static string DrawFromBag(List<string> pool)
        {
            if (_bossBag.Count == 0)
            {
                _bossBag = new List<string>(pool);
                for (int i = _bossBag.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    (_bossBag[i], _bossBag[j]) = (_bossBag[j], _bossBag[i]);
                }
                if (ShowDebug.Value) MelonLogger.Msg("[NimrodsSpawnMod] Bag refilled and shuffled");
            }
            string next = _bossBag[_bossBag.Count - 1];
            _bossBag.RemoveAt(_bossBag.Count - 1);
            return next;
        }

        // ── BIOME POOL SELECTION ──────────────────────────────────────────
        private static List<string> GetBossPool()
        {
            if (!BiomeFilter.Value) return AllBosses;
            int idx = GetCurrentBiomeIndex();
            if (ShowDebug.Value) MelonLogger.Msg($"[NimrodsSpawnMod] [BiomeIdx] {idx}");
            // Forest biomes → Forest pool
            if (idx == BiomeEntity.Biome_Forest_01_INDEX ||
                idx == BiomeEntity.Biome_Forest_02_INDEX ||
                idx == BiomeEntity.Biome_ForestMaze_01_INDEX)
            {
                if (ShowDebug.Value) MelonLogger.Msg("[NimrodsSpawnMod] Pool → Forest");
                return ForestBosses;
            }
            // Desert + Bee biomes → Barrens pool
            if (idx == BiomeEntity.Biome_Desert_01_INDEX ||
                idx == BiomeEntity.Biome_Bees_01_INDEX ||
                idx == BiomeEntity.Biome_Bees_02_INDEX ||
                idx == BiomeEntity.Biome_Bzz_01_INDEX)
            {
                if (ShowDebug.Value) MelonLogger.Msg("[NimrodsSpawnMod] Pool → Barrens");
                return BarrensBosses;
            }
            // Violet Forest → VioletForest pool
            if (idx == BiomeEntity.Biome_VioletForest_01_INDEX ||
                idx == BiomeEntity.Biome_VioletForest_02_INDEX)
            {
                if (ShowDebug.Value) MelonLogger.Msg("[NimrodsSpawnMod] Pool → VioletForest");
                return VioletForestBosses;
            }
            // Secret or unrecognised biome → full pool
            if (ShowDebug.Value) MelonLogger.Msg($"[NimrodsSpawnMod] Pool → All (biome {idx} unrecognised)");
            return AllBosses;
        }

        // Primary: AirdropSpawnSetupSystem.CurrentBiomeIndex (static, no ECS query)
        // Fallback: DeploymentStateComponent.startBiomeIndex (ECS singleton)
        private static int GetCurrentBiomeIndex()
        {
            try
            {
                var world = World.DefaultGameObjectInjectionWorld;
                if (world == null || !world.IsCreated) return -1;
                var q = world.EntityManager.CreateEntityQuery(
                    ComponentType.ReadOnly<DeploymentStateComponent>());
                if (q.IsEmpty) { q.Dispose(); return -1; }
                int idx = q.GetSingleton<DeploymentStateComponent>().startBiomeIndex;
                q.Dispose();
                return idx;
            }
            catch { return -1; }
        }

        // ── ECS HELPER ────────────────────────────────────────────────────
        private static float GetTimePassed()
        {
            try
            {
                var world = World.DefaultGameObjectInjectionWorld;
                if (world == null || !world.IsCreated) return 0f;
                var q = world.EntityManager.CreateEntityQuery(
                    ComponentType.ReadOnly<DeploymentStateComponent>());
                if (q.IsEmpty) { q.Dispose(); return 0f; }
                float t = q.GetSingleton<DeploymentStateComponent>().time;
                q.Dispose();
                return t;
            }
            catch { return 0f; }
        }

        // ── DEBUG DUMP ────────────────────────────────────────────────────
        private static void DumpMinibossIds()
        {
            try
            {
                MelonLogger.Msg("[NimrodsSpawnMod] === MINIBOSS ID DUMP START ===");
                var candidates = new List<string>
                {
                    "enemy_miniboss_splitserpent", "enemy_miniboss_golemite_bertha",
                    "enemy_miniboss_circlemergechild_carljr", "enemy_miniboss_slime_ganggang_leader",
                    "enemy_miniboss_vipress", "enemy_miniboss_puffpuff",
                    "enemy_miniboss_kingslime", "enemy_miniboss_salshrieker",
                    "enemy_miniboss_dungbeetle_dingleberry", "enemy_miniboss_bee_charlie",
                    "enemy_miniboss_bee_betty", "enemybarrens_miniboss_arachnia",
                    "enemy_miniboss_beeswarm_leader", "enemybarrens_miniboss_grubzilla",
                    "enemy_miniboss_sporeswarm_leader", "enemy_miniboss_sporeswarm_follower",
                };
                int count = 0;
                foreach (string id in candidates)
                {
                    var e = FEntityManager.Get<EnemyEntity>(id);
                    if (e != null)
                    { MelonLogger.Msg($"  FOUND: '{id}'  BossType: {e.bossType}"); count++; }
                }
                MelonLogger.Msg($"[NimrodsSpawnMod] === DUMP END — {count} confirmed ===");
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[NimrodsSpawnMod] DumpMinibossIds: " + ex.Message);
            }
        }
    }
}