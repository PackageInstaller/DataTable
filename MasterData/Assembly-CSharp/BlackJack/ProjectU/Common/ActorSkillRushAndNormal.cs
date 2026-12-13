using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillRushAndNormal : ActorSkillNonNormalAttackBase
{
	public ActorSkillRushAndNormal(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		if (!(_1._0024SH() is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!m_charOwner._0024fj(battleActorChar, out var _2, out var _3))
		{
			return false;
		}
		if (_0024BgA())
		{
			return _0024egA(_1, battleActorChar, _2, _3);
		}
		foreach (Grid2D item in Grid2D._0024bfb(_2, _3))
		{
			BattleGrid battleGrid = m_env._0024dPC(item.X, item.Y);
			if (battleGrid == null)
			{
				return false;
			}
			BattleActorChar battleActorChar2 = battleGrid._0024jH();
			if (battleActorChar2 != null)
			{
				if (battleActorChar2 != battleActorChar)
				{
					return false;
				}
			}
			else if (!battleGrid._0024fH(m_charOwner))
			{
				return false;
			}
		}
		return true;
	}

	protected override void _0024WoC()
	{
		base._0024WoC();
		BattleGrid battleGrid = m_owner._0024WbC();
		BattleGrid battleGrid2 = _0024EgA();
		if (battleGrid == null || battleGrid2 == null)
		{
			return;
		}
		Grid2D grid2D = battleGrid._0024dH();
		Grid2D grid2D2 = battleGrid2._0024dH();
		if (!Grid2D._0024Afb(grid2D, grid2D2))
		{
			return;
		}
		_0024AgA(battleGrid);
		_0024AgA(battleGrid2);
		foreach (Grid2D item in Grid2D._0024bfb(grid2D, grid2D2))
		{
			BattleGrid battleGrid3 = m_env._0024dPC(item.X, item.Y);
			if (battleGrid3 != null)
			{
				_0024AgA(battleGrid3);
			}
		}
	}

	private void _0024AgA(BattleGrid _1)
	{
		if (!m_skillPipeGridList.Contains(_1))
		{
			m_skillPipeGridList.Add(_1);
		}
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		BattleGrid battleGrid = _0024EgA();
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		int num = _0024CgA();
		if (num > 0)
		{
			_0024DgA(num);
		}
		if (battleGrid != null && battleGrid != m_owner._0024WbC())
		{
			int num2 = _0024bgA();
			bool flag = false;
			if (num2 > 0)
			{
				flag = true;
				m_owner._0024bab();
				int num3 = m_owner._0024EbC();
				m_owner._0024BAb(num3);
				m_owner._0024bAb(num3, num2, _1: true);
			}
			if (_0024cgA())
			{
				_0024ggA(battleGrid);
			}
			BattlePassiveMoveHelper._0024Zcb(m_env._0024JmC(), m_charOwner, battleGrid, _1: true, _1: false, actionProcessAttackBase?.m_id ?? 0);
			if (flag)
			{
				m_owner._0024bab();
			}
			m_charOwner._0024NDC(m_owner._0024EbC());
		}
		_0024bhA(_1);
	}

	public override BattleGrid _0024poC()
	{
		return _0024EgA() ?? base._0024poC();
	}

	private int _0024bgA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	private bool _0024BgA()
	{
		if (m_conf.FuncParams.Count > 1)
		{
			return m_conf.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	private bool _0024cgA()
	{
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	private int _0024CgA()
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return 0;
	}

	private int _0024dgA()
	{
		if (m_conf.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(4);
	}

	private void _0024DgA(int _1)
	{
		BattleActorBase _2 = null;
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (BattleGrid skillPipeGrid in m_skillPipeGridList)
		{
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024JmC()._0024CAd(_1, (int)m_owner._0024kbC(), m_owner._0024JbC(), skillPipeGrid._0024dH().m_x, skillPipeGrid._0024dH().m_y, 0, out _2, out var _, m_owner))
			{
				if (_2 is BattleActorGroundBuf battleActorGroundBuf)
				{
					battleActorGroundBuf._0024FcA(m_owner._0024EbC());
				}
				m_owner._0024Kab(m_owner, _2);
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024bab();
		m_env._0024JmC()._0024JAd();
	}

	private bool _0024egA(BattleGrid _1, BattleActorChar _1, Grid2D _1, Grid2D _1)
	{
		BattleGrid battleGrid = _0024fgA(_1);
		if (battleGrid == null)
		{
			return false;
		}
		if (Grid2D._0024YEb(_1, battleGrid._0024dH()) != 1)
		{
			if (!_1._0024LI())
			{
				return false;
			}
			foreach (Grid2D item in Grid2D._0024bfb(_1, battleGrid._0024dH()))
			{
				BattleGrid battleGrid2 = m_env._0024dPC(item.X, item.Y);
				if (battleGrid2 == null)
				{
					return false;
				}
				if (battleGrid2._0024jH() != _1)
				{
					return false;
				}
			}
		}
		List<Grid2D> list = Grid2D._0024bfb(_1, _1);
		BattleActorChar battleActorChar = _1;
		int num = Grid2D._0024YEb(_1, _1);
		foreach (Grid2D item2 in list)
		{
			BattleGrid battleGrid3 = m_env._0024dPC(item2.X, item2.Y);
			if (battleGrid3 == null)
			{
				return false;
			}
			BattleActorChar battleActorChar2 = battleGrid3._0024jH();
			if (battleActorChar2 != null && battleActorChar2 != m_charOwner && battleActorChar2 != _1 && !BattleTeamTypeRelationship._0024FyA(m_owner, battleActorChar2))
			{
				int num2 = Grid2D._0024YEb(item2, _1);
				if (num2 < num)
				{
					battleActorChar = battleActorChar2;
					num = num2;
				}
			}
		}
		return battleActorChar == _1;
	}

	private BattleGrid _0024EgA()
	{
		return _0024fgA(m_skillPipeSelectGrid);
	}

	private BattleGrid _0024fgA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (!(_1._0024SH() is BattleActorChar battleActorChar))
		{
			return null;
		}
		if (!m_charOwner._0024fj(battleActorChar, out var _2, out var _3))
		{
			return null;
		}
		List<Grid2D> list = Grid2D._0024bfb(_2, _3);
		list.Add(_2);
		int num = int.MaxValue;
		BattleGrid battleGrid = null;
		for (int i = 0; i < list.Count; i++)
		{
			BattleGrid battleGrid2 = m_env._0024dPC(list.get_Item(i).X, list.get_Item(i).Y);
			if (battleGrid2 != null && battleGrid2._0024jH() != battleActorChar && (!_0024BgA() || _0024FgA(battleGrid2)))
			{
				int num2 = Grid2D._0024YEb(list.get_Item(i), _3);
				if (num2 < num)
				{
					num = num2;
					battleGrid = battleGrid2;
				}
			}
		}
		if (battleGrid == null)
		{
			BattleGrid battleGrid3 = m_env._0024CPC(_2);
			if (_0024BgA())
			{
				if (list.Count == 0 && _0024FgA(battleGrid3))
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

	private bool _0024FgA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1._0024fH(m_charOwner))
		{
			return true;
		}
		BattleActorChar battleActorChar = _1._0024jH();
		if (battleActorChar != null && battleActorChar != m_charOwner)
		{
			return false;
		}
		if (!_0024cgA())
		{
			return false;
		}
		BattleActorFacilitie battleActorFacilitie = _1._0024NH();
		if (!_0024hgA(battleActorFacilitie))
		{
			return false;
		}
		return _1._0024FH(m_charOwner._0024jI(), _1: true);
	}

	private void _0024ggA(BattleGrid _1)
	{
		BattleGrid battleGrid = m_owner._0024WbC();
		if (battleGrid == null || _1 == null)
		{
			return;
		}
		_0024GgA(_1);
		Grid2D grid2D = battleGrid._0024dH();
		Grid2D grid2D2 = _1._0024dH();
		if (!Grid2D._0024Afb(grid2D, grid2D2))
		{
			return;
		}
		foreach (Grid2D item in Grid2D._0024bfb(grid2D, grid2D2))
		{
			BattleGrid battleGrid2 = m_env._0024dPC(item.X, item.Y);
			if (battleGrid2 != null && battleGrid2 != battleGrid && battleGrid2 != _1)
			{
				_0024GgA(battleGrid2);
			}
		}
	}

	private void _0024GgA(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024NH();
		if (_0024hgA(battleActorFacilitie))
		{
			battleActorFacilitie._0024SEC();
			battleActorFacilitie._0024oab(battleActorFacilitie, false);
		}
	}

	private bool _0024hgA(BattleActorFacilitie _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = _0024dgA();
		if (num != 0 && _1._0024QBC(num) != null)
		{
			return false;
		}
		BattleTeamType battleTeamType = m_owner._0024kbC();
		BattleTeamType battleTeamType2 = _1._0024kbC();
		if (battleTeamType2 == BattleTeamType.Env || battleTeamType2._0024HyA())
		{
			return false;
		}
		if (battleTeamType._0024GyA())
		{
			return battleTeamType2._0024hyA();
		}
		if (battleTeamType._0024hyA())
		{
			return battleTeamType2._0024GyA();
		}
		return false;
	}
}
