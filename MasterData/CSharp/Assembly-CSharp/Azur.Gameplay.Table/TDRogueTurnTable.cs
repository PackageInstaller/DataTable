using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueTurnTable : TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>
{
	protected override string tableName => "rogue_turn";

	protected override string fingerprint => "a87e3a4c379c746a659c78be80669d47";

	protected override TDRogueTurn OnGenData(TDRogueTurn data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "turnId", 0 },
			{ "begintime", 1 },
			{ "endtime", 2 },
			{ "rewardGroupId", 3 },
			{ "weeklyPoint", 4 }
		};
	}
}
