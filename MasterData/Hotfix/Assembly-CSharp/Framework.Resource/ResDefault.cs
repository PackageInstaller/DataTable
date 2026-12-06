using System;
using UnityEngine;

namespace Framework.Resource;

public class ResDefault : IResAssembly
{
	public void DisposeAll(bool unloadAllLoadedObjects)
	{
	}

	public void UnloadByAssetName(string assetName)
	{
	}

	public T LoadAsset<T>(string assetName) where T : UnityEngine.Object
	{
		return Resources.Load<T>(assetName);
	}

	public UnityEngine.Object LoadAsset(string assetName, Type type)
	{
		UnityEngine.Object obj = Resources.Load(assetName, type);
		_ = obj != null;
		return obj;
	}
}
