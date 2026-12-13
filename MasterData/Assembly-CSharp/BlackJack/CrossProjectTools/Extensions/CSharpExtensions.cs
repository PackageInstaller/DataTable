using System;
using System.Collections.Generic;

namespace BlackJack.CrossProjectTools.Extensions;

public static class CSharpExtensions
{
	public static bool Contains(this string _1, string _1, StringComparison _1)
	{
		return _1.IndexOf(_1, _1) >= 0;
	}

	public static void SplitString(this string _1, string _1, List<string> _1)
	{
		int num = _1.IndexOf(_1);
		int num2 = 0;
		while (num != -1)
		{
			string item = _1.Substring(num2, num - num2);
			_1.Add(item);
			num2 = num + _1.Length;
			num = _1.IndexOf(_1, num2);
		}
		string item2 = _1.Substring(num2);
		_1.Add(item2);
	}
}
