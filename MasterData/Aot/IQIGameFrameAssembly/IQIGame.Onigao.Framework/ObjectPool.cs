using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public sealed class ObjectPool<T> : ObjectPoolBase where T : class, IPoolObject, new()
{
	private static readonly ListPoolImpl<T> _listPool = new ListPoolImpl<T>();

	private Dictionary<string, List<T>> m_NameObjectsMap;

	private UniqueRefLinkedList<T> m_Objects;

	private float m_AutoReleaseInterval;

	private int m_SameResCapacity;

	private int m_TotalCapacity;

	private float m_ExpireTime;

	private float m_AutoReleaseTime;

	private IPoolObjectOperationHelper<T> m_OperationHelper;

	private IPoolObjectOperationHelper<T> OperationHelper
	{
		get
		{
			if (m_OperationHelper == null)
			{
				m_OperationHelper = new DefualtObjectOperationHelper<T>();
			}
			return m_OperationHelper;
		}
	}

	public override int Id { get; }

	public override Type ObjectType => typeof(T);

	public override float AutoReleaseInterval
	{
		get
		{
			return m_AutoReleaseInterval;
		}
		set
		{
			m_AutoReleaseInterval = value;
		}
	}

	public override int SameResCapacity
	{
		get
		{
			return m_SameResCapacity;
		}
		set
		{
			if (value < 0)
			{
				throw new FrameworkException("设置同类型资源最大容量失败，同类型资源最大容量不能小于0。");
			}
			if (m_SameResCapacity != value)
			{
				m_SameResCapacity = value;
				Release();
			}
		}
	}

	public override int TotalCapacity
	{
		get
		{
			return m_TotalCapacity;
		}
		set
		{
			if (value < 0)
			{
				throw new FrameworkException("设置总容量失败，总容量不能小于0。");
			}
			if (m_TotalCapacity != value)
			{
				m_TotalCapacity = value;
				Release();
			}
		}
	}

	public override float ExpireTime
	{
		get
		{
			return m_ExpireTime;
		}
		set
		{
			if (value < 0f)
			{
				throw new FrameworkException("设置过期时间失败，过期时间不能小于0。");
			}
			if (ExpireTime != value)
			{
				m_ExpireTime = value;
				Release();
			}
		}
	}

	public override ObjPoolTypeGroupKey FullName => ObjectPoolUtil.GetFullName(ObjectType, Id);

	public override int TotalCount => m_Objects.Count;

	public ObjectPool(int id, float autoReleaseInterval, int sameResCapacity, int totalCapacity, float expireTime)
	{
		Id = id;
		m_NameObjectsMap = new Dictionary<string, List<T>>();
		m_Objects = new UniqueRefLinkedList<T>();
		m_AutoReleaseInterval = autoReleaseInterval;
		m_SameResCapacity = sameResCapacity;
		m_TotalCapacity = totalCapacity;
		m_ExpireTime = expireTime;
		m_AutoReleaseTime = 0f;
	}

	public override int GetSpecificResCount(string assetName)
	{
		m_NameObjectsMap.TryGetValue(assetName, out var value);
		return value?.Count ?? 0;
	}

	public void RegisterFactory(IPoolObjectOperationHelper<T> factory)
	{
		m_OperationHelper = factory;
	}

	public override IPoolObject GetObject(string assetName)
	{
		T val = GetObjectFromPool(assetName);
		if (val == null)
		{
			val = OperationHelper.Create(assetName);
		}
		else
		{
			val.OnGetFromPool();
		}
		return val;
	}

	public void PutBack(T obj)
	{
		if (obj == null)
		{
			throw new FrameworkException("回收对象失败，对象为空");
		}
		if (obj.isLoaded && TotalCount < m_TotalCapacity && GetSpecificResCount(obj.AssetName) < SameResCapacity)
		{
			obj.OnPutBackToPool();
			PutObjIntoPool(obj);
		}
		else
		{
			DestroyObject(obj);
		}
	}

	public override void PutBackObject(IPoolObject obj)
	{
		if (!(obj is T))
		{
			throw new FrameworkException("对象类型和池子不匹配，不能放入该池。");
		}
		PutBack((T)obj);
	}

	private T GetObjectFromPool(string assetName)
	{
		T val = null;
		m_NameObjectsMap.TryGetValue(assetName, out var value);
		if (value != null && value.Count > 0)
		{
			int index = value.Count - 1;
			val = value[index];
			value.RemoveAt(index);
			m_Objects.Remove(val);
		}
		return val;
	}

	private void RemoveObjectFromPool(T obj)
	{
		m_NameObjectsMap[obj.AssetName].Remove(obj);
		m_Objects.Remove(obj);
	}

	private void PutObjIntoPool(T obj)
	{
		if (!m_NameObjectsMap.TryGetValue(obj.AssetName, out var value))
		{
			value = _listPool.Get();
			m_NameObjectsMap[obj.AssetName] = value;
		}
		value.Add(obj);
		m_Objects.AddLast(obj);
	}

	public override void Release()
	{
		m_AutoReleaseTime = 0f;
		List<T> list = _listPool.Get();
		try
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			foreach (T @object in m_Objects)
			{
				if (realtimeSinceStartup - @object.LastUseTime > m_ExpireTime)
				{
					list.Add(@object);
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			foreach (T item in list)
			{
				RemoveObjectFromPool(item);
				DestroyObject(item);
			}
		}
		finally
		{
			_listPool.Put(list);
		}
	}

	public override void ForceReleaseAll()
	{
		m_AutoReleaseTime = 0f;
		while (m_Objects.tail != null)
		{
			T obj = m_Objects.RemoveFirst();
			DestroyObject(obj);
		}
		foreach (KeyValuePair<string, List<T>> item in m_NameObjectsMap)
		{
			_listPool.Put(item.Value);
		}
		m_NameObjectsMap.Clear();
	}

	public override void OnUpdate(float deltaTime, float realElapseSeconds)
	{
		m_AutoReleaseTime += realElapseSeconds;
		if (!(m_AutoReleaseTime < m_AutoReleaseInterval))
		{
			Release();
		}
	}

	public override void Dispose()
	{
		ForceReleaseAll();
		OperationHelper.Dispose();
		m_OperationHelper = null;
	}

	private void DestroyObject(T obj)
	{
		OperationHelper.DestroyObject(obj);
	}
}
