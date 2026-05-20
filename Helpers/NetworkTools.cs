using System;
using ReluProtocol;
using ReluProtocol.C2S;

namespace JoinAnytime.Helpers
{
    static internal class NetworkTools
    {
        public static void SendOnPlayingStateToClient(VPlayer player)
        {
            SendOnPlayingState(
                uid: player.UID,
                send: msg => player.SendToMe(msg)
            );
        }

        public static void SendOnPlayingStateToClient(SessionContext context)
        {
            SendOnPlayingState(
                uid: context.GetPlayerUID(),
                send: msg => context.Send(msg)
            );
        }

        private static void SendOnPlayingState(long uid, Action<IMsg> send)
        {
            Hub.PersistentData pdata = ReflectionTools.GetFieldOrProperty<Hub.PersistentData>(Hub.s, "pdata");

            if (pdata?.main is not GamePlayScene gps)
                return;

            IVroom dungeonRoom = RoomTools.GetActiveDungeonRoom();
            if (dungeonRoom == null)
            {
                JoinAnytimeMod.Log("SendOnPlayingStateToClient failed: no active DungeonRoom.");
                return;
            }

            JoinAnytimeMod.Log(
                $"Sending OnPlaying state to UID={uid}: dungeon={gps.DungeonMasterID}, seed={gps.RandDungeonSeed}, roomUID={dungeonRoom.RoomID}"
            );

            send(new StartGameSig
            {
                selectedDungeonMasterID = gps.DungeonMasterID,
                randDungeonSeed = gps.RandDungeonSeed
            });

            send(new CompleteMakingRoomSig
            {
                nextRoomInfo = new RoomInfo
                {
                    roomType = VRoomType.Game,
                    roomMasterID = gps.DungeonMasterID,
                    roomUID = dungeonRoom.RoomID,
                }
            });
        }
    }
}
