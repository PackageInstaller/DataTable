using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectBattleGrid : IGrid
{
	public BattleGridInfo m_grid;

	public SBSectBattleGrid(BattleGridInfo p1)
	{
		m_grid = p1;
	}

	public int _0024PfC()
	{
		return m_grid.X;
	}

	public int _0024qfC()
	{
		return m_grid.Y;
	}
}
