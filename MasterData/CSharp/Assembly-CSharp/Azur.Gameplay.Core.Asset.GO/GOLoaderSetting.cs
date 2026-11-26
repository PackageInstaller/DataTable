using System;
using UnityEngine;

namespace Azur.Gameplay.Core.Asset.GO;

[Serializable]
public struct GOLoaderSetting
{
	public int maxPrefabCacheCount;

	public int maxGameObjectCacheCount;

	public int maxEachGameObjectCacheCount;

	public int minEachGameObjectKeepCount;

	public float cacheDuration;

	public float prefabDisposeCacheDuration;

	public Action<GameObject> onSpawn;

	public Action<GameObject> onRecycle;

	public Action<GameObject> onDestroy;

	public static GOLoaderSetting Get(int maxPrefabCacheCount = 0, int maxGameObjectCacheCount = 0, int maxEachGameObjectCacheCount = 0, int minEachGameObjectKeepCount = 0, float cacheDuration = 0f, float prefabDisposeCacheDuration = 10f, Action<GameObject> onSpawn = null, Action<GameObject> onRecycle = null, Action<GameObject> onDestroy = null)
	{
		return new GOLoaderSetting
		{
			maxPrefabCacheCount = maxPrefabCacheCount,
			maxGameObjectCacheCount = maxGameObjectCacheCount,
			maxEachGameObjectCacheCount = maxEachGameObjectCacheCount,
			minEachGameObjectKeepCount = minEachGameObjectKeepCount,
			cacheDuration = cacheDuration,
			prefabDisposeCacheDuration = prefabDisposeCacheDuration,
			onSpawn = onSpawn,
			onRecycle = onRecycle,
			onDestroy = onDestroy
		};
	}
}
