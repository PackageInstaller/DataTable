using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public struct Grid2D : IEquatable<Grid2D>
{
	private static Grid2D _0024VaA = new Grid2D(-1, -1);

	public int m_x;

	public int m_y;

	private static readonly Grid2D _0024waA = new Grid2D(0, 0);

	private static readonly Grid2D _0024WaA = new Grid2D(0, 1);

	private static readonly Grid2D _0024xaA = new Grid2D(0, -1);

	private static readonly Grid2D _0024XaA = new Grid2D(1, 0);

	private static readonly Grid2D _0024yaA = new Grid2D(-1, 0);

	public static Grid2D Null => _0024VaA;

	public static Grid2D Zero => _0024waA;

	public static Grid2D UnitUp => _0024WaA;

	public static Grid2D UnitDown => _0024xaA;

	public static Grid2D UnitRight => _0024XaA;

	public static Grid2D UnitLeft => _0024yaA;

	public int X => m_x;

	public int Y => m_y;

	public Grid2D(Grid2D p1)
	{
		m_x = p1.m_x;
		m_y = p1.m_y;
	}

	public Grid2D(int p1, int p2)
	{
		m_x = p1;
		m_y = p2;
	}

	public Grid2D(int p1)
	{
		m_x = p1 / 100;
		m_y = p1 % 100;
	}

	public void _0024DFb(int p1, int p2)
	{
		m_x = p1;
		m_y = p2;
	}

	public int _0024eFb()
	{
		return m_x * 100 + m_y;
	}

	public static Grid2D _0024EFb(Grid2D p1, Grid2D p2)
	{
		return new Grid2D(p1.m_x + p2.m_x, p1.m_y + p2.m_y);
	}

	public static Grid2D _0024fFb(Grid2D p1, Grid2D p2)
	{
		return new Grid2D(p1.m_x - p2.m_x, p1.m_y - p2.m_y);
	}

	public static Grid2D _0024FFb(Grid2D p1, int p2)
	{
		return new Grid2D(p1.m_x * p2, p1.m_y * p2);
	}

	public static int _0024gFb(Grid2D p1, Grid2D p2)
	{
		return Math.Abs(p1.m_x - p2.m_x) + Math.Abs(p1.m_y - p2.m_y);
	}

	public static float _0024GFb(Grid2D p1, Grid2D p2)
	{
		int num = p1.m_x - p2.m_x;
		int num2 = p1.m_y - p2.m_y;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	[SpecialName]
	public static bool _0024hFb(Grid2D p1, Grid2D p2)
	{
		if (p1.m_x == p2.m_x)
		{
			return p1.m_y == p2.m_y;
		}
		return false;
	}

	[SpecialName]
	public static bool _0024HFb(Grid2D p1, Grid2D p2)
	{
		if (p1.m_x == p2.m_x)
		{
			return p1.m_y != p2.m_y;
		}
		return true;
	}

	public static bool _0024iFb(Grid2D p1, Grid2D p2)
	{
		if (p1.m_x != p2.m_x)
		{
			return p1.m_y == p2.m_y;
		}
		return true;
	}

	public static List<Grid2D> _0024IFb(Grid2D p1, Grid2D p2)
	{
		List<Grid2D> list = new List<Grid2D>();
		if (!_0024iFb(p1, p2) || _0024hFb(p1, p2))
		{
			return list;
		}
		if (p1.m_x == p2.m_x)
		{
			int num = Math.Min(p1.m_y, p2.m_y);
			int num2 = Math.Max(p1.m_y, p2.m_y);
			for (int i = num + 1; i < num2; i++)
			{
				list.Add(new Grid2D(p1.m_x, i));
			}
		}
		else if (p1.m_y == p2.m_y)
		{
			int num3 = Math.Min(p1.m_x, p2.m_x);
			int num4 = Math.Max(p1.m_x, p2.m_x);
			for (int j = num3 + 1; j < num4; j++)
			{
				list.Add(new Grid2D(j, p1.m_y));
			}
		}
		return list;
	}

	public static bool _0024jFb(Grid2D p1, Grid2D p2, Grid2D p3, Grid2D p4)
	{
		if (_0024hFb(p1, p2) || _0024hFb(p3, p4))
		{
			return false;
		}
		if (!_0024iFb(p1, p2) || !_0024iFb(p3, p4))
		{
			return false;
		}
		Grid2D grid2D = _0024KFb(p2, p1);
		Grid2D grid2D2 = _0024KFb(p4, p3);
		if (grid2D.m_x == 0)
		{
			if (grid2D.m_y > 0 && grid2D2.m_y > 0)
			{
				return true;
			}
			if (grid2D.m_y < 0 && grid2D2.m_y < 0)
			{
				return true;
			}
		}
		if (grid2D.m_y == 0)
		{
			if (grid2D.m_x > 0 && grid2D2.m_x > 0)
			{
				return true;
			}
			if (grid2D.m_x < 0 && grid2D2.m_x < 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024JFb(Grid2D p1, Grid2D p2, Grid2D p3)
	{
		if (_0024hFb(p1, p2))
		{
			return false;
		}
		if (p3.m_x != 0 && p3.m_y != 0)
		{
			return false;
		}
		if (!_0024iFb(p1, p2))
		{
			return false;
		}
		Grid2D grid2D = _0024KFb(p2, p1);
		if (grid2D.m_x == 0)
		{
			if (grid2D.m_y > 0 && p3.m_y > 0)
			{
				return true;
			}
			if (grid2D.m_y < 0 && p3.m_y < 0)
			{
				return true;
			}
		}
		if (grid2D.m_y == 0)
		{
			if (grid2D.m_x > 0 && p3.m_x > 0)
			{
				return true;
			}
			if (grid2D.m_x < 0 && p3.m_x < 0)
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	public static Grid2D _0024kFb(Grid2D p1, Grid2D p2)
	{
		return new Grid2D(p1.m_x + p2.m_x, p1.m_y + p2.m_y);
	}

	[SpecialName]
	public static Grid2D _0024KFb(Grid2D p1, Grid2D p2)
	{
		return new Grid2D(p1.m_x - p2.m_x, p1.m_y - p2.m_y);
	}

	public static Grid2D _0024lFb(float p1, float p2)
	{
		int p3 = (int)Math.Round(p1);
		int p4 = (int)Math.Round(p2);
		return new Grid2D(p3, p4);
	}

	public static Grid2D _0024LFb(Grid2D p1, Grid2D p2, float p3)
	{
		float p4 = (float)p1.m_x + (float)(p2.m_x - p1.m_x) * p3;
		float p5 = (float)p1.m_y + (float)(p2.m_y - p1.m_y) * p3;
		return _0024lFb(p4, p5);
	}

	public override string ToString()
	{
		return $"({m_x.ToString()}, {m_y.ToString()})";
	}

	public override int GetHashCode()
	{
		return m_x.GetHashCode() ^ (m_y.GetHashCode() << 13);
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is Grid2D grid2D))
		{
			return false;
		}
		if (m_x == grid2D.m_x)
		{
			return m_y == grid2D.m_y;
		}
		return false;
	}

	public bool Equals(Grid2D p1)
	{
		if (m_x == p1.m_x)
		{
			return m_y == p1.m_y;
		}
		return false;
	}

	public static bool _0024mFb(string p1, out Grid2D p2)
	{
		p2 = Null;
		string[] array = p1.Split(',');
		if (array.Length != 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], out p2.m_x))
		{
			return false;
		}
		if (!int.TryParse(array[1], out p2.m_y))
		{
			return false;
		}
		return true;
	}

	public static int _0024MFb(int p1, int p2)
	{
		return p1 * 1000 + p2;
	}

	public static int _0024nFb(Grid2D p1)
	{
		return p1.m_x * 1000 + p1.m_y;
	}

	public static BattleDir? _0024NFb(Grid2D p1, Grid2D p2)
	{
		if (_0024hFb(p1, p2))
		{
			return null;
		}
		if (p1.m_x == p2.m_x)
		{
			if (p1.m_y > p2.m_y)
			{
				return BattleDir.BattleDir_Down;
			}
			return BattleDir.BattleDir_Up;
		}
		if (p1.m_y == p2.m_y)
		{
			if (p1.m_x > p2.m_x)
			{
				return BattleDir.BattleDir_Left;
			}
			return BattleDir.BattleDir_Right;
		}
		return null;
	}

	public BattleDir _0024oFb(Grid2D p1)
	{
		if (m_x == p1.m_x && m_y == p1.m_y)
		{
			return BattleDir.BattleDir_Up;
		}
		if (m_x == p1.m_x)
		{
			if (m_y > p1.m_y)
			{
				return BattleDir.BattleDir_Down;
			}
			return BattleDir.BattleDir_Up;
		}
		if (m_y == p1.m_y)
		{
			if (m_x > p1.m_x)
			{
				return BattleDir.BattleDir_Left;
			}
			return BattleDir.BattleDir_Right;
		}
		if (m_x > p1.m_x)
		{
			return BattleDir.BattleDir_Up;
		}
		if (m_y > p1.m_y)
		{
			return BattleDir.BattleDir_Up;
		}
		return BattleDir.BattleDir_Down;
	}
}
