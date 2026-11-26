using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsKiboDuelTable : TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>
{
	protected override string tableName => "game_events_kibo_duel";

	protected override string fingerprint => "ad3bb7560bc4ff8982bff21c7d227e65";

	protected override TDGameEventsKiboDuel OnGenData(TDGameEventsKiboDuel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "exId", 2 },
			{ "name", 3 },
			{ "desc", 4 },
			{ "kiboDuelId", 5 },
			{ "buffDesc", 6 },
			{ "level", 7 },
			{ "unlockTime", 8 },
			{ "buff", 9 }
		};
	}
}
