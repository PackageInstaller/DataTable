#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay;

public class GameObjectPool : MonoBehaviour
{
	private class PreloadInfo
	{
		public string assetPath;

		public int preloadCount;

		public PreloadInfo(string path, int count)
		{
			assetPath = path;
			preloadCount = count;
		}
	}

	public static readonly Vector3 OUT_SCREEN_POSITON = new Vector3(2000f, 2000f, 2000f);

	private Dictionary<GameObject, string> Item2Prefab = new Dictionary<GameObject, string>();

	private List<DelayDeSpawnItem> _delayDeSpawnItems = new List<DelayDeSpawnItem>();

	private ObjectPool<DelayDeSpawnItem> _delayDeSpawnItemPool = new ObjectPool<DelayDeSpawnItem>(() => new DelayDeSpawnItem(), (DelayDeSpawnItem item) =>
	{
		item.Reset();
	}, (DelayDeSpawnItem item) =>
	{
		item.Reset();
	});

	private Dictionary<string, GameObjectCreatorWrapper> _gameObjectCreatorWrappers = new Dictionary<string, GameObjectCreatorWrapper>();

	public GameObject Root => gameObject;

	public Func<string, Transform, GameObject> DoInstantiate { get; set; }

	public Action<string, Action<GameObject, object>, object, Transform> AsyncDoInstantiate { get; set; }

	public Action<GameObject> DoDestroy { get; set; }

	public Dictionary<string, GameObjectCreatorWrapper> GameObjectCreatorWrappers => _gameObjectCreatorWrappers;

	public bool IsDestroyed { get; private set; }

	public int GetTotalCountInPool(string assetPath)
	{
		if (_gameObjectCreatorWrappers.TryGetValue(assetPath, out var value))
		{
			return value.TotalCount;
		}
		return 0;
	}

	public int GetInUsedCountInPool(string assetPath)
	{
		if (_gameObjectCreatorWrappers.TryGetValue(assetPath, out var value))
		{
			return value.InUsedCount;
		}
		return 0;
	}

	public GameObject Spawn(SpawnParams spawnParams, Transform parent = null, Action<GameObject> asyncCallback = null)
	{
		string assetPath = spawnParams.assetPath;
		bool async = spawnParams.async;
		if (_gameObjectCreatorWrappers.TryGetValue(assetPath, out var value))
		{
			GameObject gameObject = value.Get(parent, async, asyncCallback);
			if (gameObject == null && !async)
			{
				Log.Error("[MeshLoader]:m_AvatarAssetName:" + assetPath + " Load Error,Check Mapper Please");
			}
			return gameObject;
		}
		GameObjectCreatorWrapper value2 = new GameObjectCreatorWrapper(this, spawnParams, parent, Item2Prefab, DoDestroy, DoInstantiate, AsyncDoInstantiate);
		_gameObjectCreatorWrappers.Add(assetPath, value2);
		return Spawn(spawnParams, parent, asyncCallback);
	}

	public void Preload(string assetPath, int preloadCount, bool async = false, bool outScreen = false)
	{
		if (!_gameObjectCreatorWrappers.TryGetValue(assetPath, out var value))
		{
			value = new GameObjectCreatorWrapper(this, new SpawnParams
			{
				assetPath = assetPath,
				outScreen = outScreen,
				async = async
			}, null, Item2Prefab, DoDestroy, DoInstantiate, AsyncDoInstantiate);
			_gameObjectCreatorWrappers.Add(assetPath, value);
		}
		value.Preload(preloadCount);
	}

	public void DeSpawn(GameObject item)
	{
		if (item == null)
		{
			return;
		}
		if (!Item2Prefab.TryGetValue(item, out var value))
		{
			DoDestroy?.Invoke(item);
		}
		if (!string.IsNullOrEmpty(value))
		{
			if (_gameObjectCreatorWrappers.TryGetValue(value, out var value2))
			{
				value2.Release(item);
			}
			else
			{
				DoDestroy?.Invoke(item);
			}
		}
	}

	public void DeSpawn(GameObject unityGameObject, float delayTime, Action whenDeSpawn = null)
	{
		if (delayTime <= 0f)
		{
			whenDeSpawn?.Invoke();
			DeSpawn(unityGameObject);
			return;
		}
		DelayDeSpawnItem delayDeSpawnItem = _delayDeSpawnItemPool.Get();
		delayDeSpawnItem.T = delayTime;
		delayDeSpawnItem.t = 0f;
		delayDeSpawnItem.obj = unityGameObject;
		delayDeSpawnItem.WhenDeSpawn = whenDeSpawn;
		_delayDeSpawnItems.Add(delayDeSpawnItem);
	}

	public void Clear()
	{
		foreach (GameObjectCreatorWrapper value in _gameObjectCreatorWrappers.Values)
		{
			value.Clear();
		}
		_gameObjectCreatorWrappers.Clear();
		Item2Prefab.Clear();
		_delayDeSpawnItems.Clear();
		_delayDeSpawnItemPool.Clear();
	}

	public void OnUpdate(float deltaTime)
	{
		for (int num = _delayDeSpawnItems.Count - 1; num >= 0; num--)
		{
			DelayDeSpawnItem delayDeSpawnItem = _delayDeSpawnItems.get_Item(num);
			if ((delayDeSpawnItem.t += deltaTime) >= delayDeSpawnItem.T)
			{
				delayDeSpawnItem.WhenDeSpawn?.Invoke();
				DeSpawn(delayDeSpawnItem.obj);
				_delayDeSpawnItems.RemoveAt(num);
				_delayDeSpawnItemPool.Release(delayDeSpawnItem);
			}
		}
	}

	private void OnDestroy()
	{
		foreach (GameObjectCreatorWrapper value in _gameObjectCreatorWrappers.Values)
		{
			value.Dispose();
		}
		Item2Prefab.Clear();
		_delayDeSpawnItems.Clear();
		_delayDeSpawnItemPool.Clear();
		IsDestroyed = true;
		_gameObjectCreatorWrappers.Clear();
	}
}
