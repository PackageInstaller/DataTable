using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class ULRCollectLevelUtils
{
	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_GreenSnake);
	}

	public static bool IsActivityOpen(bool p1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GreenSnake, p1))
		{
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

	public static int GetBoxIdByUnrealSeaSettingId(int p1)
	{
		foreach (ConfigDataULRBoxInfo value in ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo().Values)
		{
			if (value.GetRelatedUnrealSeaSetting() == p1)
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static int GetUnrealSeaSettingIdByActivityId(int p1)
	{
		foreach (ConfigDataUnrealSeaSetting value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting().Values)
		{
			if (value.ActivityID == p1)
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static bool HasRedPoint(int p1, int p2, bool p3)
	{
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024Rae(p1, p2, out p4))
		{
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			bool result = false;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
			{
				bool flag = GameStaticVar.gamePlayer._0024Qae(p2);
				if ((configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario && !flag) || (p3 && !flag))
				{
					result = true;
				}
			}
			return result;
		}
		return GameStaticVar.gamePlayer._0024Qae(p2);
	}
}
