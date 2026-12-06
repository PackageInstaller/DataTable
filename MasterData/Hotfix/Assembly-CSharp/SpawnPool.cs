using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Path-o-logical/PoolManager/SpawnPool")]
public sealed class SpawnPool : MonoBehaviour, IList<Transform>, ICollection<Transform>, IEnumerable<Transform>, IEnumerable
{
	public string poolName = "";

	public bool matchPoolScale;

	public bool matchPoolLayer;

	public bool dontDestroyOnLoad;

	public bool logMessages;

	public List<PrefabPool> _perPrefabPoolOptions = new List<PrefabPool>();

	public Dictionary<object, bool> prefabsFoldOutStates = new Dictionary<object, bool>();

	[HideInInspector]
	public float maxParticleDespawnTime = 60f;

	public PrefabsDict prefabs = new PrefabsDict();

	public Dictionary<object, bool> _editorListItemStates = new Dictionary<object, bool>();

	private List<PrefabPool> _prefabPools = new List<PrefabPool>();

	internal List<Transform> _spawned = new List<Transform>();

	public Transform group { get; private set; }

	public Dictionary<string, PrefabPool> prefabPools
	{
		get
		{
			Dictionary<string, PrefabPool> dictionary = new Dictionary<string, PrefabPool>();
			foreach (PrefabPool prefabPool in _prefabPools)
			{
				if (prefabPool.prefabGO == null)
				{
					Debug.LogError("SpawnPool prefabGO is null");
				}
				else
				{
					dictionary.set_Item(prefabPool.prefabGO.name, prefabPool);
				}
			}
			return dictionary;
		}
	}

	public Transform this[int index]
	{
		get
		{
			return _spawned.get_Item(index);
		}
		set
		{
			throw new NotImplementedException("Read-only.");
		}
	}

	public int Count => _spawned.Count;

	public bool IsReadOnly
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	private void Awake()
	{
		if (dontDestroyOnLoad)
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
		group = transform;
		if (poolName == "")
		{
			poolName = group.name.Replace("Pool", "");
			poolName = poolName.Replace("(Clone)", "");
		}
		_ = logMessages;
		foreach (PrefabPool perPrefabPoolOption in _perPrefabPoolOptions)
		{
			if (!(perPrefabPoolOption.prefab == null))
			{
				perPrefabPoolOption.inspectorInstanceConstructor();
				CreatePrefabPool(perPrefabPoolOption);
			}
		}
		PoolManager.Pools.Add(this);
	}

	private void OnDestroy()
	{
		_ = logMessages;
		PoolManager.Pools.Remove(this);
		StopAllCoroutines();
		_spawned.Clear();
		foreach (PrefabPool prefabPool in _prefabPools)
		{
			prefabPool.SelfDestruct();
		}
		_prefabPools.Clear();
		prefabs._Clear();
	}

	public void CreatePrefabPool(PrefabPool prefabPool)
	{
		if (GetPrefab(prefabPool.prefab) == null || 1 == 0)
		{
			prefabPool.spawnPool = this;
			_prefabPools.Add(prefabPool);
			prefabs._Add(prefabPool.prefab.name, prefabPool.prefab);
		}
		if (!prefabPool.preloaded)
		{
			_ = logMessages;
			prefabPool.PreloadInstances();
		}
	}

	public void Add(Transform instance, string prefabName, bool despawn, bool parent)
	{
		foreach (PrefabPool prefabPool in _prefabPools)
		{
			if (prefabPool.prefabGO == null)
			{
				Debug.LogError("Unexpected Error: PrefabPool.prefabGO is null");
				return;
			}
			if (prefabPool.prefabGO.name == prefabName)
			{
				prefabPool.AddUnpooled(instance, despawn);
				_ = logMessages;
				if (parent)
				{
					instance.parent = group;
				}
				if (!despawn)
				{
					_spawned.Add(instance);
				}
				return;
			}
		}
		Debug.LogError($"SpawnPool {poolName}: PrefabPool {prefabName} not found.");
	}

	public void Add(Transform item)
	{
		throw new NotImplementedException("Use SpawnPool.Spawn() to properly add items to the pool.");
	}

	public void Remove(Transform item)
	{
		throw new NotImplementedException("Use Despawn() to properly manage items that should remain in the pool but be deactivated.");
	}

	public Transform Spawn(Transform prefab, Vector3 pos, Quaternion rot)
	{
		Transform transform;
		foreach (PrefabPool prefabPool2 in _prefabPools)
		{
			if (prefabPool2.prefabGO == prefab.gameObject)
			{
				transform = prefabPool2.SpawnInstance(pos, rot);
				if (transform == null)
				{
					return null;
				}
				if (transform.parent != group)
				{
					transform.parent = group;
				}
				_spawned.Add(transform);
				return transform;
			}
		}
		PrefabPool prefabPool = new PrefabPool(prefab);
		CreatePrefabPool(prefabPool);
		transform = prefabPool.SpawnInstance(pos, rot);
		transform.parent = group;
		_spawned.Add(transform);
		return transform;
	}

