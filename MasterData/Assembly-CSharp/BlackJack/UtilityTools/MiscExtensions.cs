using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class MiscExtensions
{
	public static T Clamp<T>(this T _1, T _1, T _1, IComparer<T> _1 = null)
	{
		_1 = _1 ?? Comparer<T>.Default;
		if (_1.Compare(_1, _1) < 0)
		{
			return _1;
		}
		if (_1.Compare(_1, _1) > 0)
		{
			return _1;
		}
		return _1;
	}

	public static int NearestPow2(int _1)
	{
		_1--;
		_1 |= _1 >> 1;
		_1 |= _1 >> 2;
		_1 |= _1 >> 4;
		_1 |= _1 >> 8;
		_1 |= _1 >> 16;
		return ++_1;
	}

	public static int Pow(int _1, int _1)
	{
		if (_1 == 0)
		{
			return 1;
		}
		if (_1 % 2 == 0)
		{
			int num = Pow(_1, _1 / 2);
			return num * num;
		}
		return _1 * Pow(_1, _1 - 1);
	}
}
