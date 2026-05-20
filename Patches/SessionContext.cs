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
    [HarmonyPatch(typeof(SessionContext), nameof(SessionContext.Login))]
    internal static class SessionContext_Login
    {
        private static void Postfix(SessionContext __instance)
        {
            LateJoinManager.OnServerLogin(__instance);
        }
    }
}