	public Transform Spawn(Transform prefab)
	{
		return Spawn(prefab, Vector3.zero, Quaternion.identity);
	}

	public void Despawn(Transform xform)
	{
		if (xform == null)
		{
			return;
		}
		bool flag = false;
		foreach (PrefabPool prefabPool in _prefabPools)
		{
			if (prefabPool._spawned.Contains(xform))
			{
				flag = prefabPool.DespawnInstance(xform);
				break;
			}
			if (prefabPool._despawned.Contains(xform))
			{
				if (logMessages)
				{
					Debug.LogError($"SpawnPool {poolName}: {xform.name} has already been despawned. You cannot despawn something more than once!");
				}
				return;
			}
		}
		if (!flag)
		{
			Debug.LogError($"SpawnPool {poolName}: {xform.name} not found in SpawnPool");
		}
		else
		{
			_spawned.Remove(xform);
		}
	}

	public void Despawn(Transform instance, float seconds)
	{
		StartCoroutine(DoDespawnAfterSeconds(instance, seconds));
	}

	private IEnumerator DoDespawnAfterSeconds(Transform instance, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		Despawn(instance);
	}

	public bool RemoveObjectImmediate(Transform obj)
	{
		if (obj == null)
		{
			return false;
		}
		using (List<PrefabPool>.Enumerator enumerator = _prefabPools.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.RemoveObjectImmediate(obj);
			}
		}
		return false;
	}

	public void DespawnAll()
	{
		foreach (Transform item in new List<Transform>(_spawned))
		{
			Despawn(item);
		}
	}

	public void CullAllDespawned()
	{
		List<PrefabPool> list = new List<PrefabPool>();
		foreach (PrefabPool prefabPool in _prefabPools)
		{
			prefabPool.CullAllDespawned();
			if (prefabPool.totalCount == 0)
			{
				list.Add(prefabPool);
			}
		}
		foreach (PrefabPool item in list)
		{
			prefabs._Remove(item.prefab.name);
			UnityEngine.Object.Destroy(item.prefab);
			UnityEngine.Object.Destroy(item.prefabGO);
			_prefabPools.Remove(item);
			item.SelfDestruct();
		}
		list.Clear();
	}

	public void DespawnAllEx()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (Transform item in new List<Transform>(_spawned))
		{
			Despawn(item);
		}
		foreach (PrefabPool prefabPool in _prefabPools)
		{
			prefabPool.CullAllDespawned();
		}
		realtimeSinceStartup = Time.realtimeSinceStartup - realtimeSinceStartup;
	}

	public bool IsSpawned(Transform instance)
	{
		return _spawned.Contains(instance);
	}

	public Transform GetPrefab(Transform prefab)
	{
		foreach (PrefabPool prefabPool in _prefabPools)
		{
			if (prefabPool.prefabGO == null)
			{
				Debug.LogError($"SpawnPool {poolName}: PrefabPool.prefabGO is null");
			}
			if (prefabPool.prefabGO == prefab.gameObject)
			{
				return prefabPool.prefab;
			}
		}
		return null;
	}

	public GameObject GetPrefab(GameObject prefab)
	{
		foreach (PrefabPool prefabPool in _prefabPools)
		{
			if (prefabPool.prefabGO == null)
			{
				Debug.LogError($"SpawnPool {poolName}: PrefabPool.prefabGO is null");
			}
			if (prefabPool.prefabGO == prefab)
			{
				return prefabPool.prefabGO;
			}
		}
		return null;
	}

	public override string ToString()
	{
		List<string> list = new List<string>();
		foreach (Transform item in _spawned)
		{
			list.Add(item.name);
		}
		return string.Join(", ", list.ToArray());
	}

	public bool Contains(Transform item)
	{
		throw new NotImplementedException("Use IsSpawned(Transform instance) instead.");
	}

	public void CopyTo(Transform[] array, int arrayIndex)
	{
		_spawned.CopyTo(array, arrayIndex);
	}

	public IEnumerator<Transform> GetEnumerator()
	{
		foreach (Transform item in _spawned)
		{
			yield return item;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		foreach (Transform item in _spawned)
		{
			yield return item;
		}
	}

	public int IndexOf(Transform item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, Transform item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	bool ICollection<Transform>.Remove(Transform item)
	{
		throw new NotImplementedException();
	}
}
