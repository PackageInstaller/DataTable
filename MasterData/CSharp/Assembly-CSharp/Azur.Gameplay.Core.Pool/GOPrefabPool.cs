using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

public class GOPrefabPool : CommonPool<GameObject>
{
	internal int hash;

	private readonly GameObject _prefab;

	private readonly Transform _defaultTrans;

	private readonly HashSet<GameObject> _instantiated;

	public GOPrefabPool(GameObject prefab, Transform defaultTrans = null, PoolSetting setting = default(PoolSetting))
		: base(setting)
	{
		_prefab = prefab;
		_defaultTrans = defaultTrans;
		hash = ((prefab != null) ? prefab.GetHashCode() : 0);
		UpdateSetting(setting);
		PoolManager.Instance.AddPoolWeakRef(this);
		_instantiated = new HashSet<GameObject>();
	}

	~GOPrefabPool()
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
		if (_prefab == null)
		{
			return null;
		}
		GameObject gameObject = Object.Instantiate(_prefab, _defaultTrans);
		_instantiated.Add(gameObject);
		return gameObject;
	}

	public override GameObject Get()
	{
		GameObject gameObject = SafeGet();
		if (gameObject == null)
		{
			return null;
		}
		gameObject.SetActive(value: true);
		return gameObject;
	}

	private GameObject SafeGet()
	{
		if (_prefab == null)
		{
			return null;
		}
		GameObject gameObject = base.Get();
		if (gameObject == null)
		{
			return SafeGet();
		}
		return gameObject;
	}

	public void Preload(int preloadCount)
	{
		if (_prefab == null)
		{
			return;
		}
		int num = preloadCount - _pool.Count;
		while (num > 0)
		{
			GameObject gameObject = CreateTObject();
			if (!(gameObject == null))
			{
				gameObject.SetActive(value: false);
				_pool.Enqueue(gameObject);
				num--;
				continue;
			}
			break;
		}
	}

	public override void Recycle(GameObject obj)
	{
		if (!(obj == null))
		{
			obj.SetActive(value: false);
			obj.transform.SetParent(_defaultTrans);
			base.Recycle(obj);
		}
	}

	public override void ReleaseAll()
	{
		while (_pool.Count > 0)
		{
			ReleaseObject(_pool.Dequeue());
		}
		base.ReleaseAll();
	}

	protected override void ReleaseObject(GameObject obj)
	{
		_instantiated.Remove(obj);
		PrefabManager.Instance?.Destroy(obj);
	}
}
