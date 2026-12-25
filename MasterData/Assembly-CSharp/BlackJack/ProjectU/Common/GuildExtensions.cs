using System;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class GuildExtensions
{
	public static DateTime _0024Pjb(this ConfigDataGuildExpeditionInfo p1, DateTime p2)
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(p2);
		return Convert.ToDateTime($"{initialTimeInOneDay:yyyy-MM-dd} {p1.FightStartTime}");
	}

	public static DateTime _0024qjb(this ConfigDataGuildExpeditionInfo p1, DateTime p2)
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(p2);
		return Convert.ToDateTime($"{initialTimeInOneDay:yyyy-MM-dd} {p1.FightEndTime}");
	}

	public static DateTime _0024Qjb(this ConfigDataGuildExpeditionInfo p1, DateTime p2)
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(p2);
		return Convert.ToDateTime($"{initialTimeInOneDay:yyyy-MM-dd} {p1.RewardStartTime}");
	}

	public static DateTime _0024rjb(this ConfigDataGuildActivityScheduleInfo p1, DateTime p2)
	{
		int weekStartDay = p1.WeekStartDay;
		weekStartDay = ((p1.WeekStartDay != 0) ? (p1.WeekStartDay - 1) : 6);
		if (weekStartDay < 0)
		{
			weekStartDay = 0;
		}
		DateTime dateTime = p2.StartOfWeek(DayOfWeek.Monday).AddDays(weekStartDay);
		return Convert.ToDateTime($"{dateTime:yyyy-MM-dd} {p1.StartTime}");
	}

	public static DateTime _0024Rjb(this ConfigDataGuildActivityScheduleInfo p1, DateTime p2)
	{
		return Convert.ToDateTime($"{p1._0024rjb(p2).AddDays(p1.EndDay):yyyy-MM-dd} {p1.EndTime}");
	}

	public static DateTime _0024sjb(this ConfigDataGuildMissionScheduleInfo p1, DateTime p2)
	{
		int weekStartDay = p1.WeekStartDay;
		weekStartDay = ((p1.WeekStartDay != 0) ? (p1.WeekStartDay - 1) : 6);
		if (weekStartDay < 0)
		{
			weekStartDay = 0;
		}
		DateTime dateTime = p2.StartOfWeek(DayOfWeek.Monday).AddDays(weekStartDay);
		return Convert.ToDateTime($"{dateTime:yyyy-MM-dd} {p1.StartTime}");
	}
}
