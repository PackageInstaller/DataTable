using System;
using System.Collections.Generic;
using CSnap.Framework.PrefabPool;
using UnityEngine;

namespace CSnap.Gameplay;

public class GameObjectCreatorWrapper : IDisposable
{
	internal class InternalGameObjectPool : IDisposable
	{
		private readonly HashSet<GameObject> InUsed = new HashSet<GameObject>();

		private MonoObjectPool ObjectPool;

		private int _timeSlicedPreloadCount;

		public Transform Root { get; }

		public int TotalCount => ObjectPool.CountInactive + InUsed.Count;

		public int InUsedCount => InUsed.Count;

		public Action<GameObject> DoDestroy { get; set; }

		public InternalGameObjectPool(string prefabName, GameObjectPool gameObjectPool, Func<Transform, GameObject> createFunc, Action<GameObject> actionOnGet = null, Action<GameObject> actionOnRelease = null, Action<GameObject> actionOnDestroy = null)
		{
			ObjectPool = new MonoObjectPool(createFunc, actionOnGet, actionOnRelease, actionOnDestroy);
			Root = new GameObject().transform;
			if (gameObjectPool.Root != null && !gameObjectPool.IsDestroyed)
			{
				Root.transform.SetParent(gameObjectPool.Root.transform);
				Root.transform.localPosition = Vector3.zero;
			}
		}

		public void AddInUsedAssets(GameObject go)
		{
			if (!InUsed.Contains(go))
			{
				InUsed.Add(go);
			}
		}

		public GameObject Get(Transform parent = null)
		{
			GameObject gameObject = ObjectPool.Get(parent);
			if (!InUsed.Contains(gameObject))
			{
				InUsed.Add(gameObject);
			}
			return gameObject;
		}

		public void Release(GameObject item)
		{
			if (InUsed.Remove(item))
			{
				ObjectPool.Release(item);
			}
		}

		public void Preload(int preloadCount)
		{
			ObjectPool.Preload(preloadCount);
		}

		public void Clear()
		{
			foreach (GameObject item in InUsed)
			{
				ObjectPool.Release(item);
				DoDestroy?.Invoke(item);
			}
			InUsed.Clear();
			ObjectPool.Clear();
			if (Root != null)
			{
				UnityEngine.Object.Destroy(Root.gameObject);
			}
		}

		private Transform[] GetTransforms(GameObject parentGameObject)
		{
			if (parentGameObject != null)
			{
				List<Transform> list = new List<Component>(parentGameObject.GetComponentsInChildren(typeof(Transform))).ConvertAll((Component c) => (Transform)c);
				list.Remove(parentGameObject.transform);
				list.Sort((Transform a, Transform b) => a.name.CompareTo(b.name));
				return list.ToArray();
			}
			return null;
		}

		public void Dispose()
		{
			ObjectPool.Dispose();
		}
	}

	private string assetPath;

	public bool async;

	public bool outScreen;

	private Queue<Action<GameObject>> asyncCallbackQueue = new Queue<Action<GameObject>>();

	private Dictionary<GameObject, string> Item2Prefab;

	private InternalGameObjectPool pool;

	private Func<string, Transform, GameObject> DoInstantiate { get; set; }

	private Action<string, Action<GameObject, object>, object, Transform> AsyncDoInstantiate { get; set; }

	public Action<GameObject> DoDestroy { get; set; }

	public int TotalCount => pool.TotalCount;

	public int InUsedCount => pool.InUsedCount;

	public string AssetPath => assetPath;

	public GameObjectCreatorWrapper(GameObjectPool gameObjectPool, SpawnParams spawnParams, Transform parent, Dictionary<GameObject, string> _Item2Prefab, Action<GameObject> _DoDestroy, Func<string, Transform, GameObject> _DoInstantiate, Action<string, Action<GameObject, object>, object, Transform> _AsyncDoInstantiate)
	{
		assetPath = spawnParams.assetPath;
		outScreen = spawnParams.outScreen;
		Item2Prefab = _Item2Prefab;
		DoInstantiate = _DoInstantiate;
		AsyncDoInstantiate = _AsyncDoInstantiate;
		DoDestroy = _DoDestroy;
		pool = new InternalGameObjectPool(assetPath ?? "", gameObjectPool, CreateNewObject, (GameObject item) =>
		{
			if (item != null)
			{
				if (!outScreen)
				{
					item.SetActive(value: true);
				}
				if (item.TryGetComponent<IPoolable>(out var component))
				{
					component.OnSpawn();
				}
			}
		}, (GameObject item) =>
		{
			if (item != null)
			{
				if (item.TryGetComponent<IPoolable>(out var component))
				{
					component.OnDespawn();
				}
				item.transform.SetParent(pool.Root);
				item.transform.localPosition = Vector3.zero;
				if (!outScreen)
				{
					item.SetActive(value: false);
				}
			}
		}, (GameObject item) =>
		{
			DoDestroy?.Invoke(item);
		});
		if (outScreen)
		{
			pool.Root.transform.localPosition = GameObjectPool.OUT_SCREEN_POSITON;
		}
	}

	public GameObject Get(Transform parent = null, bool _async = false, Action<GameObject> _asyncCallback = null)
	{
		async = _async;
		if (async && _asyncCallback != null)
		{
			asyncCallbackQueue.Enqueue(_asyncCallback);
		}
		GameObject gameObject = pool.Get(parent);
		if (async && gameObject != null && asyncCallbackQueue.Count > 0)
		{
			asyncCallbackQueue.Dequeue()?.Invoke(gameObject);
		}
		return gameObject;
	}

	public void Release(GameObject item)
	{
		pool.Release(item);
	}

	public void Preload(int preloadCount)
	{
		async = false;
		pool.Preload(preloadCount);
	}

	public void Clear()
	{
		pool.Clear();
	}

	public GameObject CreateNewObject(Transform parent = null)
	{
		if (parent == null)
		{
			parent = pool.Root;
		}
		GameObject item = null;
		if (async)
		{
			AsyncDoInstantiate?.Invoke(assetPath, (GameObject go, object data) =>
			{
				item = go;
				if (asyncCallbackQueue.Count > 0)
				{
					asyncCallbackQueue.Dequeue()?.Invoke(item);
				}
				if (item != null)
				{
					Item2Prefab.TryAdd(item, assetPath);
				}
				pool.AddInUsedAssets(item);
			}, null, parent);
		}
		else
		{
			item = DoInstantiate?.Invoke(assetPath, parent);
			if ((bool)item)
			{
				item.transform.localPosition = Vector3.zero;
			}
		}
		if (item != null)
		{
			Item2Prefab.TryAdd(item, assetPath);
		}
		else if (!async)
		{
			Debug.LogError("资源丢失，请检查Asset和Mapper是否处理和提交，No asset " + assetPath);
		}
		return item;
	}

	public void Dispose()
	{
		if (pool != null)
		{
			pool.Dispose();
		}
	}
}
