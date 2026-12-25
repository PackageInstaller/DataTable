using System;

namespace BlackJack.ProjectU.Common;

public struct BattleGridInfo4Attack : IEquatable<BattleGridInfo4Attack>, IBattleGridWrapper
{
	public BattleGrid m_battleGrid;

	public bool m_attackable;

	public bool m_extraLogic;

	public GridInfoType m_gridInfoType;

	public int m_dir;

	public bool Equals(BattleGridInfo4Attack p1)
	{
		if (m_battleGrid != p1.m_battleGrid)
		{
			return false;
		}
		if (m_attackable != p1.m_attackable)
		{
			return false;
		}
		if (m_extraLogic != p1.m_extraLogic)
		{
			return false;
		}
		if (m_gridInfoType != p1.m_gridInfoType)
		{
			return false;
		}
		return m_dir == p1.m_dir;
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
