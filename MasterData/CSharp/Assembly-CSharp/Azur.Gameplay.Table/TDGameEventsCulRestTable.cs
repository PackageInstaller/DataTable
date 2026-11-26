using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulRestTable : TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>
{
	protected override string tableName => "game_events_cul_rest";

	protected override string fingerprint => "ccb463b42f9ef1c27fdb81c203d71f61";

	protected override TDGameEventsCulRest OnGenData(TDGameEventsCulRest data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "rest", 0 },
			{ "systemId", 1 },
			{ "type", 2 },
			{ "weight", 3 },
			{ "addStamina", 4 },
			{ "effect", 5 },
			{ "earn", 6 }
		};
	}
}
