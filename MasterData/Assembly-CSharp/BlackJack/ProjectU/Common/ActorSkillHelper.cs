using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class ActorSkillHelper
{
	public static bool _0024dFA(BattleGrid _1, SkillCastTargetFilterType _1, BattleActorBase _1, ISkillEnv _1, int _1, out BattleActorChar _1, ActorSkillBase _1 = null, List<int> _1 = null)
	{
		_1 = null;
		bool flag = false;
		switch (_1)
		{
		case SkillCastTargetFilterType.SkillCastTargetFilterType_All:
			if (_1._0024SH(_1) != null)
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_AllExceptSelf:
		{
			BattleActorBase battleActorBase4 = _1._0024SH(_1);
			if (battleActorBase4 != null && battleActorBase4 != _1)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendly:
		{
			BattleActorBase battleActorBase7 = _1._0024SH(_1);
			if (battleActorBase7 != null && !_1._0024zpC(battleActorBase7))
			{
				flag = true;
			}
			if (!flag && _1 != null)
			{
				BattleActorChar battleActorChar7 = _0024DFA(_1, _1, _1);
				if (battleActorChar7 != null && !_1._0024zpC(battleActorChar7))
				{
					_1 = battleActorChar7;
					flag = true;
				}
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_Friendly:
		{
			BattleActorBase battleActorBase = _1._0024SH(_1);
			if (battleActorBase != null && _1._0024zpC(battleActorBase))
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_OpenSpace:
			if (_1._0024SH() == null)
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyExceptSelf:
		{
			BattleActorBase battleActorBase3 = _1._0024SH(_1);
			if (battleActorBase3 != null && _1._0024zpC(battleActorBase3) && battleActorBase3 != _1)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyActionEnd:
			if (_1._0024SH() is BattleActorChar battleActorChar4 && _1._0024zpC(battleActorChar4) && battleActorChar4._0024PEC())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_SameTeamTypeExceptSelf:
		{
			BattleActorBase battleActorBase2 = _1._0024SH(_1);
			if (battleActorBase2 != null && battleActorBase2._0024kbC() == _1._0024kbC() && battleActorBase2 != _1)
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_Master:
		{
			BattleActorBase battleActorBase5 = _1._0024SH(_1);
			if (battleActorBase5 != null && battleActorBase5._0024EbC() == _1.MasterID && battleActorBase5._0024kbC() == _1._0024kbC())
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyAndSelf:
		{
			BattleActorBase battleActorBase8 = _1._0024SH(_1);
			if (battleActorBase8 != null && !_1._0024zpC(battleActorBase8))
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
			BattleActorBase battleActorBase6 = _1._0024SH(_1);
			if (battleActorBase6 != null && _1._0024zpC(battleActorBase6) && battleActorBase6.GetCurrHp() < battleActorBase6._0024dBC())
			{
				flag = true;
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_NotFriendlyExceptMonsterRefiner:
			if (_1._0024SH(_1) is BattleActorChar battleActorChar3 && !_1._0024zpC(battleActorChar3) && !battleActorChar3._0024eFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyExceptMonsterRefiner:
			if (_1._0024SH(_1) is BattleActorChar battleActorChar2 && _1._0024zpC(battleActorChar2) && !battleActorChar2._0024eFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_AllExceptMonsterRefiner:
			if (_1._0024SH(_1) is BattleActorChar battleActorChar6 && !battleActorChar6._0024eFA())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_OpenSpace3by3:
		{
			IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024by(_1._0024JmC(), _1, null, SkillFormType.SkillFormType_Square1);
			if (enumerable.Count() != 9)
			{
				break;
			}
			flag = true;
			foreach (BattleGrid item in enumerable)
			{
				if (item._0024SH() != null)
				{
					flag = false;
					break;
				}
				if (item._0024NH() != null)
				{
					flag = false;
					break;
				}
			}
			break;
		}
		case SkillCastTargetFilterType.SkillCastTargetFilterType_FriendlyNotActionEnd:
			if (_1._0024SH() is BattleActorChar battleActorChar5 && _1._0024zpC(battleActorChar5) && !battleActorChar5._0024PEC())
			{
				flag = true;
			}
			break;
		case SkillCastTargetFilterType.SkillCastTargetFilterType_CareerType:
		{
			if (!(_1._0024SH(_1) is BattleActorChar battleActorChar))
			{
				break;
			}
			List<int> list = _1;
			if (list == null && _1 != null)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024AoC());
				if (configDataSkillInfo != null)
				{
					list = configDataSkillInfo.CastTargetFilterParam;
				}
			}
			if (list != null && list.Contains((int)battleActorChar._0024ibC()))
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

	private static BattleActorChar _0024DFA(ActorSkillBase _1, BattleGrid _1, BattleActorBase _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024AoC());
		if (configDataSkillInfo != null && configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_DisplaceNonNormal && configDataSkillInfo.GridSelectCond.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3))
		{
			foreach (BattleActorChar item in _1._0024TdA()._0024NqC())
			{
				if (item != _1 && Grid2D._0024ZEb(item._0024pbC(), _1._0024dH()))
				{
					return item;
				}
			}
		}
		return null;
	}

	public static bool _0024eFA(this BattleActorChar _1)
	{
		if (_1._0024qeC())
		{
			return true;
		}
		return _1._0024Hi();
	}

	public static void _0024EFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		BattleActorBase battleActorBase = _1._0024boC();
		IBattleActorEnv battleActorEnv = _1._0024TdA();
		Dictionary<int, BattleGrid> actorId2Grid = new Dictionary<int, BattleGrid>();
		List<BattleGrid> destGrids = new List<BattleGrid>();
		foreach (BattleActorChar target in _1)
		{
			GridUtility._0024Df(battleActorEnv._0024gYC(), battleActorBase._0024pbC(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null || battleGrid._0024jH() != null)
				{
					return false;
				}
				if (destGrids.Contains(battleGrid))
				{
					return false;
				}
				if (battleGrid._0024FH(target._0024jI()))
				{
					actorId2Grid.Add(target._0024EbC(), battleGrid);
					destGrids.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar item in _1)
		{
			if (!actorId2Grid.TryGetValue(item._0024EbC(), out var value))
			{
				value = item._0024WbC();
			}
			battleActorBase._0024wZA(item, value._0024dH(), _1: false, 0, 0, _1);
			battleActorEnv._0024dZC(item, value._0024dH());
			_1._0024KeA(item);
			battleActorBase._0024nDC(item);
			battleActorBase._0024NDC(item._0024EbC());
		}
	}

	public static bool _0024fFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		BattleActorChar battleActorChar = _1.FirstOrDefault();
		if (battleActorChar == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = _1._0024boC();
		IBattleActorEnv battleActorEnv = _1._0024TdA();
		Grid2D grid2D = new Grid2D(0, 0);
		Grid2D? grid2D2 = _1._0024PeA();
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
		BattleGrid battleGrid = battleActorEnv._0024rad(Grid2D._0024Cfb(battleActorBase._0024pbC(), grid2D));
		if (battleGrid == null)
		{
			return false;
		}
		if (battleGrid._0024jH() != null)
		{
			return false;
		}
		if (!battleGrid._0024FH(battleActorChar._0024jI()))
		{
			return false;
		}
		battleActorBase._0024wZA(battleActorChar, battleGrid._0024dH(), _1: false, 0, 0, _1);
		battleActorEnv._0024dZC(battleActorChar, battleGrid._0024dH());
		_1._0024KeA(battleActorChar);
		battleActorBase._0024nDC(battleActorChar);
		battleActorBase._0024NDC(battleActorChar._0024EbC());
		return true;
	}

	public static List<BattleActorChar> _0024FFA(ActorSkillBase _1, int _1, Predicate<BattleActorChar> _1, Grid2D? _1 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = _1._0024boC();
		IBattleActorEnv battleActorEnv = _1._0024TdA();
		Grid2D? grid2D = _1 ?? _1._0024PeA();
		if (!grid2D.HasValue)
		{
			return list;
		}
		Grid2D value = grid2D.Value;
		if (Grid2D._0024ZEb(value, Grid2D.Zero))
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
			BattleGrid battleGrid = battleActorEnv._0024rad(Grid2D._0024Cfb(battleActorBase._0024pbC(), grid2D2));
			if (battleGrid != null && battleGrid._0024SH() is BattleActorChar battleActorChar && _1(battleActorChar) && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	public static List<BattleActorChar> _0024gFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = _1._0024boC();
		IBattleActorEnv battleActorEnv = _1._0024TdA();
		BattleGrid battleGrid = battleActorEnv._0024Xad(battleActorBase);
		if (battleGrid == null)
		{
			list.AddRange(_1);
			return list;
		}
		Grid2D grid2D = battleGrid._0024dH();
		Grid2D grid2D2 = battleActorBase._0024pbC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in _1)
		{
			Grid2D grid2D3 = Grid2D._0024dfb(item._0024pbC(), grid2D);
			BattleGrid battleGrid2 = battleActorEnv._0024rad(Grid2D._0024Cfb(grid2D2, grid2D3));
			if (battleGrid2 == null || battleGrid2._0024jH() != null || list2.Contains(battleGrid2) || !battleGrid2._0024FH(item._0024jI()))
			{
				list.Add(item);
				continue;
			}
			list2.Add(battleGrid2);
			battleActorBase._0024wZA(item, battleGrid2._0024dH(), _1: false, 0, 0, _1);
			battleActorEnv._0024dZC(item, battleGrid2._0024dH());
			_1._0024KeA(item);
			battleActorBase._0024nDC(item);
			battleActorBase._0024NDC(item._0024EbC());
		}
		return list;
	}

	public static List<BattleActorChar> _0024GFA(ActorSkillBase _1, List<BattleActorChar> _1, bool _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorBase battleActorBase = _1._0024boC();
		IBattleActorEnv battleActorEnv = _1._0024TdA();
		BattleGrid battleGrid = battleActorEnv._0024Xad(battleActorBase);
		if (battleGrid == null)
		{
			list.AddRange(_1);
			return list;
		}
		Grid2D grid2D = battleGrid._0024dH();
		Grid2D grid2D2 = battleActorBase._0024pbC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in _1)
		{
			Grid2D grid2D3 = Grid2D._0024dfb(item._0024pbC(), grid2D);
			BattleGrid battleGrid2 = battleActorEnv._0024rad(Grid2D._0024Cfb(grid2D2, grid2D3));
			if (battleGrid2 == null || battleGrid2._0024jH() != null || list2.Contains(battleGrid2) || !battleGrid2._0024FH(item._0024jI()))
			{
				list.Add(item);
				continue;
			}
			list2.Add(battleGrid2);
			battleActorBase._0024wZA(item, battleGrid2._0024dH(), _1: false, 0, 0, _1);
			battleActorEnv._0024dZC(item, battleGrid2._0024dH());
			_1._0024KeA(item);
			battleActorBase._0024nDC(item);
			battleActorBase._0024NDC(item._0024EbC());
		}
		return list;
	}
}
