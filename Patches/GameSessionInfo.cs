using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;

namespace JoinAnytime.Patches
{
    [HarmonyPatch(typeof(GameSessionInfo), nameof(GameSessionInfo.CanEnterSession))]
    internal static class GameSessionInfo_CanEnterSession
    {
        private static bool Prefix(ref GameSessionInfo __instance, ref bool __result)
        {
            VGameSessionState state = __instance.GameSessionState;
            if (LateJoinManager.IsStateAllowed(state))
            {
                __result = true;
                return false;
            }
            return true;
        }
    }
}
