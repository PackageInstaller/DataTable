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
			m_dsBase._0024wHd();
		}
	}

	public void _0024DTe(ArenaDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024eTe()
	{
		return m_dsBase.m_arenaPlayerInfo.IsInitialized;
	}

	public bool _0024ETe()
	{
		return m_dsBase.m_arenaPlayerInfo.IsFirstRobotCompleted;
	}

	public void _0024fTe(bool p1)
	{
		m_dsBase.m_arenaPlayerInfo.IsFirstRobotCompleted = p1;
		m_dsBase._0024wHd();
	}

	public void _0024FTe(bool p1)
	{
		m_dsBase.m_arenaPlayerInfo.IsInitialized = p1;
		m_dsBase._0024wHd();
	}

	public int _0024nue(int p1)
	{
		if (m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.ContainsKey(p1))
		{
			return m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.get_Item(p1);
		}
		return 0;
	}

	public bool _0024Oue(int p1)
	{
		return m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Contains(p1);
	}

	public ArenaPlayerInfo _0024dTe()
	{
		return m_dsBase.m_arenaPlayerInfo;
	}

	public void _0024gTe(ArenaDefensiveInfo p1)
	{
		m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.set_Item(p1.ArenaBattleId, p1);
		m_dsBase._0024wHd();
	}

	public void _0024GTe(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.VictoryPoints += p1;
		m_dsBase._0024wHd();
	}

	public int _0024hTe()
	{
		return m_dsBase.m_arenaPlayerInfo.VictoryPoints;
	}

	public void _0024HTe()
	{
		m_dsBase.m_arenaPlayerInfo.VictoryPoints = 0;
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024iTe()
	{
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Clear();
		m_dsBase._0024wHd();
	}

	public bool _0024ITe(int p1)
	{
		return m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Contains(p1);
	}

	public void _0024LTe(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Add(p1);
		m_dsBase._0024wHd();
	}

	public int _0024mTe()
	{
		return m_dsBase.m_arenaPlayerInfo.LevelId;
	}

	public void _0024jTe(bool p1)
	{
		m_dsBase.m_curBattleInfo.IsAutoBattle = p1;
		m_dsBase._0024wHd();
	}

	public bool _0024JTe()
	{
		return m_dsBase.m_curBattleInfo.IsAutoBattle;
	}

	public void _0024kTe(List<ArenaPlayerSimpleInfo> p1)
	{
		m_dsBase.m_arenaPlayerInfo.Opponents = p1;
		m_dsBase._0024wHd();
	}

	public void _0024KTe(ArenaBattleInfo p1)
	{
		m_dsBase.m_curBattleInfo = p1;
		m_dsBase._0024wHd();
	}

	public ArenaBattleInfo _0024lTe()
	{
		return m_dsBase.m_curBattleInfo;
	}

	public void _0024MTe(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.LevelId = p1;
		m_dsBase._0024wHd();
	}

	public void _0024nTe(ushort p1)
	{
		m_dsBase.m_arenaPlayerInfo.Points = p1;
		m_dsBase._0024wHd();
	}

	public int _0024NTe()
	{
		if (m_dsBase.m_arenaPlayerInfo == null)
		{
			return 0;
		}
		return m_dsBase.m_arenaPlayerInfo.Points;
	}

	public bool _0024Otc()
	{
		return m_dsBase.m_arenaPlayerInfo.Opponents.Count == 0;
	}

	public void _0024oTe()
	{
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes = 0;
		m_dsBase._0024wHd();
	}

	public void _0024OTe()
	{
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes++;
		m_dsBase._0024wHd();
	}

	public int _0024pTe()
	{
		return m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes;
	}

	public void _0024PTe()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekTotalBattleTimes++;
		m_dsBase._0024wHd();
	}

	public void _0024qTe()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekVictoryTimes++;
		m_dsBase._0024wHd();
	}

	public void _0024QTe()
	{
		m_dsBase.m_arenaPlayerInfo.ThisWeekVictoryTimes = 0;
		m_dsBase.m_arenaPlayerInfo.ThisWeekTotalBattleTimes = 0;
		m_dsBase.m_arenaPlayerInfo.ConsecutiveVictoryTimes = 0;
		m_dsBase._0024wHd();
	}

	public int _0024rTe()
	{
		return m_dsBase.m_arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.Count;
	}

	public void _0024RTe(DateTime p1)
	{
		m_dsBase.m_arenaPlayerInfo.NextFlushOpponentTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024sTe()
	{
		return m_dsBase.m_arenaPlayerInfo.NextFlushOpponentTime;
	}

	public void _0024STe(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.TodaySweepCount = p1;
		m_dsBase._0024wHd();
	}

	public int _0024tTe()
	{
		return m_dsBase.m_arenaPlayerInfo.TodaySweepCount;
	}

	public int _0024TTe()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public ArenaBattleReportInfo _0024uTe(ulong p1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.ContainsKey(p1))
		{
			return null;
		}
		return m_dsBase.m_report._0024kNb(m_dsBase.m_instanceId2CacheIndex.get_Item(p1))?.Data;
	}

	public void _0024UTe()
	{
		m_dsBase.m_report = new UpdateCacheList<ArenaBattleReportInfo>();
		m_dsBase.m_instanceId2CacheIndex.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024vTe(int p1, ArenaBattleReportInfo p2)
	{
		UpdateCache<ArenaBattleReportInfo> updateCache = m_dsBase.m_report._0024kNb(p1);
		m_dsBase.m_instanceId2CacheIndex.Remove(updateCache.Data.InstanceId);
		m_dsBase.m_report._0024jNb(p1, p2);
		m_dsBase.m_instanceId2CacheIndex.Add(p2.InstanceId, p1);
		m_dsBase._0024wHd();
	}

	public void _0024VTe(ArenaBattleReportInfo p1)
	{
		int value = m_dsBase.m_report._0024HNb(p1);
		m_dsBase.m_instanceId2CacheIndex.Add(p1.InstanceId, value);
		m_dsBase._0024wHd();
	}

	public void _0024wTe(ulong p1)
	{
		m_dsBase.m_report._0024kNb(m_dsBase.m_instanceId2CacheIndex.get_Item(p1)).Dirty = true;
		m_dsBase._0024wHd();
	}

	public List<ArenaBattleReportInfo> _0024WTe()
	{
		return m_dsBase.m_report._0024lNb();
	}

	public void _0024xTe(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.MineRank = p1;
		m_dsBase._0024wHd();
	}

	public int _0024XTe()
	{
		return m_dsBase.m_arenaPlayerInfo.MineRank;
	}

	public void _0024yTe(ulong p1)
	{
		m_dsBase.m_arenaPlayerInfo.RevengeBattleReportInstanceId = p1;
		m_dsBase._0024wHd();
	}

	public ulong _0024YTe()
	{
		return m_dsBase.m_arenaPlayerInfo.RevengeBattleReportInstanceId;
	}

	public void _0024zTe(ArenaPlayerSimpleInfo p1)
	{
		m_dsBase.m_arenaPlayerInfo.RevengeOpponent = p1;
		m_dsBase._0024wHd();
	}

	public ArenaPlayerSimpleInfo _0024ZTe()
	{
		return m_dsBase.m_arenaPlayerInfo.RevengeOpponent;
	}

	public List<ArenaPlayerCharActionInfo> _0024aue()
	{
		int curDefensiveBattleMapId = m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId;
		if (m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.ContainsKey(curDefensiveBattleMapId))
		{
			return m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.get_Item(curDefensiveBattleMapId).CharActionInfos;
		}
		return null;
	}

	public int _0024Aue()
	{
		return m_dsBase.m_arenaPlayerInfo.TicketCount;
	}

	public void _0024bue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.TicketCount += p1;
		m_dsBase._0024wHd();
	}

	public void _0024Bue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.TicketCount = p1;
		m_dsBase._0024wHd();
	}

	public int _0024cue()
	{
		return m_dsBase.m_arenaPlayerInfo.ManualFlushOpponentTimes;
	}

	public void _0024Cue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.ManualFlushOpponentTimes = p1;
		m_dsBase._0024wHd();
	}

	public ArenaPlayerSimpleInfo _0024due(int p1)
	{
		List<ArenaPlayerSimpleInfo> opponents = m_dsBase.m_arenaPlayerInfo.Opponents;
		if (p1 < 0 || p1 >= opponents.Count)
		{
			return null;
		}
		return m_dsBase.m_arenaPlayerInfo.Opponents.get_Item(p1);
	}

	public void _0024Due(ulong p1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024uTe(p1);
		if (arenaBattleReportInfo != null)
		{
			arenaBattleReportInfo.Status = ArenaBattleReportStatus.Revenged;
			_0024wTe(p1);
		}
	}

	public int _0024eue()
	{
		return m_dsBase.m_arenaPlayerInfo.BoughtTicketTimes;
	}

	public void _0024Eue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.BoughtTicketTimes = p1;
		m_dsBase._0024wHd();
	}

	public List<int> _0024fue()
	{
		return m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds;
	}

	public void _0024Fue(int p1)
	{
		if (p1 > 0 && !m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Contains(p1))
		{
			m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024gue()
	{
		m_dsBase.m_arenaPlayerInfo.OwnBattleMapIds.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Clear();
		m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.Clear();
		m_dsBase.m_arenaPlayerInfo.Exp = 0;
		m_dsBase.m_arenaPlayerInfo.Level = 1;
		m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendExp = 0;
		m_dsBase._0024wHd();
	}

	public int _0024Gue()
	{
		if (m_dsBase.m_arenaPlayerInfo == null)
		{
			DebugUtility._0024WDb("arena player info is null!");
			return 0;
		}
		return m_dsBase.m_arenaPlayerInfo.Season;
	}

	public void _0024hue(int p1, bool p2, int p3)
	{
		m_dsBase.m_arenaPlayerInfo.Season = p1;
		m_dsBase.m_arenaPlayerInfo.IsRoundRobin = p2;
		m_dsBase.m_arenaPlayerInfo.Round = p3;
		m_dsBase._0024wHd();
	}

	public bool _0024Hue()
	{
		return m_dsBase.m_arenaPlayerInfo.IsRoundRobin;
	}

	public int _0024iue()
	{
		return m_dsBase.m_arenaPlayerInfo.Round;
	}

	public int _0024Iue()
	{
		return m_dsBase.m_arenaPlayerInfo.Level;
	}

	public void _0024jue(int p1)
	{
		if (m_dsBase.m_arenaPlayerInfo.Level != p1)
		{
			m_dsBase.m_arenaPlayerInfo.Level = p1;
			m_dsBase._0024wHd();
		}
	}

	public int _0024Jue()
	{
		return m_dsBase.m_arenaPlayerInfo.Exp;
	}

	public void _0024kue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.Exp = p1;
		m_dsBase._0024wHd();
	}

	public List<int> _0024Kue()
	{
		return m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel;
	}

	public void _0024lue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.RewardReceivedLevel.Add(p1);
		m_dsBase._0024wHd();
	}

	public List<int> _0024Lue()
	{
		return m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds;
	}

	public void _0024mue(List<int> p1)
	{
		m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds.Clear();
		m_dsBase.m_arenaPlayerInfo.NextLevelRewardBattleMapIds.AddRange(p1);
		m_dsBase._0024wHd();
	}

	public IEnumerable<int> _0024ptc()
	{
		return m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds;
	}

	public void _0024Ptc(int p1)
	{
		if (!m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Contains(p1))
		{
			m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024qtc()
	{
		if (m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Count > 0)
		{
			m_dsBase.m_arenaPlayerInfo.CompletedAchievementIds.Clear();
			m_dsBase._0024wHd();
		}
	}

	public Dictionary<int, int> _0024Mue()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes;
	}

	public void _0024Nue(int p1, int p2)
	{
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.set_Item(p1, p2);
		m_dsBase._0024wHd();
	}

	public void _0024oue()
	{
		m_dsBase.m_arenaPlayerInfo.DefendMapId2SuccessTimes.Clear();
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Clear();
		m_dsBase._0024wHd();
	}

	public List<int> _0024Qtc()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds;
	}

	public void _0024pue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendAchievementReceivedIds.Add(p1);
		m_dsBase._0024wHd();
	}

	public int _0024Pue()
	{
		return m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId;
	}

	public void _0024que(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.CurDefensiveBattleMapId = p1;
		m_dsBase._0024wHd();
	}

	public ArenaDefensiveInfo _0024Que(int p1)
	{
		if (m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.ContainsKey(p1))
		{
			return m_dsBase.m_arenaPlayerInfo.BattleMap2Defensive.get_Item(p1);
		}
		return null;
	}

	public int _0024rue()
	{
		return m_dsBase.m_arenaPlayerInfo.SharedBattleRecordTimes;
	}

	public void _0024Rue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.SharedBattleRecordTimes = p1;
		m_dsBase._0024wHd();
	}

	public int _0024sue()
	{
		return m_dsBase.m_arenaPlayerInfo.DefendExp;
	}

	public void _0024Sue(int p1)
	{
		m_dsBase.m_arenaPlayerInfo.DefendExp = p1;
		m_dsBase._0024wHd();
	}
}
