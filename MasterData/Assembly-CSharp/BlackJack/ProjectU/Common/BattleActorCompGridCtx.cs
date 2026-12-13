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

	public BattleGrid _0024tFC()
	{
		if (m_orgGrid == null)
		{
			_0024uFC();
		}
		return m_orgGrid;
	}

	public BattleGrid _0024TFC()
	{
		if (m_orgGridCanNotChangeByMoveSlient == null)
		{
			_0024UFC();
		}
		return m_orgGridCanNotChangeByMoveSlient;
	}

	public void _0024VFC(BattleGrid _1)
	{
		m_curGrid = _1;
	}

	public void _0024wFC(BattleGrid _1)
	{
	}

	public void _0024WFC(BattleGrid _1)
	{
		m_curGrid = _1;
	}

	public int _0024xFC(int _1)
	{
		return _0024fw(_1, _1: true, 0);
	}

	public int _0024XFC(int _1)
	{
		return _0024fw(_1, _1: false, 0);
	}

	public int _0024yFC(int _1)
	{
		return _0024fw(_1, _1: true, 1);
	}

	public int _0024YFC(int _1)
	{
		return _0024fw(_1, _1: false, 1);
	}

	private int _0024fw(int _1, bool _1, int _1)
	{
		List<GridOffset> list = RhombusRange._0024Sf(_1);
		BattleGrid battleGrid = _0024tFC();
		switch (_1)
		{
		case 0:
			battleGrid = _0024SFC();
			break;
		case 1:
			battleGrid = _0024tFC();
			break;
		}
		List<int> list2 = new List<int>();
		foreach (GridOffset item in list)
		{
			BattleGrid battleGrid2 = m_env._0024jzc(battleGrid._0024DH().m_x + item.X, battleGrid._0024DH().m_y + item.Y);
			if (battleGrid2 != null)
			{
				BattleActorChar battleActorChar = battleGrid2._0024JH();
				if (battleActorChar != null && battleActorChar != m_owner && !battleActorChar._0024MFC() && _1 == BattleTeamTypeRelationship._0024hyA(battleActorChar, m_owner as BattleActorChar) && !list2.Contains(battleActorChar._0024AFC()))
				{
					list2.Add(battleActorChar._0024AFC());
				}
			}
		}
		return list2.Count;
	}

	public void _0024uFC()
	{
		m_orgGrid = m_curGrid;
	}

	public void _0024UFC()
	{
		m_orgGridCanNotChangeByMoveSlient = m_curGrid;
	}

	public void _0024vFC()
	{
		if (m_orgGridCanNotChangeByMoveSlient != m_curGrid && m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024VI(m_orgGridCanNotChangeByMoveSlient, m_curGrid);
		}
	}

	public BattleGrid _0024SFC()
	{
		return m_curGrid;
	}
}
