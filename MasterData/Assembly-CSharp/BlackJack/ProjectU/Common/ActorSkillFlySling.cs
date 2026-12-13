using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillFlySling : ActorSkillNonNormalAttackBase
{
	public ActorSkillFlySling(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (_1 != null && base._0024JoC(_1))
		{
			return _0024BFA(_1) != null;
		}
		return false;
	}

	protected override bool _0024sOC(BattleGrid _1)
	{
		if (_1 != null && base._0024sOC(_1))
		{
			return _0024BFA(_1) != null;
		}
		return false;
	}

	public override List<BattleGridInfo4Attack> _0024KoC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		if (_1 != null)
		{
			list.Add(new BattleGridInfo4Attack
			{
				m_battleGrid = _1,
				m_attackable = (_0024bFA(_1) != null)
			});
		}
		return list;
	}

	protected override void _0024WoC()
	{
		m_skillPipeGridList.Clear();
		m_skillPipeExtraLogicGridList.Clear();
		m_skillPipeTargetList.Clear();
		m_skillPipeExtraLogicTargetList.Clear();
		if (m_skillPipeSelectGrid != null)
		{
			m_skillPipeGridList.Add(m_skillPipeSelectGrid);
			BattleActorChar battleActorChar = _0024bFA(m_skillPipeSelectGrid);
			if (battleActorChar != null)
			{
				m_skillPipeTargetList.Add(battleActorChar);
			}
		}
		_0024kDA();
		_0024KDA();
	}

	public override List<BattleActorChar> _0024POC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorChar battleActorChar = _0024bFA(_1);
		if (battleActorChar != null)
		{
			list.Add(battleActorChar);
		}
		return list;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		BattleGrid battleGrid = _0024BFA(_1);
		if (battleGrid == null)
		{
			return;
		}
		_0024vdA(_1._0024dH());
		BattleActorBase battleActorBase = _1._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
		ActionProcessAttackBase actionProcessAttackBase = (_1 ? m_castProcess : _0024xOC());
		if (actionProcessAttackBase != null && battleActorBase != null)
		{
			actionProcessAttackBase._0024KZA(battleActorBase._0024EbC());
		}
		if (battleGrid != m_owner._0024WbC() && m_charOwner._0024KI())
		{
			Grid2D grid2D = m_charOwner._0024pbC();
			BattlePassiveMoveHelper._0024Zcb(m_env._0024JmC(), m_charOwner, battleGrid, _1: true, _1: false, actionProcessAttackBase?.m_id ?? 0);
			int num = Grid2D._0024YEb(grid2D, m_charOwner._0024pbC());
			if (num > 0)
			{
				_0024FeA(num);
			}
			m_charOwner._0024NDC(m_owner._0024EbC());
		}
		int num2 = ((m_conf.FuncParams.Count > 0) ? m_conf.FuncParams.get_Item(0) : 0);
		if (num2 <= 0)
		{
			return;
		}
		m_owner._0024bab();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && battleActorChar._0024PeC() && battleActorChar != m_owner && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
			{
				battleActorChar._0024jcC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
	}

	private BattleActorChar _0024bFA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (!(_1._0024SH(m_conf.CanSelectFacilitie ? 2 : 0) is BattleActorChar battleActorChar) || !battleActorChar._0024PeC() || battleActorChar == m_charOwner || battleActorChar._0024QbC() || battleActorChar._0024sEC() || battleActorChar._0024bCC(m_owner) || !_0024PEA(_1, m_conf.CastTargetFilterType))
		{
			return null;
		}
		return battleActorChar;
	}

	private BattleGrid _0024BFA(BattleGrid _1)
	{
		if (_1 == null)
		{
			return null;
		}
		bool hasTargetActor = _1._0024jH() != null || _1._0024NH() != null;
		if (!hasTargetActor && _1._0024fH(m_charOwner))
		{
			return _1;
		}
		Grid2D grid2D = m_owner._0024pbC();
		Grid2D grid2D2 = _1._0024dH();
		if (hasTargetActor)
		{
			grid2D2 = _0024cFA(grid2D2, grid2D);
		}
		BattleGrid[,] array = m_env._0024JmC()._0024gYC();
		while (true)
		{
			BattleGrid battleGrid = m_env._0024CPC(grid2D2);
			if (battleGrid != null && (!hasTargetActor || battleGrid != _1) && battleGrid._0024fH(m_charOwner))
			{
				return battleGrid;
			}
			List<BattleGrid> list = GridUtility._0024Gf(array, grid2D2, 1, 1, (BattleGrid battleGrid2) => (!hasTargetActor || battleGrid2 != _1) && battleGrid2._0024fH(m_charOwner));
			if (list.Count > 0)
			{
				return list.get_Item(0);
			}
			if (Grid2D._0024ZEb(grid2D2, grid2D))
			{
				break;
			}
			grid2D2 = _0024cFA(grid2D2, grid2D);
		}
		return null;
	}

	private static Grid2D _0024cFA(Grid2D _1, Grid2D _1)
	{
		int value = _1.X - _1.X;
		int value2 = _1.Y - _1.Y;
		if (Math.Abs(value) < Math.Abs(value2))
		{
			return new Grid2D(_1.X, _1.Y + Math.Sign(value2));
		}
		return new Grid2D(_1.X + Math.Sign(value), _1.Y);
	}
}
