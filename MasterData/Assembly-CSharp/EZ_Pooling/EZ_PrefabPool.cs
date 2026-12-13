using System.Collections.Generic;
using UnityEngine;

namespace EZ_Pooling;

public class EZ_PrefabPool
{
	public bool showDebugLog;

	public bool poolCanGrow;

	public bool cullDespawned;

	public int cullAbove = 10;

	public float cullDelay = 2f;

	public int cullAmount = 1;

	public bool enableHardLimit;

	public int hardLimit = 10;

	public bool recycle;

	public Transform parentTransform;

	public List<Transform> spawnedList = new List<Transform>();

	public List<Transform> despawnedList = new List<Transform>();

	private float TimeOfLastCull;

	public EZ_PrefabPool()
	{
		spawnedList.Clear();
		despawnedList.Clear();
	}

	public EZ_PrefabPool(List<Transform> _1)
	{
		spawnedList.Clear();
		despawnedList = _1;
	}

	public Transform Spawn(Transform _1, Vector3 _1, Quaternion _1)
	{
		if (despawnedList.Count == 0)
		{
			if (!poolCanGrow)
			{
				if (recycle)
				{
					if (showDebugLog)
					{
						Debug.Log(_1.name + " has been recycled. Despawning and Spawning Immediately.");
					}
					Despawn(spawnedList.get_Item(0));
					return Spawn(_1, _1, _1);
				}
				Debug.LogWarning(_1.name + " has used up all the free preallocated instances. Please increase your Preload Amount.");
				return null;
			}
			if (enableHardLimit && spawnedList.Count >= hardLimit)
			{
				if (recycle)
				{
					if (showDebugLog)
					{
						Debug.Log(_1.name + " has been recycled. Despawning and Spawning Immediately.");
					}
					Despawn(spawnedList.get_Item(0));
					return Spawn(_1, _1, _1);
				}
				Debug.LogWarning(_1.name + " has already reached its hard limit. Please increase your hard limit Qty.");
				return null;
			}
			Transform transform = GameObjectInstanteUtil.Instantiate(_1, _1, _1);
			transform.name = _1.name;
			transform.SetParent(parentTransform, worldPositionStays: false);
			despawnedList.Add(transform);
			if (showDebugLog)
			{
				Debug.Log("EZ_PoolManager Instantiated an extra '" + _1.name);
			}
		}
		Transform transform2 = despawnedList.get_Item(0);
		if (transform2 == null)
		{
			Debug.LogWarning("User cannot destroy a gameobject while in the despawnedList.");
			return null;
		}
		transform2.position = _1;
		transform2.rotation = _1;
		transform2.gameObject.SetActive(value: true);
		if (showDebugLog)
		{
			Debug.Log("EZ_PoolManager spawned " + _1.name);
		}
		transform2.BroadcastMessage("OnSpawned", SendMessageOptions.DontRequireReceiver);
		despawnedList.Remove(transform2);
		spawnedList.Add(transform2);
		return transform2;
	}

	public void Despawn(Transform _1)
	{
		_1.BroadcastMessage("OnDespawned", SendMessageOptions.DontRequireReceiver);
		_1.gameObject.SetActive(value: false);
		_1.SetParent(parentTransform, worldPositionStays: false);
		if (showDebugLog)
		{
			Debug.Log("EZ_PoolManager despawned " + _1.name);
		}
		if (spawnedList.Remove(_1))
		{
			despawnedList.Add(_1);
		}
	}

	public void Poll()
	{
		if (!(Time.time > TimeOfLastCull + cullDelay) || !cullDespawned || despawnedList.Count <= cullAbove)
		{
			return;
		}
		TimeOfLastCull = Time.time;
		for (int i = 0; i < cullAmount; i++)
		{
			if (despawnedList.Count == 0)
			{
				break;
			}
			if (showDebugLog)
			{
				Debug.Log(despawnedList.get_Item(0).name + " Culled!");
			}
			Object.Destroy(despawnedList.get_Item(0).gameObject);
			despawnedList.RemoveAt(0);
		}
	}

	public void Clear()
	{
		foreach (Transform spawned in spawnedList)
		{
			if (spawned != null)
			{
				Object.Destroy(spawned.gameObject);
			}
		}
		foreach (Transform despawned in despawnedList)
		{
			if (despawned != null)
			{
				Object.Destroy(despawned.gameObject);
			}
		}
		spawnedList.Clear();
		despawnedList.Clear();
		parentTransform = null;
	}

	public bool IsUnused()
	{
		return spawnedList.Count == 0;
	}
}
