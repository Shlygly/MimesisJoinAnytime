using System.Collections;
using JoinAnytime.Enums;
using JoinAnytime.Helpers;
using ReluNetwork.ConstEnum;
using ReluProtocol;
using ReluProtocol.C2S;
using UnityEngine;

namespace JoinAnytime
{
    internal static class LateJoinManager
    {
        public static bool IsStateAllowed(VGameSessionState state)
        {
            return state == VGameSessionState.PreGame && Preferences.AllowPreGame.Value
                || state == VGameSessionState.OnPlaying && Preferences.AllowOnPlaying.Value
                || state == VGameSessionState.EndGame && Preferences.AllowEndGame.Value
                || state == VGameSessionState.DeathMatch && Preferences.AllowDeathMatch.Value;
        }

        public static void OnServerLogin(SessionContext context)
        {
            Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");
            if (pdata?.ClientMode != NetworkClientMode.Host)
                return;

            if (pdata.main is not GamePlayScene gps)
                return;

            if (!IsStateAllowed(VGameSessionState.OnPlaying))
                return;

            JoinAnytimeMod.Log($"Login while OnPlaying: uid={context.GetPlayerUID()} dungeon={gps.DungeonMasterID} seed={gps.RandDungeonSeed}");

            NetworkTools.SendOnPlayingStateToClient(context);
        }

        public static void OnServerPlayerCreated(VPlayer player)
        {
            var pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");

            if (pdata?.ClientMode != NetworkClientMode.Host || player.IsHost)
                return;

            JoinAnytimeMod.Log($"VPlayer ctor: UID={player.UID} room={player.VRoom?.GetType().Name} main={pdata.main?.GetType().Name}");

            if (pdata.main is InTramWaitingScene &&
                player.VRoom is MaintenanceRoom &&
                IsStateAllowed(VGameSessionState.PreGame))
            {
                JoinAnytimeMod.Log($"Join PreGame detected, sending EnableWaitingRoomSig to UID={player.UID}");
                player.SendToMe(new EnableWaitingRoomSig());
                return;
            }

            if (pdata.main is GamePlayScene &&
                player.VRoom is MaintenanceRoom &&
                IsStateAllowed(VGameSessionState.OnPlaying))
                NetworkTools.SendOnPlayingStateToClient(player);
        }

        public static bool OnClientPacket(IMsg msg)
        {
            Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");

            switch (msg)
            {
                case AllMemberEnterRoomSig all:
                    if (ShouldIgnoreEarlyGameAllMemberEnterRoomSig(pdata, all))
                        return false;
                    break;

                case EnableWaitingRoomSig:
                    if (pdata?.ClientMode != NetworkClientMode.Participant)
                        return true;

                    JoinAnytimeMod.Log($"PreGame signal received. main={pdata.main?.GetType().Name ?? "null"}");

                    JoinAnytimeMod.RedirectState = LateJoinRedirectState.PendingWaitingRoomRedirect;
                    JoinAnytimeMod.PendingSceneName = "InTramWaitingScene";

                    if (pdata.main is MaintenanceScene)
                    {
                        JoinAnytimeMod.RedirectState = LateJoinRedirectState.None;
                        Hub.LoadScene("InTramWaitingScene");
                    }
                    break;

                case StartGameSig startGameSig:
                    pdata.dungeonMasterID = startGameSig.selectedDungeonMasterID;
                    pdata.randDungeonSeed = startGameSig.randDungeonSeed;

                    JoinAnytimeMod.Log($"StartGameSig: dungeon={pdata.dungeonMasterID} seed={pdata.randDungeonSeed}");
                    break;

                case CompleteMakingRoomSig completeSig:
                    pdata.completeMakingRoomSig = completeSig;

                    if (completeSig.nextRoomInfo.roomMasterID != 0)
                        pdata.dungeonMasterID = completeSig.nextRoomInfo.roomMasterID;

                    string sceneName = RoomTools.GetSceneNameFromDungeon(pdata.dungeonMasterID);

                    JoinAnytimeMod.Log($"CompleteMakingRoomSig: roomUID={completeSig.nextRoomInfo.roomUID}, scene={sceneName}, main={pdata.main?.GetType().Name ?? "null"}");

                    JoinAnytimeMod.PendingSceneName = sceneName;

                    if (pdata.ClientMode == NetworkClientMode.Participant)
                    {
                        if (pdata.main is MaintenanceScene && !string.IsNullOrEmpty(sceneName))
                        {
                            JoinAnytimeMod.Log($"Redirect now -> {sceneName}");
                            JoinAnytimeMod.RedirectState = LateJoinRedirectState.EnteringDungeon;
                            Hub.LoadScene(sceneName);
                        }
                        else
                        {
                            JoinAnytimeMod.RedirectState = LateJoinRedirectState.PendingDungeonRedirect;
                        }
                    }
                    break;
            }

            return true;
        }

