using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OperationalActivityDataContainerBase : IOperationalActivityDataContainerBase
{
	private OperationalActivityDataSectionBase _0024vSb;

	public virtual void _0024DfE(OperationalActivityDataSectionBase p1)
	{
		_0024vSb = p1;
	}

	public OperationalActivityInfoBase _0024YeE(ulong p1)
	{
		return _0024vSb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.InstanceId == p1);
	}

	public T _0024YeE<T>(ulong p1) where T : OperationalActivityInfoBase
	{
		return _0024vSb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.InstanceId == p1) as T;
	}

	public bool _0024zeE(OperationalActivityInfoBase p1)
	{
		_0024vSb.m_operationalActivityInfos.Add(p1);
		_0024vSb._0024wHd();
		return true;
	}

	public bool _0024ZeE(ulong p1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase == null)
		{
			return false;
		}
		_0024vSb.m_operationalActivityInfos.Remove(operationalActivityInfoBase);
		_0024vSb._0024wHd();
		return true;
	}

	public List<OperationalActivityInfoBase> _0024aEE()
	{
		return _0024vSb.m_operationalActivityInfos;
	}

	public void _0024AEE(ulong p1, DateTime p2)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationShowTime != p2)
		{
			operationalActivityInfoBase.OperationShowTime = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024bEE(ulong p1, DateTime p2)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationStartTime != p2)
		{
			operationalActivityInfoBase.OperationStartTime = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024BEE(ulong p1, DateTime p2)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationEndTime != p2)
		{
			operationalActivityInfoBase.OperationEndTime = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024cEE(ulong p1, DateTime p2)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.GainRewardEndTime != p2)
		{
			operationalActivityInfoBase.GainRewardEndTime = p2;
			_0024vSb._0024wHd();
		}
	}

	public bool _0024CEE(ulong p1, ulong p2)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null)
		{
			operationalActivityInfoBase.InstanceId = p2;
			_0024vSb._0024wHd();
			return true;
		}
		return false;
	}

	public void _0024dEE(ulong p1, OperationalActivityEventTriggerStatus p2)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.TriggerStatus != p2)
		{
			operationalActivityInfoBase.TriggerStatus = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024DEE(ulong p1, int p2, int p3)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = (operationalActivityInfoBase as MissionOperationalActivityInfo).Missions.get_Item(p2);
			if (operationalActivityEmbedMission.Progress != p3)
			{
				operationalActivityEmbedMission.Progress = p3;
				_0024vSb._0024wHd();
			}
		}
	}

	public void _0024eEE(ulong p1, int p2, OperationalActivityMissionStatus p3)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase is MissionOperationalActivityInfo missionOperationalActivityInfo && p2 < missionOperationalActivityInfo.Missions.Count)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = missionOperationalActivityInfo.Missions.get_Item(p2);
			if (operationalActivityEmbedMission.Status != p3)
			{
				operationalActivityEmbedMission.Status = p3;
				_0024vSb._0024wHd();
			}
		}
	}

	public void _0024EEE(ulong p1)
	{
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = _0024Auc(p1);
		if (turntableOperationalActivityInfo != null)
		{
			turntableOperationalActivityInfo.AccLotteryTimes++;
			_0024vSb._0024wHd();
		}
	}

	public void _0024fEE(ulong p1, int p2)
	{
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = _0024Auc(p1);
		if (turntableOperationalActivityInfo != null)
		{
			turntableOperationalActivityInfo.RewardIds.Add(p2);
			_0024vSb._0024wHd();
		}
	}

	public void _0024FEE(ulong p1, RechargeBenefitLinkInfo p2)
	{
		if (_0024YeE(p1) is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo)
		{
			rechargeBenefitOperationActivityInfo.LinkInfo = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024hEE(bool p1)
	{
		_0024vSb.m_isBackFlowClosed = p1;
	}

	public bool _0024HEE()
	{
		return _0024vSb.m_isBackFlowClosed;
	}

	public void _0024iEE(ulong p1, BackFlowActivityInfo p2)
	{
		if (_0024YeE(p1) is BackFlowOperationalActivityInfo backFlowOperationalActivityInfo)
		{
			backFlowOperationalActivityInfo.BackFlowInfo = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024IEE(ulong p1, DateTime p2)
	{
		BackFlowOperationalActivityInfo backFlowOperationalActivityInfo = _0024YeE<BackFlowOperationalActivityInfo>(p1);
		if (backFlowOperationalActivityInfo != null && backFlowOperationalActivityInfo.BackFlowInfo != null)
		{
			backFlowOperationalActivityInfo.BackFlowInfo.LoginDays++;
			backFlowOperationalActivityInfo.BackFlowInfo.LastLoginDate = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024jEE(ulong p1, int p2, bool p3)
	{
		if (!(_0024YeE(p1) is BackFlowOperationalActivityInfo { BackFlowInfo: not null } backFlowOperationalActivityInfo))
		{
			return;
		}
		if (backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim != null && p2 > 0 && p2 <= backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim.Count)
		{
			backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim.set_Item(p2 - 1, 1);
			if (p3 && p2 <= backFlowOperationalActivityInfo.BackFlowInfo.ExtRewardClaim.Count)
			{
				backFlowOperationalActivityInfo.BackFlowInfo.ExtRewardClaim.set_Item(p2 - 1, 1);
			}
		}
		_0024vSb._0024wHd();
	}

	public void _0024JEE(ulong p1, int p2)
	{
		if (_0024YeE(p1) is BackFlowOperationalActivityInfo { BackFlowInfo: not null } backFlowOperationalActivityInfo)
		{
			if (backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim != null && p2 > 0 && p2 <= backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.Count)
			{
				backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.set_Item(p2 - 1, 1);
			}
			_0024vSb._0024wHd();
		}
	}

	public void _0024kEE(int p1)
	{
		Dictionary<int, ConfigDataBackFlowActivity> collection = ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity();
		OperationalActivityInfoBase operationalActivityInfoBase = _0024aEE().Find((OperationalActivityInfoBase operationalActivityInfoBase2) =>
		{
			foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in collection)
			{
				if (item.Value.BackFlowID == operationalActivityInfoBase2.ActivityId)
				{
					return true;
				}
			}
			return false;
		});
		if (operationalActivityInfoBase != null && operationalActivityInfoBase is BackFlowOperationalActivityInfo { BackFlowInfo: not null, BackFlowInfo: var backFlowInfo })
		{
			backFlowInfo.MissionScore += p1;
			_0024vSb._0024wHd();
		}
	}

	public void _0024KEE(ulong p1, bool p2)
	{
		foreach (OperationalActivityInfoBase item in _0024aEE())
		{
			if (item.InstanceId == p1)
			{
				item.IsOpen = p2;
				DebugUtility._0024VDb("SetOperationActivityOpenStatus: InsId={0} Status Change to {1}", p1, p2);
				_0024vSb._0024wHd();
				return;
			}
		}
		DebugUtility._0024VDb("SetOperationActivityOpenStatus: InsId={0}, not Found", p1);
	}

	public void _0024nEE(ulong p1, bool p2)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024YeE<SpringFestivalActivityInfo>(p1);
		if (springFestivalActivityInfo != null && p2 != springFestivalActivityInfo.PrayerInfo.IsPrayerBoxRewarded)
		{
			springFestivalActivityInfo.PrayerInfo.IsPrayerBoxRewarded = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024NEE(ulong p1, int p2, int p3)
	{
		LionDanceInfo lionDanceInfo = _0024YeE<LionDanceInfo>(p1);
		if (lionDanceInfo != null)
		{
			LionDanceSongInfo lionDanceSongInfo = lionDanceInfo.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo2) => lionDanceSongInfo2.SongConfId == p2);
			if (lionDanceSongInfo == null)
			{
				DebugUtility._0024WDb("UpdateSongHighestScore update failed not found song, songConfId={0}", p2);
			}
			else if (lionDanceSongInfo.HighestScore != p3)
			{
				lionDanceSongInfo.HighestScore = p3;
				_0024vSb._0024wHd();
			}
		}
	}

	public void _0024oEE(ulong p1, int p2, int p3)
	{
		LionDanceInfo lionDanceInfo = _0024YeE<LionDanceInfo>(p1);
		if (lionDanceInfo != null)
		{
			if (lionDanceInfo.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo) => lionDanceSongInfo.SongConfId == p2) == null)
			{
				lionDanceInfo.LionDanceSongInfos.Add(new LionDanceSongInfo
				{
					HighestScore = p3,
					SongConfId = p2
				});
			}
			_0024vSb._0024wHd();
		}
	}

	public void _0024OEE(ulong p1, int p2)
	{
		LionDanceInfo lionDanceInfo = _0024YeE<LionDanceInfo>(p1);
		if (lionDanceInfo != null && p2 != lionDanceInfo.TodayLionDanceTimes)
		{
			lionDanceInfo.TodayLionDanceTimes = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024pEE(ulong p1, int p2)
	{
		LionDanceInfo lionDanceInfo = _0024YeE<LionDanceInfo>(p1);
		if (lionDanceInfo != null && p2 != lionDanceInfo.AccumulateCompletedCount)
		{
			lionDanceInfo.AccumulateCompletedCount = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024PEE(ulong p1, int p2)
	{
		MakeMoneyInfo makeMoneyInfo = _0024YeE<MakeMoneyInfo>(p1);
		if (makeMoneyInfo != null && makeMoneyInfo.HighestScore != p2)
		{
			makeMoneyInfo.HighestScore = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024qEE(ulong p1, int p2)
	{
		MakeMoneyInfo makeMoneyInfo = _0024YeE<MakeMoneyInfo>(p1);
		if (makeMoneyInfo != null && makeMoneyInfo.Level != p2)
		{
			makeMoneyInfo.Level = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024QEE(ulong p1, int p2)
	{
		MakeMoneyInfo makeMoneyInfo = _0024YeE<MakeMoneyInfo>(p1);
		if (makeMoneyInfo != null && makeMoneyInfo.Exp != p2)
		{
			makeMoneyInfo.Exp = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024rEE(ulong p1, Dictionary<int, int> p2)
	{
		MakeMoneyInfo makeMoneyInfo = _0024YeE<MakeMoneyInfo>(p1);
		if (makeMoneyInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in p2)
		{
			if (makeMoneyInfo.AccumulateKillMonsterCount.ContainsKey(item.Key))
			{
				makeMoneyInfo.AccumulateKillMonsterCount.get_Item(item.Key) += item.Value;
			}
			else
			{
				makeMoneyInfo.AccumulateKillMonsterCount.Add(item.Key, item.Value);
			}
		}
		_0024vSb._0024wHd();
	}

	public void _0024REE(ulong p1, int p2)
	{
		MakeMoneyInfo makeMoneyInfo = _0024YeE<MakeMoneyInfo>(p1);
		if (makeMoneyInfo != null && p2 != makeMoneyInfo.TodayMakeMoneyTimes)
		{
			makeMoneyInfo.TodayMakeMoneyTimes = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024sEE(ulong p1, int p2)
	{
		MakeMoneyInfo makeMoneyInfo = _0024YeE<MakeMoneyInfo>(p1);
		if (makeMoneyInfo != null && p2 != makeMoneyInfo.AccumulateCompletedCount)
		{
			makeMoneyInfo.AccumulateCompletedCount = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024SEE(ulong p1, int p2, int p3)
	{
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = _0024YeE<EnchantmentScrollSelectActivityInfo>(p1);
		if (enchantmentScrollSelectActivityInfo != null && enchantmentScrollSelectActivityInfo.SelectTimes + p2 >= 0)
		{
			enchantmentScrollSelectActivityInfo.FreeTimes += p3;
			enchantmentScrollSelectActivityInfo.SelectTimes += p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024tEE(ulong p1, int p2)
	{
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = _0024YeE<EnchantmentScrollSelectActivityInfo>(p1);
		if (enchantmentScrollSelectActivityInfo != null)
		{
			enchantmentScrollSelectActivityInfo.SelectTimesRewardIndexes.Add(p2);
			_0024vSb._0024wHd();
		}
	}

	public void _0024TEE(ulong p1, int p2)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024YeE<ConveneOperationalActivityInfo>(p1);
		if (conveneOperationalActivityInfo != null)
		{
			int receiveRewardIndexes = (1 << p2) | conveneOperationalActivityInfo.ReceiveRewardIndexes;
			conveneOperationalActivityInfo.ReceiveRewardIndexes = receiveRewardIndexes;
			_0024vSb._0024wHd();
		}
	}

	public void _0024uEE(ulong p1, int p2)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024YeE<ConveneOperationalActivityInfo>(p1);
		if (conveneOperationalActivityInfo != null)
		{
			conveneOperationalActivityInfo.PlayerContribution += p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024UEE(ulong p1)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024YeE<ConveneOperationalActivityInfo>(p1);
		if (conveneOperationalActivityInfo != null)
		{
			conveneOperationalActivityInfo.PlayerContribution = 0;
			_0024vSb._0024wHd();
		}
	}

	public void _0024vEE(ulong p1, DateTime p2)
	{
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = _0024YeE<FreeTenSelectOperationalActivityInfo>(p1);
		if (freeTenSelectOperationalActivityInfo != null)
		{
			freeTenSelectOperationalActivityInfo.SelectedTimes++;
			freeTenSelectOperationalActivityInfo.LastSelectDateTime = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024VEE(ulong p1)
	{
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = _0024YeE<FreeTenSelectOperationalActivityInfo>(p1);
		if (freeTenSelectOperationalActivityInfo != null)
		{
			freeTenSelectOperationalActivityInfo.SelectedTimes = 0;
			freeTenSelectOperationalActivityInfo.LastSelectDateTime = DateTime.MinValue;
			_0024vSb._0024wHd();
		}
	}

	public void _0024wEE(int p1)
	{
		_0024vSb.m_completedDisposableActivitiesConfIds.Add(p1);
		_0024vSb._0024wHd();
	}

	public IEnumerable<int> _0024lEE()
	{
		return _0024vSb.m_completedDisposableActivitiesConfIds;
	}

	public void _0024LEE(ulong p1, int p2, int p3)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024YeE<SpringFestivalActivityInfo>(p1);
		if (springFestivalActivityInfo == null)
		{
			return;
		}
		Dictionary<int, List<int>> acceptedMissions = springFestivalActivityInfo.PrayerInfo.AcceptedMissions;
		if (acceptedMissions.ContainsKey(p2))
		{
			if (!acceptedMissions.get_Item(p2).Contains(p3))
			{
				acceptedMissions.get_Item(p2).Add(p3);
			}
		}
		else
		{
			acceptedMissions.Add(p2, new List<int> { p3 });
		}
		_0024vSb._0024wHd();
	}

	public void _0024mEE(ulong p1, int p2)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024YeE<SpringFestivalActivityInfo>(p1);
		if (springFestivalActivityInfo != null && springFestivalActivityInfo.DecorateHouseInfo.FestiveValue != p2)
		{
			springFestivalActivityInfo.DecorateHouseInfo.FestiveValue = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024MEE(ulong p1, int p2)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024YeE<SpringFestivalActivityInfo>(p1);
		if (springFestivalActivityInfo != null && springFestivalActivityInfo.DecorateHouseInfo.FestiveLevel != p2)
		{
			springFestivalActivityInfo.DecorateHouseInfo.FestiveLevel = p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024WEE(int p1, bool p2)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024vSb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase2) => operationalActivityInfoBase2.ActivityId == p1);
		if (operationalActivityInfoBase != null)
		{
			operationalActivityInfoBase.IsGMTLock = p2;
			_0024vSb._0024wHd();
		}
	}

	public bool _0024xEE(int p1)
	{
		return _0024vSb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.ActivityId == p1)?.IsGMTLock ?? false;
	}

	public void _0024XEE(ulong p1, int p2, bool p3, DateTime p4)
	{
		if (!(_0024YeE(p1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == p2)
			{
				signInfo.IsActive = p3;
				signInfo.ActiveTime = p4;
				_0024vSb._0024wHd();
				break;
			}
		}
	}

	public void _0024yEE(ulong p1, int p2, int p3, DateTime p4)
	{
		if (!(_0024YeE(p1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == p2)
			{
				signInfo.SignedDays = p3;
				signInfo.LastSignTime = p4;
				_0024vSb._0024wHd();
				break;
			}
		}
	}

	public void _0024YEE(ulong p1, int p2, int p3)
	{
		if (!(_0024YeE(p1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == p2 && !signInfo.GetRewardsDays.Contains(p3))
			{
				signInfo.GetRewardsDays.Add(p3);
				_0024vSb._0024wHd();
				break;
			}
		}
	}

	public void _0024zEE(ulong p1, int p2)
	{
		if (_0024YeE(p1) is LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo && !linearGiftOperationalActivityInfo.BoughtItems.Contains(p2))
		{
			linearGiftOperationalActivityInfo.BoughtItems.Add(p2);
			_0024vSb._0024wHd();
		}
	}

	public void _0024ZEE(ulong p1, int p2, int p3)
	{
		if (_0024YeE(p1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo)
		{
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = accumulateSelectCardActivityInfo.PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2) => accumulateSelectCardPhaseInfo2.PhaseId == p2);
			if (accumulateSelectCardPhaseInfo != null)
			{
				accumulateSelectCardPhaseInfo.PhaseSelectCardCount += p3;
				_0024vSb._0024wHd();
			}
		}
	}

	public void _0024afE(ulong p1, int p2, DateTime p3)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = _0024buc(p1, p2);
		if (accumulateSelectCardPhaseInfo != null)
		{
			accumulateSelectCardPhaseInfo.PhaseLastSelectCardTime = p3;
			_0024vSb._0024wHd();
		}
	}

	public void _0024AfE(ulong p1, int p2, bool p3)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = _0024buc(p1, p2);
		if (accumulateSelectCardPhaseInfo != null)
		{
			accumulateSelectCardPhaseInfo.HasClaimedPhaseReward = p3;
			_0024vSb._0024wHd();
		}
	}

	public void _0024bfE(ulong p1, int p2, bool p3 = false, int p4 = -1)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = _0024Buc(p1, p2);
		if (accumulateSelectCardMilestoneInfo != null)
		{
			accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward = p3;
			accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex = p4;
			_0024vSb._0024wHd();
		}
	}

	public void _0024BfE(ulong p1)
	{
		if (!(_0024YeE(p1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
		{
			return;
		}
		for (int i = 0; i < accumulateSelectCardActivityInfo.PhaseInfos.Count; i++)
		{
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = accumulateSelectCardActivityInfo.PhaseInfos.get_Item(i);
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2 = new AccumulateSelectCardPhaseInfo(accumulateSelectCardPhaseInfo.PhaseId);
			foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in accumulateSelectCardPhaseInfo.MilestoneInfos)
			{
				AccumulateSelectCardMilestoneInfo item = new AccumulateSelectCardMilestoneInfo(milestoneInfo.MilestoneId);
				accumulateSelectCardPhaseInfo2.MilestoneInfos.Add(item);
			}
			accumulateSelectCardActivityInfo.PhaseInfos.set_Item(i, accumulateSelectCardPhaseInfo2);
		}
		_0024vSb._0024wHd();
	}

	public void _0024cfE(ulong p1, int p2)
	{
		if (_0024YeE(p1) is SelectWishJewelryActivityInfo selectWishJewelryActivityInfo && p2 >= 0)
		{
			selectWishJewelryActivityInfo.UsedExtSelectTime += p2;
			_0024vSb._0024wHd();
		}
	}

	public void _0024CfE(ulong p1)
	{
		if (_0024YeE(p1) is SelectWishJewelryActivityInfo { GiftItemsClaimed: false } selectWishJewelryActivityInfo)
		{
			selectWishJewelryActivityInfo.GiftItemsClaimed = true;
			_0024vSb._0024wHd();
		}
	}

	public void _0024dfE(ulong p1)
	{
		if (_0024YeE(p1) is CharacterSkinReClaimActivityInfo { Claimed: false } characterSkinReClaimActivityInfo)
		{
			characterSkinReClaimActivityInfo.Claimed = true;
			_0024vSb._0024wHd();
		}
	}

	public void _0024gEE(ulong p1)
	{
		if (_0024YeE(p1) is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo)
		{
			rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet = false;
			_0024vSb._0024wHd();
		}
	}

	public void _0024GEE(ulong p1)
	{
		if (_0024YeE(p1) is ShareOperationalActivityInfo shareOperationalActivityInfo)
		{
			shareOperationalActivityInfo.IsAlreadyShared = true;
			_0024vSb._0024wHd();
		}
	}

	private TurntableOperationalActivityInfo _0024Auc(ulong p1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024YeE(p1);
		if (operationalActivityInfoBase == null)
		{
			return null;
		}
		return operationalActivityInfoBase as TurntableOperationalActivityInfo;
	}

	private AccumulateSelectCardPhaseInfo _0024buc(ulong p1, int p2)
	{
		if (!(_0024YeE(p1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
		{
			return null;
		}
		return accumulateSelectCardActivityInfo.PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo) => accumulateSelectCardPhaseInfo.PhaseId == p2);
	}

	public AccumulateSelectCardMilestoneInfo _0024Buc(ulong p1, int p2)
	{
		if (!(_0024YeE(p1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
		{
			return null;
		}
		foreach (AccumulateSelectCardPhaseInfo phaseInfo in accumulateSelectCardActivityInfo.PhaseInfos)
		{
			foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in phaseInfo.MilestoneInfos)
			{
				if (milestoneInfo.MilestoneId == p2)
				{
					return milestoneInfo;
				}
			}
		}
		return null;
	}
}
