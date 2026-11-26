using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public static class PlantAssetLoader
{
	public static bool HasAsset(string path)
	{
		return AssetManager.Instance.HasAsset(path);
	}

	public static bool CheckLocationValid(string path)
	{
		return AzurAssets.CheckLocationValid(path);
	}

	public static bool CheckRawLocationValid(string path)
	{
		return AzurAssets.CheckRawLocationValid(path);
	}

	public static AssetOperation LoadAssetSync<T>(string path, EAssetOperationModule module) where T : UnityEngine.Object
	{
		return AssetManager.Instance.LoadAssetSync<T>(path, module);
	}

	public static AssetOperation LoadAssetAsync<T>(string path, EAssetOperationModule module, Action<AssetOperation> callback = null, LoadPriority priority = LoadPriority.Low) where T : UnityEngine.Object
	{
		return AssetManager.Instance.LoadAssetAsync<T>(path, module, callback, priority);
	}
}
