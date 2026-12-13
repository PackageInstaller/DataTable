using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class OperationalActivityHelper
{
	private static readonly List<int> _0024ikA = new List<int>(0);

	public static OperationalActivityInfoBase _0024rjb(ConfigDataOperationalActivityInfo _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = null;
		switch (_1.ActivityType)
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
		case OperationalActivityType.OperationalActivityType_Survey:
		case OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow:
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		case OperationalActivityType.OperationalActivityType_AppointmenteActivity:
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
		{
			MissionOperationalActivityInfo missionOperationalActivityInfo = new MissionOperationalActivityInfo();
			for (int i = 0; i < _1.OperationalActivityParms.Count; i++)
			{
				OperationalActivityMissionStatus status = OperationalActivityMissionStatus.UnCompleted;
				if (_1.ActivityType == OperationalActivityType.OperationalActivityType_AppointmenteActivity)
				{
					status = OperationalActivityMissionStatus.Completed;
				}
				missionOperationalActivityInfo.Missions.Add(new OperationalActivityEmbedMission
				{
					Progress = 0,
					Status = status
				});
			}
			return missionOperationalActivityInfo;
		}
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			return new TurntableOperationalActivityInfo();
		case OperationalActivityType.OperationalActivityType_SelectCard:
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_RechargeAnnoncement:
		case OperationalActivityType.OperationalActivityType_WindowJump:
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
		case OperationalActivityType.OperationalActivityType_WebActivityJump:
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_OldRegion:
		case OperationalActivityType.OperationalActivityType_Buddha:
		case OperationalActivityType.OperationalActivityType_XianJian:
		case OperationalActivityType.OperationalActivityType_BattlePass:
		case OperationalActivityType.OperationalActivityType_DiceTable:
		case OperationalActivityType.OperationalActivityType_NoviceSpeed:
		case OperationalActivityType.OperationalActivityType_ClimbTower:
		case OperationalActivityType.OperationalActivityType_OmenSelectCard:
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
		case OperationalActivityType.OperationalActivityType_QianNv:
		case OperationalActivityType.OperationalActivityType_WeekFund:
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
		case OperationalActivityType.OperationalActivityType_CustomGift:
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
		case OperationalActivityType.OperationalActivityType_GreenSnake:
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
		case OperationalActivityType.OperationalActivityType_SpringFestivalLevel:
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
		case OperationalActivityType.OperationalActivityType_MultiDrop:
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
		case OperationalActivityType.OperationalActivityType_DunHuang:
		case OperationalActivityType.OperationalActivityType_TearLessGate:
		case OperationalActivityType.OperationalActivityType_Fish:
		case OperationalActivityType.OperationalActivityType_FaBao:
		case OperationalActivityType.OperationalActivityType_YunShan:
		case OperationalActivityType.OperationalActivityType_ShilipoGame:
		case OperationalActivityType.OperationalActivityType_XiyouStory:
		case OperationalActivityType.OperationalActivityType_SouShenSelectCard:
		case OperationalActivityType.OperationalActivityType_SouShenActiveTask:
		case OperationalActivityType.OperationalActivityType_RiftReview:
		case OperationalActivityType.OperationalActivityType_MoziYunNiHeJi:
		case OperationalActivityType.OperationalActivityType_JiuruCompanion:
		case OperationalActivityType.OperationalActivityType_ManHuang:
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
		case OperationalActivityType.OperationalActivityType_EightDiagram:
		case OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy:
		case OperationalActivityType.OperationalActivityType_DoubleRecharge:
		case OperationalActivityType.OperationalActivityType_FengShen:
		case OperationalActivityType.OperationalActivityType_HotSpring:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
		case OperationalActivityType.OperationalActivityType_KongShanLaiKe:
		case OperationalActivityType.OperationalActivityType_NoNameBook:
			return new ShowOperationalActivityInfo();
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			return new RechargeBenefitOperationActivityInfo();
		case OperationalActivityType.OperationalActivityType_ShareActivity:
			return new ShareOperationalActivityInfo();
		case OperationalActivityType.OperationalActivityType_BackFlow:
			return new BackFlowOperationalActivityInfo();
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			return new SpringFestivalActivityInfo();
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			return new LionDanceInfo();
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			return new MakeMoneyInfo();
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			return new EnchantmentScrollSelectActivityInfo();
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			return new ConveneOperationalActivityInfo();
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			return new FreeTenSelectOperationalActivityInfo();
		case OperationalActivityType.OperationalActivityType_RechargeSign:
			return _0024Sjb(_1);
		case OperationalActivityType.OperationalActivityType_LinearGift:
			return new LinearGiftOperationalActivityInfo();
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			return _0024Tjb(_1);
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			return new SelectWishJewelryActivityInfo();
		case OperationalActivityType.OperationalActivityType_CharacterSkinReClaim:
			return new CharacterSkinReClaimActivityInfo();
		default:
			return new ShowOperationalActivityInfo();
		}
	}

	public static bool _0024Rjb(ConfigDataOperationalActivityInfo _1)
	{
		if (_1.ActivitionType == OperationalActivityActivitionType.OperationalActivityActivitionType_PlayerCreated || _1.ActivitionType == OperationalActivityActivitionType.OperationalActivityActivitionType_ActiveForever || _1.ActivityType == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			return true;
		}
		return false;
	}

	public static List<int> _0024sjb()
	{
		Dictionary<int, ConfigDataBackFlowActivityGroupInfo> allConfigDataBackFlowActivityGroupInfo = ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivityGroupInfo();
		if (allConfigDataBackFlowActivityGroupInfo.Any())
		{
			int num = allConfigDataBackFlowActivityGroupInfo.Max((KeyValuePair<int, ConfigDataBackFlowActivityGroupInfo> keyValuePair) => keyValuePair.Key);
			return ConfigDataLoader.Instance.GetConfigDataBackFlowActivityGroupInfo(num).BackFlowActivityIds;
		}
		return _0024ikA;
	}

	public static OperationalActivityInfoBase _0024Sjb(ConfigDataOperationalActivityInfo _1)
	{
		RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo = new RechargeSignOperationalActivityInfo();
		foreach (ActivityParam operationalActivityParm in _1.OperationalActivityParms)
		{
			if (operationalActivityParm.P2 != 4)
			{
				continue;
			}
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm.P1);
			if (configDataGiftStoreItemInfo == null)
			{
				continue;
			}
			ConfigDataWeekRechargeSignInfo configDataWeekRechargeSignInfo = ConfigDataLoader.Instance.GetConfigDataWeekRechargeSignInfo(configDataGiftStoreItemInfo.GiftParams1);
			if (configDataWeekRechargeSignInfo != null)
			{
				RechargeSignActivityInfo rechargeSignActivityInfo = new RechargeSignActivityInfo(configDataWeekRechargeSignInfo.ID);
				if (configDataWeekRechargeSignInfo.IsDefaultActive)
				{
					rechargeSignActivityInfo.IsActive = true;
					rechargeSignActivityInfo.ActiveTime = DateTime.Now;
				}
				rechargeSignOperationalActivityInfo.SignInfos.Add(rechargeSignActivityInfo);
			}
		}
		return rechargeSignOperationalActivityInfo;
	}

	public static ConfigDataBackFlowActivity _0024tjb(int _1, BackFlowType _1)
	{
		foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
		{
			ConfigDataBackFlowActivity value = item.Value;
			if (value.BackFlowID == _1 && value.ActivityType == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static OperationalActivityInfoBase _0024Tjb(ConfigDataOperationalActivityInfo _1)
	{
		AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo = new AccumulateSelectCardActivityInfo();
		if (_1.OperationalActivityParms.Count > 0)
		{
			ActivityParam activityParam = _1.OperationalActivityParms.get_Item(0);
			ConfigDataAccumulateSelectCardActivityInfo configDataAccumulateSelectCardActivityInfo = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardActivityInfo(activityParam.P1);
			if (configDataAccumulateSelectCardActivityInfo != null)
			{
				int startPhaseId = configDataAccumulateSelectCardActivityInfo.StartPhaseId;
				for (ConfigDataAccumulateSelectCardPhaseInfo configDataAccumulateSelectCardPhaseInfo = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardPhaseInfo(startPhaseId); configDataAccumulateSelectCardPhaseInfo != null; configDataAccumulateSelectCardPhaseInfo = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardPhaseInfo(configDataAccumulateSelectCardPhaseInfo.NextPhaseId))
				{
					AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = new AccumulateSelectCardPhaseInfo(configDataAccumulateSelectCardPhaseInfo.ID);
					foreach (int milestoneId in configDataAccumulateSelectCardPhaseInfo.MilestoneIdList)
					{
						AccumulateSelectCardMilestoneInfo item = new AccumulateSelectCardMilestoneInfo(milestoneId);
						accumulateSelectCardPhaseInfo.MilestoneInfos.Add(item);
					}
					accumulateSelectCardActivityInfo.PhaseInfos.Add(accumulateSelectCardPhaseInfo);
				}
			}
		}
		return accumulateSelectCardActivityInfo;
	}
}
