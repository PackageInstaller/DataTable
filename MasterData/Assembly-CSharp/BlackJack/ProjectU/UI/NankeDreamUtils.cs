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

	public static string s_currUserID = GameStaticVar.gamePlayer._0024ojD();

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_NanKeYiMeng);
	}

	public static bool IsActivityOpen(bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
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
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_RiftReview, _1))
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
		int num = GetActivityInfo()._0024pIe();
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
		int num = GameStaticVar.gamePlayer._0024uiD();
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
		DateTime dateTime = GetActivityInfo()._0024RIe();
		DateTime dateTime2 = GetActivityInfo()._0024sIe();
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
		return dateTime.ToString(text) + "-" + dateTime2.ToString(text);
	}

	public static TimeSpan GetLeftOpenTime(ConfigDataRiftReviewSectionInfo _1)
	{
		if (_1.OpenDay == 0)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_NanKeYiMeng)._0024RIe();
		DateTime dateTime2 = GameStaticVar.gamePlayer._0024NTd();
		DateTime dateTime3 = dateTime.AddDays(_1.OpenDay);
		DateTime dateTime4 = GameStaticVar.gamePlayer._0024DID(dateTime3);
		if (dateTime2 < dateTime4)
		{
			return dateTime4 - dateTime2;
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
			if (GameStaticVar.gamePlayer._0024oce(hardSectionId))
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
		int result = GameStaticVar.gamePlayer._0024qce(GetNankeDreamConfigDataInfo().ID);
		string text = GameStaticVar.gamePlayer._0024ojD();
		if (text != s_currUserID)
		{
			s_currUserID = text;
			s_achievementCompleteCount = result;
			return s_achievementCompleteCount;
		}
		return result;
	}

	public static ConfigDataRiftReviewDifficultyInfo GetDifficultyInfo(RiftChapterDifficult _1)
	{
		foreach (ConfigDataRiftReviewDifficultyInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo().Values)
		{
			if (value.Difficulty == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static void SaveCurrentDifficulty(RiftChapterDifficult _1)
	{
		Singleton<NankeDreamLocalDataManager>.Instance.SetDifficulty(_1);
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
			Singleton<NankeDreamLocalDataManager>.Instance.SetFirstEnterActivity(_1: false);
		}
	}

	public static void SetUnlockedSectionVisited(int _1)
	{
		Singleton<NankeDreamLocalDataManager>.Instance.SetUnlockedSectionVisited(_1);
	}

	public static bool IsUnlockedSectionVisited(int _1)
	{
		return Singleton<NankeDreamLocalDataManager>.Instance.IsUnlockedSectionVisited(_1);
	}

	public static void UpdateRedPoint()
	{
		if (!IsActivityOpen())
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_NankeDream, 0);
			return;
		}
		UpdateMissionRedPoint();
		UpdateSectionRedPoint();
		int num = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Mission);
		int num2 = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Level);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_NankeDream, num + num2);
	}

	public static void UpdateMissionRedPoint()
	{
		int num = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_RiftReview))
		{
			if (item._0024tHe())
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Mission, num);
	}

	public static void UpdateSectionRedPoint()
	{
		int num = 0;
		foreach (int allSectionId in GetAllSectionIds())
		{
			bool flag = GameStaticVar.gamePlayer._0024Nce(allSectionId, out var _);
			bool flag2 = GameStaticVar.gamePlayer._0024oce(allSectionId);
			bool flag3 = IsUnlockedSectionVisited(allSectionId);
			if (flag && !flag2 && !flag3)
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_NankeDream_Level, num);
	}
}
