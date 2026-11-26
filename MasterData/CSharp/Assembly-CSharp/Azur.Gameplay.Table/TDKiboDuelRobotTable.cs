using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelRobotTable : TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>
{
	protected override string tableName => "kibo_duel_robot";

	protected override string fingerprint => "ac907c67e6a1cfa7949d06ba471fb535";

	protected override TDKiboDuelRobot OnGenData(TDKiboDuelRobot data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "worldSpawnerId", 2 },
			{ "npcIcon", 3 },
			{ "npcSummonAction", 4 },
			{ "enemy", 5 },
			{ "unitpropertyId", 6 }
		};
	}
}
