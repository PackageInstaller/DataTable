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

	public static bool GetValidActivity(List<ILBOperationalActivityBase> p1, bool p2 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		bool result = false;
		foreach (ILBOperationalActivityBase item in projectUPlayerContext.GamePlayer._0024vZD())
		{
			if (IsValidOperateActivity(item, p2))
			{
				result = true;
				p1?.Add(item);
			}
		}
		return result;
	}

	public static bool IsValidActivity(ILBOperationalActivityBase p1, bool p2 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (p1 == null || p1._0024Fke() == null)
		{
			return false;
		}
		if (p2 && (!p1._0024kke(projectUPlayerContext.GetCurrServerTime()) || p1._0024Jke(projectUPlayerContext.GetCurrServerTime())))
		{
			return false;
		}
		string channelID = Singleton<SDKProxy>.Instance.GetChannelID();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OperationalActivity, p1._0024eke(), p3: false, string.IsNullOrEmpty(channelID) ? null : channelID))
		{
			return false;
		}
		if (!IsActivityUnLock(p1))
		{
			return false;
		}
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(p1._0024Fke().PanelParam);
		if (configDataOperationalPanelParam.PanelClose == OperationalPanelCloseType.OperationalPanelCloseType_Complete && (IsActivityCompleted(p1) || IsActivityRewarded(p1)))
		{
			return false;
		}
		if (configDataOperationalPanelParam.PanelClose == OperationalPanelCloseType.OperationalPanelCloseType_GetReward && IsActivityRewarded(p1))
		{
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(ILBOperationalActivityBase p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (p1 == null || p1._0024Fke() == null)
		{
			return false;
		}
		if (!p1._0024kke(projectUPlayerContext.GetCurrServerTime()) || p1._0024Jke(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		string channelID = Singleton<SDKProxy>.Instance.GetChannelID();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OperationalActivity, p1._0024eke(), p3: false, string.IsNullOrEmpty(channelID) ? null : channelID))
		{
			return false;
		}
		if (!IsActivityUnLock(p1))
		{
			return false;
		}
		return true;
	}

	public static bool IsActivityRunning(ILBOperationalActivityBase p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (p1 == null || p1._0024Fke() == null)
		{
			return false;
		}
		if (!p1._0024Kke(projectUPlayerContext.GetCurrServerTime()) || p1._0024jke(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		string channelID = Singleton<SDKProxy>.Instance.GetChannelID();
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_OperationalActivity, p1._0024eke(), p3: false, string.IsNullOrEmpty(channelID) ? null : channelID))
		{
			return false;
		}
		if (!IsActivityUnLock(p1))
		{
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(int p1, bool p2 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo(p1);
		if (activityInfo == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsValidOperateActivity(ILBOperationalActivityBase p1, bool p2 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (p1 == null || p1._0024Fke() == null)
		{
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ShareActivity || p1._0024fke() == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_PlayerLevelUp && p1._0024Fke().ActivityClientType == OperationalActivityType.OperationalActivityType_PlayerLevelUp)
		{
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CharacterSkinReClaim && !GameStaticVar.gamePlayer._0024BBe(p1._0024Eke(), out var _))
		{
			return false;
		}
		if (p1._0024Fke().ShowPlayerLevel > projectUPlayerContext.GamePlayer._0024wjD())
		{
			return false;
		}
		if (IsPastActivity(p1._0024eke()))
		{
			return false;
		}
		return IsValidActivity(p1, p2);
	}

	public static ILBOperationalActivityBase GetActivityInfo(OperationalActivityType p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024zZD(p1);
	}

	public static ILBOperationalActivityBase GetActivityInfo(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024XZD(p1);
	}

	public static ILBOperationalActivityBase GetActivityInfo(ulong p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024xZD(p1);
	}

	public static int GetMissionIndex(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 == null || p2 == null)
		{
			return -1;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		int result = -1;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			if (operationalActivityParms.get_Item(i) == p2)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static int GetMissionProgress(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = p1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(p1, p2);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return 0;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024Cke();
		if (missionIndex >= list.Count)
		{
			return 0;
		}
		return list.get_Item(missionIndex).Progress;
	}

	public static List<BagItem> GetRewardItems(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		int missionIndex = GetMissionIndex(p1, p2);
		if (missionIndex >= 0 && missionIndex < p1._0024Fke().Reward.Count)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1._0024Fke().Reward.get_Item(missionIndex), out var p3);
			return p3;
		}
		return null;
	}

	public static OperationalActivityMissionStatus GetMissionStatus(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = p1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(p1, p2);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return OperationalActivityMissionStatus.Completed;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024Cke();
		if (missionIndex >= list.Count)
		{
			return OperationalActivityMissionStatus.Completed;
		}
		return list.get_Item(missionIndex).Status;
	}

	public static bool CanMissionGetReward(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = p1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(p1, p2);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return false;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024Cke();
		if (missionIndex >= list.Count)
		{
			return false;
		}
		return list.get_Item(missionIndex).Status == OperationalActivityMissionStatus.Completed;
	}

	public static EmbedMissionInfoForClient GetMissionInfoForClient(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = p1 as ILBMissionOperationalActivityBase;
		int missionIndex = GetMissionIndex(p1, p2);
		if (missionIndex < 0 || iLBMissionOperationalActivityBase == null)
		{
			return null;
		}
		List<EmbedMissionInfoForClient> list = iLBMissionOperationalActivityBase._0024Cke();
		if (missionIndex >= list.Count)
		{
			return null;
		}
		return list.get_Item(missionIndex);
	}

	public static bool CanMissionRewardSelect(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
		if (configDataOperationalActivityInfo == null)
		{
			return false;
		}
		int missionIndex = GetMissionIndex(p1, p2);
		if (configDataOperationalActivityInfo.IsRechargeRebatesMultiRewardMode(missionIndex))
		{
			return true;
		}
		return false;
	}

	public static bool IsActivityCompleted(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return true;
		}
		if (GetActivityClientLogicType(p1) == OperationalActivityType.OperationalActivityType_RechargeBenefit)
		{
			return true;
		}
		if (!(p1 is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase))
		{
			return true;
		}
		foreach (EmbedMissionInfoForClient item in iLBMissionOperationalActivityBase._0024Cke())
		{
			if (item.Status == OperationalActivityMissionStatus.UnCompleted)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsActivityRewarded(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return true;
		}
		switch (GetActivityClientLogicType(p1))
		{
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			if (!(p1 is LBRechargeBenefitOperationalActivityBase lBRechargeBenefitOperationalActivityBase) || lBRechargeBenefitOperationalActivityBase._0024mec() == null)
			{
				return true;
			}
			if (lBRechargeBenefitOperationalActivityBase._0024mec() is RechargeBenefitOperationActivityInfo { LinkInfo: not null } rechargeBenefitOperationActivityInfo)
			{
				return !rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet;
			}
			return true;
		case OperationalActivityType.OperationalActivityType_WeekFund:
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			FundInfo fundInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024fVD() : null);
			if (fundInfo == null)
			{
				return true;
			}
			if (!fundInfo.IsActive && projectUPlayerContext.GetCurrServerTime() >= p1._0024hke())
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
			if (p1._0024Fke().OperationalActivityParms.Count > 1)
			{
				num = p1._0024Fke().OperationalActivityParms.get_Item(1).P1;
			}
			if (num <= 0)
			{
				return false;
			}
			return IsGiftStoreItemSellOut(num);
		}
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
			return (p1 as ILBJinDanZengLiOperationalActivityBase)._0024Rke();
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			if (p1 is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
			{
				return iLBAccumulateSelectCardOperationalActivityBase._0024QJe();
			}
			return true;
		default:
			if (!(p1 is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase))
			{
				return true;
			}
			foreach (EmbedMissionInfoForClient item2 in iLBMissionOperationalActivityBase._0024Cke())
			{
				if (item2.Status != OperationalActivityMissionStatus.GetReward)
				{
					return false;
				}
			}
			return true;
		}
	}

	public static bool IsActivityCanOperate(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm in p1._0024Fke().OperationalActivityParms)
		{
			if (IsMissionUnLock(p1, operationalActivityParm) && GetMissionStatus(p1, operationalActivityParm) == OperationalActivityMissionStatus.UnCompleted)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsActivityCanGetReward(ILBOperationalActivityBase p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RechargeBenefit)
		{
			if (!(p1 is LBRechargeBenefitOperationalActivityBase lBRechargeBenefitOperationalActivityBase) || lBRechargeBenefitOperationalActivityBase._0024mec() == null)
			{
				return false;
			}
			if (lBRechargeBenefitOperationalActivityBase._0024mec() is RechargeBenefitOperationActivityInfo { LinkInfo: not null } rechargeBenefitOperationActivityInfo)
			{
				return rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet;
			}
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_DiceTable)
		{
			return RotaryTableUtils.IsCycleRewardCanGet();
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_WeekFund)
		{
			FundInfo fundInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024fVD() : null);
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
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_GuildConvene)
		{
			return GuildCallUIController.HasRewardToGet(p1);
		}
		if (p1._0024Fke().ActivityClientType == OperationalActivityType.OperationalActivityType_LimitTimeDiscount)
		{
			if (!projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke()))
			{
				projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke());
				return true;
			}
			List<int> p2 = null;
			projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke(), out p2);
			foreach (ActivityParam operationalActivityParm in p1._0024Fke().OperationalActivityParms)
			{
				if (projectUPlayerContext.GamePlayer._0024Nae(operationalActivityParm.P1, out var _) && (p2 == null || !p2.Contains(operationalActivityParm.P1)))
				{
					return true;
				}
			}
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RechargeSign)
		{
			LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase = p1 as LBRechargeSignOperationalActivityBase;
			foreach (ActivityParam operationalActivityParm2 in lBRechargeSignOperationalActivityBase._0024Fke().OperationalActivityParms)
			{
				ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm2.P1);
				if (configDataGiftStoreItemInfo == null || !lBRechargeSignOperationalActivityBase._0024Tke(configDataGiftStoreItemInfo.GiftParams1))
				{
					continue;
				}
				for (int i = 1; i < 10; i++)
				{
					if (lBRechargeSignOperationalActivityBase._0024Uke(configDataGiftStoreItemInfo.GiftParams1, i) && !lBRechargeSignOperationalActivityBase._0024wke(configDataGiftStoreItemInfo.GiftParams1, i))
					{
						return true;
					}
				}
			}
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_LinearGift)
		{
			LBLinearGiftOperationalActivityBase obj = p1 as LBLinearGiftOperationalActivityBase;
			int p4 = 0;
			foreach (LinearGiftItem item2 in obj._0024ske())
			{
				if (item2.IsFree && item2.IsUnlocked && !item2.HasBought && projectUPlayerContext.GamePlayer._0024Nae(item2.GiftId, out p4))
				{
					return true;
				}
			}
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi)
		{
			foreach (KeyValuePair<int, ConfigDataJinDanZengLiInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo())
			{
				ConfigDataJinDanZengLiInfo value = item3.Value;
				if (value.RelatedActivityId == p1._0024eke())
				{
					ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024oyD(value.MissionId);
					if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
					{
						return true;
					}
				}
			}
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase = p1 as ILBAccumulateSelectCardOperationalActivityBase;
			foreach (AccumulateSelectCardPhaseInfo item4 in iLBAccumulateSelectCardOperationalActivityBase._0024RJe())
			{
				if (iLBAccumulateSelectCardOperationalActivityBase._0024rJe(item4.PhaseId, AccumulateSelectCardReceiveRewardType.PhaseReward, out var p5))
				{
					return true;
				}
				foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in item4.MilestoneInfos)
				{
					if (iLBAccumulateSelectCardOperationalActivityBase._0024rJe(milestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneReward, out p5))
					{
						return true;
					}
					if (iLBAccumulateSelectCardOperationalActivityBase._0024rJe(milestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneNodeReward, out p5))
					{
						return true;
					}
				}
			}
			return false;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchOPATShow)
		{
			return JianghuPracticeUtil.UpdateSMatchActivityRedPoint(() =>
			{
				OperateActivityUITask.UpdateRedPoint();
			}, p2: true, p3: false);
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin && p1._0024Fke().ActivityClientType == OperationalActivityType.OperationalActivityType_AccumulateDaysLoginV2)
		{
			return OPATPanelSevenDayUIController_V2.HasRedPoint(p1);
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			return WishJewelryUIUtil.CanClaimGiftItems(p1._0024eke());
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_GDTribulationChallenge)
		{
			GDTribulationMainUtil.UpdateGDTribulationChallengeRedPoint();
			string p6 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_JiYiChallenge_Reward, GDTribulationMainUtil.GetCurEntryId());
			return Singleton<RedPointSystem>.Instance._0024xPb(p6) > 0;
		}
		if (!(p1 is ILBMissionOperationalActivityBase))
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm3 in p1._0024Fke().OperationalActivityParms)
		{
			if (GetMissionStatus(p1, operationalActivityParm3) == OperationalActivityMissionStatus.Completed)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsActivityDailyRedMark(ILBOperationalActivityBase p1, bool p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		return !p2;
	}

	public static bool IsActivityWeekRedMark(ILBOperationalActivityBase p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(p1._0024Fke().PanelParam);
		if (configDataOperationalPanelParam != null && configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Week)
		{
			bool flag = projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke(), out var p2);
			DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
			if (flag && p2 != null && p2.Count >= 4)
			{
				DateTime dateTime = new DateTime(p2.get_Item(0), p2.get_Item(1), p2.get_Item(2), p2.get_Item(3), 0, 0);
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

	public static bool IsActivityUnLock(ILBOperationalActivityBase p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || p1 == null)
		{
			return false;
		}
		ConditionInfo conditionInfo = new ConditionInfo();
		int p2;
		switch (GetActivityClientLogicType(p1))
		{
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
			if (p1._0024Fke() == null || p1._0024Fke().OperationalActivityParms == null || p1._0024Fke().OperationalActivityParms.Count < 1)
			{
				return true;
			}
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = p1._0024Fke().OperationalActivityParms.get_Item(0).P2;
			return ConditionDescribe.IsConditionMatch(conditionInfo, out p2);
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		{
			if (p1._0024Fke() == null || p1._0024Fke().OperationalActivityParms == null || p1._0024Fke().OperationalActivityParms.Count < 1)
			{
				return true;
			}
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = p1._0024Fke().OperationalActivityParms.get_Item(0).P2;
			ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_FirstRechargeGift);
			if (ConditionDescribe.IsConditionMatch(conditionInfo, out p2))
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
			ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(p1._0024Fke().ID);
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

	public static bool IsMissionUnLock(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 == null || p2 == null)
		{
			return true;
		}
		ConditionInfo conditionInfo = new ConditionInfo();
		int p3;
		switch (p1._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = p2.P1;
			return ConditionDescribe.IsConditionMatch(conditionInfo, out p3);
		case OperationalActivityType.OperationalActivityType_Survey:
			conditionInfo.CondType = ConditionType.ConditionType_PlayerLevel;
			conditionInfo.P1 = p2.P2;
			return ConditionDescribe.IsConditionMatch(conditionInfo, out p3);
		default:
			return true;
		}
	}

	public static string GetMissionUIState(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		return p1._0024fke() switch
		{
			OperationalActivityType.OperationalActivityType_PlayerLevelUp => "Blue", 
			OperationalActivityType.OperationalActivityType_RechargeRebates => "Red", 
			_ => string.Empty, 
		};
	}

	public static bool IsAlipayActivity(ILBOperationalActivityBase p1)
	{
		if (p1 == null || p1._0024fke() != OperationalActivityType.OperationalActivityType_WindowJump)
		{
			return false;
		}
		if (p1._0024Fke().OperationalActivityParms.Count < 1)
		{
			return false;
		}
		if (p1._0024Fke().OperationalActivityParms.get_Item(0).P1 != 33)
		{
			return false;
		}
		return true;
	}

	public static bool IsGiftStoreItemSellOut(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataGiftStoreItemInfo == null)
		{
			return true;
		}
		GiftStoreItem p2 = projectUPlayerContext.GamePlayer._0024nae(p1);
		ConfigDataGiftStoreItemInfo p3 = null;
		GiftStoreItem p4 = null;
		return StoreGiftWareItem.IsGiftItemSellOut(p2, configDataGiftStoreItemInfo, ref p3, ref p4);
	}

	public static bool isRightPlatform(int p1)
	{
		if (p1 == 0)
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
		return (p1 & num) != 0;
	}

	public static bool IsPastActivity(int p1)
	{
		return GetActivityInfo(p1)?._0024Fke().IsResident ?? false;
	}

	public static bool IsPastActivityUnlocked(int p1)
	{
		if (!IsPastActivity(p1))
		{
			return false;
		}
		return GetActivityInfo(p1)._0024Mke();
	}

	public static bool IsPastActivityGameFuncOpen(int p1, bool p2 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo(p1);
		GameFunctionType gameFuncType = UnchartedUIUtility.AdaptGameFunctionType(activityInfo._0024fke());
		if (gameFuncType == GameFunctionType.GameFunctionType_None)
		{
			return true;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(gameFuncType, out var p3))
		{
			if (p2)
			{
				if (p3 == 2006)
				{
					foreach (ConditionInfo item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo().FirstOrDefault((KeyValuePair<int, ConfigDataGameFunctionOpenInfo> keyValuePair) => keyValuePair.Value.GameFunctionType == gameFuncType).Value.OpenCondition)
					{
						if (item.CondType == ConditionType.ConditionType_PlayerLevel)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalItem), item.P1));
							break;
						}
					}
				}
				else
				{
					TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
				}
			}
			return false;
		}
		return true;
	}

	public static List<int> GetPastActivityUnlockItemIdList()
	{
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024vZD())
		{
			if (!item._0024Fke().IsResident)
			{
				continue;
			}
			foreach (ItemInfo item2 in item._0024Fke().ResidentUnlockItem)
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
		foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024vZD())
		{
			if (item._0024Fke().IsResident)
			{
				list.Add(item._0024eke());
			}
		}
		return list;
	}

	public static OperationalActivityType GetActivityServerType(ILBOperationalActivityBase p1)
	{
		return p1?._0024fke() ?? OperationalActivityType.OperationalActivityType_None;
	}

	public static OperationalActivityType GetActivityClientLogicType(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return OperationalActivityType.OperationalActivityType_None;
		}
		OperationalActivityType operationalActivityType = p1._0024fke();
		if (operationalActivityType == OperationalActivityType.OperationalActivityType_WindowJump)
		{
			if (p1._0024Fke().ActivityClientType != OperationalActivityType.OperationalActivityType_WindowJump)
			{
				return p1._0024Fke().ActivityClientType;
			}
			if (p1._0024Fke().OperationalActivityParms.Count > 0 && Enum.IsDefined(typeof(OperationalActivityType), p1._0024Fke().OperationalActivityParms.get_Item(0).P1))
			{
				return (OperationalActivityType)p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
			}
		}
		return operationalActivityType;
	}

	public static OperationalActivityType GetActivityClientControllerType(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return OperationalActivityType.OperationalActivityType_None;
		}
		OperationalActivityType activityClientType = p1._0024Fke().ActivityClientType;
		if (activityClientType == OperationalActivityType.OperationalActivityType_WindowJump && p1._0024Fke().OperationalActivityParms.Count > 0 && Enum.IsDefined(typeof(OperationalActivityType), p1._0024Fke().OperationalActivityParms.get_Item(0).P1))
		{
			return (OperationalActivityType)p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
		}
		return activityClientType;
	}

	public static void JumpToSelectCard(OperationalActivityType p1, UIIntent p2, Action p3, int p4 = -1)
	{
		ILBOperationalActivityBase activityCamp = null;
		if (p4 > 0)
		{
			activityCamp = GetActivityInfo(p4);
		}
		if (activityCamp == null)
		{
			activityCamp = GetActivityInfo(p1);
		}
		if (activityCamp == null || activityCamp._0024Fke() == null || activityCamp._0024Fke().OperationalActivityParms.Count == 0)
		{
			Debug.LogError("activitycamp == null || activitycamp.GetConfig() == null || activitycamp.GetConfig().OperationalActivityParms.Count == 0");
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityCamp._0024Fke();
		int selectCardPoolId = ((IsActivityOpen(activityCamp) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
		if (p1 == OperationalActivityType.OperationalActivityType_FreeTenSelect && selectCardPoolId > 0 && !GameStaticVar.gamePlayer._0024ByD(selectCardPoolId))
		{
			int num = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(selectCardPoolId)?.CustomActivePool.FirstOrDefault(GameStaticVar.gamePlayer._0024ByD) ?? 0;
			if (num > 0)
			{
				selectCardPoolId = num;
			}
		}
		Action jumpAction = () =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				SelectCardUITask.StartTask(p2, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
					if (p3 != null)
					{
						p3();
					}
				}, selectCardPoolId);
			});
		};
		Queue<int> unlockPoolIds = new Queue<int>(from num2 in configDataOperationalActivityInfo.OperationalActivityParms.Select((ActivityParam activityParam) => activityParam.P2).Distinct()
			where IsActivityOpen(activityCamp) && num2 > 0 && GameStaticVar.gamePlayer._0024fyD(num2, out var _)
			select num2);
		if (unlockPoolIds.Count > 0)
		{
			ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(activityCamp._0024eke());
			MessageBox.Show((configDataOperationalActivityExtension != null) ? ((StringTableId)Enum.Parse(typeof(StringTableId), configDataOperationalActivityExtension.StrParam1)) : StringTableId.StringTableId_ManualUnlockCardPoolTip, () =>
			{
				UnlockActivityCardPools(unlockPoolIds, () =>
				{
					if (GameStaticVar.gamePlayer._0024byD(selectCardPoolId) <= GameStaticVar.playerContext.GetCurrServerTime())
					{
						selectCardPoolId = 0;
					}
					jumpAction();
				});
			}, null);
		}
		else
		{
			jumpAction();
		}
	}

	private static void UnlockActivityCardPools(Queue<int> p1, Action p2)
	{
		if (p1.Count == 0)
		{
			p2();
			return;
		}
		ActivityCampNetTask activityCampNetTask = new ActivityCampNetTask(p1.Dequeue());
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
				UnlockActivityCardPools(p1, p2);
			}
		};
		activityCampNetTask.Start();
	}

	public static void SetSelectCardButtonState(int p1, CommonUIStateController p2)
	{
		if (p2 == null)
		{
			return;
		}
		p2.SetActiveSafely(p2: true);
		p2.SetToUIStateExtra("Name2");
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0)
		{
			int p3 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p3);
			int p4;
			if (configDataCardPoolInfo == null)
			{
				Debug.LogError("cardPoolConf == null: " + p3);
			}
			else if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024fyD(p3, out p4))
			{
				p2.SetToUIStateExtra("Name1");
			}
			else if (GameStaticVar.gamePlayer._0024byD(p3) <= GameStaticVar.playerContext.GetCurrServerTime())
			{
				p2.SetActiveSafely(p2: false);
			}
		}
	}

	public static bool OpenPaidActivity(int p1, UIIntent p2, Action<bool> p3 = null, Action p4 = null, ulong p5 = 0uL)
	{
		UnityEngine.Debug.LogFormat("OpenPaidActivity activityId={0}", p1);
		ILBOperationalActivityBase iLBOperationalActivityBase = ((p5 == 0L) ? GetActivityInfo(p1) : GameStaticVar.gamePlayer._0024xZD(p5));
		if (p1 <= 0 || iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024eke() != p1 || !IsActivityOpen(iLBOperationalActivityBase) || iLBOperationalActivityBase._0024Fke().ShowPlayerLevel > GameStaticVar.gamePlayer._0024wjD() || !iLBOperationalActivityBase._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			return false;
		}
		switch (iLBOperationalActivityBase._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			if (iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Count == 0)
			{
				UnityEngine.Debug.LogErrorFormat("OpenPaidActivity missing turntable params: {0}", p1);
				return false;
			}
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			if (!WishJewelryUIUtil.IsFuncOpen(p1: true, p1))
			{
				return false;
			}
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EnchantmentScrollSelect))
			{
				return false;
			}
			break;
		default:
			UnityEngine.Debug.LogErrorFormat("OpenPaidActivity unsupported activity: {0}", p1);
			return false;
		}
		p3?.Invoke(iLBOperationalActivityBase._0024fke() == OperationalActivityType.OperationalActivityType_FateTurntableActivity);
		switch (iLBOperationalActivityBase._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			TurnTableUtil.OpenTurnTablePanel(iLBOperationalActivityBase, p2);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			if (WishJewelryUITask.StartUITask(p2, p1) == null)
			{
				if (p2 != null)
				{
					UIManager.Instance.StartUITask(p2);
				}
				return false;
			}
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			if (EnScrollDrawUITask.StartTask(p2, p1) == null)
			{
				if (p2 != null)
				{
					UIManager.Instance.StartUITask(p2);
				}
				return false;
			}
			break;
		}
		SetRedPoint(iLBOperationalActivityBase);
		UpdateRedPoint();
		p4?.Invoke();
		return true;
	}

	public static bool OperateActivityJump(ILBOperationalActivityBase p1, ActivityParam p2, UIIntent p3, Action p4 = null)
	{
		bool result = true;
		switch (p1._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			TurnTableUtil.OpenTurnTablePanel(p1, p3);
			break;
		case OperationalActivityType.OperationalActivityType_SelectCard:
		{
			int p6 = p2?.P1 ?? 0;
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam(p6);
			windowJumpIntent.m_prevIntent = p3;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_Raffle, windowJumpIntent, p3: true);
			break;
		}
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_LibaiStory:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
			JumpToUnrealSea(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
			JumpToStrangeMaze(p1, p4);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze2:
			JumpToStrangeMaze2(p1, p4);
			break;
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_MoziYunNiHeJi:
			JumpToMozi(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_OldRegion:
			JumpToChasm(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
			JumpToBuddha(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_DiceTable:
			JumpToDiceTable(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_WindowJump:
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
		case OperationalActivityType.OperationalActivityType_FengShen:
		case OperationalActivityType.OperationalActivityType_SimulationGame:
			GeneralJump(p1, p2, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_MajorBattleField:
			MajorBattleFieldEntryUITask.StartUITask(p3, p1._0024eke(), p4);
			break;
		case OperationalActivityType.OperationalActivityType_XianJian:
			JumpToXianJian(p1, p4);
			break;
		case OperationalActivityType.OperationalActivityType_BattlePass:
			JumpToBattlePass(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			JumpToXuanYuanSword(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_QianNv:
			JumpToQianNv(null);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			CampCharacterActivityEntry.EnterActivity(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			JumpToEnScrollDraw(p1._0024eke(), p3);
			break;
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
			result = JumpToBaoQingTian(p3);
			break;
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
			JumpToNewBossChanllenge(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_CliqueChallenge:
			JumpToJianghu(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_GreenSnake:
			JumpToGreenSnake(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
			JumpToPinBallMachine(p1._0024Fke().OperationalActivityParms.get_Item(0).P1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			JumpToYiJianLu(p3);
			break;
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
			JumpToTianDiZhanJi(p3);
			break;
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			JumpToQuShuiLiuShang(p3);
			break;
		case OperationalActivityType.OperationalActivityType_DunHuang:
			JumpToDunHuang(p3);
			break;
		case OperationalActivityType.OperationalActivityType_TearLessGate:
			JumpToFlopGame(p3, p1);
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			JumpToYunShanActivity(p1, p3);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenMain:
			JumpToSouShen(p1, p3);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			JumpToXiYou(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouRogue:
			JumpToXiYouRogue(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_RiftReview:
			JumpToRiftReview(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_JiuruCompanion:
			JumpToJiuRuCompanion(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_NanKeYiMeng:
			JumpToNankeDreamMain(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_EightDiagram:
			JumpToEightDiagram(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_AbyssReappear:
			JumpToWangZhiYuan(p1._0024eke(), p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_FengShenStory:
			JumpToFengShenStoryMain(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_CloudGallery:
			JumpToCloudGallery(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_Crossword:
			JumpToCrossword(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SoulAbyssNewHardShow:
			JumpToSoulAbyssNewHard(p1._0024eke(), p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SuHunShow:
			JumpToSuHun(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
			JumpToOperateActivityUITask(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			JumpToWishJewelry(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_GDTribulation:
			JumpToGDTribulation(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_RelicBattle:
			JumpToRelicBattle(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_CTriditionalStyle:
			JumpToCTriditionalStyle(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_CollectionPanelShow:
			JumpToCollectPanelShow(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
			JumpToRiftChallenge(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_BotGame:
			JumpToBotGame(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_WuDaoCup:
			JumpToWuDaoCup(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_JiuRuPro:
			JumpToJiuRuPro(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_CelebrityStory:
			JumpToCelebrityStory(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_BotGameAssistance:
			JumpToBotGameAssist(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
			JumpToUnrealSea(p1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SixXuanXu:
		{
			int p5 = p2?.P1 ?? 0;
			SixXuanXuMainUITask.StartUITask(p3, p5, (bool flag) =>
			{
				if (flag)
				{
					p4?.Invoke();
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

	public static bool JumpToUnrealSea(ILBOperationalActivityBase p1, UIIntent p2, Action p3)
	{
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_UnrealSea, out p4))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_UnrealSea);
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID != p1._0024eke())
			{
				continue;
			}
			bool flag = true;
			if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_Default)
			{
				flag = false;
				UnRealSeaManualUITask.StartUITask(p1._0024eke(), 0, p2, null, (bool flag2) =>
				{
					if (flag2)
					{
						p3?.Invoke();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_Simple)
			{
				UnRealSeaManualUITask_V2.StartUITask(p1._0024eke(), p2);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ThreeCostPreHeat)
			{
				UnRealSeaManualUITask_3CPreHeat.StartUITask(p1._0024eke(), p2);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ActivityCamp)
			{
				flag = CommonUITask.Instance.EnterActivityCamp(p1._0024eke());
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ZhongQiu)
			{
				MidAutumnActivityUtils.EnterMidAutomn(MidAutumnActivityVersion.OB33, p1._0024eke(), p2);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_OB39)
			{
				GaoHuangJunMainUITask.StartUITask(p2, p1._0024eke());
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_DianCang)
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					ULRCollectActivityUITask.StartUITaskByActivityId(p1._0024eke(), p2, () =>
					{
						UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectActivityUITask));
					});
				}, FadeStyle.Black, 0f);
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_ShenMo)
			{
				UnrealSeaShenMoUITask.StartUITaskByActivityId(p2, p1._0024eke());
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_LiBai)
			{
				flag = false;
				UnRealSeaLiBaiUITask.StartUITask(p2, p1._0024eke(), () =>
				{
					if (p3 != null)
					{
						p3();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_BLZC)
			{
				flag = false;
				UnRealSea3DBLZCMainUITask.StartUITask(p2, p1._0024eke(), () =>
				{
					if (p3 != null)
					{
						p3();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_SanGuoXHCM)
			{
				flag = false;
				UnRealSeaSanGuoXHCMUITask.StartUITask(p2, p1._0024eke(), () =>
				{
					if (p3 != null)
					{
						p3();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
			{
				flag = false;
				TaiWuUnrealSeaUITask.StartUITask(p2, p1._0024eke(), () =>
				{
					if (p3 != null)
					{
						p3();
					}
				});
			}
			else if (item.Value.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
			{
				CTriditionalStyleStoryUITask.StartUITaskByActivityId(p2, p1._0024eke());
			}
			else
			{
				CommonUITask.Instance.EnterMLScene(p1._0024eke(), p2);
			}
			if (flag && p3 != null)
			{
				p3();
			}
			break;
		}
		return true;
	}

	public static void JumpToStrangeMaze(ILBOperationalActivityBase p1, Action p2)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear))
		{
			CommonUITask.Instance.EnterMazeMap();
			p2?.Invoke();
		}
	}

	public static void JumpToStrangeMaze2(ILBOperationalActivityBase p1, Action p2)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_StrangeMaze2, out p3))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_StrangeMaze2);
			return;
		}
		CommonUITask.Instance.EnterStrangeMaze2();
		p2?.Invoke();
	}

	public static void JumpToMozi(ILBOperationalActivityBase p1, UIIntent p2, Action p3)
	{
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_Mozi, out p4))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Mozi);
		}
		else if (MoziRoadUtils.IsActivityOpen(p1._0024eke()))
		{
			MoziRoadUITask.EnterMoziRoad(p2, p3, MoziRoadUITask.StartUIType.Default, p1._0024eke());
		}
	}

	public static void JumpToChasm(ILBOperationalActivityBase p1, UIIntent p2, Action p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int p4 = 0;
		if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Chasm, out p4))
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
				ChasmUITask.StartTask(p2);
				if (p3 != null)
				{
					p3();
				}
			});
		}
	}

	public static void JumpToBuddha(ILBOperationalActivityBase p1, UIIntent p2, Action p3)
	{
		if (!BuddhaUIUtil.CanOpen())
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			BuddhaUITask.StartTaskFromActivity(p1._0024eke(), p2, null, (bool flag) =>
			{
				if (flag)
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					p3?.Invoke();
				}
			});
		});
	}

	public static void JumpToDiceTable(UIIntent p1, Action p2)
	{
		if (!RotaryTableUtils.CanEnterDice(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			RotaryTableUtils.StartUITask(p1);
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToXianJian(ILBOperationalActivityBase p1, Action p2)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XianJian))
		{
			CommonUITask.Instance.FirstEnterXianJianCamp();
			p2?.Invoke();
		}
	}

	public static void JumpToBattlePass(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (BattlePassUtil.IsBattlePassOpen())
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				BattlePassUITask.StartUITask(p2);
				if (p3 != null)
				{
					p3();
				}
			});
			return;
		}
		int p4 = 0;
		GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_BattlePass, out p4);
		if (p4 != 2006)
		{
			return;
		}
		foreach (ConditionInfo item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo().FirstOrDefault((KeyValuePair<int, ConfigDataGameFunctionOpenInfo> keyValuePair) => keyValuePair.Value.GameFunctionType == GameFunctionType.GameFunctionType_BattlePass).Value.OpenCondition)
		{
			if (item.CondType == ConditionType.ConditionType_PlayerLevel)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalItem), item.P1));
				break;
			}
		}
	}

	public static void JumpToXuanYuanSword(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			XuanYuanSwordMainUITask.StartUITask(p2, p2: true);
			if (p3 != null)
			{
				p3();
			}
		});
	}

	public static void JumpToQianNv(Action p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_QianNv))
		{
			ILBOperationalActivityBase activityInfo = GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
			if (activityInfo != null && CommonUITask.Instance.EnterActivityCamp(activityInfo._0024eke()))
			{
				p1?.Invoke();
			}
		}
	}

	public static void JumpToEnScrollDraw(int p1, UIIntent p2)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EnchantmentScrollSelect))
		{
			EnScrollDrawUITask.StartTask(p2, p1);
		}
	}

	public static bool JumpToBaoQingTian(UIIntent p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BaoQingTian))
		{
			return false;
		}
		CommonUITask.Instance.EnterBaoQT(p1);
		return true;
	}

	public static void JumpToNewBossChanllenge(UIIntent p1, Action p2)
	{
		if (!NewBossChallengeUtils.IsNewBossChallengeOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			NewBossChallengeUITask.StartTask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(NewBossChallengeUITask));
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void JumpToJianghu(UIIntent p1, Action p2 = null)
	{
		if (!JianghuPracticeUtil.IsFuncOpen(p1: true))
		{
			return;
		}
		JianghuPracticeMainUITask.StartUITask(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeMainUITask));
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToJianghuShouji(UIIntent p1, Action p2 = null)
	{
		if (!JianghuPracticeUtil.IsFuncOpen() || (!JianghuPracticeUtil.IsSweepTypeShow(2) && !JianghuPracticeUtil.IsSweepTypeShow(3)))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JiangHuLimitCollectLockTip);
			return;
		}
		JianghuPracticeMainUITask.StartUITask(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(JianghuPracticeMainUITask));
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(JianghuPracticeMainUITask.TaskName);
			JianghuPracticeUtil.EnterSweepTask(2, uITaskBase.CurrentIntent);
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToGreenSnake(UIIntent p1, Action p2 = null)
	{
		if (GreenSnakeUtils.IsActivityEnd(p1: true))
		{
			return;
		}
		GreenSnakeEntryUITask.StartTask(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(GreenSnakeEntryUITask));
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToXiYou(UIIntent p1, Action p2 = null)
	{
		if (XiYouUtils.IsActivityEnd(p1: true))
		{
			return;
		}
		XiYouUtils.EnterXiYouEntry(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(XiYouEntryUITask));
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToRiftReview(UIIntent p1, Action p2 = null)
	{
		if (!RiftReviewUtils.IsActivityOpen(p1: true))
		{
			return;
		}
		RiftReviewUITask.StartUITask(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(RiftReviewUITask));
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToEightDiagram(UIIntent p1, Action p2 = null)
	{
		if (!EightDiagramUtils.IsActivityOpen(p1: true))
		{
			return;
		}
		EightDiagramUITask.StartUITask(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(EightDiagramUITask));
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToXiYouRogue(UIIntent p1, Action p2 = null)
	{
		if (!XiYouRogueEnterUITask.IsRogueOpen())
		{
			return;
		}
		if (!XiYouRogueUIUtil.IsVeteran())
		{
			XiYouBeginnerTipUITask.StartUITask(p1, p2);
			return;
		}
		XiYouRogueEnterUITask.StartRogue(p1, (bool flag) =>
		{
			if (flag && p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToPinBallMachine(int p1, UIIntent p2, Action p3)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PinBallMachine))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (CatBlindBoxUITask.StartUITask(p1, p2) != null && p3 != null)
			{
				p3();
			}
		});
	}

	public static void JumpToYiJianLu(UIIntent p1, Action p2 = null)
	{
		if (!YiJianLuHelper.CheckOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (YiJianLuMainUITask.StartTask(p1) != null && p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToTianDiZhanJi(UIIntent p1, Action p2 = null)
	{
		if (!TianDiZhanJiUtils.IsFuncOpen() || !TianDiZhanJiUtils.IsActivityOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (TianDiZhanJiUITask.StartTask(p1) != null && p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToQuShuiLiuShang(UIIntent p1, Action p2 = null)
	{
		if (!QuShuiLiuShangUIHelper.CheckOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			QuShuiLiuShangUITask.StartUITask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(QuShuiLiuShangUITask));
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void JumpToDunHuang(UIIntent p1, Action p2 = null)
	{
		if (!DunHuangHelper.IsActivityOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			DunHuangMainUITask.StartUITask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(DunHuangMainUITask));
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void JumpToFabaoChallenge(UIIntent p1, ILBOperationalActivityBase p2, Action p3 = null)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return;
		}
		int difficult = FaBaoChallengeUtil.GetDifficult();
		FaBaoChallengeUITask.StartUITask(p1, difficult, 0, (bool flag) =>
		{
			if (flag && p3 != null)
			{
				p3();
			}
		});
	}

	public static void JumpToFengShenGame(UIIntent p1, ILBOperationalActivityBase p2, Action p3 = null)
	{
		FengShenGameMainUITask.StartUITask(p1, (bool flag) =>
		{
			if (flag && p3 != null)
			{
				p3();
			}
		});
	}

	public static void JumpToFlopGame(UIIntent p1, ILBOperationalActivityBase p2, Action p3 = null)
	{
		if (!FlopGameUtils.CheckFlopOpen(p1: true))
		{
			return;
		}
		ActivityParam confId = p2._0024Fke().OperationalActivityParms.get_Item(0);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FlopGameEntryUITask.StartUITask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameEntryUITask));
				if (p3 != null)
				{
					p3();
				}
			}, confId.P2);
		});
	}

	public static void JumpToYunShanActivity(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (!YunShanBigMapUIUtil.IsYunShanOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			YunShanBigMapUIUtil.EnterYunShanActivity(p2);
			if (p3 != null)
			{
				p3();
			}
		});
	}

	public static void JumpToSouShen(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (!SouShenUIUtility.IsSouShenOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			SouShenUIUtility.EnterSouShenMap(p2, () =>
			{
				if (p3 != null)
				{
					p3();
				}
			});
		});
	}

	public static void JumpToAbyssChallenge(UIIntent p1, Action p2 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_AbysslChallenge))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (SoulAbyssUITask.StartTask(p1) != null && p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToJiuRuCompanion(UIIntent p1, Action p2 = null)
	{
		if (!JiuRuCompanionUtils.IsOpen(p1: true))
		{
			return;
		}
		JiuRuCompanionUITask.StartUITask(p1, 0, 0, (bool flag) =>
		{
			if (flag)
			{
				p2?.Invoke();
			}
		});
	}

	public static void JumpToOldRegion(UIIntent p1, Action p2 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegion))
		{
			return;
		}
		int p3 = 0;
		if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_OldRegionBattle, out p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		if (!projectUPlayerContext.GamePlayer._0024Qzd().HasValue)
		{
			using Dictionary<int, ConfigDataOldRegionInfo>.Enumerator enumerator = ConfigDataLoader.Instance.GetAllConfigDataOldRegionInfo().GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, ConfigDataOldRegionInfo> current = enumerator.Current;
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime);
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
				TipWindowUITask.ShowTipWindow(string.Format(format, current.Value.BeginDateTime.ToString(text), current.Value.EndDateTime.ToString(text)));
				return;
			}
		}
		OldRegionUITask.StartUITask(p1);
		p2?.Invoke();
	}

	public static void JumpToPeakArena(UIIntent p1, Action p2 = null)
	{
		if (!PeakArenaUtils.IsFuncOpen())
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			PeakArenaUITask.StartUITask(p1);
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToExchangeStore(UIIntent p1, ConfigDataOperationalActivityInfo p2, Action p3 = null)
	{
		if (p2 == null || p2.OperationalActivityParms.Count == 0)
		{
			Debug.LogError("活动商店id为空！JumpToExchangeStore");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (ActivityStoreExchangeUITask.StartTask(p2.OperationalActivityParms.get_Item(0).P1, p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			}) != null && p3 != null)
			{
				p3();
			}
		});
	}

	public static void JumpToSoulMerge(UIIntent p1, Action p2 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulMerge) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulRemakeFunc))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			SoulMergeUITask.StartTask(p1);
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToSuHun(UIIntent p1, Action p2 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			SoulMergeUITask.StartTask(p1, SoulMergeUITask.SoulMergeUIType.Su);
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToUnchart(int p1, UIIntent p2, Action p3 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpiritLight))
		{
			return;
		}
		SecretsTopType p4 = SecretsTopType.SecretsTopType_Unknow;
		if (Enum.IsDefined(typeof(SecretsTopType), p1))
		{
			p4 = (SecretsTopType)p1;
		}
		UnchartedUITask.StartTask(p2, p4, () =>
		{
			if (p3 != null)
			{
				p3();
			}
			UIManager.Instance.FindUITaskWithName(typeof(UnchartedUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}

	public static void JumpToFreshLevel(UIIntent p1, Action p2 = null)
	{
		if (!FreshLevelActivityUITask.IsFreshLevelOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FreshLevelActivityUITask.StartTask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FreshLevelActivityUITask));
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void JumpToSelfBuildMain(UIIntent p1, Action p2 = null)
	{
		if (SBSectHomeUIUtil.CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect))
		{
			return;
		}
		SBSectHomeUITask.StartUITask(p1, (bool flag) =>
		{
			if (flag && p2 != null)
			{
				p2();
			}
		});
	}

	public static void JumpToNankeDreamMain(UIIntent p1, Action p2 = null)
	{
		if (!NankeDreamUtils.IsActivityOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			NankeDreamMainUITask.StartUITask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(NankeDreamMainUITask));
			}, (bool flag) =>
			{
				if (flag && p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void JumpToFengShenStoryMain(UIIntent p1, Action p2 = null)
	{
		if (!FengShenYanYiPlotUtil.IsActivityOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FengShenYanYiPlotMainUITask.StartUITask(p1, 0, p3: false, p4: false, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FengShenYanYiPlotMainUITask));
				p2?.Invoke();
			});
		});
	}

	public static void JumpToCloudGallery(UIIntent p1, Action p2 = null)
	{
		if (!CloudGalleryHelper.IsCloudGalleryOpen(p1: true) || !CloudGalleryHelper.CurrentEntryId().HasValue)
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CloudGalleryMainUITask.StartUITask(p1, (bool flag) =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CloudGalleryMainUITask));
				if (flag && p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void JumpToCrossword(UIIntent p1, Action p2 = null)
	{
		if (!CrosswordUtil.IsCrosswordOpen(p1: true))
		{
			return;
		}
		CrosswordMainUITask.StartUITask(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(CrosswordMainUITask));
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public static UITask JumpToActivityIntegrationEntry(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (p1 == null || !p1._0024Mke())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			return null;
		}
		int p4 = p1._0024Fke().OperationalActivityParms.get_Item(0).P2;
		int p5 = 0;
		if (GameStaticVar.gamePlayer._0024MBe(p1._0024eke(), out p5, ActivtyOpenLimitFlag.InOperation))
		{
			return ActivityIntegrationEntryUITask.StartUITask(p4, p2, (bool flag) =>
			{
				if (flag && p3 != null)
				{
					p3();
				}
			});
		}
		TipWindowUITask.ShowTipWindow(p5, TipWindowUITask.TipType.Normal);
		return null;
	}

	public static void JumpToWangZhiYuan(int p1, UIIntent p2, Action p3 = null)
	{
		int p4 = 0;
		if (GameStaticVar.gamePlayer._0024mBe(OperationalActivityType.OperationalActivityType_AbyssReappear, out p4, ActivtyOpenLimitFlag.InOperation))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (WangZhiYuanUITask.StartUITask(p1, p2, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(WangZhiYuanUITask));
				}) != null && p3 != null)
				{
					p3();
				}
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
		}
	}

	public static void JumpToSoulAbyssNewHard(int p1, UIIntent p2, Action p3 = null)
	{
		if (SoulAbyssNewHardUtil.IsFuncOpen(p1: true))
		{
			SoulAbyssNewHardUITask.StartUITask(p2);
			p3?.Invoke();
		}
	}

	public static void JumpToWishJewelry(UIIntent p1, Action p2 = null)
	{
		if (WishJewelryUIUtil.IsFuncOpen(p1: true))
		{
			WishJewelryUITask.StartUITask(p1);
			p2?.Invoke();
		}
	}

	public static void JumpToGDTribulation(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(GDTribulationMainUtil.GetCurEntryId(), p2: true))
		{
			return;
		}
		GDTribulationMainUtil.StartMainUITaskCheckDialog(p2, GDTribulationMainUtil.GetCurEntryId(), (bool flag) =>
		{
			if (flag)
			{
				p3?.Invoke();
			}
		});
	}

	public static void JumpToRiftChallenge(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (p1 == null || p1._0024Fke() == null)
		{
			return;
		}
		if (p1._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_RiftChallenge)
		{
			int p4 = 3201;
			foreach (KeyValuePair<int, ConfigDataAchievementActivityExtInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAchievementActivityExtInfo())
			{
				if (item.Key == p1._0024eke() && item.Value.Params.Count > 0)
				{
					p4 = item.Value.Params.get_Item(0);
					break;
				}
			}
			RiftUITask.StartTask(p2, p4, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(RiftUITask));
				if (p3 != null)
				{
					p3();
				}
			});
		}
		else
		{
			if (p1._0024Fke().ActivityType != OperationalActivityType.OperationalActivityType_RiftNewChapter)
			{
				return;
			}
			RiftUnrealSeaUITask.StartUITaskByActivityId(p1._0024eke(), p2, 0, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(RiftUnrealSeaUITask));
				if (p3 != null)
				{
					p3();
				}
			});
		}
	}

	public static void JumpToRelicBattle(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (!RelicBattleMainUtil.IsFuncOpen(p1: true))
		{
			return;
		}
		RelicBattleMainUITask.StartUITask(p2, RelicBattleMainUtil.GetCurEntryId(), (bool flag) =>
		{
			if (flag)
			{
				p3?.Invoke();
			}
		});
	}

	public static void JumpToCTriditionalStyle(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (!CTriditionalStyleUtil.IsFuncOpen(p1: true))
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024MBe(p1._0024eke(), out var p4, ActivtyOpenLimitFlag.InOperation))
		{
			TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			return;
		}
		ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(p1._0024eke());
		if (entryConfigByActivityId == null)
		{
			Debug.LogErrorFormat("OperateActivityUIUtil.JumpToCTriditionalStyle entry config not found, activityId={0}", p1._0024eke());
		}
		else
		{
			CTriditionalStyleUtil.StartUITask(p2, entryConfigByActivityId.ID);
			p3?.Invoke();
		}
	}

	public static void JumpToCollectPanelShow(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		ActivityParam valueSafely = p1._0024Fke().OperationalActivityParms.GetValueSafely(0);
		if (valueSafely != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(valueSafely.P2);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024fke() != OperationalActivityType.OperationalActivityType_CollectionPanelShow)
			{
				OperateActivityJump(iLBOperationalActivityBase, null, p2, p3);
			}
		}
	}

	public static void JumpToBotGame(UIIntent p1, Action p2 = null)
	{
		if (GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_BotGame, out var _))
		{
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
			if (botGameGSEntryInfo != null)
			{
				BotGameMainEntryUITask.StartUITask(botGameGSEntryInfo._0024zFb(GameStaticVar.gamePlayer._0024PUd()), p1);
				p2?.Invoke();
			}
		}
	}

	public static void JumpToWuDaoCup(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (p1 == null || !(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = gamePlayer._0024WyB(p1._0024eke());
		if (configDataWuDaoCupEntryInfo == null)
		{
			configDataWuDaoCupEntryInfo = WuDaoCupUtility.GetOpenEntryConfig(0, p2: true);
		}
		else if (!WuDaoCupUtility.IsFuncOpen(p1: true))
		{
			return;
		}
		if (configDataWuDaoCupEntryInfo == null)
		{
			return;
		}
		if (!gamePlayer._0024tyB(configDataWuDaoCupEntryInfo.ID, out var p4))
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
			return;
		}
		WuDaoCupMainUITask.StartUITask(p2, configDataWuDaoCupEntryInfo.ID, (bool flag) =>
		{
			if (flag)
			{
				p3?.Invoke();
			}
		});
	}

	public static void JumpToJiuRuPro(UIIntent p1, Action p2 = null)
	{
		if (JiuRuProUtility.IsJiuRuProOpen(p1: true) && JiuRuProUITask.StartUITask(p1) != null)
		{
			p2?.Invoke();
		}
	}

	public static void JumpToCelebrityStory(UIIntent p1, Action p2 = null)
	{
		if (CelebrifyStoryUtility.IsCelebrifyStoryOpen(p1: true))
		{
			CelebrifyStoryMainUITask.StartUITask(p1);
			p2?.Invoke();
		}
	}

	public static void JumpToBotGameAssist(UIIntent p1, Action p2 = null)
	{
		if (!BotGameAssistUIUtil.IsFuncOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			BotGameAssistMainUITask.StartUITask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(BotGameAssistMainUITask));
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static void JumpToPvPLobby(UIIntent p1, Action p2 = null)
	{
		if (PVPLobbyUtils.IsFuncOpen())
		{
			PVPLobbyMainUITask.StartUITask(p1);
			p2?.Invoke();
		}
	}

	public static void JumpToOperateActivityUITask(ILBOperationalActivityBase p1, UIIntent p2, Action p3 = null)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OperationalActivity, p2: false))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_OperationalActivity);
			return;
		}
		OperateActivityUITask.StartTask(p2, p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(OperateActivityUITask));
			if (p3 != null)
			{
				p3();
			}
		});
	}

	public static void GeneralJump(ILBOperationalActivityBase p1, ActivityParam p2, UIIntent p3, Action p4)
	{
		if (p1 == null || p1._0024Fke() == null)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		switch (GetActivityClientLogicType(p1))
		{
		case OperationalActivityType.OperationalActivityType_RiftNew:
		{
			WindowJumpIntent windowJumpIntent2 = new WindowJumpIntent();
			windowJumpIntent2.m_prevIntent = p3;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_Rift, windowJumpIntent2, p3: true);
			break;
		}
		case OperationalActivityType.OperationalActivityType_OldRegionNew:
			JumpToOldRegion(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_PeakArena:
			JumpToPeakArena(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_DiceTable:
			JumpToDiceTable(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_HeroSkin:
			WindowJump.JumpToStore(StoreId.StoreId_SkinHero, 0, p3, p4: true, -1, -1, p2.P3);
			break;
		case OperationalActivityType.OperationalActivityType_SoulRemake:
			JumpToSoulMerge(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeStore:
			WindowJump.JumpToStore(StoreId.StoreId_RechargeActivity, 0, p3);
			break;
		case OperationalActivityType.OperationalActivityType_JiuruTower:
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_JiuruTower, null, p3: true);
			break;
		case OperationalActivityType.OperationalActivityType_Store:
		{
			int num = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P2 : (-1));
			int p5 = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P3 : (-1));
			StoreId p6 = StoreId.StoreId_OldWorldClassic;
			if (Enum.IsDefined(typeof(StoreId), num))
			{
				p6 = (StoreId)num;
			}
			WindowJump.JumpToStore(p6, 0, p3, p4: true, -1, -1, p5);
			break;
		}
		case OperationalActivityType.OperationalActivityType_Delegate:
		{
			int num2 = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P2 : 0);
			if (WindowJump.CanOpenJumpFunction(GameFunctionType.GameFunctionType_DelegateMission, num2, 0, p4: true))
			{
				WindowJumpIntent windowJumpIntent2 = new WindowJumpIntent();
				windowJumpIntent2.PushParam(num2);
				windowJumpIntent2.m_prevIntent = p3;
				WindowJump.JumpTo(GameFunctionType.GameFunctionType_DelegateMission, windowJumpIntent2);
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_Uncharted:
			JumpToUnchart((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P2 : 0, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_CliqueChallenge:
			JumpToJianghu(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_AbysslChallenge:
			JumpToAbyssChallenge(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
			JumpToPinBallMachine((operationalActivityParms == null || operationalActivityParms.Count <= 0) ? 1 : operationalActivityParms.get_Item(0).P1, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			JumpToYiJianLu(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
			JumpToTianDiZhanJi(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			JumpToQuShuiLiuShang(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_TearLessGate:
			JumpToFlopGame(p3, p1, p4);
			break;
		case OperationalActivityType.OperationalActivityType_DunHuang:
			JumpToDunHuang(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_FreshLevel:
			JumpToFreshLevel(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SelfBuildMain:
			JumpToSelfBuildMain(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
			JumpToFabaoChallenge(p3, p1, p4);
			break;
		case OperationalActivityType.OperationalActivityType_FengShen:
			JumpToFengShenGame(p3, p1, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenMain:
			JumpToSouShen(null, p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenPVPMain:
		{
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.m_prevIntent = p3;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_SouShenPVPFast, windowJumpIntent, p3: true);
			break;
		}
		case OperationalActivityType.OperationalActivityType_JiangHuShouJi:
			JumpToJianghuShouji(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouRogue:
			JumpToXiYouRogue(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_ExchangeStore:
			JumpToExchangeStore(p3, p1._0024Fke(), p4);
			break;
		case OperationalActivityType.OperationalActivityType_DoubleRecharge:
			WindowJump.JumpToStore(StoreId.StoreId_RechargeActivity, 0, p3);
			break;
		case OperationalActivityType.OperationalActivityType_SoulAbyssNewHardShow:
			JumpToSoulAbyssNewHard(p1._0024eke(), p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SuHunShow:
			JumpToSuHun(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			JumpToWishJewelry(p3, p4);
			break;
		case OperationalActivityType.OperationalActivityType_SimulationGame:
			SimulationGameEntryUITask.StartUITask(p3, (bool flag) =>
			{
				if (flag && p4 != null)
				{
					p4();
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
		foreach (ILBOperationalActivityBase item in projectUPlayerContext.GamePlayer._0024vZD())
		{
			if (HaveRedPointForRedSetting(item))
			{
				flag = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_OPERATEACTIVITY, flag ? 1 : 0);
	}

	public static bool HaveRedPoint(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsValidOperateActivity(p1))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke());
		flag |= projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke(), out var _);
		switch (ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(p1._0024Fke().PanelParam).RedMark)
		{
		case OperationalRedmarkType.OperationalRedmarkType_Mission:
			if (flag)
			{
				return IsActivityCanGetReward(p1);
			}
			return true;
		case OperationalRedmarkType.OperationalRedmarkType_New:
			return !flag;
		case OperationalRedmarkType.OperationalRedmarkType_NotComplete:
			if (flag)
			{
				return IsActivityCanOperate(p1);
			}
			return true;
		case OperationalRedmarkType.OperationalRedmarkType_Daily:
			return IsActivityDailyRedMark(p1, flag);
		case OperationalRedmarkType.OperationalRedmarkType_Week:
			if (flag)
			{
				return IsActivityWeekRedMark(p1);
			}
			return true;
		default:
			return false;
		}
	}

	public static bool HaveRedPointForRedSetting(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsValidOperateActivity(p1))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke());
		flag |= projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke(), out var _);
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(p1._0024Fke().PanelParam);
		PlayerBasicRedPointInfo playerBasicRedPointInfo = GameStaticVar.gamePlayer._0024WkD();
		if (playerBasicRedPointInfo._0024xKb())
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
					return IsActivityCanGetReward(p1);
				}
				return true;
			case OperationalRedmarkType.OperationalRedmarkType_New:
				return !flag;
			case OperationalRedmarkType.OperationalRedmarkType_NotComplete:
				if (flag)
				{
					return IsActivityCanOperate(p1);
				}
				return true;
			case OperationalRedmarkType.OperationalRedmarkType_Daily:
				return IsActivityDailyRedMark(p1, flag);
			case OperationalRedmarkType.OperationalRedmarkType_Week:
				if (flag)
				{
					return IsActivityWeekRedMark(p1);
				}
				return true;
			}
		}
		else if (playerBasicRedPointInfo.RedPoints.Contains(2))
		{
			if (configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Mission)
			{
				return IsActivityCanGetReward(p1);
			}
			return false;
		}
		return false;
	}

	public static void SetRedPoint(ILBOperationalActivityBase p1)
	{
		if (p1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(p1._0024Fke().PanelParam);
			if (configDataOperationalPanelParam != null && configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Week)
			{
				DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
				projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke());
				List<int> p2 = new List<int> { currServerTime.Year, currServerTime.Month, currServerTime.Day, currServerTime.Hour };
				projectUPlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke(), p2);
			}
			else
			{
				projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke());
			}
		}
	}

	public static void SetLimitTimeDiscountRedPoint(ILBOperationalActivityBase p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || p1._0024Fke().ActivityClientType != OperationalActivityType.OperationalActivityType_LimitTimeDiscount)
		{
			return;
		}
		List<int> p2 = null;
		projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke(), out p2);
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		foreach (ActivityParam operationalActivityParm in p1._0024Fke().OperationalActivityParms)
		{
			if (projectUPlayerContext.GamePlayer._0024Nae(operationalActivityParm.P1, out var _) && !p2.Contains(operationalActivityParm.P1))
			{
				p2.Add(operationalActivityParm.P1);
			}
		}
		projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke());
		projectUPlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_OperationalActivity, p1._0024eke(), p2);
	}

	public static string GetMissionItemText(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 == null || p2 == null)
		{
			return string.Empty;
		}
		return p1._0024fke() switch
		{
			OperationalActivityType.OperationalActivityType_AccumulateDaysLogin => string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalAccumulateDaysLoginItem), p2.P1), 
			OperationalActivityType.OperationalActivityType_PlayerLevelUp => string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalPlayerLevelUpItem), ""), 
			OperationalActivityType.OperationalActivityType_RechargeRebates => string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityRebates), ""), 
			OperationalActivityType.OperationalActivityType_Survey => string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalItem), p2.P2), 
			_ => string.Empty, 
		};
	}

	public static string GetMissionItemText2(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 == null || p2 == null)
		{
			return string.Empty;
		}
		switch (p1._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_Survey:
		{
			int num = GetMissionIndex(p1, p2) + 1;
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalSurveyItem), num);
		}
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			return p2.P1.ToString();
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
			return ((float)p2.P1 / 100f).ToString();
		default:
			return string.Empty;
		}
	}

	public static string GetActivityBannerText(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin)
		{
			if (!(p1 is LBMissionOperationalActivityBase lBMissionOperationalActivityBase) || lBMissionOperationalActivityBase._0024fec().Count < 1)
			{
				return string.Empty;
			}
			List<OperationalActivityEmbedMission> list = lBMissionOperationalActivityBase._0024fec();
			return list.get_Item(list.Count - 1).Progress.ToString();
		}
		return string.Empty;
	}

	public static void SetTimeGroup(Transform p1, ILBOperationalActivityBase p2, string p3 = null)
	{
		if (!(null == p1) && p2 != null)
		{
			ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(p2._0024Fke().PanelParam);
			CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
			Text component2 = p1.Find("ValueText").GetComponent<Text>();
			if (null != component && !string.IsNullOrEmpty(p3))
			{
				component.SetToUIStateExtra(p3);
			}
			component2.text = GetTimeStr(p2);
		}
	}

	public static string GetTimeStr(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		DateTime p2 = p1._0024Gke();
		DateTime p3 = p1._0024hke();
		return GetTimeStr(p2, p3);
	}

	public static string GetTimeEndStr(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		DateTime dateTime = p1._0024hke();
		string arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day) + " {2:D2}:{3:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityEndTip), arg);
	}

	public static string GetTimeStr(DateTime p1, DateTime p2)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", p1.Month, p1.Day, p1.TimeOfDay.Hours, p1.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", p2.Month, p2.Day, p2.TimeOfDay.Hours, p2.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), arg, arg2);
	}

	public static string GetTimeStrWithoutPrefix(DateTime p1, DateTime p2)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", p1.Month, p1.Day, p1.TimeOfDay.Hours, p1.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", p2.Month, p2.Day, p2.TimeOfDay.Hours, p2.TimeOfDay.Minutes);
		return $"{arg}-{arg2}";
	}

	public static string GetActivityTimeDurationWithoutPrefix(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		DateTime dateTime = p1._0024Gke();
		DateTime dateTime2 = p1._0024hke();
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", dateTime2.Month, dateTime2.Day, dateTime2.TimeOfDay.Hours, dateTime2.TimeOfDay.Minutes);
		return $"{arg}-{arg2}";
	}

	public static string GetRewardTimeStr(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		DateTime dateTime = p1._0024Gke();
		DateTime dateTime2 = p1._0024Hke();
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string arg = string.Format(text + " {2:D2}:{3:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes);
		string arg2 = string.Format(text + " {2:D2}:{3:D2}", dateTime2.Month, dateTime2.Day, dateTime2.TimeOfDay.Hours, dateTime2.TimeOfDay.Minutes);
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityRewardTime), arg, arg2);
	}

	public static void SetItemGroup(Transform p1, ILBOperationalActivityBase p2, ActivityParam p3)
	{
		List<BagItem> rewardItems = GetRewardItems(p2, p3);
		SetItemGroup(p1, rewardItems);
	}

	public static void SetItemGroup(Transform p1, List<ItemInfo> p2)
	{
		int num = p2?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(p1.gameObject, num);
		CommonItemIconUIController commonItemIconUIController = null;
		for (int i = 0; i < num; i++)
		{
			commonItemIconUIController = ((p1.childCount > i) ? p1.GetChild(i).GetComponent<CommonItemIconUIController>() : UIUtility.AttachCommonItemIconCtrl(p1, p2: true, p3: false));
			if (null != commonItemIconUIController)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetItemInfo(p2.get_Item(i));
			}
		}
	}

	public static void SetItemGroup(Transform p1, List<BagItem> p2)
	{
		int num = p2?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(p1.gameObject, num);
		CommonItemIconUIController commonItemIconUIController = null;
		for (int i = 0; i < num; i++)
		{
			commonItemIconUIController = ((p1.childCount > i) ? p1.GetChild(i).GetComponent<CommonItemIconUIController>() : UIUtility.AttachCommonItemIconCtrl(p1, p2: true, p3: false));
			if (null != commonItemIconUIController)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetItemInfo(p2.get_Item(i));
			}
		}
	}

	public static bool IsGiftExpired(int p1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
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
