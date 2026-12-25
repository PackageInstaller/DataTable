using System;
using System.Collections.Generic;
using System.Linq;

namespace BJSYGameCore;

public static class LinqHelper
{
	public static IEnumerable<T> skipUntil<T>(this IEnumerable<T> p1, Func<T, bool> p2)
	{
		return p1.SkipWhile((T arg) => !p2(arg));
	}

	public static IEnumerable<T> takeUntil<T>(this IEnumerable<T> p1, Func<T, bool> p2)
	{
		return p1.TakeWhile((T arg) => !p2(arg));
	}

	public static bool isSubset<T>(this IEnumerable<T> p1, IEnumerable<T> p2)
	{
		return p2.All((T value) => p1.Contains(value));
	}

	public static bool SequenceEqual<T>(this IEnumerable<T> p1, IEnumerable<T> p2, Comparison<T> p3)
	{
		if (p3 == null)
		{
			throw new ArgumentNullException("comparison");
		}
		IEnumerator<T> enumerator = p1.GetEnumerator();
		IEnumerator<T> enumerator2 = p2.GetEnumerator();
		while (true)
		{
			bool flag = enumerator.MoveNext();
			bool flag2 = enumerator2.MoveNext();
			if (flag != flag2)
			{
				return false;
			}
			if (!flag)
			{
				break;
			}
			T current = enumerator.Current;
			T current2 = enumerator.Current;
			if (p3(current, current2) != 0)
			{
				return false;
			}
		}
		return true;
	}
}
