using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class RiftUnrealSeaUtil
{
	public static bool IsUnrealSeaActivityOpen(bool _1)
	{
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = GameStaticVar.gamePlayer._0024uWD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(configDataRiftUnrealSeaInfo.ActivityID);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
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
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = GameStaticVar.gamePlayer._0024uWD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(configDataRiftUnrealSeaInfo.ActivityID);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, UnnaturalTimeCalculator._0024vMb(currServerTime).DayOfYear))
		{
			return true;
		}
		foreach (ConfigDataRiftSectionExtInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionExtInfo().Values)
		{
			if (ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(value.ChapterId).EntryId == configDataRiftUnrealSeaInfo.ID)
			{
				int  = 0;
				if (value.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario && IsLevelUnlock(value.ID, out ) && !GameStaticVar.gamePlayer._0024RWD(value.ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsChapterUnlock(int _1, int _1, bool _1 = false)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		int preChapterId = GetPreChapterId(_1);
		bool flag = preChapterId == 0 || IsChapterPass(preChapterId);
		if (_1 && !flag)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OldRegionTip1);
		}
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(_1);
		DateTime dateTime = iLBOperationalActivityBase._0024RIe().AddDays(configDataRiftUnrealSeaChapterInfo.DaysSinceFuncOpen);
		bool flag2 = dateTime < GameStaticVar.playerContext.GetCurrServerTime();
		if (_1 && !flag2)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CommonUnlockTimeTip), UIUtility.TimeSpanToString(dateTime - GameStaticVar.playerContext.GetCurrServerTime())));
		}
		return flag & flag2;
	}

	public static int GetPreChapterId(int _1)
	{
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(_1);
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

	public static bool IsChapterPass(int _1)
	{
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(_1);
		if (configDataRiftUnrealSeaChapterInfo == null)
		{
			return false;
		}
		int _2 = 0;
		return GameStaticVar.gamePlayer._0024aPD(configDataRiftUnrealSeaChapterInfo.CompletedCond, out _2);
	}

	public static bool IsChapterPrefectPass(int _1)
	{
		if (!IsChapterPass(_1))
		{
			return false;
		}
		bool result = true;
		foreach (int chapterLevel in GetChapterLevelList(_1))
		{
			if (!GameStaticVar.gamePlayer._0024RWD(chapterLevel))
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
					if (GameStaticVar.gamePlayer._0024wJd(battleAchievementId))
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

	public static List<int> GetChapterLevelList(int _1)
	{
		List<int> list = new List<int>();
		foreach (ConfigDataRiftSectionExtInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionExtInfo().Values)
		{
			if (value.ChapterId == _1)
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static bool IsLevelUnlock(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(_1);
		if (configDataRiftSectionExtInfo.DaysSinceActivity > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_RiftNewChapter);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024RIe().AddDays(configDataRiftSectionExtInfo.DaysSinceActivity) > GameStaticVar.playerContext.GetCurrServerTime())
			{
				_1 = 3318;
				return false;
			}
		}
		if (configDataRiftSectionExtInfo.PreSection > 0 && !GameStaticVar.gamePlayer._0024RWD(configDataRiftSectionExtInfo.PreSection))
		{
			_1 = 3311;
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024aPD(configDataRiftSectionExtInfo.UnlockCond, out _1))
		{
			return false;
		}
		return true;
	}

	public static bool IsNewChapterActivityChapter(int _1)
	{
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = GameStaticVar.gamePlayer._0024uWD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			return false;
		}
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(_1);
		if (configDataRiftSectionExtInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(configDataRiftSectionExtInfo.ChapterId).EntryId == configDataRiftUnrealSeaInfo.ID;
	}
}
