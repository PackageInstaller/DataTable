using System;

namespace BlackJack.UtilityTools;

public static class DateTimeExtensions
{
	public static bool InRange(this DateTime p1, DateTime p2, DateTime p3)
	{
		if (p2 > p3)
		{
			throw new ArgumentException("start >= end");
		}
		if (p1 >= p2)
		{
			return p1 < p3;
		}
		return false;
	}

	public static bool InRange(this DateTime p1, DateRange p2)
	{
		return p2.Includes(p1);
	}

	public static bool IsAfter(this DateTime p1, DateRange p2)
	{
		return p1 > p2.End;
	}

	public static bool IsBefore(this DateTime p1, DateRange p2)
	{
		return p1 < p2.Start;
	}

	public static bool EqualsYearMonthDay(this DateTime p1, DateTime p2)
	{
		if (p1.Year == p2.Year && p1.Month == p2.Month)
		{
			return p1.Day == p2.Day;
		}
		return false;
	}
}
