using System;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectSeasonDateHelper
{
	public static DateTime _0024FHc()
	{
		return TimeCaculate.GetLastTimeInOneDay(TimeCaculate.GetNextWeekTime(DateTime.Now, 0, 23));
	}

	public static DateTime _0024gHc()
	{
		return _0024FHc().AddDays(-7.0);
	}

	public static DateTime _0024GHc(DateTime _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectWeekRewardBegin);
		if (num > 0)
		{
			num *= -1;
		}
		return _1.AddMinutes(num);
	}

	public static int _0024hHc(DateTime _1)
	{
		return _1.Year * 10000 + _1.Month * 100 + _1.Day;
	}
}
