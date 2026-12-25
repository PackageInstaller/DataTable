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

	public static string Format<A>(string p1, A p2) where A : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(p1, p2, 0, 0, 0).ToString();
	}

	public static string Format<A, B>(string p1, A p2, B p3) where A : IConvertible where B : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(p1, p2, p3, 0, 0).ToString();
	}

	public static string Format<A, B, C>(string p1, A p2, B p3, C p4) where A : IConvertible where B : IConvertible where C : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(p1, p2, p3, p4, 0).ToString();
	}

	public static string Format<A, B, C, D>(string p1, A p2, B p3, C p4, D p5) where A : IConvertible where B : IConvertible where C : IConvertible where D : IConvertible
	{
		s_StringBuilder.Empty();
		return s_StringBuilder.ConcatFormat(p1, p2, p3, p4, p5).ToString();
	}
}
