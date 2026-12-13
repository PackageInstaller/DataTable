using System.Collections.Generic;
using System.Linq;

namespace BlackJack.UtilityTools;

public static class DictionaryExtensions
{
	public static bool IsNullOrEmpty<TK, TV>(this Dictionary<TK, TV> _1)
	{
		if (_1 != null)
		{
			return !_1.Any();
		}
		return true;
	}

	public static bool DictionaryEquals<TK, TV>(this Dictionary<TK, TV> _1, Dictionary<TK, TV> _1)
	{
		if (_1.IsNullOrEmpty() && _1.IsNullOrEmpty())
		{
			return true;
		}
		if (_1.IsNullOrEmpty() || _1.IsNullOrEmpty())
		{
			return false;
		}
		if (_1.Count != _1.Count)
		{
			return false;
		}
		foreach (KeyValuePair<TK, TV> item in _1)
		{
			if (!_1.ContainsKey(item.Key))
			{
				return false;
			}
			if (!item.Value.Equals(_1.get_Item(item.Key)))
			{
				return false;
			}
		}
		return true;
	}
}
