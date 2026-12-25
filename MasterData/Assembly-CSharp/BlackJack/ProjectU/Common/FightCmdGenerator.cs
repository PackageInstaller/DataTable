namespace BlackJack.ProjectU.Common;

public static class FightCmdGenerator
{
	public static FightCmd _0024Nib(int p1, Grid2D p2, int p3, Grid2D p4, Grid2D p5)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.CastSkill,
			m_actorId = p1,
			m_moveTo = p2,
			m_param1 = p4._0024eFb(),
			m_param2 = p5._0024eFb(),
			m_param3 = p3
		};
	}

	public static FightCmd _0024oib(int p1, Grid2D p2)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.Wait,
			m_actorId = p1,
			m_moveTo = p2
		};
	}

	public static FightCmd _0024Oib(int p1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.Choose,
			m_param1 = p1
		};
	}

	public static FightCmd _0024pib(int p1, int p2, Grid2D p3, Grid2D p4)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.CastFaBaoSkill,
			m_actorId = p1,
			m_param1 = p3._0024eFb(),
			m_param2 = p4._0024eFb(),
			m_param3 = p2
		};
	}

	public static FightCmd _0024Pib(int p1, int p2, Grid2D p3)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.SummonHuanShou,
			m_param1 = p1,
			m_param2 = p2,
			m_param3 = p3._0024eFb()
		};
	}

	public static FightCmd _0024qib(BattleTeamType p1, int p2, int p3, int p4, int p5, Grid2D p6, Grid2D p7)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.PlayCard,
			m_actorId = p2,
			m_param1 = p6._0024eFb(),
			m_param2 = p7._0024eFb(),
			m_param3 = p3,
			m_param4 = p4,
			m_extraInfo = 
			{
				m_curTurn = p5,
				m_battleTeamType = p1
			}
		};
	}

	public static FightCmd _0024Qib(int p1, BattleTeamType p2, int p3)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.EndTurn,
			m_param1 = p1,
			m_extraInfo = 
			{
				m_curTurn = p3,
				m_battleTeamType = p2
			}
		};
	}

	public static FightCmd _0024rib(BattleTeamType p1, int p2, int p3, int p4, Grid2D p5, Grid2D p6)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.CastMonsterRefinerSpell,
			m_actorId = p2,
			m_param1 = p5._0024eFb(),
			m_param2 = p6._0024eFb(),
			m_param4 = p3,
			m_extraInfo = 
			{
				m_curTurn = p4,
				m_battleTeamType = p1
			}
		};
	}

	public static FightCmd _0024Rib(string p1, BattleTeamType p2, int p3)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.GMCmd,
			m_strParam = p1,
			m_extraInfo = 
			{
				m_curTurn = p3,
				m_battleTeamType = p2
			}
		};
	}
}
