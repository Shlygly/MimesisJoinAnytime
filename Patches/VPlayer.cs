using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using JoinAnytime.Helpers;
using ReluNetwork.ConstEnum;
using ReluProtocol;
using ReluProtocol.C2S;
using ReluProtocol.Enum;

namespace JoinAnytime.Patches
{
    [HarmonyPatch]
    internal static class VPlayer_Ctor
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Constructor(
                typeof(VPlayer),
                new[]
                {
                    typeof(SessionContext),
                    typeof(int),
                    typeof(int),
                    typeof(bool),
                    typeof(string),
                    typeof(string),
                    typeof(PosWithRot),
                    typeof(bool),
                    typeof(IVroom),
                    typeof(ReasonOfSpawn)
                }
            );
        }

        private static void Postfix(VPlayer __instance)
        {
            LateJoinManager.OnServerPlayerCreated( __instance );
        }
    }
}
