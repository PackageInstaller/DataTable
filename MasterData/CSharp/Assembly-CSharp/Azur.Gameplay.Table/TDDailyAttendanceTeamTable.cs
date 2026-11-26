using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDailyAttendanceTeamTable : TDBaseTable<TDDailyAttendanceTeamTable, TDDailyAttendanceTeam, int>
{
	protected override string tableName => "daily_attendance_team";

	protected override string fingerprint => "e14d2e6d3b9e4ca2c9ae35098cef151a";

	protected override TDDailyAttendanceTeam OnGenData(TDDailyAttendanceTeam data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "day", 2 },
			{ "reward", 3 },
			{ "important", 4 }
		};
	}
}
