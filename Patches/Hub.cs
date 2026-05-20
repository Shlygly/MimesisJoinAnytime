using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;

namespace JoinAnytime.Patches
{
    [HarmonyPatch(typeof(Hub), nameof(Hub.LoadScene), [typeof(string)])]
    internal static class Hub_LoadScene
    {
        private static void Prefix(string sceneName)
        {
            LateJoinManager.OnLoadScene(sceneName);
        }
    }
}
