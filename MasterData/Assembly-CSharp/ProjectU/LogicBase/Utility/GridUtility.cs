using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public static class GridUtility
{
	public static int _0024Bf(this Grid2D _1, Grid2D _1)
	{
		return Math.Abs(_1.m_x - _1.m_x) + Math.Abs(_1.m_y - _1.m_y);
	}

	public static int _0024cf(this BattleGrid _1, BattleGrid _1)
	{
		if (!_1._0024nH())
		{
			if (_1._0024nH())
			{
				int num = _1._0024dH()._0024Bf(_1._0024dH());
				{
					foreach (BattleGrid item in _1._0024lH())
					{
						int num2 = item._0024dH()._0024Bf(_1._0024dH());
						if (num2 < num)
						{
							num = num2;
						}
					}
					return num;
				}
			}
			return _1._0024dH()._0024Bf(_1._0024dH());
		}
		if (_1._0024nH())
		{
			int num3 = _1._0024dH()._0024Bf(_1._0024dH());
			{
				foreach (BattleGrid item2 in _1._0024lH())
				{
					foreach (BattleGrid item3 in _1._0024lH())
					{
						int num4 = item2._0024dH()._0024Bf(item3._0024dH());
						if (num4 < num3)
						{
							num3 = num4;
						}
					}
				}
				return num3;
			}
		}
		int num5 = _1._0024dH()._0024Bf(_1._0024dH());
		foreach (BattleGrid item4 in _1._0024lH())
		{
			int num6 = item4._0024dH()._0024Bf(_1._0024dH());
			if (num6 < num5)
			{
				num5 = num6;
			}
		}
		return num5;
	}

	public static List<BattleGrid> _0024Cf(BattleGrid[,] _1, Grid2D _1, int _1, Predicate<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = 0;
		int length = _1.GetLength(0);
		int length2 = _1.GetLength(1);
		while (list.Count < _1)
		{
			for (int num2 = num; num2 >= num; num2--)
			{
				int num3 = num - num2;
				int num4 = _1.m_y + num2;
				int num5 = _1.m_x + num3;
				if (num4 >= 0 && num4 < length && num5 >= 0 && num5 < length2 && _1(_1[num4, num5]) && !list.Contains(_1[num4, num5]))
				{
					list.Add(_1[num4, num5]);
					if (list.Count >= _1)
					{
						goto end_IL_011c;
					}
				}
				num3 = num2 - num;
				num4 = _1.m_y + num2;
				num5 = _1.m_x + num3;
				if (num4 >= 0 && num4 < length && num5 >= 0 && num5 < length2 && _1(_1[num4, num5]) && !list.Contains(_1[num4, num5]))
				{
					list.Add(_1[num4, num5]);
					if (list.Count >= _1)
					{
						goto end_IL_011c;
					}
				}
			}
			num++;
			if (num > length && num > length2)
			{
				break;
			}
			continue;
			end_IL_011c:
			break;
		}
		return list;
	}

	public static bool _0024df(BattleGrid[,] _1, Grid2D _1, int _1, List<BattleGrid> _1)
	{
		int length = _1.GetLength(0);
		int length2 = _1.GetLength(1);
		bool result = true;
		_1.Clear();
		int num = _1.m_y - _1;
		int num2 = Math.Max(0, num);
		int num3 = _1.m_y + _1;
		int num4 = Math.Min(length - 1, num3);
		int num5 = _1.m_x - _1;
		int num6 = Math.Max(0, num5);
		int num7 = _1.m_x + _1;
		int num8 = Math.Min(length2 - 1, num7);
		if (num5 >= 0)
		{
			result = false;
			for (int i = num2; i <= num4; i++)
			{
				if (_1[i, num5] != null)
				{
					_1.Add(_1[i, num5]);
				}
			}
		}
		if (num >= 0)
		{
			result = false;
			if (num5 != num6 && _1[num, num6] != null)
			{
				_1.Add(_1[num, num6]);
			}
			for (int j = num6 + 1; j <= num8; j++)
			{
				if (_1[num, j] != null)
				{
					_1.Add(_1[num, j]);
				}
			}
		}
		if (num5 != num7 && num7 <= length2 - 1)
		{
			result = false;
			if (num != num2 && _1[num2, num7] != null)
			{
				_1.Add(_1[num2, num7]);
			}
			for (int k = num2 + 1; k <= num4; k++)
			{
				if (_1[k, num7] != null)
				{
					_1.Add(_1[k, num7]);
				}
			}
		}
		if (num3 != num && num3 <= length - 1)
		{
			result = false;
			if (num5 != num6 && _1[num3, num6] != null)
			{
				_1.Add(_1[num3, num6]);
			}
			for (int l = num6 + 1; l <= num8 - 1; l++)
			{
				if (_1[num3, l] != null)
				{
					_1.Add(_1[num3, l]);
				}
			}
			if (num7 != num8 && _1[num3, num8] != null)
			{
				_1.Add(_1[num3, num8]);
			}
		}
		_1.Sort((BattleGrid battleGrid, BattleGrid battleGrid2) =>
		{
			int num9 = Grid2D._0024YEb(battleGrid._0024dH(), _1) - Grid2D._0024YEb(battleGrid2._0024dH(), _1);
			return (num9 != 0) ? num9 : (battleGrid._0024dH().GetHashCode() - battleGrid2._0024dH().GetHashCode());
		});
		return result;
	}

	public static void _0024Df(BattleGrid[,] _1, Grid2D _1, int _1, Predicate<BattleGrid> _1)
	{
		_1.GetLength(0);
		_1.GetLength(1);
		int num = 0;
		int num2 = 0;
		List<BattleGrid> list = new List<BattleGrid>();
		while (num < _1)
		{
			bool flag = true;
			list.Clear();
			flag = _0024df(_1, _1, num2, list);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (_1(list.get_Item(i)))
					{
						num++;
						if (num >= _1)
						{
							break;
						}
					}
				}
			}
			if (!flag)
			{
				num2++;
				continue;
			}
			break;
		}
	}

	public static Grid2D? _0024ef(BattleGrid[,] _1, Grid2D _1, Predicate<BattleGrid> _1, Grid2D _1)
	{
		_1.GetLength(0);
		_1.GetLength(1);
		int num = 0;
		bool flag = false;
		Grid2D? result = null;
		List<BattleGrid> list = new List<BattleGrid>();
		while (!flag)
		{
			flag = true;
			Grid2D? grid2D = null;
			list.Clear();
			flag = _0024df(_1, _1, num, list);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (_1(list.get_Item(i)))
					{
						grid2D = list.get_Item(i)._0024dH();
					}
					if (grid2D.HasValue)
					{
						if (!result.HasValue)
						{
							result = grid2D;
						}
						else if (_1._0024Bf(result.Value) > _1._0024Bf(grid2D.Value))
						{
							result = grid2D;
						}
					}
				}
			}
			if (result.HasValue)
			{
				return result;
			}
			num++;
		}
		return null;
	}

	public static void _0024Ef(BattleGrid[,] _1, List<BattleGrid> _1, int _1, List<BattleGrid> _1)
	{
		_1.GetLength(0);
		_1.GetLength(1);
		_1.Clear();
		_1.AddRange(_1);
		int num = 0;
		while (_1 > 0)
		{
			int num2 = num;
			num = _1.Count;
			for (int i = num2; i < num; i++)
			{
				_0024ff(_1, _1.get_Item(i), _1);
			}
			_1--;
		}
	}

	public static void _0024ff(BattleGrid[,] _1, BattleGrid _1, List<BattleGrid> _1)
	{
		int length = _1.GetLength(0);
		int length2 = _1.GetLength(1);
		int y = _1._0024dH().m_y;
		int x = _1._0024dH().m_x;
		if (y > 0)
		{
			BattleGrid battleGrid = _1[y - 1, x];
			if (battleGrid != null && !_1.Contains(battleGrid))
			{
				_1.Add(battleGrid);
			}
		}
		if (y < length - 1)
		{
			BattleGrid battleGrid2 = _1[y + 1, x];
			if (battleGrid2 != null && !_1.Contains(battleGrid2))
			{
				_1.Add(battleGrid2);
			}
		}
		if (x > 0)
		{
			BattleGrid battleGrid3 = _1[y, x - 1];
			if (battleGrid3 != null && !_1.Contains(battleGrid3))
			{
				_1.Add(battleGrid3);
			}
		}
		if (x < length2 - 1)
		{
			BattleGrid battleGrid4 = _1[y, x + 1];
			if (battleGrid4 != null && !_1.Contains(battleGrid4))
			{
				_1.Add(battleGrid4);
			}
		}
	}

	public static Grid2D? _0024Ff(this BattleDir _1)
	{
		return _1 switch
		{
			BattleDir.BattleDir_Up => (Grid2D?)Grid2D.UnitUp, 
			BattleDir.BattleDir_Down => Grid2D.UnitDown, 
			BattleDir.BattleDir_Right => Grid2D.UnitRight, 
			BattleDir.BattleDir_Left => Grid2D.UnitLeft, 
			_ => null, 
		};
	}

	public static BattleDir _0024gf(Grid2D _1)
	{
		if (_1.X == 0 && _1.Y > 0)
		{
			return BattleDir.BattleDir_Up;
		}
		if (_1.X == 0 && _1.Y < 0)
		{
			return BattleDir.BattleDir_Down;
		}
		if (_1.X > 0 && _1.Y == 0)
		{
			return BattleDir.BattleDir_Right;
		}
		if (_1.X < 0 && _1.Y == 0)
		{
			return BattleDir.BattleDir_Left;
		}
		return BattleDir.BattleDir_Up;
	}

	public static List<BattleGrid> _0024Gf(BattleGrid[,] _1, Grid2D _1, int _1, int _1, Predicate<BattleGrid> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = _1;
		List<BattleGrid> list2 = new List<BattleGrid>();
		do
		{
			list2.Clear();
			bool flag = _0024df(_1, _1, num, list2);
			if (list2.Count > 0)
			{
				for (int i = 0; i < list2.Count; i++)
				{
					int num2 = Grid2D._0024YEb(list2.get_Item(i)._0024dH(), _1);
					if (num2 >= _1 && num2 <= _1 && !list.Contains(list2.get_Item(i)) && _1(list2.get_Item(i)))
					{
						list.Add(list2.get_Item(i));
					}
				}
			}
			if (flag)
			{
				break;
			}
			num++;
		}
		while (num <= _1);
		return list;
	}
}
