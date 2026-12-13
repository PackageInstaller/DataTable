using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectBattleGrid : IGrid
{
	public BattleGridInfo m_grid;

	public SBSectBattleGrid(BattleGridInfo _1)
	{
		m_grid = _1;
	}

	public int _0024ueC()
	{
		return m_grid.X;
	}

	public int _0024UeC()
	{
		return m_grid.Y;
	}
}
