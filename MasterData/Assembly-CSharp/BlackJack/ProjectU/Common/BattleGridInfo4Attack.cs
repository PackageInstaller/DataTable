using System;

namespace BlackJack.ProjectU.Common;

public struct BattleGridInfo4Attack : IEquatable<BattleGridInfo4Attack>, IBattleGridWrapper
{
	public BattleGrid m_battleGrid;

	public bool m_attackable;

	public bool m_extraLogic;

	public GridInfoType m_gridInfoType;

	public int m_dir;

	public bool Equals(BattleGridInfo4Attack _1)
	{
		if (m_battleGrid != _1.m_battleGrid)
		{
			return false;
		}
		if (m_attackable != _1.m_attackable)
		{
			return false;
		}
		if (m_extraLogic != _1.m_extraLogic)
		{
			return false;
		}
		if (m_gridInfoType != _1.m_gridInfoType)
		{
			return false;
		}
		return m_dir == _1.m_dir;
	}

	public void _0024oad(BattleGrid _1)
	{
		m_battleGrid = _1;
	}

	public BattleGrid _0024Oad()
	{
		return m_battleGrid;
	}
}
