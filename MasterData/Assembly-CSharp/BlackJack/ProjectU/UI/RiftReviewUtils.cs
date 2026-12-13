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
		int num = activityInfo._0024dCe();
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			if (item.Value.ActivityId == num)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static bool IsActivityOpen(bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_RiftReview, _1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RiftReview);
		if (activityInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (!activityInfo._0024hCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(int _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(configDataOperationalActivityInfo.ActivityType);
		if (activityInfo == null)
		{
			return false;
		}
		if (!activityInfo._0024LCe())
		{
			return false;
		}
		return true;
	}

	public static TimeSpan GetLeftOpenTime(ConfigDataRiftReviewSectionInfo _1)
	{
		if (_1.OpenDay == 0)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RiftReview)._0024FCe();
		DateTime dateTime2 = GameStaticVar.gamePlayer._0024Jpd();
		DateTime dateTime3 = dateTime.AddDays(_1.OpenDay);
		DateTime dateTime4 = GameStaticVar.gamePlayer._0024fDD(dateTime3);
		if (dateTime2 < dateTime4)
		{
			return dateTime4 - dateTime2;
		}
		return TimeSpan.Zero;
	}

	public static ConfigDataRiftReviewDifficultyInfo GetDifficultConf(RiftChapterDifficult _1)
	{
		foreach (KeyValuePair<int, ConfigDataRiftReviewDifficultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo())
		{
			if (item.Value.Difficulty == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static OperationalActivityType GetActivityTypeByRiftReviewSectionID(int _1)
	{
		foreach (ConfigDataRiftReviewInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo().Values)
		{
			int activityId = value.ActivityId;
			if (IsActivityOpen(activityId) && (value.HardSectionIds.Contains(_1) || value.RealSectionIds.Contains(_1)))
			{
				return ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityId).ActivityType;
			}
		}
		return OperationalActivityType.OperationalActivityType_None;
	}

	public static OperationalActivityType GetActivityTypeByBattleSceneID(int _1)
	{
		foreach (ConfigDataRiftReviewAchievementDialogue value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewAchievementDialogue().Values)
		{
			if (value.BattleSceneId == _1)
			{
				int activityId = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(value.InfoId).ActivityId;
				return ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityId).ActivityType;
			}
		}
		return OperationalActivityType.OperationalActivityType_None;
	}

	public static bool IsAchievementDialogueBattle(int _1)
	{
		foreach (ConfigDataRiftReviewAchievementDialogue value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewAchievementDialogue().Values)
		{
			if (value.BattleSceneId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataRiftReviewAchievementDialogue GetAchievementDialogueConfigByBattleSceneID(int _1)
	{
		foreach (ConfigDataRiftReviewAchievementDialogue value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewAchievementDialogue().Values)
		{
			if (value.BattleSceneId == _1)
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
		int  = 0;
		List<int> list = new List<int>();
		RepeatedField<int> hardSectionIds = reviewInfo.HardSectionIds;
		RepeatedField<int> realSectionIds = reviewInfo.RealSectionIds;
		int num = 0;
		list.AddRange(hardSectionIds);
		list.AddRange(realSectionIds);
		foreach (int item in list)
		{
			bool flag = GameStaticVar.gamePlayer._0024wWD(item, out );
			bool flag2 = GameStaticVar.gamePlayer._0024WWD(item);
			if (flag && !flag2 && !IsRiftLevelInRecord(item))
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_RiftReview_Level, num);
		UpdateMission();
	}

	public static void RecordAllLevelId()
	{
		ConfigDataRiftReviewInfo reviewInfo = GetReviewInfo();
		int  = 0;
		List<int> list = new List<int>();
		RepeatedField<int> hardSectionIds = reviewInfo.HardSectionIds;
		RepeatedField<int> realSectionIds = reviewInfo.RealSectionIds;
		list.AddRange(hardSectionIds);
		list.AddRange(realSectionIds);
		int num = 0;
		foreach (int item in list)
		{
			bool flag = GameStaticVar.gamePlayer._0024wWD(item, out );
			bool flag2 = GameStaticVar.gamePlayer._0024WWD(item);
			if (flag && !flag2)
			{
				num++;
				PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024PeD() + "RiftReview" + item, 1);
			}
		}
		if (num > 0)
		{
			PlayerPrefs.Save();
		}
	}

	public static bool IsRiftLevelInRecord(int _1)
	{
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024PeD() + "RiftReview" + _1) > 0;
	}

	private static void UpdateMission()
	{
		int num = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024TRD(MissionType.MissionType_RiftReview))
		{
			if (item._0024hBe())
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_RiftReview_Mission, num);
	}

	public static bool HaveAnyRedPoint()
	{
		ConfigDataRiftReviewInfo reviewInfo = GetReviewInfo();
		return reviewInfo?.HardSectionIds.Concat(reviewInfo.RealSectionIds).Any((int num) => GameStaticVar.gamePlayer._0024wWD(num, out var _) && !GameStaticVar.gamePlayer._0024WWD(num) && !IsRiftLevelInRecord(num)) ?? false;
	}

	public static void SetRiftDifficult(int _1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024PeD() + "RiftDifficult", _1);
		PlayerPrefs.Save();
	}

	public static int GetRiftDifficult()
	{
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024PeD() + "RiftDifficult");
	}
}
