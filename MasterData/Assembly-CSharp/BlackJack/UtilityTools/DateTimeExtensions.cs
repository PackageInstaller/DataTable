using System;

namespace BlackJack.UtilityTools;

public static class DateTimeExtensions
{
	public static bool InRange(this DateTime _1, DateTime _1, DateTime _1)
	{
		if (_1 > _1)
		{
			throw new ArgumentException("start >= end");
		}
		if (_1 >= _1)
		{
			return _1 < _1;
		}
		return false;
	}

	public static bool InRange(this DateTime _1, DateRange _1)
	{
		return _1.Includes(_1);
	}

	public static bool IsAfter(this DateTime _1, DateRange _1)
	{
		return _1 > _1.End;
	}

	public static bool IsBefore(this DateTime _1, DateRange _1)
	{
		return _1 < _1.Start;
	}

	public static bool EqualsYearMonthDay(this DateTime _1, DateTime _1)
	{
		if (_1.Year == _1.Year && _1.Month == _1.Month)
		{
			return _1.Day == _1.Day;
		}
		return false;
	}
}
