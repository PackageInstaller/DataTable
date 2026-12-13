namespace BlackJack.ProjectU.Common;

public static class FightCmdGenerator
{
	public static FightCmd _0024HHb(int _1, Grid2D _1, int _1, Grid2D _1, Grid2D _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.CastSkill,
			m_actorId = _1,
			m_moveTo = _1,
			m_param1 = _1._0024yEb(),
			m_param2 = _1._0024yEb(),
			m_param3 = _1
		};
	}

	public static FightCmd _0024iHb(int _1, Grid2D _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.Wait,
			m_actorId = _1,
			m_moveTo = _1
		};
	}

	public static FightCmd _0024IHb(int _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.Choose,
			m_param1 = _1
		};
	}

	public static FightCmd _0024jHb(int _1, int _1, Grid2D _1, Grid2D _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.CastFaBaoSkill,
			m_actorId = _1,
			m_param1 = _1._0024yEb(),
			m_param2 = _1._0024yEb(),
			m_param3 = _1
		};
	}

	public static FightCmd _0024JHb(int _1, int _1, Grid2D _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.SummonHuanShou,
			m_param1 = _1,
			m_param2 = _1,
			m_param3 = _1._0024yEb()
		};
	}

	public static FightCmd _0024kHb(BattleTeamType _1, int _1, int _1, int _1, int _1, Grid2D _1, Grid2D _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.PlayCard,
			m_actorId = _1,
			m_param1 = _1._0024yEb(),
			m_param2 = _1._0024yEb(),
			m_param3 = _1,
			m_param4 = _1,
			m_extraInfo = 
			{
				m_curTurn = _1,
				m_battleTeamType = _1
			}
		};
	}

	public static FightCmd _0024KHb(int _1, BattleTeamType _1, int _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.EndTurn,
			m_param1 = _1,
			m_extraInfo = 
			{
				m_curTurn = _1,
				m_battleTeamType = _1
			}
		};
	}

	public static FightCmd _0024lHb(BattleTeamType _1, int _1, int _1, int _1, Grid2D _1, Grid2D _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.CastMonsterRefinerSpell,
			m_actorId = _1,
			m_param1 = _1._0024yEb(),
			m_param2 = _1._0024yEb(),
			m_param4 = _1,
			m_extraInfo = 
			{
				m_curTurn = _1,
				m_battleTeamType = _1
			}
		};
	}

	public static FightCmd _0024LHb(string _1, BattleTeamType _1, int _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.GMCmd,
			m_strParam = _1,
			m_extraInfo = 
			{
				m_curTurn = _1,
				m_battleTeamType = _1
			}
		};
	}
}
