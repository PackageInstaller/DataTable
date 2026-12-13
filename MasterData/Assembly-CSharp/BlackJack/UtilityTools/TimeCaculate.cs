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

	public static DateTime CopyDateTimeToSecond(DateTime _1)
	{
		return new DateTime(_1.Year, _1.Month, _1.Day, _1.Hour, _1.Minute, _1.Second);
	}

	public static DateTime GetNextWeekFirstDayTime(DateTime _1)
	{
		int num = (int)((_1.DayOfWeek != DayOfWeek.Sunday) ? (7 - _1.DayOfWeek) : DayOfWeek.Sunday);
		return new DateTime(_1.Year, _1.Month, 1, 0, 0, 0).AddDays(_1.Day + num);
	}

	public static DateTime GetNextWeekTime(DateTime _1, int _1, int _1)
	{
		if (_1 < 0 || _1 > 6)
		{
			_1 = 0;
		}
		if (_1 < 0 || _1 > 23)
		{
			_1 = 0;
		}
		int num = (int)(_1 - _1.DayOfWeek);
		DateTime dateTime = new DateTime(_1.Year, _1.Month, _1.Day, _1, 0, 0).AddDays(num);
		if (!(dateTime < _1))
		{
			return dateTime;
		}
		return dateTime.AddDays(7.0);
	}

	public static DateTime GetNextMonthFirstDayTime(DateTime _1)
	{
		return new DateTime(_1.Year, _1.Month, 1, 0, 0, 0, 0).AddMonths(1);
	}

	public static int GetRelativeSecondsInOneDay(DateTime _1)
	{
		return _1.Hour * 3600 + _1.Minute * 60 + _1.Second;
	}

	public static DateTime GetInitialTimeInOneDay(DateTime _1)
	{
		return new DateTime(_1.Year, _1.Month, _1.Day, 0, 0, 0);
	}

	public static DateTime GetLastTimeInOneDay(DateTime _1)
	{
		return new DateTime(_1.Year, _1.Month, _1.Day, 23, 59, 59);
	}

	public static DateTime GetLastTimeNexPeriodDay(DateTime _1, int _1)
	{
		return GetLastTimeInOneDay(_1).AddDays(_1);
	}

	public static int AscendTimeCallBack(DateTime _1, DateTime _1)
	{
		if (_1 > _1)
		{
			return 1;
		}
		if (_1 < _1)
		{
			return -1;
		}
		return 0;
	}

	public static int DescendTimeCallBack(DateTime _1, DateTime _1)
	{
		if (_1 < _1)
		{
			return 1;
		}
		if (_1 > _1)
		{
			return -1;
		}
		return 0;
	}

	public static DateTime GetNextFlushTime(DateTime _1, int _1, int _1)
	{
		if (_1 < 1)
		{
			_1 = 1;
		}
		if (_1 < 0)
		{
			_1 = 0;
		}
		int hour = _1 / 3600;
		int minute = _1 / 60 % 60;
		int second = _1 % 60;
		int num = ((GetRelativeSecondsInOneDay(_1) >= _1) ? _1 : (_1 - 1));
		return new DateTime(_1.Year, _1.Month, _1.Day, hour, minute, second, 0).AddDays(num);
	}

	public static DateTime GetNextFlushTimeFromSpecificTime(DateTime _1, int _1, int _1)
	{
		if (_1 < 0)
		{
			_1 = 0;
		}
		if (_1 < 0)
		{
			_1 = 0;
		}
		int hour = _1 / 3600;
		int minute = _1 / 60 % 60;
		int second = _1 % 60;
		return new DateTime(_1.Year, _1.Month, _1.Day, hour, minute, second, 0).AddHours(24 * _1);
	}

	public static int GetPassMonths(DateTime _1, DateTime _1)
	{
		if (_1 <= _1)
		{
			return 0;
		}
		int num = 0;
		int num2 = _1.Year - _1.Year;
		int num3 = _1.Month - _1.Month;
		if (num2 > 0)
		{
			return 144 + num3;
		}
		return num3;
	}

	public static long GetPassSeconds(DateTime _1, DateTime _1)
	{
		if (_1 <= _1)
		{
			return 0L;
		}
		return (long)(_1 - _1).TotalSeconds;
	}

	public static int GetPassDays(DateTime _1, DateTime _1)
	{
		if (_1 <= _1)
		{
			return 0;
		}
		return (int)(_1 - _1).TotalDays;
	}

	public static bool IsLeapYear(int _1)
	{
		if (_1 % 400 != 0 && (_1 % 4 != 0 || _1 % 100 == 0))
		{
			return false;
		}
		return true;
	}

	public static bool IsBigMonth(int _1)
	{
		if (_1 != 1 && _1 != 3 && _1 != 5 && _1 != 7 && _1 != 8 && _1 != 10)
		{
			return _1 == 12;
		}
		return true;
	}

	public static DateTime StartOfWeek(this DateTime _1, DayOfWeek _1)
	{
		return _1.StartOfWeek((int)_1);
	}

	public static DateTime StartOfWeek(this DateTime _1, int _1)
	{
		int num = (int)(_1.DayOfWeek - _1);
		if (num < 0)
		{
			num += 7;
		}
		return _1.AddDays(-1 * num).Date;
	}

	public static DateTime GetDateTimeFromUnixTimeStamp(long _1)
	{
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddMilliseconds(_1);
	}

	public static long GetUnixTimeStampFromDateTime(DateTime _1)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(_1 - dateTime).TotalMilliseconds;
	}

	public static long GetUnixTimeStampSecondFromDateTime(DateTime _1)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(_1 - dateTime).TotalSeconds;
	}

	public static long GetUnixTimeStampSecond()
	{
		return (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
	}

	public static DateTime GetInitialTimeNexPeriodDay(DateTime _1, int _1)
	{
		return GetInitialTimeInOneDay(_1).AddDays(_1);
	}
}
