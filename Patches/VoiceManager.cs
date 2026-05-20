
using System.Collections;
using HarmonyLib;
using JoinAnytime.Helpers;
using Mimic.Voice;
using Mimic.Voice.SpeechSystem;
using MoreMountains.Tools;
using ReluNetwork.ConstEnum;
using UnityEngine;

namespace JoinAnytime.Patches
{
    [HarmonyPatch(typeof(VoiceManager), nameof(VoiceManager.SetVoiceMode))]
    internal static class VoiceManager_SetVoiceMode
    {
        private static void Postfix(VoiceManager __instance, VoiceMode voiceMode)
        {
            LateJoinManager.EnsureVoiceConnected(__instance, voiceMode);
        }
    }
}