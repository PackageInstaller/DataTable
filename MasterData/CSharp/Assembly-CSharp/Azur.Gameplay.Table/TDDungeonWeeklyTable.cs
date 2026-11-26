using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonWeeklyTable : TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>
{
	private Dictionary<int, int> m_dungeonIdToCfgId;

	protected override string tableName => "dungeon_weekly";

	protected override string fingerprint => "d60c3885bbae449e1b65b37c80eb550e";

	protected override void ClearExtend()
	{
		m_dungeonIdToCfgId?.Clear();
		m_dungeonIdToCfgId = null;
	}

	private void _TryInit()
	{
		if (m_dungeonIdToCfgId != null)
		{
			return;
		}
		EnsureDataParsed();
		m_dungeonIdToCfgId = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDDungeonWeekly> item in TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance())
		{
			TDDungeonWeekly value = item.Value;
			int key = item.Key;
			m_dungeonIdToCfgId.TryAdd(value.dungeonId, key);
		}
	}

	public static TDDungeonWeekly GetDataByDungeonId(int dungeonId)
	{
		TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance().m_dungeonIdToCfgId.GetValueOrDefault(dungeonId));
	}

	protected override TDDungeonWeekly OnGenData(TDDungeonWeekly data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(21)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "dungeongroup", 2 },
			{ "difficulty", 3 },
			{ "recommendedlevel", 4 },
			{ "weeklyicon", 5 },
			{ "bossIcon", 6 },
			{ "bossBg", 7 },
			{ "singleBg", 8 },
			{ "sortId", 9 },
			{ "dungeonId", 10 },
			{ "rewardShow", 11 },
			{ "challengeReward", 12 },
			{ "starRewardShow1", 13 },
			{ "starRewardShow2", 14 },
			{ "starRewardShow3", 15 },
			{ "taskUnlock", 16 },
			{ "stamina", 17 },
			{ "multBack", 18 },
			{ "multPic", 19 },
			{ "recruitPic", 20 }
		};
	}
}
