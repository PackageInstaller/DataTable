using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class GaoHuangJunUtils
{
	public static bool IsActivityOpen(bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FuYunZhaoLu, _1))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FuYunZhaoLu, _1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetActivityId());
		if (activityInfo == null || !activityInfo._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static int GetActivityId()
	{
		int num = 0;
		int result = 0;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataUnrealSeaSetting.Activity2Setting)
		{
			if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_OB39 && item.Key > num)
			{
				num = item.Key;
				result = item.Value.ActivityID;
			}
		}
		return result;
	}

	public static int GetUnrealSeaChapterIndexByUnrealSeaLevelId(int _1, int _1)
	{
		int result = -1;
		ConfigDataUnrealSeaSetting value = null;
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out value);
		if (value == null)
		{
			return result;
		}
		int num = value.StartID;
		int num2 = 0;
		while (num <= value.EndID)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(num);
			if (configDataUnrealSeaInfo != null && configDataUnrealSeaInfo.BattleSectionId != 0)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null && _1 >= configDataUnrealSeaBattleSectionInfo.StartLevel && _1 <= configDataUnrealSeaBattleSectionInfo.CompleteLevel)
				{
					result = num2;
					break;
				}
			}
			num++;
			num2++;
		}
		return result;
	}

	public static bool IsUnrealSeaChapterLastLevel(int _1, int _1, out int _1)
	{
		_1 = -1;
		ConfigDataUnrealSeaSetting value = null;
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out value);
		if (value == null)
		{
			return false;
		}
		int num = value.StartID;
		int num2 = 0;
		while (num <= value.EndID)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(num);
			if (configDataUnrealSeaInfo != null && configDataUnrealSeaInfo.BattleSectionId != 0)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null && _1 >= configDataUnrealSeaBattleSectionInfo.StartLevel && _1 <= configDataUnrealSeaBattleSectionInfo.CompleteLevel)
				{
					_1 = num2;
					if (_1 != configDataUnrealSeaBattleSectionInfo.CompleteLevel)
					{
						break;
					}
					return true;
				}
			}
			num++;
			num2++;
		}
		return false;
	}

	public static void UpdateRedPoint()
	{
		bool flag = IsActivityOpen();
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GAOHUANGJUN_UNREALSEA, (flag && IsUnrealSeaShowRedPoint()) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GAOHUANGJUNSTORE_EXCHANGESTORE, (flag && IsExchangeStoreShowRedPoint()) ? 1 : 0);
		MiniGameShiLiPoHelper.UpdateXianJianShiLiPoChallengeRedPoint();
	}

	public static bool IsUnrealSeaShowRedPoint()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1: false))
		{
			return UnRealSeaUtil.HasNewSection(GetActivityId());
		}
		return false;
	}

	public static bool IsExchangeStoreShowRedPoint()
	{
		return StrangeMazeUtil.HasExchangeNewGood(GetActivityId());
	}
}
