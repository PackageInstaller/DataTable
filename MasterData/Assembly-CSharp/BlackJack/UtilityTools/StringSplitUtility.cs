using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class StringSplitUtility
{
	public static List<int> SplitInt(string _1, char _1)
	{
		List<int> list = new List<int>();
		string[] array = _1.Split(_1);
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(result);
				continue;
			}
			throw new InvalidCastException($"SplitInt Failed, string={_1} separator={_1}");
		}
		return list;
	}
}
