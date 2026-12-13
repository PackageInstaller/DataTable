using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OperationalActivityDataContainerBase : IOperationalActivityDataContainerBase
{
	private OperationalActivityDataSectionBase _0024cPb;

	public virtual void _0024Exe(OperationalActivityDataSectionBase _1)
	{
		_0024cPb = _1;
	}

	public OperationalActivityInfoBase _0024Zwe(ulong _1)
	{
		return _0024cPb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.InstanceId == _1);
	}

	public T _0024Zwe<T>(ulong _1) where T : OperationalActivityInfoBase
	{
		return _0024cPb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.InstanceId == _1) as T;
	}

	public bool _0024aWe(OperationalActivityInfoBase _1)
	{
		_0024cPb.m_operationalActivityInfos.Add(_1);
		_0024cPb._0024scd();
		return true;
	}

	public bool _0024AWe(ulong _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase == null)
		{
			return false;
		}
		_0024cPb.m_operationalActivityInfos.Remove(operationalActivityInfoBase);
		_0024cPb._0024scd();
		return true;
	}

	public List<OperationalActivityInfoBase> _0024bWe()
	{
		return _0024cPb.m_operationalActivityInfos;
	}

	public void _0024BWe(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationShowTime != _1)
		{
			operationalActivityInfoBase.OperationShowTime = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024cWe(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationStartTime != _1)
		{
			operationalActivityInfoBase.OperationStartTime = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024CWe(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.OperationEndTime != _1)
		{
			operationalActivityInfoBase.OperationEndTime = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024dWe(ulong _1, DateTime _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.GainRewardEndTime != _1)
		{
			operationalActivityInfoBase.GainRewardEndTime = _1;
			_0024cPb._0024scd();
		}
	}

	public bool _0024DWe(ulong _1, ulong _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null)
		{
			operationalActivityInfoBase.InstanceId = _1;
			_0024cPb._0024scd();
			return true;
		}
		return false;
	}

	public void _0024eWe(ulong _1, OperationalActivityEventTriggerStatus _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase.TriggerStatus != _1)
		{
			operationalActivityInfoBase.TriggerStatus = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024EWe(ulong _1, int _1, int _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = (operationalActivityInfoBase as MissionOperationalActivityInfo).Missions.get_Item(_1);
			if (operationalActivityEmbedMission.Progress != _1)
			{
				operationalActivityEmbedMission.Progress = _1;
				_0024cPb._0024scd();
			}
		}
	}

	public void _0024fWe(ulong _1, int _1, OperationalActivityMissionStatus _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase != null && operationalActivityInfoBase is MissionOperationalActivityInfo missionOperationalActivityInfo && _1 < missionOperationalActivityInfo.Missions.Count)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = missionOperationalActivityInfo.Missions.get_Item(_1);
			if (operationalActivityEmbedMission.Status != _1)
			{
				operationalActivityEmbedMission.Status = _1;
				_0024cPb._0024scd();
			}
		}
	}

	public void _0024FWe(ulong _1)
	{
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = _0024mpc(_1);
		if (turntableOperationalActivityInfo != null)
		{
			turntableOperationalActivityInfo.AccLotteryTimes++;
			_0024cPb._0024scd();
		}
	}

	public void _0024gWe(ulong _1, int _1)
	{
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = _0024mpc(_1);
		if (turntableOperationalActivityInfo != null)
		{
			turntableOperationalActivityInfo.RewardIds.Add(_1);
			_0024cPb._0024scd();
		}
	}

	public void _0024GWe(ulong _1, RechargeBenefitLinkInfo _1)
	{
		if (_0024Zwe(_1) is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo)
		{
			rechargeBenefitOperationActivityInfo.LinkInfo = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024iWe(bool _1)
	{
		_0024cPb.m_isBackFlowClosed = _1;
	}

	public bool _0024IWe()
	{
		return _0024cPb.m_isBackFlowClosed;
	}

	public void _0024jWe(ulong _1, BackFlowActivityInfo _1)
	{
		if (_0024Zwe(_1) is BackFlowOperationalActivityInfo backFlowOperationalActivityInfo)
		{
			backFlowOperationalActivityInfo.BackFlowInfo = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024JWe(ulong _1, DateTime _1)
	{
		BackFlowOperationalActivityInfo backFlowOperationalActivityInfo = _0024Zwe<BackFlowOperationalActivityInfo>(_1);
		if (backFlowOperationalActivityInfo != null && backFlowOperationalActivityInfo.BackFlowInfo != null)
		{
			backFlowOperationalActivityInfo.BackFlowInfo.LoginDays++;
			backFlowOperationalActivityInfo.BackFlowInfo.LastLoginDate = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024kWe(ulong _1, int _1, bool _1)
	{
		if (!(_0024Zwe(_1) is BackFlowOperationalActivityInfo { BackFlowInfo: not null } backFlowOperationalActivityInfo))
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
		_0024cPb._0024scd();
	}

	public void _0024KWe(ulong _1, int _1)
	{
		if (_0024Zwe(_1) is BackFlowOperationalActivityInfo { BackFlowInfo: not null } backFlowOperationalActivityInfo)
		{
			if (backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim != null && _1 > 0 && _1 <= backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.Count)
			{
				backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.set_Item(_1 - 1, 1);
			}
			_0024cPb._0024scd();
		}
	}

	public void _0024lWe(int _1)
	{
		Dictionary<int, ConfigDataBackFlowActivity> collection = ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity();
		OperationalActivityInfoBase operationalActivityInfoBase = _0024bWe().Find((OperationalActivityInfoBase operationalActivityInfoBase2) =>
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
			_0024cPb._0024scd();
		}
	}

	public void _0024LWe(ulong _1, bool _1)
	{
		foreach (OperationalActivityInfoBase item in _0024bWe())
		{
			if (item.InstanceId == _1)
			{
				item.IsOpen = _1;
				DebugUtility._0024Odb("SetOperationActivityOpenStatus: InsId={0} Status Change to {1}", _1, _1);
				_0024cPb._0024scd();
				return;
			}
		}
		DebugUtility._0024Odb("SetOperationActivityOpenStatus: InsId={0}, not Found", _1);
	}

	public void _0024oWe(ulong _1, bool _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024Zwe<SpringFestivalActivityInfo>(_1);
		if (springFestivalActivityInfo != null && _1 != springFestivalActivityInfo.PrayerInfo.IsPrayerBoxRewarded)
		{
			springFestivalActivityInfo.PrayerInfo.IsPrayerBoxRewarded = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024OWe(ulong _1, int _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024Zwe<LionDanceInfo>(_1);
		if (lionDanceInfo != null)
		{
			LionDanceSongInfo lionDanceSongInfo = lionDanceInfo.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo2) => lionDanceSongInfo2.SongConfId == _1);
			if (lionDanceSongInfo == null)
			{
				DebugUtility._0024Pdb("UpdateSongHighestScore update failed not found song, songConfId={0}", _1);
			}
			else if (lionDanceSongInfo.HighestScore != _1)
			{
				lionDanceSongInfo.HighestScore = _1;
				_0024cPb._0024scd();
			}
		}
	}

	public void _0024pWe(ulong _1, int _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024Zwe<LionDanceInfo>(_1);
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
			_0024cPb._0024scd();
		}
	}

	public void _0024PWe(ulong _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024Zwe<LionDanceInfo>(_1);
		if (lionDanceInfo != null && _1 != lionDanceInfo.TodayLionDanceTimes)
		{
			lionDanceInfo.TodayLionDanceTimes = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024qWe(ulong _1, int _1)
	{
		LionDanceInfo lionDanceInfo = _0024Zwe<LionDanceInfo>(_1);
		if (lionDanceInfo != null && _1 != lionDanceInfo.AccumulateCompletedCount)
		{
			lionDanceInfo.AccumulateCompletedCount = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024QWe(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024Zwe<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && makeMoneyInfo.HighestScore != _1)
		{
			makeMoneyInfo.HighestScore = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024rWe(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024Zwe<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && makeMoneyInfo.Level != _1)
		{
			makeMoneyInfo.Level = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024RWe(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024Zwe<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && makeMoneyInfo.Exp != _1)
		{
			makeMoneyInfo.Exp = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024sWe(ulong _1, Dictionary<int, int> _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024Zwe<MakeMoneyInfo>(_1);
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
		_0024cPb._0024scd();
	}

	public void _0024SWe(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024Zwe<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && _1 != makeMoneyInfo.TodayMakeMoneyTimes)
		{
			makeMoneyInfo.TodayMakeMoneyTimes = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024tWe(ulong _1, int _1)
	{
		MakeMoneyInfo makeMoneyInfo = _0024Zwe<MakeMoneyInfo>(_1);
		if (makeMoneyInfo != null && _1 != makeMoneyInfo.AccumulateCompletedCount)
		{
			makeMoneyInfo.AccumulateCompletedCount = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024TWe(ulong _1, int _1, int _1)
	{
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = _0024Zwe<EnchantmentScrollSelectActivityInfo>(_1);
		if (enchantmentScrollSelectActivityInfo != null && enchantmentScrollSelectActivityInfo.SelectTimes + _1 >= 0)
		{
			enchantmentScrollSelectActivityInfo.FreeTimes += _1;
			enchantmentScrollSelectActivityInfo.SelectTimes += _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024uWe(ulong _1, int _1)
	{
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = _0024Zwe<EnchantmentScrollSelectActivityInfo>(_1);
		if (enchantmentScrollSelectActivityInfo != null)
		{
			enchantmentScrollSelectActivityInfo.SelectTimesRewardIndexes.Add(_1);
			_0024cPb._0024scd();
		}
	}

	public void _0024UWe(ulong _1, int _1)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024Zwe<ConveneOperationalActivityInfo>(_1);
		if (conveneOperationalActivityInfo != null)
		{
			int receiveRewardIndexes = (1 << _1) | conveneOperationalActivityInfo.ReceiveRewardIndexes;
			conveneOperationalActivityInfo.ReceiveRewardIndexes = receiveRewardIndexes;
			_0024cPb._0024scd();
		}
	}

	public void _0024vWe(ulong _1, int _1)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024Zwe<ConveneOperationalActivityInfo>(_1);
		if (conveneOperationalActivityInfo != null)
		{
			conveneOperationalActivityInfo.PlayerContribution += _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024VWe(ulong _1)
	{
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _0024Zwe<ConveneOperationalActivityInfo>(_1);
		if (conveneOperationalActivityInfo != null)
		{
			conveneOperationalActivityInfo.PlayerContribution = 0;
			_0024cPb._0024scd();
		}
	}

	public void _0024wWe(ulong _1, DateTime _1)
	{
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = _0024Zwe<FreeTenSelectOperationalActivityInfo>(_1);
		if (freeTenSelectOperationalActivityInfo != null)
		{
			freeTenSelectOperationalActivityInfo.SelectedTimes++;
			freeTenSelectOperationalActivityInfo.LastSelectDateTime = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024WWe(ulong _1)
	{
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = _0024Zwe<FreeTenSelectOperationalActivityInfo>(_1);
		if (freeTenSelectOperationalActivityInfo != null)
		{
			freeTenSelectOperationalActivityInfo.SelectedTimes = 0;
			freeTenSelectOperationalActivityInfo.LastSelectDateTime = DateTime.MinValue;
			_0024cPb._0024scd();
		}
	}

	public void _0024xWe(int _1)
	{
		_0024cPb.m_completedDisposableActivitiesConfIds.Add(_1);
		_0024cPb._0024scd();
	}

	public IEnumerable<int> _0024mWe()
	{
		return _0024cPb.m_completedDisposableActivitiesConfIds;
	}

	public void _0024MWe(ulong _1, int _1, int _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024Zwe<SpringFestivalActivityInfo>(_1);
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
		_0024cPb._0024scd();
	}

	public void _0024nWe(ulong _1, int _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024Zwe<SpringFestivalActivityInfo>(_1);
		if (springFestivalActivityInfo != null && springFestivalActivityInfo.DecorateHouseInfo.FestiveValue != _1)
		{
			springFestivalActivityInfo.DecorateHouseInfo.FestiveValue = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024NWe(ulong _1, int _1)
	{
		SpringFestivalActivityInfo springFestivalActivityInfo = _0024Zwe<SpringFestivalActivityInfo>(_1);
		if (springFestivalActivityInfo != null && springFestivalActivityInfo.DecorateHouseInfo.FestiveLevel != _1)
		{
			springFestivalActivityInfo.DecorateHouseInfo.FestiveLevel = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024XWe(int _1, bool _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024cPb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase2) => operationalActivityInfoBase2.ActivityId == _1);
		if (operationalActivityInfoBase != null)
		{
			operationalActivityInfoBase.IsGMTLock = _1;
			_0024cPb._0024scd();
		}
	}

	public bool _0024yWe(int _1)
	{
		return _0024cPb.m_operationalActivityInfos.Find((OperationalActivityInfoBase operationalActivityInfoBase) => operationalActivityInfoBase.ActivityId == _1)?.IsGMTLock ?? false;
	}

	public void _0024YWe(ulong _1, int _1, bool _1, DateTime _1)
	{
		if (!(_0024Zwe(_1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == _1)
			{
				signInfo.IsActive = _1;
				signInfo.ActiveTime = _1;
				_0024cPb._0024scd();
				break;
			}
		}
	}

	public void _0024zWe(ulong _1, int _1, int _1, DateTime _1)
	{
		if (!(_0024Zwe(_1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == _1)
			{
				signInfo.SignedDays = _1;
				signInfo.LastSignTime = _1;
				_0024cPb._0024scd();
				break;
			}
		}
	}

	public void _0024ZWe(ulong _1, int _1, int _1)
	{
		if (!(_0024Zwe(_1) is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
		{
			return;
		}
		foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
		{
			if (signInfo.Id == _1 && !signInfo.GetRewardsDays.Contains(_1))
			{
				signInfo.GetRewardsDays.Add(_1);
				_0024cPb._0024scd();
				break;
			}
		}
	}

	public void _0024axe(ulong _1, int _1)
	{
		if (_0024Zwe(_1) is LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo && !linearGiftOperationalActivityInfo.BoughtItems.Contains(_1))
		{
			linearGiftOperationalActivityInfo.BoughtItems.Add(_1);
			_0024cPb._0024scd();
		}
	}

	public void _0024Axe(ulong _1, int _1, int _1)
	{
		if (_0024Zwe(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo)
		{
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = accumulateSelectCardActivityInfo.PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2) => accumulateSelectCardPhaseInfo2.PhaseId == _1);
			if (accumulateSelectCardPhaseInfo != null)
			{
				accumulateSelectCardPhaseInfo.PhaseSelectCardCount += _1;
				_0024cPb._0024scd();
			}
		}
	}

	public void _0024bxe(ulong _1, int _1, DateTime _1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = _0024Mpc(_1, _1);
		if (accumulateSelectCardPhaseInfo != null)
		{
			accumulateSelectCardPhaseInfo.PhaseLastSelectCardTime = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024Bxe(ulong _1, int _1, bool _1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = _0024Mpc(_1, _1);
		if (accumulateSelectCardPhaseInfo != null)
		{
			accumulateSelectCardPhaseInfo.HasClaimedPhaseReward = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024cxe(ulong _1, int _1, bool _1 = false, int _1 = -1)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = _0024npc(_1, _1);
		if (accumulateSelectCardMilestoneInfo != null)
		{
			accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward = _1;
			accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex = _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024Cxe(ulong _1)
	{
		if (!(_0024Zwe(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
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
		_0024cPb._0024scd();
	}

	public void _0024dxe(ulong _1, int _1)
	{
		if (_0024Zwe(_1) is SelectWishJewelryActivityInfo selectWishJewelryActivityInfo && _1 >= 0)
		{
			selectWishJewelryActivityInfo.UsedExtSelectTime += _1;
			_0024cPb._0024scd();
		}
	}

	public void _0024Dxe(ulong _1)
	{
		if (_0024Zwe(_1) is SelectWishJewelryActivityInfo { GiftItemsClaimed: false } selectWishJewelryActivityInfo)
		{
			selectWishJewelryActivityInfo.GiftItemsClaimed = true;
			_0024cPb._0024scd();
		}
	}

	public void _0024exe(ulong _1)
	{
		if (_0024Zwe(_1) is CharacterSkinReClaimActivityInfo { Claimed: false } characterSkinReClaimActivityInfo)
		{
			characterSkinReClaimActivityInfo.Claimed = true;
			_0024cPb._0024scd();
		}
	}

	public void _0024hWe(ulong _1)
	{
		if (_0024Zwe(_1) is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo)
		{
			rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet = false;
			_0024cPb._0024scd();
		}
	}

	public void _0024HWe(ulong _1)
	{
		if (_0024Zwe(_1) is ShareOperationalActivityInfo shareOperationalActivityInfo)
		{
			shareOperationalActivityInfo.IsAlreadyShared = true;
			_0024cPb._0024scd();
		}
	}

	private TurntableOperationalActivityInfo _0024mpc(ulong _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = _0024Zwe(_1);
		if (operationalActivityInfoBase == null)
		{
			return null;
		}
		return operationalActivityInfoBase as TurntableOperationalActivityInfo;
	}

	private AccumulateSelectCardPhaseInfo _0024Mpc(ulong _1, int _1)
	{
		if (!(_0024Zwe(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
		{
			return null;
		}
		return accumulateSelectCardActivityInfo.PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo) => accumulateSelectCardPhaseInfo.PhaseId == _1);
	}

	public AccumulateSelectCardMilestoneInfo _0024npc(ulong _1, int _1)
	{
		if (!(_0024Zwe(_1) is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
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
