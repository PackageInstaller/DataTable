using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OperationalActivityDataContainerBase : IOperationalActivityDataContainerBase
{
	private OperationalActivityDataSectionBase _0024Ysb;

	public virtual void _0024nDE(OperationalActivityDataSectionBase _1)
	{
		_0024Ysb = _1;
	}

	public OperationalActivityInfoBase _0024idE(ulong _1)
	{
		return _0024Ysb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.InstanceId == _1);
	}

	public T _0024idE<T>(ulong _1) where T : OperationalActivityInfoBase
	{
		return _0024Ysb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.InstanceId == _1) as T;
	}

	public bool _0024IdE(OperationalActivityInfoBase _1)
	{
		_0024Ysb.m_operationalActivityInfos.Add(_1);
		_0024Ysb._0024uGd();
		return true;
	}

	public bool _0024jdE(ulong _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase == null)
		{
			return false;
		}
		_0024Ysb.m_operationalActivityInfos.Remove(operationalActivityInfoBase);
		_0024Ysb._0024uGd();
		return true;
	}

	public List<OperationalActivityInfoBase> _0024JdE()
	{
		return _0024Ysb.m_operationalActivityInfos;
	}

	public void _0024kdE(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationShowTime != _1)
		{
			operationalActivityInfoBase.OperationShowTime = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024KdE(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationStartTime != _1)
		{
			operationalActivityInfoBase.OperationStartTime = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024ldE(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationEndTime != _1)
		{
			operationalActivityInfoBase.OperationEndTime = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024LdE(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.GainRewardEndTime != _1)
		{
			operationalActivityInfoBase.GainRewardEndTime = _1;
			_0024Ysb._0024uGd();
		}
	}

	public bool _0024mdE(ulong _1, ulong _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null)
		{
			operationalActivityInfoBase.InstanceId = _1;
			_0024Ysb._0024uGd();
			return true;
		}
		return false;
	}

	public void _0024MdE(ulong _1, OperationalActivityEventTriggerStatus _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.TriggerStatus != _1)
		{
			operationalActivityInfoBase.TriggerStatus = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024ndE(ulong _1, int _1, int _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = (operationalActivityInfoBase as MissionOperationalActivityInfo).Missions.get_Item(_1);
			if (operationalActivityEmbedMission.Progress != _1)
			{
				operationalActivityEmbedMission.Progress = _1;
				_0024Ysb._0024uGd();
			}
		}
	}

	public void _0024NdE(ulong _1, int _1, OperationalActivityMissionStatus _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase is MissionOperationalActivityInfo missionOperationalActivityInfo && _1 < missionOperationalActivityInfo.Missions.Count)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = missionOperationalActivityInfo.Missions.get_Item(_1);
			if (operationalActivityEmbedMission.Status != _1)
			{
				operationalActivityEmbedMission.Status = _1;
				_0024Ysb._0024uGd();
			}
		}
	}

	public void _0024odE(ulong _1)
	{
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = _0024gtc(_1);
		if (turntableOperationalActivityInfo != null)
		{
			turntableOperationalActivityInfo.AccLotteryTimes++;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024OdE(ulong _1, int _1)
	{
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = _0024gtc(_1);
		if (turntableOperationalActivityInfo != null)
		{
			turntableOperationalActivityInfo.RewardIds.Add(_1);
			_0024Ysb._0024uGd();
		}
	}

	public void _0024pdE(ulong _1, RechargeBenefitLinkInfo _1)
	{
		if (_0024idE(_1) is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo)
		{
			rechargeBenefitOperationActivityInfo.LinkInfo = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024QdE(bool _1)
	{
		_0024Ysb.m_isBackFlowClosed = _1;
	}

	public bool _0024rdE()
	{
		return _0024Ysb.m_isBackFlowClosed;
	}

	public void _0024RdE(ulong _1, BackFlowActivityInfo _1)
	{
		if (_0024idE(_1) is BackFlowOperationalActivityInfo backFlowOperationalActivityInfo)
		{
			backFlowOperationalActivityInfo.BackFlowInfo = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024sdE(ulong _1, DateTime _1)
	{
		BackFlowOperationalActivityInfo backFlowOperationalActivityInfo = _0024idE<BackFlowOperationalActivityInfo>(_1);
		if (backFlowOperationalActivityInfo != null && backFlowOperationalActivityInfo.BackFlowInfo != null)
		{
			backFlowOperationalActivityInfo.BackFlowInfo.LoginDays++;
			backFlowOperationalActivityInfo.BackFlowInfo.LastLoginDate = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024SdE(ulong _1, int _1, bool _1)
	{
		if (!(_0024idE(_1) is BackFlowOperationalActivityInfo { BackFlowInfo: not null } backFlowOperationalActivityInfo))
		{
			return;
		}
		if (backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim != null && _1 > 0 && _1 <= backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim.Count)
		{
			backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim.set_Item(_1 - 1, 1);
			if (_1 && _1 <= backFlowOperationalActivityInfo.BackFlowInfo.ExtRewardClaim.Count)
			{
				backFlowOperationalActivityInfo.BackFlowInfo.ExtRewardClaim.set_Item(_1 - 1, 1);
			}
		}
		_0024Ysb._0024uGd();
	}

	public void _0024tdE(ulong _1, int _1)
	{
		if (_0024idE(_1) is BackFlowOperationalActivityInfo { BackFlowInfo: not null } backFlowOperationalActivityInfo)
		{
			if (backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim != null && _1 > 0 && _1 <= backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.Count)
			{
				backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.set_Item(_1 - 1, 1);
			}
			_0024Ysb._0024uGd();
		}
	}

	public void _0024TdE(int _1)
	{
		Dictionary<int, ConfigDataBackFlowActivity> collection = ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity();
		OperationalActivityInfoBase operationalActivityInfoBase = _0024JdE().Find((OperationalActivityInfoBase operationalActivityInfoBase2) =>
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
			backFlowInfo.MissionScore += _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024udE(ulong _1, bool _1)
	{
		foreach (OperationalActivityInfoBase item in _0024JdE())
		{
			if (item.InstanceId == _1)
			{
				item.IsOpen = _1;
				DebugUtility._0024qdb("SetOperationActivityOpenStatus: InsId={0} Status Change to {1}", _1, _1);
				_0024Ysb._0024uGd();
				return;
			}
		}
		DebugUtility._0024qdb("SetOperationActivityOpenStatus: InsId={0}, not Found", _1);
	}

	public void _0024WdE(ulong _1, bool _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024idE<SpringFestivalActivityInfo>(_1);
		if (springFestivalActivityInfo != null && _1 != springFestivalActivityInfo.PrayerInfo.IsPrayerBoxRewarded)
		{
			springFestivalActivityInfo.PrayerInfo.IsPrayerBoxRewarded = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024xdE(ulong _1, int _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024idE<LionDanceInfo>(_1);
		if (lionDanceInfo != null)
		{
			LionDanceSongInfo lionDanceSongInfo = lionDanceInfo.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo2) => lionDanceSongInfo2.SongConfId == _1);
			if (lionDanceSongInfo == null)
			{
				DebugUtility._0024rdb("UpdateSongHighestScore update failed not found song, songConfId={0}", _1);
			}
			else if (lionDanceSongInfo.HighestScore != _1)
			{
				lionDanceSongInfo.HighestScore = _1;
				_0024Ysb._0024uGd();
			}
		}
	}

	public void _0024XdE(ulong _1, int _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024idE<LionDanceInfo>(_1);
		if (lionDanceInfo != null)
		{
			if (lionDanceInfo.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo) => lionDanceSongInfo.SongConfId == _1) == null)
			{
				lionDanceInfo.LionDanceSongInfos.Add(new LionDanceSongInfo
				{
					HighestScore = _1,
					SongConfId = _1
				});
			}
			_0024Ysb._0024uGd();
		}
	}

	public void _0024ydE(ulong _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024idE<LionDanceInfo>(_1);
		if (lionDanceInfo != null && _1 != lionDanceInfo.TodayLionDanceTimes)
		{
			lionDanceInfo.TodayLionDanceTimes = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024YdE(ulong _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024idE<LionDanceInfo>(_1);
		if (lionDanceInfo != null && _1 != lionDanceInfo.AccumulateCompletedCount)
		{
			lionDanceInfo.AccumulateCompletedCount = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024zdE(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024idE<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && makeMoneyInfo.HighestScore != _1)
		{
			makeMoneyInfo.HighestScore = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024ZdE(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024idE<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && makeMoneyInfo.Level != _1)
		{
			makeMoneyInfo.Level = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024aDE(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024idE<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && makeMoneyInfo.Exp != _1)
		{
			makeMoneyInfo.Exp = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024ADE(ulong _1, Dictionary<int, int> _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024idE<MakeMoneyInfo>(_1);
		if (makeMoneyInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in _1)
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
		_0024Ysb._0024uGd();
	}

	public void _0024bDE(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024idE<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && _1 != makeMoneyInfo.TodayMakeMoneyTimes)
		{
			makeMoneyInfo.TodayMakeMoneyTimes = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024BDE(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024idE<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && _1 != makeMoneyInfo.AccumulateCompletedCount)
		{
			makeMoneyInfo.AccumulateCompletedCount = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024cDE(ulong _1, int _1, int _1)
	{
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = _0024idE<EnchantmentScrollSelectActivityInfo>(_1);
		if (enchantmentScrollSelectActivityInfo != null && enchantmentScrollSelectActivityInfo.SelectTimes + _1 >= 0)
		{
			enchantmentScrollSelectActivityInfo.FreeTimes += _1;
			enchantmentScrollSelectActivityInfo.SelectTimes += _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024CDE(ulong _1, int _1)
	{
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = _0024idE<EnchantmentScrollSelectActivityInfo>(_1);
		if (enchantmentScrollSelectActivityInfo != null)
		{
			enchantmentScrollSelectActivityInfo.SelectTimesRewardIndexes.Add(_1);
			_0024Ysb._0024uGd();
		}
	}

	public void _0024dDE(ulong _1, int _1)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024idE<ConveneOperationalActivityInfo>(_1);
		if (conveneOperationalActivityInfo != null)
		{
			int receiveRewardIndexes = (1 << _1) | conveneOperationalActivityInfo.ReceiveRewardIndexes;
			conveneOperationalActivityInfo.ReceiveRewardIndexes = receiveRewardIndexes;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024DDE(ulong _1, int _1)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024idE<ConveneOperationalActivityInfo>(_1);
		if (conveneOperationalActivityInfo != null)
		{
			conveneOperationalActivityInfo.PlayerContribution += _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024eDE(ulong _1)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024idE<ConveneOperationalActivityInfo>(_1);
		if (conveneOperationalActivityInfo != null)
		{
			conveneOperationalActivityInfo.PlayerContribution = 0;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024EDE(ulong _1, DateTime _1)
	{
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = _0024idE<FreeTenSelectOperationalActivityInfo>(_1);
		if (freeTenSelectOperationalActivityInfo != null)
		{
			freeTenSelectOperationalActivityInfo.SelectedTimes++;
			freeTenSelectOperationalActivityInfo.LastSelectDateTime = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024fDE(ulong _1)
	{
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = _0024idE<FreeTenSelectOperationalActivityInfo>(_1);
		if (freeTenSelectOperationalActivityInfo != null)
		{
			freeTenSelectOperationalActivityInfo.SelectedTimes = 0;
			freeTenSelectOperationalActivityInfo.LastSelectDateTime = DateTime.MinValue;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024FDE(int _1)
	{
		_0024Ysb.m_completedDisposableActivitiesConfIds.Add(_1);
		_0024Ysb._0024uGd();
	}

	public IEnumerable<int> _0024UdE()
	{
		return _0024Ysb.m_completedDisposableActivitiesConfIds;
	}

	public void _0024vdE(ulong _1, int _1, int _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024idE<SpringFestivalActivityInfo>(_1);
		if (springFestivalActivityInfo == null)
		{
			return;
		}
		Dictionary<int, List<int>> acceptedMissions = springFestivalActivityInfo.PrayerInfo.AcceptedMissions;
		if (acceptedMissions.ContainsKey(_1))
		{
			if (!acceptedMissions.get_Item(_1).Contains(_1))
			{
				acceptedMissions.get_Item(_1).Add(_1);
			}
		}
		else
		{
			acceptedMissions.Add(_1, new List<int> { _1 });
		}
		_0024Ysb._0024uGd();
	}

	public void _0024VdE(ulong _1, int _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024idE<SpringFestivalActivityInfo>(_1);
		if (springFestivalActivityInfo != null && springFestivalActivityInfo.DecorateHouseInfo.FestiveValue != _1)
		{
			springFestivalActivityInfo.DecorateHouseInfo.FestiveValue = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024wdE(ulong _1, int _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024idE<SpringFestivalActivityInfo>(_1);
		if (springFestivalActivityInfo != null && springFestivalActivityInfo.DecorateHouseInfo.FestiveLevel != _1)
		{
			springFestivalActivityInfo.DecorateHouseInfo.FestiveLevel = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024gDE(int _1, bool _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Ysb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase2) => operationalActivityInfoBase2.ActivityId == _1);
		if (operationalActivityInfoBase != null)
		{
			operationalActivityInfoBase.IsGMTLock = _1;
			_0024Ysb._0024uGd();
		}
	}

	public bool _0024GDE(int _1)
	{
		return _0024Ysb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.ActivityId == _1)?.IsGMTLock ?? false;
	}

	public void _0024hDE(ulong _1, int _1, bool _1, DateTime _1)
	{
		if (!(_0024idE(_1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == _1)
			{
				signInfo.IsActive = _1;
				signInfo.ActiveTime = _1;
				_0024Ysb._0024uGd();
				break;
			}
		}
	}

	public void _0024HDE(ulong _1, int _1, int _1, DateTime _1)
	{
		if (!(_0024idE(_1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == _1)
			{
				signInfo.SignedDays = _1;
				signInfo.LastSignTime = _1;
				_0024Ysb._0024uGd();
				break;
			}
		}
	}

	public void _0024iDE(ulong _1, int _1, int _1)
	{
		if (!(_0024idE(_1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == _1 && !signInfo.GetRewardsDays.Contains(_1))
			{
				signInfo.GetRewardsDays.Add(_1);
				_0024Ysb._0024uGd();
				break;
			}
		}
	}

	public void _0024IDE(ulong _1, int _1)
	{
		if (_0024idE(_1) is LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo && !linearGiftOperationalActivityInfo.BoughtItems.Contains(_1))
		{
			linearGiftOperationalActivityInfo.BoughtItems.Add(_1);
			_0024Ysb._0024uGd();
		}
	}

	public void _0024jDE(ulong _1, int _1, int _1)
	{
		if (_0024idE(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo)
		{
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = accumulateSelectCardActivityInfo.PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2) => accumulateSelectCardPhaseInfo2.PhaseId == _1);
			if (accumulateSelectCardPhaseInfo != null)
			{
				accumulateSelectCardPhaseInfo.PhaseSelectCardCount += _1;
				_0024Ysb._0024uGd();
			}
		}
	}

	public void _0024JDE(ulong _1, int _1, DateTime _1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = _0024Gtc(_1, _1);
		if (accumulateSelectCardPhaseInfo != null)
		{
			accumulateSelectCardPhaseInfo.PhaseLastSelectCardTime = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024kDE(ulong _1, int _1, bool _1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = _0024Gtc(_1, _1);
		if (accumulateSelectCardPhaseInfo != null)
		{
			accumulateSelectCardPhaseInfo.HasClaimedPhaseReward = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024KDE(ulong _1, int _1, bool _1 = false, int _1 = -1)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = _0024htc(_1, _1);
		if (accumulateSelectCardMilestoneInfo != null)
		{
			accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward = _1;
			accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex = _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024lDE(ulong _1)
	{
		if (!(_0024idE(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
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
		_0024Ysb._0024uGd();
	}

	public void _0024LDE(ulong _1, int _1)
	{
		if (_0024idE(_1) is SelectWishJewelryActivityInfo selectWishJewelryActivityInfo && _1 >= 0)
		{
			selectWishJewelryActivityInfo.UsedExtSelectTime += _1;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024mDE(ulong _1)
	{
		if (_0024idE(_1) is SelectWishJewelryActivityInfo { GiftItemsClaimed: false } selectWishJewelryActivityInfo)
		{
			selectWishJewelryActivityInfo.GiftItemsClaimed = true;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024MDE(ulong _1)
	{
		if (_0024idE(_1) is CharacterSkinReClaimActivityInfo { Claimed: false } characterSkinReClaimActivityInfo)
		{
			characterSkinReClaimActivityInfo.Claimed = true;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024PdE(ulong _1)
	{
		if (_0024idE(_1) is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo)
		{
			rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet = false;
			_0024Ysb._0024uGd();
		}
	}

	public void _0024qdE(ulong _1)
	{
		if (_0024idE(_1) is ShareOperationalActivityInfo shareOperationalActivityInfo)
		{
			shareOperationalActivityInfo.IsAlreadyShared = true;
			_0024Ysb._0024uGd();
		}
	}

	private TurntableOperationalActivityInfo _0024gtc(ulong _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024idE(_1);
		if (operationalActivityInfoBase == null)
		{
			return null;
		}
		return operationalActivityInfoBase as TurntableOperationalActivityInfo;
	}

	private AccumulateSelectCardPhaseInfo _0024Gtc(ulong _1, int _1)
	{
		if (!(_0024idE(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
		{
			return null;
		}
		return accumulateSelectCardActivityInfo.PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo) => accumulateSelectCardPhaseInfo.PhaseId == _1);
	}

	public AccumulateSelectCardMilestoneInfo _0024htc(ulong _1, int _1)
	{
		if (!(_0024idE(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
		{
			return null;
		}
		foreach (AccumulateSelectCardPhaseInfo phaseInfo in accumulateSelectCardActivityInfo.PhaseInfos)
		{
			foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in phaseInfo.MilestoneInfos)
			{
				if (milestoneInfo.MilestoneId == _1)
				{
					return milestoneInfo;
				}
			}
		}
		return null;
	}
}
