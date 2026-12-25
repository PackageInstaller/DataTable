using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class AssetUtility
{
	private static List<Dictionary<string, Object>> m_dynamicAssetCaches = new List<Dictionary<string, Object>>();

	public static Sprite GetSprite(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		return GetAsset<Sprite>(p1);
	}

	public static void AddAssetToList(string p1, List<string> p2)
	{
		if (!string.IsNullOrEmpty(p1) && p2 != null)
		{
			if (p1 == "NULL")
			{
				Debug.LogWarning("AddAssetToList, Wrong asset name NULL");
			}
			else if (!p2.Contains(p1))
			{
				p2.Add(p1);
			}
		}
	}

	public static T GetAsset<T>(string p1) where T : Object
	{
		return GetAsset(p1) as T;
	}

	public static Object GetAsset(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		foreach (Dictionary<string, Object> dynamicAssetCache in m_dynamicAssetCaches)
		{
			if (dynamicAssetCache.TryGetValue(p1, out var value))
			{
				return value;
			}
		}
		return ResourceManager.Instance.LoadAssetSync<Object>(p1);
	}

	public static void RegisterDynamicAssetCache(Dictionary<string, Object> p1)
	{
		if (p1 != null)
		{
			if (m_dynamicAssetCaches.Contains(p1))
			{
				Debug.LogError("RegisterDynamicAssetCache alreasy exist");
			}
			else
			{
				m_dynamicAssetCaches.Insert(0, p1);
			}
		}
	}

	public static void UnregisterDynamicAssetCache(Dictionary<string, Object> p1)
	{
		if (p1 != null)
		{
			if (!m_dynamicAssetCaches.Contains(p1))
			{
				Debug.LogError("UnregisterDynamicAssetCache not exist");
			}
			else
			{
				m_dynamicAssetCaches.Remove(p1);
			}
		}
	}

	public static void Clear()
	{
		m_dynamicAssetCaches.Clear();
	}
}
