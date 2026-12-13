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
			m_dsBase._0024uGd();
		}
	}

	public void _0024Ose(ArenaDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024pse()
	{
		return m_dsBase.m_arenaPlayerInfo.IsInitialized;
	}

	public bool _0024Pse()
	{
		return m_dsBase.m_arenaPlayerInfo.IsFirstRobotCompleted;
	}

	public void _0024qse(bool _1)
	{
		m_dsBase.m_arenaPlayerInfo.IsFirstRobotCompleted = _1;
		m_dsBase._0024uGd();
	}

	public void _0024Qse(bool _1)
	{
		m_dsBase.m_arenaPlayerInfo.IsInitialized = _1;
		m_dsBase._0024uGd();
	}

	public int _0024ySe(int _1)
	{
		if (m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.ContainsKey(_1))
		{
			return m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.get_Item(_1);
		}
		return 0;
	}

	public bool _0024ZSe(int _1)
	{
		return m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Contains(_1);
	}

	public ArenaPlayerInfo _0024ose()
	{
		return m_dsBase.m_arenaPlayerInfo;
	}

	public void _0024rse(ArenaDefensiveInfo _1)
	{
		m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.set_Item(_1.ArenaBattleId, _1);
		m_dsBase._0024uGd();
	}

	public void _0024Rse(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.VictoryPoints += _1;
		m_dsBase._0024uGd();
	}

	public int _0024sse()
	{
		return m_dsBase.m_arenaPlayerInfo.VictoryPoints;
	}

	public void _0024Sse()
	{
		m_dsBase.m_arenaPlayerInfo.VictoryPoints = 0;
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Clear();
		m_dsBase._0024uGd();
	}

	public void _0024tse()
	{
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Clear();
		m_dsBase._0024uGd();
	}

	public bool _0024Tse(int _1)
	{
		return m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Contains(_1);
	}

	public void _0024Wse(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Add(_1);
		m_dsBase._0024uGd();
	}

	public int _0024xse()
	{
		return m_dsBase.m_arenaPlayerInfo.LevelId;
	}

	public void _0024use(bool _1)
	{
		m_dsBase.m_curBattleInfo.IsAutoBattle = _1;
		m_dsBase._0024uGd();
	}

	public bool _0024Use()
	{
		return m_dsBase.m_curBattleInfo.IsAutoBattle;
	}

	public void _0024vse(List<ArenaPlayerSimpleInfo> _1)
	{
		m_dsBase.m_arenaPlayerInfo.Opponents = _1;
		m_dsBase._0024uGd();
	}

	public void _0024Vse(ArenaBattleInfo _1)
	{
		m_dsBase.m_curBattleInfo = _1;
		m_dsBase._0024uGd();
	}

	public ArenaBattleInfo _0024wse()
	{
		return m_dsBase.m_curBattleInfo;
	}

	public void _0024Xse(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.LevelId = _1;
		m_dsBase._0024uGd();
	}

	public void _0024yse(ushort _1)
	{
		m_dsBase.m_arenaPlayerInfo.Points = _1;
		m_dsBase._0024uGd();
	}

	public int _0024Yse()
	{
		if (m_dsBase.m_arenaPlayerInfo == null)
		{
			return 0;
		}
		return m_dsBase.m_arenaPlayerInfo.Points;
	}

	public bool _0024Usc()
	{
		return m_dsBase.m_arenaPlayerInfo.Opponents.Count == 0;
	}

	public void _0024zse()
	{
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes = 0;
		m_dsBase._0024uGd();
	}

	public void _0024Zse()
	{
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes++;
		m_dsBase._0024uGd();
	}

	public int _0024aSe()
	{
		return m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes;
	}

	public void _0024ASe()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekTotalBattleTimes++;
		m_dsBase._0024uGd();
	}

	public void _0024bSe()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekVictoryTimes++;
		m_dsBase._0024uGd();
	}

	public void _0024BSe()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekVictoryTimes = 0;
		m_dsBase.m_arenaPlayerInfo.ThisWeekTotalBattleTimes = 0;
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes = 0;
		m_dsBase._0024uGd();
	}

	public int _0024cSe()
	{
		return m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Count;
	}

	public void _0024CSe(DateTime _1)
	{
		m_dsBase.m_arenaPlayerInfo.NextFlushOpponentTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024dSe()
	{
		return m_dsBase.m_arenaPlayerInfo.NextFlushOpponentTime;
	}

	public void _0024DSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.TodaySweepCount = _1;
		m_dsBase._0024uGd();
	}

	public int _0024eSe()
	{
		return m_dsBase.m_arenaPlayerInfo.TodaySweepCount;
	}

	public int _0024ESe()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public ArenaBattleReportInfo _0024fSe(ulong _1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			return null;
		}
		return m_dsBase.m_report._0024enb(m_dsBase.m_instanceId2CacheIndex.get_Item(_1))?.Data;
	}

	public void _0024FSe()
	{
		m_dsBase.m_report = new UpdateCacheList<ArenaBattleReportInfo>();
		m_dsBase.m_instanceId2CacheIndex.Clear();
		m_dsBase._0024uGd();
	}

	public void _0024gSe(int _1, ArenaBattleReportInfo _1)
	{
		UpdateCache<ArenaBattleReportInfo> updateCache = m_dsBase.m_report._0024enb(_1);
		m_dsBase.m_instanceId2CacheIndex.Remove(updateCache.Data.InstanceId);
		m_dsBase.m_report._0024dnb(_1, _1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, _1);
		m_dsBase._0024uGd();
	}

	public void _0024GSe(ArenaBattleReportInfo _1)
	{
		int value = m_dsBase.m_report._0024Bnb(_1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
		m_dsBase._0024uGd();
	}

	public void _0024hSe(ulong _1)
	{
		m_dsBase.m_report._0024enb(m_dsBase.m_instanceId2CacheIndex.get_Item(_1)).Dirty = true;
		m_dsBase._0024uGd();
	}

	public List<ArenaBattleReportInfo> _0024HSe()
	{
		return m_dsBase.m_report._0024fnb();
	}

	public void _0024iSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.MineRank = _1;
		m_dsBase._0024uGd();
	}

	public int _0024ISe()
	{
		return m_dsBase.m_arenaPlayerInfo.MineRank;
	}

	public void _0024jSe(ulong _1)
	{
		m_dsBase.m_arenaPlayerInfo.RevengeBattleReportInstanceId = _1;
		m_dsBase._0024uGd();
	}

	public ulong _0024JSe()
	{
		return m_dsBase.m_arenaPlayerInfo.RevengeBattleReportInstanceId;
	}

	public void _0024kSe(ArenaPlayerSimpleInfo _1)
	{
		m_dsBase.m_arenaPlayerInfo.RevengeOpponent = _1;
		m_dsBase._0024uGd();
	}

	public ArenaPlayerSimpleInfo _0024KSe()
	{
		return m_dsBase.m_arenaPlayerInfo.RevengeOpponent;
	}

	public List<ArenaPlayerCharActionInfo> _0024lSe()
	{
		int curDefensiveBattleMapId = m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId;
		if (m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.ContainsKey(curDefensiveBattleMapId))
		{
			return m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.get_Item(curDefensiveBattleMapId).CharActionInfos;
		}
		return null;
	}

	public int _0024LSe()
	{
		return m_dsBase.m_arenaPlayerInfo.TicketCount;
	}

	public void _0024mSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.TicketCount += _1;
		m_dsBase._0024uGd();
	}

	public void _0024MSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.TicketCount = _1;
		m_dsBase._0024uGd();
	}

	public int _0024nSe()
	{
		return m_dsBase.m_arenaPlayerInfo.ManualFlushOpponentTimes;
	}

	public void _0024NSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.ManualFlushOpponentTimes = _1;
		m_dsBase._0024uGd();
	}

	public ArenaPlayerSimpleInfo _0024oSe(int _1)
	{
		List<ArenaPlayerSimpleInfo> opponents = m_dsBase.m_arenaPlayerInfo.Opponents;
		if (_1 < 0 || _1 >= opponents.Count)
		{
			return null;
		}
		return m_dsBase.m_arenaPlayerInfo.Opponents.get_Item(_1);
	}

	public void _0024OSe(ulong _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024fSe(_1);
		if (arenaBattleReportInfo != null)
		{
			arenaBattleReportInfo.Status = ArenaBattleReportStatus.Revenged;
			_0024hSe(_1);
		}
	}

	public int _0024pSe()
	{
		return m_dsBase.m_arenaPlayerInfo.BoughtTicketTimes;
	}

	public void _0024PSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.BoughtTicketTimes = _1;
		m_dsBase._0024uGd();
	}

	public List<int> _0024qSe()
	{
		return m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds;
	}

	public void _0024QSe(int _1)
	{
		if (_1 > 0 && !m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Contains(_1))
		{
			m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024rSe()
	{
		m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Clear();
		m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.Clear();
		m_dsBase.m_arenaPlayerInfo.Exp = 0;
		m_dsBase.m_arenaPlayerInfo.Level = 1;
		m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendExp = 0;
		m_dsBase._0024uGd();
	}

	public int _0024RSe()
	{
		if (m_dsBase.m_arenaPlayerInfo == null)
		{
			DebugUtility._0024rdb("arena player info is null!");
			return 0;
		}
		return m_dsBase.m_arenaPlayerInfo.Season;
	}

	public void _0024sSe(int _1, bool _1, int _1)
	{
		m_dsBase.m_arenaPlayerInfo.Season = _1;
		m_dsBase.m_arenaPlayerInfo.IsRoundRobin = _1;
		m_dsBase.m_arenaPlayerInfo.Round = _1;
		m_dsBase._0024uGd();
	}

	public bool _0024SSe()
	{
		return m_dsBase.m_arenaPlayerInfo.IsRoundRobin;
	}

	public int _0024tSe()
	{
		return m_dsBase.m_arenaPlayerInfo.Round;
	}

	public int _0024TSe()
	{
		return m_dsBase.m_arenaPlayerInfo.Level;
	}

	public void _0024uSe(int _1)
	{
		if (m_dsBase.m_arenaPlayerInfo.Level != _1)
		{
			m_dsBase.m_arenaPlayerInfo.Level = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024USe()
	{
		return m_dsBase.m_arenaPlayerInfo.Exp;
	}

	public void _0024vSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.Exp = _1;
		m_dsBase._0024uGd();
	}

	public List<int> _0024VSe()
	{
		return m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel;
	}

	public void _0024wSe(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel.Add(_1);
		m_dsBase._0024uGd();
	}

	public List<int> _0024WSe()
	{
		return m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds;
	}

	public void _0024xSe(List<int> _1)
	{
		m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds.Clear();
		m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds.AddRange(_1);
		m_dsBase._0024uGd();
	}

	public IEnumerable<int> _0024vsc()
	{
		return m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds;
	}

	public void _0024Vsc(int _1)
	{
		if (!m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Contains(_1))
		{
			m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024wsc()
	{
		if (m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Count > 0)
		{
			m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Clear();
			m_dsBase._0024uGd();
		}
	}

	public Dictionary<int, int> _0024XSe()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes;
	}

	public void _0024YSe(int _1, int _1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.set_Item(_1, _1);
		m_dsBase._0024uGd();
	}

	public void _0024zSe()
	{
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Clear();
		m_dsBase._0024uGd();
	}

	public List<int> _0024Wsc()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds;
	}

	public void _0024ate(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Add(_1);
		m_dsBase._0024uGd();
	}

	public int _0024Ate()
	{
		return m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId;
	}

	public void _0024bte(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId = _1;
		m_dsBase._0024uGd();
	}

	public ArenaDefensiveInfo _0024Bte(int _1)
	{
		if (m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.ContainsKey(_1))
		{
			return m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.get_Item(_1);
		}
		return null;
	}

	public int _0024cte()
	{
		return m_dsBase.m_arenaPlayerInfo.SharedBattleRecordTimes;
	}

	public void _0024Cte(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.SharedBattleRecordTimes = _1;
		m_dsBase._0024uGd();
	}

	public int _0024dte()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendExp;
	}

	public void _0024Dte(int _1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendExp = _1;
		m_dsBase._0024uGd();
	}
}
