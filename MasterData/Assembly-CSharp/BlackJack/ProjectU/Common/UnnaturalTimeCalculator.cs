using System;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class UnnaturalTimeCalculator
{
	public static DateTime _0024rMb(DateTime _1)
	{
		return TimeCaculate.GetInitialTimeInOneDay(_1).AddHours(5.0);
	}

	public static DateTime _0024RMb(DateTime _1)
	{
		int num = 0;
		if (_1.Hour < 5)
		{
			num = -1;
		}
		return TimeCaculate.GetInitialTimeInOneDay(_1).AddHours(5.0).AddDays(num);
	}

	public static DateTime _0024sMb(DateTime _1, int _1, int _1)
	{
		if (_1 < 1)
		{
			_1 = 1;
		}
		if (_1 < 0 || _1 > 23)
		{
			_1 = 0;
		}
		if (_1.Hour < _1)
		{
			_1--;
		}
		return new DateTime(_1.Year, _1.Month, _1.Day, _1, 0, 0).AddDays(_1);
	}

	public static int _0024SMb(DateTime _1)
	{
		DateTime dateTime = _0024RMb(_1);
		return (int)(_1 - dateTime).TotalSeconds;
	}

	public static DateTime _0024tMb(DateTime _1, DayOfWeek _1, int _1)
	{
		int num = 7 - (_1.DayOfWeek - _1);
		if ((_1.DayOfWeek == _1 && _1.Hour < _1) || _1.DayOfWeek < _1)
		{
			num = _1 - _1.DayOfWeek;
		}
		return _1.Date.AddDays(num).AddHours(_1);
	}

	public static DateTime _0024TMb(DateTime _1)
	{
		DayOfWeek dayOfWeek = DayOfWeek.Monday;
		int num = 5;
		int num2 = 7 - (_1.DayOfWeek - dayOfWeek);
		if ((_1.DayOfWeek == dayOfWeek && _1.Hour < num) || _1.DayOfWeek < dayOfWeek)
		{
			num2 = dayOfWeek - _1.DayOfWeek;
		}
		return _1.Date.AddDays(num2).AddHours(num);
	}

	public static DateTime _0024uMb(DateTime _1)
	{
		int num = 5;
		if (_1.Hour < num && _1.Day == 1)
		{
			return _1.Date.AddHours(num);
		}
		return new DateTime(_1.Year, _1.Month, 1, num, 0, 0).AddMonths(1);
	}

	public static DateTime _0024UMb(DateTime _1, int _1)
	{
		int num = 0;
		if (_1.Hour < 5)
		{
			num = -1;
		}
		return TimeCaculate.GetLastTimeInOneDay(_1).AddDays(_1).AddHours(5.0)
			.AddDays(num);
	}

	public static DateTime _0024vMb(DateTime _1)
	{
		if (_1.Hour >= 5)
		{
			return _1.Date.AddDays(1.0).AddHours(5.0);
		}
		return _1.Date.AddHours(5.0);
	}

	public static DateTime _0024VMb(DateTime _1)
	{
		DayOfWeek dayOfWeek = DayOfWeek.Wednesday;
		int num = 5;
		int num2 = 7 - (_1.DayOfWeek - dayOfWeek);
		if ((_1.DayOfWeek == dayOfWeek && _1.Hour < num) || _1.DayOfWeek < dayOfWeek)
		{
			num2 = dayOfWeek - _1.DayOfWeek;
		}
		return _1.Date.AddDays(num2).AddHours(num);
	}
}
