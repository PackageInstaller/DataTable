using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;

public class BrgDebugAssetLoader
{
	protected Dictionary<string, AssetOperation> assetOperationMap = new Dictionary<string, AssetOperation>();

	protected Dictionary<VString, AssetHandle> vstrMap = new Dictionary<VString, AssetHandle>();

	private const string CAssetFolder = "Assets/";

	private const string CLocalAssetFolder = "Assets/ResourcesAssets/";

	public void Clear()
	{
		foreach (KeyValuePair<string, AssetOperation> item in assetOperationMap)
		{
			item.Value.Dispose();
		}
		assetOperationMap.Clear();
		foreach (KeyValuePair<VString, AssetHandle> item2 in vstrMap)
		{
			item2.Value?.Release();
		}
		vstrMap.Clear();
	}

	public T GetResource<T>(string resourcePath) where T : Object
	{
		if (string.IsNullOrEmpty(resourcePath))
		{
			return null;
		}
		if (!assetOperationMap.TryGetValue(resourcePath, out var value))
		{
			value = AssetManager.Instance.LoadAssetSync<Object>(resourcePath, EAssetOperationModule.BRG);
			assetOperationMap.Add(resourcePath, value);
		}
		return value.GetAsset<T>();
	}

	public T GetResource<T>(VString resourcePath) where T : Object
	{
		if (!vstrMap.TryGetValue(resourcePath, out var value))
		{
			value = AzurAssets.LoadAssetSyncVString<T>(resourcePath);
			vstrMap.Add(resourcePath, value);
		}
		return value.GetAssetObject<T>();
	}

	public T[] GetResource<T>(string[] resourcePaths) where T : Object
	{
		int num = resourcePaths.Length;
		T[] array = new T[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = GetResource<T>(resourcePaths[i]);
		}
		return array;
	}

	public T[] GetResources<T>(List<string> resourcePaths) where T : Object
	{
		int count = resourcePaths.Count;
		T[] array = new T[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = GetResource<T>(resourcePaths.get_Item(i));
		}
		return array;
	}

	public Object GetResource(string resourcePath)
	{
		return GetResource<Object>(resourcePath);
	}

	public void UnloadResource(string resourcePath)
	{
		if (assetOperationMap.TryGetValue(resourcePath, out var value))
		{
			value.Dispose();
		}
	}
}
