using System;

namespace BlackJack.ProjectU.Common;

public struct BattleGridInfo4Move : IEquatable<BattleGridInfo4Move>
{
	public BattleGrid m_battleGrid;

	public bool m_stayable;

	public bool Equals(BattleGridInfo4Move _1)
	{
		if (m_battleGrid != _1.m_battleGrid)
		{
			return false;
		}
		return m_stayable == _1.m_stayable;
	}
}
