using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using EnemiesCanFlee.Buffs;

namespace EnemiesCanFlee.Common
{
    public class FleeGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        // =======================================================================================

        int slowUpdateTickTimer = 0;
        const int slowUpdateTicks = 30; // 60 ticks = 1 second

        bool IsSlowUpdateDone()
        {
            slowUpdateTickTimer++;
            if (slowUpdateTickTimer < slowUpdateTicks) return false;
            slowUpdateTickTimer = 0;
            return true;
        }

        public override void AI(NPC npc)
        {
            if (IsSlowUpdateDone())
                OnSlowUpdate(npc);
        }

        void OnSlowUpdate(NPC npc)
        {
            var config = Config.Instance;
            if (config == null) return;
            if (!config.FleeEnabled) return;
            if (IsMultiplayerClient) return;
            if (!IsValidEnemy(npc)) return;

            CheckKillCount(npc);
            CheckLowHP(npc);
        }

        // =======================================================================================

        bool IsMultiplayerClient => Main.netMode == NetmodeID.MultiplayerClient;

        bool IsValidEnemy(NPC npc)
        {
            if (IsBoss(npc)) return false;
            if (IsFriendly(npc)) return false;
            if (IsCritter(npc)) return false;
            if (IsAIStyleBlacklisted(npc)) return false;
            if (IsHostileEvent()) return false;
            if (IsEventEnemy(npc)) return false;
            return true;
        }

        bool IsBoss(NPC npc) => npc.boss;
        bool IsFriendly(NPC npc) => npc.friendly || npc.townNPC;
        bool IsCritter(NPC npc) => NPCID.Sets.CountsAsCritter[npc.type];

        bool IsAIStyleBlacklisted(NPC npc)
        {
            var config = BlacklistConfig.Instance;
            if (config == null) return false;
            return config.BlacklistedAIStyles.Contains(npc.aiStyle);
        }

        bool IsHostileEvent()
        {
            var config = EventsConfig.Instance;
            if (config == null) return true;
            if (!config.FleeDuringBloodMoon && Main.bloodMoon) return true;
            if (!config.FleeDuringEclipse && Main.eclipse) return true;
            if (!config.FleeDuringPumpkinMoon && Main.pumpkinMoon) return true;
            if (!config.FleeDuringFrostMoon && Main.snowMoon) return true;
            if (!config.FleeDuringLunarEvent && IsLunarEvent()) return true;
            return false;
        }

        bool IsLunarEvent()
        {
            foreach (var player in Main.player)
            {
                if (!IsAlive(player)) continue;

                if (player.ZoneTowerSolar ||
                    player.ZoneTowerVortex ||
                    player.ZoneTowerNebula ||
                    player.ZoneTowerStardust)
                    return true;
            }
            return false;
        }

        bool IsEventEnemy(NPC npc)
        {
            var config = EventsConfig.Instance;
            if (config == null) return true;
            if (!config.GoblinArmyEnemiesFlee && NPCID.Sets.BelongsToInvasionGoblinArmy[npc.type]) return true;
            if (!config.OldOnesArmyEnemiesFlee && NPCID.Sets.BelongsToInvasionOldOnesArmy[npc.type]) return true;
            if (!config.PirateEnemiesFlee && NPCID.Sets.BelongsToInvasionPirate[npc.type]) return true;
            if (!config.FrostLegionEnemiesFlee && NPCID.Sets.BelongsToInvasionFrostLegion[npc.type]) return true;
            if (!config.MartianMadnessEnemiesFlee && NPCID.Sets.BelongsToInvasionMartianMadness[npc.type]) return true;
            return false;
        }

        // =======================================================================================

        bool hasCheckedKillCount = false;

        void CheckKillCount(NPC npc)
        {
            var config = Config.Instance;
            if (config == null) return;
            if (!config.CheckKillCount) return;
            if (hasCheckedKillCount) return;

            foreach (var player in Main.player)
            {
                if (!HasDetected(npc, player)) continue;
                if (IsPlayerLowHP(player, config.PlayerLowHPPercent) && !config.FleeFromLowHPPlayers) continue;

                hasCheckedKillCount = true;
                int kill_count = GetKillCount(npc);

                float flee_chance = kill_count * config.FleeChanceEachKill;
                int min_chance = config.KillCountMinFleeChance;
                int max_chance = config.KillCountMaxFleeChance;
                flee_chance = MathHelper.Clamp(flee_chance, min_chance, max_chance);

                if (!Gamble(flee_chance)) break;

                Log($"{npc.FullName} realized the player's kill count");
                AddFleeDebuff(npc);
                break;
            }
        }

