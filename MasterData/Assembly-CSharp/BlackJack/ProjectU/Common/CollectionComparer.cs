using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public static class CollectionComparer
{
	public static bool _0024odb<T>(IEnumerable<T> _1, IEnumerable<T> _1)
	{
		if (_1 == null && _1 == null)
		{
			return true;
		}
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if (_1.Count() != _1.Count())
		{
			return false;
		}
		int num = _1.Count();
		for (int i = 0; i < num; i++)
		{
			T val = _1.ElementAt(i);
			T val2 = _1.ElementAt(i);
			if (val == null)
			{
				if (val2 != null)
				{
					return false;
				}
			}
			else if (!val.Equals(val2))
			{
				return false;
			}
		}
		return true;
	}
}
