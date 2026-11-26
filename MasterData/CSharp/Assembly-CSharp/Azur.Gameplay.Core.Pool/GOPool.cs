using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Extension;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Core.Pool;

public class GOPool : CommonPool<GameObject>
{
	internal int hash;

	private string _address;

	private List<uint> _asyncPreload;

	private List<uint> _asyncGet;

	private Dictionary<uint, Action<GameObject>> _asyncGetCallbacks;

	private HashSet<GameObject> _instantiated;

	private Transform _defaultTrans;

	public GOPool(string address, Transform defaultTrans = null, PoolSetting setting = default(PoolSetting))
		: base(setting)
	{
		hash = address.GetHashCode();
		_address = address;
		_defaultTrans = defaultTrans;
		UpdateSetting(setting);
		PoolManager.Instance.AddPoolWeakRef(this);
		_asyncPreload = new List<uint>();
		_asyncGet = new List<uint>();
		_asyncGetCallbacks = new Dictionary<uint, Action<GameObject>>();
		_instantiated = new HashSet<GameObject>();
	}

	~GOPool()
	{
		ReleaseAll();
		foreach (GameObject item in _instantiated)
		{
			PrefabManager.Instance?.Destroy(item);
		}
		_instantiated.Clear();
	}

	protected override GameObject CreateTObject()
	{
		GameObject gameObject = PrefabManager.Instance.Instantiate(_address, EAssetOperationModule.None, _defaultTrans);
		_instantiated.Add(gameObject);
		return gameObject;
	}

	public override GameObject Get()
	{
		GameObject gameObject = SafeGet();
		gameObject.transform.Reset();
		gameObject.SetActive(value: true);
		return gameObject;
	}

	private GameObject SafeGet()
	{
		GameObject gameObject = base.Get();
		if (gameObject == null)
		{
			return SafeGet();
		}
		return gameObject;
	}

	public uint GetAsync(Action<GameObject> onComplete, LoadPriority priority = LoadPriority.Low)
	{
		if (_pool.Count > 0)
		{
			GameObject obj = Get();
			onComplete?.Invoke(obj);
			return 0u;
		}
		uint num = PrefabManager.Instance.InstantiateAsync(_address, EAssetOperationModule.None, OnGetAsyncComplete, _defaultTrans, priority);
		_asyncGet.Add(num);
		_asyncGetCallbacks.set_Item(num, onComplete);
		return num;
	}

	public void Preload(int preloadCount)
	{
		for (int num = preloadCount - _pool.Count - _asyncPreload.Count; num > 0; num--)
		{
			uint item = PrefabManager.Instance.InstantiateAsync(_address, EAssetOperationModule.None, OnPreloadComplete, _defaultTrans);
			_asyncPreload.Add(item);
		}
	}

	public override void Recycle(GameObject obj)
	{
		if (obj == null)
		{
			PrefabManager.Instance.ReleaseAccidentGameObjects();
			return;
		}
		obj.transform.Reset();
		obj.SetActive(value: false);
		base.Recycle(obj);
	}

	public override void ReleaseAll()
	{
		while (_pool.Count > 0)
		{
			ReleaseObject(_pool.Dequeue());
		}
		foreach (uint item in _asyncPreload)
		{
			PrefabManager.Instance?.Destroy(item);
		}
		_asyncPreload.Clear();
		foreach (uint item2 in _asyncGet)
		{
			PrefabManager.Instance?.Destroy(item2);
		}
		_asyncGet.Clear();
		_asyncGetCallbacks.Clear();
		base.ReleaseAll();
	}

	private void OnPreloadComplete(uint instanceId, GameObject obj)
	{
		if (_asyncPreload.Contains(instanceId))
		{
			_asyncPreload.Remove(instanceId);
		}
		obj.SetActive(value: false);
		_pool.Enqueue(obj);
	}

	private void OnGetAsyncComplete(uint instanceId, GameObject obj)
	{
		if (_asyncGet.Contains(instanceId))
		{
			_asyncGet.Remove(instanceId);
		}
		obj.transform.Reset();
		obj.SetActive(value: true);
		if (_asyncGetCallbacks.TryGetValue(instanceId, out var value))
		{
			_asyncGetCallbacks.Remove(instanceId);
			value?.Invoke(obj);
		}
		else
		{
			obj.SetActive(value: false);
			_pool.Enqueue(obj);
		}
	}

	protected override void ReleaseObject(GameObject obj)
	{
		_instantiated.Remove(obj);
		PrefabManager.Instance?.Destroy(obj);
	}
}
