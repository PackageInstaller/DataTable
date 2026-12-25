using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public static class ShuffleTools
{
	public static void _0024wf<T>(IBattleActorEnv p1, List<T> p2, out List<T> p3)
	{
		p3 = p2.ToList();
		for (int i = 0; i < p3.Count; i++)
		{
			int num = p1._0024Rgd(p3.Count);
			if (num != i)
			{
				T value = p3.get_Item(num);
				p3.set_Item(num, p3.get_Item(i));
				p3.set_Item(i, value);
			}
		}
	}

	public static void _0024Wf<T>(IBattleActorEnv p1, List<T> p2, out List<T> p3)
	{
		int count = p2.Count;
		for (int i = 0; i < count; i++)
		{
			int num = p1._0024Rgd(count);
			if (num != i)
			{
				T value = p2.get_Item(num);
				p2.set_Item(num, p2.get_Item(i));
				p2.set_Item(i, value);
			}
		}
		p3 = p2;
	}
}
