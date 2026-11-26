using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsDayAttendanceGroup2dTable : TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>
{
	protected override string tableName => "game_events_day_attendance_group_2d";

	protected override string fingerprint => "d41ffcaafb7ea6e8a460c42f6c104e9d";

	protected override TDGameEventsDayAttendanceGroup2d OnGenData(TDGameEventsDayAttendanceGroup2d data, int rowOffset)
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
			{ "backgroundui", 2 },
			{ "backgroundTittle", 3 },
			{ "prefabPath", 4 }
		};
	}
}
