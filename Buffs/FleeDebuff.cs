using Terraria;
using Terraria.ModLoader;

namespace EnemiesCanFlee.Buffs
{
    public class FleeDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = false;
            Main.buffNoSave[Type] = true;
        }
    }
}