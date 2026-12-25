using System;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectSeasonDateHelper
{
	public static DateTime _0024Tic()
	{
		return TimeCaculate.GetLastTimeInOneDay(TimeCaculate.GetNextWeekTime(DateTime.Now, 0, 23));
	}

	public static DateTime _0024uic()
	{
		return _0024Tic().AddDays(-7.0);
	}

	public static DateTime _0024Uic(DateTime p1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectWeekRewardBegin);
		if (num > 0)
		{
			num *= -1;
		}
		return p1.AddMinutes(num);
	}

	public static int _0024vic(DateTime p1)
	{
		return p1.Year * 10000 + p1.Month * 100 + p1.Day;
	}
}
