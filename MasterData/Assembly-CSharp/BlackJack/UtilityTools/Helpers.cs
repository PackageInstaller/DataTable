using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class Helpers
{
	public static void Swap<T>(this IList<T> _1, int _1, int _1)
	{
		if (_1.Count >= 2 && _1 != _1)
		{
			T value = _1.get_Item(_1);
			_1.set_Item(_1, _1.get_Item(_1));
			_1.set_Item(_1, value);
		}
	}

	public static void Swap<T>(this ArrayList<T> _1, int _1, int _1)
	{
		if (_1.Count >= 2 && _1 != _1)
		{
			T val = _1[_1];
			_1[_1] = _1[_1];
			_1[_1] = val;
		}
	}

	public static string PadCenter(this string _1, int _1, char _1 = ' ')
	{
		if (string.IsNullOrEmpty(_1))
		{
			return _1;
		}
		int length = _1.Length;
		int num = _1 - length;
		if (num < 0)
		{
			throw new ArgumentException("New width must be greater than string length.", "newWidth");
		}
		int count = num / 2 + num % 2;
		int count2 = num / 2;
		return new string(_1, count) + _1 + new string(_1, count2);
	}

	public static void Populate<T>(this T[,] _1, int _1, int _1, T _1 = default(T))
	{
		for (int i = 0; i < _1; i++)
		{
			for (int j = 0; j < _1; j++)
			{
				_1[i, j] = _1;
			}
		}
	}
}
