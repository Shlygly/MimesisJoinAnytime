using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using JoinAnytime.Helpers;
using ReluNetwork.ConstEnum;
using ReluProtocol;
using ReluProtocol.C2S;

namespace JoinAnytime.Patches
{

    [HarmonyPatch(typeof(NetworkManagerV2), nameof(NetworkManagerV2.OnRecvPacket), new[] { typeof(IMsg) })]
    internal static class NetworkManagerV2_OnRecvPacket
    {
        private static bool Prefix(IMsg msg)
        {
            return LateJoinManager.OnClientPacket(msg);
        }
    }
}
