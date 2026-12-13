using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCountlessTies : BattleActorCompBase, IBattleActorCompCountlessTies, IBattleActorComp, ICommonActorComp, IBattleActorCountlessTies
{
	private IBattleActorCompBufContainer _0024vN;

	private IBattleCompMap _0024VN;

	private IBattleCompActorContainer _0024wN;

	public BattleActorCompCountlessTies(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024vN = ((IBattleActorCharCompOwner)m_owner)._0024TsC();
		_0024VN = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024qsC())._0024QCd();
		_0024wN = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024qsC())._0024rCd();
		return true;
	}

	private List<BattleGrid> _0024qbA(UTuple<BattleActorChar, BattleActorChar> _1)
	{
		if (_1.Item1._0024lFC().m_x != _1.Item2._0024lFC().m_x && _1.Item1._0024lFC().m_y != _1.Item2._0024lFC().m_y)
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (_1.Item1._0024lFC().m_x == _1.Item2._0024lFC().m_x)
		{
			int num = Math.Max(_1.Item1._0024lFC().m_y, _1.Item2._0024lFC().m_y);
			for (int i = Math.Min(_1.Item1._0024lFC().m_y, _1.Item2._0024lFC().m_y) + 1; i < num; i++)
			{
				list.Add(_0024VN._0024aeC(_1.Item1._0024lFC().m_x, i));
			}
		}
		else if (_1.Item1._0024lFC().m_y == _1.Item2._0024lFC().m_y)
		{
			int num2 = Math.Max(_1.Item1._0024lFC().m_x, _1.Item2._0024lFC().m_x);
			for (int j = Math.Min(_1.Item1._0024lFC().m_x, _1.Item2._0024lFC().m_x) + 1; j < num2; j++)
			{
				list.Add(_0024VN._0024aeC(j, _1.Item1._0024lFC().m_y));
			}
		}
		return list;
	}

	public List<UTuple<BattleActorChar, BattleActorChar>> _0024eJC()
	{
		if (!_0024FJC())
		{
			return EnumerableEmptyRefs.EmptyTuple2ActorChars;
		}
		List<UTuple<BattleActorChar, BattleActorChar>> list = new List<UTuple<BattleActorChar, BattleActorChar>>();
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		List<BattleActorChar> list3 = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024wN._0024qUC())
		{
			if (!item._0024gJC())
			{
				continue;
			}
			foreach (BattleActorChar item2 in item._0024GJC())
			{
				if (BattleTeamTypeRelationship._0024hyA(item2, (BattleActorBase)m_owner))
				{
					list2.Add(item);
					break;
				}
			}
		}
		foreach (BattleActorChar item3 in list2)
		{
			foreach (BattleActorChar item4 in list2)
			{
				if (item3 != item4 && (item3._0024lFC().m_x == item4._0024lFC().m_x || item3._0024lFC().m_y == item4._0024lFC().m_y))
				{
					if (!list3.Contains(item3))
					{
						list3.Add(item3);
					}
					if (!list3.Contains(item4))
					{
						list3.Add(item4);
					}
				}
			}
		}
		list3.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) => battleActorChar._0024AFC() - battleActorChar2._0024AFC());
		List<UTuple<BattleActorChar, BattleActorChar>> list4 = new List<UTuple<BattleActorChar, BattleActorChar>>();
		List<BattleActorChar> list5 = new List<BattleActorChar>();
		foreach (BattleActorChar item5 in list3)
		{
			foreach (BattleActorChar item6 in list3)
			{
				if (item5 != item6 && !list5.Contains(item6) && (item5._0024lFC().m_x == item6._0024lFC().m_x || item5._0024lFC().m_y == item6._0024lFC().m_y))
				{
					list4.Add(new UTuple<BattleActorChar, BattleActorChar>(item5, item6));
				}
			}
			list5.Add(item5);
		}
		foreach (UTuple<BattleActorChar, BattleActorChar> item7 in list4)
		{
			bool flag = false;
			foreach (BattleGrid item8 in _0024qbA(item7))
			{
				if (item8._0024JH() != null && (!item8._0024JH()._0024SFC()._0024NH() || !item8._0024kH()) && list3.Contains(item8._0024JH()))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(item7);
			}
		}
		return list;
	}

	public List<BattleGrid> _0024EJC()
	{
		if (!_0024FJC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (UTuple<BattleActorChar, BattleActorChar> item in _0024eJC())
		{
			foreach (BattleGrid item2 in _0024qbA(item))
			{
				if (!item2._0024NH() && !item2._0024kH())
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public List<BattleActorChar> _0024fJC(BattleGrid _1)
	{
		if (!_0024FJC())
		{
			return new List<BattleActorChar>();
		}
		Dictionary<int, List<BattleActorChar>> dictionary = new Dictionary<int, List<BattleActorChar>>();
		foreach (UTuple<BattleActorChar, BattleActorChar> item in _0024eJC())
		{
			foreach (BattleGrid item2 in _0024qbA(item))
			{
				if (item2._0024NH() || item2._0024kH())
				{
					continue;
				}
				int key = item2._0024DH()._0024yEb();
				if (!dictionary.ContainsKey(key))
				{
					List<BattleActorChar> list = new List<BattleActorChar>();
					list.Add(item.Item1);
					list.Add(item.Item2);
					dictionary.Add(key, list);
					continue;
				}
				if (!dictionary.get_Item(key).Contains(item.Item1))
				{
					dictionary.get_Item(key).Add(item.Item1);
				}
				if (!dictionary.get_Item(key).Contains(item.Item2))
				{
					dictionary.get_Item(key).Add(item.Item2);
				}
			}
		}
		if (!dictionary.TryGetValue(_1._0024DH()._0024yEb(), out var value))
		{
			return new List<BattleActorChar>();
		}
		return value;
	}

	public bool _0024FJC()
	{
		return _0024vN._0024bGC(FightLogicFlag.FightLogicFlag_CountlessTiesSrcActor);
	}

	public bool _0024gJC()
	{
		return _0024vN._0024bGC(FightLogicFlag.FightLogicFlag_CountlessTiesCarrier);
	}

	public List<BattleActorChar> _0024GJC()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (ActorBufBase item in _0024vN._0024VgC(FightLogicFlag.FightLogicFlag_CountlessTiesCarrier))
		{
			if (item._0024bl() != null)
			{
				list.Add(item._0024bl());
			}
		}
		return list;
	}
}
