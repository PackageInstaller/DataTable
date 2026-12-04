using UnityEngine;

namespace LogicTimeLineTools;

public static class PlayerPrefsTool
{
	public static void SetIntKeyBool(this string key, bool isOn)
	{
		PlayerPrefs.SetInt(key, isOn ? 1 : 0);
	}

	public static void SetIntKeyNum(this string key, int num)
	{
		PlayerPrefs.SetInt(key, num);
	}

	public static int GetIntKeyNum(this string key)
	{
		return PlayerPrefs.GetInt(key, 0);
	}

	public static string GetKeyStr(this string key)
	{
		return PlayerPrefs.GetString(key, "");
	}
}
