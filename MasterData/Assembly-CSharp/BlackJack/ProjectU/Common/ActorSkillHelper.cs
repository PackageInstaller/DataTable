using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class ActorSkillHelper
{
	public static bool _0024GFA(BattleGrid p1, SkillCastTargetFilterType p2, BattleActorBase p3, ISkillEnv p4, int p5, out BattleActorChar p6, ActorSkillBase p7 = null, List<int> p8 = null)
	{
		p6 = null;
		bool flag = false;
		switch (p2)
		{
		case SkillCastTargetFilterType.SkillCastTargetFilterType_All:
			if (p1._0024tH(p5) != null)
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_AllExceptSelf:
		{
			BattleActorBase battleActorBase4 = p1._0024tH(p5);
			if (battleActorBase4 != null && battleActorBase4 != p3)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly:
		{
			BattleActorBase battleActorBase7 = p1._0024tH(p5);
			if (battleActorBase7 != null && !p4._0024wUC(battleActorBase7))
			{
				flag = true;
			}
			if (!flag && p7 != null)
			{
				BattleActorChar battleActorChar4 = _0024hFA(p7, p1, p3);
				if (battleActorChar4 != null && !p4._0024wUC(battleActorChar4))
				{
					p6 = battleActorChar4;
					flag = true;
				}
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly:
		{
			BattleActorBase battleActorBase = p1._0024tH(p5);
			if (battleActorBase != null && p4._0024wUC(battleActorBase))
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_OpenSpace:
			if (p1._0024tH() == null)
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyExceptSelf:
		{
			BattleActorBase battleActorBase3 = p1._0024tH(p5);
			if (battleActorBase3 != null && p4._0024wUC(battleActorBase3) && battleActorBase3 != p3)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyActionEnd:
			if (p1._0024tH() is BattleActorChar battleActorChar2 && p4._0024wUC(battleActorChar2) && battleActorChar2._0024HkC())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_SameTeamTypeExceptSelf:
		{
			BattleActorBase battleActorBase2 = p1._0024tH(p5);
			if (battleActorBase2 != null && battleActorBase2._0024BGC() == p3._0024BGC() && battleActorBase2 != p3)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_Master:
		{
			BattleActorBase battleActorBase5 = p1._0024tH(p5);
			if (battleActorBase5 != null && battleActorBase5._0024wgC() == p3.MasterID && battleActorBase5._0024BGC() == p3._0024BGC())
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyAndSelf:
		{
			BattleActorBase battleActorBase8 = p1._0024tH(p5);
			if (battleActorBase8 != null && !p4._0024wUC(battleActorBase8))
			{
				flag = true;
			}
			if (battleActorBase8 != null && battleActorBase8 == p3)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyNotFulHealth:
		{
			BattleActorBase battleActorBase6 = p1._0024tH(p5);
			if (battleActorBase6 != null && p4._0024wUC(battleActorBase6) && battleActorBase6.GetCurrHp() < battleActorBase6._0024UGC())
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyExceptMonsterRefiner:
			if (p1._0024tH(p5) is BattleActorChar p10 && !p4._0024wUC(p10) && !p10._0024HFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyExceptMonsterRefiner:
			if (p1._0024tH(p5) is BattleActorChar p9 && p4._0024wUC(p9) && !p9._0024HFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_AllExceptMonsterRefiner:
			if (p1._0024tH(p5) is BattleActorChar p11 && !p11._0024HFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_OpenSpace3by3:
		{
			IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024dy(p4._0024ERC(), p1, null, SkillFormType.SkillFormType_Square1);
			if (enumerable.Count() != 9)
			{
				break;
			}
			flag = true;
			foreach (BattleGrid item in enumerable)
			{
				if (item._0024tH() != null)
				{
					flag = false;
					break;
				}
				if (item._0024oH() != null)
				{
					flag = false;
					break;
				}
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyNotActionEnd:
			if (p1._0024tH() is BattleActorChar battleActorChar3 && p4._0024wUC(battleActorChar3) && !battleActorChar3._0024HkC())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_CareerType:
		{
			if (!(p1._0024tH(p5) is BattleActorChar battleActorChar))
			{
				break;
			}
			List<int> list = p8;
			if (list == null && p7 != null)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p7._0024wtC());
				if (configDataSkillInfo != null)
				{
					list = configDataSkillInfo.CastTargetFilterParam;
				}
			}
			if (list != null && list.Contains((int)battleActorChar._0024ZgC()))
			{
				flag = true;
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		return flag;
	}

	private static BattleActorChar _0024hFA(ActorSkillBase p1, BattleGrid p2, BattleActorBase p3)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
		if (configDataSkillInfo != null && configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_DisplaceNonNormal && configDataSkillInfo.GridSelectCond.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3))
		{
			foreach (BattleActorChar item in p1._0024wdA()._0024QVC())
			{
				if (item != p3 && Grid2D._0024hFb(item._0024GGC(), p2._0024DH()))
				{
					return item;
				}
			}
		}
		return null;
	}

	public static bool _0024HFA(this BattleActorChar p1)
	{
		if (p1._0024HJC())
		{
			return true;
		}
		return p1._0024Hi();
	}

	public static void _0024iFA(ActorSkillBase p1, List<BattleActorChar> p2, bool p3)
	{
		BattleActorBase battleActorBase = p1._0024WtC();
		IBattleActorEnv battleActorEnv = p1._0024wdA();
		Dictionary<int, BattleGrid> actorId2Grid = new Dictionary<int, BattleGrid>();
		List<BattleGrid> destGrids = new List<BattleGrid>();
		foreach (BattleActorChar target in p2)
		{
			GridUtility._0024ef(battleActorEnv._0024ked(), battleActorBase._0024GGC(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null || battleGrid._0024JH() != null)
				{
					return false;
				}
				if (destGrids.Contains(battleGrid))
				{
					return false;
				}
				if (battleGrid._0024gH(target._0024jI()))
				{
					actorId2Grid.Add(target._0024wgC(), battleGrid);
					destGrids.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar item in p2)
		{
			if (!actorId2Grid.TryGetValue(item._0024wgC(), out var value))
			{
				value = item._0024oGC();
			}
			battleActorBase._0024cAb(item, value._0024DH(), p4: false, 0, 0, p3);
			battleActorEnv._0024hfd(item, value._0024DH());
			p1._0024neA(item);
			battleActorBase._0024EjC(item);
			battleActorBase._0024fjC(item._0024wgC());
		}
	}

	public static bool _0024IFA(ActorSkillBase p1, List<BattleActorChar> p2, bool p3)
	{
		BattleActorChar battleActorChar = p2.FirstOrDefault();
		if (battleActorChar == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = p1._0024WtC();
		IBattleActorEnv battleActorEnv = p1._0024wdA();
		Grid2D p4 = new Grid2D(0, 0);
		Grid2D? grid2D = p1._0024seA();
		Grid2D grid2D2 = ((!grid2D.HasValue) ? Grid2D.Zero : grid2D.Value);
		bool flag = false;
		if (grid2D2.m_x == 0 && Math.Abs(grid2D2.m_y) == 1)
		{
			p4 = new Grid2D(0, -grid2D2.m_y);
			flag = true;
		}
		else if (grid2D2.m_y == 0 && Math.Abs(grid2D2.m_x) == 1)
		{
			p4 = new Grid2D(-grid2D2.m_x, 0);
			flag = true;
		}
		if (!flag)
		{
			return false;
		}
		BattleGrid battleGrid = battleActorEnv._0024vFd(Grid2D._0024kFb(battleActorBase._0024GGC(), p4));
		if (battleGrid == null)
		{
			return false;
		}
		if (battleGrid._0024JH() != null)
		{
			return false;
		}
		if (!battleGrid._0024gH(battleActorChar._0024jI()))
		{
			return false;
		}
		battleActorBase._0024cAb(battleActorChar, battleGrid._0024DH(), p4: false, 0, 0, p3);
		battleActorEnv._0024hfd(battleActorChar, battleGrid._0024DH());
		p1._0024neA(battleActorChar);
		battleActorBase._0024EjC(battleActorChar);
		battleActorBase._0024fjC(battleActorChar._0024wgC());
		return true;
	}

	public static List<BattleActorChar> _0024jFA(ActorSkillBase p1, int p2, Predicate<BattleActorChar> p3, Grid2D? p4 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = p1._0024WtC();
		IBattleActorEnv battleActorEnv = p1._0024wdA();
		Grid2D? grid2D = p4 ?? p1._0024seA();
		if (!grid2D.HasValue)
		{
			return list;
		}
		Grid2D value = grid2D.Value;
		if (Grid2D._0024hFb(value, Grid2D.Zero))
		{
			return list;
		}
		Grid2D[] array = ((p2 != 2) ? new Grid2D[2]
		{
			value,
			new Grid2D(-value.m_x, -value.m_y)
		} : new Grid2D[2]
		{
			new Grid2D(-value.m_y, value.m_x),
			new Grid2D(value.m_y, -value.m_x)
		});
		Grid2D[] array2 = array;
		foreach (Grid2D p5 in array2)
		{
			BattleGrid battleGrid = battleActorEnv._0024vFd(Grid2D._0024kFb(battleActorBase._0024GGC(), p5));
			if (battleGrid != null && battleGrid._0024tH() is BattleActorChar battleActorChar && p3(battleActorChar) && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	public static List<BattleActorChar> _0024JFA(ActorSkillBase p1, List<BattleActorChar> p2, bool p3)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = p1._0024WtC();
		IBattleActorEnv battleActorEnv = p1._0024wdA();
		BattleGrid battleGrid = battleActorEnv._0024Bgd(battleActorBase);
		if (battleGrid == null)
		{
			list.AddRange(p2);
			return list;
		}
		Grid2D p4 = battleGrid._0024DH();
		Grid2D p5 = battleActorBase._0024GGC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in p2)
		{
			Grid2D p6 = Grid2D._0024KFb(item._0024GGC(), p4);
			BattleGrid battleGrid2 = battleActorEnv._0024vFd(Grid2D._0024kFb(p5, p6));
			if (battleGrid2 == null || battleGrid2._0024JH() != null || list2.Contains(battleGrid2) || !battleGrid2._0024gH(item._0024jI()))
			{
				list.Add(item);
				continue;
			}
			list2.Add(battleGrid2);
			battleActorBase._0024cAb(item, battleGrid2._0024DH(), p4: false, 0, 0, p3);
			battleActorEnv._0024hfd(item, battleGrid2._0024DH());
			p1._0024neA(item);
			battleActorBase._0024EjC(item);
			battleActorBase._0024fjC(item._0024wgC());
		}
		return list;
	}

	public static List<BattleActorChar> _0024kFA(ActorSkillBase p1, List<BattleActorChar> p2, bool p3)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = p1._0024WtC();
		IBattleActorEnv battleActorEnv = p1._0024wdA();
		BattleGrid battleGrid = battleActorEnv._0024Bgd(battleActorBase);
		if (battleGrid == null)
		{
			list.AddRange(p2);
			return list;
		}
		Grid2D p4 = battleGrid._0024DH();
		Grid2D p5 = battleActorBase._0024GGC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in p2)
		{
			Grid2D p6 = Grid2D._0024KFb(item._0024GGC(), p4);
			BattleGrid battleGrid2 = battleActorEnv._0024vFd(Grid2D._0024kFb(p5, p6));
			if (battleGrid2 == null || battleGrid2._0024JH() != null || list2.Contains(battleGrid2) || !battleGrid2._0024gH(item._0024jI()))
			{
				list.Add(item);
				continue;
			}
			list2.Add(battleGrid2);
			battleActorBase._0024cAb(item, battleGrid2._0024DH(), p4: false, 0, 0, p3);
			battleActorEnv._0024hfd(item, battleGrid2._0024DH());
			p1._0024neA(item);
			battleActorBase._0024EjC(item);
			battleActorBase._0024fjC(item._0024wgC());
		}
		return list;
	}

	public static Dictionary<BattleActorChar, BattleGrid> _0024KFA(IBattleActorEnv p1, List<BattleActorChar> p2, IDictionary<BattleActorChar, Grid2D> p3, BattleActorChar p4 = null, BattleGrid p5 = null)
	{
		HashSet<BattleActorChar> hashSet = new HashSet<BattleActorChar>(p2);
		Dictionary<BattleActorChar, BattleGrid> dictionary = new Dictionary<BattleActorChar, BattleGrid>();
		HashSet<Grid2D> hashSet2 = new HashSet<Grid2D>();
		bool flag;
		do
		{
			flag = false;
			dictionary.Clear();
			hashSet2.Clear();
			if (p5 != null)
			{
				_0024mFA(p4, p5._0024DH(), hashSet2);
			}
			foreach (BattleActorChar item in p2)
			{
				if (!hashSet.Contains(item))
				{
					dictionary.set_Item(item, item._0024oGC());
					_0024mFA(item, item._0024GGC(), hashSet2);
				}
			}
			foreach (BattleActorChar item2 in p2)
			{
				if (hashSet.Contains(item2))
				{
					Grid2D p6 = p3.get_Item(item2);
					BattleGrid battleGrid = p1._0024vFd(p6);
					if (_0024LFA(p1, p4, item2, battleGrid, hashSet, hashSet2, p5))
					{
						dictionary.set_Item(item2, battleGrid);
						_0024mFA(item2, battleGrid._0024DH(), hashSet2);
					}
				}
			}
			foreach (BattleActorChar item3 in p2)
			{
				if (!dictionary.ContainsKey(item3))
				{
					Grid2D p7 = p3.get_Item(item3);
					BattleGrid battleGrid2 = _0024lFA(p1, p4, item3, p7, hashSet, hashSet2, p5);
					if (battleGrid2 == null)
					{
						hashSet.Remove(item3);
						flag = true;
						break;
					}
					dictionary.set_Item(item3, battleGrid2);
					_0024mFA(item3, battleGrid2._0024DH(), hashSet2);
				}
			}
		}
		while (flag);
		return dictionary;
	}

	private static BattleGrid _0024lFA(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, Grid2D p4, HashSet<BattleActorChar> p5, HashSet<Grid2D> p6, BattleGrid p7)
	{
		BattleGrid[,] array = p1._0024ked();
		if (p4.X < 0 || p4.Y < 0 || p4.Y >= array.GetLength(0) || p4.X >= array.GetLength(1))
		{
			BattleGrid battleGrid = null;
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			BattleGrid[,] array2 = array;
			foreach (BattleGrid battleGrid2 in array2)
			{
				if (_0024LFA(p1, p2, p3, battleGrid2, p5, p6, p7))
				{
					int num3 = Grid2D._0024gFb(battleGrid2._0024DH(), p4);
					int hashCode = battleGrid2._0024DH().GetHashCode();
					if (battleGrid == null || num3 < num || (num3 == num && hashCode < num2))
					{
						battleGrid = battleGrid2;
						num = num3;
						num2 = hashCode;
					}
				}
			}
			return battleGrid;
		}
		BattleGrid destination = null;
		GridUtility._0024ef(array, p4, 1, (BattleGrid battleGrid3) =>
		{
			if (!_0024LFA(p1, p2, p3, battleGrid3, p5, p6, p7))
			{
				return false;
			}
			destination = battleGrid3;
			return true;
		});
		return destination;
	}

	private static bool _0024LFA(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, BattleGrid p4, HashSet<BattleActorChar> p5, HashSet<Grid2D> p6, BattleGrid p7)
	{
		if (p4 == null)
		{
			return false;
		}
		Grid2D p8 = p4._0024DH();
		int num = (p3._0024LI() ? 1 : 0);
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				Grid2D grid2D = Grid2D._0024kFb(p8, new Grid2D(i, j));
				BattleGrid battleGrid = p1._0024vFd(grid2D);
				if (battleGrid == null || p6.Contains(grid2D) || !p3._0024gkC(battleGrid))
				{
					return false;
				}
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if ((battleActorChar != p2 || p7 == null || p7 == p2._0024oGC()) && battleActorChar != null && battleActorChar != p3 && !p5.Contains(battleActorChar) && !BattlePassiveMoveHelper._0024Mdb(battleActorChar) && !battleActorChar._0024kkC())
				{
					return false;
				}
			}
		}
		return true;
	}

	private static void _0024mFA(BattleActorChar p1, Grid2D p2, HashSet<Grid2D> p3)
	{
		int num = (p1._0024LI() ? 1 : 0);
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				p3.Add(Grid2D._0024kFb(p2, new Grid2D(i, j)));
			}
		}
	}

	public static void _0024MFA(ActorSkillBase p1, List<BattleActorChar> p2, IDictionary<BattleActorChar, BattleGrid> p3, bool p4)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p2)
		{
			if (p3.get_Item(item) != item._0024oGC())
			{
				list.Add(item);
			}
		}
		IBattleActorEnv battleActorEnv = p1._0024wdA();
		foreach (BattleActorChar item2 in list)
		{
			p1._0024WtC()._0024cAb(item2, p3.get_Item(item2)._0024DH(), p4: false, 0, 0, p4);
		}
		foreach (BattleActorChar item3 in list)
		{
			battleActorEnv._0024hfd(item3, Grid2D.Null, null, p4: false, p5: true);
			item3._0024FGC(Grid2D.Null);
		}
		foreach (BattleActorChar item4 in list)
		{
			battleActorEnv._0024hfd(item4, p3.get_Item(item4)._0024DH());
			p1._0024neA(item4);
		}
		foreach (BattleActorChar item5 in list)
		{
			p1._0024WtC()._0024EjC(item5);
			p1._0024WtC()._0024fjC(item5._0024wgC());
		}
	}
}
