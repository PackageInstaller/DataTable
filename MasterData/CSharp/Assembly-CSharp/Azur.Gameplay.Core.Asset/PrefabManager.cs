using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset.GO;
using Lens.Framework;
using UnityEngine;
using XLua;
using YooAsset;

namespace Azur.Gameplay.Core.Asset;

public class PrefabManager
{
	private uint _instanceRecordId;

	private Dictionary<string, GOLoader> _goLoaders;

	private Dictionary<uint, GOLoaderInstanceInfo> _goLoaderInstanceInfos;

	private GOLoader _defaultLoader;

	public static PrefabManager Instance { get; private set; }

	public Transform goLoaderRoot { get; private set; }

	public GOLoader defaultLoader
	{
		get
		{
			if (_defaultLoader == null || _defaultLoader.isDispose)
			{
				_defaultLoader = GetLoader("DefaultLoader");
				_defaultLoader.UpdateSetting(GOLoaderSetting.Get(100, 50, 2, 0, 60f));
			}
			return _defaultLoader;
		}
	}

	[BlackList]
	public static PrefabManager CreateInstance()
	{
		if (Instance == null)
		{
			Instance = new PrefabManager();
			Instance.Ctor();
		}
		return Instance;
	}

	[BlackList]
	public void Dispose()
	{
		if (_goLoaders != null)
		{
			foreach (KeyValuePair<string, GOLoader> goLoader in _goLoaders)
			{
				if (!goLoader.Value.isDispose)
				{
					ClassManager.Free(goLoader.Value);
				}
			}
			_goLoaders.Clear();
			_goLoaders = null;
		}
		if (goLoaderRoot != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(goLoaderRoot.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(goLoaderRoot.gameObject);
			}
			goLoaderRoot = null;
		}
		_goLoaderInstanceInfos?.Clear();
		_goLoaderInstanceInfos = null;
		_defaultLoader = null;
		Instance = null;
	}

	private void Ctor()
	{
		_instanceRecordId = 0u;
		_goLoaders = new Dictionary<string, GOLoader>();
		_goLoaderInstanceInfos = new Dictionary<uint, GOLoaderInstanceInfo>();
		goLoaderRoot = ((goLoaderRoot == null) ? new GameObject("[GoLoaderRoot]").transform : goLoaderRoot);
	}

	public GameObject Instantiate(string address, EAssetOperationModule operationModule, Transform parent = null, float prefabDisposeCacheDuration = -1f)
	{
		defaultLoader.SetMaxCacheCount(address, 0);
		if (prefabDisposeCacheDuration >= 0f)
		{
			defaultLoader.SetPrefabDisposeCacheDuration(address, prefabDisposeCacheDuration);
		}
		return defaultLoader.Spawn(address, parent, defaultActive: true, operationModule);
	}

	public GameObject Instantiate(string address, Transform parent = null, float prefabDisposeCacheDuration = -1f)
	{
		return Instantiate(address, EAssetOperationModule.Lua, parent, prefabDisposeCacheDuration);
	}

	public uint InstantiateAsync(string address, EAssetOperationModule operationModule, Action<uint, GameObject> onComplete, Transform parent = null, LoadPriority loadPriority = LoadPriority.Low, float prefabDisposeCacheDuration = -1f)
	{
		defaultLoader.SetMaxCacheCount(address, 0);
		if (prefabDisposeCacheDuration >= 0f)
		{
			defaultLoader.SetPrefabDisposeCacheDuration(address, prefabDisposeCacheDuration);
		}
		return defaultLoader.SpawnAsync(address, onComplete, parent, defaultActive: true, operationModule, loadPriority);
	}

	public uint InstantiateAsync(string address, Action<uint, GameObject> onComplete, Transform parent = null)
	{
		return InstantiateAsync(address, EAssetOperationModule.Lua, onComplete, parent);
	}

	public void Destroy(uint instanceId)
	{
		RecycleByLoader(instanceId);
	}

