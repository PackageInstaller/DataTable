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

	public static void PlayOpenDialog(bool _1, Action<int> _1, bool _1 = false)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(MoziRoadUITask.s_moziContentId);
		if (configDataMoziContent == null)
		{
			if (_1 != null)
			{
				_1(0);
			}
			return;
		}
		Action<int> playDialog = (int num) =>
		{
			if (num <= 0)
			{
				if (_1 != null)
				{
					_1(0);
				}
			}
			else if (CommonUITask.Instance != null)
			{
				UIManager.Instance.PauseUITask(typeof(DialogUITask).Name);
				DialogUITask.StartDialogUITask(num, DialogCallType.Normal, _1, _1);
			}
		};
		if (_1)
		{
			if (IsOpenDialogHavePlayed())
			{
				if (_1 != null)
				{
					_1(0);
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
		int num = PlayerPrefs.GetInt(string.Format(s_playerPrefsMoziRoadOpenDialog_1, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId), 0);
		if (num < 0)
		{
			return false;
		}
		if (num <= 0)
		{
			return playerContext.GamePlayer._0024MuD(MoziRoadUITask.s_moziContentId) > 0;
		}
		return true;
	}

	public static void SaveOpenDialogHavePlayed(bool _1)
	{
		string key = string.Format(s_playerPrefsMoziRoadOpenDialog_1, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId);
		if (_1)
		{
			PlayerPrefs.SetInt(key, 1);
		}
		else
		{
			PlayerPrefs.DeleteKey(key);
		}
	}

	public static bool IsNeedTicket(int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataHelper.ConfigDataLoader.GetConfigDataMoziContent(_1);
		if (configDataMoziContent != null)
		{
			return configDataMoziContent.DailyTimes > 0;
		}
		return false;
	}

	public static int GetMaxTicket(int _1)
	{
		return ConfigDataHelper.ConfigDataLoader.GetConfigDataMoziContent(_1)?.DailyTimes ?? 0;
	}

	public static int GetUsedTicket(int _1)
	{
		return playerContext.GamePlayer._0024muD(_1);
	}

	public static bool IsBossChallengeUnlock(int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			return false;
		}
		return playerContext.GamePlayer._0024MuD(_1) >= configDataMoziContent.BossUnlock;
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> _1, int _1, int _1, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		if (_1 != null && _1.Count != 0)
		{
			s_tempItemInfoList.Clear();
			UIUtility.AddItemInfoToListByDropGroup(_1, s_tempItemInfoList);
			s_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
			UIUtility.RefreshItemCtrlList(_1, s_tempItemInfoList, _1: true, 0, _1);
		}
	}

	public static void RefreshItemCtrl(CommonItemIconUIController _1, int _1, bool _1, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		if (!(_1 == null))
		{
			s_tempItemInfoList.Clear();
			UIUtility.AddItemInfoToListByDropGroup(_1, s_tempItemInfoList);
			s_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
			if (s_tempItemInfoList.Count > 0)
			{
				ItemInfo itemInfo = s_tempItemInfoList.get_Item(0);
				_1.SetItemInfo(itemInfo, _1 && itemInfo.Count > 0);
				_1?.Invoke(_1, itemInfo);
			}
		}
	}

	public static bool IsActivityOpen(int _1, bool _1 = true)
	{
		OperateActivityUIUtil.GetActivityInfo(_1);
		if (GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_Mozi, out var _) && UnchartedUIUtility.NeedShowUnchartedItemByActivity(_1))
		{
			return true;
		}
		if (_1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		return false;
	}

	public static bool IsActivityOngoing(int _1, bool _1 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		DateTime currServerTime = playerContext.GetCurrServerTime();
		if (currServerTime < iLBOperationalActivityBase._0024FCe())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(6915, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		if (currServerTime >= iLBOperationalActivityBase._0024gCe())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		return true;
	}

	public static DateTime GetActivityStartTime(int _1)
	{
		return playerContext.GamePlayer._0024eTD(_1)?._0024FCe() ?? DateTime.Today;
	}

	public static bool IsTimeReach(DateTime _1)
	{
		return playerContext.GetCurrServerTime() >= _1;
	}

	public static bool IsMoziRoadShowRedPoint(int _1)
	{
		int num = 0;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo != null && OperateActivityUIUtil.IsValidActivity(activityInfo))
		{
			num = GetMoziContentByActivityId(_1);
			ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(num);
			if (!IsActivityOpen(_1, _1: false))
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

	public static bool IsMissionShowRedPoint(int _1)
	{
		if (!IsBossChallengeUnlock(_1))
		{
			return false;
		}
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024tRD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024FBe();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && configDataMoziContent != null && configDataMissionInfo.RelatedActivityId == configDataMoziContent.ActivityId && item._0024hBe())
			{
				return true;
			}
		}
		foreach (ConfigDataMoziTaskRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziTaskRewardInfo().Values)
		{
			if (value.ContentId == _1 && GetMissionScoreRewardState(_1, value.ID) == MoziRoadRewardState.CanGet)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsWeeklyMissionShowRedPoint(int _1)
	{
		if (!IsBossChallengeUnlock(_1))
		{
			return false;
		}
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024tRD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024FBe();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && item._0024hBe() && configDataMissionInfo.IsWeekly)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsChallengeMissionShowRedPoint(int _1)
	{
		if (!IsBossChallengeUnlock(_1))
		{
			return false;
		}
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024tRD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024FBe();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && item._0024hBe() && !configDataMissionInfo.IsWeekly)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsScoreRewardShowRedPoint(int _1)
	{
		if (!IsBossChallengeUnlock(_1))
		{
			return false;
		}
		int num = playerContext.GamePlayer._0024LuD(_1);
		foreach (KeyValuePair<int, ConfigDataMoziScoreRewardInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataMoziScoreRewardInfo())
		{
			if (item.Value.ContentId == _1)
			{
				if (num < item.Value.Score)
				{
					break;
				}
				if (!IsRewardGot(_1, item.Value.ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsRewardGot(int _1, int _1)
	{
		IEnumerable<int> enumerable = playerContext.GamePlayer._0024ouD(_1);
		if (enumerable == null)
		{
			return false;
		}
		foreach (int item in enumerable)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsTodayHasCheckMission(bool _1)
	{
		string key = string.Format(s_playerPrefsMoziRoadDailyMissionCheck, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId);
		int num = PlayerPrefs.GetInt(key, -1);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int num2 = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		if (num == num2)
		{
			return true;
		}
		if (_1)
		{
			PlayerPrefs.SetInt(key, num2);
			PlayerPrefs.Save();
		}
		return false;
	}

	public static bool IsTodayHasCheckMoziRoad(int _1)
	{
		int num = playerContext.GamePlayer._0024MuD(_1);
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(num);
		if (configDataMoziBattleSectionInfo != null && configDataMoziBattleSectionInfo.Next == 0)
		{
			return true;
		}
		int num2 = PlayerPrefs.GetInt(string.Format(s_playerPrefsMoziRoadDailyCheck, playerContext.GamePlayer._0024PeD(), _1), -1);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int num3 = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		return num2 == num3;
	}

	public static void SaveTodayHasCheckMoziRoad(int _1)
	{
		string key = string.Format(s_playerPrefsMoziRoadDailyCheck, playerContext.GamePlayer._0024PeD(), _1);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int value = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		PlayerPrefs.SetInt(key, value);
	}

	public static MoziRoadRewardState GetMissionScoreRewardState(int _1, int _1)
	{
		if (playerContext.GamePlayer._0024uuD(_1, out var _))
		{
			return MoziRoadRewardState.CanGet;
		}
		IEnumerable<int> enumerable = playerContext.GamePlayer._0024OuD(_1);
		if (enumerable != null)
		{
			foreach (int item in enumerable)
			{
				if (item == _1)
				{
					return MoziRoadRewardState.Got;
				}
			}
		}
		return MoziRoadRewardState.Cant;
	}

	public static void ClearAllCache()
	{
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadSlotIDArr, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId));
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadPassLevel, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId));
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadDailyMissionCheck, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId));
		PlayerPrefs.SetInt(string.Format(s_playerPrefsMoziRoadOpenDialog_1, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId), -1);
		PlayerPrefs.DeleteKey(string.Format(s_playerPrefsMoziRoadDailyCheck, playerContext.GamePlayer._0024PeD(), MoziRoadUITask.s_moziContentId, MoziRoadUITask.s_moziContentId));
	}

	public static int GetMoziContentByActivityId(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataMoziContent> item in ConfigDataLoader.Instance.GetAllConfigDataMoziContent())
		{
			if (_1 == item.Value.ActivityId)
			{
				return item.Value.ID;
			}
		}
		return 0;
	}

	public static int GetFirstLevelId(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataMoziBattleSectionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMoziBattleSectionInfo())
		{
			if (item.Value.ContentId == _1)
			{
				return item.Value.ID;
			}
		}
		return 1;
	}

	public static void HasMissionType(out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024tRD();
		IEnumerable<int> enumerable2 = GameStaticVar.gamePlayer._0024uRD();
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024FBe();
			if (configDataMissionInfo != null && (configDataMissionInfo.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo.MissionType == MissionType.MissionType_MoziDaily) && configDataMissionInfo.RelatedActivityId == MoziRoadUITask.s_moziActivityId)
			{
				if (configDataMissionInfo.IsWeekly)
				{
					_1 = true;
				}
				else
				{
					_1 = true;
				}
				if (_1 & _1)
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
					_1 = true;
				}
				else
				{
					_1 = true;
				}
				if (_1 & _1)
				{
					break;
				}
			}
		}
	}

	public static ConfigDataMoziContentBossFeatureInfo GetBossFeatureInfo(int _1)
	{
		foreach (ConfigDataMoziContentBossFeatureInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziContentBossFeatureInfo().Values)
		{
			if (value.ContentId == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static List<int> GetRecommendHeroList(int _1)
	{
		List<int> list = new List<int>();
		List<ConfigDataMoziBossRecommendCharacterInfo> list2 = ConfigDataLoader.Instance.GetAllConfigDataMoziBossRecommendCharacterInfo().Values.ToList();
		list2.Sort((ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo, ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo2) => configDataMoziBossRecommendCharacterInfo.Sort - configDataMoziBossRecommendCharacterInfo2.Sort);
		foreach (ConfigDataMoziBossRecommendCharacterInfo item in list2)
		{
			if (item.ContentId == _1)
			{
				list.Add(item.ID);
			}
		}
		return list;
	}

	public static List<int> GetRecommendHeroIDList(int _1)
	{
		List<int> list = new List<int>();
		List<ConfigDataMoziBossRecommendCharacterInfo> list2 = ConfigDataLoader.Instance.GetAllConfigDataMoziBossRecommendCharacterInfo().Values.ToList();
		list2.Sort((ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo, ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo2) => configDataMoziBossRecommendCharacterInfo.Sort - configDataMoziBossRecommendCharacterInfo2.Sort);
		foreach (ConfigDataMoziBossRecommendCharacterInfo item in list2)
		{
			if (item.ContentId == _1)
			{
				list.Add(item.CharId);
			}
		}
		return list;
	}

	public static int GetActivityId(MoziType _1)
	{
		List<ConfigDataMoziContent> list = new List<ConfigDataMoziContent>(ConfigDataLoader.Instance.GetAllConfigDataMoziContent().Values);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list.get_Item(num).Type == _1)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(list.get_Item(num).ActivityId);
				if (iLBOperationalActivityBase != null && !iLBOperationalActivityBase._0024ICe(GameStaticVar.playerContext.GetCurrServerTime()))
				{
					return list.get_Item(num).ActivityId;
				}
			}
		}
		return 0;
	}
}
