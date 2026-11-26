using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDailyAttendanceTable : TDBaseTable<TDDailyAttendanceTable, TDDailyAttendance, int>
{
	protected override string tableName => "daily_attendance";

	protected override string fingerprint => "aa569697ec5d9434d3618cad414e19f0";

	protected override TDDailyAttendance OnGenData(TDDailyAttendance data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "day", 2 },
			{ "reward", 3 }
		};
	}
}
