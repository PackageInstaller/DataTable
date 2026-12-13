using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BlackJack.UtilityTools;

public static class IEnumerableExtensions
{
	public static string ToString<T>(this IEnumerable<T> _1, char _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (T item in _1)
		{
			if (item != null)
			{
				stringBuilder.Append(item.ToString());
				stringBuilder.Append(_1);
			}
		}
		if (stringBuilder.Length <= 1)
		{
			return "";
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 1);
	}

	public static bool Equal<T>(this IEnumerable<T> _1, IEnumerable<T> _1, bool _1)
	{
		if (_1 == null || _1.Count() != _1.Count())
		{
			return false;
		}
		if (_1)
		{
			for (int i = 0; i < _1.Count(); i++)
			{
				if (!_1.ElementAt(i).Equals(_1.ElementAt(i)))
				{
					return false;
				}
			}
		}
		else
		{
			if (_1.Distinct().Count() != _1.Distinct().Count())
			{
				return false;
			}
			foreach (T item in _1)
			{
				if (!_1.Contains(item))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool ContainsNoLinq<T>(this IEnumerable<T> _1, T _1)
	{
		foreach (T item in _1)
		{
			if (item.Equals(_1))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasIntersection<T>(this IEnumerable<T> _1, IEnumerable<T> _1)
	{
		foreach (T item in _1)
		{
			if (_1.Contains(item))
			{
				return true;
			}
		}
		return false;
	}
}
