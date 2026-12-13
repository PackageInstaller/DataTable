using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class XianJianChallengeUtils
{
	private const string BossBattlePerformanceKey = "BOSSBATTLE_{0}_{1}_{2}";

	private static List<ConfigDataBossChallengeRewardInfo> m_rewardInfos = new List<ConfigDataBossChallengeRewardInfo>();

	public static int GetEntryId()
	{
		return GameStaticVar.gamePlayer._0024vTd();
	}

	public static BossChallengeEntryInfo GetBossChallengeEntryInfo()
	{
		BossChallengeEntryInfo result = null;
		int entryId = GetEntryId();
		if (entryId != 0)
		{
			result = GameStaticVar.gamePlayer._0024UTd(entryId);
		}
		return result;
	}

	public static ConfigDataBossChallengeEntryInfo GetBossChallengeConf()
	{
		int entryId = GetEntryId();
		return ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(entryId);
	}

	public static int GetBossChallegneOpen(ref bool _1, ref DateTime _1)
	{
		int num = GetEntryId();
		_1 = DateTime.MinValue;
		if (num == 0)
		{
			_1 = false;
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			foreach (KeyValuePair<int, ConfigDataBossChallengeEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeEntryInfo())
			{
				DateTime dateTime = DateTime.Parse(item.Value.StartTimeStr);
				if (currServerTime <= dateTime)
				{
					_1 = dateTime;
					num = item.Key;
					break;
				}
			}
		}
		else
		{
			_1 = true;
		}
		return num;
	}

	public static void GetChallengeInfo(ref List<ConfigDataBossChallengeInfo> _1)
	{
		int entryId = GetEntryId();
		_1.Clear();
		foreach (KeyValuePair<int, ConfigDataBossChallengeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeInfo())
		{
			if (item.Value.EntryId == entryId)
			{
				_1.Add(item.Value);
			}
		}
	}

	public static void GetRewardInfos(ref List<ConfigDataBossChallengeRewardInfo> _1)
	{
		int entryId = GetEntryId();
		_1.Clear();
		foreach (KeyValuePair<int, ConfigDataBossChallengeRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeRewardInfo())
		{
			if (item.Value.EntryId == entryId)
			{
				_1.Add(item.Value);
			}
		}
		_1.Sort((ConfigDataBossChallengeRewardInfo configDataBossChallengeRewardInfo2, ConfigDataBossChallengeRewardInfo configDataBossChallengeRewardInfo) => configDataBossChallengeRewardInfo.ID - configDataBossChallengeRewardInfo2.ID);
	}

	public static void ShowInternalChar(int _1, GameObject _1)
	{
		Image image = GameObjectUtility.FindChildComponent<Image>(_1, "QualityBG", _1: false);
		Image image2 = GameObjectUtility.FindChildComponent<Image>(_1, "HeadIcon", _1: false);
		Image image3 = GameObjectUtility.FindChildComponent<Image>(_1, "HeadDi", _1: false);
		Image image4 = GameObjectUtility.FindChildComponent<Image>(_1, "DiBG", _1: false);
		image.SetActiveSafely(_1: false);
		image2.SetActiveSafely(_1: false);
		image3.SetActiveSafely(_1: false);
		image4.SetActiveSafely(_1: false);
		if (_1 == 0 || _1 == null)
		{
			image3.SetActiveSafely(_1: true);
			image4.SetActiveSafely(_1: true);
		}
		else
		{
			image.SetActiveSafely(_1: true);
			image2.SetActiveSafely(_1: true);
			UIUtility.SetSmallHeadIcon(image2, image, _1);
		}
	}

	public static void UpdateChallengeRedPoint(bool _1 = false)
	{
		bool flag = false;
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return;
		}
		bool _2 = false;
		DateTime _3 = DateTime.MaxValue;
		int bossChallegneOpen = GetBossChallegneOpen(ref _2, ref _3);
		int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
		int num = bossChallegneOpen;
		int _4 = 0;
		if (!_2)
		{
			flag = false;
		}
		else if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BossChallengeBattle, num, out _4))
		{
			if (_4 == 0)
			{
				flag = true;
			}
			if (!_1)
			{
				flag = _4 != dayOfYear;
			}
		}
		else
		{
			flag = true;
		}
		Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_BOSS), flag ? 1 : 0);
	}

	public static void AddExchangeItemNew()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			bool  = false;
			DateTime _2 = DateTime.MaxValue;
			int bossChallegneOpen = GetBossChallegneOpen(ref , ref _2);
			int _3 = 0;
			int num = bossChallegneOpen;
			int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
			if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BossChallengeBattle, num, out _3))
			{
				playerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BossChallengeBattle, num);
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BossChallengeBattle, num, dayOfYear);
			}
			else
			{
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BossChallengeBattle, num, dayOfYear);
			}
			Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_BOSS), 0);
		}
	}

	public static bool CheckXianJianChallenge(bool _1)
	{
		bool _2 = false;
		DateTime _3 = DateTime.MaxValue;
		GetBossChallegneOpen(ref _2, ref _3);
		if (!_2)
		{
			if (_1)
			{
				if (_3 == DateTime.MinValue)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BOSSChallengeUnlock), _3.Month, _3.Day));
				}
			}
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BossChallengeBattle, _1) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BossChallenge, _1))
		{
			return false;
		}
		return true;
	}

	public static UITaskBase StartXianJianChallenge(UIIntent _1, int _1)
	{
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(_1);
		if (configDataBossChallengeEntryInfo == null)
		{
			return null;
		}
		if (GetEntryId() == _1)
		{
			return XianJianChallengeUITask.StartUITask(_1);
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = DateTime.Parse(configDataBossChallengeEntryInfo.StartTimeStr);
		DateTime dateTime2 = DateTime.Parse(configDataBossChallengeEntryInfo.EndTimeStr);
		if (currServerTime < dateTime)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BossChallengeOpenTip), dateTime.Year, dateTime.Month, dateTime.Day));
		}
		else if (currServerTime >= dateTime2)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BossChallengeEndTip));
		}
		return null;
	}

	public static EquipSeparatorType GetCurEntryEquipSeparatorType()
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = GetBossChallengeEntryInfo();
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(bossChallengeEntryInfo?.EntryId ?? 0);
		if (bossChallengeEntryInfo == null || configDataBossChallengeEntryInfo == null)
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		return configDataBossChallengeEntryInfo.EquipSeparatorType;
	}

	public static bool IsDialogOrScenePlayed(int _1, BossPerformanceEnum _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		string arg = GameStaticVar.gamePlayer._0024ojD();
		return PlayerPrefs.GetInt($"BOSSBATTLE_{arg}_{_1}_{_1}", 0) == 1;
	}

	public static void SetDialogOrSceneIsPlayed(int _1, BossPerformanceEnum _1)
	{
		if (_1 != 0)
		{
			string arg = GameStaticVar.gamePlayer._0024ojD();
			PlayerPrefs.SetInt($"BOSSBATTLE_{arg}_{_1}_{_1}", 1);
			PlayerPrefs.Save();
		}
	}

	public static bool IsBossChanllengeRedMark()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		bool  = false;
		DateTime _2 = DateTime.MaxValue;
		int bossChallegneOpen = GetBossChallegneOpen(ref , ref _2);
		if (!)
		{
			return false;
		}
		int bossChallengeTopScoreReward = GetBossChallengeTopScoreReward();
		int _3 = 0;
		if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen, out _3))
		{
			return bossChallengeTopScoreReward > _3;
		}
		return bossChallengeTopScoreReward > 0;
	}

	public static void SaveBossChanllengeScore2Local()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return;
		}
		bool  = false;
		DateTime _2 = DateTime.MaxValue;
		int bossChallegneOpen = GetBossChallegneOpen(ref , ref _2);
		if ()
		{
			int bossChallengeTopScoreReward = GetBossChallengeTopScoreReward();
			int _3 = 0;
			if (!playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen, out _3) || _3 != bossChallengeTopScoreReward)
			{
				playerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen);
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen, bossChallengeTopScoreReward);
			}
		}
	}

	private static int GetBossChallengeTopScoreReward()
	{
		int num = int.MinValue;
		int num2 = ((GetBossChallengeEntryInfo() != null) ? GetBossChallengeEntryInfo().HistoryMaxScore : 0);
		GetRewardInfos(ref m_rewardInfos);
		foreach (ConfigDataBossChallengeRewardInfo rewardInfo in m_rewardInfos)
		{
			if (rewardInfo.Score <= num2 && rewardInfo.Score > num)
			{
				num = rewardInfo.Score;
			}
		}
		return num;
	}
}
