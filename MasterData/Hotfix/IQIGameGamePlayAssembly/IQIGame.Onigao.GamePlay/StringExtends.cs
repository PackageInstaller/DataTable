using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class StringExtends
{
	private static Converter<string, int> str2Int = (string s) =>
	{
		if (int.TryParse(s, out var result))
		{
			return result;
		}
		LogGame.LogError("string 转 int 出错。原字符串：" + s);
		return 0;
	};

	private static Converter<string, float> str2Float = (string s) =>
	{
		if (float.TryParse(s, out var result))
		{
			return result;
		}
		LogGame.LogError("string 转 float 出错。原字符串：" + s);
		return 0f;
	};

	public static int[] ConvertToIntArray(this string s, char separator)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		return Array.ConvertAll(s.Split(separator), str2Int);
	}

	public static float[] ConvertToFloatArray(this string s, char separator)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		return Array.ConvertAll(s.Split(separator), str2Float);
	}
}
