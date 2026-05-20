using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using JoinAnytime.Helpers;

namespace JoinAnytime.Patches
{
    [HarmonyPatch(typeof(VRoomManager), nameof(VRoomManager.EnterWaitingRoom))]
    internal static class VRoomManager_EnterWaitingRoom
    {
        private static void Prefix(SessionContext context, int hashCode)
        {
            LateJoinManager.OnServerEnterWaitingRoom(context);
        }
    }

    [HarmonyPatch(typeof(VRoomManager), nameof(VRoomManager.EnterDungeon))]
    internal static class VRoomManager_EnterDungeon
    {
        private static void Prefix(SessionContext context, int hashCode, long roomUID)
        {
            LateJoinManager.OnServerEnterDungeon(context, roomUID);
        }
    }
}
