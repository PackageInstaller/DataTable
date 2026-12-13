using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaUtil
{
	public static int FindUnRealSeaInfoByBattleLvID(ConfigDataUnrealSeaSetting _1, int _1)
	{
		for (int i = _1.StartID; i <= _1.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo == null)
			{
				continue;
			}
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo == null)
			{
				continue;
			}
			int num = configDataUnrealSeaBattleSectionInfo.StartLevel;
			do
			{
				if (num == _1)
				{
					return i;
				}
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(num);
				if (configDataUnrealSeaLevelInfo == null)
				{
					break;
				}
				num = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? configDataUnrealSeaLevelInfo.Next : 0);
			}
			while (num > 0);
		}
		return 0;
	}

	public static bool CheckSectionOpen(int _1, int _1, bool _1 = false)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024PzD(_1, _1, out _2))
		{
			if (_1)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
				if (iLBOperationalActivityBase != null && _2 == 7310)
				{
					DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
					DateTime dateTime = iLBOperationalActivityBase._0024RIe();
					ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
					if (configDataUnrealSeaInfo.DaysSinceFuncOpen > 0)
					{
						DateTime dateTime2 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
						dateTime2 = GameStaticVar.gamePlayer._0024DID(dateTime2);
						if (currServerTime < dateTime2)
						{
							TimeSpan timeSpan = dateTime2 - currServerTime;
							if (timeSpan.Days > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityUnLockAfterDays), timeSpan.Days + 1));
								return false;
							}
							if (timeSpan.Hours > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XFormat_X_Hour), timeSpan.Hours)));
								return false;
							}
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Format_Minute), (timeSpan.Minutes <= 0) ? 1 : timeSpan.Minutes)));
							return false;
						}
					}
				}
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
	}

	public static void JumpUnrealSeaWithPermanentActivity(int _1, UIIntent _1)
	{
		if (ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1) == 0)
		{
			return;
		}
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_UnrealSea, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_UnrealSea);
			return;
		}
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == _1)
			{
				if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_Default)
				{
					UnRealSeaManualUITask_V5.StartUITask(_1, 0, _1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ShenMo)
				{
					UnrealSeaShenMoUITask.StartUITaskByActivityId(_1, _1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
				{
					CTriditionalStyleStoryUITask.StartUITaskByActivityId(_1, _1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_BLZC)
				{
					UnRealSea3DBLZCMainUITask.StartUITask(_1, _1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_SanGuoXHCM)
				{
					UnRealSeaSanGuoXHCMUITask.StartUITask(_1, _1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
				{
					TaiWuUnrealSeaUITask.StartUITask(_1, _1);
				}
				break;
			}
		}
	}

	public static bool HasNewSection(int _1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null)
		{
			return false;
		}
		if (!activityInfo._0024VIe(currServerTime) || activityInfo._0024uIe(currServerTime))
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, UnnaturalTimeCalculator._0024vMb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear) || OperateActivityUIUtil.IsPastActivity(_1))
		{
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == _1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_UnrealSea, GetReadSectionIndex(_1), out _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		int _3 = 0;
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null && GameStaticVar.gamePlayer._0024PzD(_1, i, out _3) && !_2.Contains(i))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetSectionRead(int _1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null || !activityInfo._0024VIe(currServerTime) || activityInfo._0024uIe(currServerTime))
		{
			return;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == _1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting == null)
		{
			return;
		}
		int _2 = 0;
		List<int> list = new List<int>();
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null && GameStaticVar.gamePlayer._0024PzD(_1, i, out _2))
			{
				list.Add(i);
			}
		}
		int readSectionIndex = GetReadSectionIndex(_1);
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_UnrealSea, readSectionIndex);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_UnrealSea, readSectionIndex, list);
	}

	private static int GetReadSectionIndex(int _1)
	{
		return _1 * 100 + 1;
	}

	public static bool IsUnrealSeaSettingOpen(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1))
		{
			return false;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(unrealSeaSettingIdByActivityId);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(unrealSeaSettingIdByActivityId);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null && configDataTianDiCollectGodDemonStoryInfo == null && configDataTianDiCollectXunTianJiInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1))
		{
			return false;
		}
		return OperateActivityUIUtil.IsActivityOpen(_1, _1);
	}

	public static bool IsUnrealSeaSectionCompleteEx(int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024OzD(_1))
		{
			return false;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return true;
		}
		int num = configDataUnrealSeaBattleSectionInfo.StartLevel;
		while (num > 0)
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(num);
			if (configDataUnrealSeaLevelInfo == null)
			{
				break;
			}
			if (!GameStaticVar.gamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID))
			{
				return false;
			}
			num = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? configDataUnrealSeaLevelInfo.Next : 0);
		}
		return true;
	}

	public static bool HaveStoreRedPoint(int _1)
	{
		if (!IsActivityOpen(_1))
		{
			return false;
		}
		return StrangeMazeUtil.HasExchangeNewGood(_1);
	}

	public static bool HaveAchieveStarRedPoint(int _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		int activityID = configDataUnrealSeaSetting.ActivityID;
		if (!IsActivityOpen(activityID))
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024UzD(activityID);
		for (int i = configDataUnrealSeaSetting.RewardStartID; i <= configDataUnrealSeaSetting.RewardEndID; i++)
		{
			ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(i);
			if (configDataUnrealSeaStarRewardInfo != null && num >= configDataUnrealSeaStarRewardInfo.StarCount && !GameStaticVar.gamePlayer._0024TzD(i))
			{
				return true;
			}
		}
		return false;
	}
}
