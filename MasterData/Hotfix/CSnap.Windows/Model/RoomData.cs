using System.Collections.Generic;
using CustomGamePlay;
using ProtoObject;

namespace Model;

public struct RoomData
{
	public uint roomId;

	public E_Battle_Room_Type type;

	public E_Room_Match_Type matchType;

	public int mapId;

	public int mapCfgId;

	public int modeId;

	public int lobbyModeId;

	public int modeParam;

	public int stageId;

	public string roomName;

	public Dictionary<int, RoomUserData> roomUsers;

	public Dictionary<int, RoomUserData> roomWatchers;

	public Dictionary<int, int> roomSetting;

	public E_Battle_Room_State state;

	public int curUserNum;

	public int maxUserNum;

	public int realUserNum;

	public bool canWatch;

	public int curWatcherNum;

	public int maxWatcherNum;

	public RoomData(GameBattleRoom room)
	{
		roomId = room.RoomId;
		type = (E_Battle_Room_Type)room.BattleType;
		matchType = (E_Room_Match_Type)room.RoomType;
		mapId = room.MapId;
		mapCfgId = LevelUtils.GetSceneIdByIdMS(room.MapId);
		modeId = LevelUtils.GetModeIdByIdMS(room.MapId);
		lobbyModeId = room.LobbyModeId;
		modeParam = room.ModeParam;
		stageId = room.MapGroupId;
		roomName = room.RoomName;
		roomUsers = new Dictionary<int, RoomUserData>();
		curUserNum = 0;
		realUserNum = 0;
		for (int i = 0; i < room.AllUsers.Count; i++)
		{
			UserBattleShowInfo userBattleShowInfo = room.AllUsers.get_Item(i);
			if (userBattleShowInfo.UserBaseSimpleShow != null)
			{
				RoomUserData value = new RoomUserData(userBattleShowInfo, watcher: false);
				roomUsers.Add(i, value);
				curUserNum++;
				if (!userBattleShowInfo.IsAi)
				{
					realUserNum++;
				}
			}
			else
			{
				roomUsers.Add(i, default);
			}
		}
		maxUserNum = room.AllUsers.Count;
		roomWatchers = new Dictionary<int, RoomUserData>();
		curWatcherNum = 0;
		for (int j = 0; j < room.AllSpectator.Count; j++)
		{
			UserBattleShowInfo userBattleShowInfo2 = room.AllSpectator.get_Item(j);
			if (userBattleShowInfo2.UserBaseSimpleShow != null)
			{
				RoomUserData value2 = new RoomUserData(userBattleShowInfo2, watcher: true);
				roomWatchers.Add(j, value2);
				curWatcherNum++;
			}
			else
			{
				roomWatchers.Add(j, default);
			}
		}
		maxWatcherNum = room.AllSpectator.Count;
		roomSetting = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in room.Setting)
		{
			if (item.Value == 1)
			{
				roomSetting.Add(item.Key, 1);
			}
		}
		state = (E_Battle_Room_State)room.RoomState;
		canWatch = room.Setting.ContainsKey(5) && room.Setting.get_Item(5) == 1;
	}

	public RoomData(GameBattleRoomOverview room)
	{
		roomId = room.RoomId;
		type = (E_Battle_Room_Type)room.BattleType;
		matchType = (E_Room_Match_Type)room.RoomType;
		mapId = room.MapId;
		mapCfgId = LevelUtils.GetSceneIdByIdMS(room.MapId);
		modeId = LevelUtils.GetModeIdByIdMS(room.MapId);
		lobbyModeId = room.LobbyModeId;
		modeParam = 0;
		stageId = 0;
		roomName = room.RoomName;
		roomUsers = new Dictionary<int, RoomUserData>();
		roomWatchers = new Dictionary<int, RoomUserData>();
		roomSetting = new Dictionary<int, int>();
		state = (E_Battle_Room_State)room.RoomState;
		curUserNum = room.Count;
		maxUserNum = room.CountLimit;
		curWatcherNum = room.SpectatorCount;
		maxWatcherNum = room.SpectatorLimit;
		realUserNum = room.Count;
		roomSetting = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in room.Setting)
		{
			if (item.Value == 1)
			{
				roomSetting.Add(item.Key, 1);
			}
		}
		canWatch = room.Setting.ContainsKey(5) && room.Setting.get_Item(5) == 1;
	}
}
