using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MarchingBytes;

[AddComponentMenu("ScrollRect/EasyObjectPool")]
public class EasyObjectPool : MonoBehaviour
{
	[Header("Editing Pool Info value at runtime has no effect")]
	public PoolInfo[] poolInfo;

	private Dictionary<string, Pool> poolDictionary = new Dictionary<string, Pool>();

	public event Action<string, GameObject> EventOnPoolObjectCreated;

	private void Awake()
	{
		CheckForDuplicatePoolNames();
	}

	private void CheckForDuplicatePoolNames()
	{
		if (poolInfo == null)
		{
			return;
		}
		for (int i = 0; i < poolInfo.Length; i++)
		{
			string poolName = poolInfo[i].poolName;
			if (poolName.Length == 0)
			{
				Debug.LogError($"Pool {i} does not have a name!");
			}
			for (int j = i + 1; j < poolInfo.Length; j++)
			{
				if (poolName.Equals(poolInfo[j].poolName))
				{
					Debug.LogError($"Pool {i} & {j} have the same name. Assign different names.");
				}
			}
		}
	}

	public void CreatePools()
	{
		PoolInfo[] array = this.poolInfo;
		foreach (PoolInfo poolInfo in array)
		{
			if (!poolDictionary.ContainsKey(poolInfo.poolName))
			{
				Pool pool = new Pool(poolInfo.poolName, poolInfo.prefab, poolInfo.poolSize, poolInfo.fixedSize, transform);
				pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
				pool.InitPool();
				Debug.Log("Creating pool: " + poolInfo.poolName);
				poolDictionary.set_Item(poolInfo.poolName, pool);
			}
		}
	}

	public GameObject GetObjectFromPool(string p1, Vector3 p2, Quaternion p3)
	{
		GameObject gameObject = null;
		if (poolDictionary.ContainsKey(p1))
		{
			gameObject = poolDictionary.get_Item(p1).NextAvailableObject(p2, p3);
			if (gameObject == null)
			{
				Debug.LogWarning("No object available in pool. Consider setting fixedSize to false.: " + p1);
			}
		}
		else
		{
			Debug.LogError("Invalid pool name specified: " + p1);
		}
		return gameObject;
	}

	public GameObject GetObjectFromPool(string p1)
	{
		GameObject gameObject = null;
		if (poolDictionary.ContainsKey(p1))
		{
			gameObject = poolDictionary.get_Item(p1).NextAvailableObject();
			if (gameObject == null)
			{
				Debug.LogWarning("No object available in pool. Consider setting fixedSize to false.: " + p1);
			}
		}
		else
		{
			Debug.LogError("Invalid pool name specified: " + p1);
		}
		return gameObject;
	}

	public void ReturnObjectToPool(GameObject p1, bool p2 = true)
	{
		PoolObject component = p1.GetComponent<PoolObject>();
		if (component == null)
		{
			Debug.LogWarning("Specified object is not a pooled instance: " + p1.name);
		}
		else if (poolDictionary.ContainsKey(component.poolName))
		{
			poolDictionary.get_Item(component.poolName).ReturnObjectToPool(component, p2);
		}
		else
		{
			Debug.LogWarning("No pool available with name: " + component.poolName);
		}
	}

	public Stack<PoolObject> GetObjectPoolByName(string p1)
	{
		Pool value = null;
		if (poolDictionary.TryGetValue(p1, out value))
		{
			return value.GetObjectPoolStack();
		}
		return null;
	}

	public PoolInfo GetPoolInfoByName(string p1)
	{
		PoolInfo[] array = this.poolInfo;
		foreach (PoolInfo poolInfo in array)
		{
			if (poolInfo.poolName == p1)
			{
				return poolInfo;
			}
		}
		return null;
	}

	[Obsolete("为维护统一使用风格，请使用手动添加PoolInfo[]")]
	public void AddPool(GameObject p1, int p2 = 3, bool p3 = false)
	{
		PoolInfo item = new PoolInfo
		{
			prefab = p1,
			poolSize = p2,
			poolName = p1.name,
			fixedSize = p3
		};
		List<PoolInfo> list = poolInfo.ToList();
		if (!list.Contains(item))
		{
			list.Add(item);
		}
		poolInfo = list.ToArray();
	}

	protected void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (EventOnPoolObjectCreated != null)
		{
			EventOnPoolObjectCreated(p1, p2);
		}
	}
}
