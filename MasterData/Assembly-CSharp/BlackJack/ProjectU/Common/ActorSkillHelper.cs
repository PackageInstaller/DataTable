using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class ActorSkillHelper
{
	public static bool _0024bFA(BattleGrid _1, SkillCastTargetFilterType _1, BattleActorBase _1, ISkillEnv _1, int _1, out BattleActorChar _1, ActorSkillBase _1 = null, List<int> _1 = null)
	{
		_1 = null;
		bool flag = false;
		switch (_1)
		{
		case SkillCastTargetFilterType.SkillCastTargetFilterType_All:
			if (_1._0024tH(_1) != null)
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_AllExceptSelf:
		{
			BattleActorBase battleActorBase4 = _1._0024tH(_1);
			if (battleActorBase4 != null && battleActorBase4 != _1)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly:
		{
			BattleActorBase battleActorBase7 = _1._0024tH(_1);
			if (battleActorBase7 != null && !_1._0024VTC(battleActorBase7))
			{
				flag = true;
			}
			if (!flag && _1 != null)
			{
				BattleActorChar battleActorChar7 = _0024BFA(_1, _1, _1);
				if (battleActorChar7 != null && !_1._0024VTC(battleActorChar7))
				{
					_1 = battleActorChar7;
					flag = true;
				}
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly:
		{
			BattleActorBase battleActorBase = _1._0024tH(_1);
			if (battleActorBase != null && _1._0024VTC(battleActorBase))
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_OpenSpace:
			if (_1._0024tH() == null)
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyExceptSelf:
		{
			BattleActorBase battleActorBase3 = _1._0024tH(_1);
			if (battleActorBase3 != null && _1._0024VTC(battleActorBase3) && battleActorBase3 != _1)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyActionEnd:
			if (_1._0024tH() is BattleActorChar battleActorChar4 && _1._0024VTC(battleActorChar4) && battleActorChar4._0024LjC())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_SameTeamTypeExceptSelf:
		{
			BattleActorBase battleActorBase2 = _1._0024tH(_1);
			if (battleActorBase2 != null && battleActorBase2._0024gFC() == _1._0024gFC() && battleActorBase2 != _1)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_Master:
		{
			BattleActorBase battleActorBase5 = _1._0024tH(_1);
			if (battleActorBase5 != null && battleActorBase5._0024AFC() == _1.MasterID && battleActorBase5._0024gFC() == _1._0024gFC())
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyAndSelf:
		{
			BattleActorBase battleActorBase8 = _1._0024tH(_1);
			if (battleActorBase8 != null && !_1._0024VTC(battleActorBase8))
			{
				flag = true;
			}
			if (battleActorBase8 != null && battleActorBase8 == _1)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyNotFulHealth:
		{
			BattleActorBase battleActorBase6 = _1._0024tH(_1);
			if (battleActorBase6 != null && _1._0024VTC(battleActorBase6) && battleActorBase6.GetCurrHp() < battleActorBase6._0024zFC())
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyExceptMonsterRefiner:
			if (_1._0024tH(_1) is BattleActorChar battleActorChar3 && !_1._0024VTC(battleActorChar3) && !battleActorChar3._0024cFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyExceptMonsterRefiner:
			if (_1._0024tH(_1) is BattleActorChar battleActorChar2 && _1._0024VTC(battleActorChar2) && !battleActorChar2._0024cFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_AllExceptMonsterRefiner:
			if (_1._0024tH(_1) is BattleActorChar battleActorChar6 && !battleActorChar6._0024cFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_OpenSpace3by3:
		{
			IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024Ay(_1._0024gQC(), _1, null, SkillFormType.SkillFormType_Square1);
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
			if (_1._0024tH() is BattleActorChar battleActorChar5 && _1._0024VTC(battleActorChar5) && !battleActorChar5._0024LjC())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_CareerType:
		{
			if (!(_1._0024tH(_1) is BattleActorChar battleActorChar))
			{
				break;
			}
			List<int> list = _1;
			if (list == null && _1 != null)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
				if (configDataSkillInfo != null)
				{
					list = configDataSkillInfo.CastTargetFilterParam;
				}
			}
			if (list != null && list.Contains((int)battleActorChar._0024eFC()))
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

	private static BattleActorChar _0024BFA(ActorSkillBase _1, BattleGrid _1, BattleActorBase _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
		if (configDataSkillInfo != null && configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_DisplaceNonNormal && configDataSkillInfo.GridSelectCond.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3))
		{
			foreach (BattleActorChar item in _1._0024rdA()._0024qUC())
			{
				if (item != _1 && Grid2D._0024bfb(item._0024lFC(), _1._0024DH()))
				{
					return item;
				}
			}
		}
		return null;
	}

	public static bool _0024cFA(this BattleActorChar _1)
	{
		if (_1._0024LIC())
		{
			return true;
		}
		return _1._0024Hi();
	}

	public static void _0024CFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		BattleActorBase battleActorBase = _1._0024ysC();
		IBattleActorEnv battleActorEnv = _1._0024rdA();
		Dictionary<int, BattleGrid> actorId2Grid = new Dictionary<int, BattleGrid>();
		List<BattleGrid> destGrids = new List<BattleGrid>();
		foreach (BattleActorChar target in _1)
		{
			GridUtility._0024ef(battleActorEnv._0024idd(), battleActorBase._0024lFC(), 1, (BattleGrid battleGrid) =>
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
					actorId2Grid.Add(target._0024AFC(), battleGrid);
					destGrids.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar item in _1)
		{
			if (!actorId2Grid.TryGetValue(item._0024AFC(), out var value))
			{
				value = item._0024SFC();
			}
			battleActorBase._0024XZA(item, value._0024DH(), _1: false, 0, 0, _1);
			battleActorEnv._0024fed(item, value._0024DH());
			_1._0024IeA(item);
			battleActorBase._0024IiC(item);
			battleActorBase._0024jiC(item._0024AFC());
		}
	}

	public static bool _0024dFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		BattleActorChar battleActorChar = _1.FirstOrDefault();
		if (battleActorChar == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = _1._0024ysC();
		IBattleActorEnv battleActorEnv = _1._0024rdA();
		Grid2D grid2D = new Grid2D(0, 0);
		Grid2D? grid2D2 = _1._0024NeA();
		Grid2D grid2D3 = ((!grid2D2.HasValue) ? Grid2D.Zero : grid2D2.Value);
		bool flag = false;
		if (grid2D3.m_x == 0 && Math.Abs(grid2D3.m_y) == 1)
		{
			grid2D = new Grid2D(0, -grid2D3.m_y);
			flag = true;
		}
		else if (grid2D3.m_y == 0 && Math.Abs(grid2D3.m_x) == 1)
		{
			grid2D = new Grid2D(-grid2D3.m_x, 0);
			flag = true;
		}
		if (!flag)
		{
			return false;
		}
		BattleGrid battleGrid = battleActorEnv._0024tEd(Grid2D._0024efb(battleActorBase._0024lFC(), grid2D));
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
		battleActorBase._0024XZA(battleActorChar, battleGrid._0024DH(), _1: false, 0, 0, _1);
		battleActorEnv._0024fed(battleActorChar, battleGrid._0024DH());
		_1._0024IeA(battleActorChar);
		battleActorBase._0024IiC(battleActorChar);
		battleActorBase._0024jiC(battleActorChar._0024AFC());
		return true;
	}

	public static List<BattleActorChar> _0024DFA(ActorSkillBase _1, int _1, Predicate<BattleActorChar> _1, Grid2D? _1 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = _1._0024ysC();
		IBattleActorEnv battleActorEnv = _1._0024rdA();
		Grid2D? grid2D = _1 ?? _1._0024NeA();
		if (!grid2D.HasValue)
		{
			return list;
		}
		Grid2D value = grid2D.Value;
		if (Grid2D._0024bfb(value, Grid2D.Zero))
		{
			return list;
		}
		Grid2D[] array = ((_1 != 2) ? new Grid2D[2]
		{
			value,
			new Grid2D(-value.m_x, -value.m_y)
		} : new Grid2D[2]
		{
			new Grid2D(-value.m_y, value.m_x),
			new Grid2D(value.m_y, -value.m_x)
		});
		Grid2D[] array2 = array;
		foreach (Grid2D grid2D2 in array2)
		{
			BattleGrid battleGrid = battleActorEnv._0024tEd(Grid2D._0024efb(battleActorBase._0024lFC(), grid2D2));
			if (battleGrid != null && battleGrid._0024tH() is BattleActorChar battleActorChar && _1(battleActorChar) && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	public static List<BattleActorChar> _0024eFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = _1._0024ysC();
		IBattleActorEnv battleActorEnv = _1._0024rdA();
		BattleGrid battleGrid = battleActorEnv._0024ZEd(battleActorBase);
		if (battleGrid == null)
		{
			list.AddRange(_1);
			return list;
		}
		Grid2D grid2D = battleGrid._0024DH();
		Grid2D grid2D2 = battleActorBase._0024lFC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in _1)
		{
			Grid2D grid2D3 = Grid2D._0024Efb(item._0024lFC(), grid2D);
			BattleGrid battleGrid2 = battleActorEnv._0024tEd(Grid2D._0024efb(grid2D2, grid2D3));
			if (battleGrid2 == null || battleGrid2._0024JH() != null || list2.Contains(battleGrid2) || !battleGrid2._0024gH(item._0024jI()))
			{
				list.Add(item);
				continue;
			}
			list2.Add(battleGrid2);
			battleActorBase._0024XZA(item, battleGrid2._0024DH(), _1: false, 0, 0, _1);
			battleActorEnv._0024fed(item, battleGrid2._0024DH());
			_1._0024IeA(item);
			battleActorBase._0024IiC(item);
			battleActorBase._0024jiC(item._0024AFC());
		}
		return list;
	}

	public static List<BattleActorChar> _0024EFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = _1._0024ysC();
		IBattleActorEnv battleActorEnv = _1._0024rdA();
		BattleGrid battleGrid = battleActorEnv._0024ZEd(battleActorBase);
		if (battleGrid == null)
		{
			list.AddRange(_1);
			return list;
		}
		Grid2D grid2D = battleGrid._0024DH();
		Grid2D grid2D2 = battleActorBase._0024lFC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in _1)
		{
			Grid2D grid2D3 = Grid2D._0024Efb(item._0024lFC(), grid2D);
			BattleGrid battleGrid2 = battleActorEnv._0024tEd(Grid2D._0024efb(grid2D2, grid2D3));
			if (battleGrid2 == null || battleGrid2._0024JH() != null || list2.Contains(battleGrid2) || !battleGrid2._0024gH(item._0024jI()))
			{
				list.Add(item);
				continue;
			}
			list2.Add(battleGrid2);
			battleActorBase._0024XZA(item, battleGrid2._0024DH(), _1: false, 0, 0, _1);
			battleActorEnv._0024fed(item, battleGrid2._0024DH());
			_1._0024IeA(item);
			battleActorBase._0024IiC(item);
			battleActorBase._0024jiC(item._0024AFC());
		}
		return list;
	}
}
