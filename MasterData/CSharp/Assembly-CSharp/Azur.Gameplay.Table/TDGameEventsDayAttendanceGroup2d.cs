using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsDayAttendanceGroup2d
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_day_attendance_group_2d", TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] backgroundui => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] backgroundTittle => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] prefabPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDGameEventsDayAttendanceGroup2d left, TDGameEventsDayAttendanceGroup2d right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsDayAttendanceGroup2d left, TDGameEventsDayAttendanceGroup2d right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsDayAttendanceGroup2d? left, TDGameEventsDayAttendanceGroup2d? right)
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

	public static bool operator !=(TDGameEventsDayAttendanceGroup2d? left, TDGameEventsDayAttendanceGroup2d? right)
	{
		return !(left == right);
	}
}
