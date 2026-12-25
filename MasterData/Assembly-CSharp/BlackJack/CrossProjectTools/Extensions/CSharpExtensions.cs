using System;
using System.Collections.Generic;

namespace BlackJack.CrossProjectTools.Extensions;

public static class CSharpExtensions
{
	public static bool Contains(this string p1, string p2, StringComparison p3)
	{
		return p1.IndexOf(p2, p3) >= 0;
	}

	public static void SplitString(this string p1, string p2, List<string> p3)
	{
		int num = p1.IndexOf(p2);
		int num2 = 0;
		while (num != -1)
		{
			string item = p1.Substring(num2, num - num2);
			p3.Add(item);
			num2 = num + p2.Length;
			num = p1.IndexOf(p2, num2);
		}
		string item2 = p1.Substring(num2);
		p3.Add(item2);
	}
}
