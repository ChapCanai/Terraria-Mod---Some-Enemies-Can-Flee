using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;
using EnemiesCanFlee.Buffs;

namespace EnemiesCanFlee.Common
{
    public class FleeSystem : ModSystem
    {
        MethodInfo GetMethod(string method_name)
        {
            return typeof(Main).GetMethod(
                method_name,
                BindingFlags.NonPublic | BindingFlags.Instance
            );
        }

        // =======================================================================================

        ILHook confusedVisualHook;

        public override void Load()
        {
            var method = GetMethod("DrawNPCDirect_Inner");

            if (method == null)
            {
                Mod.Logger.Error("Could not find DrawNPCDirect_Inner");
                return;
            }

            confusedVisualHook = new(method, HideFleeConfusedVisual);
        }

        public override void Unload()
        {
            confusedVisualHook?.Dispose();
            confusedVisualHook = null;
        }

        // =======================================================================================

        void HideFleeConfusedVisual(ILContext il)
        {
            ILCursor cursor = new(il);

            bool found = cursor.TryGotoNext(
                MoveType.After,
                i => i.MatchLdarg(2),
                i => i.MatchLdfld<NPC>(nameof(NPC.confused))
            );

            if (!found)
            {
                Mod.Logger.Error("Could not find NPC confused visual check");
                MonoModHooks.DumpIL(Mod, il);
                return;
            }

            cursor.Emit(OpCodes.Ldarg_2);
            // modify the condition to check no flee debuff
            cursor.EmitDelegate((bool confused, NPC npc) =>
            {
                return confused &&
                    !npc.HasBuff(ModContent.BuffType<FleeDebuff>());
            });

            Mod.Logger.Info("Fleeing NPC confused visual disabled");
        }
    }
}