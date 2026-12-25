using System;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class UnnaturalTimeCalculator
{
	public static DateTime _0024ANb(DateTime p1)
	{
		return TimeCaculate.GetInitialTimeInOneDay(p1).AddHours(5.0);
	}

	public static DateTime _0024bNb(DateTime p1)
	{
		int num = 0;
		if (p1.Hour < 5)
		{
			num = -1;
		}
		return TimeCaculate.GetInitialTimeInOneDay(p1).AddHours(5.0).AddDays(num);
	}

	public static DateTime _0024BNb(DateTime p1, int p2, int p3)
	{
		if (p2 < 1)
		{
			p2 = 1;
		}
		if (p3 < 0 || p3 > 23)
		{
			p3 = 0;
		}
		if (p1.Hour < p3)
		{
			p2--;
		}
		return new DateTime(p1.Year, p1.Month, p1.Day, p3, 0, 0).AddDays(p2);
	}

	public static int _0024cNb(DateTime p1)
	{
		DateTime dateTime = _0024bNb(p1);
		return (int)(p1 - dateTime).TotalSeconds;
	}

	public static DateTime _0024CNb(DateTime p1, DayOfWeek p2, int p3)
	{
		int num = 7 - (p1.DayOfWeek - p2);
		if ((p1.DayOfWeek == p2 && p1.Hour < p3) || p1.DayOfWeek < p2)
		{
			num = p2 - p1.DayOfWeek;
		}
		return p1.Date.AddDays(num).AddHours(p3);
	}

	public static DateTime _0024dNb(DateTime p1)
	{
		DayOfWeek dayOfWeek = DayOfWeek.Monday;
		int num = 5;
		int num2 = 7 - (p1.DayOfWeek - dayOfWeek);
		if ((p1.DayOfWeek == dayOfWeek && p1.Hour < num) || p1.DayOfWeek < dayOfWeek)
		{
			num2 = dayOfWeek - p1.DayOfWeek;
		}
		return p1.Date.AddDays(num2).AddHours(num);
	}

	public static DateTime _0024DNb(DateTime p1)
	{
		int num = 5;
		if (p1.Hour < num && p1.Day == 1)
		{
			return p1.Date.AddHours(num);
		}
		return new DateTime(p1.Year, p1.Month, 1, num, 0, 0).AddMonths(1);
	}

	public static DateTime _0024eNb(DateTime p1, int p2)
	{
		int num = 0;
		if (p1.Hour < 5)
		{
			num = -1;
		}
		return TimeCaculate.GetLastTimeInOneDay(p1).AddDays(p2).AddHours(5.0)
			.AddDays(num);
	}

	public static DateTime _0024ENb(DateTime p1)
	{
		if (p1.Hour >= 5)
		{
			return p1.Date.AddDays(1.0).AddHours(5.0);
		}
		return p1.Date.AddHours(5.0);
	}

	public static DateTime _0024fNb(DateTime p1)
	{
		DayOfWeek dayOfWeek = DayOfWeek.Wednesday;
		int num = 5;
		int num2 = 7 - (p1.DayOfWeek - dayOfWeek);
		if ((p1.DayOfWeek == dayOfWeek && p1.Hour < num) || p1.DayOfWeek < dayOfWeek)
		{
			num2 = dayOfWeek - p1.DayOfWeek;
		}
		return p1.Date.AddDays(num2).AddHours(num);
	}
}
