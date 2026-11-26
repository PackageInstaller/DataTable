using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.DungeonEntrust;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustRewardTable : TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>
{
	public struct DungeonEntrustRewardKey : IEquatable<DungeonEntrustRewardKey>
	{
		public int Type;

		public int GroupId;

		public bool Equals(DungeonEntrustRewardKey other)
		{
			if (Type == other.Type)
			{
				return GroupId == other.GroupId;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is DungeonEntrustRewardKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Type, GroupId);
		}
	}

	private List<int> m_mainStroyEntrustGroupIdList;

	private Dictionary<DungeonEntrustRewardKey, List<TDDungeonEntrustReward>> m_dungeonEntrustRewardDict;

	protected override string tableName => "dungeon_entrust_reward";

	protected override string fingerprint => "16a3f3a6bcf47a290acba3c225a6774c";

	public static List<int> TryGetMainStoryGroupIdList()
	{
		TDDungeonEntrustRewardTable instance = TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance();
		instance.TryInit();
		return instance.m_mainStroyEntrustGroupIdList;
	}

	public static int GeEntrustMaxStarByGroupId(EDungeonEntrustEntranceType type, int groupId)
	{
		List<TDDungeonEntrustReward> infoByTypeAndGroup = GetInfoByTypeAndGroup((int)type, groupId);
		if (infoByTypeAndGroup.Count == 0)
		{
			return 0;
		}
		return infoByTypeAndGroup.get_Item(infoByTypeAndGroup.Count - 1).starNum;
	}

	public static List<TDDungeonEntrustReward> GetInfoByTypeAndGroup(int type, int groupId)
	{
		TDDungeonEntrustRewardTable instance = TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance();
		instance.TryInit();
		DungeonEntrustRewardKey key = new DungeonEntrustRewardKey
		{
			Type = type,
			GroupId = groupId
		};
		if (instance.m_dungeonEntrustRewardDict.TryGetValue(key, out var value))
		{
			return value;
		}
		return new List<TDDungeonEntrustReward>();
	}

	private void TryInit()
	{
		if (m_dungeonEntrustRewardDict != null && m_mainStroyEntrustGroupIdList != null)
		{
			return;
		}
		EnsureDataParsed();
		m_mainStroyEntrustGroupIdList = new List<int>();
		m_dungeonEntrustRewardDict = new Dictionary<DungeonEntrustRewardKey, List<TDDungeonEntrustReward>>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDDungeonEntrustReward value = tableEnumerator.Current.Value;
			if (value != null)
			{
				if (!m_mainStroyEntrustGroupIdList.Contains(value.dungeonEntrustGroup) && value.dungeonEntrustGroup > 0 && value.dungeonEntrustType == 1)
				{
					m_mainStroyEntrustGroupIdList.Add(value.dungeonEntrustGroup);
				}
				DungeonEntrustRewardKey key = new DungeonEntrustRewardKey
				{
					Type = value.dungeonEntrustType,
					GroupId = value.dungeonEntrustGroup
				};
				if (!m_dungeonEntrustRewardDict.ContainsKey(key))
				{
					m_dungeonEntrustRewardDict.Add(key, new List<TDDungeonEntrustReward>());
					m_dungeonEntrustRewardDict.get_Item(key).Add(value);
				}
				else
				{
					m_dungeonEntrustRewardDict.get_Item(key).Add(value);
				}
			}
		}
	}

	protected override void ClearExtend()
	{
		m_mainStroyEntrustGroupIdList?.Clear();
		m_mainStroyEntrustGroupIdList = null;
		m_dungeonEntrustRewardDict?.Clear();
		m_dungeonEntrustRewardDict = null;
	}

	protected override TDDungeonEntrustReward OnGenData(TDDungeonEntrustReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "starNum", 1 },
			{ "reward", 2 },
			{ "dungeonEntrustType", 3 },
			{ "dungeonEntrustGroup", 4 },
			{ "timelimit", 5 }
		};
	}
}
