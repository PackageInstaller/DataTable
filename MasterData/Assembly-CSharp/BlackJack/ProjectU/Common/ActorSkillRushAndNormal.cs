using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillRushAndNormal : ActorSkillNonNormalAttackBase
{
	public ActorSkillRushAndNormal(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		if (!(p1._0024tH() is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!m_charOwner._0024fj(battleActorChar, out var p2, out var p3))
		{
			return false;
		}
		if (_0024lgA())
		{
			return _0024NgA(p1, battleActorChar, p2, p3);
		}
		foreach (Grid2D item in Grid2D._0024IFb(p2, p3))
		{
			BattleGrid battleGrid = m_env._0024avC(item.X, item.Y);
			if (battleGrid == null)
			{
				return false;
			}
			BattleActorChar battleActorChar2 = battleGrid._0024JH();
			if (battleActorChar2 != null)
			{
				if (battleActorChar2 != battleActorChar)
				{
					return false;
				}
			}
			else if (!battleGrid._0024FH(m_charOwner))
			{
				return false;
			}
		}
		return true;
	}

	protected override void _0024tTC()
	{
		base._0024tTC();
		BattleGrid battleGrid = m_owner._0024oGC();
		BattleGrid battleGrid2 = _0024ogA();
		if (battleGrid == null || battleGrid2 == null)
		{
			return;
		}
		Grid2D p = battleGrid._0024DH();
		Grid2D p2 = battleGrid2._0024DH();
		if (!Grid2D._0024iFb(p, p2))
		{
			return;
		}
		_0024kgA(battleGrid);
		_0024kgA(battleGrid2);
		foreach (Grid2D item in Grid2D._0024IFb(p, p2))
		{
			BattleGrid battleGrid3 = m_env._0024avC(item.X, item.Y);
			if (battleGrid3 != null)
			{
				_0024kgA(battleGrid3);
			}
		}
	}

	private void _0024kgA(BattleGrid p1)
	{
		if (!m_skillPipeGridList.Contains(p1))
		{
			m_skillPipeGridList.Add(p1);
		}
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		BattleGrid battleGrid = _0024ogA();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		int num = _0024mgA();
		if (num > 0)
		{
			_0024ngA(num);
		}
		if (battleGrid != null && battleGrid != m_owner._0024oGC())
		{
			int num2 = _0024KgA();
			bool flag = false;
			if (num2 > 0)
			{
				flag = true;
				m_owner._0024hAb();
				int p4 = m_owner._0024wgC();
				m_owner._0024Hbb(p4);
				m_owner._0024hbb(p4, num2, p4: true);
			}
			if (_0024LgA())
			{
				_0024PgA(battleGrid);
			}
			BattlePassiveMoveHelper._0024gdb(m_env._0024ERC(), m_charOwner, battleGrid, p4: true, p5: false, actionProcessAttackBase?.m_id ?? 0);
			if (flag)
			{
				m_owner._0024hAb();
			}
			m_charOwner._0024fjC(m_owner._0024wgC());
		}
		_0024MhA(p1);
	}

	public override BattleGrid _0024KTC()
	{
		return _0024ogA() ?? base._0024KTC();
	}

	private int _0024KgA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	private bool _0024lgA()
	{
		if (m_conf.FuncParams.Count > 1)
		{
			return m_conf.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	private bool _0024LgA()
	{
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	private int _0024mgA()
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return 0;
	}

	private int _0024MgA()
	{
		if (m_conf.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(4);
	}

	private void _0024ngA(int p1)
	{
		BattleActorBase p2 = null;
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (BattleGrid skillPipeGrid in m_skillPipeGridList)
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024ERC()._0024Ggd(p1, (int)m_owner._0024BGC(), m_owner._0024bGC(), skillPipeGrid._0024DH().m_x, skillPipeGrid._0024DH().m_y, 0, out p2, out var _, m_owner))
			{
				if (p2 is BattleActorGroundBuf battleActorGroundBuf)
				{
					battleActorGroundBuf._0024icA(m_owner._0024wgC());
				}
				m_owner._0024QAb(m_owner, p2);
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024hAb();
		m_env._0024ERC()._0024Ngd();
	}

	private bool _0024NgA(BattleGrid p1, BattleActorChar p2, Grid2D p3, Grid2D p4)
	{
		BattleGrid battleGrid = _0024OgA(p1);
		if (battleGrid == null)
		{
			return false;
		}
		if (Grid2D._0024gFb(p4, battleGrid._0024DH()) != 1)
		{
			if (!p2._0024LI())
			{
				return false;
			}
			foreach (Grid2D item in Grid2D._0024IFb(p4, battleGrid._0024DH()))
			{
				BattleGrid battleGrid2 = m_env._0024avC(item.X, item.Y);
				if (battleGrid2 == null)
				{
					return false;
				}
				if (battleGrid2._0024JH() != p2)
				{
					return false;
				}
			}
		}
		List<Grid2D> list = Grid2D._0024IFb(p3, p4);
		BattleActorChar battleActorChar = p2;
		int num = Grid2D._0024gFb(p4, p3);
		foreach (Grid2D item2 in list)
		{
			BattleGrid battleGrid3 = m_env._0024avC(item2.X, item2.Y);
			if (battleGrid3 == null)
			{
				return false;
			}
			BattleActorChar battleActorChar2 = battleGrid3._0024JH();
			if (battleActorChar2 != null && battleActorChar2 != m_charOwner && battleActorChar2 != p2 && !BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar2))
			{
				int num2 = Grid2D._0024gFb(item2, p3);
				if (num2 < num)
				{
					battleActorChar = battleActorChar2;
					num = num2;
				}
			}
		}
		return battleActorChar == p2;
	}

	private BattleGrid _0024ogA()
	{
		return _0024OgA(m_skillPipeSelectGrid);
	}

	private BattleGrid _0024OgA(BattleGrid p1)
	{
		if (p1 == null)
		{
			return null;
		}
		if (!(p1._0024tH() is BattleActorChar battleActorChar))
		{
			return null;
		}
		if (!m_charOwner._0024fj(battleActorChar, out var p2, out var p3))
		{
			return null;
		}
		List<Grid2D> list = Grid2D._0024IFb(p2, p3);
		list.Add(p2);
		int num = int.MaxValue;
		BattleGrid battleGrid = null;
		for (int i = 0; i < list.Count; i++)
		{
			BattleGrid battleGrid2 = m_env._0024avC(list.get_Item(i).X, list.get_Item(i).Y);
			if (battleGrid2 != null && battleGrid2._0024JH() != battleActorChar && (!_0024lgA() || _0024pgA(battleGrid2)))
			{
				int num2 = Grid2D._0024gFb(list.get_Item(i), p3);
				if (num2 < num)
				{
					num = num2;
					battleGrid = battleGrid2;
				}
			}
		}
		if (battleGrid == null)
		{
			BattleGrid battleGrid3 = m_env._0024ZUC(p2);
			if (_0024lgA())
			{
				if (list.Count == 0 && _0024pgA(battleGrid3))
				{
					battleGrid = battleGrid3;
				}
			}
			else
			{
				battleGrid = battleGrid3;
			}
		}
		return battleGrid;
	}

	private bool _0024pgA(BattleGrid p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1._0024FH(m_charOwner))
		{
			return true;
		}
		BattleActorChar battleActorChar = p1._0024JH();
		if (battleActorChar != null && battleActorChar != m_charOwner)
		{
			return false;
		}
		if (!_0024LgA())
		{
			return false;
		}
		BattleActorFacilitie p2 = p1._0024oH();
		if (!_0024QgA(p2))
		{
			return false;
		}
		return p1._0024gH(m_charOwner._0024jI(), p2: true);
	}

	private void _0024PgA(BattleGrid p1)
	{
		BattleGrid battleGrid = m_owner._0024oGC();
		if (battleGrid == null || p1 == null)
		{
			return;
		}
		_0024qgA(p1);
		Grid2D p2 = battleGrid._0024DH();
		Grid2D p3 = p1._0024DH();
		if (!Grid2D._0024iFb(p2, p3))
		{
			return;
		}
		foreach (Grid2D item in Grid2D._0024IFb(p2, p3))
		{
			BattleGrid battleGrid2 = m_env._0024avC(item.X, item.Y);
			if (battleGrid2 != null && battleGrid2 != battleGrid && battleGrid2 != p1)
			{
				_0024qgA(battleGrid2);
			}
		}
	}

	private void _0024qgA(BattleGrid p1)
	{
		BattleActorFacilitie battleActorFacilitie = p1._0024oH();
		if (_0024QgA(battleActorFacilitie))
		{
			battleActorFacilitie._0024KkC();
			battleActorFacilitie._0024uAb(battleActorFacilitie, p3: false);
		}
	}

	private bool _0024QgA(BattleActorFacilitie p1)
	{
		if (p1 == null)
		{
			return false;
		}
		int num = _0024MgA();
		if (num != 0 && p1._0024ihC(num) != null)
		{
			return false;
		}
		BattleTeamType p2 = m_owner._0024BGC();
		BattleTeamType battleTeamType = p1._0024BGC();
		if (battleTeamType == BattleTeamType.Env || battleTeamType._0024dYA())
		{
			return false;
		}
		if (p2._0024cYA())
		{
			return battleTeamType._0024CYA();
		}
		if (p2._0024CYA())
		{
			return battleTeamType._0024cYA();
		}
		return false;
	}
}
