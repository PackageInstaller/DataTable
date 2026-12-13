using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompArena(IGamePlayerCompOwner _1) : GamePlayerCompArenaBase(_1), IGamePlayerCompArena, IGamePlayerCompArenaBase, IGamePlayerComp, IGamePlayerArenaBase, IGamePlayerArena
{
	private IArenaDataContainer _0024cAb;

	private IGamePlayerCompBattle _0024CAb;

	private readonly List<ArenaTopRankUserSummary> _0024dAb = new List<ArenaTopRankUserSummary>();

	public List<ArenaTopRankUserSummary> ArenaTopRankPlayers => _0024dAb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024cAb = m_dcBase as IArenaDataContainer;
		_0024CAb = m_compBattleBase as GamePlayerCompBattle;
		return true;
	}

	public DateTime _0024DhB()
	{
		if (!m_isArenaOpened || _0024qBD())
		{
			return DateTime.MinValue;
		}
		return TimeCaculate.GetInitialTimeNexPeriodDay(m_compBasicBase._0024Jpd(), 1);
	}

	public void _0024zod(ArenaBattleInfo _1, bool _1)
	{
		m_dcBase._0024Bme(_1);
		_1.Status = ArenaBattleReportStatus.Attack;
		_0024hBD(_1, _1: false);
	}

	public void _0024Zod(ArenaBattleInfo _1)
	{
		m_dcBase._0024Bme(_1);
	}

	public void _0024aOd(ulong _1, bool _1, ArenaBattleInfo _1)
	{
		m_dcBase._0024Ume(_1);
		m_dcBase._0024Bme(_1);
		_0024hBD(_1, _1: true);
	}

	public int _0024AOd(ulong _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024COd(_1);
		if (arenaBattleReportInfo != null)
		{
			string text = m_compBasicBase._0024PeD();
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

	public void _0024bOd(int _1, bool _1, BattleRecord _1)
	{
		if (_1 == 0)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024cme();
			if (arenaBattleInfo == null)
			{
				_0024MPB("FinishArenaBattle, defensiveBattleInfo is null");
				return;
			}
			BattleResultStatInfo battleResultStatInfo = _0024CAb._0024Kpd();
			List<int> value = null;
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024PeD(), out value))
			{
				_0024MPB("GetUserFormationFailed!");
			}
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024lEb();
			_0024PkB(_1, arenaBattleInfo.IsAutoBattle, arenaBattleInfo.Difficulty, _1: false, value, _1, battleStatisticsInfo);
		}
		else
		{
			_0024ykB();
		}
	}

	public void _0024BOd(List<ArenaPlayerSimpleInfo> _1, long _1)
	{
		if (m_dcBase._0024vLe())
		{
			m_dcBase._0024bme(_1);
			m_dcBase._0024Ime(new DateTime(_1));
		}
	}

	public void _0024cOd(List<ArenaBattleReportInfo> _1, int _1)
	{
		m_dcBase._0024Lme();
		foreach (ArenaBattleReportInfo item in _1)
		{
			_0024cAb._0024Wzd(item);
		}
		m_dcBase.NextBattleReportIndex = (byte)_1;
	}

	public ArenaBattleReportInfo _0024COd(ulong _1)
	{
		return m_dcBase._0024lme(_1);
	}

	public void _0024dOd(ArenaPlayerInfo _1)
	{
		_0024cAb._0024xzd(_1);
		_0024cAb._0024WLe(_1: true);
		m_compPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.ArenaBattlePointsChange));
	}

	public void _0024DOd(bool _1)
	{
		if (!_1)
		{
			_0024VkB();
		}
	}

	public int _0024eOd()
	{
		return m_dcBase._0024yLe();
	}

	public int _0024EOd()
	{
		if (!m_isArenaOpened)
		{
			return 0;
		}
		List<ArenaPlayerCharActionInfo> list = _0024cAb._0024rme();
		int num = 0;
		foreach (ArenaPlayerCharActionInfo item in list)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item.CharId);
			if (staticActor == null)
			{
				_0024MPB("玩家尚未拥有此英雄：" + item.CharId);
			}
			else
			{
				num += staticActor._0024GfC();
			}
		}
		return num;
	}

	public int _0024fOd()
	{
		return _0024cAb._0024AMe();
	}

	public int _0024FOd()
	{
		return m_dcBase._0024iMe();
	}

	public int _0024gOd()
	{
		return _0024cAb._0024Zme();
	}

	public void _0024GOd(int _1, bool _1, int _1, int _1, int _1, List<int> _1, ArenaSeasonHistoryInfo _1)
	{
		_0024lPB("OnArenaSeasonRefreshNtf seasonId:{0}", _1);
		_0024YBD(_1, _1, _1, null);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ArenaSeasonRefresh, _1);
		gameEventDefault.m_p6 = 1;
		if (_1 != null)
		{
			gameEventDefault.m_p2 = _1.SeasonId;
			gameEventDefault.m_p3 = _1.Round;
			gameEventDefault.m_p4 = _1.LevelId;
			gameEventDefault.m_p5 = _1.ArenaPoints;
		}
		m_compEventPipeBase._0024AnD(gameEventDefault);
		_0024cAb._0024dMe(_1);
	}
}