        // =======================================================================================

        bool hasCheckedLowHP = false;

        void CheckLowHP(NPC npc)
        {
            var config = Config.Instance;
            if (config == null) return;
            if (!config.CheckLowHP) return;
            if (hasCheckedLowHP) return;
            if (!IsNPCLowHP(npc, config.LowHPPercent)) return;

            foreach (var player in Main.player)
            {
                if (!HasDetected(npc, player)) continue;
                if (IsPlayerLowHP(player, config.PlayerLowHPPercent) && !config.FleeFromLowHPPlayers) continue;

                hasCheckedLowHP = true;
                if (!Gamble(config.LowHPFleeChance)) break;

                Log($"{npc.FullName} realized they have low HP");
                AddFleeDebuff(npc);
                break;
            }
        }

        // =======================================================================================

        void AddFleeDebuff(NPC npc)
        {
            var config = Config.Instance;
            if (config == null) return;
            if (!config.FleeEnabled) return;
            int tick_duration = config.FleeSeconds * 60;
            npc.AddBuff(ModContent.BuffType<FleeDebuff>(), tick_duration);
            npc.netUpdate = true; // synchronize with server

            if (IsFleeing(npc))
                Log($"{npc.FullName} received the Flee Debuff. Will flee if they have the right AI and not immune to Confused");
        }

        bool IsFleeing(NPC npc)
        {
            var config = Config.Instance;
            if (config == null) return false;
            if (!config.FleeEnabled) return false;
            return npc.HasBuff(ModContent.BuffType<FleeDebuff>());
        }

        public override bool PreAI(NPC npc)
        {
            if (!IsFleeing(npc)) return true;
            npc.confused = true;
            npc.TargetClosest(); // give neutral enemies a target to flee from (eg. green slime)
            return true;
        }

        // =======================================================================================

        bool IsAlive(Player player) => player.active && !player.dead && !player.ghost;

        bool IsInRange(NPC npc, Player player, float range) => Vector2.DistanceSquared(npc.Center, player.Center) <= range * range;

        bool CanSee(NPC npc, Player player)
        {
            var config = Config.Instance;
            if (config == null) return true;
            if (!config.NeedLineOfSight) return true;
            return Collision.CanHit(npc.Top, npc.width, 1, player.Top, player.width, 1) ||
                Collision.CanHit(npc.Center, 1, 1, player.Center, 1, 1) ||
                Collision.CanHit(npc.Bottom, npc.width, 1, player.Bottom, player.width, 1);
        }

        bool HasDetected(NPC npc, Player player)
        {
            var config = Config.Instance;
            if (config == null) return false;
            if (!IsAlive(player)) return false;
            if (!IsInRange(npc, player, config.DetectionRange)) return false;
            if (!CanSee(npc, player)) return false;
            return true;
        }

        bool TryGetBannerID(NPC npc, out int banner_id)
        {
            banner_id = Item.NPCtoBanner(npc.BannerID());
            if (banner_id <= 0 || banner_id >= NPC.killCount.Length) return false;
            return true;
        }

        int GetKillCount(NPC npc)
        {
            if (!TryGetBannerID(npc, out var banner_id)) return 0;
            return NPC.killCount[banner_id];
        }

        float GetNPCHPPercent(NPC npc)
        {
            if (npc.lifeMax <= 0) return 0;
            return (float)npc.life / npc.lifeMax * 100;
        }

        bool IsNPCLowHP(NPC npc, float percent_threshold) => GetNPCHPPercent(npc) <= percent_threshold;

        float GetPlayerHPPercent(Player player)
        {
            if (player.statLifeMax2 <= 0) return 0;
            return (float)player.statLife / player.statLifeMax2 * 100;
        }

        bool IsPlayerLowHP(Player player, float percent_threshold) => GetPlayerHPPercent(player) <= percent_threshold;

        bool Gamble(float percent)
        {
            if (percent <= 0f) return false;
            if (percent >= 100f) return true;
            return Main.rand.NextFloat(100f) < percent;
        }

        void Log(string msg)
        {
            var config = Config.Instance;
            if (config == null) return;
            if (!config.Debug) return;
            Mod.Logger.Info($"[Flee Mod] {msg}");
        }
    }
}