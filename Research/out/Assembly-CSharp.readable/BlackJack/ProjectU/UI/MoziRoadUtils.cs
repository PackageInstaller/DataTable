using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MoziRoadUtils
{
	public const int SlotNum = 4;

	private static List<ItemInfo> s_tempItemInfoList = new List<ItemInfo>();

	public static string s_playerPrefsMoziRoadSlotIDArr = "Player:{0}_{1}_MoziRoadSlotIDArr";

	public static string s_playerPrefsMoziRoadPassLevel = "Player:{0}_{1}_MoziRoadPassLevel";

	public static string s_playerPrefsMoziRoadDailyMissionCheck = "Player:{0}_{1}_MoziRoadDailyMissionCheck";

	public static string s_playerPrefsMoziRoadOpenDialog_1 = "Player:{0}_{1}_MoziRoadOpenDialog_1";

	public static string s_playerPrefsMoziRoadDailyCheck = "Player:{0}_{1}_MoziRoadDailyCheck";

	public static ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static void PlayOpenDialog(bool p1, Action<int> p2, bool p3 = false)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(MoziRoadUITask.s_moziContentId);
		if (configDataMoziContent == null)
		{
			if (p2 != null)
			{
				p2(0);
			}
			return;
		}
		Action<int> playDialog = (int num) =>
		{
			if (num <= 0)
			{
				if (p2 != null)
				{
					p2(0);
				}
			}
			else if (CommonUITask.Instance != null)
			{
				UIManager.Instance.PauseUITask(typeof(DialogUITask).Name);
				DialogUITask.StartDialogUITask(num, DialogCallType.Normal, p2, p3);
			}
		};
		if (p1)
		{
			if (IsOpenDialogHavePlayed())
			{
				if (p2 != null)
				{
					p2(0);
				}
				return;
			}
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataMoziContent.Video);
			int dialogId = configDataMoziContent.DialogBeforeActivity;
			if (configDataCutInVideo != null && CommonUITask.Instance != null && CommonUITask.Instance.m_videoCtrl != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					playDialog(dialogId);
				});
			}
			else
			{
				playDialog(dialogId);
			}
		}
		else
		{
			playDialog(configDataMoziContent.DialogBeforeActivity2);
		}
	}

	public static bool IsOpenDialogHavePlayed()
	{
		int num = PlayerPrefs.GetInt(string.Format(s_playerPrefsMoziRoadOpenDialog_1, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId), 0);
		if (num < 0)
		{
			return false;
		}
		if (num <= 0)
		{
			return playerContext.GamePlayer._0024gAe(MoziRoadUITask.s_moziContentId) > 0;
		}
		return true;
	}

	public static void SaveOpenDialogHavePlayed(bool p1)
	{
		string key = string.Format(s_playerPrefsMoziRoadOpenDialog_1, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId);
		if (p1)
		{
			PlayerPrefs.SetInt(key, 1);
		}
		else
		{
			PlayerPrefs.DeleteKey(key);
		}
	}

	public static bool IsNeedTicket(int p1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataHelper.ConfigDataLoader.GetConfigDataMoziContent(p1);
		if (configDataMoziContent != null)
		{
			return configDataMoziContent.DailyTimes > 0;
		}
		return false;
	}

	public static int GetMaxTicket(int p1)
	{
		return ConfigDataHelper.ConfigDataLoader.GetConfigDataMoziContent(p1)?.DailyTimes ?? 0;
	}

	public static int GetUsedTicket(int p1)
	{
		return playerContext.GamePlayer._0024FAe(p1);
	}

	public static bool IsBossChallengeUnlock(int p1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(p1);
		if (configDataMoziContent == null)
		{
			return false;
		}
		return playerContext.GamePlayer._0024gAe(p1) >= configDataMoziContent.BossUnlock;
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> p1, int p2, int p3, Action<CommonItemIconUIController, ItemInfo> p4 = null)
	{
		if (p1 != null && p1.Count != 0)
		{
			s_tempItemInfoList.Clear();
			UIUtility.AddItemInfoToListByDropGroup(p2, s_tempItemInfoList);
			s_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
			UIUtility.RefreshItemCtrlList(p1, s_tempItemInfoList, p3: true, 0, p4);
		}
	}

	public static void RefreshItemCtrl(CommonItemIconUIController p1, int p2, bool p3, Action<CommonItemIconUIController, ItemInfo> p4 = null)
	{
		if (!(p1 == null))
		{
			s_tempItemInfoList.Clear();
			UIUtility.AddItemInfoToListByDropGroup(p2, s_tempItemInfoList);
			s_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
			if (s_tempItemInfoList.Count > 0)
			{
				ItemInfo itemInfo = s_tempItemInfoList.get_Item(0);
				p1.SetItemInfo(itemInfo, p3 && itemInfo.Count > 0);
				p4?.Invoke(p1, itemInfo);
			}
		}
	}

	public static bool IsActivityOpen(int p1, bool p2 = true)
	{
		OperateActivityUIUtil.GetActivityInfo(p1);
		if (GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_Mozi, out var _) && UnchartedUIUtility.NeedShowUnchartedItemByActivity(p1))
		{
			return true;
		}
		if (p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		return false;
	}

	public static bool IsActivityOngoing(int p1, bool p2 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		DateTime currServerTime = playerContext.GetCurrServerTime();
		if (currServerTime < iLBOperationalActivityBase._0024Gke())
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(6915, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		if (currServerTime >= iLBOperationalActivityBase._0024hke())
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		return true;
	}

	public static DateTime GetActivityStartTime(int p1)
	{
		return playerContext.GamePlayer._0024XZD(p1)?._0024Gke() ?? DateTime.Today;
	}

	public static bool IsTimeReach(DateTime p1)
	{
		return playerContext.GetCurrServerTime() >= p1;
	}

	public static bool IsMoziRoadShowRedPoint(int p1)
	{
		int num = 0;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo != null && OperateActivityUIUtil.IsValidActivity(activityInfo))
		{
			num = GetMoziContentByActivityId(p1);
			ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(num);
			if (!IsActivityOpen(p1, p2: false))
			{
				return false;
			}
			if (!IsScoreRewardShowRedPoint(configDataMoziContent.ID) && !IsMissionShowRedPoint(configDataMoziContent.ID))
			{
				if (!IsTodayHasCheckMoziRoad(configDataMoziContent.ID))
				{
					return !OperateActivityUIUtil.IsPastActivity(configDataMoziContent.ActivityId);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool IsMissionShowRedPoint(int p1)
	{
		if (!IsBossChallengeUnlock(p1))
		{
			return false;
		}
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(p1);
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024MyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && configDataMoziContent != null && configDataMissionInfo.RelatedActivityId == configDataMoziContent.ActivityId && item._0024ije())
			{
				return true;
			}
		}
		foreach (ConfigDataMoziTaskRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziTaskRewardInfo().Values)
		{
			if (value.ContentId == p1 && GetMissionScoreRewardState(p1, value.ID) == MoziRoadRewardState.CanGet)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsWeeklyMissionShowRedPoint(int p1)
	{
		if (!IsBossChallengeUnlock(p1))
		{
			return false;
		}
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024MyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && item._0024ije() && configDataMissionInfo.IsWeekly)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsChallengeMissionShowRedPoint(int p1)
	{
		if (!IsBossChallengeUnlock(p1))
		{
			return false;
		}
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024MyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && item._0024ije() && !configDataMissionInfo.IsWeekly)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsScoreRewardShowRedPoint(int p1)
	{
		if (!IsBossChallengeUnlock(p1))
		{
			return false;
		}
		int num = playerContext.GamePlayer._0024fAe(p1);
		foreach (KeyValuePair<int, ConfigDataMoziScoreRewardInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataMoziScoreRewardInfo())
		{
			if (item.Value.ContentId == p1)
			{
				if (num < item.Value.Score)
				{
					break;
				}
				if (!IsRewardGot(p1, item.Value.ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsRewardGot(int p1, int p2)
	{
		IEnumerable<int> enumerable = playerContext.GamePlayer._0024HAe(p1);
		if (enumerable == null)
		{
			return false;
		}
		foreach (int item in enumerable)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsTodayHasCheckMission(bool p1)
	{
		string key = string.Format(s_playerPrefsMoziRoadDailyMissionCheck, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId);
		int num = PlayerPrefs.GetInt(key, -1);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int num2 = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		if (num == num2)
		{
			return true;
		}
		if (p1)
		{
			PlayerPrefs.SetInt(key, num2);
			PlayerPrefs.Save();
		}
		return false;
	}

	public static bool IsTodayHasCheckMoziRoad(int p1)
	{
		int p2 = playerContext.GamePlayer._0024gAe(p1);
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p2);
		if (configDataMoziBattleSectionInfo != null && configDataMoziBattleSectionInfo.Next == 0)
		{
			return true;
		}
		int num = PlayerPrefs.GetInt(string.Format(s_playerPrefsMoziRoadDailyCheck, playerContext.GamePlayer._0024qkD(), p1), -1);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int num2 = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		return num == num2;
	}

	public static void SaveTodayHasCheckMoziRoad(int p1)
	{
		string key = string.Format(s_playerPrefsMoziRoadDailyCheck, playerContext.GamePlayer._0024qkD(), p1);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int value = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		PlayerPrefs.SetInt(key, value);
	}

	public static MoziRoadRewardState GetMissionScoreRewardState(int p1, int p2)
	{
		if (playerContext.GamePlayer._0024NAe(p2, out var _))
		{
			return MoziRoadRewardState.CanGet;
		}
		IEnumerable<int> enumerable = playerContext.GamePlayer._0024iAe(p1);
		if (enumerable != null)
		{
			foreach (int item in enumerable)
			{
				if (item == p2)
				{
					return MoziRoadRewardState.Got;
				}
			}
		}
		return MoziRoadRewardState.Cant;
	}

	public static void ClearAllCache()
	{
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadSlotIDArr, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId));
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadPassLevel, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId));
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadDailyMissionCheck, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId));
		PlayerPrefs.SetInt(string.Format(s_playerPrefsMoziRoadOpenDialog_1, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId), -1);
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadDailyCheck, playerContext.GamePlayer._0024qkD(), MoziRoadUITask.s_moziContentId, MoziRoadUITask.s_moziContentId));
	}

	public static int GetMoziContentByActivityId(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataMoziContent> item in ConfigDataLoader.Instance.GetAllConfigDataMoziContent())
		{
			if (p1 == item.Value.ActivityId)
			{
				return item.Value.ID;
			}
		}
		return 0;
	}

	public static int GetFirstLevelId(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataMoziBattleSectionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMoziBattleSectionInfo())
		{
			if (item.Value.ContentId == p1)
			{
				return item.Value.ID;
			}
		}
		return 1;
	}

	public static void HasMissionType(out bool p1, out bool p2)
	{
		p1 = false;
		p2 = false;
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024MyD();
		IEnumerable<int> enumerable2 = GameStaticVar.gamePlayer._0024NyD();
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && configDataMissionInfo.RelatedActivityId == MoziRoadUITask.s_moziActivityId)
			{
				if (configDataMissionInfo.IsWeekly)
				{
					p1 = true;
				}
				else
				{
					p2 = true;
				}
				if (p1 & p2)
				{
					return;
				}
			}
		}
		foreach (int item2 in enumerable2)
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo2 != null && (configDataMissionInfo2.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo2.MissionType == MissionType.MissionType_MoziDaily) && configDataMissionInfo2.RelatedActivityId == MoziRoadUITask.s_moziActivityId)
			{
				if (configDataMissionInfo2.IsWeekly)
				{
					p1 = true;
				}
				else
				{
					p2 = true;
				}
				if (p1 & p2)
				{
					break;
				}
			}
		}
	}

	public static ConfigDataMoziContentBossFeatureInfo GetBossFeatureInfo(int p1)
	{
		foreach (ConfigDataMoziContentBossFeatureInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziContentBossFeatureInfo().Values)
		{
			if (value.ContentId == p1)
			{
				return value;
			}
		}
		return null;
	}

	public static List<int> GetRecommendHeroList(int p1)
	{
		List<int> list = new List<int>();
		List<ConfigDataMoziBossRecommendCharacterInfo> list2 = ConfigDataLoader.Instance.GetAllConfigDataMoziBossRecommendCharacterInfo().Values.ToList();
		list2.Sort((ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo, ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo2) => configDataMoziBossRecommendCharacterInfo.Sort - configDataMoziBossRecommendCharacterInfo2.Sort);
		foreach (ConfigDataMoziBossRecommendCharacterInfo item in list2)
		{
			if (item.ContentId == p1)
			{
				list.Add(item.ID);
			}
		}
		return list;
	}

	public static List<int> GetRecommendHeroIDList(int p1)
	{
		List<int> list = new List<int>();
		List<ConfigDataMoziBossRecommendCharacterInfo> list2 = ConfigDataLoader.Instance.GetAllConfigDataMoziBossRecommendCharacterInfo().Values.ToList();
		list2.Sort((ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo, ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo2) => configDataMoziBossRecommendCharacterInfo.Sort - configDataMoziBossRecommendCharacterInfo2.Sort);
		foreach (ConfigDataMoziBossRecommendCharacterInfo item in list2)
		{
			if (item.ContentId == p1)
			{
				list.Add(item.CharId);
			}
		}
		return list;
	}

	public static int GetActivityId(MoziType p1)
	{
		List<ConfigDataMoziContent> list = new List<ConfigDataMoziContent>(ConfigDataLoader.Instance.GetAllConfigDataMoziContent().Values);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list.get_Item(num).Type == p1)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(list.get_Item(num).ActivityId);
				if (iLBOperationalActivityBase != null && !iLBOperationalActivityBase._0024Jke(GameStaticVar.playerContext.GetCurrServerTime()))
				{
					return list.get_Item(num).ActivityId;
				}
			}
		}
		return 0;
	}
}
