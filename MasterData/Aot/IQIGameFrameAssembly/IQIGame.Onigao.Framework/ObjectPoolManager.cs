using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

[DisallowMultipleComponent]
public sealed class ObjectPoolManager : FrameMonoModule
{
	[SerializeField]
	private float m_DefaultAutoReleaseInterval = 60f;

	[SerializeField]
	private int m_DefaultSpecificResCapacity = 1;

	[SerializeField]
	private int m_DefaultTotalCapacity = 100;

	private Dictionary<ObjPoolTypeGroupKey, ObjectPoolBase> m_ObjectPools;

	public int Count => m_ObjectPools.Count;

	protected override void OnInit()
	{
		m_ObjectPools = new Dictionary<ObjPoolTypeGroupKey, ObjectPoolBase>();
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
	}

	protected override void OnEnterGame()
	{
	}

	public void ModifyDefaultArgs(float autoReleaseInterval, int specificResCapacity, int totalCapacity)
	{
		m_DefaultAutoReleaseInterval = autoReleaseInterval;
		m_DefaultSpecificResCapacity = specificResCapacity;
		m_DefaultTotalCapacity = totalCapacity;
	}

	public void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			objectPool.Value.OnUpdate(deltaTime, unscaledDeltaTime);
		}
	}

	public bool HasObjectPool<T>(int id) where T : IPoolObject
	{
		return HasObjectPool(ObjectPoolUtil.GetFullName<T>(id));
	}

	public bool HasObjectPool(Type objectType, int id)
	{
		if (objectType == null)
		{
			throw new FrameworkException("Object type is invalid.");
		}
		if (!typeof(IPoolObject).IsAssignableFrom(objectType))
		{
			throw new FrameworkException($"Object type '{objectType.FullName}' is invalid.");
		}
		return HasObjectPool(ObjectPoolUtil.GetFullName(objectType, id));
	}

	public bool HasObjectPool(ObjPoolTypeGroupKey fullName)
	{
		return m_ObjectPools.ContainsKey(fullName);
	}

	public bool HasObjectPool(Predicate<ObjectPoolBase> condition)
	{
		if (condition == null)
		{
			throw new FrameworkException("Condition is invalid.");
		}
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			if (condition(objectPool.Value))
			{
				return true;
			}
		}
		return false;
	}

	public ObjectPool<T> GetObjectPool<T>(int id) where T : class, IPoolObject, new()
	{
		return (ObjectPool<T>)GetObjectPool(ObjectPoolUtil.GetFullName<T>(id));
	}

	public ObjectPoolBase GetObjectPool(Type objectType, int id)
	{
		if (objectType == null)
		{
			throw new FrameworkException("Object type is invalid.");
		}
		if (!typeof(IPoolObject).IsAssignableFrom(objectType))
		{
			throw new FrameworkException($"Object type '{objectType.FullName}' is invalid.");
		}
		return GetObjectPool(ObjectPoolUtil.GetFullName(objectType, id));
	}

	public ObjectPoolBase GetObjectPool(ObjPoolTypeGroupKey fullName)
	{
		if (m_ObjectPools.TryGetValue(fullName, out var value))
		{
			return value;
		}
		return null;
	}

	public ObjectPoolBase GetObjectPool(Predicate<ObjectPoolBase> condition)
	{
		if (condition == null)
		{
			throw new FrameworkException("Condition is invalid.");
		}
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			if (condition(objectPool.Value))
			{
				return objectPool.Value;
			}
		}
		return null;
	}

	public ObjectPoolBase[] GetObjectPools(Predicate<ObjectPoolBase> condition)
	{
		if (condition == null)
		{
			throw new FrameworkException("Condition is invalid.");
		}
		List<ObjectPoolBase> list = new List<ObjectPoolBase>();
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			if (condition(objectPool.Value))
			{
				list.Add(objectPool.Value);
			}
		}
		return list.ToArray();
	}

	public void GetObjectPools(Predicate<ObjectPoolBase> condition, List<ObjectPoolBase> results)
	{
		if (condition == null)
		{
			throw new FrameworkException("Condition is invalid.");
		}
		if (results == null)
		{
			throw new FrameworkException("Results is invalid.");
		}
		results.Clear();
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			if (condition(objectPool.Value))
			{
				results.Add(objectPool.Value);
			}
		}
	}

	public ObjectPoolBase[] GetAllObjectPools()
	{
		int num = 0;
		ObjectPoolBase[] array = new ObjectPoolBase[m_ObjectPools.Count];
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			array[num++] = objectPool.Value;
		}
		return array;
	}

	public void GetAllObjectPools(List<ObjectPoolBase> results)
	{
		if (results == null)
		{
			throw new FrameworkException("Results is invalid.");
		}
		results.Clear();
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			results.Add(objectPool.Value);
		}
	}

	public ObjectPoolBase CreateObjectPool(Type objectType, int id, float expireTime)
	{
		return CreateObjectPool(objectType, id, m_DefaultAutoReleaseInterval, m_DefaultSpecificResCapacity, m_DefaultTotalCapacity, expireTime);
	}

	public bool DestroyObjectPool<T>(int id) where T : IPoolObject
	{
		return InternalDestroyObjectPool(ObjectPoolUtil.GetFullName<T>(id));
	}

	public bool DestroyObjectPool(Type objectType, int id)
	{
		if (objectType == null)
		{
			throw new FrameworkException("Object type is invalid.");
		}
		if (!typeof(IPoolObject).IsAssignableFrom(objectType))
		{
			throw new FrameworkException($"Object type '{objectType.FullName}' is invalid.");
		}
		return InternalDestroyObjectPool(ObjectPoolUtil.GetFullName(objectType, id));
	}

	public bool DestroyObjectPool(ObjectPoolBase pool)
	{
		if (pool == null)
		{
			throw new FrameworkException("pool is null.");
		}
		if (!typeof(IPoolObject).IsAssignableFrom(pool.ObjectType))
		{
			throw new FrameworkException($"Object type '{pool.ObjectType.FullName}' is invalid.");
		}
		return InternalDestroyObjectPool(ObjectPoolUtil.GetFullName(pool.ObjectType, pool.Id));
	}

	public void Release()
	{
		ObjectPoolBase[] allObjectPools = GetAllObjectPools();
		for (int i = 0; i < allObjectPools.Length; i++)
		{
			allObjectPools[i].Release();
		}
	}

	public void ForceReleaseAll()
	{
		ObjectPoolBase[] allObjectPools = GetAllObjectPools();
		for (int i = 0; i < allObjectPools.Length; i++)
		{
			allObjectPools[i].ForceReleaseAll();
		}
	}

	public ObjectPool<T> CreateObjectPool<T>(int id, float autoReleaseInterval, int specificResCapacity, int totalCapacity, float expireTime) where T : class, IPoolObject, new()
	{
		if (HasObjectPool<T>(id))
		{
			throw new FrameworkException($"Already exist object pool '{ObjectPoolUtil.GetFullName<T>(id)}'.");
		}
		ObjectPool<T> objectPool = new ObjectPool<T>(id, autoReleaseInterval, specificResCapacity, totalCapacity, expireTime);
		m_ObjectPools.Add(ObjectPoolUtil.GetFullName<T>(id), objectPool);
		return objectPool;
	}

	public ObjectPoolBase CreateObjectPool(Type objectType, int id, float autoReleaseInterval, int specificResCapacity, int totalCapacity, float expireTime)
	{
		if (objectType == null)
		{
			throw new FrameworkException("Object type is invalid.");
		}
		if (!typeof(IPoolObject).IsAssignableFrom(objectType))
		{
			throw new FrameworkException($"Object type '{objectType.FullName}' is invalid.");
		}
		if (HasObjectPool(objectType, id))
		{
			throw new FrameworkException($"Already exist object pool '{ObjectPoolUtil.GetFullName(objectType, id)}'.");
		}
		ObjectPoolBase objectPoolBase = (ObjectPoolBase)Activator.CreateInstance(typeof(ObjectPool<>).MakeGenericType(objectType), id, autoReleaseInterval, specificResCapacity, totalCapacity, expireTime);
		m_ObjectPools.Add(ObjectPoolUtil.GetFullName(objectType, id), objectPoolBase);
		return objectPoolBase;
	}

	private bool InternalDestroyObjectPool(ObjPoolTypeGroupKey fullName)
	{
		if (m_ObjectPools.TryGetValue(fullName, out var value))
		{
			value.Dispose();
			return m_ObjectPools.Remove(fullName);
		}
		return false;
	}

	protected override void OnShutdown()
	{
		if (m_ObjectPools == null)
		{
			return;
		}
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
		foreach (KeyValuePair<ObjPoolTypeGroupKey, ObjectPoolBase> objectPool in m_ObjectPools)
		{
			objectPool.Value.Dispose();
		}
		m_ObjectPools.Clear();
	}
}
