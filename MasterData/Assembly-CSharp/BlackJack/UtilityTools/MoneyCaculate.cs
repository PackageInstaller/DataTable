namespace BlackJack.UtilityTools;

public class MoneyCaculate
{
	private const int YuanPerFen = 100;

	public static double FenToYuan(int _1)
	{
		return (double)_1 * 1.0 / 100.0;
	}

	public static double FenToYuan(long _1)
	{
		return (double)_1 * 1.0 / 100.0;
	}

	public static int YuanToFen(double _1)
	{
		return (int)(_1 * 100.0);
	}
}
