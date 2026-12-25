using System;

namespace BlackJack.UtilityTools;

public static class TimeCaculate
{
	public const int MonthPerYear = 12;

	public const int MillisecondsPerDay = 86400000;

	public const int SecondsPerDay = 86400;

	public const int HoursPerDay = 24;

	public const int SecondsPerMonth = 258000;

	public const int DaysPerBigMonth = 31;

	public const int DaysPerSmallMonth = 30;

	public const int DayPerLeapYearSecondMonth = 29;

	public const int DaysPerNonleapYearSecondMonth = 28;

	public const int DayPerWeek = 7;

	public const int SecondsPerHour = 3600;

	public const int MinutesPerHour = 60;

	public const int SecondsPerMinute = 60;

	public const int DayPerLeapYear = 366;

	public const int DayPerNonleapyear = 365;

	public static DateTime CopyDateTimeToSecond(DateTime p1)
	{
		return new DateTime(p1.Year, p1.Month, p1.Day, p1.Hour, p1.Minute, p1.Second);
	}

	public static DateTime GetNextWeekFirstDayTime(DateTime p1)
	{
		int num = (int)((p1.DayOfWeek != DayOfWeek.Sunday) ? (7 - p1.DayOfWeek) : DayOfWeek.Sunday);
		return new DateTime(p1.Year, p1.Month, 1, 0, 0, 0).AddDays(p1.Day + num);
	}

	public static DateTime GetNextWeekTime(DateTime p1, int p2, int p3)
	{
		if (p2 < 0 || p2 > 6)
		{
			p2 = 0;
		}
		if (p3 < 0 || p3 > 23)
		{
			p3 = 0;
		}
		int num = (int)(p2 - p1.DayOfWeek);
		DateTime dateTime = new DateTime(p1.Year, p1.Month, p1.Day, p3, 0, 0).AddDays(num);
		if (!(dateTime < p1))
		{
			return dateTime;
		}
		return dateTime.AddDays(7.0);
	}

	public static DateTime GetNextMonthFirstDayTime(DateTime p1)
	{
		return new DateTime(p1.Year, p1.Month, 1, 0, 0, 0, 0).AddMonths(1);
	}

	public static int GetRelativeSecondsInOneDay(DateTime p1)
	{
		return p1.Hour * 3600 + p1.Minute * 60 + p1.Second;
	}

	public static DateTime GetInitialTimeInOneDay(DateTime p1)
	{
		return new DateTime(p1.Year, p1.Month, p1.Day, 0, 0, 0);
	}

	public static DateTime GetLastTimeInOneDay(DateTime p1)
	{
		return new DateTime(p1.Year, p1.Month, p1.Day, 23, 59, 59);
	}

	public static DateTime GetLastTimeNexPeriodDay(DateTime p1, int p2)
	{
		return GetLastTimeInOneDay(p1).AddDays(p2);
	}

	public static int AscendTimeCallBack(DateTime p1, DateTime p2)
	{
		if (p1 > p2)
		{
			return 1;
		}
		if (p1 < p2)
		{
			return -1;
		}
		return 0;
	}

	public static int DescendTimeCallBack(DateTime p1, DateTime p2)
	{
		if (p1 < p2)
		{
			return 1;
		}
		if (p1 > p2)
		{
			return -1;
		}
		return 0;
	}

	public static DateTime GetNextFlushTime(DateTime p1, int p2, int p3)
	{
		if (p3 < 1)
		{
			p3 = 1;
		}
		if (p2 < 0)
		{
			p2 = 0;
		}
		int hour = p2 / 3600;
		int minute = p2 / 60 % 60;
		int second = p2 % 60;
		int num = ((GetRelativeSecondsInOneDay(p1) >= p2) ? p3 : (p3 - 1));
		return new DateTime(p1.Year, p1.Month, p1.Day, hour, minute, second, 0).AddDays(num);
	}

	public static DateTime GetNextFlushTimeFromSpecificTime(DateTime p1, int p2, int p3)
	{
		if (p3 < 0)
		{
			p3 = 0;
		}
		if (p2 < 0)
		{
			p2 = 0;
		}
		int hour = p2 / 3600;
		int minute = p2 / 60 % 60;
		int second = p2 % 60;
		return new DateTime(p1.Year, p1.Month, p1.Day, hour, minute, second, 0).AddHours(24 * p3);
	}

	public static int GetPassMonths(DateTime p1, DateTime p2)
	{
		if (p2 <= p1)
		{
			return 0;
		}
		int num = 0;
		int num2 = p2.Year - p1.Year;
		int num3 = p2.Month - p1.Month;
		if (num2 > 0)
		{
			return 144 + num3;
		}
		return num3;
	}

	public static long GetPassSeconds(DateTime p1, DateTime p2)
	{
		if (p2 <= p1)
		{
			return 0L;
		}
		return (long)(p2 - p1).TotalSeconds;
	}

	public static int GetPassDays(DateTime p1, DateTime p2)
	{
		if (p2 <= p1)
		{
			return 0;
		}
		return (int)(p2 - p1).TotalDays;
	}

	public static bool IsLeapYear(int p1)
	{
		if (p1 % 400 != 0 && (p1 % 4 != 0 || p1 % 100 == 0))
		{
			return false;
		}
		return true;
	}

	public static bool IsBigMonth(int p1)
	{
		if (p1 != 1 && p1 != 3 && p1 != 5 && p1 != 7 && p1 != 8 && p1 != 10)
		{
			return p1 == 12;
		}
		return true;
	}

	public static DateTime StartOfWeek(this DateTime p1, DayOfWeek p2)
	{
		return p1.StartOfWeek((int)p2);
	}

	public static DateTime StartOfWeek(this DateTime p1, int p2)
	{
		int num = (int)(p1.DayOfWeek - p2);
		if (num < 0)
		{
			num += 7;
		}
		return p1.AddDays(-1 * num).Date;
	}

	public static DateTime GetDateTimeFromUnixTimeStamp(long p1)
	{
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddMilliseconds(p1);
	}

	public static long GetUnixTimeStampFromDateTime(DateTime p1)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(p1 - dateTime).TotalMilliseconds;
	}

	public static long GetUnixTimeStampSecondFromDateTime(DateTime p1)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(p1 - dateTime).TotalSeconds;
	}

	public static long GetUnixTimeStampSecond()
	{
		return (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
	}

	public static DateTime GetInitialTimeNexPeriodDay(DateTime p1, int p2)
	{
		return GetInitialTimeInOneDay(p1).AddDays(p2);
	}
}
