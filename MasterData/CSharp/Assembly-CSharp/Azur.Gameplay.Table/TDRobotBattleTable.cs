using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRobotBattleTable : TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>
{
	protected override string tableName => "robot_battle";

	protected override string fingerprint => "bcf8637c82c76f4bcad07b0445833a39";

	protected override TDRobotBattle OnGenData(TDRobotBattle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "herolv", 1 },
			{ "rank", 2 },
			{ "star", 3 },
			{ "weaponid", 4 },
			{ "weaponlv", 5 },
			{ "weaponad", 6 },
			{ "soldierid", 7 },
			{ "soldierlv", 8 },
			{ "device", 9 }
		};
	}
}
