using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsNoviceTable : TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>
{
	protected override string tableName => "game_events_novice";

	protected override string fingerprint => "d006d1a35cd939b7765c7cac50558f45";

	protected override TDGameEventsNovice OnGenData(TDGameEventsNovice data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "systemId", 1 },
			{ "taskId", 2 },
			{ "unlockCondition", 3 },
			{ "unlockTime", 4 },
			{ "TaskOrder", 5 },
			{ "lockDesc", 6 },
			{ "lockParam", 7 }
		};
	}
}
