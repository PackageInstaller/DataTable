using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsEntrustEnterTable : TDBaseTable<TDGameEventsEntrustEnterTable, TDGameEventsEntrustEnter, int>
{
	protected override string tableName => "game_events_entrust_enter";

	protected override string fingerprint => "99b17c7919ac7ac667f9676808e75397";

	protected override TDGameEventsEntrustEnter OnGenData(TDGameEventsEntrustEnter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "artName", 2 },
			{ "gameEventId", 3 },
			{ "buttonIcon", 4 }
		};
	}
}
