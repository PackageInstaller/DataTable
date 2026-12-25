using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public static class GridUtility
{
	public static int _0024cf(this Grid2D p1, Grid2D p2)
	{
		return Math.Abs(p1.m_x - p2.m_x) + Math.Abs(p1.m_y - p2.m_y);
	}

	public static int _0024Cf(this BattleGrid p1, BattleGrid p2)
	{
		if (!p1._0024NH())
		{
			if (p2._0024NH())
			{
				int num = p1._0024DH()._0024cf(p2._0024DH());
				{
					foreach (BattleGrid item in p2._0024LH())
					{
						int num2 = item._0024DH()._0024cf(p1._0024DH());
						if (num2 < num)
						{
							num = num2;
						}
					}
					return num;
				}
			}
			return p1._0024DH()._0024cf(p2._0024DH());
		}
		if (p2._0024NH())
		{
			int num3 = p1._0024DH()._0024cf(p2._0024DH());
			{
				foreach (BattleGrid item2 in p1._0024LH())
				{
					foreach (BattleGrid item3 in p2._0024LH())
					{
						int num4 = item2._0024DH()._0024cf(item3._0024DH());
						if (num4 < num3)
						{
							num3 = num4;
						}
					}
				}
				return num3;
			}
		}
		int num5 = p1._0024DH()._0024cf(p2._0024DH());
		foreach (BattleGrid item4 in p1._0024LH())
		{
			int num6 = item4._0024DH()._0024cf(p2._0024DH());
			if (num6 < num5)
			{
				num5 = num6;
			}
		}
		return num5;
	}

	public static List<BattleGrid> _0024df(BattleGrid[,] p1, Grid2D p2, int p3, Predicate<BattleGrid> p4)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = 0;
		int length = p1.GetLength(0);
		int length2 = p1.GetLength(1);
		while (list.Count < p3)
		{
			for (int num2 = num; num2 >= num; num2--)
			{
				int num3 = num - num2;
				int num4 = p2.m_y + num2;
				int num5 = p2.m_x + num3;
				if (num4 >= 0 && num4 < length && num5 >= 0 && num5 < length2 && p4(p1[num4, num5]) && !list.Contains(p1[num4, num5]))
				{
					list.Add(p1[num4, num5]);
					if (list.Count >= p3)
					{
						goto end_IL_011c;
					}
				}
				num3 = num2 - num;
				num4 = p2.m_y + num2;
				num5 = p2.m_x + num3;
				if (num4 >= 0 && num4 < length && num5 >= 0 && num5 < length2 && p4(p1[num4, num5]) && !list.Contains(p1[num4, num5]))
				{
					list.Add(p1[num4, num5]);
					if (list.Count >= p3)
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

	public static bool _0024Df(BattleGrid[,] p1, Grid2D p2, int p3, List<BattleGrid> p4)
	{
		int length = p1.GetLength(0);
		int length2 = p1.GetLength(1);
		bool result = true;
		p4.Clear();
		int num = p2.m_y - p3;
		int num2 = Math.Max(0, num);
		int num3 = p2.m_y + p3;
		int num4 = Math.Min(length - 1, num3);
		int num5 = p2.m_x - p3;
		int num6 = Math.Max(0, num5);
		int num7 = p2.m_x + p3;
		int num8 = Math.Min(length2 - 1, num7);
		if (num5 >= 0)
		{
			result = false;
			for (int i = num2; i <= num4; i++)
			{
				if (p1[i, num5] != null)
				{
					p4.Add(p1[i, num5]);
				}
			}
		}
		if (num >= 0)
		{
			result = false;
			if (num5 != num6 && p1[num, num6] != null)
			{
				p4.Add(p1[num, num6]);
			}
			for (int j = num6 + 1; j <= num8; j++)
			{
				if (p1[num, j] != null)
				{
					p4.Add(p1[num, j]);
				}
			}
		}
		if (num5 != num7 && num7 <= length2 - 1)
		{
			result = false;
			if (num != num2 && p1[num2, num7] != null)
			{
				p4.Add(p1[num2, num7]);
			}
			for (int k = num2 + 1; k <= num4; k++)
			{
				if (p1[k, num7] != null)
				{
					p4.Add(p1[k, num7]);
				}
			}
		}
		if (num3 != num && num3 <= length - 1)
		{
			result = false;
			if (num5 != num6 && p1[num3, num6] != null)
			{
				p4.Add(p1[num3, num6]);
			}
			for (int l = num6 + 1; l <= num8 - 1; l++)
			{
				if (p1[num3, l] != null)
				{
					p4.Add(p1[num3, l]);
				}
			}
			if (num7 != num8 && p1[num3, num8] != null)
			{
				p4.Add(p1[num3, num8]);
			}
		}
		p4.Sort((BattleGrid battleGrid, BattleGrid battleGrid2) =>
		{
			int num9 = Grid2D._0024gFb(battleGrid._0024DH(), p2) - Grid2D._0024gFb(battleGrid2._0024DH(), p2);
			return (num9 != 0) ? num9 : (battleGrid._0024DH().GetHashCode() - battleGrid2._0024DH().GetHashCode());
		});
		return result;
	}

	public static void _0024ef(BattleGrid[,] p1, Grid2D p2, int p3, Predicate<BattleGrid> p4)
	{
		p1.GetLength(0);
		p1.GetLength(1);
		int num = 0;
		int num2 = 0;
		List<BattleGrid> list = new List<BattleGrid>();
		while (num < p3)
		{
			bool flag = true;
			list.Clear();
			flag = _0024Df(p1, p2, num2, list);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (p4(list.get_Item(i)))
					{
						num++;
						if (num >= p3)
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

	public static Grid2D? _0024Ef(BattleGrid[,] p1, Grid2D p2, Predicate<BattleGrid> p3, Grid2D p4)
	{
		p1.GetLength(0);
		p1.GetLength(1);
		int num = 0;
		bool flag = false;
		Grid2D? result = null;
		List<BattleGrid> list = new List<BattleGrid>();
		while (!flag)
		{
			flag = true;
			Grid2D? grid2D = null;
			list.Clear();
			flag = _0024Df(p1, p2, num, list);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (p3(list.get_Item(i)))
					{
						grid2D = list.get_Item(i)._0024DH();
					}
					if (grid2D.HasValue)
					{
						if (!result.HasValue)
						{
							result = grid2D;
						}
						else if (p4._0024cf(result.Value) > p4._0024cf(grid2D.Value))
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

	public static void _0024ff(BattleGrid[,] p1, List<BattleGrid> p2, int p3, List<BattleGrid> p4)
	{
		p1.GetLength(0);
		p1.GetLength(1);
		p4.Clear();
		p4.AddRange(p2);
		int num = 0;
		while (p3 > 0)
		{
			int num2 = num;
			num = p4.Count;
			for (int i = num2; i < num; i++)
			{
				_0024Ff(p1, p4.get_Item(i), p4);
			}
			p3--;
		}
	}

	public static void _0024Ff(BattleGrid[,] p1, BattleGrid p2, List<BattleGrid> p3)
	{
		int length = p1.GetLength(0);
		int length2 = p1.GetLength(1);
		int y = p2._0024DH().m_y;
		int x = p2._0024DH().m_x;
		if (y > 0)
		{
			BattleGrid battleGrid = p1[y - 1, x];
			if (battleGrid != null && !p3.Contains(battleGrid))
			{
				p3.Add(battleGrid);
			}
		}
		if (y < length - 1)
		{
			BattleGrid battleGrid2 = p1[y + 1, x];
			if (battleGrid2 != null && !p3.Contains(battleGrid2))
			{
				p3.Add(battleGrid2);
			}
		}
		if (x > 0)
		{
			BattleGrid battleGrid3 = p1[y, x - 1];
			if (battleGrid3 != null && !p3.Contains(battleGrid3))
			{
				p3.Add(battleGrid3);
			}
		}
		if (x < length2 - 1)
		{
			BattleGrid battleGrid4 = p1[y, x + 1];
			if (battleGrid4 != null && !p3.Contains(battleGrid4))
			{
				p3.Add(battleGrid4);
			}
		}
	}

	public static Grid2D? _0024gf(this BattleDir p1)
	{
		return p1 switch
		{
			BattleDir.BattleDir_Up => (Grid2D?)Grid2D.UnitUp, 
			BattleDir.BattleDir_Down => Grid2D.UnitDown, 
			BattleDir.BattleDir_Right => Grid2D.UnitRight, 
			BattleDir.BattleDir_Left => Grid2D.UnitLeft, 
			_ => null, 
		};
	}

	public static BattleDir _0024Gf(Grid2D p1)
	{
		if (p1.X == 0 && p1.Y > 0)
		{
			return BattleDir.BattleDir_Up;
		}
		if (p1.X == 0 && p1.Y < 0)
		{
			return BattleDir.BattleDir_Down;
		}
		if (p1.X > 0 && p1.Y == 0)
		{
			return BattleDir.BattleDir_Right;
		}
		if (p1.X < 0 && p1.Y == 0)
		{
			return BattleDir.BattleDir_Left;
		}
		return BattleDir.BattleDir_Up;
	}

	public static List<BattleGrid> _0024hf(BattleGrid[,] p1, Grid2D p2, int p3, int p4, Predicate<BattleGrid> p5)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = p3;
		List<BattleGrid> list2 = new List<BattleGrid>();
		do
		{
			list2.Clear();
			bool flag = _0024Df(p1, p2, num, list2);
			if (list2.Count > 0)
			{
				for (int i = 0; i < list2.Count; i++)
				{
					int num2 = Grid2D._0024gFb(list2.get_Item(i)._0024DH(), p2);
					if (num2 >= p3 && num2 <= p4 && !list.Contains(list2.get_Item(i)) && p5(list2.get_Item(i)))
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
		while (num <= p4);
		return list;
	}
}
