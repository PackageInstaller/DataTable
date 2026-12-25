using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class RiftUnrealSeaUtil
{
	public static bool IsUnrealSeaActivityOpen(bool p1)
	{
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = GameStaticVar.gamePlayer._0024wXD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(configDataRiftUnrealSeaInfo.ActivityID);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		return true;
	}

	public static bool HasRedPoint()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = GameStaticVar.gamePlayer._0024wXD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(configDataRiftUnrealSeaInfo.ActivityID);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, UnnaturalTimeCalculator._0024bNb(currServerTime).DayOfYear))
		{
			return true;
		}
		foreach (ConfigDataRiftSectionExtInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionExtInfo().Values)
		{
			if (ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(value.ChapterId).EntryId == configDataRiftUnrealSeaInfo.ID)
			{
				int p = 0;
				if (value.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario && IsLevelUnlock(value.ID, out p) && !GameStaticVar.gamePlayer._0024TXD(value.ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsChapterUnlock(int p1, int p2, bool p3 = false)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			if (p3)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		int preChapterId = GetPreChapterId(p2);
		bool flag = preChapterId == 0 || IsChapterPass(preChapterId);
		if (p3 && !flag)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OldRegionTip1);
		}
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(p2);
		DateTime dateTime = iLBOperationalActivityBase._0024Gke().AddDays(configDataRiftUnrealSeaChapterInfo.DaysSinceFuncOpen);
		bool flag2 = dateTime < GameStaticVar.playerContext.GetCurrServerTime();
		if (p3 && !flag2)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CommonUnlockTimeTip), UIUtility.TimeSpanToString(dateTime - GameStaticVar.playerContext.GetCurrServerTime())));
		}
		return flag & flag2;
	}

	public static int GetPreChapterId(int p1)
	{
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(p1);
		if (configDataRiftUnrealSeaChapterInfo == null)
		{
			return 0;
		}
		List<int> list = new List<int>();
		foreach (ConfigDataRiftUnrealSeaChapterInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftUnrealSeaChapterInfo().Values)
		{
			if (configDataRiftUnrealSeaChapterInfo.EntryId == value.EntryId)
			{
				list.Add(value.ID);
			}
		}
		int num = list.IndexOf(configDataRiftUnrealSeaChapterInfo.ID) - 1;
		if (num >= 0)
		{
			return list.get_Item(num);
		}
		return 0;
	}

	public static bool IsChapterPass(int p1)
	{
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(p1);
		if (configDataRiftUnrealSeaChapterInfo == null)
		{
			return false;
		}
		int p2 = 0;
		return GameStaticVar.gamePlayer._0024cQD(configDataRiftUnrealSeaChapterInfo.CompletedCond, out p2);
	}

	public static bool IsChapterPrefectPass(int p1)
	{
		if (!IsChapterPass(p1))
		{
			return false;
		}
		bool result = true;
		foreach (int chapterLevel in GetChapterLevelList(p1))
		{
			if (!GameStaticVar.gamePlayer._0024TXD(chapterLevel))
			{
				result = false;
				break;
			}
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(chapterLevel);
			ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
			if (configDataRiftLevelInfo == null)
			{
				continue;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
			int count = configDataBattleSceneInfo.BattleAchievementIds.Count;
			int num = 0;
			if (count > 0)
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					if (GameStaticVar.gamePlayer._0024yKd(battleAchievementId))
					{
						num++;
					}
				}
			}
			if (num < count)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static List<int> GetChapterLevelList(int p1)
	{
		List<int> list = new List<int>();
		foreach (ConfigDataRiftSectionExtInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionExtInfo().Values)
		{
			if (value.ChapterId == p1)
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static bool IsLevelUnlock(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(p1);
		if (configDataRiftSectionExtInfo.DaysSinceActivity > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_RiftNewChapter);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024Gke().AddDays(configDataRiftSectionExtInfo.DaysSinceActivity) > GameStaticVar.playerContext.GetCurrServerTime())
			{
				p2 = 3318;
				return false;
			}
		}
		if (configDataRiftSectionExtInfo.PreSection > 0 && !GameStaticVar.gamePlayer._0024TXD(configDataRiftSectionExtInfo.PreSection))
		{
			p2 = 3311;
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024cQD(configDataRiftSectionExtInfo.UnlockCond, out p2))
		{
			return false;
		}
		return true;
	}

	public static bool IsNewChapterActivityChapter(int p1)
	{
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = GameStaticVar.gamePlayer._0024wXD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			return false;
		}
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(p1);
		if (configDataRiftSectionExtInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(configDataRiftSectionExtInfo.ChapterId).EntryId == configDataRiftUnrealSeaInfo.ID;
	}
}
