#define LOG_WARNING
using System;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay;

public class ObjectPoolService : IObjectPoolService, IService, IUpdateableService
{
	public Transform BattleGameObjectRoot;

	private bool CleanPoolWhenShutdown;

	private Transform Root;

	private GameObjectPool _gameObjectPool;

	private Func<string, Transform, GameObject> m_InstantiateFunc;

	private Action<string, Action<GameObject, object>, object, Transform> m_AsyncInsantiateFunc;

	private Action<GameObject> m_DestroyFunc;

	private Func<string, string> m_PathWrapper;

	public EServiceType ServiceType => World.GetServiceType("PoolService");

	public ObjectPoolService(Func<string, Transform, GameObject> instantiateFunc, Action<GameObject> destroyFunc, Action<string, Action<GameObject, object>, object, Transform> asyncInstantiateFunc, Func<string, string> pathWrapper = null)
	{
		m_InstantiateFunc = ((instantiateFunc == null) ? new Func<string, Transform, GameObject>(CreateGo) : instantiateFunc);
		m_DestroyFunc = ((destroyFunc == null) ? new Action<GameObject>(DestroyGo) : destroyFunc);
		m_AsyncInsantiateFunc = asyncInstantiateFunc;
		m_PathWrapper = pathWrapper;
	}

	public void Initialize()
	{
		if (_gameObjectPool == null)
		{
			GameObject gameObject = GameObject.Find("InGameObjectPool");
			if (gameObject == null)
			{
				_gameObjectPool = new GameObject("InGameObjectPool").AddComponent<GameObjectPool>();
				UnityEngine.Object.DontDestroyOnLoad(_gameObjectPool);
			}
			else
			{
				_gameObjectPool = gameObject.GetComponent<GameObjectPool>();
			}
			_gameObjectPool.DoInstantiate = m_InstantiateFunc;
			_gameObjectPool.AsyncDoInstantiate = m_AsyncInsantiateFunc;
			_gameObjectPool.DoDestroy = m_DestroyFunc;
		}
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		if (CleanPoolWhenShutdown && _gameObjectPool != null)
		{
			UnityEngine.Object.Destroy(_gameObjectPool);
			_gameObjectPool = null;
		}
	}

	public void Reset()
	{
		_gameObjectPool.Clear();
	}

	public GameObject Spawn(string assetPath, Transform parent = null, bool outScreen = false)
	{
		if (m_PathWrapper != null)
		{
			assetPath = m_PathWrapper(assetPath);
		}
		return _gameObjectPool?.Spawn(new SpawnParams(assetPath, async: false, outScreen), parent);
	}

	public void SpawnAsync(string assetPath, Action<GameObject> callback, Transform parent = null, bool outScreen = false)
	{
		if (m_PathWrapper != null)
		{
			assetPath = m_PathWrapper(assetPath);
		}
		_gameObjectPool?.Spawn(new SpawnParams(assetPath, async: true, outScreen), parent, callback);
	}

	public void DeSpawn(GameObject unityGameObject)
	{
		if (_gameObjectPool != null)
		{
			_gameObjectPool.DeSpawn(unityGameObject);
			return;
		}
		Log.Warning("[Pool]:DeSpawn " + unityGameObject?.name + " but _gameObjectPool null");
		UnityEngine.Object.Destroy(unityGameObject);
	}

	public void DeSpawn(GameObject unityGameObject, float delayTime)
	{
		if (_gameObjectPool != null)
		{
			_gameObjectPool.DeSpawn(unityGameObject, delayTime);
			return;
		}
		Log.Warning("[Pool]:DeSpawn " + unityGameObject?.name + " but _gameObjectPool null");
		UnityEngine.Object.Destroy(unityGameObject);
	}

	private GameObject CreateGo(string assetPath, Transform transform)
	{
		GameObject gameObject = Resources.Load<GameObject>(assetPath);
		if (gameObject != null)
		{
			return UnityEngine.Object.Instantiate(gameObject, transform);
		}
		return null;
	}

	private void DestroyGo(GameObject obj)
	{
		if (obj != null)
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	public void Update(float deltaTime)
	{
		_gameObjectPool?.OnUpdate(deltaTime);
	}

	public void Preload(string assetPath, int preloadCount, bool outScreen = false)
	{
		if (m_PathWrapper != null)
		{
			assetPath = m_PathWrapper(assetPath);
		}
		_gameObjectPool?.Preload(assetPath, preloadCount, outScreen);
	}

	public int GetTotalCountInPool(string assetPath)
	{
		if (m_PathWrapper != null)
		{
			assetPath = m_PathWrapper(assetPath);
		}
		if (_gameObjectPool != null)
		{
			return _gameObjectPool.GetTotalCountInPool(assetPath);
		}
		return 0;
	}

	public int GetInUsedCountInPool(string assetPath)
	{
		if (m_PathWrapper != null)
		{
			assetPath = m_PathWrapper(assetPath);
		}
		if (_gameObjectPool != null)
		{
			return _gameObjectPool.GetInUsedCountInPool(assetPath);
		}
		return 0;
	}
}
