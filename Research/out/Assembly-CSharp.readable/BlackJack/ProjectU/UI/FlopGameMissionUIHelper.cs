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
	public static List<ConfigDataMissionInfo> GetFlopGameWeeklyMissionConfigs(bool p1)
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
		if (p1 && list.Count > 0)
		{
			list.Sort(SortMissionConfigsCommon);
		}
		return list;
	}

	public static int SortMissionConfigsCommon(ConfigDataMissionInfo p1, ConfigDataMissionInfo p2)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = gamePlayer._0024oyD(p1.ID);
		int num = ((iLBGamePlayerProcessingMissionBase != null) ? ((!iLBGamePlayerProcessingMissionBase._0024ije()) ? 1 : 2) : ((!gamePlayer._0024tyD(p1.ID)) ? 1 : 0));
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = gamePlayer._0024oyD(p2.ID);
		int num2 = ((iLBGamePlayerProcessingMissionBase2 != null) ? ((!iLBGamePlayerProcessingMissionBase2._0024ije()) ? 1 : 2) : ((!gamePlayer._0024tyD(p2.ID)) ? 1 : 0));
		if (num != num2)
		{
			return -num.CompareTo(num2);
		}
		if (p1.SortId != p2.SortId)
		{
			return p1.SortId.CompareTo(p2.SortId);
		}
		return p1.ID.CompareTo(p2.ID);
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

	public static bool HasMissionTabRedPoint(FlopGameMissionTab p1)
	{
		if (p1 == FlopGameMissionTab.WeeklyMissionTab)
		{
			return GetFlopGameWeeklyMissionConfigs(p1: false).Any((ConfigDataMissionInfo configDataMissionInfo) => GameStaticVar.gamePlayer._0024oyD(configDataMissionInfo.ID)?._0024ije() ?? false);
		}
		return false;
	}
}
