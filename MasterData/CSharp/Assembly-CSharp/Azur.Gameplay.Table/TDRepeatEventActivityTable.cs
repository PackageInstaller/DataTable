using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRepeatEventActivityTable : TDBaseTable<TDRepeatEventActivityTable, TDRepeatEventActivity, int>
{
	protected override string tableName => "repeat_event_activity";

	protected override string fingerprint => "3f27f8f003e47ff164a0b1126f6a08e0";

	protected override TDRepeatEventActivity OnGenData(TDRepeatEventActivity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "gameEventsId", 0 },
			{ "chapterGroup", 1 },
			{ "taskGroup", 2 },
			{ "artGroup", 3 }
		};
	}
}
