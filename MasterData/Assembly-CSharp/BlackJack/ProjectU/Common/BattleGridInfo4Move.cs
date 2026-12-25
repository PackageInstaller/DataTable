using System;

namespace BlackJack.ProjectU.Common;

public struct BattleGridInfo4Move : IEquatable<BattleGridInfo4Move>
{
	public BattleGrid m_battleGrid;

	public bool m_stayable;

	public bool Equals(BattleGridInfo4Move p1)
	{
		if (m_battleGrid != p1.m_battleGrid)
		{
			return false;
		}
		return m_stayable == p1.m_stayable;
	}
}
