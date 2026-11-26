using System.ComponentModel;
using Terraria.ModLoader;
using System.Collections.Generic;
using Terraria.ModLoader.Config;

namespace EnemiesCanFlee.Common
{
    public class EventsConfig : ModConfig
    {
        public static EventsConfig Instance;
        public override void OnLoaded() => Instance = this;

        public override ConfigScope Mode => ConfigScope.ServerSide;

        // =======================================================================================

        [Header("$Mods.EnemiesCanFlee.Configs.EventsConfig.FleeDuringBloodMoon.Header")]
        [DefaultValue(false)]
        public bool FleeDuringBloodMoon;
        [DefaultValue(false)]
        public bool FleeDuringEclipse;
        [DefaultValue(false)]
        public bool FleeDuringPumpkinMoon;
        [DefaultValue(false)]
        public bool FleeDuringFrostMoon;
        [DefaultValue(false)]
        public bool FleeDuringLunarEvent;

        // =======================================================================================

        [Header("$Mods.EnemiesCanFlee.Configs.EventsConfig.GoblinArmyEnemiesFlee.Header")]
        [DefaultValue(false)]
        public bool GoblinArmyEnemiesFlee;
        [DefaultValue(false)]
        public bool OldOnesArmyEnemiesFlee;
        [DefaultValue(false)]
        public bool PirateEnemiesFlee;
        [DefaultValue(false)]
        public bool FrostLegionEnemiesFlee;
        [DefaultValue(false)]
        public bool MartianMadnessEnemiesFlee;
    }
}