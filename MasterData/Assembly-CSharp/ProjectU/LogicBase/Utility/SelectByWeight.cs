using System.Collections.Generic;
using System.Linq;

namespace ProjectU.LogicBase.Utility;

public static class SelectByWeight
{
	public delegate int GetWeightFunc(int _1);

	public delegate int GetRandom(int _1);

	private struct SortItem
	{
		public int Idx;

		public int Wt;
	}

	public static int _0024Tf(GetWeightFunc _1, GetRandom _1)
	{
		List<int> list = new List<int>();
		_0024uf(_1, 1, _1, list);
		if (list.Count != 0)
		{
			return list.get_Item(0);
		}
		return -1;
	}

	public static void _0024uf(GetWeightFunc _1, int _1, GetRandom _1, List<int> _1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<SortItem> list = new List<SortItem>(_1);
		list.Clear();
		_1.Clear();
		while ((num3 = _1(num2)) >= 0)
		{
			if (num3 > 0)
			{
				num += num3;
				list.Add(new SortItem
				{
					Idx = num2,
					Wt = _1(num3 * 1000)
				});
			}
			num2++;
		}
		int count = list.Count;
		if (num == 0 || count <= 0)
		{
			return;
		}
		if (_1 >= count)
		{
			_1.AddRange(list.Select((SortItem sortItem) => sortItem.Idx));
			return;
		}
		list.Sort((SortItem sortItem2, SortItem sortItem) =>
		{
			int num5 = sortItem.Wt - sortItem2.Wt;
			return (num5 != 0) ? num5 : (sortItem.Idx - sortItem2.Idx);
		});
		for (int num4 = 0; num4 < _1; num4++)
		{
			_1.Add(list.get_Item(num4).Idx);
		}
	}
}
