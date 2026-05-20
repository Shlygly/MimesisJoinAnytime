using HarmonyLib;
using JoinAnytime.Helpers;

namespace JoinAnytime.Patches
{
    [HarmonyPatch(typeof(MaintenanceScene), "Start")]
    internal static class MaintenanceScene_Start
    {
        private static void Postfix()
        {
            LateJoinManager.OnMaintenanceSceneStart();
        }
    }
}