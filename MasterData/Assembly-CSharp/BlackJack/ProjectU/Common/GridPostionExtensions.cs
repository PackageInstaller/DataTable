using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class GridPostionExtensions
{
	public static Grid2D _0024YH(this GridPosition _1)
	{
		return new Grid2D(_1.X, _1.Y);
	}

	public static GridPosition _0024zH(this Grid2D _1)
	{
		return new GridPosition
		{
			X = _1.X,
			Y = _1.Y
		};
	}

	public static bool _0024ZH(this GridPosition _1, Grid2D _1)
	{
		if (_1.X == _1.m_x && _1.Y == _1.m_y)
		{
			return true;
		}
		return false;
	}
}
