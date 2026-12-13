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
		if (!IsNewBossChallengeOpen(_1: false))
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_DAILY, 0);
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_REWARD, 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_DAILY, (!IsEnterEntry()) ? 1 : 0);
			int rewardCount = GetRewardCount();
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE_REWARD, rewardCount);
		}
	}

	public static int GetRewardCount()
	{
		if (!IsNewBossChallengeOpen(_1: false))
		{
			return 0;
		}
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024TRD(MissionType.MissionType_GlobalBossChallengeEx);
		int num = 0;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(GameStaticVar.gamePlayer._0024spd());
		if (configDataBossChallengeExEntryInfo != null)
		{
			foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
			{
				if (item._0024hBe() && configDataBossChallengeExEntryInfo.MissionList.Contains(item._0024GBe()))
				{
					num++;
				}
			}
		}
		return num;
	}

	private static bool IsEnterEntry()
	{
		int num = GameStaticVar.gamePlayer._0024spd();
		int  = 0;
		GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_BossChallengeExBattle, num, out );
		return  != 0;
	}

	public static void EnterEntry()
	{
		int num = GameStaticVar.gamePlayer._0024spd();
		GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_BossChallengeExBattle, num);
		GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_BossChallengeExBattle, num, 1);
	}

	public static BossChallengeExEntryInfo GetBossChallengeEntryInfo()
	{
		int num = GameStaticVar.gamePlayer._0024spd();
		if (num != 0)
		{
			return GameStaticVar.gamePlayer._0024HfD(num);
		}
		return null;
	}

	public static BossChallengeExEntryInfo GetBossChallengeEntryInfo(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		if (configDataBossChallengeExLevelInfo != null)
		{
			return GameStaticVar.gamePlayer._0024HfD(configDataBossChallengeExLevelInfo.EntryId);
		}
		return null;
	}

	public static BossChallengeExLevelInfo GetBossChallengeLevelInfo(int _1)
	{
		BossChallengeExEntryInfo bossChallengeEntryInfo = GetBossChallengeEntryInfo(_1);
		if (bossChallengeEntryInfo != null)
		{
			bossChallengeEntryInfo.LevelInfos.TryGetValue(_1, out var value);
			return value;
		}
		return null;
	}

	public static bool AcitivityOpenBeforeReward(OperationalActivityType _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_BossChallengeEx);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime >= iLBOperationalActivityBase._0024fCe())
		{
			return currServerTime < iLBOperationalActivityBase._0024GCe();
		}
		return false;
	}

	public static bool IsNewBossChallengeOpen(bool _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BossChallengeExBattle, _1) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BossChallengeEx, _1))
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_BossChallengeEx);
		GameStaticVar.playerContext.GetCurrServerTime();
		if (!AcitivityOpenBeforeReward(OperationalActivityType.OperationalActivityType_BossChallengeEx))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (GetBossChallengeEntryInfo() == null)
		{
			if (_1)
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
				string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityNotOpen);
				if (dateTime != DateTime.MinValue)
				{
					text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BOSSChallengeUnlock), dateTime.Month, dateTime.Day);
				}
				TipWindowUITask.ShowTipWindow(text);
			}
			return false;
		}
		return true;
	}
}
