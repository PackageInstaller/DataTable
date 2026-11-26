using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCompanionTable : TDBaseTable<TDGameEventsCompanionTable, TDGameEventsCompanion, int>
{
	protected override string tableName => "game_events_companion";

	protected override string fingerprint => "7edbaf55c398f0528a43c9e8df415ebd";

	protected override TDGameEventsCompanion OnGenData(TDGameEventsCompanion data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "bg_img", 1 },
			{ "title_img", 2 },
			{ "task_id", 3 }
		};
	}
}
