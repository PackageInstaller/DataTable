using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class Helpers
{
	public static void Swap<T>(this IList<T> p1, int p2, int p3)
	{
		if (p1.Count >= 2 && p2 != p3)
		{
			T value = p1.get_Item(p2);
			p1.set_Item(p2, p1.get_Item(p3));
			p1.set_Item(p3, value);
		}
	}

	public static void Swap<T>(this ArrayList<T> p1, int p2, int p3)
	{
		if (p1.Count >= 2 && p2 != p3)
		{
			T p4 = p1[p2];
			p1[p2] = p1[p3];
			p1[p3] = p4;
		}
	}

	public static string PadCenter(this string p1, int p2, char p3 = ' ')
	{
		if (string.IsNullOrEmpty(p1))
		{
			return p1;
		}
		int length = p1.Length;
		int num = p2 - length;
		if (num < 0)
		{
			throw new ArgumentException("New width must be greater than string length.", "newWidth");
		}
		int count = num / 2 + num % 2;
		int count2 = num / 2;
		return new string(p3, count) + p1 + new string(p3, count2);
	}

	public static void Populate<T>(this T[,] p1, int p2, int p3, T p4 = default(T))
	{
		for (int i = 0; i < p2; i++)
		{
			for (int j = 0; j < p3; j++)
			{
				p1[i, j] = p4;
			}
		}
	}
}
