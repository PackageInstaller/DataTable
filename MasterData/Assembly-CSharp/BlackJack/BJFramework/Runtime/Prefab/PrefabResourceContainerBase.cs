using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Prefab;

public abstract class PrefabResourceContainerBase : MonoBehaviour
{
	[Serializable]
	public class AssetCacheItem
	{
		public string Name;

		[Header("[不要手动设置!]")]
		public string AssetPath;

		public UnityEngine.Object Asset;

		[Header("[是否延时加载!]")]
		public bool LazyLoad;

		[Header("[不要手动设置!]")]
		public bool IsAssetBundleNotUnload;

		[Header("[不要手动设置!]")]
		public UnityEngine.Object RuntimeAssetCache;
	}

	public List<AssetCacheItem> AssetList = new List<AssetCacheItem>();

	public List<AssetCacheItem> m_assetCacheList;

	protected Dictionary<string, UnityEngine.Object> m_rawAssetCacheDict;

	protected bool m_isRecachedAllAssets;

	public bool TryGetAsset(string p1, out UnityEngine.Object p2)
	{
		p2 = null;
		if (!Application.isEditor || (GameManager.Instance != null && GameManager.Instance.GameClientSetting.ResourcesSetting.LoadAssetFromBundleInEditor))
		{
			if (m_assetCacheList == null)
			{
				return false;
			}
			foreach (AssetCacheItem assetCache in m_assetCacheList)
			{
				if (assetCache.Name == p1)
				{
					p2 = assetCache.RuntimeAssetCache;
					return true;
				}
			}
			return false;
		}
		AssetCacheItem cacheItemFromList = GetCacheItemFromList(p1);
		if (cacheItemFromList != null)
		{
			p2 = cacheItemFromList.Asset;
			return true;
		}
		return false;
	}

	public UnityEngine.Object GetAsset(string p1)
	{
		if (TryGetAsset(p1, out var p2))
		{
			return p2;
		}
		return null;
	}

	public T GetAsset<T>(string p1) where T : UnityEngine.Object
	{
		return GetAsset(p1) as T;
	}

	public IEnumerable GetAssetAsync(string p1, Action<UnityEngine.Object> p2, bool p3 = false)
	{
		if (TryGetAsset(p1, out var asset))
		{
			p2(asset);
			yield break;
		}
		AssetCacheItem item = GetCacheItemFromList(p1);
		if (item == null)
		{
			p2(null);
			yield break;
		}
		if (m_rawAssetCacheDict == null)
		{
			m_rawAssetCacheDict = new Dictionary<string, UnityEngine.Object>();
		}
		if (!Application.isEditor || GameManager.Instance.GameClientSetting.ResourcesSetting.LoadAssetFromBundleInEditor)
		{
			IEnumerator iter = ResourceManager.Instance.LoadAsset(item.AssetPath, (string text, UnityEngine.Object obj) =>
			{
				asset = obj;
			}, p3: false, p3);
			while (iter.MoveNext())
			{
				yield return null;
			}
			item.RuntimeAssetCache = asset;
			m_assetCacheList.Add(item);
			m_rawAssetCacheDict.set_Item(item.AssetPath, asset);
			p2(asset);
		}
		else
		{
			p2(item.Asset);
		}
	}

	public IEnumerable StartLazyLoadBackground(bool p1 = true)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (AssetCacheItem asset in AssetList)
		{
			if (asset.LazyLoad && asset.RuntimeAssetCache == null && !string.IsNullOrEmpty(asset.AssetPath))
			{
				hashSet.Add(asset.AssetPath);
			}
		}
		IEnumerator iter = LoadAndCacheAsset(hashSet, p1);
		while (iter.MoveNext())
		{
			yield return null;
		}
	}

	public IEnumerable StartLazyLoadBackground(List<string> p1, bool p2 = true)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (AssetCacheItem asset in AssetList)
		{
			if (asset.LazyLoad && asset.RuntimeAssetCache == null && !string.IsNullOrEmpty(asset.AssetPath) && p1.Contains(asset.Name))
			{
				hashSet.Add(asset.AssetPath);
			}
		}
		IEnumerator iter = LoadAndCacheAsset(hashSet, p2);
		while (iter.MoveNext())
		{
			yield return null;
		}
	}

	public IEnumerator RecacheAllAssetsFromResourceManager()
	{
		if (m_isRecachedAllAssets)
		{
			yield break;
		}
		m_isRecachedAllAssets = true;
		m_assetCacheList = new List<AssetCacheItem>();
		m_rawAssetCacheDict = new Dictionary<string, UnityEngine.Object>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (AssetCacheItem asset in AssetList)
		{
			if (!string.IsNullOrEmpty(asset.AssetPath) && !asset.LazyLoad)
			{
				hashSet.Add(asset.AssetPath);
			}
		}
		IEnumerator iter = LoadAndCacheAsset(hashSet, p2: false);
		while (iter.MoveNext())
		{
			yield return null;
		}
	}

	protected IEnumerator LoadAndCacheAsset(HashSet<string> p1, bool p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			yield break;
		}
		if (m_rawAssetCacheDict == null)
		{
			m_rawAssetCacheDict = new Dictionary<string, UnityEngine.Object>();
		}
		bool isLoadAssetsEnd = false;
		ResourceManager.Instance.StartLoadAssetsCorutine(p1, m_rawAssetCacheDict, () =>
		{
			isLoadAssetsEnd = true;
		}, p2);
		while (!isLoadAssetsEnd)
		{
			yield return null;
		}
		foreach (AssetCacheItem asset in AssetList)
		{
			if (!string.IsNullOrEmpty(asset.AssetPath) && !asset.LazyLoad && m_rawAssetCacheDict.TryGetValue(asset.AssetPath, out var value))
			{
				asset.RuntimeAssetCache = value;
				m_assetCacheList.Add(asset);
				if (asset.IsAssetBundleNotUnload)
				{
					ResourceManager.Instance.MakeAssetBundleDontUnload(asset.AssetPath);
				}
			}
		}
	}

	private AssetCacheItem GetCacheItemFromList(string p1)
	{
		foreach (AssetCacheItem asset in AssetList)
		{
			if (asset.Name == p1)
			{
				return asset;
			}
		}
		return null;
	}
}
