using System;
using System.Collections.Generic;
using LitJson;

internal static class DOPMGNOJOGA
{
	public static bool? BMBIIGANGMM(this JsonData BPNAMLNEDMJ, string JJHIEGJDPCP)
	{
		if (!BPNAMLNEDMJ.Keys.Contains(JJHIEGJDPCP))
		{
			return null;
		}
		JsonData jsonData = BPNAMLNEDMJ.get_Item(JJHIEGJDPCP);
		if (jsonData == null)
		{
			return null;
		}
		try
		{
			return Convert.ToBoolean(jsonData);
		}
		catch
		{
			return null;
		}
	}

	public static List<string> DDJKEGGDDMJ(this JsonData BPNAMLNEDMJ, string JJHIEGJDPCP)
	{
		if (!BPNAMLNEDMJ.Keys.Contains(JJHIEGJDPCP))
		{
			return null;
		}
		JsonData jsonData = BPNAMLNEDMJ.get_Item(JJHIEGJDPCP);
		if (jsonData == null || !jsonData.IsArray)
		{
			return null;
		}
		List<string> list = new List<string>(jsonData.Count);
		for (int i = 0; i < jsonData.Count; i++)
		{
			list.Add(jsonData.get_Item(i)?.ToString() ?? string.Empty);
		}
		return list;
	}

	public static string LIMGPFKIGOG(this JsonData BPNAMLNEDMJ, string JJHIEGJDPCP)
	{
		if (!BPNAMLNEDMJ.Keys.Contains(JJHIEGJDPCP))
		{
			return null;
		}
		string text = BPNAMLNEDMJ.get_Item(JJHIEGJDPCP)?.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	public static long BEMNPIJJLHN(this JsonData BPNAMLNEDMJ, string JJHIEGJDPCP)
	{
		if (!BPNAMLNEDMJ.Keys.Contains(JJHIEGJDPCP))
		{
			return 0L;
		}
		JsonData jsonData = BPNAMLNEDMJ.get_Item(JJHIEGJDPCP);
		if (jsonData == null)
		{
			return 0L;
		}
		if (jsonData.IsLong)
		{
			return (long)jsonData;
		}
		if (jsonData.IsInt)
		{
			return (int)jsonData;
		}
		if (jsonData.IsDouble)
		{
			return (long)(double)jsonData;
		}
		if (long.TryParse(jsonData.ToString(), out var result))
		{
			return result;
		}
		return 0L;
	}

	public static string GKOKDJMCOKM(this JsonData BPNAMLNEDMJ, string JJHIEGJDPCP)
	{
		if (!BPNAMLNEDMJ.Keys.Contains(JJHIEGJDPCP))
		{
			return string.Empty;
		}
		return BPNAMLNEDMJ.get_Item(JJHIEGJDPCP)?.ToString() ?? string.Empty;
	}
}
