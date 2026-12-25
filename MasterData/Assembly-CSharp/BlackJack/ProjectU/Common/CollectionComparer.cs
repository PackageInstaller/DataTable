using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public static class CollectionComparer
{
	public static bool _0024vDb<T>(IEnumerable<T> p1, IEnumerable<T> p2)
	{
		if (p1 == null && p2 == null)
		{
			return true;
		}
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if (p1.Count() != p2.Count())
		{
			return false;
		}
		int num = p1.Count();
		for (int i = 0; i < num; i++)
		{
			T val = p1.ElementAt(i);
			T val2 = p2.ElementAt(i);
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
