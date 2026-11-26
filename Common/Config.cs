using System.ComponentModel;
using Terraria.ModLoader;
using System.Collections.Generic;
using Terraria.ModLoader.Config;

namespace EnemiesCanFlee.Common
{
    public class Config : ModConfig
    {
        public static Config Instance;
        public override void OnLoaded() => Instance = this;

        public override ConfigScope Mode => ConfigScope.ServerSide;

        // =======================================================================================

        [Header("$Mods.EnemiesCanFlee.Configs.Config.FleeEnabled.Header")]
        [DefaultValue(true)]
        public bool FleeEnabled;

        [DefaultValue(600)]
        public int FleeSeconds;

        [DefaultValue(800)]
        [Range(0, 999999)]
        public int DetectionRange;

        [DefaultValue(false)]
        public bool NeedLineOfSight;

        [DefaultValue(false)]
        public bool FleeFromLowHPPlayers;

        [DefaultValue(25)]
        [Range(0, 100)]
        [Slider]
        public int PlayerLowHPPercent;

        // =======================================================================================

        [Header("$Mods.EnemiesCanFlee.Configs.Config.CheckKillCount.Header")]
        [DefaultValue(true)]
        public bool CheckKillCount;

        [DefaultValue(0.5f)]
        [Range(0f, 100f)]
        public float FleeChanceEachKill;

        [DefaultValue(0)]
        [Range(0, 100)]
        [Slider]
        public int KillCountMinFleeChance;

        [DefaultValue(100)]
        [Range(0, 100)]
        [Slider]
        public int KillCountMaxFleeChance;

        // =======================================================================================

        [Header("$Mods.EnemiesCanFlee.Configs.Config.CheckLowHP.Header")]
        [DefaultValue(true)]
        public bool CheckLowHP;

        [DefaultValue(40)]
        [Range(0, 100)]
        [Slider]
        public int LowHPPercent;

        [DefaultValue(100)]
        [Range(0, 100)]
        [Slider]
        public int LowHPFleeChance;

        // =======================================================================================

        [Header("$Mods.EnemiesCanFlee.Configs.Config.Debug.Header")]
        [DefaultValue(true)]
        public bool Debug;
    }
}