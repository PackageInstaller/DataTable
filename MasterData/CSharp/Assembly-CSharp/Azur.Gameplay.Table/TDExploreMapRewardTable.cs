using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDExploreMapRewardTable : TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>
{
	private readonly Dictionary<int, List<TDExploreMapReward>> m_rewardsByGroupId = new Dictionary<int, List<TDExploreMapReward>>();

	protected override string tableName => "explore_map_reward";

	protected override string fingerprint => "bdcbe3e25eff3b084e690e3089b7da28";

	protected override void ClearExtend()
	{
		m_rewardsByGroupId.Clear();
	}

	protected override void CompleteRowAdd(TDExploreMapReward tdData)
	{
		if (!m_rewardsByGroupId.TryGetValue(tdData.exploreGroupId, out var value))
		{
			value = new List<TDExploreMapReward>();
			m_rewardsByGroupId.Add(tdData.exploreGroupId, value);
		}
		if (!value.Contains(tdData))
		{
			value.Add(tdData);
		}
	}

	public static List<TDExploreMapReward> GetRewardsByMapId(int mapId)
	{
		TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().EnsureDataParsed();
		List<TDExploreMapReward> list = new List<TDExploreMapReward>();
		foreach (int item in TDExploreMapGroupTable.GetGroupIdsByMapId(mapId))
		{
			if (TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetInstance().m_rewardsByGroupId.TryGetValue(item, out var value))
			{
				list.AddRange(value);
			}
		}
		list.Sort((TDExploreMapReward a, TDExploreMapReward b) => a.exploreLevel.CompareTo(b.exploreLevel));
		return list;
	}

	public static int GetNextLevelUpExpByMapId(int mapId, int currentLevel, int defaultValue = 0)
	{
		List<TDExploreMapReward> rewardsByMapId = GetRewardsByMapId(mapId);
		foreach (TDExploreMapReward item in rewardsByMapId)
		{
			if (item.exploreLevel == currentLevel + 1)
			{
				return item.levelUpExp;
			}
		}
		foreach (TDExploreMapReward item2 in rewardsByMapId)
		{
			if (item2.exploreLevel > currentLevel)
			{
				return item2.levelUpExp;
			}
		}
		return defaultValue;
	}

	protected override TDExploreMapReward OnGenData(TDExploreMapReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "exploreLevel", 1 },
			{ "mapId", 2 },
			{ "reward", 3 },
			{ "exploreGroupId", 4 },
			{ "levelUpExp", 5 },
			{ "scan", 6 },
			{ "systemUnlock", 7 },
			{ "systemUnlockText", 8 },
			{ "systemUnlockIcon", 9 }
		};
	}
}
