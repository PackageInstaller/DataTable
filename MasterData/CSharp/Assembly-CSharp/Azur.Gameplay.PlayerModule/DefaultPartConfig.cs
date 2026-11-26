using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

[Serializable]
public class DefaultPartConfig
{
	[Serializable]
	public class Entry
	{
		public string partType;

		public string partName;
	}

	public List<Entry> parts = new List<Entry>();

	[NonSerialized]
	private Dictionary<string, string> m_cache;

	private static DefaultPartConfig s_instance;

	private static string s_loadedKey;

	public string GetPartName(string partType)
	{
		if (m_cache == null)
		{
			m_cache = new Dictionary<string, string>();
			foreach (Entry part in parts)
			{
				if (!string.IsNullOrEmpty(part.partType))
				{
					m_cache.set_Item(part.partType, part.partName);
				}
			}
		}
		if (!m_cache.TryGetValue(partType, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public static DefaultPartConfig Load(string prefabName)
	{
		if (s_instance != null && s_loadedKey == prefabName)
		{
			return s_instance;
		}
		string address = "Character/Prefab/Player/" + prefabName + ".json";
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(address, EAssetOperationModule.Battle);
		if (assetOperation.IsValid && assetOperation.IsDone)
		{
			TextAsset asset = assetOperation.GetAsset<TextAsset>();
			if (asset != null)
			{
				s_instance = JsonUtility.FromJson<DefaultPartConfig>(asset.text);
				s_loadedKey = prefabName;
				assetOperation.Dispose();
				return s_instance;
			}
		}
		s_instance = new DefaultPartConfig();
		s_loadedKey = prefabName;
		return s_instance;
	}
}
