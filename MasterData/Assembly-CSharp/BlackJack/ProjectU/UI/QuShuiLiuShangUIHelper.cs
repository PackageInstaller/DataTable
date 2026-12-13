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

	public static bool CheckOpen(bool _1 = false)
	{
		if (!IsGameFunctionOpen(_1))
		{
			return false;
		}
		if (!IsGMTOpen(_1))
		{
			return false;
		}
		if (!IsActivityOpen(_1))
		{
			return false;
		}
		return true;
	}

	public static bool IsGameFunctionOpen(bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_QuShuiLiuShang, _1))
		{
			return true;
		}
		Log("QuShuiLiuShang gameFunction not open! GameFunctionType_QuShuiLiuShang");
		return false;
	}

	public static bool IsGMTOpen(bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_QuShuiLiuShang, _1))
		{
			Log("QuShuiLiuShang GMT not open. ClientFuncEntry_QuShuiLiuShang");
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(bool _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (iLBOperationalActivityBase == null)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6907);
			}
			return false;
		}
		DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024RIe();
		DateTime dateTime3 = iLBOperationalActivityBase._0024sIe();
		if (dateTime < dateTime2)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6915);
			}
			return false;
		}
		if (dateTime >= dateTime3)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6916);
			}
			return false;
		}
		return true;
	}

	public static bool CheckAndHintEntryActivityOpenCommonLogic(ILBOperationalActivityBase _1, bool _1)
	{
		if (_1 == null)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6907);
			}
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = _1._0024RIe();
		DateTime dateTime2 = _1._0024sIe();
		if (currServerTime < dateTime)
		{
			if (_1)
			{
				ShowTips1(Mathf.CeilToInt((float)(dateTime - currServerTime).TotalDays));
			}
			return false;
		}
		if (currServerTime >= dateTime2)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6916);
			}
			return false;
		}
		return true;
	}

	public static IEnumerable<ConfigDataMissionInfo> GetShowQuShuiLiuShangCfgs(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return Enumerable.Empty<ConfigDataMissionInfo>();
		}
		int activityId = _1._0024pIe();
		return from configDataMissionInfo in ConfigDataLoader.Instance.GetAllConfigDataMissionInfo().Values
			where configDataMissionInfo.RelatedActivityId == activityId && configDataMissionInfo.MissionType == MissionType.MissionType_QuShuiLiuShang && configDataMissionInfo.CompleteCondList.IsIndexValid(0) && configDataMissionInfo.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue && configDataMissionInfo.CompleteCondList.get_Item(0).P1 == activityId
			orderby configDataMissionInfo.CompleteCondList.get_Item(0).P2
			select configDataMissionInfo;
	}

	public static int GetEntryMissionIdByQuShuiLiuShangActivity(int _1, OperationalActivityType _1)
	{
		MissionCompleteCondType condType;
		switch (_1)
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
			where configDataMissionInfo.RelatedActivityId == _1 && configDataMissionInfo.MissionType == MissionType.MissionType_ActivityDaily && configDataMissionInfo.CompleteCondList.IsIndexValid(0) && configDataMissionInfo.CompleteCondList.get_Item(0).CondType == condType
			select configDataMissionInfo.ID).FirstOrDefault();
	}

	public static int GetMissionLiuShangRewardValue(int _1, int _1)
	{
		int result = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo != null && configDataMissionInfo.PostEventList.IsIndexValid(0))
		{
			MissionPostEventInfo missionPostEventInfo = configDataMissionInfo.PostEventList.get_Item(0);
			if (missionPostEventInfo.PostEventType == MissionPostEventType.MissionPostEventType_AddActivityActiveValue && missionPostEventInfo.P1 == _1)
			{
				result = missionPostEventInfo.P2;
			}
		}
		return result;
	}

	public static int TryShowGetLiuShangRewardHint(int _1, int _1)
	{
		int missionLiuShangRewardValue = GetMissionLiuShangRewardValue(_1, _1);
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
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(delegateMissionActivityId);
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
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(currServerTime))
		{
			return false;
		}
		foreach (ConfigDataMissionInfo showQuShuiLiuShangCfg in GetShowQuShuiLiuShangCfgs(iLBOperationalActivityBase))
		{
			int iD = showQuShuiLiuShangCfg.ID;
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(iD);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanPlayLaoMao()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_PinBallMachine);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
		if (configDataOperationalActivityInfo == null || !configDataOperationalActivityInfo.OperationalActivityParms.IsIndexValid(0))
		{
			return false;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		PrizePoolManager prizePoolManager = new PrizePoolManager(p);
		int poolId = prizePoolManager.CurrentPoolInfo.PoolId;
		int maxDrawTimesOnce = prizePoolManager.MaxDrawTimesOnce;
		int ;
		return GameStaticVar.gamePlayer.CanDrawFromPinBallSlotMachine(p, maxDrawTimesOnce, poolId, out );
	}

	public static bool HasLaoMaoMangHeRedPoint(bool _1 = true)
	{
		return HasEntryRedPointCommonLogic(OperationalActivityType.OperationalActivityType_PinBallMachine, GameFunctionType.GameFunctionType_PinBallMachine, _1);
	}

	public static bool HasMianFeiZhaoHuanRedPoint(bool _1 = true)
	{
		return HasEntryRedPointCommonLogic(OperationalActivityType.OperationalActivityType_FreeTenSelect, GameFunctionType.GameFunctionType_CharacterSelect, _1);
	}

	public static bool HasShanHeYiDongRedPoint(bool _1 = true)
	{
		return HasEntryRedPointCommonLogic(OperationalActivityType.OperationalActivityType_Delegate, GameFunctionType.GameFunctionType_DelegateMission, _1);
	}

	public static bool HasEntryRedPointCommonLogic(OperationalActivityType _1, GameFunctionType _1, bool _1)
	{
		if (!UIUtility.CheckFunctionOpen(_1, _1: false))
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = ((_1 != OperationalActivityType.OperationalActivityType_Delegate) ? GameStaticVar.gamePlayer._0024xYD(_1) : GetShanHeYiDongActivity());
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(currServerTime))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase2 = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_QuShuiLiuShang);
		if (iLBOperationalActivityBase2 == null)
		{
			return false;
		}
		int entryMissionIdByQuShuiLiuShangActivity = GetEntryMissionIdByQuShuiLiuShangActivity(iLBOperationalActivityBase2._0024pIe(), _1);
		if (entryMissionIdByQuShuiLiuShangActivity == 0)
		{
			return false;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(entryMissionIdByQuShuiLiuShangActivity);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(entryMissionIdByQuShuiLiuShangActivity);
		if (configDataMissionInfo == null)
		{
			return false;
		}
		bool flag = iLBGamePlayerProcessingMissionBase?._0024tHe() ?? false;
		if (flag & _1)
		{
			return true;
		}
		bool flag2 = GameStaticVar.gamePlayer._0024rxD(entryMissionIdByQuShuiLiuShangActivity);
		if (!flag && !flag2)
		{
			if (_1 != OperationalActivityType.OperationalActivityType_PinBallMachine)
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

	public static string GetTips1(int _1)
	{
		string singleChineseNumber = UIUtility.GetSingleChineseNumber(_1);
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_QuShuiLiuShang1), singleChineseNumber);
	}

	public static void ShowTips1(int _1)
	{
		TipWindowUITask.ShowTipWindow(GetTips1(_1));
	}

	public static void ShowTips2(int _1)
	{
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_QuShuiLiuShang2), _1));
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[QuShuiLiuShangUIHelper] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[QuShuiLiuShangUIHelper] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[QuShuiLiuShangUIHelper] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[QuShuiLiuShangUIHelper] {_1}");
	}
}
