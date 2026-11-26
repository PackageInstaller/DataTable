using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;

namespace Azur.Gameplay.Timeline;

public static class TimelineWeaponSwapMap
{
	private const string s_WeaponPathPrefix = "Assets/Arts/Character/Weapon/Battle/";

	private static Dictionary<string, Dictionary<int, string>> s_DefaultToOverride;

	public static string TryResolveOverride(string defaultWeaponPrefabPath, int skinId = 0)
	{
		if (s_DefaultToOverride == null)
		{
			InitWeaponDict();
		}
		if (string.IsNullOrEmpty(defaultWeaponPrefabPath) || skinId == 0)
		{
			return null;
		}
		if (!s_DefaultToOverride.TryGetValue(defaultWeaponPrefabPath.Replace("\\", "/"), out var value) || value == null || !value.TryGetValue(skinId, out var value2) || string.IsNullOrEmpty(value2))
		{
			return null;
		}
		return value2;
	}

	private static void InitWeaponDict()
	{
		s_DefaultToOverride = new Dictionary<string, Dictionary<int, string>>();
		string key = "";
		bool flag = true;
		bool flag2 = LuaShitManager.L_PlayerStore.DoFunc<int>("getSex") == 1;
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (KeyValuePair<int, TDClothingItem> item in TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance())
		{
			TDClothingItem value = item.Value;
			if (value.typeId == 5)
			{
				string text = (flag2 ? value.timelineWeaponM : value.timelineWeaponF);
				text = "Assets/Arts/Character/Weapon/Battle/" + text;
				if (flag)
				{
					key = text;
					flag = false;
				}
				dictionary.Add(item.Key, text);
			}
		}
		s_DefaultToOverride.set_Item(key, dictionary);
	}
}
