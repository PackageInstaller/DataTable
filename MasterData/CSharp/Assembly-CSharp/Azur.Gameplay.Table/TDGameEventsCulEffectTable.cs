using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulEffectTable : TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>
{
	protected override string tableName => "game_events_cul_effect";

	protected override string fingerprint => "3409846141800a7adfda056526af3c97";

	protected override TDGameEventsCulEffect OnGenData(TDGameEventsCulEffect data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "Id", 0 },
			{ "type", 1 },
			{ "param", 2 }
		};
	}
}
