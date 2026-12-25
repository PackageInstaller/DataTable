using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BlackJack.UtilityTools;

public static class IEnumerableExtensions
{
	public static string ToString<T>(this IEnumerable<T> p1, char p2)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (T item in p1)
		{
			if (item != null)
			{
				stringBuilder.Append(item.ToString());
				stringBuilder.Append(p2);
			}
		}
		if (stringBuilder.Length <= 1)
		{
			return "";
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 1);
	}

	public static bool Equal<T>(this IEnumerable<T> p1, IEnumerable<T> p2, bool p3)
	{
		if (p2 == null || p1.Count() != p2.Count())
		{
			return false;
		}
		if (p3)
		{
			for (int i = 0; i < p1.Count(); i++)
			{
				if (!p1.ElementAt(i).Equals(p2.ElementAt(i)))
				{
					return false;
				}
			}
		}
		else
		{
			if (p1.Distinct().Count() != p2.Distinct().Count())
			{
				return false;
			}
			foreach (T item in p1)
			{
				if (!p2.Contains(item))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool ContainsNoLinq<T>(this IEnumerable<T> p1, T p2)
	{
		foreach (T item in p1)
		{
			if (item.Equals(p2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasIntersection<T>(this IEnumerable<T> p1, IEnumerable<T> p2)
	{
		foreach (T item in p1)
		{
			if (p2.Contains(item))
			{
				return true;
			}
		}
		return false;
	}
}
