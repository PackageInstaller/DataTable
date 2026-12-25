using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class QuShuiLiuShangUIHelper
{
	public const GameFunctionType FeiHuaLingFuncType = GameFunctionType.GameFunctionType_FeiHuaLing;

	public const OperationalActivityType FeiHuaLingActivityType = OperationalActivityType.OperationalActivityType_FeiHuaLing;

	public const GameFunctionType LaoMaoMangHeFuncType = GameFunctionType.GameFunctionType_PinBallMachine;

	public const OperationalActivityType LaoMaoMangHeActivityType = OperationalActivityType.OperationalActivityType_PinBallMachine;

	public const GameFunctionType MianFeiZhaoHuanFuncType = GameFunctionType.GameFunctionType_CharacterSelect;

	public const OperationalActivityType MianFeiZhaoHuanActivityType = OperationalActivityType.OperationalActivityType_FreeTenSelect;

	public const GameFunctionType ShanHeYiDongFuncType = GameFunctionType.GameFunctionType_DelegateMission;

	public const OperationalActivityType ShanHeYiDongActivityType = OperationalActivityType.OperationalActivityType_Delegate;

	public static bool CheckOpen(bool p1 = false)
	{
		if (!IsGameFunctionOpen(p1))
		{
			return false;
		}
		if (!IsGMTOpen(p1))
		{
			return false;
		}
		if (!IsActivityOpen(p1))
		{
			return false;
		}
		return true;
	}

	public static bool IsGameFunctionOpen(bool p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_QuShuiLiuShang, p1))
		{
			return true;
		}
		Log("QuShuiLiuShang gameFunction not open! GameFunctionType_QuShuiLiuShang");
		return false;
	}

	public static bool IsGMTOpen(bool p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_QuShuiLiuShang, p1))
		{
			Log("QuShuiLiuShang GMT not open. ClientFuncEntry_QuShuiLiuShang");
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(bool p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (iLBOperationalActivityBase == null)
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6907);
			}
			return false;
		}
		DateTime dateTime = GameStaticVar.gamePlayer._0024PUd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024Gke();
		DateTime dateTime3 = iLBOperationalActivityBase._0024hke();
		if (dateTime < dateTime2)
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6915);
			}
			return false;
		}
		if (dateTime >= dateTime3)
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6916);
			}
			return false;
		}
		return true;
	}

	public static bool CheckAndHintEntryActivityOpenCommonLogic(ILBOperationalActivityBase p1, bool p2)
	{
		if (p1 == null)
		{
			if (p2)
			{
				CommonUtility.ShowErrorCodeStringInfo(6907);
			}
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = p1._0024Gke();
		DateTime dateTime2 = p1._0024hke();
		if (currServerTime < dateTime)
		{
			if (p2)
			{
				ShowTips1(Mathf.CeilToInt((float)(dateTime - currServerTime).TotalDays));
			}
			return false;
		}
		if (currServerTime >= dateTime2)
		{
			if (p2)
			{
				CommonUtility.ShowErrorCodeStringInfo(6916);
			}
			return false;
		}
		return true;
	}

	public static IEnumerable<ConfigDataMissionInfo> GetShowQuShuiLiuShangCfgs(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return Enumerable.Empty<ConfigDataMissionInfo>();
		}
		int activityId = p1._0024eke();
		return from configDataMissionInfo in ConfigDataLoader.Instance.GetAllConfigDataMissionInfo().Values
			where configDataMissionInfo.RelatedActivityId == activityId && configDataMissionInfo.MissionType == MissionType.MissionType_QuShuiLiuShang && configDataMissionInfo.CompleteCondList.IsIndexValid(0) && configDataMissionInfo.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue && configDataMissionInfo.CompleteCondList.get_Item(0).P1 == activityId
			orderby configDataMissionInfo.CompleteCondList.get_Item(0).P2
			select configDataMissionInfo;
	}

	public static int GetEntryMissionIdByQuShuiLiuShangActivity(int p1, OperationalActivityType p2)
	{
		MissionCompleteCondType condType;
		switch (p2)
		{
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
			condType = MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum;
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			condType = MissionCompleteCondType.MissionCompleteCondType_SelectCard;
			break;
		case OperationalActivityType.OperationalActivityType_Delegate:
			condType = MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum;
			break;
		default:
			condType = MissionCompleteCondType.MissionCompleteCondType_Unknow;
			return 0;
		}
		return (from configDataMissionInfo in ConfigDataLoader.Instance.GetAllConfigDataMissionInfo().Values
			where configDataMissionInfo.RelatedActivityId == p1 && configDataMissionInfo.MissionType == MissionType.MissionType_ActivityDaily && configDataMissionInfo.CompleteCondList.IsIndexValid(0) && configDataMissionInfo.CompleteCondList.get_Item(0).CondType == condType
			select configDataMissionInfo.ID).FirstOrDefault();
	}

	public static int GetMissionLiuShangRewardValue(int p1, int p2)
	{
		int result = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (configDataMissionInfo != null && configDataMissionInfo.PostEventList.IsIndexValid(0))
		{
			MissionPostEventInfo missionPostEventInfo = configDataMissionInfo.PostEventList.get_Item(0);
			if (missionPostEventInfo.PostEventType == MissionPostEventType.MissionPostEventType_AddActivityActiveValue && missionPostEventInfo.P1 == p2)
			{
				result = missionPostEventInfo.P2;
			}
		}
		return result;
	}

	public static int TryShowGetLiuShangRewardHint(int p1, int p2)
	{
		int missionLiuShangRewardValue = GetMissionLiuShangRewardValue(p1, p2);
		if (missionLiuShangRewardValue > 0)
		{
			ShowTips2(missionLiuShangRewardValue);
		}
		return missionLiuShangRewardValue;
	}

	public static ILBOperationalActivityBase GetShanHeYiDongActivity()
	{
		foreach (int delegateMissionActivityId in ConfigDataLoader.Instance.GetDelegateMissionActivityIds())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(delegateMissionActivityId);
			if (iLBOperationalActivityBase != null)
			{
				return iLBOperationalActivityBase;
			}
		}
		return null;
	}

	public static bool HasRedPoint()
	{
		if (!CheckOpen())
		{
			return false;
		}
		if (HasQuShuiCupRewardCanGet())
		{
			return true;
		}
		if (FeiHuaLingUIHelper.HasRedPoint())
		{
			return true;
		}
		if (HasLaoMaoMangHeRedPoint())
		{
			return true;
		}
		if (HasMianFeiZhaoHuanRedPoint())
		{
			return true;
		}
		if (HasShanHeYiDongRedPoint())
		{
			return true;
		}
		return false;
	}

	public static bool HasQuShuiCupRewardCanGet()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(currServerTime))
		{
			return false;
		}
		foreach (ConfigDataMissionInfo showQuShuiLiuShangCfg in GetShowQuShuiLiuShangCfgs(iLBOperationalActivityBase))
		{
			int iD = showQuShuiLiuShangCfg.ID;
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(iD);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanPlayLaoMao()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_PinBallMachine);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
		if (configDataOperationalActivityInfo == null || !configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
		{
			return false;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		PrizePoolManager prizePoolManager = new PrizePoolManager(p);
		int poolId = prizePoolManager.CurrentPoolInfo.PoolId;
		int maxDrawTimesOnce = prizePoolManager.MaxDrawTimesOnce;
		int p2;
		return GameStaticVar.gamePlayer.CanDrawFromPinBallSlotMachine(p, maxDrawTimesOnce, poolId, out p2);
	}

	public static bool HasLaoMaoMangHeRedPoint(bool p1 = true)
	{
		return HasEntryRedPointCommonLogic(OperationalActivityType.OperationalActivityType_PinBallMachine, GameFunctionType.GameFunctionType_PinBallMachine, p1);
	}

	public static bool HasMianFeiZhaoHuanRedPoint(bool p1 = true)
	{
		return HasEntryRedPointCommonLogic(OperationalActivityType.OperationalActivityType_FreeTenSelect, GameFunctionType.GameFunctionType_CharacterSelect, p1);
	}

	public static bool HasShanHeYiDongRedPoint(bool p1 = true)
	{
		return HasEntryRedPointCommonLogic(OperationalActivityType.OperationalActivityType_Delegate, GameFunctionType.GameFunctionType_DelegateMission, p1);
	}

	public static bool HasEntryRedPointCommonLogic(OperationalActivityType p1, GameFunctionType p2, bool p3)
	{
		if (!UIUtility.CheckFunctionOpen(p2, p2: false))
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = ((p1 != OperationalActivityType.OperationalActivityType_Delegate) ? GameStaticVar.gamePlayer._0024zZD(p1) : GetShanHeYiDongActivity());
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(currServerTime))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase2 = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (iLBOperationalActivityBase2 == null)
		{
			return false;
		}
		int entryMissionIdByQuShuiLiuShangActivity = GetEntryMissionIdByQuShuiLiuShangActivity(iLBOperationalActivityBase2._0024eke(), p1);
		if (entryMissionIdByQuShuiLiuShangActivity == 0)
		{
			return false;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(entryMissionIdByQuShuiLiuShangActivity);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(entryMissionIdByQuShuiLiuShangActivity);
		if (configDataMissionInfo == null)
		{
			return false;
		}
		bool flag = iLBGamePlayerProcessingMissionBase?._0024ije() ?? false;
		if (flag & p3)
		{
			return true;
		}
		bool flag2 = GameStaticVar.gamePlayer._0024tyD(entryMissionIdByQuShuiLiuShangActivity);
		if (!flag && !flag2)
		{
			if (p1 != OperationalActivityType.OperationalActivityType_PinBallMachine)
			{
				if (configDataMissionInfo.HasStartTime())
				{
					DateTime currServerTime2 = GameStaticVar.playerContext.GetCurrServerTime();
					if (currServerTime2 >= configDataMissionInfo.StartTime && currServerTime2 <= configDataMissionInfo.EndTime)
					{
						return true;
					}
					return false;
				}
				return true;
			}
			if (CanPlayLaoMao())
			{
				return true;
			}
		}
		return false;
	}

	public static string GetTips1(int p1)
	{
		string singleChineseNumber = UIUtility.GetSingleChineseNumber(p1);
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_QuShuiLiuShang1), singleChineseNumber);
	}

	public static void ShowTips1(int p1)
	{
		TipWindowUITask.ShowTipWindow(GetTips1(p1));
	}

	public static void ShowTips2(int p1)
	{
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_QuShuiLiuShang2), p1));
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[QuShuiLiuShangUIHelper] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[QuShuiLiuShangUIHelper] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[QuShuiLiuShangUIHelper] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[QuShuiLiuShangUIHelper] {p1}");
	}
}
