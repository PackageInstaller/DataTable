using System;

namespace BlackJack.ProjectU.Common;

public struct BattleGridInfo4Select : IEquatable<BattleGridInfo4Select>, IBattleGridWrapper
{
	public BattleGrid m_battleGrid;

	public bool m_selectable;

	public bool Equals(BattleGridInfo4Select p1)
	{
		if (m_battleGrid != p1.m_battleGrid)
		{
			return false;
		}
		return m_selectable == p1.m_selectable;
	}

	public void _0024sFd(BattleGrid p1)
	{
		m_battleGrid = p1;
	}

	public BattleGrid _0024SFd()
	{
		return m_battleGrid;
	}
}
