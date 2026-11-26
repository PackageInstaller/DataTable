using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTowerBattleTable : TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>
{
	protected override string tableName => "tower_battle";

	protected override string fingerprint => "38e4fa843e75a826e086a6d75d2522d6";

	protected override TDTowerBattle OnGenData(TDTowerBattle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "towerId", 1 },
			{ "order", 2 },
			{ "battleId", 3 },
			{ "levelName", 4 },
			{ "enemyId", 5 },
			{ "reward", 6 },
			{ "scoreReward", 7 }
		};
	}
}
