using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class StoreItemRefreshHelper
{
	public static DateTime _0024pdb(StoreItemRefreshType _1, int _1, DateTime _1, long _1 = 0L)
	{
		DateTime dateTime = ((_1 == 0L) ? _1 : new DateTime(_1));
		if (dateTime > _1)
		{
			return dateTime;
		}
		switch (_1)
		{
		case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
		{
			if (_1 <= 0)
			{
				return DateTime.MaxValue;
			}
			int num = (int)(_1 - dateTime).TotalHours / 24 / _1 + 1;
			int num2 = _1 * num;
			return UnnaturalTimeCalculator._0024vMb(dateTime).AddDays(num2);
		}
		case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
			return UnnaturalTimeCalculator._0024xMb(_1);
		case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
			return UnnaturalTimeCalculator._0024XMb(_1);
		case StoreItemRefreshType.StoreItemRefreshType_DiscontinuousFixedTime:
			return UnnaturalTimeCalculator._0024vMb(_1).AddDays(_1);
		default:
			return DateTime.MaxValue;
		}
	}
}
