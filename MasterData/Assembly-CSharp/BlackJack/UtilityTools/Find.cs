using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public class Find
{
	public static T MinInt<T>(List<T> _1, Converter<T, int> _1)
	{
		return TheMost(_1, _1, (int num, int num2) => (num < num2) ? 1 : 0);
	}

	public static T MaxInt<T>(List<T> _1, Converter<T, int> _1)
	{
		return TheMost(_1, _1, (int num, int num2) => (num > num2) ? 1 : 0);
	}

	public static T MinFloat<T>(List<T> _1, Converter<T, float> _1)
	{
		return TheMost(_1, _1, (float num, float num2) => (num < num2) ? 1 : 0);
	}

	public static T MaxFloat<T>(List<T> _1, Converter<T, float> _1)
	{
		return TheMost(_1, _1, (float num, float num2) => (num > num2) ? 1 : 0);
	}

	public static T TheMost<T, F>(List<T> _1, Converter<T, F> _1, Comparison<F> _1)
	{
		T result = default;
		if (_1 == null || _1.Count == 0)
		{
			return result;
		}
		result = _1.get_Item(0);
		F y = _1(_1.get_Item(0));
		for (int i = 1; i < _1.Count; i++)
		{
			F val = _1(_1.get_Item(i));
			if (_1(val, y) > 0)
			{
				y = val;
				result = _1.get_Item(i);
			}
		}
		return result;
	}
}
