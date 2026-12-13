using System;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectSeasonDateHelper
{
	public static DateTime _0024gfc()
	{
		return TimeCaculate.GetLastTimeInOneDay(TimeCaculate.GetNextWeekTime(DateTime.Now, 0, 23));
	}

	public static DateTime _0024Gfc()
	{
		return _0024gfc().AddDays(-7.0);
	}

	public static DateTime _0024hfc(DateTime _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectWeekRewardBegin);
		if (num > 0)
		{
			num *= -1;
		}
		return _1.AddMinutes(num);
	}

	public static int _0024Hfc(DateTime _1)
	{
		return _1.Year * 10000 + _1.Month * 100 + _1.Day;
	}
}
