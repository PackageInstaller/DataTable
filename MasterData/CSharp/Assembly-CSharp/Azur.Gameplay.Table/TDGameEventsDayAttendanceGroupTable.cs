using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsDayAttendanceGroupTable : TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>
{
	protected override string tableName => "game_events_day_attendance_group";

	protected override string fingerprint => "fd6aa784d490d6c9fea1ddb65d70478b";

	protected override void ClearExtend()
	{
	}

	protected override TDGameEventsDayAttendanceGroup OnGenData(TDGameEventsDayAttendanceGroup data, int rowOffset)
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
			{ "background", 2 },
			{ "hero", 3 },
			{ "desc", 4 }
		};
	}
}
