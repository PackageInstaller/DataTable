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

	public bool TryGetAsset(string _1, out UnityEngine.Object _1)
	{
		_1 = null;
		if (!Application.isEditor || (GameManager.Instance != null && GameManager.Instance.GameClientSetting.ResourcesSetting.LoadAssetFromBundleInEditor))
		{
			if (m_assetCacheList == null)
			{
				return false;
			}
			foreach (AssetCacheItem assetCache in m_assetCacheList)
			{
				if (assetCache.Name == _1)
				{
					_1 = assetCache.RuntimeAssetCache;
					return true;
				}
			}
			return false;
		}
		AssetCacheItem cacheItemFromList = GetCacheItemFromList(_1);
		if (cacheItemFromList != null)
		{
			_1 = cacheItemFromList.Asset;
			return true;
		}
		return false;
	}

	public UnityEngine.Object GetAsset(string _1)
	{
		if (TryGetAsset(_1, out var _2))
		{
			return _2;
		}
		return null;
	}

	public T GetAsset<T>(string _1) where T : UnityEngine.Object
	{
		return GetAsset(_1) as T;
	}

	public IEnumerable GetAssetAsync(string _1, Action<UnityEngine.Object> _1, bool _1 = false)
	{
		if (TryGetAsset(_1, out var asset))
		{
			_1(asset);
			yield break;
		}
		AssetCacheItem item = GetCacheItemFromList(_1);
		if (item == null)
		{
			_1(null);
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
			}, _1: false, _1);
			while (iter.MoveNext())
			{
				yield return null;
			}
			item.RuntimeAssetCache = asset;
			m_assetCacheList.Add(item);
			m_rawAssetCacheDict.set_Item(item.AssetPath, asset);
			_1(asset);
		}
		else
		{
			_1(item.Asset);
		}
	}

	public IEnumerable StartLazyLoadBackground(bool _1 = true)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (AssetCacheItem asset in AssetList)
		{
			if (asset.LazyLoad && asset.RuntimeAssetCache == null && !string.IsNullOrEmpty(asset.AssetPath))
			{
				hashSet.Add(asset.AssetPath);
			}
		}
		IEnumerator iter = LoadAndCacheAsset(hashSet, _1);
		while (iter.MoveNext())
		{
			yield return null;
		}
	}

	public IEnumerable StartLazyLoadBackground(List<string> _1, bool _1 = true)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (AssetCacheItem asset in AssetList)
		{
			if (asset.LazyLoad && asset.RuntimeAssetCache == null && !string.IsNullOrEmpty(asset.AssetPath) && _1.Contains(asset.Name))
			{
				hashSet.Add(asset.AssetPath);
			}
		}
		IEnumerator iter = LoadAndCacheAsset(hashSet, _1);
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
		IEnumerator iter = LoadAndCacheAsset(hashSet, _1: false);
		while (iter.MoveNext())
		{
			yield return null;
		}
	}

	protected IEnumerator LoadAndCacheAsset(HashSet<string> _1, bool _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			yield break;
		}
		if (m_rawAssetCacheDict == null)
		{
			m_rawAssetCacheDict = new Dictionary<string, UnityEngine.Object>();
		}
		bool isLoadAssetsEnd = false;
		ResourceManager.Instance.StartLoadAssetsCorutine(_1, m_rawAssetCacheDict, () =>
		{
			isLoadAssetsEnd = true;
		}, _1);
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

	private AssetCacheItem GetCacheItemFromList(string _1)
	{
		foreach (AssetCacheItem asset in AssetList)
		{
			if (asset.Name == _1)
			{
				return asset;
			}
		}
		return null;
	}
}
