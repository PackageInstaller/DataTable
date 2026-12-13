using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class AssetUtility
{
	private static List<Dictionary<string, Object>> m_dynamicAssetCaches = new List<Dictionary<string, Object>>();

	public static Sprite GetSprite(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		return GetAsset<Sprite>(_1);
	}

	public static void AddAssetToList(string _1, List<string> _1)
	{
		if (!string.IsNullOrEmpty(_1) && _1 != null)
		{
			if (_1 == "NULL")
			{
				Debug.LogWarning("AddAssetToList, Wrong asset name NULL");
			}
			else if (!_1.Contains(_1))
			{
				_1.Add(_1);
			}
		}
	}

	public static T GetAsset<T>(string _1) where T : Object
	{
		return GetAsset(_1) as T;
	}

	public static Object GetAsset(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		foreach (Dictionary<string, Object> dynamicAssetCache in m_dynamicAssetCaches)
		{
			if (dynamicAssetCache.TryGetValue(_1, out var value))
			{
				return value;
			}
		}
		return ResourceManager.Instance.LoadAssetSync<Object>(_1);
	}

	public static void RegisterDynamicAssetCache(Dictionary<string, Object> _1)
	{
		if (_1 != null)
		{
			if (m_dynamicAssetCaches.Contains(_1))
			{
				Debug.LogError("RegisterDynamicAssetCache alreasy exist");
			}
			else
			{
				m_dynamicAssetCaches.Insert(0, _1);
			}
		}
	}

	public static void UnregisterDynamicAssetCache(Dictionary<string, Object> _1)
	{
		if (_1 != null)
		{
			if (!m_dynamicAssetCaches.Contains(_1))
			{
				Debug.LogError("UnregisterDynamicAssetCache not exist");
			}
			else
			{
				m_dynamicAssetCaches.Remove(_1);
			}
		}
	}

	public static void Clear()
	{
		m_dynamicAssetCaches.Clear();
	}
}
