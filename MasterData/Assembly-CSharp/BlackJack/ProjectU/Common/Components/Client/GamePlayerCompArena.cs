using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompArena(IGamePlayerCompOwner _1) : GamePlayerCompArenaBase(_1), IGamePlayerCompArena, IGamePlayerCompArenaBase, IGamePlayerComp, IGamePlayerArenaBase, IGamePlayerArena
{
	private IArenaDataContainer _0024Xcb;

	private IGamePlayerCompBattle _0024ycb;

	private readonly List<ArenaTopRankUserSummary> _0024Ycb = new List<ArenaTopRankUserSummary>();

	public List<ArenaTopRankUserSummary> ArenaTopRankPlayers => _0024Ycb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Xcb = m_dcBase as IArenaDataContainer;
		_0024ycb = m_compBattleBase as GamePlayerCompBattle;
		return true;
	}

	public DateTime _0024pHB()
	{
		if (!m_isArenaOpened || _0024OGD())
		{
			return DateTime.MinValue;
		}
		return TimeCaculate.GetInitialTimeNexPeriodDay(m_compBasicBase._0024NTd(), 1);
	}

	public void _0024dtd(ArenaBattleInfo _1, bool _1)
	{
		m_dcBase._0024Vse(_1);
		_1.Status = ArenaBattleReportStatus.Attack;
		_0024FGD(_1, _1: false);
	}

	public void _0024Dtd(ArenaBattleInfo _1)
	{
		m_dcBase._0024Vse(_1);
	}

	public void _0024etd(ulong _1, bool _1, ArenaBattleInfo _1)
	{
		m_dcBase._0024OSe(_1);
		m_dcBase._0024Vse(_1);
		_0024FGD(_1, _1: true);
	}

	public int _0024Etd(ulong _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024Gtd(_1);
		if (arenaBattleReportInfo != null)
		{
			string text = m_compBasicBase._0024ojD();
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

	public void _0024ftd(int _1, bool _1, BattleRecord _1)
	{
		if (_1 == 0)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024wse();
			if (arenaBattleInfo == null)
			{
				_0024HQB("FinishArenaBattle, defensiveBattleInfo is null");
				return;
			}
			BattleResultStatInfo battleResultStatInfo = _0024ycb._0024OTd();
			List<int> value = null;
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024ojD(), out value))
			{
				_0024HQB("GetUserFormationFailed!");
			}
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024MEb();
			_0024OlB(_1, arenaBattleInfo.IsAutoBattle, arenaBattleInfo.Difficulty, _1: false, value, _1, battleStatisticsInfo);
		}
		else
		{
			_0024xlB();
		}
	}

	public void _0024Ftd(List<ArenaPlayerSimpleInfo> _1, long _1)
	{
		if (m_dcBase._0024pse())
		{
			m_dcBase._0024vse(_1);
			m_dcBase._0024CSe(new DateTime(_1));
		}
	}

	public void _0024gtd(List<ArenaBattleReportInfo> _1, int _1)
	{
		m_dcBase._0024FSe();
		foreach (ArenaBattleReportInfo item in _1)
		{
			_0024Xcb._0024ueD(item);
		}
		m_dcBase.NextBattleReportIndex = (byte)_1;
	}

	public ArenaBattleReportInfo _0024Gtd(ulong _1)
	{
		return m_dcBase._0024fSe(_1);
	}

	public void _0024htd(ArenaPlayerInfo _1)
	{
		_0024Xcb._0024UeD(_1);
		_0024Xcb._0024Qse(_1: true);
		m_compPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.ArenaBattlePointsChange));
	}

	public void _0024Htd(bool _1)
	{
		if (!_1)
		{
			_0024UlB();
		}
	}

	public int _0024itd()
	{
		return m_dcBase._0024sse();
	}

	public int _0024Itd()
	{
		if (!m_isArenaOpened)
		{
			return 0;
		}
		List<ArenaPlayerCharActionInfo> list = _0024Xcb._0024lSe();
		int num = 0;
		foreach (ArenaPlayerCharActionInfo item in list)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(item.CharId);
			if (staticActor == null)
			{
				_0024HQB("玩家尚未拥有此英雄：" + item.CharId);
			}
			else
			{
				num += staticActor._0024dJC();
			}
		}
		return num;
	}

	public int _0024jtd()
	{
		return _0024Xcb._0024USe();
	}

	public int _0024Jtd()
	{
		return m_dcBase._0024cte();
	}

	public int _0024ktd()
	{
		return _0024Xcb._0024TSe();
	}

	public void _0024Ktd(int _1, bool _1, int _1, int _1, int _1, List<int> _1, ArenaSeasonHistoryInfo _1)
	{
		_0024gQB("OnArenaSeasonRefreshNtf seasonId:{0}", _1);
		_0024xGD(_1, _1, _1, null);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ArenaSeasonRefresh, _1);
		gameEventDefault.m_p6 = 1;
		if (_1 != null)
		{
			gameEventDefault.m_p2 = _1.SeasonId;
			gameEventDefault.m_p3 = _1.Round;
			gameEventDefault.m_p4 = _1.LevelId;
			gameEventDefault.m_p5 = _1.ArenaPoints;
		}
		m_compEventPipeBase._0024QsD(gameEventDefault);
		_0024Xcb._0024xSe(_1);
	}
}
