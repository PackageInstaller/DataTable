using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsFollowTable : TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>
{
	protected override string tableName => "game_events_follow";

	protected override string fingerprint => "1755b566f857a2e048dd684f7b9b0ba3";

	protected override TDGameEventsFollow OnGenData(TDGameEventsFollow data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "name", 2 },
			{ "icon", 3 },
			{ "sdk", 4 },
			{ "followBlack", 5 }
		};
	}
}
