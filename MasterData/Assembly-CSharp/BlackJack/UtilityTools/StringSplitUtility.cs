using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class StringSplitUtility
{
	public static List<int> SplitInt(string p1, char p2)
	{
		List<int> list = new List<int>();
		string[] array = p1.Split(p2);
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(result);
				continue;
			}
			throw new InvalidCastException($"SplitInt Failed, string={p1} separator={p2}");
		}
		return list;
	}
}
