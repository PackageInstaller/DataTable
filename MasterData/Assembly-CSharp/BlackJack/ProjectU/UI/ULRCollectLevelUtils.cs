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

	public static bool IsActivityOpen(bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GreenSnake, _1))
		{
			return false;
		}
		if (!activityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static int GetBoxIdByUnrealSeaSettingId(int _1)
	{
		foreach (ConfigDataULRBoxInfo value in ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo().Values)
		{
			if (value.GetRelatedUnrealSeaSetting() == _1)
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static int GetUnrealSeaSettingIdByActivityId(int _1)
	{
		foreach (ConfigDataUnrealSeaSetting value in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting().Values)
		{
			if (value.ActivityID == _1)
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static bool HasRedPoint(int _1, int _1, bool _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024PzD(_1, _1, out _2))
		{
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			bool result = false;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
			{
				bool flag = GameStaticVar.gamePlayer._0024OzD(_1);
				if ((configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario && !flag) || (_1 && !flag))
				{
					result = true;
				}
			}
			return result;
		}
		return GameStaticVar.gamePlayer._0024OzD(_1);
	}
}
