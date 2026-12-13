namespace BlackJack.UtilityTools;

public class MathCaculate
{
	private const int MaxDiscount = 10;

	private const int MinDiscount = 1;

	public static long GetDownIntegerByPeriod(long _1, int _1)
	{
		if (_1 <= 0)
		{
			_1 = 1;
		}
		long num = _1 / _1;
		if (_1 < 0)
		{
			num--;
		}
		return num;
	}

	public static long GetUpInterByPeriod(long _1, int _1)
	{
		if (_1 <= 0)
		{
			_1 = 1;
		}
		long num = _1 / _1;
		if (_1 > 0)
		{
			num++;
		}
		return num;
	}

	public static long GetDownIntegerByDiscount(long _1, int _1)
	{
		if (_1 > 10 || _1 < 1)
		{
			_1 = 10;
		}
		return GetDownIntegerByPeriod(_1 * _1, 10);
	}

	public static long GetUpIntegerByDiscount(long _1, int _1)
	{
		if (_1 > 10 || _1 < 1)
		{
			_1 = 10;
		}
		return GetUpInterByPeriod(_1 * _1, 10);
	}
}
