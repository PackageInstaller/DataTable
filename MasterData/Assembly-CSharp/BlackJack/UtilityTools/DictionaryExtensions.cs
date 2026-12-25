using System.Collections.Generic;
using System.Linq;

namespace BlackJack.UtilityTools;

public static class DictionaryExtensions
{
	public static bool IsNullOrEmpty<TK, TV>(this Dictionary<TK, TV> p1)
	{
		if (p1 != null)
		{
			return !p1.Any();
		}
		return true;
	}

	public static bool DictionaryEquals<TK, TV>(this Dictionary<TK, TV> p1, Dictionary<TK, TV> p2)
	{
		if (p1.IsNullOrEmpty() && p2.IsNullOrEmpty())
		{
			return true;
		}
		if (p1.IsNullOrEmpty() || p2.IsNullOrEmpty())
		{
			return false;
		}
		if (p1.Count != p2.Count)
		{
			return false;
		}
		foreach (KeyValuePair<TK, TV> item in p1)
		{
			if (!p2.ContainsKey(item.Key))
			{
				return false;
			}
			if (!item.Value.Equals(p2.get_Item(item.Key)))
			{
				return false;
			}
		}
		return true;
	}
}
