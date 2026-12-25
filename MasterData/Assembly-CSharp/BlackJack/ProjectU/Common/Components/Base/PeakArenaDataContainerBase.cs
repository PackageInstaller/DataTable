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
			m_dsBase._0024wHd();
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
			m_dsBase._0024wHd();
		}
	}

	public GSPVPLobbyInfo _0024efE()
	{
		if (m_dsBase.m_pvpLobbyInfo == null)
		{
			m_dsBase.m_pvpLobbyInfo = new GSPVPLobbyInfo();
			m_dsBase._0024wHd();
		}
		return m_dsBase.m_pvpLobbyInfo;
	}

	public void _0024EfE(int p1, List<int> p2, List<int> p3)
	{
		if (p2 != null && p2.Count != 0)
		{
			if (p3 == null)
			{
				p3 = new List<int>();
			}
			GSPVPLobbyInfo gSPVPLobbyInfo = _0024efE();
			gSPVPLobbyInfo.TeamBoxInfos.set_Item(p1, new List<int>(p2));
			gSPVPLobbyInfo.TeamBoxReInforceIds.set_Item(p1, new List<int>(p3));
			m_dsBase._0024wHd();
		}
	}

	public void _0024ffE(int p1)
	{
		m_dsBase.SelectedPVPLobbyIndex = p1;
		m_dsBase._0024wHd();
	}

	public int _0024FfE()
	{
		return m_dsBase.SelectedPVPLobbyIndex;
	}

	public List<PVPLobbyBattleReportInfo> _0024gfE()
	{
		return m_dsBase.m_pvpLobbyReport._0024lNb();
	}

	public int _0024GfE()
	{
		return m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Count;
	}

	public void _0024hfE(int p1, PVPLobbyBattleReportInfo p2)
	{
		UpdateCache<PVPLobbyBattleReportInfo> updateCache = m_dsBase.m_pvpLobbyReport._0024kNb(p1);
		m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Remove(updateCache.Data.InstanceId);
		m_dsBase.m_pvpLobbyReport._0024jNb(p1, p2);
		m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Add(p2.InstanceId, p1);
		m_dsBase._0024wHd();
	}

	public void _0024HfE(PVPLobbyBattleReportInfo p1)
	{
		int value = m_dsBase.m_pvpLobbyReport._0024HNb(p1);
		m_dsBase.m_pvpLobbyInstanceId2CacheIndex.Add(p1.InstanceId, value);
		m_dsBase._0024wHd();
	}

	public void _0024ifE(ulong p1)
	{
		m_dsBase.m_pvpLobbyReport._0024kNb(m_dsBase.m_pvpLobbyInstanceId2CacheIndex.get_Item(p1)).Dirty = true;
		m_dsBase._0024wHd();
	}

	public void _0024Guc(PeakArenaDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024IfE(PeakArenaPlayerInfo p1)
	{
		m_dsBase.m_PeakArenaPlayerInfo = p1;
		m_dsBase._0024wHd();
	}

	public PeakArenaPlayerInfo _0024jfE()
	{
		return m_dsBase.m_PeakArenaPlayerInfo;
	}

	public void _0024JfE(PeakArenaSeasonInfo p1)
	{
		m_dsBase.m_PeakArenaSeasonInfo = p1;
		m_dsBase._0024wHd();
	}

	public PeakArenaSeasonInfo _0024kfE()
	{
		return m_dsBase.m_PeakArenaSeasonInfo;
	}

	public IEnumerable<PeakArenaInfo> _0024KfE()
	{
		return m_dsBase.m_peakArenaInfos.Values;
	}

	public PeakArenaInfo _0024lfE(int p1)
	{
		m_dsBase.m_peakArenaInfos.TryGetValue(p1, out var value);
		return value;
	}

	public bool _0024LfE(int p1)
	{
		return m_dsBase.m_peakArenaInfos.ContainsKey(p1);
	}

	public void _0024mfE(PeakArenaInfo p1)
	{
		int seasonId = p1.SeasonId;
		if (!m_dsBase.m_peakArenaInfos.TryGetValue(seasonId, out var value))
		{
			value = new PeakArenaInfo
			{
				SeasonId = seasonId
			};
			m_dsBase.m_peakArenaInfos.set_Item(seasonId, value);
		}
		value.Grade = p1.Grade;
		value.Score = p1.Score;
		value.PlayOffRank = p1.PlayOffRank;
		value.Wins = p1.Wins;
		m_dsBase._0024wHd();
	}

	public void _0024MfE(int p1)
	{
		m_dsBase.SelectedPeakArenaIndex = p1;
		m_dsBase._0024wHd();
	}

	public int _0024nfE()
	{
		return m_dsBase.SelectedPeakArenaIndex;
	}

	public void _0024NfE(int p1)
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dsBase.m_PeakArenaSeasonInfo;
		if (peakArenaSeasonInfo != null)
		{
			peakArenaSeasonInfo.WeekFirstWinRewardStatus = p1;
			m_dsBase._0024wHd();
		}
	}

	public void _0024ofE(int p1, int p2)
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dsBase.m_PeakArenaSeasonInfo;
		if (peakArenaSeasonInfo != null && peakArenaSeasonInfo.ReachGradeRewardAcquired != null)
		{
			int num = peakArenaSeasonInfo.ReachGradeRewardAcquired.IndexOf(p1);
			if (num >= 0)
			{
				peakArenaSeasonInfo.ReachGradeRewardAcquired.set_Item(num, p2);
				m_dsBase._0024wHd();
			}
		}
	}

	public void _0024OfE(DateTime p1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingBannedTime = DateTime.MinValue;
			peakArenaPlayerInfo.MatchmakingPunishCountTime = DateTime.MinValue;
			peakArenaPlayerInfo.TodaysQuickLeavingCount = 0;
			peakArenaPlayerInfo.MatchmakingPunishWatchTime = p1;
			m_dsBase._0024wHd();
		}
	}

	public void _0024pfE()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingPunishCountTime = DateTime.MinValue;
			peakArenaPlayerInfo.TodaysQuickLeavingCount = 0;
			m_dsBase._0024wHd();
		}
	}

	public void _0024PfE()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingPunishWatchTime = DateTime.MinValue;
			peakArenaPlayerInfo.MatchmakingPunishIndex = 0;
			m_dsBase._0024wHd();
		}
	}

	public void _0024qfE(DateTime p1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dsBase.m_PeakArenaPlayerInfo;
		if (peakArenaPlayerInfo != null)
		{
			peakArenaPlayerInfo.MatchmakingBannedTime = p1;
			m_dsBase._0024wHd();
		}
	}

	public PeakArenaBattleReportInfo _0024QfE(ulong p1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.ContainsKey(p1))
		{
			return null;
		}
		return m_dsBase.m_report._0024kNb(m_dsBase.m_instanceId2CacheIndex.get_Item(p1))?.Data;
	}

	public int _0024rfE()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public void _0024RfE()
	{
		m_dsBase.m_report = new UpdateCacheList<PeakArenaBattleReportInfo>();
		m_dsBase.m_instanceId2CacheIndex.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024sfE(int p1, PeakArenaBattleReportInfo p2)
	{
		UpdateCache<PeakArenaBattleReportInfo> updateCache = m_dsBase.m_report._0024kNb(p1);
		m_dsBase.m_instanceId2CacheIndex.Remove(updateCache.Data.InstanceId);
		m_dsBase.m_report._0024jNb(p1, p2);
		m_dsBase.m_instanceId2CacheIndex.Add(p2.InstanceId, p1);
		m_dsBase._0024wHd();
	}

	public void _0024SfE(PeakArenaBattleReportInfo p1)
	{
		int value = m_dsBase.m_report._0024HNb(p1);
		m_dsBase.m_instanceId2CacheIndex.Add(p1.InstanceId, value);
		m_dsBase._0024wHd();
	}

	public void _0024tfE(ulong p1)
	{
		m_dsBase.m_report._0024kNb(m_dsBase.m_instanceId2CacheIndex.get_Item(p1)).Dirty = true;
		m_dsBase._0024wHd();
	}

	public int _0024TfE()
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SharedBattleRecordTimes;
	}

	public void _0024ufE(int p1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SharedBattleRecordTimes = p1;
		m_dsBase._0024wHd();
	}

	public List<PeakArenaBattleReportInfo> _0024UfE()
	{
		return m_dsBase.m_report._0024lNb();
	}

	public void _0024vfE()
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024VfE(List<int> p1, List<int> p2, List<int> p3, List<int> p4)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.AddRange(p1);
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.AddRange(p2);
		m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.AddRange(p3);
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIds.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIds.AddRange(p4);
		m_dsBase._0024wHd();
	}

	public void _0024wfE(List<int> p1, List<int> p2)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.AddRange(p1);
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIdsOfPlus.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedReInforceIdsOfPlus.AddRange(p2);
		m_dsBase._0024wHd();
	}

	public void _0024WfE(List<int> p1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.AddRange(p1);
		m_dsBase._0024wHd();
	}

	public bool _0024xfE(int p1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.IndexOf(p1) >= 0;
	}

	public bool _0024XfE(int p1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.IndexOf(p1) >= 0;
	}

	public bool _0024yfE(int p1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.IndexOf(p1) >= 0;
	}

	public bool _0024YfE(int p1)
	{
		return m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.IndexOf(p1) >= 0;
	}

	public void _0024zfE(List<int> p1, List<int> p2)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfos.AddRange(p1);
		m_dsBase.m_PeakArenaPlayerInfo.SelfPreparedCharInfos.AddRange(p2);
		m_dsBase._0024wHd();
	}

	public void _0024ZfE(List<PeakArenaSelectedPublicBoxCharacterInfo> p1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedPublicBoxCharInfos.RemoveAll((int num) => p1.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) => peakArenaSelectedPublicBoxCharacterInfo.CharInstance.m_charId == num) == null);
		m_dsBase.m_PeakArenaPlayerInfo.PublicBoxCharInfos.Clear();
		foreach (PeakArenaSelectedPublicBoxCharacterInfo item in p1)
		{
			m_dsBase.m_PeakArenaPlayerInfo.PublicBoxCharInfos.Add(item);
		}
		m_dsBase._0024wHd();
	}

	public void _0024aFE(int p1, List<int> p2, List<int> p3)
	{
		PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo = _0024jfE().PublicBoxCharInfos.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo2) => peakArenaSelectedPublicBoxCharacterInfo2.CharInstance.m_charId == p1);
		if (peakArenaSelectedPublicBoxCharacterInfo != null)
		{
			CharInstanceInfo charInstance = peakArenaSelectedPublicBoxCharacterInfo.CharInstance;
			charInstance.m_selectedSkillIds.Clear();
			charInstance.m_selectedSkillIds.AddRange(p2);
			charInstance.m_selectedPassiveSkillIds.Clear();
			charInstance.m_selectedPassiveSkillIds.AddRange(p3);
			m_dsBase._0024wHd();
		}
	}

	public void _0024AFE(int p1, List<int> p2, List<int> p3)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024jfE();
		if (peakArenaPlayerInfo != null)
		{
			if (!peakArenaPlayerInfo.PublicBoxCharCustomInfos.TryGetValue(p1, out var value))
			{
				value = new PeakArenaPublicBoxCharacterCustomInfo(p1);
				peakArenaPlayerInfo.PublicBoxCharCustomInfos.set_Item(value.CharId, value);
			}
			value.SelectedActiveSkillIds.Clear();
			value.SelectedActiveSkillIds.AddRange(p2);
			value.SelectedPassiveSkillIds.Clear();
			value.SelectedPassiveSkillIds.AddRange(p3);
			m_dsBase._0024wHd();
		}
	}

	public PeakArenaPublicBoxCharacterCustomInfo _0024bFE(int p1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024jfE();
		if (peakArenaPlayerInfo == null)
		{
			return null;
		}
		if (!peakArenaPlayerInfo.PublicBoxCharCustomInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024BFE(int p1, int p2)
	{
		if (!m_dsBase.m_PeakArenaSeasonInfo.HistoricalScoreInfos.ContainsKey(p1))
		{
			m_dsBase.m_PeakArenaSeasonInfo.HistoricalScoreInfos.Add(p1, p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024cFE(int p1, int p2, string p3, int p4)
	{
		PeakArenaBetInfo betInfo = _0024kfE().BetInfo;
		betInfo.SeasonId = p1;
		betInfo._0024AKb(p2, p3, p4);
		m_dsBase._0024wHd();
	}

	public void _0024CFE(int p1)
	{
		_0024kfE().BetInfo.TodayBuyJettonNums += p1;
		m_dsBase._0024wHd();
	}

	public void _0024dFE(int p1)
	{
		PeakArenaBetInfo betInfo = _0024kfE().BetInfo;
		if (betInfo.JettonRoundMaiList.IndexOf(p1) < 0)
		{
			betInfo.JettonRoundMaiList.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024DFE(int p1)
	{
		if (_0024kfE().BetInfo._0024BKb(p1))
		{
			m_dsBase._0024wHd();
		}
	}

	public int _0024eFE()
	{
		return m_dsBase.m_PeakArenaPlayerInfo.UseProtectItemType;
	}

	public void _0024EFE(int p1)
	{
		if (m_dsBase.m_PeakArenaPlayerInfo.UseProtectItemType != p1)
		{
			m_dsBase.m_PeakArenaPlayerInfo.UseProtectItemType = p1;
			m_dsBase._0024wHd();
		}
	}

	public int _0024fFE()
	{
		return m_dsBase.m_PeakArenaPlayerInfo.ActivityProtectItemCount;
	}

	public void _0024FFE(int p1)
	{
		if (p1 < 0)
		{
			p1 = 0;
		}
		if (m_dsBase.m_PeakArenaPlayerInfo.ActivityProtectItemCount != p1)
		{
			m_dsBase.m_PeakArenaPlayerInfo.ActivityProtectItemCount = p1;
			m_dsBase._0024wHd();
		}
	}

	public void _0024gFE()
	{
		m_dsBase.m_PeakArenaSeasonInfo.ProtectItemUseCount++;
		m_dsBase._0024wHd();
	}

	public void _0024GFE()
	{
		m_dsBase.m_PeakArenaSeasonInfo.SendSkinUnlockItemRecycleMail = true;
		m_dsBase._0024wHd();
	}

	public void _0024hFE()
	{
		m_dsBase.m_PeakArenaSeasonInfo.PlusTaskCompensated = true;
		m_dsBase._0024wHd();
	}

	public void _0024HFE()
	{
		m_dsBase.m_PeakArenaSeasonInfo.OldWorldTaskCompensated = true;
		m_dsBase._0024wHd();
	}

	public void _0024iFE(List<int> p1)
	{
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Clear();
		m_dsBase.m_PeakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.AddRange(p1);
		m_dsBase._0024wHd();
	}

	public void _0024IFE(int p1, int p2, PeakArenaCharCategoryType p3, bool p4, Dictionary<PeakArenaBattleCharStatisticType, int> p5, bool p6)
	{
		if (p5 == null)
		{
			return;
		}
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = _0024KFE(p1);
		if (peakArenaPlayerSeasonInfo == null)
		{
			return;
		}
		if (!peakArenaPlayerSeasonInfo.CharInfos.TryGetValue(p2, out var value))
		{
			value = new PeakArenaCharacterSeasonInfo
			{
				CharId = p2
			};
			peakArenaPlayerSeasonInfo.CharInfos.set_Item(value.CharId, value);
		}
		PeakArenaBattleHelper._0024mKb(p3, PeakArenaStaticsQueryType.Statistic_BattleTotal, 1, value.StatisticDatas);
		if (p4)
		{
			PeakArenaBattleHelper._0024mKb(p3, PeakArenaStaticsQueryType.Statistic_WinTotal, 1, value.StatisticDatas);
		}
		PeakArenaBattleHelper._0024LKb(p3, PeakArenaStaticsQueryType.Statistic_AttackDamageMax, p5.get_Item(PeakArenaBattleCharStatisticType.AttackDamage), value.StatisticDatas);
		PeakArenaBattleHelper._0024LKb(p3, PeakArenaStaticsQueryType.Statistic_DefendDamageMax, p5.get_Item(PeakArenaBattleCharStatisticType.DefendDamage), value.StatisticDatas);
		PeakArenaBattleHelper._0024LKb(p3, PeakArenaStaticsQueryType.Statistic_HpMax, p5.get_Item(PeakArenaBattleCharStatisticType.Hp), value.StatisticDatas);
		switch (p3)
		{
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
			PeakArenaBattleHelper._0024LKb(p3, PeakArenaStaticsQueryType.Statistic_KillMax, p5.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024mKb(p3, PeakArenaStaticsQueryType.Statistic_KillTotal, p5.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
			PeakArenaBattleHelper._0024LKb(p3, PeakArenaStaticsQueryType.Statistic_DefendMax, p5.get_Item(PeakArenaBattleCharStatisticType.DefendNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024mKb(p3, PeakArenaStaticsQueryType.Statistic_DefendTotal, p5.get_Item(PeakArenaBattleCharStatisticType.DefendNum), value.StatisticDatas);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
			PeakArenaBattleHelper._0024LKb(p3, PeakArenaStaticsQueryType.Statistic_HealMax, p5.get_Item(PeakArenaBattleCharStatisticType.HealNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024mKb(p3, PeakArenaStaticsQueryType.Statistic_HealTotal, p5.get_Item(PeakArenaBattleCharStatisticType.HealNum), value.StatisticDatas);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
			PeakArenaBattleHelper._0024LKb(p3, PeakArenaStaticsQueryType.Statistic_KillMax, p5.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			PeakArenaBattleHelper._0024mKb(p3, PeakArenaStaticsQueryType.Statistic_KillTotal, p5.get_Item(PeakArenaBattleCharStatisticType.KillNum), value.StatisticDatas);
			break;
		}
		if (p6)
		{
			if (!m_dsBase.m_charTotalInfos.TryGetValue(p2, out var value2))
			{
				value2 = new PeakArenaCharacterTotalInfo
				{
					CharId = p2
				};
				m_dsBase.m_charTotalInfos.set_Item(p2, value2);
			}
			PeakArenaBattleHelper._0024nKb(p3, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleNum, 1, value2.EliteStatisticDatas);
			if (p4)
			{
				PeakArenaBattleHelper._0024nKb(p3, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_BattleWinNum, 1, value2.EliteStatisticDatas);
			}
			switch (p3)
			{
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
				PeakArenaBattleHelper._0024nKb(p3, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalKillNum, p5.get_Item(PeakArenaBattleCharStatisticType.KillNum), value2.EliteStatisticDatas);
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
				PeakArenaBattleHelper._0024nKb(p3, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalDefendNum, p5.get_Item(PeakArenaBattleCharStatisticType.DefendNum), value2.EliteStatisticDatas);
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
				PeakArenaBattleHelper._0024nKb(p3, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalHealNum, p5.get_Item(PeakArenaBattleCharStatisticType.HealNum), value2.EliteStatisticDatas);
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
				PeakArenaBattleHelper._0024nKb(p3, PeakArenaCharEliteTaskType.PeakArenaCharEliteTaskType_TotalKillNum, p5.get_Item(PeakArenaBattleCharStatisticType.KillNum), value2.EliteStatisticDatas);
				break;
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024jFE(int p1, int p2, int p3, bool p4)
	{
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = _0024KFE(p1);
		if (peakArenaPlayerSeasonInfo == null)
		{
			return;
		}
		if (!peakArenaPlayerSeasonInfo.MapInfos.TryGetValue(p3, out var value))
		{
			value = new PeakArenaBattleMapInfo
			{
				MapId = p3
			};
			peakArenaPlayerSeasonInfo.MapInfos.set_Item(p3, value);
		}
		_0024huc(value, p4);
		peakArenaPlayerSeasonInfo.TotalBattles++;
		if (p4)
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
		PeakArenaAchieveInfo peakArenaAchieveInfo = _0024nFE();
		if (!peakArenaAchieveInfo.GradeDatInfos.TryGetValue(p2, out var value2))
		{
			value2 = new PeakArenaAchieveGradeDataInfo
			{
				Grade = p2
			};
			peakArenaAchieveInfo.GradeDatInfos.set_Item(p2, value2);
		}
		if (p4)
		{
			value2.FailStreak = 0;
			value2.WinStreak++;
			if (value2.WinStreak > value2.WinStreakMax)
			{
				value2.WinStreakMax = value2.WinStreak;
			}
			for (int num = p2 - 1; num >= 1; num--)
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
			for (int num2 = p2 - 1; num2 >= 1; num2--)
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
		m_dsBase._0024wHd();
	}

	private void _0024huc(PeakArenaBattleMapInfo p1, bool p2)
	{
		if (p1 != null)
		{
			p1.BattleNum++;
			if (p2)
			{
				p1.WinNum++;
			}
		}
	}

	public int _0024JFE(int p1, int p2, int p3, int p4)
	{
		if (!m_dsBase.m_charTotalInfos.TryGetValue(p1, out var value))
		{
			value = new PeakArenaCharacterTotalInfo
			{
				CharId = p1
			};
			m_dsBase.m_charTotalInfos.set_Item(p1, value);
		}
		value.EliteTaskRewards.set_Item(p2, p3);
		value.ElitePoints += p4;
		m_dsBase._0024wHd();
		return value.ElitePoints;
	}

	public bool _0024kFE(int p1)
	{
		return m_dsBase.m_peakArenaHisInfos.ContainsKey(p1);
	}

	public PeakArenaPlayerSeasonInfo _0024KFE(int p1)
	{
		m_dsBase.m_peakArenaHisInfos.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024lFE(int p1, PeakArenaInfo p2)
	{
		if (p2 != null && p1 > 0)
		{
			if (!m_dsBase.m_peakArenaHisInfos.TryGetValue(p1, out var value))
			{
				value = new PeakArenaPlayerSeasonInfo
				{
					SeasonId = p1
				};
				m_dsBase.m_peakArenaHisInfos.set_Item(p1, value);
			}
			value.Grade = p2.Grade;
			value.Score = p2.Score;
			value.PlayOffRank = p2.PlayOffRank;
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024LFE()
	{
		return m_dsBase.m_peakArenaHisInfos.Values;
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024mFE()
	{
		return m_dsBase.m_charTotalInfos.Values;
	}

	public PeakArenaCharacterTotalInfo _0024MFE(int p1)
	{
		m_dsBase.m_charTotalInfos.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024pFE(int p1, int p2)
	{
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = _0024MFE(p1);
		if (peakArenaCharacterTotalInfo == null)
		{
			peakArenaCharacterTotalInfo = new PeakArenaCharacterTotalInfo
			{
				CharId = p1
			};
			m_dsBase.m_charTotalInfos.set_Item(p1, peakArenaCharacterTotalInfo);
		}
		peakArenaCharacterTotalInfo.ElitePoints = p2;
		m_dsBase._0024wHd();
	}

	public void _0024PFE(int p1)
	{
		m_dsBase.m_achieveInfo = new PeakArenaAchieveInfo();
		m_dsBase.m_charTotalInfos.Clear();
		m_dsBase.m_peakArenaHisInfos.Remove(p1);
		m_dsBase._0024wHd();
	}

	public PeakArenaAchieveInfo _0024nFE()
	{
		return m_dsBase.m_achieveInfo;
	}

	public void _0024NFE(int p1, int p2)
	{
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = _0024MFE(p1);
		if (peakArenaCharacterTotalInfo != null)
		{
			peakArenaCharacterTotalInfo.UnlockBloodTitleId = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024oFE(int p1)
	{
		if (m_dsBase.m_achieveInfo != null && p1 > 0 && !m_dsBase.m_achieveInfo.UnlockAchIds.Contains(p1))
		{
			m_dsBase.m_achieveInfo.UnlockAchIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024OFE(List<int> p1)
	{
		if (m_dsBase.m_achieveInfo != null && p1 != null && p1.Count != 0)
		{
			m_dsBase.m_achieveInfo.AchieveTagIds.Clear();
			m_dsBase.m_achieveInfo.AchieveTagIds.AddRange(p1);
			m_dsBase._0024wHd();
		}
	}
}
