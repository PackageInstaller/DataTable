using System;
using UnityEngine;

namespace Framework.Resource;

public interface IResAssembly
{
	void DisposeAll(bool unloadAllLoadedObjects);

	void UnloadByAssetName(string assetName);

	T LoadAsset<T>(string assetName) where T : UnityEngine.Object;

	UnityEngine.Object LoadAsset(string assetName, Type type);
}
