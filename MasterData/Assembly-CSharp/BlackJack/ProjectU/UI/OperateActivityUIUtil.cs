using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OperateActivityUIUtil
{
	public static bool HasAnyActivity()
	{
		return GetValidActivity(null);
	}

	public static bool GetValidActivity(List<ILBOperationalActivityBase> _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		bool result = false;
		foreach (ILBOperationalActivityBase item in projectUPlayerContext.GamePlayer._0024tYD())
		{
			if (IsValidOperateActivity(item, _1))
			{
				result = true;
				_1?.Add(item);
			}
		}
		return result;
	}

	public static bool IsValidActivity(ILBOperationalActivityBase _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (_1 == null || _1._0024QIe() == null)
		{
			return false;
		}
		if (_1 && (!_1._0024vIe(projectUPlayerContext.GetCurrServerTime()) || _1._0024UIe(projectUPlayerContext.GetCurrServerTime())))
		{
			return false;
		}
		string channelID = Singleton<SDKProxy>.Instance.GetChannelID();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OperationalActivity, _1._0024pIe(), _1: false, string.IsNullOrEmpty(channelID) ? null : channelID))
		{
			return false;
		}
		if (!IsActivityUnLock(_1))
		{
			return false;
		}
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(_1._0024QIe().PanelParam);
		if (configDataOperationalPanelParam.PanelClose == OperationalPanelCloseType.OperationalPanelCloseType_Complete && (IsActivityCompleted(_1) || IsActivityRewarded(_1)))
		{
			return false;
		}
		if (configDataOperationalPanelParam.PanelClose == OperationalPanelCloseType.OperationalPanelCloseType_GetReward && IsActivityRewarded(_1))
		{
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(ILBOperationalActivityBase _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (_1 == null || _1._0024QIe() == null)
		{
			return false;
		}
		if (!_1._0024vIe(projectUPlayerContext.GetCurrServerTime()) || _1._0024UIe(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		string channelID = Singleton<SDKProxy>.Instance.GetChannelID();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OperationalActivity, _1._0024pIe(), _1: false, string.IsNullOrEmpty(channelID) ? null : channelID))
		{
			return false;
		}
		if (!IsActivityUnLock(_1))
		{
			return false;
		}
		return true;
	}

	public static bool IsActivityRunning(ILBOperationalActivityBase _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (_1 == null || _1._0024QIe() == null)
		{
			return false;
		}
		if (!_1._0024VIe(projectUPlayerContext.GetCurrServerTime()) || _1._0024uIe(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		string channelID = Singleton<SDKProxy>.Instance.GetChannelID();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OperationalActivity, _1._0024pIe(), _1: false, string.IsNullOrEmpty(channelID) ? null : channelID))
		{
			return false;
		}
		if (!IsActivityUnLock(_1))
		{
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(int _1, bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo(_1);
		if (activityInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsValidOperateActivity(ILBOperationalActivityBase _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (_1 == null || _1._0024QIe() == null)
		{
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_ShareActivity || _1._0024qIe() == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_PlayerLevelUp && _1._0024QIe().ActivityClientType == OperationalActivityType.OperationalActivityType_PlayerLevelUp)
		{
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_CharacterSkinReClaim && !GameStaticVar.gamePlayer._0024Zae(_1._0024PIe(), out var _))
		{
			return false;
		}
		if (_1._0024QIe().ShowPlayerLevel > projectUPlayerContext.GamePlayer._0024uiD())
		{
			return false;
		}
		if (IsPastActivity(_1._0024pIe()))
		{
			return false;
		}
		return IsValidActivity(_1, _1);
	}

	public static ILBOperationalActivityBase GetActivityInfo(OperationalActivityType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024xYD(_1);
	}

	public static ILBOperationalActivityBase GetActivityInfo(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024VYD(_1);
	}

	public static ILBOperationalActivityBase GetActivityInfo(ulong _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024vYD(_1);
	}

	public static int GetMissionIndex(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 == null || _1 == null)
		{
			return -1;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		int result = -1;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			if (operationalActivityParms.get_Item(i) == _1)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static int GetMissionProgress(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(_1, _1);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return 0;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024NIe();
		if (missionIndex >= list.Count)
		{
			return 0;
		}
		return list.get_Item(missionIndex).Progress;
	}

	public static List<BagItem> GetRewardItems(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		int missionIndex = GetMissionIndex(_1, _1);
		if (missionIndex >= 0 && missionIndex < _1._0024QIe().Reward.Count)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1._0024QIe().Reward.get_Item(missionIndex), out var _2);
			return _2;
		}
		return null;
	}

	public static OperationalActivityMissionStatus GetMissionStatus(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(_1, _1);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return OperationalActivityMissionStatus.Completed;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024NIe();
		if (missionIndex >= list.Count)
		{
			return OperationalActivityMissionStatus.Completed;
		}
		return list.get_Item(missionIndex).Status;
	}

	public static bool CanMissionGetReward(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(_1, _1);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return false;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024NIe();
		if (missionIndex >= list.Count)
		{
			return false;
		}
		return list.get_Item(missionIndex).Status == OperationalActivityMissionStatus.Completed;
	}

	public static EmbedMissionInfoForClient GetMissionInfoForClient(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(_1, _1);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return null;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024NIe();
		if (missionIndex >= list.Count)
		{
			return null;
		}
		return list.get_Item(missionIndex);
	}

	public static bool CanMissionRewardSelect(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024QIe();
		if (configDataOperationalActivityInfo == null)
		{
			return false;
		}
		int missionIndex = GetMissionIndex(_1, _1);
		if (configDataOperationalActivityInfo.IsRechargeRebatesMultiRewardMode(missionIndex))
		{
			return true;
		}
		return false;
	}

	public static bool IsActivityCompleted(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return true;
		}
		if (GetActivityClientLogicType(_1) == OperationalActivityType.OperationalActivityType_RechargeBenefit)
		{
			return true;
		}
		if (!(_1 is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase))
		{
			return true;
		}
		foreach (EmbedMissionInfoForClient item in iLBMissionOperationalActivityBase._0024NIe())
		{
			if (item.Status == OperationalActivityMissionStatus.UnCompleted)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsActivityRewarded(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return true;
		}
		switch (GetActivityClientLogicType(_1))
		{
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			if (!(_1 is LBRechargeBenefitOperationalActivityBase lBRechargeBenefitOperationalActivityBase) || lBRechargeBenefitOperationalActivityBase._0024ydc() == null)
			{
				return true;
			}
			if (lBRechargeBenefitOperationalActivityBase._0024ydc() is RechargeBenefitOperationActivityInfo { LinkInfo: not null } rechargeBenefitOperationActivityInfo)
			{
				return !rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet;
			}
			return true;
		case OperationalActivityType.OperationalActivityType_WeekFund:
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			FundInfo fundInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024dUD() : null);
			if (fundInfo == null)
			{
				return true;
			}
			if (!fundInfo.IsActive && projectUPlayerContext.GetCurrServerTime() >= _1._0024sIe())
			{
				return true;
			}
			foreach (KeyValuePair<int, ConfigDataFundDailySignRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFundDailySignRewardInfo())
			{
				if (item.Value.FundID == fundInfo.Id && !fundInfo.AlreadyGotRewardIds.Contains(item.Value.ID))
				{
					return false;
				}
			}
			return true;
		}
		case OperationalActivityType.OperationalActivityType_DiceTable:
			return RotaryTableUtils.IsCycleRewardAllGot();
		case OperationalActivityType.OperationalActivityType_AlipayActivity:
		{
			int num = 0;
			if (_1._0024QIe().OperationalActivityParms.Count > 1)
			{
				num = _1._0024QIe().OperationalActivityParms.get_Item(1).P1;
			}
			if (num <= 0)
			{
				return false;
			}
			return IsGiftStoreItemSellOut(num);
		}
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
			return (_1 as ILBJinDanZengLiOperationalActivityBase)._0024Cje();
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			if (_1 is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
			{
				return iLBAccumulateSelectCardOperationalActivityBase._0024BIe();
			}
			return true;
		default:
			if (!(_1 is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase))
			{
				return true;
			}
			foreach (EmbedMissionInfoForClient item2 in iLBMissionOperationalActivityBase._0024NIe())
			{
				if (item2.Status != OperationalActivityMissionStatus.GetReward)
				{
					return false;
				}
			}
			return true;
		}
	}

	public static bool IsActivityCanOperate(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm in _1._0024QIe().OperationalActivityParms)
		{
			if (IsMissionUnLock(_1, operationalActivityParm) && GetMissionStatus(_1, operationalActivityParm) == OperationalActivityMissionStatus.UnCompleted)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsActivityCanGetReward(ILBOperationalActivityBase _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_RechargeBenefit)
		{
			if (!(_1 is LBRechargeBenefitOperationalActivityBase lBRechargeBenefitOperationalActivityBase) || lBRechargeBenefitOperationalActivityBase._0024ydc() == null)
			{
				return false;
			}
			if (lBRechargeBenefitOperationalActivityBase._0024ydc() is RechargeBenefitOperationActivityInfo { LinkInfo: not null } rechargeBenefitOperationActivityInfo)
			{
				return rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet;
			}
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_DiceTable)
		{
			return RotaryTableUtils.IsCycleRewardCanGet();
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_WeekFund)
		{
			FundInfo fundInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024dUD() : null);
			if (fundInfo == null)
			{
				return false;
			}
			foreach (KeyValuePair<int, ConfigDataFundDailySignRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFundDailySignRewardInfo())
			{
				if (item.Value.FundID == fundInfo.Id && fundInfo.SignDayCount >= item.Value.DailySignCount && !fundInfo.AlreadyGotRewardIds.Contains(item.Value.ID))
				{
					return true;
				}
			}
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_GuildConvene)
		{
			return GuildCallUIController.HasRewardToGet(_1);
		}
		if (_1._0024QIe().ActivityClientType == OperationalActivityType.OperationalActivityType_LimitTimeDiscount)
		{
			if (!projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe()))
			{
				projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe());
				return true;
			}
			List<int> _2 = null;
			projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe(), out _2);
			foreach (ActivityParam operationalActivityParm in _1._0024QIe().OperationalActivityParms)
			{
				if (projectUPlayerContext.GamePlayer._0024LzD(operationalActivityParm.P1, out var _) && (_2 == null || !_2.Contains(operationalActivityParm.P1)))
				{
					return true;
				}
			}
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_RechargeSign)
		{
			LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase = _1 as LBRechargeSignOperationalActivityBase;
			foreach (ActivityParam operationalActivityParm2 in lBRechargeSignOperationalActivityBase._0024QIe().OperationalActivityParms)
			{
				ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm2.P1);
				if (configDataGiftStoreItemInfo == null || !lBRechargeSignOperationalActivityBase._0024Eje(configDataGiftStoreItemInfo.GiftParams1))
				{
					continue;
				}
				for (int i = 1; i < 10; i++)
				{
					if (lBRechargeSignOperationalActivityBase._0024Fje(configDataGiftStoreItemInfo.GiftParams1, i) && !lBRechargeSignOperationalActivityBase._0024hje(configDataGiftStoreItemInfo.GiftParams1, i))
					{
						return true;
					}
				}
			}
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_LinearGift)
		{
			LBLinearGiftOperationalActivityBase obj = _1 as LBLinearGiftOperationalActivityBase;
			int _4 = 0;
			foreach (LinearGiftItem item2 in obj._0024dje())
			{
				if (item2.IsFree && item2.IsUnlocked && !item2.HasBought && projectUPlayerContext.GamePlayer._0024LzD(item2.GiftId, out _4))
				{
					return true;
				}
			}
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi)
		{
			foreach (KeyValuePair<int, ConfigDataJinDanZengLiInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo())
			{
				ConfigDataJinDanZengLiInfo value = item3.Value;
				if (value.RelatedActivityId == _1._0024pIe())
				{
					ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(value.MissionId);
					if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
					{
						return true;
					}
				}
			}
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase = _1 as ILBAccumulateSelectCardOperationalActivityBase;
			foreach (AccumulateSelectCardPhaseInfo item4 in iLBAccumulateSelectCardOperationalActivityBase._0024CIe())
			{
				if (iLBAccumulateSelectCardOperationalActivityBase._0024cIe(item4.PhaseId, AccumulateSelectCardReceiveRewardType.PhaseReward, out var _5))
				{
					return true;
				}
				foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in item4.MilestoneInfos)
				{
					if (iLBAccumulateSelectCardOperationalActivityBase._0024cIe(milestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneReward, out _5))
					{
						return true;
					}
					if (iLBAccumulateSelectCardOperationalActivityBase._0024cIe(milestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneNodeReward, out _5))
					{
						return true;
					}
				}
			}
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchOPATShow)
		{
			return JianghuPracticeUtil.UpdateSMatchActivityRedPoint(() =>
			{
				OperateActivityUITask.UpdateRedPoint();
			}, true, false);
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin && _1._0024QIe().ActivityClientType == OperationalActivityType.OperationalActivityType_AccumulateDaysLoginV2)
		{
			return OPATPanelSevenDayUIController_V2.HasRedPoint(_1);
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			return WishJewelryUIUtil.CanClaimGiftItems(_1._0024pIe());
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_GDTribulationChallenge)
		{
			GDTribulationMainUtil.UpdateGDTribulationChallengeRedPoint();
			string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_JiYiChallenge_Reward, GDTribulationMainUtil.GetCurEntryId());
			return Singleton<RedPointSystem>.Instance._0024Ppb(text) > 0;
		}
		if (!(_1 is ILBMissionOperationalActivityBase))
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm3 in _1._0024QIe().OperationalActivityParms)
		{
			if (GetMissionStatus(_1, operationalActivityParm3) == OperationalActivityMissionStatus.Completed)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsActivityDailyRedMark(ILBOperationalActivityBase _1, bool _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		return !_1;
	}

	public static bool IsActivityWeekRedMark(ILBOperationalActivityBase _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(_1._0024QIe().PanelParam);
		if (configDataOperationalPanelParam != null && configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Week)
		{
			bool flag = projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe(), out var _2);
			DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
			if (flag && _2 != null && _2.Count >= 4)
			{
				DateTime dateTime = new DateTime(_2.get_Item(0), _2.get_Item(1), _2.get_Item(2), _2.get_Item(3), 0, 0);
				DateTime dateTime2 = new DateTime(currServerTime.Year, currServerTime.Month, currServerTime.Day, configDataOperationalPanelParam.RedMarkParam.get_Item(1), 0, 0);
				if (currServerTime < dateTime2)
				{
					dateTime2 = dateTime2.AddDays(-1.0);
				}
				int num = configDataOperationalPanelParam.RedMarkParam.get_Item(0);
				int dayOfWeek = (int)dateTime2.DayOfWeek;
				int num2 = ((dayOfWeek >= num) ? (dayOfWeek - num) : (dayOfWeek + 7 - num));
				DateTime dateTime3 = dateTime2.AddDays(-num2);
				if (dateTime < dateTime3)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsActivityUnLock(ILBOperationalActivityBase _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || _1 == null)
		{
			return false;
		}
		ConditionInfo conditionInfo = new ConditionInfo();
		int _2;
		switch (GetActivityClientLogicType(_1))
		{
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
			if (_1._0024QIe() == null || _1._0024QIe().OperationalActivityParms == null || _1._0024QIe().OperationalActivityParms.Count < 1)
			{
				return true;
			}
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = _1._0024QIe().OperationalActivityParms.get_Item(0).P2;
			return ConditionDescribe.IsConditionMatch(conditionInfo, out _2);
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		{
			if (_1._0024QIe() == null || _1._0024QIe().OperationalActivityParms == null || _1._0024QIe().OperationalActivityParms.Count < 1)
			{
				return true;
			}
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = _1._0024QIe().OperationalActivityParms.get_Item(0).P2;
			ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_FirstRechargeGift);
			if (ConditionDescribe.IsConditionMatch(conditionInfo, out _2))
			{
				if (iLBOperationalActivityBase != null)
				{
					return IsActivityCompleted(iLBOperationalActivityBase);
				}
				return true;
			}
			return false;
		}
		case OperationalActivityType.OperationalActivityType_AlipayActivity:
		{
			ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(_1._0024QIe().ID);
			if (configDataOperationalActivityExtension == null)
			{
				return true;
			}
			return isRightPlatform(configDataOperationalActivityExtension.ShowPlatform);
		}
		case OperationalActivityType.OperationalActivityType_FreshLevel:
			return FreshLevelActivityUITask.IsFreshLevelActivityOpen4Activity();
		case OperationalActivityType.OperationalActivityType_NanKeYiMeng:
			return NankeDreamUtils.IsActivityOpen();
		default:
			return true;
		}
	}

	public static bool IsMissionUnLock(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 == null || _1 == null)
		{
			return true;
		}
		ConditionInfo conditionInfo = new ConditionInfo();
		int _2;
		switch (_1._0024qIe())
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = _1.P1;
			return ConditionDescribe.IsConditionMatch(conditionInfo, out _2);
		case OperationalActivityType.OperationalActivityType_Survey:
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = _1.P2;
			return ConditionDescribe.IsConditionMatch(conditionInfo, out _2);
		default:
			return true;
		}
	}

	public static string GetMissionUIState(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		return _1._0024qIe() switch
		{
			OperationalActivityType.OperationalActivityType_PlayerLevelUp => "Blue", 
			OperationalActivityType.OperationalActivityType_RechargeRebates => "Red", 
			_ => string.Empty, 
		};
	}

	public static bool IsAlipayActivity(ILBOperationalActivityBase _1)
	{
		if (_1 == null || _1._0024qIe() != OperationalActivityType.OperationalActivityType_WindowJump)
		{
			return false;
		}
		if (_1._0024QIe().OperationalActivityParms.Count < 1)
		{
			return false;
		}
		if (_1._0024QIe().OperationalActivityParms.get_Item(0).P1 != 33)
		{
			return false;
		}
		return true;
	}

	public static bool IsGiftStoreItemSellOut(int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataGiftStoreItemInfo == null)
		{
			return true;
		}
		GiftStoreItem giftStoreItem = projectUPlayerContext.GamePlayer._0024lzD(_1);
		ConfigDataGiftStoreItemInfo _2 = null;
		GiftStoreItem _3 = null;
		return StoreGiftWareItem.IsGiftItemSellOut(giftStoreItem, configDataGiftStoreItemInfo, ref _2, ref _3);
	}

	public static bool isRightPlatform(int _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		int num = 0;
		switch (Application.platform)
		{
		case RuntimePlatform.Android:
			num = 2;
			break;
		case RuntimePlatform.OSXPlayer:
		case RuntimePlatform.IPhonePlayer:
			num = 1;
			break;
		case RuntimePlatform.WindowsPlayer:
			num = 4;
			break;
		case RuntimePlatform.WindowsEditor:
			num = 7;
			break;
		}
		return (_1 & num) != 0;
	}

	public static bool IsPastActivity(int _1)
	{
		return GetActivityInfo(_1)?._0024QIe().IsResident ?? false;
	}

	public static bool IsPastActivityUnlocked(int _1)
	{
		if (!IsPastActivity(_1))
		{
			return false;
		}
		return GetActivityInfo(_1)._0024XIe();
	}

	public static bool IsPastActivityGameFuncOpen(int _1, bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo(_1);
		GameFunctionType gameFuncType = UnchartedUIUtility.AdaptGameFunctionType(activityInfo._0024qIe());
		if (gameFuncType == GameFunctionType.GameFunctionType_None)
		{
			return true;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(gameFuncType, out var _2))
		{
			if (_1)
			{
				if (_2 == 2006)
				{
					foreach (ConditionInfo item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo().FirstOrDefault((KeyValuePair<int, ConfigDataGameFunctionOpenInfo> keyValuePair) => keyValuePair.Value.GameFunctionType == gameFuncType).Value.OpenCondition)
					{
						if (item.CondType == ConditionType.ConditionType_PlayerLevel)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OperationalItem), item.P1));
							break;
						}
					}
				}
				else
				{
					TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
				}
			}
			return false;
		}
		return true;
	}

	public static List<int> GetPastActivityUnlockItemIdList()
	{
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024tYD())
		{
			if (!item._0024QIe().IsResident)
			{
				continue;
			}
			foreach (ItemInfo item2 in item._0024QIe().ResidentUnlockItem)
			{
				if (!list.Contains(item2.ItemId))
				{
					list.Add(item2.ItemId);
				}
			}
		}
		return list;
	}

	public static List<int> GetPastActivityList()
	{
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024tYD())
		{
			if (item._0024QIe().IsResident)
			{
				list.Add(item._0024pIe());
			}
		}
		return list;
	}

	public static OperationalActivityType GetActivityServerType(ILBOperationalActivityBase _1)
	{
		return _1?._0024qIe() ?? OperationalActivityType.OperationalActivityType_None;
	}

	public static OperationalActivityType GetActivityClientLogicType(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return OperationalActivityType.OperationalActivityType_None;
		}
		OperationalActivityType operationalActivityType = _1._0024qIe();
		if (operationalActivityType == OperationalActivityType.OperationalActivityType_WindowJump)
		{
			if (_1._0024QIe().ActivityClientType != OperationalActivityType.OperationalActivityType_WindowJump)
			{
				return _1._0024QIe().ActivityClientType;
			}
			if (_1._0024QIe().OperationalActivityParms.Count > 0 && Enum.IsDefined(typeof(OperationalActivityType), _1._0024QIe().OperationalActivityParms.get_Item(0).P1))
			{
				return (OperationalActivityType)_1._0024QIe().OperationalActivityParms.get_Item(0).P1;
			}
		}
		return operationalActivityType;
	}

	public static OperationalActivityType GetActivityClientControllerType(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return OperationalActivityType.OperationalActivityType_None;
		}
		OperationalActivityType activityClientType = _1._0024QIe().ActivityClientType;
		if (activityClientType == OperationalActivityType.OperationalActivityType_WindowJump && _1._0024QIe().OperationalActivityParms.Count > 0 && Enum.IsDefined(typeof(OperationalActivityType), _1._0024QIe().OperationalActivityParms.get_Item(0).P1))
		{
			return (OperationalActivityType)_1._0024QIe().OperationalActivityParms.get_Item(0).P1;
		}
		return activityClientType;
	}

	public static void JumpToSelectCard(OperationalActivityType _1, UIIntent _1, Action _1)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo(_1);
		if (activityInfo == null || activityInfo._0024QIe() == null || activityInfo._0024QIe().OperationalActivityParms.Count == 0)
		{
			Debug.LogError("activitycamp == null || activitycamp.GetConfig() == null || activitycamp.GetConfig().OperationalActivityParms.Count == 0");
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024QIe();
		int selectCardPoolId = ((IsActivityOpen(activityInfo) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
		Action jumpAction = () =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				SelectCardUITask.StartTask(_1, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
					if (_1 != null)
					{
						_1();
					}
				}, selectCardPoolId);
			});
		};
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(selectCardPoolId);
		if (selectCardPoolId > 0 && configDataCardPoolInfo != null && configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024dxD(selectCardPoolId, out var _))
		{
			ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(activityInfo._0024pIe());
			MessageBox.Show((configDataOperationalActivityExtension != null) ? ((StringTableId)Enum.Parse(typeof(StringTableId), configDataOperationalActivityExtension.StrParam1)) : StringTableId.StringTableId_ManualUnlockCardPoolTip, () =>
			{
				ActivityCampNetTask activityCampNetTask = new ActivityCampNetTask(selectCardPoolId);
				activityCampNetTask.EventOnStop += (Task task) =>
				{
					if (!(task is ActivityCampNetTask activityCampNetTask2))
					{
						TipWindowUITask.ShowTipWindow(-99, TipWindowUITask.TipType.Normal);
					}
					else if (activityCampNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(activityCampNetTask2.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						if (GameStaticVar.gamePlayer._0024zWD(selectCardPoolId) <= GameStaticVar.playerContext.GetCurrServerTime())
						{
							selectCardPoolId = 0;
						}
						jumpAction();
					}
				};
				activityCampNetTask.Start();
			}, null);
		}
		else
		{
			jumpAction();
		}
	}

	public static void SetSelectCardButtonState(int _1, CommonUIStateController _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1.SetActiveSafely(_1: true);
		_1.SetToUIStateExtra("Name2");
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0)
		{
			int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p);
			int _2;
			if (configDataCardPoolInfo == null)
			{
				Debug.LogError("cardPoolConf == null: " + p);
			}
			else if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024dxD(p, out _2))
			{
				_1.SetToUIStateExtra("Name1");
			}
			else if (GameStaticVar.gamePlayer._0024zWD(p) <= GameStaticVar.playerContext.GetCurrServerTime())
			{
				_1.SetActiveSafely(_1: false);
			}
		}
	}

	public static bool OperateActivityJump(ILBOperationalActivityBase _1, ActivityParam _1, UIIntent _1, Action _1 = null)
	{
		bool result = true;
		switch (_1._0024qIe())
		{
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			TurnTableUtil.OpenTurnTablePanel(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SelectCard:
		{
			int num2 = _1?.P1 ?? 0;
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam(num2);
			windowJumpIntent.m_prevIntent = _1;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_Raffle, windowJumpIntent, true);
			break;
		}
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_LibaiStory:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
			JumpToUnrealSea(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
			JumpToStrangeMaze(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze2:
			JumpToStrangeMaze2(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_MoziYunNiHeJi:
			JumpToMozi(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_OldRegion:
			JumpToChasm(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
			JumpToBuddha(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_DiceTable:
			JumpToDiceTable(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_WindowJump:
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
		case OperationalActivityType.OperationalActivityType_FengShen:
		case OperationalActivityType.OperationalActivityType_SimulationGame:
			GeneralJump(_1, _1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_XianJian:
			JumpToXianJian(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_BattlePass:
			JumpToBattlePass(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			JumpToXuanYuanSword(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_QianNv:
			JumpToQianNv(null);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			CampCharacterActivityEntry.EnterActivity(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			JumpToEnScrollDraw(_1._0024pIe(), _1);
			break;
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
			result = JumpToBaoQingTian(_1);
			break;
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
			JumpToNewBossChanllenge(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_CliqueChallenge:
			JumpToJianghu(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_GreenSnake:
			JumpToGreenSnake(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
			JumpToPinBallMachine(_1._0024QIe().OperationalActivityParms.get_Item(0).P1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			JumpToYiJianLu(_1);
			break;
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
			JumpToTianDiZhanJi(_1);
			break;
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			JumpToQuShuiLiuShang(_1);
			break;
		case OperationalActivityType.OperationalActivityType_DunHuang:
			JumpToDunHuang(_1);
			break;
		case OperationalActivityType.OperationalActivityType_TearLessGate:
			JumpToFlopGame(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			JumpToYunShanActivity(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenMain:
			JumpToSouShen(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			JumpToXiYou(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouRogue:
			JumpToXiYouRogue(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_RiftReview:
			JumpToRiftReview(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_JiuruCompanion:
			JumpToJiuRuCompanion(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_NanKeYiMeng:
			JumpToNankeDreamMain(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_EightDiagram:
			JumpToEightDiagram(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_AbyssReappear:
			JumpToWangZhiYuan(_1._0024pIe(), _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_FengShenStory:
			JumpToFengShenStoryMain(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_CloudGallery:
			JumpToCloudGallery(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_Crossword:
			JumpToCrossword(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SoulAbyssNewHardShow:
			JumpToSoulAbyssNewHard(_1._0024pIe(), _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SuHunShow:
			JumpToSuHun(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
			JumpToOperateActivityUITask(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			JumpToWishJewelry(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_GDTribulation:
			JumpToGDTribulation(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_RelicBattle:
			JumpToRelicBattle(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_CTriditionalStyle:
			JumpToCTriditionalStyle(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_CollectionPanelShow:
			JumpToCollectPanelShow(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
			JumpToRiftChallenge(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_BotGame:
			JumpToBotGame(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_WuDaoCup:
			JumpToWuDaoCup(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_JiuRuPro:
			JumpToJiuRuPro(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_CelebrityStory:
			JumpToCelebrityStory(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_BotGameAssistance:
			JumpToBotGameAssist(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
			JumpToUnrealSea(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SixXuanXu:
		{
			int num = _1?.P1 ?? 0;
			SixXuanXuMainUITask.StartUITask(_1, num, (bool flag) =>
			{
				if (flag)
				{
					_1?.Invoke();
				}
			});
			break;
		}
		default:
			result = false;
			break;
		}
		return result;
	}

	public static bool JumpToUnrealSea(ILBOperationalActivityBase _1, UIIntent _1, Action _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_UnrealSea, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_UnrealSea);
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID != _1._0024pIe())
			{
				continue;
			}
			bool flag = true;
			if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_Default)
			{
				flag = false;
				UnRealSeaManualUITask.StartUITask(_1._0024pIe(), 0, _1, null, (bool flag2) =>
				{
					if (flag2)
					{
						_1?.Invoke();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_Simple)
			{
				UnRealSeaManualUITask_V2.StartUITask(_1._0024pIe(), _1);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ThreeCostPreHeat)
			{
				UnRealSeaManualUITask_3CPreHeat.StartUITask(_1._0024pIe(), _1);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ActivityCamp)
			{
				flag = CommonUITask.Instance.EnterActivityCamp(_1._0024pIe());
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ZhongQiu)
			{
				MidAutumnActivityUtils.EnterMidAutomn(MidAutumnActivityVersion.OB33, _1._0024pIe(), _1);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_OB39)
			{
				GaoHuangJunMainUITask.StartUITask(_1, _1._0024pIe());
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_DianCang)
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					ULRCollectActivityUITask.StartUITaskByActivityId(_1._0024pIe(), _1, () =>
					{
						UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectActivityUITask));
					});
				}, FadeStyle.Black, 0f);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ShenMo)
			{
				UnrealSeaShenMoUITask.StartUITaskByActivityId(_1, _1._0024pIe());
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_LiBai)
			{
				flag = false;
				UnRealSeaLiBaiUITask.StartUITask(_1, _1._0024pIe(), () =>
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_BLZC)
			{
				flag = false;
				UnRealSea3DBLZCMainUITask.StartUITask(_1, _1._0024pIe(), () =>
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_SanGuoXHCM)
			{
				flag = false;
				UnRealSeaSanGuoXHCMUITask.StartUITask(_1, _1._0024pIe(), () =>
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
			{
				flag = false;
				TaiWuUnrealSeaUITask.StartUITask(_1, _1._0024pIe(), () =>
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
			{
				CTriditionalStyleStoryUITask.StartUITaskByActivityId(_1, _1._0024pIe());
			}
			else
			{
				CommonUITask.Instance.EnterMLScene(_1._0024pIe(), _1);
			}
			if (flag && _1 != null)
			{
				_1();
			}
			break;
		}
		return true;
	}

	public static void JumpToStrangeMaze(ILBOperationalActivityBase _1, Action _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear))
		{
			CommonUITask.Instance.EnterMazeMap();
			_1?.Invoke();
		}
	}

	public static void JumpToStrangeMaze2(ILBOperationalActivityBase _1, Action _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_StrangeMaze2, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_StrangeMaze2);
			return;
		}
		CommonUITask.Instance.EnterStrangeMaze2();
		_1?.Invoke();
	}

	public static void JumpToMozi(ILBOperationalActivityBase _1, UIIntent _1, Action _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_Mozi, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Mozi);
		}
		else if (MoziRoadUtils.IsActivityOpen(_1._0024pIe()))
		{
			MoziRoadUITask.EnterMoziRoad(_1, _1, MoziRoadUITask.StartUIType.Default, _1._0024pIe());
		}
	}

	public static void JumpToChasm(ILBOperationalActivityBase _1, UIIntent _1, Action _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Chasm, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Chasm);
		}
		else
		{
			if (!ChasmUIUtil.CanOpen())
			{
				return;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				ChasmUITask.StartTask(_1);
				if (_1 != null)
				{
					_1();
				}
			});
		}
	}

	public static void JumpToBuddha(ILBOperationalActivityBase _1, UIIntent _1, Action _1)
	{
		if (!BuddhaUIUtil.CanOpen())
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			BuddhaUITask.StartTaskFromActivity(_1._0024pIe(), _1, null, (bool flag) =>
			{
				if (flag)
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					_1?.Invoke();
				}
			});
		});
	}

	public static void JumpToDiceTable(UIIntent _1, Action _1)
	{
		if (!RotaryTableUtils.CanEnterDice(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			RotaryTableUtils.StartUITask(_1);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToXianJian(ILBOperationalActivityBase _1, Action _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XianJian))
		{
			CommonUITask.Instance.FirstEnterXianJianCamp();
			_1?.Invoke();
		}
	}

	public static void JumpToBattlePass(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (BattlePassUtil.IsBattlePassOpen())
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				BattlePassUITask.StartUITask(_1);
				if (_1 != null)
				{
					_1();
				}
			});
			return;
		}
		int _2 = 0;
		GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_BattlePass, out _2);
		if (_2 != 2006)
		{
			return;
		}
		foreach (ConditionInfo item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo().FirstOrDefault((KeyValuePair<int, ConfigDataGameFunctionOpenInfo> keyValuePair) => keyValuePair.Value.GameFunctionType == GameFunctionType.GameFunctionType_BattlePass).Value.OpenCondition)
		{
			if (item.CondType == ConditionType.ConditionType_PlayerLevel)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OperationalItem), item.P1));
				break;
			}
		}
	}

	public static void JumpToXuanYuanSword(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			XuanYuanSwordMainUITask.StartUITask(_1, _1: true);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToQianNv(Action _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_QianNv))
		{
			ILBOperationalActivityBase activityInfo = GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
			if (activityInfo != null && CommonUITask.Instance.EnterActivityCamp(activityInfo._0024pIe()))
			{
				_1?.Invoke();
			}
		}
	}

	public static void JumpToEnScrollDraw(int _1, UIIntent _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EnchantmentScrollSelect))
		{
			EnScrollDrawUITask.StartTask(_1, _1);
		}
	}

	public static bool JumpToBaoQingTian(UIIntent _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BaoQingTian))
		{
			return false;
		}
		CommonUITask.Instance.EnterBaoQT(_1);
		return true;
	}

	public static void JumpToNewBossChanllenge(UIIntent _1, Action _1)
	{
		if (!NewBossChallengeUtils.IsNewBossChallengeOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			NewBossChallengeUITask.StartTask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(NewBossChallengeUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToJianghu(UIIntent _1, Action _1 = null)
	{
		if (!JianghuPracticeUtil.IsFuncOpen(_1: true))
		{
			return;
		}
		JianghuPracticeMainUITask.StartUITask(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeMainUITask));
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToJianghuShouji(UIIntent _1, Action _1 = null)
	{
		if (!JianghuPracticeUtil.IsFuncOpen() || (!JianghuPracticeUtil.IsSweepTypeShow(2) && !JianghuPracticeUtil.IsSweepTypeShow(3)))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JiangHuLimitCollectLockTip);
			return;
		}
		JianghuPracticeMainUITask.StartUITask(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeMainUITask));
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(JianghuPracticeMainUITask.TaskName);
			JianghuPracticeUtil.EnterSweepTask(2, uITaskBase.CurrentIntent);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToGreenSnake(UIIntent _1, Action _1 = null)
	{
		if (GreenSnakeUtils.IsActivityEnd(_1: true))
		{
			return;
		}
		GreenSnakeEntryUITask.StartTask(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(GreenSnakeEntryUITask));
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToXiYou(UIIntent _1, Action _1 = null)
	{
		if (XiYouUtils.IsActivityEnd(_1: true))
		{
			return;
		}
		XiYouUtils.EnterXiYouEntry(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(XiYouEntryUITask));
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToRiftReview(UIIntent _1, Action _1 = null)
	{
		if (!RiftReviewUtils.IsActivityOpen(_1: true))
		{
			return;
		}
		RiftReviewUITask.StartUITask(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(RiftReviewUITask));
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToEightDiagram(UIIntent _1, Action _1 = null)
	{
		if (!EightDiagramUtils.IsActivityOpen(_1: true))
		{
			return;
		}
		EightDiagramUITask.StartUITask(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(EightDiagramUITask));
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToXiYouRogue(UIIntent _1, Action _1 = null)
	{
		if (!XiYouRogueEnterUITask.IsRogueOpen())
		{
			return;
		}
		if (!XiYouRogueUIUtil.IsVeteran())
		{
			XiYouBeginnerTipUITask.StartUITask(_1, _1);
			return;
		}
		XiYouRogueEnterUITask.StartRogue(_1, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToPinBallMachine(int _1, UIIntent _1, Action _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PinBallMachine))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (CatBlindBoxUITask.StartUITask(_1, _1) != null && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToYiJianLu(UIIntent _1, Action _1 = null)
	{
		if (!YiJianLuHelper.CheckOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (YiJianLuMainUITask.StartTask(_1) != null && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToTianDiZhanJi(UIIntent _1, Action _1 = null)
	{
		if (!TianDiZhanJiUtils.IsFuncOpen() || !TianDiZhanJiUtils.IsActivityOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (TianDiZhanJiUITask.StartTask(_1) != null && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToQuShuiLiuShang(UIIntent _1, Action _1 = null)
	{
		if (!QuShuiLiuShangUIHelper.CheckOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			QuShuiLiuShangUITask.StartUITask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(QuShuiLiuShangUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToDunHuang(UIIntent _1, Action _1 = null)
	{
		if (!DunHuangHelper.IsActivityOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			DunHuangMainUITask.StartUITask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(DunHuangMainUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToFabaoChallenge(UIIntent _1, ILBOperationalActivityBase _1, Action _1 = null)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return;
		}
		int difficult = FaBaoChallengeUtil.GetDifficult();
		FaBaoChallengeUITask.StartUITask(_1, difficult, 0, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToFengShenGame(UIIntent _1, ILBOperationalActivityBase _1, Action _1 = null)
	{
		FengShenGameMainUITask.StartUITask(_1, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToFlopGame(UIIntent _1, ILBOperationalActivityBase _1, Action _1 = null)
	{
		if (!FlopGameUtils.CheckFlopOpen(_1: true))
		{
			return;
		}
		ActivityParam confId = _1._0024QIe().OperationalActivityParms.get_Item(0);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FlopGameEntryUITask.StartUITask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameEntryUITask));
				if (_1 != null)
				{
					_1();
				}
			}, confId.P2);
		});
	}

	public static void JumpToYunShanActivity(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (!YunShanBigMapUIUtil.IsYunShanOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			YunShanBigMapUIUtil.EnterYunShanActivity(_1);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToSouShen(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (!SouShenUIUtility.IsSouShenOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			SouShenUIUtility.EnterSouShenMap(_1, () =>
			{
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToAbyssChallenge(UIIntent _1, Action _1 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_AbysslChallenge))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (SoulAbyssUITask.StartTask(_1) != null && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToJiuRuCompanion(UIIntent _1, Action _1 = null)
	{
		if (!JiuRuCompanionUtils.IsOpen(_1: true))
		{
			return;
		}
		JiuRuCompanionUITask.StartUITask(_1, 0, 0, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	public static void JumpToOldRegion(UIIntent _1, Action _1 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegion))
		{
			return;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_OldRegionBattle, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		if (!projectUPlayerContext.GamePlayer._0024Oyd().HasValue)
		{
			using Dictionary<int, ConfigDataOldRegionInfo>.Enumerator enumerator = ConfigDataLoader.Instance.GetAllConfigDataOldRegionInfo().GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, ConfigDataOldRegionInfo> current = enumerator.Current;
				string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityTime);
				string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
				TipWindowUITask.ShowTipWindow(string.Format(format, current.Value.BeginDateTime.ToString(text), current.Value.EndDateTime.ToString(text)));
				return;
			}
		}
		OldRegionUITask.StartUITask(_1);
		_1?.Invoke();
	}

	public static void JumpToPeakArena(UIIntent _1, Action _1 = null)
	{
		if (!PeakArenaUtils.IsFuncOpen())
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			PeakArenaUITask.StartUITask(_1);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToExchangeStore(UIIntent _1, ConfigDataOperationalActivityInfo _1, Action _1 = null)
	{
		if (_1 == null || _1.OperationalActivityParms.Count == 0)
		{
			Debug.LogError("活动商店id为空！JumpToExchangeStore");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (ActivityStoreExchangeUITask.StartTask(_1.OperationalActivityParms.get_Item(0).P1, _1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			}) != null && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToSoulMerge(UIIntent _1, Action _1 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulMerge) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulRemakeFunc))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			SoulMergeUITask.StartTask(_1);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToSuHun(UIIntent _1, Action _1 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			SoulMergeUITask.StartTask(_1, SoulMergeUITask.SoulMergeUIType.Su);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToUnchart(int _1, UIIntent _1, Action _1 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpiritLight))
		{
			return;
		}
		SecretsTopType secretsTopType = SecretsTopType.SecretsTopType_Unknow;
		if (Enum.IsDefined(typeof(SecretsTopType), _1))
		{
			secretsTopType = (SecretsTopType)_1;
		}
		UnchartedUITask.StartTask(_1, secretsTopType, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			UIManager.Instance.FindUITaskWithName(typeof(UnchartedUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}

	public static void JumpToFreshLevel(UIIntent _1, Action _1 = null)
	{
		if (!FreshLevelActivityUITask.IsFreshLevelOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FreshLevelActivityUITask.StartTask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FreshLevelActivityUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToSelfBuildMain(UIIntent _1, Action _1 = null)
	{
		if (SBSectHomeUIUtil.CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect))
		{
			return;
		}
		SBSectHomeUITask.StartUITask(_1, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public static void JumpToNankeDreamMain(UIIntent _1, Action _1 = null)
	{
		if (!NankeDreamUtils.IsActivityOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			NankeDreamMainUITask.StartUITask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(NankeDreamMainUITask));
			}, (bool flag) =>
			{
				if (flag && _1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToFengShenStoryMain(UIIntent _1, Action _1 = null)
	{
		if (!FengShenYanYiPlotUtil.IsActivityOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FengShenYanYiPlotMainUITask.StartUITask(_1, 0, _1: false, _1: false, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FengShenYanYiPlotMainUITask));
				_1?.Invoke();
			});
		});
	}

	public static void JumpToCloudGallery(UIIntent _1, Action _1 = null)
	{
		if (!CloudGalleryHelper.IsCloudGalleryOpen(_1: true) || !CloudGalleryHelper.CurrentEntryId().HasValue)
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CloudGalleryMainUITask.StartUITask(_1, (bool flag) =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CloudGalleryMainUITask));
				if (flag && _1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToCrossword(UIIntent _1, Action _1 = null)
	{
		if (!CrosswordUtil.IsCrosswordOpen(_1: true))
		{
			return;
		}
		CrosswordMainUITask.StartUITask(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(CrosswordMainUITask));
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static UITask JumpToActivityIntegrationEntry(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (_1 == null || !_1._0024XIe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			return null;
		}
		int p = _1._0024QIe().OperationalActivityParms.get_Item(0).P2;
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024KAe(_1._0024pIe(), out _2, ActivtyOpenLimitFlag.InOperation))
		{
			return ActivityIntegrationEntryUITask.StartUITask(p, _1, (bool flag) =>
			{
				if (flag && _1 != null)
				{
					_1();
				}
			});
		}
		TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
		return null;
	}

	public static void JumpToWangZhiYuan(int _1, UIIntent _1, Action _1 = null)
	{
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024kAe(OperationalActivityType.OperationalActivityType_AbyssReappear, out _2, ActivtyOpenLimitFlag.InOperation))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (WangZhiYuanUITask.StartUITask(_1, _1, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(WangZhiYuanUITask));
				}) != null && _1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
		}
	}

	public static void JumpToSoulAbyssNewHard(int _1, UIIntent _1, Action _1 = null)
	{
		if (SoulAbyssNewHardUtil.IsFuncOpen(_1: true))
		{
			SoulAbyssNewHardUITask.StartUITask(_1);
			_1?.Invoke();
		}
	}

	public static void JumpToWishJewelry(UIIntent _1, Action _1 = null)
	{
		if (WishJewelryUIUtil.IsFuncOpen(_1: true))
		{
			WishJewelryUITask.StartUITask(_1);
			_1?.Invoke();
		}
	}

	public static void JumpToGDTribulation(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(GDTribulationMainUtil.GetCurEntryId(), _1: true))
		{
			return;
		}
		GDTribulationMainUtil.StartMainUITaskCheckDialog(_1, GDTribulationMainUtil.GetCurEntryId(), (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	public static void JumpToRiftChallenge(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (_1 == null || _1._0024QIe() == null)
		{
			return;
		}
		if (_1._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_RiftChallenge)
		{
			int num = 3201;
			foreach (KeyValuePair<int, ConfigDataAchievementActivityExtInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAchievementActivityExtInfo())
			{
				if (item.Key == _1._0024pIe() && item.Value.Params.Count > 0)
				{
					num = item.Value.Params.get_Item(0);
					break;
				}
			}
			RiftUITask.StartTask(_1, num, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(RiftUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			if (_1._0024QIe().ActivityType != OperationalActivityType.OperationalActivityType_RiftNewChapter)
			{
				return;
			}
			RiftUnrealSeaUITask.StartUITaskByActivityId(_1._0024pIe(), _1, 0, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(RiftUnrealSeaUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		}
	}

	public static void JumpToRelicBattle(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (!RelicBattleMainUtil.IsFuncOpen(_1: true))
		{
			return;
		}
		RelicBattleMainUITask.StartUITask(_1, RelicBattleMainUtil.GetCurEntryId(), (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	public static void JumpToCTriditionalStyle(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (!CTriditionalStyleUtil.IsFuncOpen(_1: true))
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024KAe(_1._0024pIe(), out var _2, ActivtyOpenLimitFlag.InOperation))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(_1._0024pIe());
		if (entryConfigByActivityId == null)
		{
			Debug.LogErrorFormat("OperateActivityUIUtil.JumpToCTriditionalStyle entry config not found, activityId={0}", _1._0024pIe());
		}
		else
		{
			CTriditionalStyleUtil.StartUITask(_1, entryConfigByActivityId.ID);
			_1?.Invoke();
		}
	}

	public static void JumpToCollectPanelShow(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		ActivityParam valueSafely = _1._0024QIe().OperationalActivityParms.GetValueSafely(0);
		if (valueSafely != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(valueSafely.P2);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024qIe() != OperationalActivityType.OperationalActivityType_CollectionPanelShow)
			{
				OperateActivityJump(iLBOperationalActivityBase, null, _1, _1);
			}
		}
	}

	public static void JumpToBotGame(UIIntent _1, Action _1 = null)
	{
		if (GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_BotGame, out var _))
		{
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
			if (botGameGSEntryInfo != null)
			{
				BotGameMainEntryUITask.StartUITask(botGameGSEntryInfo._0024tfb(GameStaticVar.gamePlayer._0024NTd()), _1);
				_1?.Invoke();
			}
		}
	}

	public static void JumpToWuDaoCup(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (_1 == null || !(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = gamePlayer._0024lXB(_1._0024pIe());
		if (configDataWuDaoCupEntryInfo == null)
		{
			configDataWuDaoCupEntryInfo = WuDaoCupUtility.GetOpenEntryConfig(0, _1: true);
		}
		else if (!WuDaoCupUtility.IsFuncOpen(_1: true))
		{
			return;
		}
		if (configDataWuDaoCupEntryInfo == null)
		{
			return;
		}
		if (!gamePlayer._0024HXB(configDataWuDaoCupEntryInfo.ID, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		WuDaoCupMainUITask.StartUITask(_1, configDataWuDaoCupEntryInfo.ID, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	public static void JumpToJiuRuPro(UIIntent _1, Action _1 = null)
	{
		if (JiuRuProUtility.IsJiuRuProOpen(_1: true) && JiuRuProUITask.StartUITask(_1) != null)
		{
			_1?.Invoke();
		}
	}

	public static void JumpToCelebrityStory(UIIntent _1, Action _1 = null)
	{
		if (CelebrifyStoryUtility.IsCelebrifyStoryOpen(_1: true))
		{
			CelebrifyStoryMainUITask.StartUITask(_1);
			_1?.Invoke();
		}
	}

	public static void JumpToBotGameAssist(UIIntent _1, Action _1 = null)
	{
		if (!BotGameAssistUIUtil.IsFuncOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			BotGameAssistMainUITask.StartUITask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(BotGameAssistMainUITask));
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	public static void JumpToPvPLobby(UIIntent _1, Action _1 = null)
	{
		if (PVPLobbyUtils.IsFuncOpen())
		{
			PVPLobbyMainUITask.StartUITask(_1);
			_1?.Invoke();
		}
	}

	public static void JumpToOperateActivityUITask(ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OperationalActivity, _1: false))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_OperationalActivity);
			return;
		}
		OperateActivityUITask.StartTask(_1, _1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(OperateActivityUITask));
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void GeneralJump(ILBOperationalActivityBase _1, ActivityParam _1, UIIntent _1, Action _1)
	{
		if (_1 == null || _1._0024QIe() == null)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		switch (GetActivityClientLogicType(_1))
		{
		case OperationalActivityType.OperationalActivityType_RiftNew:
		{
			WindowJumpIntent windowJumpIntent2 = new WindowJumpIntent();
			windowJumpIntent2.m_prevIntent = _1;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_Rift, windowJumpIntent2, true);
			break;
		}
		case OperationalActivityType.OperationalActivityType_OldRegionNew:
			JumpToOldRegion(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_PeakArena:
			JumpToPeakArena(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_DiceTable:
			JumpToDiceTable(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_HeroSkin:
			WindowJump.JumpToStore(StoreId.StoreId_SkinHero, 0, _1, _1: true, -1, -1, _1.P3);
			break;
		case OperationalActivityType.OperationalActivityType_SoulRemake:
			JumpToSoulMerge(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeStore:
			WindowJump.JumpToStore(StoreId.StoreId_RechargeActivity, 0, _1);
			break;
		case OperationalActivityType.OperationalActivityType_JiuruTower:
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_JiuruTower, null, true);
			break;
		case OperationalActivityType.OperationalActivityType_Store:
		{
			int num = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P2 : (-1));
			int num2 = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P3 : (-1));
			StoreId storeId = StoreId.StoreId_OldWorldClassic;
			if (Enum.IsDefined(typeof(StoreId), num))
			{
				storeId = (StoreId)num;
			}
			WindowJump.JumpToStore(storeId, 0, _1, _1: true, -1, -1, num2);
			break;
		}
		case OperationalActivityType.OperationalActivityType_Delegate:
		{
			int num3 = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P2 : 0);
			if (WindowJump.CanOpenJumpFunction(GameFunctionType.GameFunctionType_DelegateMission, num3, 0, _1: true))
			{
				WindowJumpIntent windowJumpIntent2 = new WindowJumpIntent();
				windowJumpIntent2.PushParam(num3);
				windowJumpIntent2.m_prevIntent = _1;
				WindowJump.JumpTo(GameFunctionType.GameFunctionType_DelegateMission, windowJumpIntent2);
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_Uncharted:
			JumpToUnchart((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P2 : 0, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_CliqueChallenge:
			JumpToJianghu(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_AbysslChallenge:
			JumpToAbyssChallenge(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
			JumpToPinBallMachine((operationalActivityParms == null || operationalActivityParms.Count <= 0) ? 1 : operationalActivityParms.get_Item(0).P1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			JumpToYiJianLu(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
			JumpToTianDiZhanJi(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			JumpToQuShuiLiuShang(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_TearLessGate:
			JumpToFlopGame(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_DunHuang:
			JumpToDunHuang(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_FreshLevel:
			JumpToFreshLevel(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SelfBuildMain:
			JumpToSelfBuildMain(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
			JumpToFabaoChallenge(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_FengShen:
			JumpToFengShenGame(_1, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenMain:
			JumpToSouShen(null, _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenPVPMain:
		{
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.m_prevIntent = _1;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_SouShenPVPFast, windowJumpIntent, true);
			break;
		}
		case OperationalActivityType.OperationalActivityType_JiangHuShouJi:
			JumpToJianghuShouji(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouRogue:
			JumpToXiYouRogue(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_ExchangeStore:
			JumpToExchangeStore(_1, _1._0024QIe(), _1);
			break;
		case OperationalActivityType.OperationalActivityType_DoubleRecharge:
			WindowJump.JumpToStore(StoreId.StoreId_RechargeActivity, 0, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SoulAbyssNewHardShow:
			JumpToSoulAbyssNewHard(_1._0024pIe(), _1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SuHunShow:
			JumpToSuHun(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			JumpToWishJewelry(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_SimulationGame:
			SimulationGameEntryUITask.StartUITask(_1, (bool flag) =>
			{
				if (flag && _1 != null)
				{
					_1();
				}
			});
			break;
		}
	}

	public static void UpdateRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		bool flag = false;
		foreach (ILBOperationalActivityBase item in projectUPlayerContext.GamePlayer._0024tYD())
		{
			if (HaveRedPointForRedSetting(item))
			{
				flag = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_OPERATEACTIVITY, flag ? 1 : 0);
	}

	public static bool HaveRedPoint(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsValidOperateActivity(_1))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe());
		flag |= projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe(), out var _);
		switch (ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(_1._0024QIe().PanelParam).RedMark)
		{
		case OperationalRedmarkType.OperationalRedmarkType_Mission:
			if (flag)
			{
				return IsActivityCanGetReward(_1);
			}
			return true;
		case OperationalRedmarkType.OperationalRedmarkType_New:
			return !flag;
		case OperationalRedmarkType.OperationalRedmarkType_NotComplete:
			if (flag)
			{
				return IsActivityCanOperate(_1);
			}
			return true;
		case OperationalRedmarkType.OperationalRedmarkType_Daily:
			return IsActivityDailyRedMark(_1, flag);
		case OperationalRedmarkType.OperationalRedmarkType_Week:
			if (flag)
			{
				return IsActivityWeekRedMark(_1);
			}
			return true;
		default:
			return false;
		}
	}

	public static bool HaveRedPointForRedSetting(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsValidOperateActivity(_1))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe());
		flag |= projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe(), out var _);
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(_1._0024QIe().PanelParam);
		PlayerBasicRedPointInfo playerBasicRedPointInfo = GameStaticVar.gamePlayer._0024UjD();
		if (playerBasicRedPointInfo._0024rkb())
		{
			return false;
		}
		if (playerBasicRedPointInfo.RedPoints.Contains(1))
		{
			switch (configDataOperationalPanelParam.RedMark)
			{
			case OperationalRedmarkType.OperationalRedmarkType_Mission:
				if (flag)
				{
					return IsActivityCanGetReward(_1);
				}
				return true;
			case OperationalRedmarkType.OperationalRedmarkType_New:
				return !flag;
			case OperationalRedmarkType.OperationalRedmarkType_NotComplete:
				if (flag)
				{
					return IsActivityCanOperate(_1);
				}
				return true;
			case OperationalRedmarkType.OperationalRedmarkType_Daily:
				return IsActivityDailyRedMark(_1, flag);
			case OperationalRedmarkType.OperationalRedmarkType_Week:
				if (flag)
				{
					return IsActivityWeekRedMark(_1);
				}
				return true;
			}
		}
		else if (playerBasicRedPointInfo.RedPoints.Contains(2))
		{
			if (configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Mission)
			{
				return IsActivityCanGetReward(_1);
			}
			return false;
		}
		return false;
	}

	public static void SetRedPoint(ILBOperationalActivityBase _1)
	{
		if (_1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(_1._0024QIe().PanelParam);
			if (configDataOperationalPanelParam != null && configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Week)
			{
				DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
				projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe());
				List<int> list = new List<int> { currServerTime.Year, currServerTime.Month, currServerTime.Day, currServerTime.Hour };
				projectUPlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe(), list);
			}
			else
			{
				projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe());
			}
		}
	}

	public static void SetLimitTimeDiscountRedPoint(ILBOperationalActivityBase _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || _1._0024QIe().ActivityClientType != OperationalActivityType.OperationalActivityType_LimitTimeDiscount)
		{
			return;
		}
		List<int> _2 = null;
		projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe(), out _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		foreach (ActivityParam operationalActivityParm in _1._0024QIe().OperationalActivityParms)
		{
			if (projectUPlayerContext.GamePlayer._0024LzD(operationalActivityParm.P1, out var _) && !_2.Contains(operationalActivityParm.P1))
			{
				_2.Add(operationalActivityParm.P1);
			}
		}
		projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe());
		projectUPlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_OperationalActivity, _1._0024pIe(), _2);
	}

	public static string GetMissionItemText(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 == null || _1 == null)
		{
			return string.Empty;
		}
		return _1._0024qIe() switch
		{
			OperationalActivityType.OperationalActivityType_AccumulateDaysLogin => string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OperationalAccumulateDaysLoginItem), _1.P1), 
			OperationalActivityType.OperationalActivityType_PlayerLevelUp => string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OperationalPlayerLevelUpItem), ""), 
			OperationalActivityType.OperationalActivityType_RechargeRebates => string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityRebates), ""), 
			OperationalActivityType.OperationalActivityType_Survey => string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OperationalItem), _1.P2), 
			_ => string.Empty, 
		};
	}

	public static string GetMissionItemText2(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 == null || _1 == null)
		{
			return string.Empty;
		}
		switch (_1._0024qIe())
		{
		case OperationalActivityType.OperationalActivityType_Survey:
		{
			int num = GetMissionIndex(_1, _1) + 1;
			return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OperationalSurveyItem), num);
		}
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			return _1.P1.ToString();
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
			return ((float)_1.P1 / 100f).ToString();
		default:
			return string.Empty;
		}
	}

	public static string GetActivityBannerText(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin)
		{
			if (!(_1 is LBMissionOperationalActivityBase lBMissionOperationalActivityBase) || lBMissionOperationalActivityBase._0024rdc().Count < 1)
			{
				return string.Empty;
			}
			List<OperationalActivityEmbedMission> list = lBMissionOperationalActivityBase._0024rdc();
			return list.get_Item(list.Count - 1).Progress.ToString();
		}
		return string.Empty;
	}

	public static void SetTimeGroup(Transform _1, ILBOperationalActivityBase _1, string _1 = null)
	{
		if (!(null == _1) && _1 != null)
		{
			ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(_1._0024QIe().PanelParam);
			CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
			Text component2 = _1.Find("ValueText").GetComponent<Text>();
			if (null != component && !string.IsNullOrEmpty(_1))
			{
				component.SetToUIStateExtra(_1);
			}
			component2.text = GetTimeStr(_1);
		}
	}

	public static string GetTimeStr(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		DateTime dateTime = _1._0024RIe();
		DateTime dateTime2 = _1._0024sIe();
		return GetTimeStr(dateTime, dateTime2);
	}

	public static string GetTimeEndStr(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		DateTime dateTime = _1._0024sIe();
		string arg = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day) + " {2:D2}:{3:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityEndTip), arg);
	}

	public static string GetTimeStr(DateTime _1, DateTime _1)
	{
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", _1.Month, _1.Day, _1.TimeOfDay.Hours, _1.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", _1.Month, _1.Day, _1.TimeOfDay.Hours, _1.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityTime), arg, arg2);
	}

	public static string GetTimeStrWithoutPrefix(DateTime _1, DateTime _1)
	{
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", _1.Month, _1.Day, _1.TimeOfDay.Hours, _1.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", _1.Month, _1.Day, _1.TimeOfDay.Hours, _1.TimeOfDay.Minutes);
		return $"{arg}-{arg2}";
	}

	public static string GetActivityTimeDurationWithoutPrefix(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		DateTime dateTime = _1._0024RIe();
		DateTime dateTime2 = _1._0024sIe();
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", dateTime2.Month, dateTime2.Day, dateTime2.TimeOfDay.Hours, dateTime2.TimeOfDay.Minutes);
		return $"{arg}-{arg2}";
	}

	public static string GetRewardTimeStr(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		DateTime dateTime = _1._0024RIe();
		DateTime dateTime2 = _1._0024SIe();
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", dateTime2.Month, dateTime2.Day, dateTime2.TimeOfDay.Hours, dateTime2.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityRewardTime), arg, arg2);
	}

	public static void SetItemGroup(Transform _1, ILBOperationalActivityBase _1, ActivityParam _1)
	{
		List<BagItem> rewardItems = GetRewardItems(_1, _1);
		SetItemGroup(_1, rewardItems);
	}

	public static void SetItemGroup(Transform _1, List<ItemInfo> _1)
	{
		int num = _1?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(_1.gameObject, num);
		CommonItemIconUIController commonItemIconUIController = null;
		for (int i = 0; i < num; i++)
		{
			commonItemIconUIController = ((_1.childCount > i) ? _1.GetChild(i).GetComponent<CommonItemIconUIController>() : UIUtility.AttachCommonItemIconCtrl(_1, true, false));
			if (null != commonItemIconUIController)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetItemInfo(_1.get_Item(i));
			}
		}
	}

	public static void SetItemGroup(Transform _1, List<BagItem> _1)
	{
		int num = _1?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(_1.gameObject, num);
		CommonItemIconUIController commonItemIconUIController = null;
		for (int i = 0; i < num; i++)
		{
			commonItemIconUIController = ((_1.childCount > i) ? _1.GetChild(i).GetComponent<CommonItemIconUIController>() : UIUtility.AttachCommonItemIconCtrl(_1, true, false));
			if (null != commonItemIconUIController)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetItemInfo(_1.get_Item(i));
			}
		}
	}

	public static bool IsGiftExpired(int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || configDataGiftStoreItemInfo == null)
		{
			return false;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		if (!(currServerTime < configDataGiftStoreItemInfo.ShowStartDateTime))
		{
			return currServerTime >= configDataGiftStoreItemInfo.ShowEndDateTime;
		}
		return true;
	}
}
