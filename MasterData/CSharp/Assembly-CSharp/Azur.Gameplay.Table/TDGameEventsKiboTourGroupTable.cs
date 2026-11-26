using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsKiboTourGroupTable : TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>
{
	protected override string tableName => "game_events_kibo_tour_group";

	protected override string fingerprint => "9d465b899236b36b2d2db091223e940e";

	protected override TDGameEventsKiboTourGroup OnGenData(TDGameEventsKiboTourGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "Id", 0 },
			{ "groupId", 1 },
			{ "name", 2 },
			{ "desc", 3 },
			{ "icon", 4 },
			{ "element", 5 },
			{ "reward", 6 }
		};
	}
}
