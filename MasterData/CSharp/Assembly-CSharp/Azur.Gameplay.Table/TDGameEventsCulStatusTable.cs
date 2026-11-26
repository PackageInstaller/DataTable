using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulStatusTable : TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>
{
	protected override string tableName => "game_events_cul_status";

	protected override string fingerprint => "0ef51793c69a4e20f4510f5d6257c03e";

	protected override TDGameEventsCulStatus OnGenData(TDGameEventsCulStatus data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "statusID", 0 },
			{ "activityid", 1 },
			{ "statusName", 2 },
			{ "statusDesc", 3 },
			{ "isNegative", 4 },
			{ "effect", 5 },
			{ "duration", 6 },
			{ "charge", 7 },
			{ "showtype", 8 }
		};
	}
}
