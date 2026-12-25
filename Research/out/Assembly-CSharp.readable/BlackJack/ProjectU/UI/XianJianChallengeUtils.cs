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
		return GameStaticVar.gamePlayer._0024xUd();
	}

	public static BossChallengeEntryInfo GetBossChallengeEntryInfo()
	{
		BossChallengeEntryInfo result = null;
		int entryId = GetEntryId();
		if (entryId != 0)
		{
			result = GameStaticVar.gamePlayer._0024WUd(entryId);
		}
		return result;
	}

	public static ConfigDataBossChallengeEntryInfo GetBossChallengeConf()
	{
		int entryId = GetEntryId();
		return ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(entryId);
	}

	public static int GetBossChallegneOpen(ref bool p1, ref DateTime p2)
	{
		int num = GetEntryId();
		p2 = DateTime.MinValue;
		if (num == 0)
		{
			p1 = false;
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			foreach (KeyValuePair<int, ConfigDataBossChallengeEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeEntryInfo())
			{
				DateTime dateTime = DateTime.Parse(item.Value.StartTimeStr);
				if (currServerTime <= dateTime)
				{
					p2 = dateTime;
					num = item.Key;
					break;
				}
			}
		}
		else
		{
			p1 = true;
		}
		return num;
	}

	public static void GetChallengeInfo(ref List<ConfigDataBossChallengeInfo> p1)
	{
		int entryId = GetEntryId();
		p1.Clear();
		foreach (KeyValuePair<int, ConfigDataBossChallengeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeInfo())
		{
			if (item.Value.EntryId == entryId)
			{
				p1.Add(item.Value);
			}
		}
	}

	public static void GetRewardInfos(ref List<ConfigDataBossChallengeRewardInfo> p1)
	{
		int entryId = GetEntryId();
		p1.Clear();
		foreach (KeyValuePair<int, ConfigDataBossChallengeRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeRewardInfo())
		{
			if (item.Value.EntryId == entryId)
			{
				p1.Add(item.Value);
			}
		}
		p1.Sort((ConfigDataBossChallengeRewardInfo configDataBossChallengeRewardInfo2, ConfigDataBossChallengeRewardInfo configDataBossChallengeRewardInfo) => configDataBossChallengeRewardInfo.ID - configDataBossChallengeRewardInfo2.ID);
	}

	public static void ShowInternalChar(int p1, GameObject p2)
	{
		Image image = GameObjectUtility.FindChildComponent<Image>(p2, "QualityBG", p3: false);
		Image p3 = GameObjectUtility.FindChildComponent<Image>(p2, "HeadIcon", p3: false);
		Image p4 = GameObjectUtility.FindChildComponent<Image>(p2, "HeadDi", p3: false);
		Image p5 = GameObjectUtility.FindChildComponent<Image>(p2, "DiBG", p3: false);
		image.SetActiveSafely(p2: false);
		p3.SetActiveSafely(p2: false);
		p4.SetActiveSafely(p2: false);
		p5.SetActiveSafely(p2: false);
		if (p1 == 0 || p2 == null)
		{
			p4.SetActiveSafely(p2: true);
			p5.SetActiveSafely(p2: true);
		}
		else
		{
			image.SetActiveSafely(p2: true);
			p3.SetActiveSafely(p2: true);
			UIUtility.SetSmallHeadIcon(p3, image, p1);
		}
	}

	public static void UpdateChallengeRedPoint(bool p1 = false)
	{
		bool flag = false;
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return;
		}
		bool p2 = false;
		DateTime p3 = DateTime.MaxValue;
		int bossChallegneOpen = GetBossChallegneOpen(ref p2, ref p3);
		int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
		int p4 = bossChallegneOpen;
		int p5 = 0;
		if (!p2)
		{
			flag = false;
		}
		else if (playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BossChallengeBattle, p4, out p5))
		{
			if (p5 == 0)
			{
				flag = true;
			}
			if (!p1)
			{
				flag = p5 != dayOfYear;
			}
		}
		else
		{
			flag = true;
		}
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_BOSS), flag ? 1 : 0);
	}

	public static void AddExchangeItemNew()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			bool p = false;
			DateTime p2 = DateTime.MaxValue;
			int bossChallegneOpen = GetBossChallegneOpen(ref p, ref p2);
			int p3 = 0;
			int p4 = bossChallegneOpen;
			int dayOfYear = playerContext.GetCurrServerTime().DayOfYear;
			if (playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BossChallengeBattle, p4, out p3))
			{
				playerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BossChallengeBattle, p4);
				playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BossChallengeBattle, p4, dayOfYear);
			}
			else
			{
				playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BossChallengeBattle, p4, dayOfYear);
			}
			Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_BOSS), 0);
		}
	}

	public static bool CheckXianJianChallenge(bool p1)
	{
		bool p2 = false;
		DateTime p3 = DateTime.MaxValue;
		GetBossChallegneOpen(ref p2, ref p3);
		if (!p2)
		{
			if (p1)
			{
				if (p3 == DateTime.MinValue)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BOSSChallengeUnlock), p3.Month, p3.Day));
				}
			}
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BossChallengeBattle, p1) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BossChallenge, p1))
		{
			return false;
		}
		return true;
	}

	public static UITaskBase StartXianJianChallenge(UIIntent p1, int p2)
	{
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(p2);
		if (configDataBossChallengeEntryInfo == null)
		{
			return null;
		}
		if (GetEntryId() == p2)
		{
			return XianJianChallengeUITask.StartUITask(p1);
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = DateTime.Parse(configDataBossChallengeEntryInfo.StartTimeStr);
		DateTime dateTime2 = DateTime.Parse(configDataBossChallengeEntryInfo.EndTimeStr);
		if (currServerTime < dateTime)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BossChallengeOpenTip), dateTime.Year, dateTime.Month, dateTime.Day));
		}
		else if (currServerTime >= dateTime2)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_BossChallengeEndTip));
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

	public static bool IsDialogOrScenePlayed(int p1, BossPerformanceEnum p2)
	{
		if (p1 == 0)
		{
			return true;
		}
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return PlayerPrefs.GetInt($"BOSSBATTLE_{arg}_{p2}_{p1}", 0) == 1;
	}

	public static void SetDialogOrSceneIsPlayed(int p1, BossPerformanceEnum p2)
	{
		if (p1 != 0)
		{
			string arg = GameStaticVar.gamePlayer._0024qkD();
			PlayerPrefs.SetInt($"BOSSBATTLE_{arg}_{p2}_{p1}", 1);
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
		bool p = false;
		DateTime p2 = DateTime.MaxValue;
		int bossChallegneOpen = GetBossChallegneOpen(ref p, ref p2);
		if (!p)
		{
			return false;
		}
		int bossChallengeTopScoreReward = GetBossChallengeTopScoreReward();
		int p3 = 0;
		if (playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen, out p3))
		{
			return bossChallengeTopScoreReward > p3;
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
		bool p = false;
		DateTime p2 = DateTime.MaxValue;
		int bossChallegneOpen = GetBossChallegneOpen(ref p, ref p2);
		if (p)
		{
			int bossChallengeTopScoreReward = GetBossChallengeTopScoreReward();
			int p3 = 0;
			if (!playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen, out p3) || p3 != bossChallengeTopScoreReward)
			{
				playerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen);
				playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BossChallengeScoreReward, bossChallegneOpen, bossChallengeTopScoreReward);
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