	public void Destroy(GameObject go)
	{
		if (go == null)
		{
			ReleaseAccidentGameObjects();
		}
		else
		{
			RecycleByLoader(go);
		}
	}

	internal void OnDestroyInternal(PrefabInstance instance)
	{
		if (_goLoaderInstanceInfos.Remove(instance.instanceId, out var value) && _goLoaders.TryGetValue(value.loaderName, out var value2) && value2 != null && !value2.isDispose)
		{
			value2.Recycle(instance);
		}
	}

	internal uint GetInstanceId()
	{
		_instanceRecordId++;
		return _instanceRecordId;
	}

	public GameObject GetObjByInstanceId(uint instanceId)
	{
		if (_goLoaderInstanceInfos.TryGetValue(instanceId, out var value) && _goLoaders.TryGetValue(value.loaderName, out var value2) && value2 != null && !value2.isDispose)
		{
			return value2.GetUsingGameObject(value.assetPath, instanceId);
		}
		return null;
	}

	[BlackList]
	public void ReleaseAccidentGameObjects()
	{
	}

	public GOLoader GetLoader(string name)
	{
		if (!_goLoaders.TryGetValue(name, out var value) || value == null || value.isDispose)
		{
			value = ClassManager.Get<GOLoader>();
			value.Init(name);
			_goLoaders.set_Item(name, value);
		}
		return value;
	}

	internal void AddLoaderInstanceId(uint instanceId, string loaderName, string assetPath)
	{
		_goLoaderInstanceInfos.set_Item(instanceId, new GOLoaderInstanceInfo
		{
			loaderName = loaderName,
			assetPath = assetPath
		});
	}

	internal void RemoveLoaderInstanceId(uint instanceId)
	{
		_goLoaderInstanceInfos.Remove(instanceId);
	}

	internal void RemoveLoader(GOLoader loader)
	{
		if (loader != null && loader.name != null)
		{
			_goLoaders.Remove(loader.name);
		}
	}

	public void RecycleByLoader(GameObject go, bool destroyImmediate = false)
	{
		if (!(go == null))
		{
			PrefabInstance component = go.GetComponent<PrefabInstance>();
			GOLoader value;
			if (component == null)
			{
				GOLoader.DestroyGameObject(go, destroyImmediate);
			}
			else if (component.loaderName == null)
			{
				GOLoader.DestroyGameObject(go, destroyImmediate);
			}
			else if (!_goLoaders.TryGetValue(component.loaderName, out value))
			{
				GOLoader.DestroyGameObject(go, destroyImmediate);
			}
			else if (value == null || value.isDispose)
			{
				GOLoader.DestroyGameObject(go, destroyImmediate);
			}
			else
			{
				value.Recycle(component, destroyImmediate);
			}
		}
	}

	public void RecycleByLoader(uint instanceId, bool destroyImmediate = false)
	{
		if (_goLoaderInstanceInfos.TryGetValue(instanceId, out var value) && _goLoaders.TryGetValue(value.loaderName, out var value2) && value2 != null && !value2.isDispose)
		{
			value2.Recycle(value.assetPath, instanceId, destroyImmediate);
		}
	}

	public void DisposeAllLoaderUnUsings()
	{
		foreach (KeyValuePair<string, GOLoader> goLoader in _goLoaders)
		{
			if (!goLoader.Value.isDispose)
			{
				goLoader.Value.DisposeUnUsingPools();
			}
		}
	}

	[BlackList]
	public void ForEachCachedLoader(Action<string, string, bool, int, int> action)
	{
		foreach (KeyValuePair<string, GOLoader> goLoader in _goLoaders)
		{
			goLoader.Value.ForEachGoPools(action);
		}
	}

	[BlackList]
	public void DebugAllSuspiciousGameObjects()
	{
	}

	public int DebugAllInstantiatedObjectsCount()
	{
		return _goLoaderInstanceInfos.Count;
	}
}
