using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsDayAttendance
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetInt(rowOffset, 0);

	public int eventId => TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetInt(rowOffset, 1);

	public int date => TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetVString(rowOffset, 3);

	public int special => TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_day_attendance", TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetVString(rowOffset, 5));

	public List<float> iconScale => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> iconOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDGameEventsDayAttendance left, TDGameEventsDayAttendance right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsDayAttendance left, TDGameEventsDayAttendance right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsDayAttendance? left, TDGameEventsDayAttendance? right)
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

	public static bool operator !=(TDGameEventsDayAttendance? left, TDGameEventsDayAttendance? right)
	{
		return !(left == right);
	}
}
