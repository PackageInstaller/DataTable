using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public static class ShuffleTools
{
	public static void _0024wf<T>(IBattleActorEnv _1, List<T> _1, out List<T> _1)
	{
		_1 = _1.ToList();
		for (int i = 0; i < _1.Count; i++)
		{
			int num = _1._0024Pfd(_1.Count);
			if (num != i)
			{
				T value = _1.get_Item(num);
				_1.set_Item(num, _1.get_Item(i));
				_1.set_Item(i, value);
			}
		}
	}

	public static void _0024Wf<T>(IBattleActorEnv _1, List<T> _1, out List<T> _1)
	{
		int count = _1.Count;
		for (int i = 0; i < count; i++)
		{
			int num = _1._0024Pfd(count);
			if (num != i)
			{
				T value = _1.get_Item(num);
				_1.set_Item(num, _1.get_Item(i));
				_1.set_Item(i, value);
			}
		}
		_1 = _1;
	}
}
