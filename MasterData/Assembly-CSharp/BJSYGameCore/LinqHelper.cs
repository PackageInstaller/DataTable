using System;
using System.Collections.Generic;
using System.Linq;

namespace BJSYGameCore;

public static class LinqHelper
{
	public static IEnumerable<T> skipUntil<T>(this IEnumerable<T> _1, Func<T, bool> _1)
	{
		return _1.SkipWhile((T arg) => !_1(arg));
	}

	public static IEnumerable<T> takeUntil<T>(this IEnumerable<T> _1, Func<T, bool> _1)
	{
		return _1.TakeWhile((T arg) => !_1(arg));
	}

	public static bool isSubset<T>(this IEnumerable<T> _1, IEnumerable<T> _1)
	{
		return _1.All((T value) => _1.Contains(value));
	}

	public static bool SequenceEqual<T>(this IEnumerable<T> _1, IEnumerable<T> _1, Comparison<T> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("comparison");
		}
		IEnumerator<T> enumerator = _1.GetEnumerator();
		IEnumerator<T> enumerator2 = _1.GetEnumerator();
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
			if (_1(current, current2) != 0)
			{
				return false;
			}
		}
		return true;
	}
}
