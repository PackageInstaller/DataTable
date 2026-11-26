using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustTable : TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>
{
	private Dictionary<int, int> m_DungeonIdToLevelMap;

	private Dictionary<int, List<int>> m_groupIdToDungeonList;

	private Dictionary<int, int> m_dungeonIdToEntrustId;

	private int m_lastEntrustId;

	protected override string tableName => "dungeon_entrust";

	protected override string fingerprint => "d0c897482c53977b6ba3d10db66eae38";

	protected override void ClearExtend()
	{
		m_DungeonIdToLevelMap = null;
		m_groupIdToDungeonList = null;
		m_dungeonIdToEntrustId = null;
		m_lastEntrustId = 0;
	}

	public static int GetLevelByDungeonId(int dungeonId)
	{
		TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().TryInit();
		int value = 0;
		TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().m_DungeonIdToLevelMap.TryGetValue(dungeonId, out value);
		return value;
	}

	public static List<int> GetDungeonListByGroupId(int groupId)
	{
		TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().TryInit();
		return TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().m_groupIdToDungeonList.GetValueOrDefault(groupId);
	}

	public static TDDungeonEntrust GetDataByDungeonId(int dungeonId)
	{
		TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().TryInit();
		return TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().m_dungeonIdToEntrustId.GetValueOrDefault(dungeonId));
	}

	public static int GetLastEntrustId()
	{
		TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().TryInit();
		return TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().m_lastEntrustId;
	}

	public static bool TryGetNextEntrustId(int entrustId, out int nextEntrustId)
	{
		nextEntrustId = 0;
		TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().TryInit();
		TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(entrustId);
		if (data == null)
		{
			return false;
		}
		List<int> dungeonListByGroupId = GetDungeonListByGroupId(data.groupId);
		if (dungeonListByGroupId == null || dungeonListByGroupId.Count == 0)
		{
			return false;
		}
		int sortId = data.sortId;
		int num = sortId;
		for (int i = 0; i < dungeonListByGroupId.Count; i++)
		{
			int num2 = dungeonListByGroupId.get_Item(i);
			int sortId2 = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(num2).sortId;
			if (sortId2 > sortId && (num == sortId || sortId2 < num))
			{
				num = sortId2;
				nextEntrustId = num2;
			}
		}
		if (num == sortId)
		{
			nextEntrustId = 0;
			return false;
		}
		return true;
	}

	private void TryInit()
	{
		if (m_DungeonIdToLevelMap != null)
		{
			return;
		}
		EnsureDataParsed();
		m_DungeonIdToLevelMap = new Dictionary<int, int>();
		m_groupIdToDungeonList = new Dictionary<int, List<int>>();
		m_dungeonIdToEntrustId = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDDungeonEntrust> item in TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance())
		{
			TDDungeonEntrust value = item.Value;
			int dungeonId = value.dungeonId;
			m_DungeonIdToLevelMap.TryAdd(dungeonId, value.id);
			m_dungeonIdToEntrustId.TryAdd(dungeonId, item.Key);
			if (!m_groupIdToDungeonList.TryGetValue(item.Value.groupId, out var value2))
			{
				value2 = new List<int>();
				m_groupIdToDungeonList.set_Item(item.Value.groupId, value2);
			}
			value2.Add(item.Key);
			m_lastEntrustId = Math.Max(m_lastEntrustId, item.Key);
		}
		foreach (KeyValuePair<int, List<int>> groupIdToDungeon in m_groupIdToDungeonList)
		{
			groupIdToDungeon.Value.Sort((int a, int b) => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(a).sortId - TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(b).sortId);
		}
	}

	public static int GetDungeonGroupNum()
	{
		TDDungeonEntrustTable instance = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance();
		instance.TryInit();
		int result = 4;
		if (instance.m_groupIdToDungeonList != null)
		{
			result = instance.m_groupIdToDungeonList.Keys.Count;
		}
		return result;
	}

	protected override TDDungeonEntrust OnGenData(TDDungeonEntrust data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(17)
		{
			{ "id", 0 },
			{ "subName", 1 },
			{ "name", 2 },
			{ "groupId", 3 },
			{ "sortId", 4 },
			{ "dungeonId", 5 },
			{ "mainReward", 6 },
			{ "rewardShow", 7 },
			{ "challengeReward", 8 },
			{ "starRewardShow1", 9 },
			{ "starRewardShow2", 10 },
			{ "starRewardShow3", 11 },
			{ "taskShow", 12 },
			{ "taskUnlock", 13 },
			{ "level", 14 },
			{ "dungeonTarget", 15 },
			{ "stamina", 16 }
		};
	}
}
