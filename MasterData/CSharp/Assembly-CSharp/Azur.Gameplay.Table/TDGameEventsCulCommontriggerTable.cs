using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulCommontriggerTable : TDBaseTable<TDGameEventsCulCommontriggerTable, TDGameEventsCulCommontrigger, int>
{
	protected override string tableName => "game_events_cul_commontrigger";

	protected override string fingerprint => "3a40a8fa2356a5a66a6bc946a952a4a6";

	protected override TDGameEventsCulCommontrigger OnGenData(TDGameEventsCulCommontrigger data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "triggertimingid", 0 },
			{ "systemId", 1 },
			{ "triggertiming", 2 },
			{ "triggerchance", 3 }
		};
	}
}
