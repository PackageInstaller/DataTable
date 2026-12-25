using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class NankeDreamUtils
{
	public static int s_achievementCompleteCount = GetAchievementCompletedCount();

	public static string s_currUserID = GameStaticVar.gamePlayer._0024qkD();

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_NanKeYiMeng);
	}

	public static bool IsActivityOpen(bool p1 = false)
	{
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
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_RiftReview, p1))
		{
			return false;
		}
		return true;
	}

	public static ConfigDataRiftReviewInfo GetNankeDreamConfigDataInfo()
	{
		if (!IsActivityOpen())
		{
			Debug.LogWarning("回忆之隙活动未开启");
			return null;
		}
		int num = GetActivityInfo()._0024eke();
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			if (item.Value.ActivityId == num)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static RiftChapterDifficult GetRecommendDifficulty()
	{
		int num = GameStaticVar.gamePlayer._0024wjD();
		foreach (ConfigDataRiftReviewDifficultyInfo item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo().Values.Reverse())
		{
			if (num >= item.RecommendLevel)
			{
				return item.Difficulty;
			}
		}
		return RiftChapterDifficult.RiftChapterDifficult_Hard;
	}

	public static string GetActivityDatetime()
	{
		DateTime dateTime = GetActivityInfo()._0024Gke();
		DateTime dateTime2 = GetActivityInfo()._0024hke();
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
		return dateTime.ToString(text) + "-" + dateTime2.ToString(text);
	}

	public static TimeSpan GetLeftOpenTime(ConfigDataRiftReviewSectionInfo p1)
	{
		if (p1.OpenDay == 0)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_NanKeYiMeng)._0024Gke();
		DateTime dateTime2 = GameStaticVar.gamePlayer._0024PUd();
		DateTime p2 = dateTime.AddDays(p1.OpenDay);
		DateTime dateTime3 = GameStaticVar.gamePlayer._0024FJD(p2);
		if (dateTime2 < dateTime3)
		{
			return dateTime3 - dateTime2;
		}
		return TimeSpan.Zero;
	}

	public static List<ConfigDataRiftReviewAchievementDialogue> GetNankeDreamAchievementDialogueInfos()
	{
		if (!IsActivityOpen())
		{
			Debug.LogWarning("回忆之隙活动未开启");
			return null;
		}
		List<ConfigDataRiftReviewAchievementDialogue> list = new List<ConfigDataRiftReviewAchievementDialogue>();
		int iD = GetNankeDreamConfigDataInfo().ID;
		foreach (ConfigDataRiftReviewAchievementDialogue value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewAchievementDialogue().Values)
		{
			if (value.InfoId == iD)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public static List<int> GetAllAchievementCompletedSections()
	{
		List<int> list = new List<int>();
		ConfigDataRiftReviewInfo nankeDreamConfigDataInfo = GetNankeDreamConfigDataInfo();
		if (nankeDreamConfigDataInfo == null)
		{
			return null;
		}
		foreach (int hardSectionId in nankeDreamConfigDataInfo.HardSectionIds)
		{
			if (GameStaticVar.gamePlayer._0024qde(hardSectionId))
			{
				list.Add(hardSectionId);
			}
		}
		return list;
	}

	public static List<int> GetAllSectionIds()
	{
		List<int> list = new List<int>();
		if (!IsActivityOpen())
		{
			return list;
		}
		list.AddRange(GetNankeDreamConfigDataInfo().RealSectionIds);
		list.AddRange(GetNankeDreamConfigDataInfo().HardSectionIds);
		return list;
	}

	public static int GetAchievementCompletedCount()
	{
		if (!IsActivityOpen())
		{
			return 0;
		}
		int result = GameStaticVar.gamePlayer._0024sde(GetNankeDreamConfigDataInfo().ID);
		string text = GameStaticVar.gamePlayer._0024qkD();
		if (text != s_currUserID)
		{
			s_currUserID = text;
			s_achievementCompleteCount = result;
			return s_achievementCompleteCount;
		}
		return result;
	}

	public static ConfigDataRiftReviewDifficultyInfo GetDifficultyInfo(RiftChapterDifficult p1)
	{
		foreach (ConfigDataRiftReviewDifficultyInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo().Values)
		{
			if (value.Difficulty == p1)
			{
				return value;
			}
		}
		return null;
	}

	public static void SaveCurrentDifficulty(RiftChapterDifficult p1)
	{
		Singleton<NankeDreamLocalDataManager>.Instance.SetDifficulty(p1);
	}

	public static RiftChapterDifficult GetCurrentDifficulty()
	{
		return Singleton<NankeDreamLocalDataManager>.Instance.GetDifficulty();
	}

	public static bool IsFirstEnterActivity()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		return Singleton<NankeDreamLocalDataManager>.Instance.IsFirstEnterActivity();
	}

	public static void RecordFirstEnter()
	{
		if (Singleton<NankeDreamLocalDataManager>.Instance.IsFirstEnterActivity())
		{
			Singleton<NankeDreamLocalDataManager>.Instance.SetFirstEnterActivity(p1: false);
		}
	}

	public static void SetUnlockedSectionVisited(int p1)
	{
		Singleton<NankeDreamLocalDataManager>.Instance.SetUnlockedSectionVisited(p1);
	}

	public static bool IsUnlockedSectionVisited(int p1)
	{
		return Singleton<NankeDreamLocalDataManager>.Instance.IsUnlockedSectionVisited(p1);
	}

	public static void UpdateRedPoint()
	{
		if (!IsActivityOpen())
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NankeDream, 0);
			return;
		}
		UpdateMissionRedPoint();
		UpdateSectionRedPoint();
		int num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Mission);
		int num2 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Level);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NankeDream, num + num2);
	}

	public static void UpdateMissionRedPoint()
	{
		int num = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_RiftReview))
		{
			if (item._0024ije())
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Mission, num);
	}

	public static void UpdateSectionRedPoint()
	{
		int num = 0;
		foreach (int allSectionId in GetAllSectionIds())
		{
			bool flag = GameStaticVar.gamePlayer._0024Pde(allSectionId, out var _);
			bool flag2 = GameStaticVar.gamePlayer._0024qde(allSectionId);
			bool flag3 = IsUnlockedSectionVisited(allSectionId);
			if (flag && !flag2 && !flag3)
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Level, num);
	}
}
