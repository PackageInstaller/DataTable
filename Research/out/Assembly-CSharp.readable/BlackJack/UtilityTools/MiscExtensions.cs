using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class MiscExtensions
{
	public static T Clamp<T>(this T p1, T p2, T p3, IComparer<T> p4 = null)
	{
		p4 = p4 ?? Comparer<T>.Default;
		if (p4.Compare(p1, p2) < 0)
		{
			return p2;
		}
		if (p4.Compare(p1, p3) > 0)
		{
			return p3;
		}
		return p1;
	}

	public static int NearestPow2(int p1)
	{
		p1--;
		p1 |= p1 >> 1;
		p1 |= p1 >> 2;
		p1 |= p1 >> 4;
		p1 |= p1 >> 8;
		p1 |= p1 >> 16;
		return ++p1;
	}

	public static int Pow(int p1, int p2)
	{
		if (p2 == 0)
		{
			return 1;
		}
		if (p2 % 2 == 0)
		{
			int num = Pow(p1, p2 / 2);
			return num * num;
		}
		return p1 * Pow(p1, p2 - 1);
	}
}
