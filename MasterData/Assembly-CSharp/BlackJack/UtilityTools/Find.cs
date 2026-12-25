using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public class Find
{
	public static T MinInt<T>(List<T> p1, Converter<T, int> p2)
	{
		return TheMost(p1, p2, (int num, int num2) => (num < num2) ? 1 : 0);
	}

	public static T MaxInt<T>(List<T> p1, Converter<T, int> p2)
	{
		return TheMost(p1, p2, (int num, int num2) => (num > num2) ? 1 : 0);
	}

	public static T MinFloat<T>(List<T> p1, Converter<T, float> p2)
	{
		return TheMost(p1, p2, (float num, float num2) => (num < num2) ? 1 : 0);
	}

	public static T MaxFloat<T>(List<T> p1, Converter<T, float> p2)
	{
		return TheMost(p1, p2, (float num, float num2) => (num > num2) ? 1 : 0);
	}

	public static T TheMost<T, F>(List<T> p1, Converter<T, F> p2, Comparison<F> p3)
	{
		T result = default;
		if (p1 == null || p1.Count == 0)
		{
			return result;
		}
		result = p1.get_Item(0);
		F y = p2(p1.get_Item(0));
		for (int i = 1; i < p1.Count; i++)
		{
			F val = p2(p1.get_Item(i));
			if (p3(val, y) > 0)
			{
				y = val;
				result = p1.get_Item(i);
			}
		}
		return result;
	}
}
