using System.Collections.Generic;
using System.Globalization;
using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

public static class NaniCharacterColor
{
	private static Dictionary<string, string> _dictNameColor = new Dictionary<string, string>
	{
		{ "CS_CharName_1", "ab193d" },
		{ "CS_CharName_2", "738dff" },
		{ "CS_CharName_3", "6f74c4" },
		{ "CS_CharName_4", "758b73" },
		{ "CS_CharName_5", "f3ae39" },
		{ "CS_CharName_6", "5edfcf" },
		{ "CS_CharName_7", "74f2f7" },
		{ "CS_CharName_8", "a76c4b" },
		{ "CS_CharName_9", "ff446e" },
		{ "CS_CharName_10", "c188e2" },
		{ "CS_CharName_11", "672426" },
		{ "CS_CharName_12", "1c87f4" },
		{ "CS_CharName_13", "61b7ed" },
		{ "CS_CharName_14", "e64242" },
		{ "CS_CharName_15", "9de808" },
		{ "CS_CharName_16", "ff8e2b" },
		{ "CS_CharName_17", "fe6ca8" },
		{ "CS_CharName_18", "ffd032" },
		{ "CS_CharName_19", "38ae9e" },
		{ "CS_CharName_20", "d73c59" },
		{ "player", "ff8560" }
	};

	public static Color GetColor(string in_name)
	{
		if (!in_name.IsNullOrEmpty())
		{
			string text = ((in_name == GLMisc.GetPlayerName()) ? "player" : in_name);
			foreach (KeyValuePair<string, string> item in _dictNameColor)
			{
				if (Localization.Get(item.Key) == text)
				{
					return String2Color(item.Value).Gamma();
				}
			}
		}
		return Color.gray.Gamma();
	}

	public static Color GetPlayerColor(string in_name)
	{
		if (!in_name.IsNullOrEmpty() && in_name == GLMisc.GetPlayerName())
		{
			return String2Color(_dictNameColor.get_Item("player")).Gamma();
		}
		return Color.white;
	}

	public static Color String2Color(string in_colorString)
	{
		if (!in_colorString.IsNullOrEmpty() || in_colorString.Length != 6)
		{
			float num = (int)byte.Parse(in_colorString.Substring(0, 2), NumberStyles.HexNumber);
			float num2 = (int)byte.Parse(in_colorString.Substring(2, 2), NumberStyles.HexNumber);
			return new Color(b: (float)(int)byte.Parse(in_colorString.Substring(4, 2), NumberStyles.HexNumber) / 255f, r: num / 255f, g: num2 / 255f, a: 1f);
		}
		return Color.white;
	}

	public static string Color2String(Color in_color)
	{
		return ((int)(in_color.r * 255f)).ToString("X2").ToLower() + ((int)(in_color.g * 255f)).ToString("X2").ToLower() + ((int)(in_color.b * 255f)).ToString("X2").ToLower();
	}
}
