using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ArenaDataContainerBase : IArenaDataContainerBase
{
	protected ArenaDataSectionBase m_dsBase;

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

	public void _0024ULe(ArenaDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024vLe()
	{
		return m_dsBase.m_arenaPlayerInfo.IsInitialized;
	}

	public bool _0024VLe()
	{
		return m_dsBase.m_arenaPlayerInfo.IsFirstRobotCompleted;
	}

	public void _0024wLe(bool _1)
	{
		m_dsBase.m_arenaPlayerInfo.IsFirstRobotCompleted = _1;
		m_dsBase._0024scd();
	}

	public void _0024WLe(bool _1)
	{
		m_dsBase.m_arenaPlayerInfo.IsInitialized = _1;
		m_dsBase._0024scd();
	}

	public int _0024eMe(int _1)
	{
		if (m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.ContainsKey(_1))
		{
			return m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.get_Item(_1);
		}
		return 0;
	}

	public bool _0024FMe(int _1)
	{
		return m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Contains(_1);
	}

	public ArenaPlayerInfo _0024uLe()
	{
		return m_dsBase.m_arenaPlayerInfo;
	}

	public void _0024xLe(ArenaDefensiveInfo _1)
	{
		m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.set_Item(_1.ArenaBattleId, _1);
		m_dsBase._0024scd();
	}

	public void _0024XLe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.VictoryPoints += _1;
		m_dsBase._0024scd();
	}

	public int _0024yLe()
	{
		return m_dsBase.m_arenaPlayerInfo.VictoryPoints;
	}

	public void _0024YLe()
	{
		m_dsBase.m_arenaPlayerInfo.VictoryPoints = 0;
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Clear();
		m_dsBase._0024scd();
	}

	public void _0024zLe()
	{
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Clear();
		m_dsBase._0024scd();
	}

	public bool _0024ZLe(int _1)
	{
		return m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Contains(_1);
	}

	public void _0024Cme(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Add(_1);
		m_dsBase._0024scd();
	}

	public int _0024dme()
	{
		return m_dsBase.m_arenaPlayerInfo.LevelId;
	}

	public void _0024ame(bool _1)
	{
		m_dsBase.m_curBattleInfo.IsAutoBattle = _1;
		m_dsBase._0024scd();
	}

	public bool _0024Ame()
	{
		return m_dsBase.m_curBattleInfo.IsAutoBattle;
	}

	public void _0024bme(List<ArenaPlayerSimpleInfo> _1)
	{
		m_dsBase.m_arenaPlayerInfo.Opponents = _1;
		m_dsBase._0024scd();
	}

	public void _0024Bme(ArenaBattleInfo _1)
	{
		m_dsBase.m_curBattleInfo = _1;
		m_dsBase._0024scd();
	}

	public ArenaBattleInfo _0024cme()
	{
		return m_dsBase.m_curBattleInfo;
	}

	public void _0024Dme(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.LevelId = _1;
		m_dsBase._0024scd();
	}

	public void _0024eme(ushort _1)
	{
		m_dsBase.m_arenaPlayerInfo.Points = _1;
		m_dsBase._0024scd();
	}

	public int _0024Eme()
	{
		if (m_dsBase.m_arenaPlayerInfo == null)
		{
			return 0;
		}
		return m_dsBase.m_arenaPlayerInfo.Points;
	}

	public bool _0024COc()
	{
		return m_dsBase.m_arenaPlayerInfo.Opponents.Count == 0;
	}

	public void _0024fme()
	{
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes = 0;
		m_dsBase._0024scd();
	}

	public void _0024Fme()
	{
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes++;
		m_dsBase._0024scd();
	}

	public int _0024gme()
	{
		return m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes;
	}

	public void _0024Gme()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekTotalBattleTimes++;
		m_dsBase._0024scd();
	}

	public void _0024hme()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekVictoryTimes++;
		m_dsBase._0024scd();
	}

	public void _0024Hme()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekVictoryTimes = 0;
		m_dsBase.m_arenaPlayerInfo.ThisWeekTotalBattleTimes = 0;
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes = 0;
		m_dsBase._0024scd();
	}

	public int _0024ime()
	{
		return m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Count;
	}

	public void _0024Ime(DateTime _1)
	{
		m_dsBase.m_arenaPlayerInfo.NextFlushOpponentTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024jme()
	{
		return m_dsBase.m_arenaPlayerInfo.NextFlushOpponentTime;
	}

	public void _0024Jme(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.TodaySweepCount = _1;
		m_dsBase._0024scd();
	}

	public int _0024kme()
	{
		return m_dsBase.m_arenaPlayerInfo.TodaySweepCount;
	}

	public int _0024Kme()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public ArenaBattleReportInfo _0024lme(ulong _1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			return null;
		}
		return m_dsBase.m_report._0024Anb(m_dsBase.m_instanceId2CacheIndex.get_Item(_1))?.Data;
	}

	public void _0024Lme()
	{
		m_dsBase.m_report = new UpdateCacheList<ArenaBattleReportInfo>();
		m_dsBase.m_instanceId2CacheIndex.Clear();
		m_dsBase._0024scd();
	}

	public void _0024mme(int _1, ArenaBattleReportInfo _1)
	{
		UpdateCache<ArenaBattleReportInfo> updateCache = m_dsBase.m_report._0024Anb(_1);
		m_dsBase.m_instanceId2CacheIndex.Remove(updateCache.Data.InstanceId);
		m_dsBase.m_report._0024ZMb(_1, _1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, _1);
		m_dsBase._0024scd();
	}

	public void _0024Mme(ArenaBattleReportInfo _1)
	{
		int value = m_dsBase.m_report._0024yMb(_1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
		m_dsBase._0024scd();
	}

	public void _0024nme(ulong _1)
	{
		m_dsBase.m_report._0024Anb(m_dsBase.m_instanceId2CacheIndex.get_Item(_1)).Dirty = true;
		m_dsBase._0024scd();
	}

	public List<ArenaBattleReportInfo> _0024Nme()
	{
		return m_dsBase.m_report._0024Bnb();
	}

	public void _0024ome(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.MineRank = _1;
		m_dsBase._0024scd();
	}

	public int _0024Ome()
	{
		return m_dsBase.m_arenaPlayerInfo.MineRank;
	}

	public void _0024pme(ulong _1)
	{
		m_dsBase.m_arenaPlayerInfo.RevengeBattleReportInstanceId = _1;
		m_dsBase._0024scd();
	}

	public ulong _0024Pme()
	{
		return m_dsBase.m_arenaPlayerInfo.RevengeBattleReportInstanceId;
	}

	public void _0024qme(ArenaPlayerSimpleInfo _1)
	{
		m_dsBase.m_arenaPlayerInfo.RevengeOpponent = _1;
		m_dsBase._0024scd();
	}

	public ArenaPlayerSimpleInfo _0024Qme()
	{
		return m_dsBase.m_arenaPlayerInfo.RevengeOpponent;
	}

	public List<ArenaPlayerCharActionInfo> _0024rme()
	{
		int curDefensiveBattleMapId = m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId;
		if (m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.ContainsKey(curDefensiveBattleMapId))
		{
			return m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.get_Item(curDefensiveBattleMapId).CharActionInfos;
		}
		return null;
	}

	public int _0024Rme()
	{
		return m_dsBase.m_arenaPlayerInfo.TicketCount;
	}

	public void _0024sme(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.TicketCount += _1;
		m_dsBase._0024scd();
	}

	public void _0024Sme(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.TicketCount = _1;
		m_dsBase._0024scd();
	}

	public int _0024tme()
	{
		return m_dsBase.m_arenaPlayerInfo.ManualFlushOpponentTimes;
	}

	public void _0024Tme(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.ManualFlushOpponentTimes = _1;
		m_dsBase._0024scd();
	}

	public ArenaPlayerSimpleInfo _0024ume(int _1)
	{
		List<ArenaPlayerSimpleInfo> opponents = m_dsBase.m_arenaPlayerInfo.Opponents;
		if (_1 < 0 || _1 >= opponents.Count)
		{
			return null;
		}
		return m_dsBase.m_arenaPlayerInfo.Opponents.get_Item(_1);
	}

	public void _0024Ume(ulong _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024lme(_1);
		if (arenaBattleReportInfo != null)
		{
			arenaBattleReportInfo.Status = ArenaBattleReportStatus.Revenged;
			_0024nme(_1);
		}
	}

	public int _0024vme()
	{
		return m_dsBase.m_arenaPlayerInfo.BoughtTicketTimes;
	}

	public void _0024Vme(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.BoughtTicketTimes = _1;
		m_dsBase._0024scd();
	}

	public List<int> _0024wme()
	{
		return m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds;
	}

	public void _0024Wme(int _1)
	{
		if (_1 > 0 && !m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Contains(_1))
		{
			m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024xme()
	{
		m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Clear();
		m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.Clear();
		m_dsBase.m_arenaPlayerInfo.Exp = 0;
		m_dsBase.m_arenaPlayerInfo.Level = 1;
		m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendExp = 0;
		m_dsBase._0024scd();
	}

	public int _0024Xme()
	{
		if (m_dsBase.m_arenaPlayerInfo == null)
		{
			DebugUtility._0024Pdb("arena player info is null!");
			return 0;
		}
		return m_dsBase.m_arenaPlayerInfo.Season;
	}

	public void _0024yme(int _1, bool _1, int _1)
	{
		m_dsBase.m_arenaPlayerInfo.Season = _1;
		m_dsBase.m_arenaPlayerInfo.IsRoundRobin = _1;
		m_dsBase.m_arenaPlayerInfo.Round = _1;
		m_dsBase._0024scd();
	}

	public bool _0024Yme()
	{
		return m_dsBase.m_arenaPlayerInfo.IsRoundRobin;
	}

	public int _0024zme()
	{
		return m_dsBase.m_arenaPlayerInfo.Round;
	}

	public int _0024Zme()
	{
		return m_dsBase.m_arenaPlayerInfo.Level;
	}

	public void _0024aMe(int _1)
	{
		if (m_dsBase.m_arenaPlayerInfo.Level != _1)
		{
			m_dsBase.m_arenaPlayerInfo.Level = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024AMe()
	{
		return m_dsBase.m_arenaPlayerInfo.Exp;
	}

	public void _0024bMe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.Exp = _1;
		m_dsBase._0024scd();
	}

	public List<int> _0024BMe()
	{
		return m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel;
	}

	public void _0024cMe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel.Add(_1);
		m_dsBase._0024scd();
	}

	public List<int> _0024CMe()
	{
		return m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds;
	}

	public void _0024dMe(List<int> _1)
	{
		m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds.Clear();
		m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds.AddRange(_1);
		m_dsBase._0024scd();
	}

	public IEnumerable<int> _0024dOc()
	{
		return m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds;
	}

	public void _0024DOc(int _1)
	{
		if (!m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Contains(_1))
		{
			m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024eOc()
	{
		if (m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Count > 0)
		{
			m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Clear();
			m_dsBase._0024scd();
		}
	}

	public Dictionary<int, int> _0024DMe()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes;
	}

	public void _0024EMe(int _1, int _1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.set_Item(_1, _1);
		m_dsBase._0024scd();
	}

	public void _0024fMe()
	{
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Clear();
		m_dsBase._0024scd();
	}

	public List<int> _0024EOc()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds;
	}

	public void _0024gMe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Add(_1);
		m_dsBase._0024scd();
	}

	public int _0024GMe()
	{
		return m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId;
	}

	public void _0024hMe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId = _1;
		m_dsBase._0024scd();
	}

	public ArenaDefensiveInfo _0024HMe(int _1)
	{
		if (m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.ContainsKey(_1))
		{
			return m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.get_Item(_1);
		}
		return null;
	}

	public int _0024iMe()
	{
		return m_dsBase.m_arenaPlayerInfo.SharedBattleRecordTimes;
	}

	public void _0024IMe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.SharedBattleRecordTimes = _1;
		m_dsBase._0024scd();
	}

	public int _0024jMe()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendExp;
	}

	public void _0024JMe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendExp = _1;
		m_dsBase._0024scd();
	}
}
