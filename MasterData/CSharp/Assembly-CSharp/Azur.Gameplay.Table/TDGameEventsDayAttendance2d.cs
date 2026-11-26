using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGameEventsDayAttendance2d
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>.GetInstance().GetInt(rowOffset, 0);

	public int eventId => TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>.GetInstance().GetInt(rowOffset, 1);

	public int date => TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDGameEventsDayAttendance2d left, TDGameEventsDayAttendance2d right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsDayAttendance2d left, TDGameEventsDayAttendance2d right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsDayAttendance2d? left, TDGameEventsDayAttendance2d? right)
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

	public static bool operator !=(TDGameEventsDayAttendance2d? left, TDGameEventsDayAttendance2d? right)
	{
		return !(left == right);
	}
}
