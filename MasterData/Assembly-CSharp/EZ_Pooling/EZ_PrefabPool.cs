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

	public EZ_PrefabPool(List<Transform> p1)
	{
		spawnedList.Clear();
		despawnedList = p1;
	}

	public Transform Spawn(Transform p1, Vector3 p2, Quaternion p3)
	{
		if (despawnedList.Count == 0)
		{
			if (!poolCanGrow)
			{
				if (recycle)
				{
					if (showDebugLog)
					{
						Debug.Log(p1.name + " has been recycled. Despawning and Spawning Immediately.");
					}
					Despawn(spawnedList.get_Item(0));
					return Spawn(p1, p2, p3);
				}
				Debug.LogWarning(p1.name + " has used up all the free preallocated instances. Please increase your Preload Amount.");
				return null;
			}
			if (enableHardLimit && spawnedList.Count >= hardLimit)
			{
				if (recycle)
				{
					if (showDebugLog)
					{
						Debug.Log(p1.name + " has been recycled. Despawning and Spawning Immediately.");
					}
					Despawn(spawnedList.get_Item(0));
					return Spawn(p1, p2, p3);
				}
				Debug.LogWarning(p1.name + " has already reached its hard limit. Please increase your hard limit Qty.");
				return null;
			}
			Transform transform = GameObjectInstanteUtil.Instantiate(p1, p2, p3);
			transform.name = p1.name;
			transform.SetParent(parentTransform, worldPositionStays: false);
			despawnedList.Add(transform);
			if (showDebugLog)
			{
				Debug.Log("EZ_PoolManager Instantiated an extra '" + p1.name);
			}
		}
		Transform transform2 = despawnedList.get_Item(0);
		if (transform2 == null)
		{
			Debug.LogWarning("User cannot destroy a gameobject while in the despawnedList.");
			return null;
		}
		transform2.position = p2;
		transform2.rotation = p3;
		transform2.gameObject.SetActive(value: true);
		if (showDebugLog)
		{
			Debug.Log("EZ_PoolManager spawned " + p1.name);
		}
		transform2.BroadcastMessage("OnSpawned", SendMessageOptions.DontRequireReceiver);
		despawnedList.Remove(transform2);
		spawnedList.Add(transform2);
		return transform2;
	}

	public void Despawn(Transform p1)
	{
		p1.BroadcastMessage("OnDespawned", SendMessageOptions.DontRequireReceiver);
		p1.gameObject.SetActive(value: false);
		p1.SetParent(parentTransform, worldPositionStays: false);
		if (showDebugLog)
		{
			Debug.Log("EZ_PoolManager despawned " + p1.name);
		}
		if (spawnedList.Remove(p1))
		{
			despawnedList.Add(p1);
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
