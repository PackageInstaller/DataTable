using System.Collections.Generic;

namespace Model;

public class LimitedTimeEventInfo
{
	public int Index;

	public long last_daily_reset_time { get; set; }

	public int today_count { get; set; }

	public int daily_max_count { get; set; }

	public Dictionary<string, int> reward { get; set; }

	public long start_time { get; set; }

	public long end_time { get; set; }

	public long LastDailyResetTime
	{
		get
		{
			return last_daily_reset_time;
		}
		set
		{
			last_daily_reset_time = value;
		}
	}

	public int TodayCount
	{
		get
		{
			return today_count;
		}
		set
		{
			today_count = value;
		}
	}

	public int DailyMaxCount
	{
		get
		{
			return daily_max_count;
		}
		set
		{
			daily_max_count = value;
		}
	}

	public Dictionary<string, int> Reward
	{
		get
		{
			return reward;
		}
		set
		{
			reward = value;
		}
	}

	public long StartTime
	{
		get
		{
			return start_time;
		}
		set
		{
			start_time = value;
		}
	}

	public long EndTime
	{
		get
		{
			return end_time;
		}
		set
		{
			end_time = value;
		}
	}
}
