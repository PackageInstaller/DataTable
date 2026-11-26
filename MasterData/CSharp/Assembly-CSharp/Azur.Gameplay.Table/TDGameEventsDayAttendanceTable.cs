using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public class TDGameEventsDayAttendanceTable : TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>
{
	protected override string tableName => "game_events_day_attendance";

	protected override string fingerprint => "de7c47dedb560c6a56a2c4ccd62899a2";

	protected override void ClearExtend()
	{
	}

	public static List<int> GetEventTplIdsByEventIdSorted(int eventId)
	{
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, TDGameEventsDayAttendance> item in TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetInstance())
		{
			TDGameEventsDayAttendance value = item.Value;
			if (value.eventId == eventId)
			{
				list.Add((value.id, value.date));
			}
		}
		list.Sort(((int id, int date) a, (int id, int date) b) => a.date.CompareTo(b.date));
		List<int> list2 = new List<int>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list.get_Item(num).Item1);
		}
		return list2;
	}

	public static List<List<int>> GetRewardEntries(int attendanceTplId)
	{
		TDGameEventsDayAttendance data = TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetData(attendanceTplId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return new List<List<int>>();
		}
		return Singleton<TableMgr>.Instance.GetListListInt(data.rewardVStr) ?? new List<List<int>>();
	}

	protected override TDGameEventsDayAttendance OnGenData(TDGameEventsDayAttendance data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "eventId", 1 },
			{ "date", 2 },
			{ "reward", 3 },
			{ "special", 4 },
			{ "desc", 5 },
			{ "iconScale", 6 },
			{ "iconOffset", 7 }
		};
	}
}
