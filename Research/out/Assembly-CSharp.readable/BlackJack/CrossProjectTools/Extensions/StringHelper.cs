using System;

namespace BlackJack.CrossProjectTools.Extensions;

public static class StringHelper
{
	public unsafe static int EditDistance(string p1, string p2)
	{
		int length = p1.Length;
		int length2 = p2.Length;
		if (length == 0)
		{
			return length2;
		}
		if (length2 == 0)
		{
			return length;
		}
		int num = length + 1;
		int num2 = length2 + 1;
		int* ptr = stackalloc int[num * num2];
		for (int i = 0; i <= length; i++)
		{
			ptr[num2 * i] = i;
		}
		for (int j = 0; j <= length2; j++)
		{
			ptr[j] = j;
		}
		for (int k = 1; k <= length2; k++)
		{
			for (int l = 1; l <= length; l++)
			{
				if (p1.get_Chars(l - 1) == p2.get_Chars(k - 1))
				{
					ptr[num2 * l + k] = ptr[num2 * (l - 1) + k - 1];
				}
				else
				{
					ptr[num2 * l + k] = Math.Min(Math.Min(ptr[num2 * (l - 1) + k] + 1, ptr[num2 * l + k - 1] + 1), ptr[num2 * (l - 1) + k - 1] + 1);
				}
			}
		}
		return ptr[num2 * length + length2];
	}
}
