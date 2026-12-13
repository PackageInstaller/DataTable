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

	public Pool(string _1, GameObject _1, int _1, bool _1, Transform _1)
	{
		poolName = _1;
		poolObjectPrefab = _1;
		poolSize = _1;
		fixedSize = _1;
		poolRoot = _1;
	}

	public void InitPool()
	{
		for (int i = 0; i < poolSize; i++)
		{
			AddObjectToPool(NewObjectInstance(i));
		}
	}

	private void AddObjectToPool(PoolObject _1, bool _1 = true)
	{
		if (_1)
		{
			_1.gameObject.SetActive(value: false);
		}
		availableObjStack.Push(_1);
		_1.isPooled = true;
		_1.transform.SetParent(poolRoot, worldPositionStays: false);
	}

	private PoolObject NewObjectInstance(int _1 = 0)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(poolObjectPrefab);
		PoolObject poolObject = gameObject.GetComponent<PoolObject>();
		if (poolObject == null)
		{
			poolObject = gameObject.AddComponent<PoolObject>();
		}
		gameObject.name = $"{poolName}_{_1}";
		poolObject.poolName = poolName;
		if (EventOnPoolObjectCreated != null)
		{
			EventOnPoolObjectCreated(poolName, gameObject);
		}
		return poolObject;
	}

	public GameObject NextAvailableObject(Vector3 _1, Quaternion _1)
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
			gameObject.transform.position = _1;
			gameObject.transform.rotation = _1;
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

	public void ReturnObjectToPool(PoolObject _1, bool _1 = true)
	{
		if (poolName.Equals(_1.poolName))
		{
			if (_1.isPooled)
			{
				Debug.LogWarning(_1.gameObject.name + " is already in pool. Why are you trying to return it again? Check usage.");
			}
			else
			{
				AddObjectToPool(_1, _1);
			}
		}
		else
		{
			Debug.LogError($"Trying to add object to incorrect pool {_1.poolName} {poolName}");
		}
	}

	public Stack<PoolObject> GetObjectPoolStack()
	{
		return availableObjStack;
	}
}
