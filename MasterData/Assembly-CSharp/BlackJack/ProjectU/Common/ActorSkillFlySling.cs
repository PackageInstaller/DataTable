using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillFlySling : ActorSkillNonNormalAttackBase
{
	public ActorSkillFlySling(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (p1 != null && base._0024fTC(p1))
		{
			return _0024fFA(p1) != null;
		}
		return false;
	}

	protected override bool _0024OuC(BattleGrid p1)
	{
		if (p1 != null && base._0024OuC(p1))
		{
			return _0024fFA(p1) != null;
		}
		return false;
	}

	public override List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		if (p1 != null)
		{
			list.Add(new BattleGridInfo4Attack
			{
				m_battleGrid = p1,
				m_attackable = (_0024EFA(p1) != null)
			});
		}
		return list;
	}

	protected override void _0024tTC()
	{
		m_skillPipeGridList.Clear();
		m_skillPipeExtraLogicGridList.Clear();
		m_skillPipeTargetList.Clear();
		m_skillPipeExtraLogicTargetList.Clear();
		if (m_skillPipeSelectGrid != null)
		{
			m_skillPipeGridList.Add(m_skillPipeSelectGrid);
			BattleActorChar battleActorChar = _0024EFA(m_skillPipeSelectGrid);
			if (battleActorChar != null)
			{
				m_skillPipeTargetList.Add(battleActorChar);
			}
		}
		_0024MDA();
		_0024nDA();
	}

	public override List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorChar battleActorChar = _0024EFA(p2);
		if (battleActorChar != null)
		{
			list.Add(battleActorChar);
		}
		return list;
	}

	public override Dictionary<BattleActorChar, BattleGrid> _0024LTC(BattleGrid p1)
	{
		if (p1 == null || !m_charOwner._0024KI())
		{
			return EnumerableEmptyRefs.EmptyActorLandingDestinations;
		}
		BattleGrid battleGrid = _0024fFA(p1);
		if (battleGrid == null)
		{
			return EnumerableEmptyRefs.EmptyActorLandingDestinations;
		}
		return new Dictionary<BattleActorChar, BattleGrid> { { m_charOwner, battleGrid } };
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		BattleGrid battleGrid = _0024fFA(p1);
		if (battleGrid == null)
		{
			return;
		}
		_0024XdA(p1._0024DH());
		BattleActorBase battleActorBase = p1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
		ActionProcessAttackBase actionProcessAttackBase = (p2 ? m_castProcess : _0024TuC());
		if (actionProcessAttackBase != null && battleActorBase != null)
		{
			actionProcessAttackBase._0024Qab(battleActorBase._0024wgC());
		}
		if (battleGrid != m_owner._0024oGC() && m_charOwner._0024KI())
		{
			Grid2D p4 = m_charOwner._0024GGC();
			BattlePassiveMoveHelper._0024gdb(m_env._0024ERC(), m_charOwner, battleGrid, p4: true, p5: false, actionProcessAttackBase?.m_id ?? 0);
			int num = Grid2D._0024gFb(p4, m_charOwner._0024GGC());
			if (num > 0)
			{
				_0024ieA(num);
			}
			m_charOwner._0024fjC(m_owner._0024wgC());
		}
		int num2 = ((m_conf.FuncParams.Count > 0) ? m_conf.FuncParams.get_Item(0) : 0);
		if (num2 <= 0)
		{
			return;
		}
		m_owner._0024hAb();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && battleActorChar._0024hJC() && battleActorChar != m_owner && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				battleActorChar._0024AHC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
	}

	private BattleActorChar _0024EFA(BattleGrid p1)
	{
		if (p1 == null)
		{
			return null;
		}
		if (!(p1._0024tH(m_conf.CanSelectFacilitie ? 2 : 0) is BattleActorChar battleActorChar) || !battleActorChar._0024hJC() || battleActorChar == m_charOwner || battleActorChar._0024iGC() || battleActorChar._0024kkC() || battleActorChar._0024SHC(m_owner) || !_0024SEA(p1, m_conf.CastTargetFilterType))
		{
			return null;
		}
		return battleActorChar;
	}

	private BattleGrid _0024fFA(BattleGrid p1)
	{
		if (p1 == null)
		{
			return null;
		}
		bool hasTargetActor = p1._0024JH() != null || p1._0024oH() != null;
		if (!hasTargetActor && p1._0024FH(m_charOwner))
		{
			return p1;
		}
		Grid2D p2 = m_owner._0024GGC();
		Grid2D grid2D = p1._0024DH();
		if (hasTargetActor)
		{
			grid2D = _0024FFA(grid2D, p2);
		}
		BattleGrid[,] p3 = m_env._0024ERC()._0024ked();
		while (true)
		{
			BattleGrid battleGrid = m_env._0024ZUC(grid2D);
			if (battleGrid != null && (!hasTargetActor || battleGrid != p1) && battleGrid._0024FH(m_charOwner))
			{
				return battleGrid;
			}
			List<BattleGrid> list = GridUtility._0024hf(p3, grid2D, 1, 1, (BattleGrid battleGrid2) => (!hasTargetActor || battleGrid2 != p1) && battleGrid2._0024FH(m_charOwner));
			if (list.Count > 0)
			{
				return list.get_Item(0);
			}
			if (Grid2D._0024hFb(grid2D, p2))
			{
				break;
			}
			grid2D = _0024FFA(grid2D, p2);
		}
		return null;
	}

	private static Grid2D _0024FFA(Grid2D p1, Grid2D p2)
	{
		int value = p2.X - p1.X;
		int value2 = p2.Y - p1.Y;
		if (Math.Abs(value) < Math.Abs(value2))
		{
			return new Grid2D(p1.X, p1.Y + Math.Sign(value2));
		}
		return new Grid2D(p1.X + Math.Sign(value), p1.Y);
	}
}
