using System;
using System.Collections.Generic;
using UnityEngine;

internal static class GOICCGMDDHH
{
	private static readonly Dictionary<string, string> PDGAMLIDAMN = new Dictionary<string, string>();

	private static readonly Dictionary<string, string> MCFGOEPHAOP = new Dictionary<string, string>();

	public static string AEBOCFBHMHH(string PNGCMDKCJHK)
	{
		if (string.IsNullOrEmpty(PNGCMDKCJHK))
		{
			return string.Empty;
		}
		if (MCFGOEPHAOP.TryGetValue(PNGCMDKCJHK, out var value))
		{
			return value;
		}
		int num = Mathf.Max(PNGCMDKCJHK.LastIndexOf('/'), PNGCMDKCJHK.LastIndexOf('\\'));
		int num2 = PNGCMDKCJHK.LastIndexOf('.');
		int num3 = num + 1;
		int num4 = ((num2 > num3) ? (num2 - num3) : (PNGCMDKCJHK.Length - num3));
		string text = ((num4 > 0) ? PNGCMDKCJHK.Substring(num3, num4) : string.Empty);
		MCFGOEPHAOP.set_Item(PNGCMDKCJHK, text);
		return text;
	}

	private static string MIGKMIMIDHD(string PNGCMDKCJHK)
	{
		if (!PNGCMDKCJHK.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			if (!PNGCMDKCJHK.EndsWith("_W", StringComparison.OrdinalIgnoreCase))
			{
				return PNGCMDKCJHK + "_W";
			}
			return PNGCMDKCJHK;
		}
		string text = PNGCMDKCJHK.Substring(0, PNGCMDKCJHK.Length - ".png".Length);
		if (!text.EndsWith("_W", StringComparison.OrdinalIgnoreCase))
		{
			return text + "_W.png";
		}
		return PNGCMDKCJHK;
	}

	public static string NOCFNKLGEPM(string PNGCMDKCJHK)
	{
		if (string.IsNullOrEmpty(PNGCMDKCJHK))
		{
			return string.Empty;
		}
		if (PDGAMLIDAMN.TryGetValue(PNGCMDKCJHK, out var value))
		{
			return value;
		}
		string text = MIGKMIMIDHD(PNGCMDKCJHK);
		PDGAMLIDAMN.set_Item(PNGCMDKCJHK, text);
		return text;
	}
}
