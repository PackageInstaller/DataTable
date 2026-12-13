using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillRushAndNormal : ActorSkillNonNormalAttackBase
{
	public ActorSkillRushAndNormal(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		if (!(_1._0024tH() is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!m_charOwner._0024fj(battleActorChar, out var _2, out var _3))
		{
			return false;
		}
		if (_0024zFA())
		{
			return _0024bgA(_1, battleActorChar, _2, _3);
		}
		foreach (Grid2D item in Grid2D._0024Cfb(_2, _3))
		{
			BattleGrid battleGrid = m_env._0024ZTC(item.X, item.Y);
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

	protected override void _0024tSC()
	{
		base._0024tSC();
		BattleGrid battleGrid = m_owner._0024SFC();
		BattleGrid battleGrid2 = _0024BgA();
		if (battleGrid == null || battleGrid2 == null)
		{
			return;
		}
		Grid2D grid2D = battleGrid._0024DH();
		Grid2D grid2D2 = battleGrid2._0024DH();
		if (!Grid2D._0024cfb(grid2D, grid2D2))
		{
			return;
		}
		_0024yFA(battleGrid);
		_0024yFA(battleGrid2);
		foreach (Grid2D item in Grid2D._0024Cfb(grid2D, grid2D2))
		{
			BattleGrid battleGrid3 = m_env._0024ZTC(item.X, item.Y);
			if (battleGrid3 != null)
			{
				_0024yFA(battleGrid3);
			}
		}
	}

	private void _0024yFA(BattleGrid _1)
	{
		if (!m_skillPipeGridList.Contains(_1))
		{
			m_skillPipeGridList.Add(_1);
		}
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		BattleGrid battleGrid = _0024BgA();
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		int num = _0024agA();
		if (num > 0)
		{
			_0024AgA(num);
		}
		if (battleGrid != null && battleGrid != m_owner._0024SFC())
		{
			int num2 = _0024YFA();
			bool flag = false;
			if (num2 > 0)
			{
				flag = true;
				m_owner._0024Cab();
				int num3 = m_owner._0024AFC();
				m_owner._0024dAb(num3);
				m_owner._0024CAb(num3, num2, _1: true);
			}
			if (_0024ZFA())
			{
				_0024dgA(battleGrid);
			}
			BattlePassiveMoveHelper._0024bCb(m_env._0024gQC(), m_charOwner, battleGrid, _1: true, _1: false, actionProcessAttackBase?.m_id ?? 0);
			if (flag)
			{
				m_owner._0024Cab();
			}
			m_charOwner._0024jiC(m_owner._0024AFC());
		}
		_0024yGA(_1);
	}

	public override BattleGrid _0024mSC()
	{
		return _0024BgA() ?? base._0024mSC();
	}

	private int _0024YFA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	private bool _0024zFA()
	{
		if (m_conf.FuncParams.Count > 1)
		{
			return m_conf.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	private bool _0024ZFA()
	{
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	private int _0024agA()
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return 0;
	}

	private int _0024OIA()
	{
		if (m_conf.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(4);
	}

	private void _0024AgA(int _1)
	{
		BattleActorBase _2 = null;
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (BattleGrid skillPipeGrid in m_skillPipeGridList)
		{
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (m_env._0024gQC()._0024Efd(_1, (int)m_owner._0024gFC(), m_owner._0024FFC(), skillPipeGrid._0024DH().m_x, skillPipeGrid._0024DH().m_y, 0, out _2, out var _, m_owner))
			{
				if (_2 is BattleActorGroundBuf battleActorGroundBuf)
				{
					battleActorGroundBuf._0024dcA(m_owner._0024AFC());
				}
				m_owner._0024mab(m_owner, _2);
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024Cab();
		m_env._0024gQC()._0024Lfd();
	}

	private bool _0024bgA(BattleGrid _1, BattleActorChar _1, Grid2D _1, Grid2D _1)
	{
		BattleGrid battleGrid = _0024cgA(_1);
		if (battleGrid == null)
		{
			return false;
		}
		if (Grid2D._0024afb(_1, battleGrid._0024DH()) != 1)
		{
			if (!_1._0024LI())
			{
				return false;
			}
			foreach (Grid2D item in Grid2D._0024Cfb(_1, battleGrid._0024DH()))
			{
				BattleGrid battleGrid2 = m_env._0024ZTC(item.X, item.Y);
				if (battleGrid2 == null)
				{
					return false;
				}
				if (battleGrid2._0024JH() != _1)
				{
					return false;
				}
			}
		}
		List<Grid2D> list = Grid2D._0024Cfb(_1, _1);
		BattleActorChar battleActorChar = _1;
		int num = Grid2D._0024afb(_1, _1);
		foreach (Grid2D item2 in list)
		{
			BattleGrid battleGrid3 = m_env._0024ZTC(item2.X, item2.Y);
			if (battleGrid3 == null)
			{
				return false;
			}
			BattleActorChar battleActorChar2 = battleGrid3._0024JH();
			if (battleActorChar2 != null && battleActorChar2 != m_charOwner && battleActorChar2 != _1 && !BattleTeamTypeRelationship._0024hyA(m_owner, battleActorChar2))
			{
				int num2 = Grid2D._0024afb(item2, _1);
				if (num2 < num)
				{
					battleActorChar = battleActorChar2;
					num = num2;
				}
			}
		}
		return battleActorChar == _1;
	}

	private BattleGrid _0024BgA()
	{
		return _0024cgA(m_skillPipeSelectGrid);
	}

	private BattleGrid _0024cgA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (!(_1._0024tH() is BattleActorChar battleActorChar))
		{
			return null;
		}
		if (!m_charOwner._0024fj(battleActorChar, out var _2, out var _3))
		{
			return null;
		}
		List<Grid2D> list = Grid2D._0024Cfb(_2, _3);
		list.Add(_2);
		int num = int.MaxValue;
		BattleGrid battleGrid = null;
		for (int i = 0; i < list.Count; i++)
		{
			BattleGrid battleGrid2 = m_env._0024ZTC(list.get_Item(i).X, list.get_Item(i).Y);
			if (battleGrid2 != null && battleGrid2._0024JH() != battleActorChar && (!_0024zFA() || _0024CgA(battleGrid2)))
			{
				int num2 = Grid2D._0024afb(list.get_Item(i), _3);
				if (num2 < num)
				{
					num = num2;
					battleGrid = battleGrid2;
				}
			}
		}
		if (battleGrid == null)
		{
			BattleGrid battleGrid3 = m_env._0024zTC(_2);
			if (_0024zFA())
			{
				if (list.Count == 0 && _0024CgA(battleGrid3))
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

	private bool _0024CgA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1._0024FH(m_charOwner))
		{
			return true;
		}
		BattleActorChar battleActorChar = _1._0024JH();
		if (battleActorChar != null && battleActorChar != m_charOwner)
		{
			return false;
		}
		if (!_0024ZFA())
		{
			return false;
		}
		BattleActorFacilitie battleActorFacilitie = _1._0024oH();
		if (!_0024pIA(battleActorFacilitie))
		{
			return false;
		}
		return _1._0024gH(m_charOwner._0024jI(), _1: true);
	}

	private void _0024dgA(BattleGrid _1)
	{
		BattleGrid battleGrid = m_owner._0024SFC();
		if (battleGrid == null || _1 == null)
		{
			return;
		}
		_0024DgA(_1);
		Grid2D grid2D = battleGrid._0024DH();
		Grid2D grid2D2 = _1._0024DH();
		if (!Grid2D._0024cfb(grid2D, grid2D2))
		{
			return;
		}
		foreach (Grid2D item in Grid2D._0024Cfb(grid2D, grid2D2))
		{
			BattleGrid battleGrid2 = m_env._0024ZTC(item.X, item.Y);
			if (battleGrid2 != null && battleGrid2 != battleGrid && battleGrid2 != _1)
			{
				_0024DgA(battleGrid2);
			}
		}
	}

	private void _0024DgA(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024oH();
		if (_0024pIA(battleActorFacilitie))
		{
			battleActorFacilitie._0024OjC();
			battleActorFacilitie._0024Pab(battleActorFacilitie, false);
		}
	}

	private bool _0024pIA(BattleActorFacilitie _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = _0024OIA();
		if (num != 0 && _1._0024mgC(num) != null)
		{
			return false;
		}
		BattleTeamType battleTeamType = m_owner._0024gFC();
		BattleTeamType battleTeamType2 = _1._0024gFC();
		if (battleTeamType2 == BattleTeamType.Env || battleTeamType2._0024jyA())
		{
			return false;
		}
		if (battleTeamType._0024iyA())
		{
			return battleTeamType2._0024IyA();
		}
		if (battleTeamType._0024IyA())
		{
			return battleTeamType2._0024iyA();
		}
		return false;
	}
}
