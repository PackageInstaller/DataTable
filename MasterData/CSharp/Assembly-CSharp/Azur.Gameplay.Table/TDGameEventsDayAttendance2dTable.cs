using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsDayAttendance2dTable : TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>
{
	private Dictionary<int, List<TDGameEventsDayAttendance2d>> _groupConfigs = new Dictionary<int, List<TDGameEventsDayAttendance2d>>();

	protected override string tableName => "game_events_day_attendance_2d";

	protected override string fingerprint => "70df4ea8c80d04e38838176128d4507e";

	protected override void ClearExtend()
	{
		_groupConfigs.Clear();
	}

	public static List<TDGameEventsDayAttendance2d> GetEventTplConfigsByEventIdSorted(int eventId)
	{
		Dictionary<int, List<TDGameEventsDayAttendance2d>> groupConfigs = TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>.GetInstance()._groupConfigs;
		if (groupConfigs.Count <= 0)
		{
			foreach (KeyValuePair<int, TDGameEventsDayAttendance2d> item in TDBaseTable<TDGameEventsDayAttendance2dTable, TDGameEventsDayAttendance2d, int>.GetInstance())
			{
				TDGameEventsDayAttendance2d value = item.Value;
				if (!groupConfigs.TryGetValue(value.eventId, out var value2))
				{
					value2 = new List<TDGameEventsDayAttendance2d>();
					groupConfigs.Add(value.eventId, value2);
				}
				value2.Add(value);
			}
		}
		if (groupConfigs.TryGetValue(eventId, out var value3))
		{
			value3.Sort((TDGameEventsDayAttendance2d a, TDGameEventsDayAttendance2d b) => a.date.CompareTo(b.date));
		}
		return value3;
	}

	protected override TDGameEventsDayAttendance2d OnGenData(TDGameEventsDayAttendance2d data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "eventId", 1 },
			{ "date", 2 },
			{ "reward", 3 }
		};
	}
}
