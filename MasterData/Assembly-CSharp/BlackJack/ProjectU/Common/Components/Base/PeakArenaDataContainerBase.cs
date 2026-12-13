using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PeakArenaDataContainerBase : IPeakArenaDataContainerBase
{
	protected PeakArenaDataSectionBase m_dsBase;

	public byte NextPVPLobbyBattleReportIndex
	{
		get
		{
			return m_dsBase.m_nextPVPLobbyBattleReportIndex;
		}
		set
		{
			m_dsBase.m_nextPVPLobbyBattleReportIndex = value;
			m_dsBase._0024scd();
		}
	}

	public byte NextBattleReportIndex
	{
		get
		{
			return m_dsBase.m_nextBattleReportIndex;
		}
		set
		{
			m_dsBase.m_nextBattleReportIndex = value;
			m_dsBase._0024scd();
		}
	}

	public GSPVPLobbyInfo _0024fxe()
	{
		if (m_dsBase.m_pvpLobbyInfo == null)
		{
			m_dsBase.m_pvpLobbyInfo = new GSPVPLobbyInfo();
			m_dsBase._0024scd();
		}
		return m_dsBase.m_pvpLobbyInfo;
	}

	public void _0024Fxe(int _1, List<int> _1, List<int> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			if (_1 == null)
			{
				_1 = new List<int>();
			}
			GSPVPLobbyInfo gSPVPLobbyInfo = _0024fxe();
			gSPVPLobbyInfo.TeamBoxInfos.set_Item(_1, new List<int>(_1));
			gSPVPLobbyInfo.TeamBoxReInforceIds.set_Item(_1, new List<int>(_1));
			m_dsBase._0024scd();
		}
	}

	public void _0024gxe(int _1)
	{
		m_dsBase.SelectedPVPLobbyIndex = _1;
		m_dsBase._0024scd();
	}

	public int _0024Gxe()
	{
		return m_dsBase.SelectedPVPLobbyIndex;
	}

	public List<PVPLobbyBattleReportInfo> _0024hxe()
	{
		return m_dsBase.m_pvpLobbyReport._0024Bnb();
	}

	public int _0024Hxe()
	{
		return m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Count;
	}

	public void _0024ixe(int _1, PVPLobbyBattleReportInfo _1)
	{
		UpdateCache<PVPLobbyBattleReportInfo> updateCache = m_dsBase.m_pvpLobbyReport._0024Anb(_1);
		m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Remove(updateCache.Data.InstanceId);
		m_dsBase.m_pvpLobbyReport._0024ZMb(_1, _1);
		m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Add(_1.InstanceId, _1);
		m_dsBase._0024scd();
	}

	public void _0024Ixe(PVPLobbyBattleReportInfo _1)
	{
		int value = m_dsBase.m_pvpLobbyReport._0024yMb(_1);
		m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Add(_1.InstanceId, value);
		m_dsBase._0024scd();
	}

	public void _0024jxe(ulong _1)
	{
		m_dsBase.m_pvpLobbyReport._0024Anb(m_dsBase.m_pvpLobbyInstanceId2CacheIndex.get_Item(_1)).Dirty = true;
		m_dsBase._0024scd();
	}

	public void _0024spc(PeakArenaDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024Jxe(PeakArenaPlayerInfo _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo = _1;
		m_dsBase._0024scd();
	}

	public PeakArenaPlayerInfo _0024kxe()
	{
		return m_dsBase.m_PeakArenaPlayerInfo;
	}

	public void _0024Kxe(PeakArenaSeasonInfo _1)
	{
		m_dsBase.m_PeakArenaSeasonInfo = _1;
		m_dsBase._0024scd();
	}

	public PeakArenaSeasonInfo _0024lxe()
	{
		return m_dsBase.m_PeakArenaSeasonInfo;
	}

	public IEnumerable<PeakArenaInfo> _0024Lxe()
	{
		return m_dsBase.m_peakArenaInfos.Values;
	}

	public PeakArenaInfo _0024mxe(int _1)
	{
		m_dsBase.m_peakArenaInfos.TryGetValue(_1, out var value);
		return value;
	}

	public bool _0024Mxe(int _1)
	{
		return m_dsBase.m_peakArenaInfos.ContainsKey(_1);
	}

	public void _0024nxe(PeakArenaInfo _1)
	{
		int seasonId = _1.SeasonId;
		if (!m_dsBase.m_peakArenaInfos.TryGetValue(seasonId, out var value))
		{
			value = new PeakArenaInfo
			{
				SeasonId = seasonId
			};
			m_dsBase.m_peakArenaInfos.set_Item(seasonId, value);
		}
		value.Grade = _1.Grade;
		value.Score = _1.Score;
		value.PlayOffRank = _1.PlayOffRank;
		value.Wins = _1.Wins;
		m_dsBase._0024scd();
	}

	public void _0024Nxe(int _1)
	{
		m_dsBase.SelectedPeakArenaIndex = _1;
		m_dsBase._0024scd();
	}

	public int _0024oxe()
	{
		return m_dsBase.SelectedPeakArenaIndex;
	}

	public void _0024Oxe(int _1)
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dsBase.m_PeakArenaSeasonInfo;
		if (peakArenaSeasonInfo != null)
		{
			peakArenaSeasonInfo.WeekFirstWinRewardStatus = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024pxe(int _1, int _1)
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dsBase.m_PeakArenaSeasonInfo;
		if (peakArenaSeasonInfo != null && peakArenaSeasonInfo.ReachGradeRewardAcquired != null)
		{
			int num = peakArenaSeasonInfo.ReachGradeRewardAcquired.IndexOf(_1);
			if (num >= 0)
			{
				peakArenaSeasonInfo.ReachGradeRewardAcquired.set_Item(num, _1);
				m_dsBase._0024scd();
			}
		}
	}

	public void _0024Pxe(DateTime _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingBannedTime = DateTime.MinValue;
			peakArenaPlayerInfo.MatchmakingPunishCountTime = DateTime.MinValue;
			peakArenaPlayerInfo.TodaysQuickLeavingCount = 0;
			peakArenaPlayerInfo.MatchmakingPunishWatchTime = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024qxe()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingPunishCountTime = DateTime.MinValue;
			peakArenaPlayerInfo.TodaysQuickLeavingCount = 0;
			m_dsBase._0024scd();
		}
	}

	public void _0024Qxe()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingPunishWatchTime = DateTime.MinValue;
			peakArenaPlayerInfo.MatchmakingPunishIndex = 0;
			m_dsBase._0024scd();
		}
	}

	public void _0024rxe(DateTime _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingBannedTime = _1;
			m_dsBase._0024scd();
		}
	}

	public PeakArenaBattleReportInfo _0024Rxe(ulong _1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			return null;
		}
		return m_dsBase.m_report._0024Anb(m_dsBase.m_instanceId2CacheIndex.get_Item(_1))?.Data;
	}

	public int _0024sxe()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public void _0024Sxe()
	{
		m_dsBase.m_report = new UpdateCacheList<PeakArenaBattleReportInfo>();
		m_dsBase.m_instanceId2CacheIndex.Clear();
		m_dsBase._0024scd();
	}

	public void _0024txe(int _1, PeakArenaBattleReportInfo _1)
	{
		UpdateCache<PeakArenaBattleReportInfo> updateCache = m_dsBase.m_report._0024Anb(_1);
		m_dsBase.m_instanceId2CacheIndex.Remove(updateCache.Data.InstanceId);
		m_dsBase.m_report._0024ZMb(_1, _1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, _1);
		m_dsBase._0024scd();
	}

	public void _0024Txe(PeakArenaBattleReportInfo _1)
	{
		int value = m_dsBase.m_report._0024yMb(_1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
		m_dsBase._0024scd();
	}

	public void _0024uxe(ulong _1)
	{
		m_dsBase.m_report._0024Anb(m_dsBase.m_instanceId2CacheIndex.get_Item(_1)).Dirty = true;
		m_dsBase._0024scd();
	}

	public int _0024Uxe()
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SharedBattleRecordTimes;
	}

	public void _0024vxe(int _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SharedBattleRecordTimes = _1;
		m_dsBase._0024scd();
	}

	public List<PeakArenaBattleReportInfo> _0024Vxe()
	{
		return m_dsBase.m_report._0024Bnb();
	}

	public void _0024wxe()
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.Clear();
		m_dsBase._0024scd();
	}

	public void _0024Wxe(List<int> _1, List<int> _1, List<int> _1, List<int> _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.AddRange(_1);
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.AddRange(_1);
		m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.AddRange(_1);
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIds.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIds.AddRange(_1);
		m_dsBase._0024scd();
	}

	public void _0024xxe(List<int> _1, List<int> _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.AddRange(_1);
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIdsOfPlus.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIdsOfPlus.AddRange(_1);
		m_dsBase._0024scd();
	}

	public void _0024Xxe(List<int> _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.AddRange(_1);
		m_dsBase._0024scd();
	}

	public bool _0024yxe(int _1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.IndexOf(_1) >= 0;
	}

	public bool _0024Yxe(int _1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.IndexOf(_1) >= 0;
	}

	public bool _0024zxe(int _1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.IndexOf(_1) >= 0;
	}

	public bool _0024Zxe(int _1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.IndexOf(_1) >= 0;
	}

	public void _0024aXe(List<int> _1, List<int> _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.AddRange(_1);
		m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.AddRange(_1);
		m_dsBase._0024scd();
	}

	public void _0024AXe(List<PeakArenaSelectedPublicBoxCharacterInfo> _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.RemoveAll((int num) => _1.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) => peakArenaSelectedPublicBoxCharacterInfo.CharInstance.m_charId == num) == null);
		m_dsBase.m_PeakArenaPlayerInfo.PublicBoxCharInfos.Clear();
		foreach (PeakArenaSelectedPublicBoxCharacterInfo item in _1)
		{
			m_dsBase.m_PeakArenaPlayerInfo.PublicBoxCharInfos.Add(item);
		}
		m_dsBase._0024scd();
	}

	public void _0024bXe(int _1, List<int> _1, List<int> _1)
	{
		PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo = _0024kxe().PublicBoxCharInfos.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo2) => peakArenaSelectedPublicBoxCharacterInfo2.CharInstance.m_charId == _1);
		if (peakArenaSelectedPublicBoxCharacterInfo != null)
		{
			CharInstanceInfo charInstance = peakArenaSelectedPublicBoxCharacterInfo.CharInstance;
			charInstance.m_selectedSkillIds.Clear();
			charInstance.m_selectedSkillIds.AddRange(_1);
			charInstance.m_selectedPassiveSkillIds.Clear();
			charInstance.m_selectedPassiveSkillIds.AddRange(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024BXe(int _1, List<int> _1, List<int> _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024kxe();
		if (peakArenaPlayerInfo != null)
		{
			if (!peakArenaPlayerInfo.PublicBoxCharCustomInfos.TryGetValue(_1, out var value))
			{
				value = new PeakArenaPublicBoxCharacterCustomInfo(_1);
				peakArenaPlayerInfo.PublicBoxCharCustomInfos.set_Item(value.CharId, value);
			}
			value.SelectedActiveSkillIds.Clear();
			value.SelectedActiveSkillIds.AddRange(_1);
			value.SelectedPassiveSkillIds.Clear();
			value.SelectedPassiveSkillIds.AddRange(_1);
			m_dsBase._0024scd();
		}
	}

	public PeakArenaPublicBoxCharacterCustomInfo _0024cXe(int _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024kxe();
		if (peakArenaPlayerInfo == null)
		{
			return null;
		}
		if (!peakArenaPlayerInfo.PublicBoxCharCustomInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024CXe(int _1, int _1)
	{
		if (!m_dsBase.m_PeakArenaSeasonInfo.HistoricalScoreInfos.ContainsKey(_1))
		{
			m_dsBase.m_PeakArenaSeasonInfo.HistoricalScoreInfos.Add(_1, _1);
			m_dsBase._0024scd();
		}
	}

	public void _0024dXe(int _1, int _1, string _1, int _1)
	{
		PeakArenaBetInfo betInfo = _0024lxe().BetInfo;
		betInfo.SeasonId = _1;
		betInfo._0024rJb(_1, _1, _1);
		m_dsBase._0024scd();
	}

	public void _0024DXe(int _1)
	{
		_0024lxe().BetInfo.TodayBuyJettonNums += _1;
		m_dsBase._0024scd();
	}

	public void _0024eXe(int _1)
	{
		PeakArenaBetInfo betInfo = _0024lxe().BetInfo;
		if (betInfo.JettonRoundMaiList.IndexOf(_1) < 0)
		{
			betInfo.JettonRoundMaiList.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024EXe(int _1)
	{
		if (_0024lxe().BetInfo._0024sJb(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public int _0024fXe()
	{
		return m_dsBase.m_PeakArenaPlayerInfo.UseProtectItemType;
	}

	public void _0024FXe(int _1)
	{
		if (m_dsBase.m_PeakArenaPlayerInfo.UseProtectItemType != _1)
		{
			m_dsBase.m_PeakArenaPlayerInfo.UseProtectItemType = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024gXe()
	{
		return m_dsBase.m_PeakArenaPlayerInfo.ActivityProtectItemCount;
	}

	public void _0024GXe(int _1)
	{
		if (_1 < 0)
		{
			_1 = 0;
		}
		if (m_dsBase.m_PeakArenaPlayerInfo.ActivityProtectItemCount != _1)
		{
			m_dsBase.m_PeakArenaPlayerInfo.ActivityProtectItemCount = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024hXe()
	{
		m_dsBase.m_PeakArenaSeasonInfo.ProtectItemUseCount++;
		m_dsBase._0024scd();
	}

	public void _0024HXe()
	{
		m_dsBase.m_PeakArenaSeasonInfo.SendSkinUnlockItemRecycleMail = true;
		m_dsBase._0024scd();
	}

	public void _0024iXe()
	{
		m_dsBase.m_PeakArenaSeasonInfo.PlusTaskCompensated = true;
		m_dsBase._0024scd();
	}

	public void _0024IXe()
	{
		m_dsBase.m_PeakArenaSeasonInfo.OldWorldTaskCompensated = true;
		m_dsBase._0024scd();
	}

	public void _0024jXe(List<int> _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.AddRange(_1);
		m_dsBase._0024scd();
	}

	public void _0024JXe(int _1, int _1, PeakArenaCharCategoryType _1, bool _1, Dictionary<PeakArenaBattleCharStatisticType, int> _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = _0024LXe(_1);
		if (peakArenaPlayerSeasonInfo == null)
		{
			return;
		}
		if (!peakArenaPlayerSeasonInfo.CharInfos.TryGetValue(_1, out var value))
		{
			value = new PeakArenaCharacterSeasonInfo
			{
				CharId = _1
			};
			peakArenaPlayerSeasonInfo.CharInfos.set_Item(value.CharId, value);
		}
		PeakArenaBattleHelper._0024Ckb(_1, PeakArenaStaticsQueryType.Statistic_BattleTotal, 1, value.StatisticDatas);
		if (_1)
		{
			PeakArenaBattleHelper._0024Ckb(_1, PeakArenaStaticsQueryType.Statistic_WinTotal, 1, value.StatisticDatas);
		}
		PeakArenaBattleHelper._0024ckb(_1, PeakArenaStaticsQueryType.Statistic_AttackDamageMax, _1.get_Item(PeakArenaBattleCharStatisticType.AttackDamage), value.StatisticDatas);
		PeakArenaBattleHelper._0024ckb(_1, PeakArenaStaticsQueryType.Statistic_DefendDamageMax, _1.get_Item(PeakArenaBattleCharStatisticType.DefendDamage), value.StatisticDatas);
		PeakArenaBattleHelper._0024ckb(_1, PeakArenaStaticsQueryType.Statistic_HpMax, _1.get_Item(PeakArenaBattleCharStatisticType.Hp), value.StatisticDatas);
		switch (_1)
		{
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
			PeakArenaBattleHelper._0024ckb(_1, PeakArenaStaticsQueryType.Statistic_KillMax, _1.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024Ckb(_1, PeakArenaStaticsQueryType.Statistic_KillTotal, _1.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
			PeakArenaBattleHelper._0024ckb(_1, PeakArenaStaticsQueryType.Statistic_DefendMax, _1.get_Item(PeakArenaBattleCharStatisticType.DefendNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024Ckb(_1, PeakArenaStaticsQueryType.Statistic_DefendTotal, _1.get_Item(PeakArenaBattleCharStatisticType.DefendNum), value.StatisticDatas);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
			PeakArenaBattleHelper._0024ckb(_1, PeakArenaStaticsQueryType.Statistic_HealMax, _1.get_Item(PeakArenaBattleCharStatisticType.HealNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024Ckb(_1, PeakArenaStaticsQueryType.Statistic_HealTotal, _1.get_Item(PeakArenaBattleCharStatisticType.HealNum), value.StatisticDatas);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
			PeakArenaBattleHelper._0024ckb(_1, PeakArenaStaticsQueryType.Statistic_KillMax, _1.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024Ckb(_1, PeakArenaStaticsQueryType.Statistic_KillTotal, _1.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			break;
		}
		if (_1)
		{
			if (!m_dsBase.m_charTotalInfos.TryGetValue(_1, out var value2))
			{
				value2 = new PeakArenaCharacterTotalInfo
				{
					CharId = _1
				};
				m_dsBase.m_charTotalInfos.set_Item(_1, value2);
			}
			PeakArenaBattleHelper._0024Dkb(_1, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleNum, 1, value2.EliteStatisticDatas);
			if (_1)
			{
				PeakArenaBattleHelper._0024Dkb(_1, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleWinNum, 1, value2.EliteStatisticDatas);
			}
			switch (_1)
			{
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
				PeakArenaBattleHelper._0024Dkb(_1, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalKillNum, _1.get_Item(PeakArenaBattleCharStatisticType.KillNum), value2.EliteStatisticDatas);
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
				PeakArenaBattleHelper._0024Dkb(_1, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalDefendNum, _1.get_Item(PeakArenaBattleCharStatisticType.DefendNum), value2.EliteStatisticDatas);
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
				PeakArenaBattleHelper._0024Dkb(_1, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalHealNum, _1.get_Item(PeakArenaBattleCharStatisticType.HealNum), value2.EliteStatisticDatas);
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
				PeakArenaBattleHelper._0024Dkb(_1, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalKillNum, _1.get_Item(PeakArenaBattleCharStatisticType.KillNum), value2.EliteStatisticDatas);
				break;
			}
		}
		m_dsBase._0024scd();
	}

	public void _0024kXe(int _1, int _1, int _1, bool _1)
	{
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = _0024LXe(_1);
		if (peakArenaPlayerSeasonInfo == null)
		{
			return;
		}
		if (!peakArenaPlayerSeasonInfo.MapInfos.TryGetValue(_1, out var value))
		{
			value = new PeakArenaBattleMapInfo
			{
				MapId = _1
			};
			peakArenaPlayerSeasonInfo.MapInfos.set_Item(_1, value);
		}
		_0024Spc(value, _1);
		peakArenaPlayerSeasonInfo.TotalBattles++;
		if (_1)
		{
			peakArenaPlayerSeasonInfo.Wins++;
			peakArenaPlayerSeasonInfo.WinStreaks++;
			if (peakArenaPlayerSeasonInfo.WinStreaks > peakArenaPlayerSeasonInfo.WinStreakMax)
			{
				peakArenaPlayerSeasonInfo.WinStreakMax = peakArenaPlayerSeasonInfo.WinStreaks;
			}
		}
		else
		{
			peakArenaPlayerSeasonInfo.WinStreaks = 0;
		}
		PeakArenaAchieveInfo peakArenaAchieveInfo = _0024oXe();
		if (!peakArenaAchieveInfo.GradeDatInfos.TryGetValue(_1, out var value2))
		{
			value2 = new PeakArenaAchieveGradeDataInfo
			{
				Grade = _1
			};
			peakArenaAchieveInfo.GradeDatInfos.set_Item(_1, value2);
		}
		if (_1)
		{
			value2.FailStreak = 0;
			value2.WinStreak++;
			if (value2.WinStreak > value2.WinStreakMax)
			{
				value2.WinStreakMax = value2.WinStreak;
			}
			for (int num = _1 - 1; num >= 1; num--)
			{
				if (peakArenaAchieveInfo.GradeDatInfos.TryGetValue(num, out var value3))
				{
					value3.FailStreak = 0;
					value3.WinStreak++;
					if (value3.WinStreak > value3.WinStreakMax)
					{
						value3.WinStreakMax = value3.WinStreak;
					}
				}
			}
		}
		else
		{
			value2.WinStreak = 0;
			value2.FailStreak++;
			if (value2.FailStreak > value2.FailStreakMax)
			{
				value2.FailStreakMax = value2.FailStreak;
			}
			for (int num2 = _1 - 1; num2 >= 1; num2--)
			{
				if (peakArenaAchieveInfo.GradeDatInfos.TryGetValue(num2, out var value4))
				{
					value4.WinStreak = 0;
					value4.FailStreak++;
					if (value4.FailStreak > value4.FailStreakMax)
					{
						value4.FailStreakMax = value4.FailStreak;
					}
				}
			}
		}
		m_dsBase._0024scd();
	}

	private void _0024Spc(PeakArenaBattleMapInfo _1, bool _1)
	{
		if (_1 != null)
		{
			_1.BattleNum++;
			if (_1)
			{
				_1.WinNum++;
			}
		}
	}

	public int _0024KXe(int _1, int _1, int _1, int _1)
	{
		if (!m_dsBase.m_charTotalInfos.TryGetValue(_1, out var value))
		{
			value = new PeakArenaCharacterTotalInfo
			{
				CharId = _1
			};
			m_dsBase.m_charTotalInfos.set_Item(_1, value);
		}
		value.EliteTaskRewards.set_Item(_1, _1);
		value.ElitePoints += _1;
		m_dsBase._0024scd();
		return value.ElitePoints;
	}

	public bool _0024lXe(int _1)
	{
		return m_dsBase.m_peakArenaHisInfos.ContainsKey(_1);
	}

	public PeakArenaPlayerSeasonInfo _0024LXe(int _1)
	{
		m_dsBase.m_peakArenaHisInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024mXe(int _1, PeakArenaInfo _1)
	{
		if (_1 != null && _1 > 0)
		{
			if (!m_dsBase.m_peakArenaHisInfos.TryGetValue(_1, out var value))
			{
				value = new PeakArenaPlayerSeasonInfo
				{
					SeasonId = _1
				};
				m_dsBase.m_peakArenaHisInfos.set_Item(_1, value);
			}
			value.Grade = _1.Grade;
			value.Score = _1.Score;
			value.PlayOffRank = _1.PlayOffRank;
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024MXe()
	{
		return m_dsBase.m_peakArenaHisInfos.Values;
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024nXe()
	{
		return m_dsBase.m_charTotalInfos.Values;
	}

	public PeakArenaCharacterTotalInfo _0024NXe(int _1)
	{
		m_dsBase.m_charTotalInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024qXe(int _1, int _1)
	{
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = _0024NXe(_1);
		if (peakArenaCharacterTotalInfo == null)
		{
			peakArenaCharacterTotalInfo = new PeakArenaCharacterTotalInfo
			{
				CharId = _1
			};
			m_dsBase.m_charTotalInfos.set_Item(_1, peakArenaCharacterTotalInfo);
		}
		peakArenaCharacterTotalInfo.ElitePoints = _1;
		m_dsBase._0024scd();
	}

	public void _0024QXe(int _1)
	{
		m_dsBase.m_achieveInfo = new PeakArenaAchieveInfo();
		m_dsBase.m_charTotalInfos.Clear();
		m_dsBase.m_peakArenaHisInfos.Remove(_1);
		m_dsBase._0024scd();
	}

	public PeakArenaAchieveInfo _0024oXe()
	{
		return m_dsBase.m_achieveInfo;
	}

	public void _0024OXe(int _1, int _1)
	{
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = _0024NXe(_1);
		if (peakArenaCharacterTotalInfo != null)
		{
			peakArenaCharacterTotalInfo.UnlockBloodTitleId = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024pXe(int _1)
	{
		if (m_dsBase.m_achieveInfo != null && _1 > 0 && !m_dsBase.m_achieveInfo.UnlockAchIds.Contains(_1))
		{
			m_dsBase.m_achieveInfo.UnlockAchIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024PXe(List<int> _1)
	{
		if (m_dsBase.m_achieveInfo != null && _1 != null && _1.Count != 0)
		{
			m_dsBase.m_achieveInfo.AchieveTagIds.Clear();
			m_dsBase.m_achieveInfo.AchieveTagIds.AddRange(_1);
			m_dsBase._0024scd();
		}
	}
}
