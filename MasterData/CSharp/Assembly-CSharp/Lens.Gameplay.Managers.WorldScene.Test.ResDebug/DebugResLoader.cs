using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DebugResLoader
{
	protected Dictionary<string, AssetHandle> assetHandleMap = new Dictionary<string, AssetHandle>();

	private const string CAssetFolder = "Assets/";

	private const string CLocalAssetFolder = "Assets/ResourcesAssets/";

	public void Clear()
	{
		foreach (KeyValuePair<string, AssetHandle> item in assetHandleMap)
		{
			item.Value?.Release();
		}
		assetHandleMap.Clear();
	}

	public T GetResource<T>(string resourcePath) where T : Object
	{
		if (string.IsNullOrEmpty(resourcePath))
		{
			return null;
		}
		AssetHandle value = null;
		if (!assetHandleMap.TryGetValue(resourcePath, out value))
		{
			value = AzurAssets.LoadAssetSync<Object>(resourcePath);
			assetHandleMap.Add(resourcePath, value);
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
		if (assetHandleMap.TryGetValue(resourcePath, out var value))
		{
			value?.Release();
		}
	}
}
