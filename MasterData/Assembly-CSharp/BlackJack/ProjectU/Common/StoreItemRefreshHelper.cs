using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class StoreItemRefreshHelper
{
	public static DateTime _0024UDb(StoreItemRefreshType p1, int p2, DateTime p3, long p4 = 0L)
	{
		DateTime dateTime = ((p4 == 0L) ? p3 : new DateTime(p4));
		if (dateTime > p3)
		{
			return dateTime;
		}
		switch (p1)
		{
		case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
		{
			if (p2 <= 0)
			{
				return DateTime.MaxValue;
			}
			int num = (int)(p3 - dateTime).TotalHours / 24 / p2 + 1;
			int num2 = p2 * num;
			return UnnaturalTimeCalculator._0024bNb(dateTime).AddDays(num2);
		}
		case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
			return UnnaturalTimeCalculator._0024dNb(p3);
		case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
			return UnnaturalTimeCalculator._0024DNb(p3);
		case StoreItemRefreshType.StoreItemRefreshType_DiscontinuousFixedTime:
			return UnnaturalTimeCalculator._0024bNb(p3).AddDays(p2);
		default:
			return DateTime.MaxValue;
		}
	}
}
