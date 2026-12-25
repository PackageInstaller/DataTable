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
	public static int FindUnRealSeaInfoByBattleLvID(ConfigDataUnrealSeaSetting p1, int p2)
	{
		for (int i = p1.StartID; i <= p1.EndID; i++)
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
				if (num == p2)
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

	public static bool CheckSectionOpen(int p1, int p2, bool p3 = false)
	{
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024Rae(p1, p2, out p4))
		{
			if (p3)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
				if (iLBOperationalActivityBase != null && p4 == 7310)
				{
					DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
					DateTime dateTime = iLBOperationalActivityBase._0024Gke();
					ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
					if (configDataUnrealSeaInfo.DaysSinceFuncOpen > 0)
					{
						DateTime p5 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
						p5 = GameStaticVar.gamePlayer._0024FJD(p5);
						if (currServerTime < p5)
						{
							TimeSpan timeSpan = p5 - currServerTime;
							if (timeSpan.Days > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), timeSpan.Days + 1));
								return false;
							}
							if (timeSpan.Hours > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XFormat_X_Hour), timeSpan.Hours)));
								return false;
							}
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Format_Minute), (timeSpan.Minutes <= 0) ? 1 : timeSpan.Minutes)));
							return false;
						}
					}
				}
				TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
	}

	public static void JumpUnrealSeaWithPermanentActivity(int p1, UIIntent p2)
	{
		if (ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1) == 0)
		{
			return;
		}
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_UnrealSea, out p3))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_UnrealSea);
			return;
		}
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == p1)
			{
				if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_Default)
				{
					UnRealSeaManualUITask_V5.StartUITask(p1, 0, p2);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ShenMo)
				{
					UnrealSeaShenMoUITask.StartUITaskByActivityId(p2, p1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
				{
					CTriditionalStyleStoryUITask.StartUITaskByActivityId(p2, p1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_BLZC)
				{
					UnRealSea3DBLZCMainUITask.StartUITask(p2, p1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_SanGuoXHCM)
				{
					UnRealSeaSanGuoXHCMUITask.StartUITask(p2, p1);
				}
				else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
				{
					TaiWuUnrealSeaUITask.StartUITask(p2, p1);
				}
				break;
			}
		}
	}

	public static bool HasNewSection(int p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo == null)
		{
			return false;
		}
		if (!activityInfo._0024Kke(currServerTime) || activityInfo._0024jke(currServerTime))
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, UnnaturalTimeCalculator._0024bNb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear) || OperateActivityUIUtil.IsPastActivity(p1))
		{
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == p1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		List<int> p2 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_UnrealSea, GetReadSectionIndex(p1), out p2);
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		int p3 = 0;
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null && GameStaticVar.gamePlayer._0024Rae(p1, i, out p3) && !p2.Contains(i))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetSectionRead(int p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo == null || !activityInfo._0024Kke(currServerTime) || activityInfo._0024jke(currServerTime))
		{
			return;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == p1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting == null)
		{
			return;
		}
		int p2 = 0;
		List<int> list = new List<int>();
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null && GameStaticVar.gamePlayer._0024Rae(p1, i, out p2))
			{
				list.Add(i);
			}
		}
		int readSectionIndex = GetReadSectionIndex(p1);
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_UnrealSea, readSectionIndex);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_UnrealSea, readSectionIndex, list);
	}

	private static int GetReadSectionIndex(int p1)
	{
		return p1 * 100 + 1;
	}

	public static bool IsUnrealSeaSettingOpen(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2))
		{
			return false;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1);
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(unrealSeaSettingIdByActivityId);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(unrealSeaSettingIdByActivityId);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo == null && configDataTianDiCollectGodDemonStoryInfo == null && configDataTianDiCollectXunTianJiInfo == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2))
		{
			return false;
		}
		return OperateActivityUIUtil.IsActivityOpen(p1, p2);
	}

	public static bool IsUnrealSeaSectionCompleteEx(int p1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024Qae(p1))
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
			if (!GameStaticVar.gamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID))
			{
				return false;
			}
			num = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? configDataUnrealSeaLevelInfo.Next : 0);
		}
		return true;
	}

	public static bool HaveStoreRedPoint(int p1)
	{
		if (!IsActivityOpen(p1))
		{
			return false;
		}
		return StrangeMazeUtil.HasExchangeNewGood(p1);
	}

	public static bool HaveAchieveStarRedPoint(int p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		int activityID = configDataUnrealSeaSetting.ActivityID;
		if (!IsActivityOpen(activityID))
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024Wae(activityID);
		for (int i = configDataUnrealSeaSetting.RewardStartID; i <= configDataUnrealSeaSetting.RewardEndID; i++)
		{
			ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(i);
			if (configDataUnrealSeaStarRewardInfo != null && num >= configDataUnrealSeaStarRewardInfo.StarCount && !GameStaticVar.gamePlayer._0024Vae(i))
			{
				return true;
			}
		}
		return false;
	}
}
