using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class GridPostionExtensions
{
	public static Grid2D _0024YH(this GridPosition p1)
	{
		return new Grid2D(p1.X, p1.Y);
	}

	public static GridPosition _0024zH(this Grid2D p1)
	{
		return new GridPosition
		{
			X = p1.X,
			Y = p1.Y
		};
	}

	public static bool _0024ZH(this GridPosition p1, Grid2D p2)
	{
		if (p1.X == p2.m_x && p1.Y == p2.m_y)
		{
			return true;
		}
		return false;
	}
}
