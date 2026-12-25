using System.Collections.Generic;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompGridCtx : BattleActorCompBase, IBattleActorCompGridCtx, IBattleActorComp, ICommonActorComp, IBattleActorGridCtx
{
	protected BattleGrid m_curGrid;

	protected BattleGrid m_orgGrid;

	protected BattleGrid m_orgGridCanNotChangeByMoveSlient;

	public BattleActorCompGridCtx(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public BattleGrid _0024OGC()
	{
		if (m_orgGrid == null)
		{
			_0024PGC();
		}
		return m_orgGrid;
	}

	public BattleGrid _0024pGC()
	{
		if (m_orgGridCanNotChangeByMoveSlient == null)
		{
			_0024qGC();
		}
		return m_orgGridCanNotChangeByMoveSlient;
	}

	public void _0024rGC(BattleGrid p1)
	{
		m_curGrid = p1;
	}

	public void _0024RGC(BattleGrid p1)
	{
	}

	public void _0024sGC(BattleGrid p1)
	{
		m_curGrid = p1;
	}

	public int _0024SGC(int p1)
	{
		return _0024Gw(p1, p2: true, 0);
	}

	public int _0024tGC(int p1)
	{
		return _0024Gw(p1, p2: false, 0);
	}

	public int _0024TGC(int p1)
	{
		return _0024Gw(p1, p2: true, 1);
	}

	public int _0024uGC(int p1)
	{
		return _0024Gw(p1, p2: false, 1);
	}

	private int _0024Gw(int p1, bool p2, int p3)
	{
		List<GridOffset> list = RhombusRange._0024Sf(p1);
		BattleGrid battleGrid = _0024OGC();
		switch (p3)
		{
		case 0:
			battleGrid = _0024oGC();
			break;
		case 1:
			battleGrid = _0024OGC();
			break;
		}
		List<int> list2 = new List<int>();
		foreach (GridOffset item in list)
		{
			BattleGrid battleGrid2 = m_env._0024eaC(battleGrid._0024DH().m_x + item.X, battleGrid._0024DH().m_y + item.Y);
			if (battleGrid2 != null)
			{
				BattleActorChar battleActorChar = battleGrid2._0024JH();
				if (battleActorChar != null && battleActorChar != m_owner && !battleActorChar._0024iGC() && p2 == BattleTeamTypeRelationship._0024bYA(battleActorChar, m_owner as BattleActorChar) && !list2.Contains(battleActorChar._0024wgC()))
				{
					list2.Add(battleActorChar._0024wgC());
				}
			}
		}
		return list2.Count;
	}

	public void _0024PGC()
	{
		m_orgGrid = m_curGrid;
	}

	public void _0024qGC()
	{
		m_orgGridCanNotChangeByMoveSlient = m_curGrid;
	}

	public void _0024QGC()
	{
		if (m_orgGridCanNotChangeByMoveSlient != m_curGrid && m_owner is BattleActorChar battleActorChar)
		{
			battleActorChar._0024VI(m_orgGridCanNotChangeByMoveSlient, m_curGrid);
		}
	}

	public BattleGrid _0024oGC()
	{
		return m_curGrid;
	}
}
