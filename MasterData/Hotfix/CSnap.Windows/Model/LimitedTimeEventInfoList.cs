using System.Collections.Generic;
using System.Linq;
using CSnap.Client;

namespace Model;

public class LimitedTimeEventInfoList
{
	private long _overallStartTime;

	private long _overallEndTime;

	public List<LimitedTimeEventInfo> all_drop_activity_info { get; set; }

	public List<LimitedTimeEventInfo> AllDropActivityInfo
	{
		get
		{
			return all_drop_activity_info;
		}
		set
		{
			all_drop_activity_info = value;
		}
	}

	public LimitedTimeEventInfo GetCurOpenInfo()
	{
		if (AllDropActivityInfo == null || AllDropActivityInfo.Count == 0)
		{
			return null;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		foreach (LimitedTimeEventInfo item in AllDropActivityInfo)
		{
			if (serverTimeStampMs >= item.StartTime && serverTimeStampMs <= item.EndTime)
			{
				return item;
			}
		}
		return null;
	}

	public LimitedTimeEventInfo GetNextOpenInfo()
	{
		if (AllDropActivityInfo == null || AllDropActivityInfo.Count == 0)
		{
			return null;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		LimitedTimeEventInfo result = null;
		long num = long.MaxValue;
		foreach (LimitedTimeEventInfo item in AllDropActivityInfo)
		{
			if (item.StartTime > serverTimeStampMs && item.StartTime < num)
			{
				num = item.StartTime;
				result = item;
			}
		}
		return result;
	}

	public long GetOverallStartTime()
	{
		return _overallStartTime;
	}

	public long GetOverallEndTime()
	{
		return _overallEndTime;
	}

	public void InitializeAndSort()
	{
		if (AllDropActivityInfo != null && AllDropActivityInfo.Count != 0)
		{
			List<LimitedTimeEventInfo> list = (from info in AllDropActivityInfo
				orderby info.StartTime, info.EndTime
				select info).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				list.get_Item(num).Index = num;
			}
			AllDropActivityInfo = list;
			CalculateOverallTimeRange();
		}
	}

	private void CalculateOverallTimeRange()
	{
		if (AllDropActivityInfo == null || AllDropActivityInfo.Count == 0)
		{
			_overallStartTime = 0L;
			_overallEndTime = 0L;
			return;
		}
		long num = long.MaxValue;
		long num2 = long.MinValue;
		foreach (LimitedTimeEventInfo item in AllDropActivityInfo)
		{
			if (item.StartTime < num)
			{
				num = item.StartTime;
			}
			if (item.EndTime > num2)
			{
				num2 = item.EndTime;
			}
		}
		_overallStartTime = ((num != long.MaxValue) ? num : 0);
		_overallEndTime = ((num2 != long.MinValue) ? num2 : 0);
	}
}
