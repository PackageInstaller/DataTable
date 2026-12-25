namespace BlackJack.UtilityTools;

public class MoneyCaculate
{
	private const int YuanPerFen = 100;

	public static double FenToYuan(int p1)
	{
		return (double)p1 * 1.0 / 100.0;
	}

	public static double FenToYuan(long p1)
	{
		return (double)p1 * 1.0 / 100.0;
	}

	public static int YuanToFen(double p1)
	{
		return (int)(p1 * 100.0);
	}
}
