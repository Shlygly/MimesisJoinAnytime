using System;
using System.Collections.Generic;
using System.Text;
using Bifrost.Cooked;

namespace JoinAnytime.Helpers
{
    static internal class RoomTools
    {
        public static void MoveCurrentPlayerToSnapshot(SessionContext context)
        {
            VPlayer player = ReflectionTools.GetFieldOrProperty<VPlayer>(context, "_vPlayer");
            if (player == null)
                return;

            IVroom oldRoom = player.VRoom;
            int oldActorId = player.ObjectID;

            JoinAnytimeMod.Log($"Removing old player actor={oldActorId} room={oldRoom?.GetType().Name}");

            oldRoom?.PendRemovePlayer(oldActorId, backup: false, kill: false);
            context.CreatePlayerSnapshot(true);
        }

        public static string GetSceneNameFromDungeon(int dungeonMasterID)
        {
            DataManager dataman = ReflectionTools.GetFieldOrProperty<DataManager>(Hub.s, "dataman");

            DungeonMasterInfo dungeonInfo = dataman.ExcelDataManager.GetDungeonInfo(dungeonMasterID);
            if (dungeonInfo == null)
                return "";

            MapMasterInfo mapInfo = dataman.ExcelDataManager.GetMapInfo(dungeonInfo.MapID);
            return mapInfo?.SceneName ?? "";
        }

        public static IVroom GetActiveDungeonRoom()
        {
            VRoomManager vRoomManager = ReflectionTools.GetFieldOrProperty<VWorld>(Hub.s, "vworld").VRoomManager;
            return ReflectionTools.GetFieldOrProperty<Dictionary<long, IVroom>>(vRoomManager, "_vrooms").Values.FirstOrDefault((IVroom room) => room is DungeonRoom);
        }
    }
}
