using System.ComponentModel;
using Terraria.ModLoader;
using System.Collections.Generic;
using Terraria.ModLoader.Config;

namespace EnemiesCanFlee.Common
{
    public class BlacklistConfig : ModConfig
    {
        public static BlacklistConfig Instance;
        public override void OnLoaded() => Instance = this;

        public override ConfigScope Mode => ConfigScope.ServerSide;

        // =======================================================================================

        [Header("$Mods.EnemiesCanFlee.Configs.BlacklistConfig.BlacklistedAIStyles.Header")]
        [DefaultListValue(8)]
        public List<int> BlacklistedAIStyles = new() { 8, 97 };

        public override ModConfig Clone()
        {
            var clone = (BlacklistConfig)MemberwiseClone();
            clone.BlacklistedAIStyles = new(BlacklistedAIStyles);
            return clone;
        }
    }
}