using System.Collections.Generic;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompGridCtx : BattleActorCompBase, IBattleActorCompGridCtx, IBattleActorComp, ICommonActorComp, IBattleActorGridCtx
{
	protected BattleGrid m_curGrid;

	protected BattleGrid m_orgGrid;

	protected BattleGrid m_orgGridCanNotChangeByMoveSlient;

	public BattleActorCompGridCtx(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public BattleGrid _0024xbC()
	{
		if (m_orgGrid == null)
		{
			_0024ybC();
		}
		return m_orgGrid;
	}

	public BattleGrid _0024XbC()
	{
		if (m_orgGridCanNotChangeByMoveSlient == null)
		{
			_0024YbC();
		}
		return m_orgGridCanNotChangeByMoveSlient;
	}

	public void _0024ZbC(BattleGrid _1)
	{
		m_curGrid = _1;
	}

	public void _0024aBC(BattleGrid _1)
	{
	}

	public void _0024ABC(BattleGrid _1)
	{
		m_curGrid = _1;
	}

	public int _0024bBC(int _1)
	{
		return _0024Fw(_1, _1: true, 0);
	}

	public int _0024BBC(int _1)
	{
		return _0024Fw(_1, _1: false, 0);
	}

	public int _0024cBC(int _1)
	{
		return _0024Fw(_1, _1: true, 1);
	}

	public int _0024CBC(int _1)
	{
		return _0024Fw(_1, _1: false, 1);
	}

	private int _0024Fw(int _1, bool _1, int _1)
	{
		List<GridOffset> list = RhombusRange._0024sf(_1);
		BattleGrid battleGrid = _0024xbC();
		switch (_1)
		{
		case 0:
			battleGrid = _0024WbC();
			break;
		case 1:
			battleGrid = _0024xbC();
			break;
		}
		List<int> list2 = new List<int>();
		foreach (GridOffset item in list)
		{
			BattleGrid battleGrid2 = m_env._0024nUc(battleGrid._0024dH().m_x + item.X, battleGrid._0024dH().m_y + item.Y);
			if (battleGrid2 != null)
			{
				BattleActorChar battleActorChar = battleGrid2._0024jH();
				if (battleActorChar != null && battleActorChar != m_owner && !battleActorChar._0024QbC() && _1 == BattleTeamTypeRelationship._0024FyA(battleActorChar, m_owner as BattleActorChar) && !list2.Contains(battleActorChar._0024EbC()))
				{
					list2.Add(battleActorChar._0024EbC());
				}
			}
		}
		return list2.Count;
	}

	public void _0024ybC()
	{
		m_orgGrid = m_curGrid;
	}

	public void _0024YbC()
	{
		m_orgGridCanNotChangeByMoveSlient = m_curGrid;
	}

	public void _0024zbC()
	{
		if (m_orgGridCanNotChangeByMoveSlient != m_curGrid && m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024VI(m_orgGridCanNotChangeByMoveSlient, m_curGrid);
		}
	}

	public BattleGrid _0024WbC()
	{
		return m_curGrid;
	}
}
