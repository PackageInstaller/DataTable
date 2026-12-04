using System;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay;

public interface IObjectPoolService : IService
{
	GameObject Spawn(string assetPath, Transform parent = null, bool outScreen = false);

	void SpawnAsync(string assetPath, Action<GameObject> callback, Transform parent = null, bool outScreen = false);

	void DeSpawn(GameObject unityGameObject);

	void DeSpawn(GameObject unityGameObject, float delayTime);

	void Preload(string assetPath, int preloadCount, bool outScreen = false);

	int GetTotalCountInPool(string assetPath);

	int GetInUsedCountInPool(string assetPath);
}
