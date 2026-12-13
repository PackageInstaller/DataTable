using System;

namespace BlackJack.ProjectU.Common;

public struct BattleGridInfo4Select : IEquatable<BattleGridInfo4Select>, IBattleGridWrapper
{
	public BattleGrid m_battleGrid;

	public bool m_selectable;

	public bool Equals(BattleGridInfo4Select _1)
	{
		if (m_battleGrid != _1.m_battleGrid)
		{
			return false;
		}
		return m_selectable == _1.m_selectable;
	}

	public void _0024qEd(BattleGrid _1)
	{
		m_battleGrid = _1;
	}

	public BattleGrid _0024QEd()
	{
		return m_battleGrid;
	}
}
