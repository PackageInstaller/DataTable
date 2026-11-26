using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsDayAttendanceGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_day_attendance_group", TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public string background => TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString backgroundVStr => TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>.GetInstance().GetVString(rowOffset, 2);

	public int hero => TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_day_attendance_group", TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDGameEventsDayAttendanceGroup left, TDGameEventsDayAttendanceGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsDayAttendanceGroup left, TDGameEventsDayAttendanceGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsDayAttendanceGroup? left, TDGameEventsDayAttendanceGroup? right)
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

	public static bool operator !=(TDGameEventsDayAttendanceGroup? left, TDGameEventsDayAttendanceGroup? right)
	{
		return !(left == right);
	}
}
