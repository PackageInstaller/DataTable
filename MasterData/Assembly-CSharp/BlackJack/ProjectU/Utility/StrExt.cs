using System;
using System.Text;

namespace BlackJack.ProjectU.Utility;

public static class StrExt
{
	private static StringBuilder s_StringBuilder = new StringBuilder(128, 512);

	public static StringBuilder GetStringBuilder()
	{
		s_StringBuilder.Empty();
		return s_StringBuilder;
	}

	public static string Format<A>(string _1, A _1) where A : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(_1, _1, 0, 0, 0).ToString();
	}

	public static string Format<A, B>(string _1, A _1, B _1) where A : IConvertible where B : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(_1, _1, _1, 0, 0).ToString();
	}

	public static string Format<A, B, C>(string _1, A _1, B _1, C _1) where A : IConvertible where B : IConvertible where C : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(_1, _1, _1, _1, 0).ToString();
	}

	public static string Format<A, B, C, D>(string _1, A _1, B _1, C _1, D _1) where A : IConvertible where B : IConvertible where C : IConvertible where D : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(_1, _1, _1, _1, _1).ToString();
	}
}
