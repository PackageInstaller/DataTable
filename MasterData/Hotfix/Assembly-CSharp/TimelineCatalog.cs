using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

[Serializable]
public class TimelineCatalog
{
	public const string AssetPath = "Assets/ConfigPrefab/CharacterTest/TimelineCatalog.json";

	public int version = 1;

	public string generatedAt;

	public List<TimelineCatalogEntry> entries = new List<TimelineCatalogEntry>();

	private static TimelineCatalog s_Cached;

	private static bool s_LoadFailed;

	public static TimelineCatalog HCNACLAIJAB(bool LJAEDIOCCLB = false)
	{
		if (s_Cached != null && !LJAEDIOCCLB)
		{
			return s_Cached;
		}
		if (s_LoadFailed && !LJAEDIOCCLB)
		{
			return null;
		}
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>("Assets/ConfigPrefab/CharacterTest/TimelineCatalog.json");
		if (textAsset == null)
		{
			s_LoadFailed = true;
			LoggerHelper.Error("[TimelineCatalog] 读不到目录表 Assets/ConfigPrefab/CharacterTest/TimelineCatalog.json，先在编辑器里跑 CharacterTest/角色Timeline目录生成 JSON");
			return null;
		}
		s_LoadFailed = false;
		s_Cached = JsonUtility.FromJson<TimelineCatalog>(textAsset.text);
		return s_Cached;
	}

	public List<string> KMIKDJKANAO(string GMACHKFPFDG, string EEOJANDGDGI = null)
	{
		List<string> list = new List<string>();
		if (entries == null)
		{
			return list;
		}
		foreach (TimelineCatalogEntry entry in entries)
		{
			if (entry == null || entry.type != GMACHKFPFDG || entry.assets == null)
			{
				continue;
			}
			foreach (string asset in entry.assets)
			{
				if (string.IsNullOrEmpty(EEOJANDGDGI) || asset.IndexOf(EEOJANDGDGI, StringComparison.Ordinal) >= 0)
				{
					list.Add(asset);
				}
			}
		}
		return list;
	}

	public static void NIJCKENBIHJ()
	{
		s_Cached = null;
		s_LoadFailed = false;
	}
}
