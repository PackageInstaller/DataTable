using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsKiboDuelMapTable : TDBaseTable<TDGameEventsKiboDuelMapTable, TDGameEventsKiboDuelMap, int>
{
	protected override string tableName => "game_events_kibo_duel_map";

	protected override string fingerprint => "8d1d80c01d80f22da815eec9235ab070";

	protected override TDGameEventsKiboDuelMap OnGenData(TDGameEventsKiboDuelMap data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "desc", 1 },
			{ "gameEventId", 2 },
			{ "icon", 3 }
		};
	}
}
