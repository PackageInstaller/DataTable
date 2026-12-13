using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public static class FlopGameMissionUIHelper
{
	public static List<ConfigDataMissionInfo> GetFlopGameWeeklyMissionConfigs(bool _1)
	{
		List<ConfigDataMissionInfo> list = new List<ConfigDataMissionInfo>(16);
		foreach (KeyValuePair<int, ConfigDataMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMissionInfo())
		{
			ConfigDataMissionInfo value = item.Value;
			if (value.MissionType == MissionType.MissionType_TearlessGateWeekly)
			{
				list.Add(value);
			}
		}
		if (_1 && list.Count > 0)
		{
			list.Sort(SortMissionConfigsCommon);
		}
		return list;
	}

	public static int SortMissionConfigsCommon(ConfigDataMissionInfo _1, ConfigDataMissionInfo _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = gamePlayer._0024URD(_1.ID);
		int num = ((iLBGamePlayerProcessingMissionBase != null) ? ((!iLBGamePlayerProcessingMissionBase._0024hBe()) ? 1 : 2) : ((!gamePlayer._0024ZRD(_1.ID)) ? 1 : 0));
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = gamePlayer._0024URD(_1.ID);
		int num2 = ((iLBGamePlayerProcessingMissionBase2 != null) ? ((!iLBGamePlayerProcessingMissionBase2._0024hBe()) ? 1 : 2) : ((!gamePlayer._0024ZRD(_1.ID)) ? 1 : 0));
		if (num != num2)
		{
			return -num.CompareTo(num2);
		}
		if (_1.SortId != _1.SortId)
		{
			return _1.SortId.CompareTo(_1.SortId);
		}
		return _1.ID.CompareTo(_1.ID);
	}

	public static bool UpdateMissionEntryRedPoint()
	{
		return false;
	}

	public static bool HasMissionEntryRedPoint()
	{
		int num = 1;
		try
		{
			for (int i = 0; i < num; i++)
			{
				if (HasMissionTabRedPoint((FlopGameMissionTab)i))
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
		return false;
	}

	public static bool HasMissionTabRedPoint(FlopGameMissionTab _1)
	{
		if (_1 == FlopGameMissionTab.WeeklyMissionTab)
		{
			return GetFlopGameWeeklyMissionConfigs(_1: false).Any((ConfigDataMissionInfo configDataMissionInfo) => GameStaticVar.gamePlayer._0024URD(configDataMissionInfo.ID)?._0024hBe() ?? false);
		}
		return false;
	}
}
