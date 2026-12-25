using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class NewBossChallengeUtils
{
	public static void UpdateRedPoint()
	{
		if (!IsNewBossChallengeOpen(p1: false))
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_DAILY, 0);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_REWARD, 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_DAILY, (!IsEnterEntry()) ? 1 : 0);
			int rewardCount = GetRewardCount();
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_REWARD, rewardCount);
		}
	}

	public static int GetRewardCount()
	{
		if (!IsNewBossChallengeOpen(p1: false))
		{
			return 0;
		}
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_GlobalBossChallengeEx);
		int num = 0;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(GameStaticVar.gamePlayer._0024yUd());
		if (configDataBossChallengeExEntryInfo != null)
		{
			foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
			{
				if (item._0024ije() && configDataBossChallengeExEntryInfo.MissionList.Contains(item._0024Hje()))
				{
					num++;
				}
			}
		}
		return num;
	}

	private static bool IsEnterEntry()
	{
		int p = GameStaticVar.gamePlayer._0024yUd();
		int p2 = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_BossChallengeExBattle, p, out p2);
		return p2 != 0;
	}

	public static void EnterEntry()
	{
		int p = GameStaticVar.gamePlayer._0024yUd();
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_BossChallengeExBattle, p);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_BossChallengeExBattle, p, 1);
	}

	public static BossChallengeExEntryInfo GetBossChallengeEntryInfo()
	{
		int num = GameStaticVar.gamePlayer._0024yUd();
		if (num != 0)
		{
			return GameStaticVar.gamePlayer._0024ilD(num);
		}
		return null;
	}

	public static BossChallengeExEntryInfo GetBossChallengeEntryInfo(int p1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		if (configDataBossChallengeExLevelInfo != null)
		{
			return GameStaticVar.gamePlayer._0024ilD(configDataBossChallengeExLevelInfo.EntryId);
		}
		return null;
	}

	public static BossChallengeExLevelInfo GetBossChallengeLevelInfo(int p1)
	{
		BossChallengeExEntryInfo bossChallengeEntryInfo = GetBossChallengeEntryInfo(p1);
		if (bossChallengeEntryInfo != null)
		{
			bossChallengeEntryInfo.LevelInfos.TryGetValue(p1, out var value);
			return value;
		}
		return null;
	}

	public static bool AcitivityOpenBeforeReward(OperationalActivityType p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_BossChallengeEx);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime >= iLBOperationalActivityBase._0024gke())
		{
			return currServerTime < iLBOperationalActivityBase._0024Hke();
		}
		return false;
	}

	public static bool IsNewBossChallengeOpen(bool p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BossChallengeExBattle, p1) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BossChallengeEx, p1))
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_BossChallengeEx);
		GameStaticVar.playerContext.GetCurrServerTime();
		if (!AcitivityOpenBeforeReward(OperationalActivityType.OperationalActivityType_BossChallengeEx))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (GetBossChallengeEntryInfo() == null)
		{
			if (p1)
			{
				DateTime dateTime = DateTime.MinValue;
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				foreach (KeyValuePair<int, ConfigDataBossChallengeExEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeExEntryInfo())
				{
					DateTime dateTime2 = DateTime.Parse(item.Value.StartTimeStr);
					if (currServerTime <= dateTime2)
					{
						dateTime = dateTime2;
						break;
					}
				}
				Debug.LogWarning("Activity not open !!!!");
				string p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityNotOpen);
				if (dateTime != DateTime.MinValue)
				{
					p2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BOSSChallengeUnlock), dateTime.Month, dateTime.Day);
				}
				TipWindowUITask.ShowTipWindow(p2);
			}
			return false;
		}
		return true;
	}
}
