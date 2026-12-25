using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class RiftReviewUtils
{
	public static ConfigDataRiftReviewInfo GetReviewInfo()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RiftReview);
		if (activityInfo == null)
		{
			Debug.LogError("in RiftReviewUtils, get activityInfo error ~~~");
			return null;
		}
		int num = activityInfo._0024eke();
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			if (item.Value.ActivityId == num)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static bool IsActivityOpen(bool p1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_RiftReview, p1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RiftReview);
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

	public static bool IsActivityOpen(int p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		if (configDataOperationalActivityInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(configDataOperationalActivityInfo.ActivityType);
		if (activityInfo == null)
		{
			return false;
		}
		if (!activityInfo._0024Mke())
		{
			return false;
		}
		return true;
	}

	public static TimeSpan GetLeftOpenTime(ConfigDataRiftReviewSectionInfo p1)
	{
		if (p1.OpenDay == 0)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RiftReview)._0024Gke();
		DateTime dateTime2 = GameStaticVar.gamePlayer._0024PUd();
		DateTime p2 = dateTime.AddDays(p1.OpenDay);
		DateTime dateTime3 = GameStaticVar.gamePlayer._0024FJD(p2);
		if (dateTime2 < dateTime3)
		{
			return dateTime3 - dateTime2;
		}
		return TimeSpan.Zero;
	}

	public static ConfigDataRiftReviewDifficultyInfo GetDifficultConf(RiftChapterDifficult p1)
	{
		foreach (KeyValuePair<int, ConfigDataRiftReviewDifficultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo())
		{
			if (item.Value.Difficulty == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static OperationalActivityType GetActivityTypeByRiftReviewSectionID(int p1)
	{
		foreach (ConfigDataRiftReviewInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo().Values)
		{
			int activityId = value.ActivityId;
			if (IsActivityOpen(activityId) && (value.HardSectionIds.Contains(p1) || value.RealSectionIds.Contains(p1)))
			{
				return ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityId).ActivityType;
			}
		}
		return OperationalActivityType.OperationalActivityType_None;
	}

	public static OperationalActivityType GetActivityTypeByBattleSceneID(int p1)
	{
		foreach (ConfigDataRiftReviewAchievementDialogue value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewAchievementDialogue().Values)
		{
			if (value.BattleSceneId == p1)
			{
				int activityId = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(value.InfoId).ActivityId;
				return ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityId).ActivityType;
			}
		}
		return OperationalActivityType.OperationalActivityType_None;
	}

	public static bool IsAchievementDialogueBattle(int p1)
	{
		foreach (ConfigDataRiftReviewAchievementDialogue value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewAchievementDialogue().Values)
		{
			if (value.BattleSceneId == p1)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataRiftReviewAchievementDialogue GetAchievementDialogueConfigByBattleSceneID(int p1)
	{
		foreach (ConfigDataRiftReviewAchievementDialogue value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewAchievementDialogue().Values)
		{
			if (value.BattleSceneId == p1)
			{
				return value;
			}
		}
		return null;
	}

	public static void UpdateRedPoint()
	{
		if (!IsActivityOpen())
		{
			return;
		}
		ConfigDataRiftReviewInfo reviewInfo = GetReviewInfo();
		int p = 0;
		List<int> list = new List<int>();
		RepeatedField<int> hardSectionIds = reviewInfo.HardSectionIds;
		RepeatedField<int> realSectionIds = reviewInfo.RealSectionIds;
		int num = 0;
		list.AddRange(hardSectionIds);
		list.AddRange(realSectionIds);
		foreach (int item in list)
		{
			bool flag = GameStaticVar.gamePlayer._0024Pde(item, out p);
			bool flag2 = GameStaticVar.gamePlayer._0024qde(item);
			if (flag && !flag2 && !IsRiftLevelInRecord(item))
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_RiftReview_Level, num);
		UpdateMission();
	}

	public static void RecordAllLevelId()
	{
		ConfigDataRiftReviewInfo reviewInfo = GetReviewInfo();
		int p = 0;
		List<int> list = new List<int>();
		RepeatedField<int> hardSectionIds = reviewInfo.HardSectionIds;
		RepeatedField<int> realSectionIds = reviewInfo.RealSectionIds;
		list.AddRange(hardSectionIds);
		list.AddRange(realSectionIds);
		int num = 0;
		foreach (int item in list)
		{
			bool flag = GameStaticVar.gamePlayer._0024Pde(item, out p);
			bool flag2 = GameStaticVar.gamePlayer._0024qde(item);
			if (flag && !flag2)
			{
				num++;
				PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024qkD() + "RiftReview" + item, 1);
			}
		}
		if (num > 0)
		{
			PlayerPrefs.Save();
		}
	}

	public static bool IsRiftLevelInRecord(int p1)
	{
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024qkD() + "RiftReview" + p1) > 0;
	}

	private static void UpdateMission()
	{
		int num = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_RiftReview))
		{
			if (item._0024ije())
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_RiftReview_Mission, num);
	}

	public static bool HaveAnyRedPoint()
	{
		ConfigDataRiftReviewInfo reviewInfo = GetReviewInfo();
		return reviewInfo?.HardSectionIds.Concat(reviewInfo.RealSectionIds).Any((int p1) => GameStaticVar.gamePlayer._0024Pde(p1, out var _) && !GameStaticVar.gamePlayer._0024qde(p1) && !IsRiftLevelInRecord(p1)) ?? false;
	}

	public static void SetRiftDifficult(int p1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024qkD() + "RiftDifficult", p1);
		PlayerPrefs.Save();
	}

	public static int GetRiftDifficult()
	{
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024qkD() + "RiftDifficult");
	}
}
