using System.Collections.Generic;
using System.Linq;

namespace ProjectU.LogicBase.Utility;

public static class SelectByWeight
{
	public delegate int GetWeightFunc(int p1);

	public delegate int GetRandom(int p1);

	private struct SortItem
	{
		public int Idx;

		public int Wt;
	}

	public static int _0024uf(GetWeightFunc p1, GetRandom p2)
	{
		List<int> list = new List<int>();
		_0024Uf(p1, 1, p2, list);
		if (list.Count != 0)
		{
			return list.get_Item(0);
		}
		return -1;
	}

	public static void _0024Uf(GetWeightFunc p1, int p2, GetRandom p3, List<int> p4)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<SortItem> list = new List<SortItem>(p2);
		list.Clear();
		p4.Clear();
		while ((num3 = p1(num2)) >= 0)
		{
			if (num3 > 0)
			{
				num += num3;
				list.Add(new SortItem
				{
					Idx = num2,
					Wt = p3(num3 * 1000)
				});
			}
			num2++;
		}
		int count = list.Count;
		if (num == 0 || count <= 0)
		{
			return;
		}
		if (p2 >= count)
		{
			p4.AddRange(list.Select((SortItem sortItem) => sortItem.Idx));
			return;
		}
		list.Sort((SortItem sortItem2, SortItem sortItem) =>
		{
			int num5 = sortItem.Wt - sortItem2.Wt;
			return (num5 != 0) ? num5 : (sortItem.Idx - sortItem2.Idx);
		});
		for (int num4 = 0; num4 < p2; num4++)
		{
			p4.Add(list.get_Item(num4).Idx);
		}
	}
}
