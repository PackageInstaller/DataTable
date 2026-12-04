#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Framework.PrefabPool;

public class PoolService : IService, IUpdateableService
{
	private Dictionary<string, IObjectPool> _pools = new Dictionary<string, IObjectPool>();

	private Func<string, Transform, GameObject> InstantiateFunc;

	private Action<string, Action<GameObject, object>, object, Transform> AsyncInsantiateFunc;

	private Func<string, string> _PathWrapper;

	private static Transform _parent;

	public const string DefaultPoolName = "DefaultPool";

	public const string PoolServiceName = "NewPoolService";

	private bool enableGc;

	private float gcInterval = 10f;

	private float lastGcTime;

	public EServiceType ServiceType => World.GetServiceType("NewPoolService");

	public void StartCheckDispose()
	{
		enableGc = true;
		lastGcTime = Time.realtimeSinceStartup;
	}

	public void Update(float deltaTime)
	{
		if (!enableGc || !(Time.realtimeSinceStartup - lastGcTime > gcInterval))
		{
			return;
		}
		lastGcTime = Time.realtimeSinceStartup;
		foreach (KeyValuePair<string, IObjectPool> pool in _pools)
		{
			pool.Value.CheckDispose(10f);
		}
	}

	private GameObject CreateGo(string assetPath, Transform parent = null)
	{
		GameObject gameObject = Resources.Load<GameObject>(assetPath);
		if (gameObject != null)
		{
			return UnityEngine.Object.Instantiate(gameObject, parent);
		}
		return null;
	}

	private void CreateGoAsync(string assetPath, Action<GameObject, object> callback, object param, Transform parent = null)
	{
		GameObject arg = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(assetPath), parent);
		callback?.Invoke(arg, param);
	}

	public PoolService()
	{
		InstantiateFunc = CreateGo;
		AsyncInsantiateFunc = CreateGoAsync;
		if (_parent == null)
		{
			GameObject gameObject = new GameObject("NewPoolService");
			_parent = gameObject.transform;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public PoolService(Func<string, Transform, GameObject> instantiateFunc, Action<string, Action<GameObject, object>, object, Transform> asyncInsantiateFunc, Func<string, string> pathWrapper)
	{
		InstantiateFunc = instantiateFunc;
		AsyncInsantiateFunc = asyncInsantiateFunc;
		_PathWrapper = pathWrapper;
		if (_parent == null)
		{
			GameObject gameObject = GameObject.Find("NewPoolService");
			if (gameObject == null)
			{
				gameObject = new GameObject("NewPoolService");
			}
			_parent = gameObject.transform;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public IObjectPool GetDefault()
	{
		if (!_pools.ContainsKey("DefaultPool"))
		{
			GameObject gameObject = GameObject.Find("DefaultPool");
			if (gameObject != null && gameObject.GetComponent<PrefabPool>() != null)
			{
				_pools.Add("DefaultPool", gameObject.GetComponent<PrefabPool>());
			}
			else
			{
				GameObject gameObject2 = new GameObject("DefaultPool");
				gameObject2.transform.SetParent(_parent);
				PrefabPool prefabPool = gameObject2.AddComponent<PrefabPool>();
				_pools.Add("DefaultPool", prefabPool);
				prefabPool.Init(InstantiateFunc, AsyncInsantiateFunc, _PathWrapper, gameObject2.transform);
			}
		}
		return _pools.get_Item("DefaultPool");
	}

	public IObjectPool Get(string poolname)
	{
		if (!_pools.ContainsKey(poolname))
		{
			IObjectPool objectPool = Activator.CreateInstance(typeof(PrefabPool)) as IObjectPool;
			_pools.Add(poolname, objectPool);
			GameObject gameObject = new GameObject(poolname);
			gameObject.transform.SetParent(_parent);
			objectPool.Init(InstantiateFunc, AsyncInsantiateFunc, _PathWrapper, gameObject.transform);
		}
		return _pools.get_Item(poolname);
	}

	public void Dispose()
	{
		foreach (KeyValuePair<string, IObjectPool> pool in _pools)
		{
			pool.Value.Dispose();
		}
		_pools.Clear();
	}

	public void Initialize()
	{
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		Log.Publish("[PoolService]:Shutdown Dispose All");
		Dispose();
	}

	public void Reset()
	{
		Log.Publish("[PoolService]:Reset Dispose All");
		Dispose();
	}
}
