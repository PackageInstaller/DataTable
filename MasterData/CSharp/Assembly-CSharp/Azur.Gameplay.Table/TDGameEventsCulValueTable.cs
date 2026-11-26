using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulValueTable : TDBaseTable<TDGameEventsCulValueTable, TDGameEventsCulValue, int>
{
	protected override string tableName => "game_events_cul_value";

	protected override string fingerprint => "676585bd3a93c25ca3cc844fa0e3bac7";

	protected override TDGameEventsCulValue OnGenData(TDGameEventsCulValue data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "systemId", 1 },
			{ "defaultvalue", 2 }
		};
	}
}
