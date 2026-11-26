using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonCrisiscrusadeTable : TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>
{
	private Dictionary<int, int> m_dungeonIdToCfgId;

	protected override string tableName => "dungeon_crisiscrusade";

	protected override string fingerprint => "dc0cdad9617c2051ccae9a1b7ed6e1a2";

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
		foreach (KeyValuePair<int, TDDungeonCrisiscrusade> item in TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance())
		{
			m_dungeonIdToCfgId.TryAdd(item.Value.dungeonId, item.Key);
		}
	}

	public static TDDungeonCrisiscrusade GetDataByDungeonId(int dungeonId)
	{
		TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance().m_dungeonIdToCfgId.GetValueOrDefault(dungeonId));
	}

	protected override TDDungeonCrisiscrusade OnGenData(TDDungeonCrisiscrusade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(28)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "difftype", 2 },
			{ "difficulty", 3 },
			{ "recommendedlevel", 4 },
			{ "recommendedelement", 5 },
			{ "recruitPic", 6 },
			{ "recruitBg", 7 },
			{ "bossPic", 8 },
			{ "bossPicPos", 9 },
			{ "mainReward", 10 },
			{ "sortId", 11 },
			{ "entrustNpc", 12 },
			{ "introduce", 13 },
			{ "dungeonId", 14 },
			{ "rewardShow", 15 },
			{ "challengeReward", 16 },
			{ "starRewardShow1", 17 },
			{ "starRewardShow2", 18 },
			{ "starRewardShow3", 19 },
			{ "taskShow", 20 },
			{ "taskUnlock", 21 },
			{ "Tag", 22 },
			{ "level", 23 },
			{ "dungeonTarget", 24 },
			{ "stamina", 25 },
			{ "contributionvalue", 26 },
			{ "percompletetime", 27 }
		};
	}
}
