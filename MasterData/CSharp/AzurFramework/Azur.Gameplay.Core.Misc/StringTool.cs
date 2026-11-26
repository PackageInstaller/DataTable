using System;
using Cysharp.Text;

namespace Azur.Gameplay.Core.Misc;

public static class StringTool
{
	public static string Format<T1>(string format, T1 arg)
	{
		return ZString.Format(format, arg);
	}

	public static string Format<T1, T2>(string format, T1 arg1, T2 arg2)
	{
		return ZString.Format(format, arg1, arg2);
	}

	public static string Format<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
	{
		return ZString.Format(format, arg1, arg2, arg3);
	}

	public static string Format<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		return ZString.Format(format, arg1, arg2, arg3, arg4);
	}

	public static string Format<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		return ZString.Format(format, arg1, arg2, arg3, arg4, arg5);
	}

	public static string Format<T1, T2, T3, T4, T5, T6>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
	{
		return ZString.Format(format, arg1, arg2, arg3, arg4, arg5, arg6);
	}

	public static string Format<T1, T2, T3, T4, T5, T6, T7>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
	{
		return ZString.Format(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
	}

	public static string Format<T1, T2, T3, T4, T5, T6, T7, T8>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
	{
		return ZString.Format(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
	}

	public static string Concat<T1, T2>(T1 arg1, T2 arg2)
	{
		return Format("{0}{1}", arg1, arg2);
	}

	public static string Concat<T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3)
	{
		return Format("{0}{1}{2}", arg1, arg2, arg3);
	}

	public static string Concat<T1, T2, T3, T4>(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		return Format("{0}{1}{2}{3}", arg1, arg2, arg3, arg4);
	}

	public static string Concat<T1, T2, T3, T4, T5>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		return Format("{0}{1}{2}{3}{4}", arg1, arg2, arg3, arg4, arg5);
	}

	public static string Concat<T1, T2, T3, T4, T5, T6>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
	{
		return Format("{0}{1}{2}{3}{4}{5}", arg1, arg2, arg3, arg4, arg5, arg6);
	}

	public static string Concat<T1, T2, T3, T4, T5, T6, T7>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
	{
		return Format("{0}{1}{2}{3}{4}{5}{6}", arg1, arg2, arg3, arg4, arg5, arg6, arg7);
	}

	public static string Concat<T1, T2, T3, T4, T5, T6, T7, T8>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
	{
		return Format("{0}{1}{2}{3}{4}{5}{6}{7}", arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
	}

	public static bool MEquals(this string str1, string str2, bool ignoreCase = false)
	{
		if (str1 == null || str2 == null)
		{
			return false;
		}
		if (!ignoreCase)
		{
			return str1.Equals(str2, StringComparison.Ordinal);
		}
		return str1.Equals(str2, StringComparison.OrdinalIgnoreCase);
	}

	public static bool MStartsWith(this string str1, string str2, bool ignoreCase = false)
	{
		if (str1 == null || str2 == null)
		{
			return false;
		}
		if (!ignoreCase)
		{
			return str1.StartsWith(str2, StringComparison.Ordinal);
		}
		return str1.StartsWith(str2, StringComparison.OrdinalIgnoreCase);
	}

	public static bool MEndsWith(this string str1, string str2, bool ignoreCase = false)
	{
		if (str1 == null || str2 == null)
		{
			return false;
		}
		if (!ignoreCase)
		{
			return str1.EndsWith(str2, StringComparison.Ordinal);
		}
		return str1.EndsWith(str2, StringComparison.OrdinalIgnoreCase);
	}

	public static int MIndexOf(this string str, string value, bool ignoreCase = false)
	{
		if (str == null || string.IsNullOrEmpty(value))
		{
			return -1;
		}
		if (!ignoreCase)
		{
			return str.IndexOf(value, StringComparison.Ordinal);
		}
		return str.IndexOf(value, StringComparison.OrdinalIgnoreCase);
	}

	public static int MLastIndexOf(this string str, string value, bool ignoreCase = false)
	{
		if (str == null || string.IsNullOrEmpty(value))
		{
			return -1;
		}
		if (!ignoreCase)
		{
			return str.LastIndexOf(value, StringComparison.Ordinal);
		}
		return str.LastIndexOf(value, StringComparison.OrdinalIgnoreCase);
	}
}
