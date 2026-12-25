using System;
using System.Text;

namespace BlackJack.CrossProjectTools.Extensions;

internal static class RegexHelper
{
	public static string GetEnumRegexStr<T>(string p1, bool p2)
	{
		T[] array = (T[])Enum.GetValues(typeof(T));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("(?<{0}>", p1);
		T[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			T val = array2[i];
			if (!(val.ToString() == "None") || p2)
			{
				stringBuilder.AppendFormat("{0}|", val);
			}
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string GetEnumRegexStrWithPrefix<T>(string p1, bool p2, string p3 = "")
	{
		T[] array = (T[])Enum.GetValues(typeof(T));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("(?<{0}>", p1);
		T[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			T val = array2[i];
			if (!(val.ToString() == "None"))
			{
				stringBuilder.AppendFormat("{0}{1}|", p3, val);
			}
		}
		if (!p2)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string GetRegexStr(string p1, string p2)
	{
		return $"(?<{p2}>{p1})";
	}

	public static string GetOptionalRegexStr(string p1, string p2)
	{
		return $"(?<{p2}>{p1}|)";
	}

	public static string GetEnumRegexStr<T>(string p1)
	{
		T[] array = (T[])Enum.GetValues(typeof(T));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("(?<{0}>", p1);
		T[] array2 = array;
		foreach (T val in array2)
		{
			stringBuilder.AppendFormat("{0}|", val);
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
