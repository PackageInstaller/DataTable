namespace Azur.Gameplay.Table;

public struct TDDailyAttendance
{
	public int rowOffset;

	public int id => TDBaseTable<TDDailyAttendanceTable, TDDailyAttendance, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDDailyAttendanceTable, TDDailyAttendance, int>.GetInstance().GetInt(rowOffset, 1);

	public int day => TDBaseTable<TDDailyAttendanceTable, TDDailyAttendance, int>.GetInstance().GetInt(rowOffset, 2);

	public int reward => TDBaseTable<TDDailyAttendanceTable, TDDailyAttendance, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDDailyAttendance left, TDDailyAttendance right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDailyAttendance left, TDDailyAttendance right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDailyAttendance? left, TDDailyAttendance? right)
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

	public static bool operator !=(TDDailyAttendance? left, TDDailyAttendance? right)
	{
		return !(left == right);
	}
}
