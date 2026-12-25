namespace BlackJack.UtilityTools;

public class MathCaculate
{
	private const int MaxDiscount = 10;

	private const int MinDiscount = 1;

	public static long GetDownIntegerByPeriod(long p1, int p2)
	{
		if (p2 <= 0)
		{
			p2 = 1;
		}
		long num = p1 / p2;
		if (p1 < 0)
		{
			num--;
		}
		return num;
	}

	public static long GetUpInterByPeriod(long p1, int p2)
	{
		if (p2 <= 0)
		{
			p2 = 1;
		}
		long num = p1 / p2;
		if (p1 > 0)
		{
			num++;
		}
		return num;
	}

	public static long GetDownIntegerByDiscount(long p1, int p2)
	{
		if (p2 > 10 || p2 < 1)
		{
			p2 = 10;
		}
		return GetDownIntegerByPeriod(p1 * p2, 10);
	}

	public static long GetUpIntegerByDiscount(long p1, int p2)
	{
		if (p2 > 10 || p2 < 1)
		{
			p2 = 10;
		}
		return GetUpInterByPeriod(p1 * p2, 10);
	}
}
