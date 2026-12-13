using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacterV2(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalWithOtherCharacter(_1, _1)
{
	private Grid2D _0024Cp = Grid2D.Null;

	private readonly Dictionary<BattleActorChar, Grid2D> _0024dp = new Dictionary<BattleActorChar, Grid2D>();

	protected override void _0024WoC()
	{
		base._0024WoC();
		_0024Cp = m_owner._0024pbC();
		_0024dp.Clear();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			_0024dp.set_Item(item, Grid2D._0024dfb(item._0024pbC(), _0024Cp));
		}
	}

	protected override void _0024GpC()
	{
		if (PreferMode != 0)
		{
			base._0024GpC();
		}
		else
		{
			if (Grid2D._0024ZEb(m_owner._0024pbC(), _0024Cp))
			{
				return;
			}
			List<BattleActorChar> list = new List<BattleActorChar>();
			foreach (BattleActorChar item in m_targetsPassiveMove)
			{
				if (item != m_owner && !item._0024QbC() && !item._0024sEC() && item._0024WbC() != null && _0024dp.ContainsKey(item) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
			Dictionary<BattleActorChar, BattleGrid> dictionary = _0024tFA(list);
			List<BattleActorChar> list2 = new List<BattleActorChar>();
			foreach (BattleActorChar item2 in list)
			{
				if (dictionary.get_Item(item2) != item2._0024WbC())
				{
					list2.Add(item2);
				}
			}
			IBattleActorEnv battleActorEnv = _0024TdA();
			foreach (BattleActorChar item3 in list2)
			{
				m_owner._0024wZA(item3, dictionary.get_Item(item3)._0024dH(), _1: false, 0, 0, IsHideTarget);
			}
			foreach (BattleActorChar item4 in list2)
			{
				battleActorEnv._0024dZC(item4, Grid2D.Null, null, false, true);
				item4._0024obC(Grid2D.Null);
			}
			foreach (BattleActorChar item5 in list2)
			{
				battleActorEnv._0024dZC(item5, dictionary.get_Item(item5)._0024dH());
				_0024KeA(item5);
			}
			foreach (BattleActorChar item6 in list2)
			{
				m_owner._0024nDC(item6);
				m_owner._0024NDC(item6._0024EbC());
			}
		}
	}

	private Dictionary<BattleActorChar, BattleGrid> _0024tFA(List<BattleActorChar> _1)
	{
		HashSet<BattleActorChar> hashSet = new HashSet<BattleActorChar>(_1);
		Dictionary<BattleActorChar, BattleGrid> dictionary = new Dictionary<BattleActorChar, BattleGrid>();
		HashSet<Grid2D> hashSet2 = new HashSet<Grid2D>();
		bool flag;
		do
		{
			flag = false;
			dictionary.Clear();
			hashSet2.Clear();
			foreach (BattleActorChar item in _1)
			{
				if (!hashSet.Contains(item))
				{
					dictionary.set_Item(item, item._0024WbC());
					_0024UFA(item, item._0024pbC(), hashSet2);
				}
			}
			foreach (BattleActorChar item2 in _1)
			{
				if (hashSet.Contains(item2))
				{
					Grid2D grid2D = Grid2D._0024Cfb(m_owner._0024pbC(), _0024dp.get_Item(item2));
					BattleGrid battleGrid = _0024TdA()._0024rad(grid2D);
					if (_0024uFA(item2, battleGrid, hashSet, hashSet2))
					{
						dictionary.set_Item(item2, battleGrid);
						_0024UFA(item2, battleGrid._0024dH(), hashSet2);
					}
				}
			}
			foreach (BattleActorChar item3 in _1)
			{
				if (!dictionary.ContainsKey(item3))
				{
					Grid2D grid2D2 = Grid2D._0024Cfb(m_owner._0024pbC(), _0024dp.get_Item(item3));
					BattleGrid battleGrid2 = _0024TFA(item3, grid2D2, hashSet, hashSet2);
					if (battleGrid2 == null)
					{
						hashSet.Remove(item3);
						flag = true;
						break;
					}
					dictionary.set_Item(item3, battleGrid2);
					_0024UFA(item3, battleGrid2._0024dH(), hashSet2);
				}
			}
		}
		while (flag);
		return dictionary;
	}

	private BattleGrid _0024TFA(BattleActorChar _1, Grid2D _1, HashSet<BattleActorChar> _1, HashSet<Grid2D> _1)
	{
		BattleGrid[,] array = _0024TdA()._0024gYC();
		if (_1.X < 0 || _1.Y < 0 || _1.Y >= array.GetLength(0) || _1.X >= array.GetLength(1))
		{
			BattleGrid battleGrid = null;
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			BattleGrid[,] array2 = array;
			foreach (BattleGrid battleGrid2 in array2)
			{
				if (_0024uFA(_1, battleGrid2, _1, _1))
				{
					int num3 = Grid2D._0024YEb(battleGrid2._0024dH(), _1);
					int hashCode = battleGrid2._0024dH().GetHashCode();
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
		GridUtility._0024Df(array, _1, 1, (BattleGrid battleGrid3) =>
		{
			if (!_0024uFA(_1, battleGrid3, _1, _1))
			{
				return false;
			}
			destination = battleGrid3;
			return true;
		});
		return destination;
	}

	private bool _0024uFA(BattleActorChar _1, BattleGrid _1, HashSet<BattleActorChar> _1, HashSet<Grid2D> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		Grid2D grid2D = _1._0024dH();
		int num = (_1._0024LI() ? 1 : 0);
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				Grid2D grid2D2 = Grid2D._0024Cfb(grid2D, new Grid2D(i, j));
				BattleGrid battleGrid = _0024TdA()._0024rad(grid2D2);
				if (battleGrid == null || _1.Contains(grid2D2) || !_1._0024oEC(battleGrid))
				{
					return false;
				}
				BattleActorChar battleActorChar = battleGrid._0024jH();
				if (battleActorChar != null && battleActorChar != _1 && !_1.Contains(battleActorChar) && !BattlePassiveMoveHelper._0024gCb(battleActorChar) && !battleActorChar._0024sEC())
				{
					return false;
				}
			}
		}
		return true;
	}

	private static void _0024UFA(BattleActorChar _1, Grid2D _1, HashSet<Grid2D> _1)
	{
		int num = (_1._0024LI() ? 1 : 0);
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				_1.Add(Grid2D._0024Cfb(_1, new Grid2D(i, j)));
			}
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		_0024dp.Clear();
		_0024Cp = Grid2D.Null;
	}
}
