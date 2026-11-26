using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayableTable : TDBaseTable<TDPlayableTable, TDPlayable, int>
{
	protected override string tableName => "playable";

	protected override string fingerprint => "3319047f9a0e2a2828dee46af2d12e8b";

	protected override void ClearExtend()
	{
	}

	protected override TDPlayable OnGenData(TDPlayable data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "position", 1 },
			{ "stepMax", 2 },
			{ "canReset", 3 },
			{ "canRestart", 4 },
			{ "statusReward", 5 },
			{ "playScore", 6 },
			{ "stepRewards", 7 },
			{ "aoiRange", 8 },
			{ "type", 9 },
			{ "range", 10 },
			{ "parentID", 11 },
			{ "cost", 12 },
			{ "objectAoiRanges", 13 }
		};
	}
}
