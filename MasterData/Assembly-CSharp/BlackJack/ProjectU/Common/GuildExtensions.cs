using System;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class GuildExtensions
{
	public static DateTime _0024hIb(this ConfigDataGuildExpeditionInfo _1, DateTime _1)
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(_1);
		return Convert.ToDateTime($"{initialTimeInOneDay:yyyy-MM-dd} {_1.FightStartTime}");
	}

	public static DateTime _0024HIb(this ConfigDataGuildExpeditionInfo _1, DateTime _1)
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(_1);
		return Convert.ToDateTime($"{initialTimeInOneDay:yyyy-MM-dd} {_1.FightEndTime}");
	}

	public static DateTime _0024iIb(this ConfigDataGuildExpeditionInfo _1, DateTime _1)
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(_1);
		return Convert.ToDateTime($"{initialTimeInOneDay:yyyy-MM-dd} {_1.RewardStartTime}");
	}

	public static DateTime _0024IIb(this ConfigDataGuildActivityScheduleInfo _1, DateTime _1)
	{
		int weekStartDay = _1.WeekStartDay;
		weekStartDay = ((_1.WeekStartDay != 0) ? (_1.WeekStartDay - 1) : 6);
		if (weekStartDay < 0)
		{
			weekStartDay = 0;
		}
		DateTime dateTime = _1.StartOfWeek(DayOfWeek.Monday).AddDays(weekStartDay);
		return Convert.ToDateTime($"{dateTime:yyyy-MM-dd} {_1.StartTime}");
	}

	public static DateTime _0024jIb(this ConfigDataGuildActivityScheduleInfo _1, DateTime _1)
	{
		return Convert.ToDateTime($"{_1._0024IIb(_1).AddDays(_1.EndDay):yyyy-MM-dd} {_1.EndTime}");
	}

	public static DateTime _0024JIb(this ConfigDataGuildMissionScheduleInfo _1, DateTime _1)
	{
		int weekStartDay = _1.WeekStartDay;
		weekStartDay = ((_1.WeekStartDay != 0) ? (_1.WeekStartDay - 1) : 6);
		if (weekStartDay < 0)
		{
			weekStartDay = 0;
		}
		DateTime dateTime = _1.StartOfWeek(DayOfWeek.Monday).AddDays(weekStartDay);
		return Convert.ToDateTime($"{dateTime:yyyy-MM-dd} {_1.StartTime}");
	}
}
