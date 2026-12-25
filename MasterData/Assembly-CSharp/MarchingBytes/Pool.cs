using System;
using System.Collections.Generic;
using UnityEngine;

namespace MarchingBytes;

internal class Pool
{
	private Stack<PoolObject> availableObjStack = new Stack<PoolObject>();

	private bool fixedSize;

	private GameObject poolObjectPrefab;

	private int poolSize;

	private string poolName;

	private Transform poolRoot;

	public event Action<string, GameObject> EventOnPoolObjectCreated;

	public Pool(string p1, GameObject p2, int p3, bool p4, Transform p5)
	{
		poolName = p1;
		poolObjectPrefab = p2;
		poolSize = p3;
		fixedSize = p4;
		poolRoot = p5;
	}

	public void InitPool()
	{
		for (int i = 0; i < poolSize; i++)
		{
			AddObjectToPool(NewObjectInstance(i));
		}
	}

	private void AddObjectToPool(PoolObject p1, bool p2 = true)
	{
		if (p2)
		{
			p1.gameObject.SetActive(value: false);
		}
		availableObjStack.Push(p1);
		p1.isPooled = true;
		p1.transform.SetParent(poolRoot, worldPositionStays: false);
	}

	private PoolObject NewObjectInstance(int p1 = 0)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(poolObjectPrefab);
		PoolObject poolObject = gameObject.GetComponent<PoolObject>();
		if (poolObject == null)
		{
			poolObject = gameObject.AddComponent<PoolObject>();
		}
		gameObject.name = $"{poolName}_{p1}";
		poolObject.poolName = poolName;
		if (EventOnPoolObjectCreated != null)
		{
			EventOnPoolObjectCreated(poolName, gameObject);
		}
		return poolObject;
	}

	public GameObject NextAvailableObject(Vector3 p1, Quaternion p2)
	{
		PoolObject poolObject = null;
		if (availableObjStack.Count > 0)
		{
			poolObject = availableObjStack.Pop();
		}
		else if (!fixedSize)
		{
			poolSize++;
			poolObject = NewObjectInstance(poolSize);
		}
		else
		{
			Debug.LogWarning("No object available & cannot grow pool: " + poolName);
		}
		GameObject gameObject = null;
		if (poolObject != null)
		{
			poolObject.isPooled = false;
			gameObject = poolObject.gameObject;
			gameObject.SetActive(value: true);
			gameObject.transform.position = p1;
			gameObject.transform.rotation = p2;
		}
		return gameObject;
	}

	public GameObject NextAvailableObject()
	{
		PoolObject poolObject = null;
		if (availableObjStack.Count > 0)
		{
			poolObject = availableObjStack.Pop();
		}
		else if (!fixedSize)
		{
			poolSize++;
			poolObject = NewObjectInstance(poolSize);
		}
		else
		{
			Debug.LogWarning("No object available & cannot grow pool: " + poolName);
		}
		GameObject gameObject = null;
		if (poolObject != null)
		{
			poolObject.isPooled = false;
			gameObject = poolObject.gameObject;
			gameObject.SetActive(value: true);
		}
		return gameObject;
	}

	public void ReturnObjectToPool(PoolObject p1, bool p2 = true)
	{
		if (poolName.Equals(p1.poolName))
		{
			if (p1.isPooled)
			{
				Debug.LogWarning(p1.gameObject.name + " is already in pool. Why are you trying to return it again? Check usage.");
			}
			else
			{
				AddObjectToPool(p1, p2);
			}
		}
		else
		{
			Debug.LogError($"Trying to add object to incorrect pool {p1.poolName} {poolName}");
		}
	}

	public Stack<PoolObject> GetObjectPoolStack()
	{
		return availableObjStack;
	}
}
