using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenYanYiPlotUtil
{
	public static bool IsActivityOpen(bool p1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FengShen, p1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (!activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_FengShenStory);
	}

	public static ConfigDataUnrealSeaSetting GetActivityConfigData()
	{
		if (!IsActivityOpen())
		{
			return null;
		}
		int num = GetActivityInfo()._0024eke();
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == num)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static List<ConfigDataUnrealSeaInfo> GetAllUnrealSeaInfos()
	{
		ConfigDataUnrealSeaSetting activityConfigData = GetActivityConfigData();
		if (activityConfigData == null)
		{
			return new List<ConfigDataUnrealSeaInfo>();
		}
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		for (int i = activityConfigData.StartID; i <= activityConfigData.EndID; i++)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i));
		}
		return list;
	}

	public static ConfigDataUnrealSeaLevelInfo GetUnrealSeaLevelInfo(int p1)
	{
		int battleSectionId = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1).BattleSectionId;
		if (battleSectionId != 0)
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(battleSectionId);
			return ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		}
		return null;
	}

	public static List<ConfigDataUnrealSeaLevelInfo> GetAllUnrealSeaLevelInfos()
	{
		List<ConfigDataUnrealSeaLevelInfo> list = new List<ConfigDataUnrealSeaLevelInfo>();
		foreach (ConfigDataUnrealSeaInfo allUnrealSeaInfo in GetAllUnrealSeaInfos())
		{
			list.Add(GetUnrealSeaLevelInfo(allUnrealSeaInfo.ID));
		}
		return list;
	}

	public static int GetCurrentUnlockLevelID()
	{
		List<ConfigDataUnrealSeaLevelInfo> allUnrealSeaLevelInfos = GetAllUnrealSeaLevelInfos();
		for (int i = 0; i < allUnrealSeaLevelInfos.Count; i++)
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = allUnrealSeaLevelInfos.get_Item(i);
			if (!GameStaticVar.gamePlayer._0024Rae(GetActivityInfo()._0024eke(), configDataUnrealSeaLevelInfo.ID, out var _))
			{
				return allUnrealSeaLevelInfos.get_Item(i - 1).ID;
			}
		}
		return allUnrealSeaLevelInfos.get_Item(allUnrealSeaLevelInfos.Count - 1).ID;
	}

	public static int GetLevelNumByID(int p1)
	{
		return GetAllUnrealSeaLevelInfos().FindIndex((ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo) => configDataUnrealSeaLevelInfo.ID == p1) + 1;
	}

	public static void SetUnlockedSectionVisited(int p1)
	{
		Singleton<FengShenYanYiPlotLocalDataManager>.Instance.SetUnlockedSectionVisited(p1);
	}

	public static bool IsUnlockedSectionVisited(int p1)
	{
		return Singleton<FengShenYanYiPlotLocalDataManager>.Instance.IsUnlockedSectionVisited(p1);
	}

	public static bool IsFirstEnterActivity()
	{
		List<ConfigDataUnrealSeaInfo> allUnrealSeaInfos = GetAllUnrealSeaInfos();
		if (allUnrealSeaInfos.Count == 0)
		{
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = allUnrealSeaInfos.get_Item(0);
		ConfigDataUnrealSeaLevelInfo unrealSeaLevelInfo = GetUnrealSeaLevelInfo(configDataUnrealSeaInfo.ID);
		bool flag = IsUnlockedSectionVisited(configDataUnrealSeaInfo.ID);
		bool flag2 = GameStaticVar.gamePlayer._0024qae(unrealSeaLevelInfo.ID);
		if (!flag)
		{
			return !flag2;
		}
		return false;
	}
}
