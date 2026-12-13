using System;
using System.Text;

namespace BlackJack.CrossProjectTools.Extensions;

internal static class RegexHelper
{
	public static string GetEnumRegexStr<T>(string _1, bool _1)
	{
		T[] array = (T[])Enum.GetValues(typeof(T));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("(?<{0}>", _1);
		T[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			T val = array2[i];
			if (!(val.ToString() == "None") || _1)
			{
				stringBuilder.AppendFormat("{0}|", val);
			}
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string GetEnumRegexStrWithPrefix<T>(string _1, bool _1, string _1 = "")
	{
		T[] array = (T[])Enum.GetValues(typeof(T));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("(?<{0}>", _1);
		T[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			T val = array2[i];
			if (!(val.ToString() == "None"))
			{
				stringBuilder.AppendFormat("{0}{1}|", _1, val);
			}
		}
		if (!_1)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string GetRegexStr(string _1, string _1)
	{
		return $"(?<{_1}>{_1})";
	}

	public static string GetOptionalRegexStr(string _1, string _1)
	{
		return $"(?<{_1}>{_1}|)";
	}

	public static string GetEnumRegexStr<T>(string _1)
	{
		T[] array = (T[])Enum.GetValues(typeof(T));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("(?<{0}>", _1);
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
