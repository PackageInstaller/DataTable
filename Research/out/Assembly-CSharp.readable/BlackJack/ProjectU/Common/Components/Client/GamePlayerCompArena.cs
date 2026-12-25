using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompArena(IGamePlayerCompOwner p1) : GamePlayerCompArenaBase(p1), IGamePlayerCompArena, IGamePlayerCompArenaBase, IGamePlayerComp, IGamePlayerArenaBase, IGamePlayerArena
{
	private IArenaDataContainer _0024vCb;

	private IGamePlayerCompBattle _0024VCb;

	private readonly List<ArenaTopRankUserSummary> _0024wCb = new List<ArenaTopRankUserSummary>();

	public List<ArenaTopRankUserSummary> ArenaTopRankPlayers => _0024wCb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024vCb = m_dcBase as IArenaDataContainer;
		_0024VCb = m_compBattleBase as GamePlayerCompBattle;
		return true;
	}

	public DateTime _0024XiB()
	{
		if (!m_isArenaOpened || _0024QHD())
		{
			return DateTime.MinValue;
		}
		return TimeCaculate.GetInitialTimeNexPeriodDay(m_compBasicBase._0024PUd(), 1);
	}

	public void _0024fud(ArenaBattleInfo p1, bool p2)
	{
		m_dcBase._0024KTe(p1);
		p1.Status = ArenaBattleReportStatus.Attack;
		_0024HHD(p2, p2: false);
	}

	public void _0024Fud(ArenaBattleInfo p1)
	{
		m_dcBase._0024KTe(p1);
	}

	public void _0024gud(ulong p1, bool p2, ArenaBattleInfo p3)
	{
		m_dcBase._0024Due(p1);
		m_dcBase._0024KTe(p3);
		_0024HHD(p2, p2: true);
	}

	public int _0024Gud(ulong p1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024Iud(p1);
		if (arenaBattleReportInfo != null)
		{
			string text = m_compBasicBase._0024qkD();
			if (arenaBattleReportInfo.AttackerInfo.UserId == text)
			{
				return arenaBattleReportInfo.AttackerInfo.GotArenaPoints;
			}
			if (arenaBattleReportInfo.DefenderInfo.UserId == text)
			{
				return arenaBattleReportInfo.DefenderInfo.GotArenaPoints;
			}
		}
		return 0;
	}

	public void _0024hud(int p1, bool p2, BattleRecord p3)
	{
		if (p1 == 0)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024lTe();
			if (arenaBattleInfo == null)
			{
				_0024qrB("FinishArenaBattle, defensiveBattleInfo is null");
				return;
			}
			BattleResultStatInfo battleResultStatInfo = _0024VCb._0024QUd();
			List<int> value = null;
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024qkD(), out value))
			{
				_0024qrB("GetUserFormationFailed!");
			}
			BattleStatisticsInfo p4 = battleResultStatInfo._0024Sfb();
			_0024xLB(p2, arenaBattleInfo.IsAutoBattle, arenaBattleInfo.Difficulty, p4: false, value, p3, p4);
		}
		else
		{
			_0024FmB();
		}
	}

	public void _0024Hud(List<ArenaPlayerSimpleInfo> p1, long p2)
	{
		if (m_dcBase._0024eTe())
		{
			m_dcBase._0024kTe(p1);
			m_dcBase._0024RTe(new DateTime(p2));
		}
	}

	public void _0024iud(List<ArenaBattleReportInfo> p1, int p2)
	{
		m_dcBase._0024UTe();
		foreach (ArenaBattleReportInfo item in p1)
		{
			_0024vCb._0024wfD(item);
		}
		m_dcBase.NextBattleReportIndex = (byte)p2;
	}

	public ArenaBattleReportInfo _0024Iud(ulong p1)
	{
		return m_dcBase._0024uTe(p1);
	}

	public void _0024jud(ArenaPlayerInfo p1)
	{
		_0024vCb._0024WfD(p1);
		_0024vCb._0024FTe(p1: true);
		m_compPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.ArenaBattlePointsChange));
	}

	public void _0024Jud(bool p1)
	{
		if (!p1)
		{
			_0024dmB();
		}
	}

	public int _0024kud()
	{
		return m_dcBase._0024hTe();
	}

	public int _0024Kud()
	{
		if (!m_isArenaOpened)
		{
			return 0;
		}
		List<ArenaPlayerCharActionInfo> list = _0024vCb._0024aue();
		int num = 0;
		foreach (ArenaPlayerCharActionInfo item in list)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(item.CharId);
			if (staticActor == null)
			{
				_0024qrB("玩家尚未拥有此英雄：" + item.CharId);
			}
			else
			{
				num += staticActor._0024AKC();
			}
		}
		return num;
	}

	public int _0024lud()
	{
		return _0024vCb._0024Jue();
	}

	public int _0024Lud()
	{
		return m_dcBase._0024rue();
	}

	public int _0024mud()
	{
		return _0024vCb._0024Iue();
	}

	public void _0024Mud(int p1, bool p2, int p3, int p4, int p5, List<int> p6, ArenaSeasonHistoryInfo p7)
	{
		_0024OrB("OnArenaSeasonRefreshNtf seasonId:{0}", p1);
		_0024zHD(p1, p2, p3, null);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ArenaSeasonRefresh, p1);
		gameEventDefault.m_p6 = 1;
		if (p7 != null)
		{
			gameEventDefault.m_p2 = p7.SeasonId;
			gameEventDefault.m_p3 = p7.Round;
			gameEventDefault.m_p4 = p7.LevelId;
			gameEventDefault.m_p5 = p7.ArenaPoints;
		}
		m_compEventPipeBase._0024StD(gameEventDefault);
		_0024vCb._0024mue(p6);
	}
}
