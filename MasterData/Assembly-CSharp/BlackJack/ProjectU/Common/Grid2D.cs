using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public struct Grid2D : IEquatable<Grid2D>
{
	private static Grid2D _0024AaA = new Grid2D(-1, -1);

	public int m_x;

	public int m_y;

	private static readonly Grid2D _0024baA = new Grid2D(0, 0);

	private static readonly Grid2D _0024BaA = new Grid2D(0, 1);

	private static readonly Grid2D _0024caA = new Grid2D(0, -1);

	private static readonly Grid2D _0024CaA = new Grid2D(1, 0);

	private static readonly Grid2D _0024daA = new Grid2D(-1, 0);

	public static Grid2D Null => _0024AaA;

	public static Grid2D Zero => _0024baA;

	public static Grid2D UnitUp => _0024BaA;

	public static Grid2D UnitDown => _0024caA;

	public static Grid2D UnitRight => _0024CaA;

	public static Grid2D UnitLeft => _0024daA;

	public int X => m_x;

	public int Y => m_y;

	public Grid2D(Grid2D _1)
	{
		m_x = _1.m_x;
		m_y = _1.m_y;
	}

	public Grid2D(int _1, int _1)
	{
		m_x = _1;
		m_y = _1;
	}

	public Grid2D(int _1)
	{
		m_x = _1 / 100;
		m_y = _1 % 100;
	}

	public void _0024wEb(int _1, int _1)
	{
		m_x = _1;
		m_y = _1;
	}

	public int _0024WEb()
	{
		return m_x * 100 + m_y;
	}

	public static Grid2D _0024xEb(Grid2D _1, Grid2D _1)
	{
		return new Grid2D(_1.m_x + _1.m_x, _1.m_y + _1.m_y);
	}

	public static Grid2D _0024XEb(Grid2D _1, Grid2D _1)
	{
		return new Grid2D(_1.m_x - _1.m_x, _1.m_y - _1.m_y);
	}

	public static Grid2D _0024yEb(Grid2D _1, int _1)
	{
		return new Grid2D(_1.m_x * _1, _1.m_y * _1);
	}

	public static int _0024YEb(Grid2D _1, Grid2D _1)
	{
		return Math.Abs(_1.m_x - _1.m_x) + Math.Abs(_1.m_y - _1.m_y);
	}

	public static float _0024zEb(Grid2D _1, Grid2D _1)
	{
		int num = _1.m_x - _1.m_x;
		int num2 = _1.m_y - _1.m_y;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	[SpecialName]
	public static bool _0024ZEb(Grid2D _1, Grid2D _1)
	{
		if (_1.m_x == _1.m_x)
		{
			return _1.m_y == _1.m_y;
		}
		return false;
	}

	[SpecialName]
	public static bool _0024afb(Grid2D _1, Grid2D _1)
	{
		if (_1.m_x == _1.m_x)
		{
			return _1.m_y != _1.m_y;
		}
		return true;
	}

	public static bool _0024Afb(Grid2D _1, Grid2D _1)
	{
		if (_1.m_x != _1.m_x)
		{
			return _1.m_y == _1.m_y;
		}
		return true;
	}

	public static List<Grid2D> _0024bfb(Grid2D _1, Grid2D _1)
	{
		List<Grid2D> list = new List<Grid2D>();
		if (!_0024Afb(_1, _1) || _0024ZEb(_1, _1))
		{
			return list;
		}
		if (_1.m_x == _1.m_x)
		{
			int num = Math.Min(_1.m_y, _1.m_y);
			int num2 = Math.Max(_1.m_y, _1.m_y);
			for (int i = num + 1; i < num2; i++)
			{
				list.Add(new Grid2D(_1.m_x, i));
			}
		}
		else if (_1.m_y == _1.m_y)
		{
			int num3 = Math.Min(_1.m_x, _1.m_x);
			int num4 = Math.Max(_1.m_x, _1.m_x);
			for (int j = num3 + 1; j < num4; j++)
			{
				list.Add(new Grid2D(j, _1.m_y));
			}
		}
		return list;
	}

	public static bool _0024Bfb(Grid2D _1, Grid2D _1, Grid2D _1, Grid2D _1)
	{
		if (_0024ZEb(_1, _1) || _0024ZEb(_1, _1))
		{
			return false;
		}
		if (!_0024Afb(_1, _1) || !_0024Afb(_1, _1))
		{
			return false;
		}
		Grid2D grid2D = _0024dfb(_1, _1);
		Grid2D grid2D2 = _0024dfb(_1, _1);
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

	public static bool _0024cfb(Grid2D _1, Grid2D _1, Grid2D _1)
	{
		if (_0024ZEb(_1, _1))
		{
			return false;
		}
		if (_1.m_x != 0 && _1.m_y != 0)
		{
			return false;
		}
		if (!_0024Afb(_1, _1))
		{
			return false;
		}
		Grid2D grid2D = _0024dfb(_1, _1);
		if (grid2D.m_x == 0)
		{
			if (grid2D.m_y > 0 && _1.m_y > 0)
			{
				return true;
			}
			if (grid2D.m_y < 0 && _1.m_y < 0)
			{
				return true;
			}
		}
		if (grid2D.m_y == 0)
		{
			if (grid2D.m_x > 0 && _1.m_x > 0)
			{
				return true;
			}
			if (grid2D.m_x < 0 && _1.m_x < 0)
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	public static Grid2D _0024Cfb(Grid2D _1, Grid2D _1)
	{
		return new Grid2D(_1.m_x + _1.m_x, _1.m_y + _1.m_y);
	}

	[SpecialName]
	public static Grid2D _0024dfb(Grid2D _1, Grid2D _1)
	{
		return new Grid2D(_1.m_x - _1.m_x, _1.m_y - _1.m_y);
	}

	public static Grid2D _0024Dfb(float _1, float _1)
	{
		int num = (int)Math.Round(_1);
		int num2 = (int)Math.Round(_1);
		return new Grid2D(num, num2);
	}

	public static Grid2D _0024efb(Grid2D _1, Grid2D _1, float _1)
	{
		float num = (float)_1.m_x + (float)(_1.m_x - _1.m_x) * _1;
		float num2 = (float)_1.m_y + (float)(_1.m_y - _1.m_y) * _1;
		return _0024Dfb(num, num2);
	}

	public override string ToString()
	{
		return $"({m_x.ToString()}, {m_y.ToString()})";
	}

	public override int GetHashCode()
	{
		return m_x.GetHashCode() ^ (m_y.GetHashCode() << 13);
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is Grid2D grid2D))
		{
			return false;
		}
		if (m_x == grid2D.m_x)
		{
			return m_y == grid2D.m_y;
		}
		return false;
	}

	public bool Equals(Grid2D _1)
	{
		if (m_x == _1.m_x)
		{
			return m_y == _1.m_y;
		}
		return false;
	}

	public static bool _0024Efb(string _1, out Grid2D _1)
	{
		_1 = Null;
		string[] array = _1.Split(',');
		if (array.Length != 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], out _1.m_x))
		{
			return false;
		}
		if (!int.TryParse(array[1], out _1.m_y))
		{
			return false;
		}
		return true;
	}

	public static int _0024ffb(int _1, int _1)
	{
		return _1 * 1000 + _1;
	}

	public static int _0024Ffb(Grid2D _1)
	{
		return _1.m_x * 1000 + _1.m_y;
	}

	public static BattleDir? _0024gfb(Grid2D _1, Grid2D _1)
	{
		if (_0024ZEb(_1, _1))
		{
			return null;
		}
		if (_1.m_x == _1.m_x)
		{
			if (_1.m_y > _1.m_y)
			{
				return BattleDir.BattleDir_Down;
			}
			return BattleDir.BattleDir_Up;
		}
		if (_1.m_y == _1.m_y)
		{
			if (_1.m_x > _1.m_x)
			{
				return BattleDir.BattleDir_Left;
			}
			return BattleDir.BattleDir_Right;
		}
		return null;
	}

	public BattleDir _0024Gfb(Grid2D _1)
	{
		if (m_x == _1.m_x && m_y == _1.m_y)
		{
			return BattleDir.BattleDir_Up;
		}
		if (m_x == _1.m_x)
		{
			if (m_y > _1.m_y)
			{
				return BattleDir.BattleDir_Down;
			}
			return BattleDir.BattleDir_Up;
		}
		if (m_y == _1.m_y)
		{
			if (m_x > _1.m_x)
			{
				return BattleDir.BattleDir_Left;
			}
			return BattleDir.BattleDir_Right;
		}
		if (m_x > _1.m_x)
		{
			return BattleDir.BattleDir_Up;
		}
		if (m_y > _1.m_y)
		{
			return BattleDir.BattleDir_Up;
		}
		return BattleDir.BattleDir_Down;
	}
}