        private static bool ShouldIgnoreEarlyGameAllMemberEnterRoomSig(Hub.PersistentData pdata, AllMemberEnterRoomSig sig)
        {
            if (pdata?.ClientMode != NetworkClientMode.Participant)
                return false;

            if (pdata.main is not GamePlayScene)
                return false;

            bool enteringCompleteAll =
                ReflectionTools.GetFieldOrProperty<bool>(pdata.main, "EnteringCompleteAll");

            if (enteringCompleteAll)
                return false;

            if (JoinAnytimeMod.RedirectState != LateJoinRedirectState.EnteringDungeon)
                return false;

            bool hasArriveCutscene =
                sig.enterCutsceneNames != null &&
                sig.enterCutsceneNames.Contains("ArriveCutScene");

            if (hasArriveCutscene)
            {
                JoinAnytimeMod.RedirectState = LateJoinRedirectState.None;
                JoinAnytimeMod.PendingSceneName = "";
                return false;
            }

            JoinAnytimeMod.Log($"Ignoring early AllMemberEnterRoomSig names={string.Join(",", sig.enterCutsceneNames ?? new List<string>())}");

            return true;
        }

        public static void OnLoadScene(string sceneName)
        {
            if (JoinAnytimeMod.RedirectState == LateJoinRedirectState.None)
                return;

            if (JoinAnytimeMod.RedirectState == LateJoinRedirectState.EnteringDungeon &&
                sceneName == JoinAnytimeMod.PendingSceneName)
                return;

            if (sceneName != JoinAnytimeMod.PendingSceneName)
            {
                JoinAnytimeMod.RedirectState = LateJoinRedirectState.None;
                JoinAnytimeMod.PendingSceneName = "";
            }
        }

        public static void OnMaintenanceSceneStart()
        {
            Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");
            if (pdata == null)
                return;

            if (JoinAnytimeMod.RedirectState == LateJoinRedirectState.PendingWaitingRoomRedirect)
            {
                JoinAnytimeMod.Log("Pending PreGame redirect -> InTramWaitingScene");

                JoinAnytimeMod.RedirectState = LateJoinRedirectState.None;
                Hub.LoadScene("InTramWaitingScene");
            }
            else if (JoinAnytimeMod.RedirectState == LateJoinRedirectState.PendingDungeonRedirect)
            {
                if (string.IsNullOrEmpty(JoinAnytimeMod.PendingSceneName))
                    return;

                JoinAnytimeMod.Log($"Pending in-game redirect -> {JoinAnytimeMod.PendingSceneName}");

                JoinAnytimeMod.RedirectState = LateJoinRedirectState.EnteringDungeon;
                Hub.LoadScene(JoinAnytimeMod.PendingSceneName);
            }
        }

        private static bool voiceCheckRunning;
        public static void EnsureVoiceConnected(VoiceManager voiceManager, VoiceMode mode)
        {
            if (voiceCheckRunning)
                return;

            Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");
            if (pdata == null)
                return;

            bool modeAllowed = mode switch
            {
                VoiceMode.PreGame => Preferences.AllowPreGame.Value || Preferences.AllowEndGame.Value,
                VoiceMode.Player => Preferences.AllowOnPlaying.Value || Preferences.AllowDeathMatch.Value,
                _ => false
            };
            if (!modeAllowed)
                return;

            if (pdata.ClientMode != NetworkClientMode.Participant)
                return;

            bool sceneAllowed = pdata.main switch
            {
                InTramWaitingScene => Preferences.AllowPreGame.Value || Preferences.AllowEndGame.Value,
                GamePlayScene => Preferences.AllowOnPlaying.Value,
                DeathMatchScene => Preferences.AllowDeathMatch.Value,
                _ => false
            };
            if (!sceneAllowed)
                return;

            if (voiceManager.IsConnected())
                return;

            JoinAnytimeMod.Log($"Voice connect fix: addr={pdata.GameServerAddressOrSteamId} relay={pdata.WithRelay}");

            IEnumerator connectDelayed(VoiceManager voice)
            {
                voiceCheckRunning = true;

                yield return new WaitForSeconds(0.5f);

                Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");
                if (pdata != null && voice != null && !voice.IsConnected())
                {
                    voice.TryRecoverMicrophone();
                    voice.ConnectVoiceChat(pdata.GameServerAddressOrSteamId, pdata.WithRelay);
                }

                yield return new WaitForSeconds(2f);
                voiceCheckRunning = false;
            }

            voiceManager.StartCoroutine(connectDelayed(voiceManager));
        }

        public static void OnServerEnterWaitingRoom(SessionContext context)
        {
            if (context == null || !context.ExistPlayer())
                return;

            Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");

            if (context.GetVRoomType() == VRoomType.Maintenance &&
                pdata?.main is InTramWaitingScene)
            {
                JoinAnytimeMod.Log("Moving player snapshot Maintenance -> Waiting");

                RoomTools.MoveCurrentPlayerToSnapshot(context);
            }
        }

        public static void OnServerEnterDungeon(SessionContext context, long roomUID)
        {
            if (context == null || !context.ExistPlayer())
                return;

            Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");

            if (context.GetVRoomType() == VRoomType.Maintenance &&
                pdata?.main is GamePlayScene)
            {
                JoinAnytimeMod.Log($"Moving player snapshot Maintenance -> Dungeon, roomUID={roomUID}");

                RoomTools.MoveCurrentPlayerToSnapshot(context);
            }
        }
    }
}
