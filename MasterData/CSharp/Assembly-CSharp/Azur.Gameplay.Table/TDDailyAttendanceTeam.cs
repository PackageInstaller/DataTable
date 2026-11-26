using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDDailyAttendanceTeam
{
	public int rowOffset;

	public int id => TDBaseTable<TDDailyAttendanceTeamTable, TDDailyAttendanceTeam, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDDailyAttendanceTeamTable, TDDailyAttendanceTeam, int>.GetInstance().GetInt(rowOffset, 1);

	public int day => TDBaseTable<TDDailyAttendanceTeamTable, TDDailyAttendanceTeam, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDDailyAttendanceTeamTable, TDDailyAttendanceTeam, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDDailyAttendanceTeamTable, TDDailyAttendanceTeam, int>.GetInstance().GetVString(rowOffset, 3);

	public int important => TDBaseTable<TDDailyAttendanceTeamTable, TDDailyAttendanceTeam, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDDailyAttendanceTeam left, TDDailyAttendanceTeam right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDailyAttendanceTeam left, TDDailyAttendanceTeam right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDailyAttendanceTeam? left, TDDailyAttendanceTeam? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDDailyAttendanceTeam? left, TDDailyAttendanceTeam? right)
	{
		return !(left == right);
	}
}
