using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCountlessTies : BattleActorCompBase, IBattleActorCompCountlessTies, IBattleActorComp, ICommonActorComp, IBattleActorCountlessTies
{
	private IBattleActorCompBufContainer _0024Ao;

	private IBattleCompMap _0024bo;

	private IBattleCompActorContainer _0024Bo;

	public BattleActorCompCountlessTies(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024Ao = ((IBattleActorCharCompOwner)m_owner)._0024stC();
		_0024bo = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024OtC())._0024SDd();
		_0024Bo = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024OtC())._0024tDd();
		return true;
	}

	private List<BattleGrid> _0024ubA(UTuple<BattleActorChar, BattleActorChar> p1)
	{
		if (p1.Item1._0024GGC().m_x != p1.Item2._0024GGC().m_x && p1.Item1._0024GGC().m_y != p1.Item2._0024GGC().m_y)
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (p1.Item1._0024GGC().m_x == p1.Item2._0024GGC().m_x)
		{
			int num = Math.Max(p1.Item1._0024GGC().m_y, p1.Item2._0024GGC().m_y);
			for (int i = Math.Min(p1.Item1._0024GGC().m_y, p1.Item2._0024GGC().m_y) + 1; i < num; i++)
			{
				list.Add(_0024bo._0024VEC(p1.Item1._0024GGC().m_x, i));
			}
		}
		else if (p1.Item1._0024GGC().m_y == p1.Item2._0024GGC().m_y)
		{
			int num2 = Math.Max(p1.Item1._0024GGC().m_x, p1.Item2._0024GGC().m_x);
			for (int j = Math.Min(p1.Item1._0024GGC().m_x, p1.Item2._0024GGC().m_x) + 1; j < num2; j++)
			{
				list.Add(_0024bo._0024VEC(j, p1.Item1._0024GGC().m_y));
			}
		}
		return list;
	}

	public List<UTuple<BattleActorChar, BattleActorChar>> _0024BKC()
	{
		if (!_0024dKC())
		{
			return EnumerableEmptyRefs.EmptyTuple2ActorChars;
		}
		List<UTuple<BattleActorChar, BattleActorChar>> list = new List<UTuple<BattleActorChar, BattleActorChar>>();
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		List<BattleActorChar> list3 = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024Bo._0024QVC())
		{
			if (!item._0024DKC())
			{
				continue;
			}
			foreach (BattleActorChar item2 in item._0024eKC())
			{
				if (BattleTeamTypeRelationship._0024bYA(item2, (BattleActorBase)m_owner))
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
				if (item3 != item4 && (item3._0024GGC().m_x == item4._0024GGC().m_x || item3._0024GGC().m_y == item4._0024GGC().m_y))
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
		list3.Sort((BattleActorChar p1, BattleActorChar p2) => p1._0024wgC() - p2._0024wgC());
		List<UTuple<BattleActorChar, BattleActorChar>> list4 = new List<UTuple<BattleActorChar, BattleActorChar>>();
		List<BattleActorChar> list5 = new List<BattleActorChar>();
		foreach (BattleActorChar item5 in list3)
		{
			foreach (BattleActorChar item6 in list3)
			{
				if (item5 != item6 && !list5.Contains(item6) && (item5._0024GGC().m_x == item6._0024GGC().m_x || item5._0024GGC().m_y == item6._0024GGC().m_y))
				{
					list4.Add(new UTuple<BattleActorChar, BattleActorChar>(item5, item6));
				}
			}
			list5.Add(item5);
		}
		foreach (UTuple<BattleActorChar, BattleActorChar> item7 in list4)
		{
			bool flag = false;
			foreach (BattleGrid item8 in _0024ubA(item7))
			{
				if (item8._0024JH() != null && (!item8._0024JH()._0024oGC()._0024NH() || !item8._0024kH()) && list3.Contains(item8._0024JH()))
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

	public List<BattleGrid> _0024cKC()
	{
		if (!_0024dKC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (UTuple<BattleActorChar, BattleActorChar> item in _0024BKC())
		{
			foreach (BattleGrid item2 in _0024ubA(item))
			{
				if (!item2._0024NH() && !item2._0024kH())
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public List<BattleActorChar> _0024CKC(BattleGrid p1)
	{
		if (!_0024dKC())
		{
			return new List<BattleActorChar>();
		}
		Dictionary<int, List<BattleActorChar>> dictionary = new Dictionary<int, List<BattleActorChar>>();
		foreach (UTuple<BattleActorChar, BattleActorChar> item in _0024BKC())
		{
			foreach (BattleGrid item2 in _0024ubA(item))
			{
				if (item2._0024NH() || item2._0024kH())
				{
					continue;
				}
				int key = item2._0024DH()._0024eFb();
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
		if (!dictionary.TryGetValue(p1._0024DH()._0024eFb(), out var value))
		{
			return new List<BattleActorChar>();
		}
		return value;
	}

	public bool _0024dKC()
	{
		return _0024Ao._0024xhC(FightLogicFlag.FightLogicFlag_CountlessTiesSrcActor);
	}

	public bool _0024DKC()
	{
		return _0024Ao._0024xhC(FightLogicFlag.FightLogicFlag_CountlessTiesCarrier);
	}

	public List<BattleActorChar> _0024eKC()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (ActorBufBase item in _0024Ao._0024RhC(FightLogicFlag.FightLogicFlag_CountlessTiesCarrier))
		{
			if (item._0024bl() != null)
			{
				list.Add(item._0024bl());
			}
		}
		return list;
	}
}
