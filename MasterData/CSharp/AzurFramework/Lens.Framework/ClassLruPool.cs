using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.Collection;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Framework;

public class ClassLruPool
{
	public struct TypePool
	{
		public Type type;

		public Func<object> createFunc;

		public SharedList<int> cacheList;

		public uint usingCount;

		public uint freeCount;

		public uint newCount;

		public uint discardCount;

		public int maxCacheInPool;

		public uint currentIndex;

		public uint usingPeak;

		public uint cachePeak;

		public uint repeatFreeCount;

		public int cacheCount => cacheList?.Count ?? 0;

		public uint getCount => currentIndex;

		public int errorCount => (int)(newCount - usingCount - discardCount - cacheCount);

		public int gcWithoutFreeCount => 0;
	}

	public const int EXPECTED_MAX_CACHE = 35000;

	public const int DEFAULT_MAX_CACHE = 12000;

	public const int DEFAULT_MIN_CACHE = 1000;

	public const int AUTO_RELEASE_MAX_CACHE = 10000;

	public const int DEFAULT_MAX_CACHE_OF_ONE_TYPE = 1200;

	public const int DEFAULT_TYPE_NUMBER = 1500;

	public bool enableAutoRelease;

	public float autoReleaseTriggerTime = 4f;

	public int autoReleaseNumber = 200;

	public int autoReleaseMaxCache = 10000;

	private float m_AutoReleaseTimer;

	public float storePercent = 1f;

	private SharedListPool<int> m_FreeListPool;

	private SharedListPool<object> m_ObjectsQueuePool;

	private SharedList<object> m_ObjectsQueue;

	private Dictionary<Type, int> m_TypesMap;

	private TypePool[] m_Pools;

	private int m_CurTypeCount;

	private int m_MaxCache;

	public int totalTypesCount => m_CurTypeCount;

	public int totalCache => m_ObjectsQueue.Count;

	public int maxCache
	{
		get
		{
			return m_MaxCache;
		}
		set
		{
			if (value < 1000)
			{
				MJLog.LogError("Cant set maxCache={0}! MaxCache must be >= {1}", value, 1000);
				return;
			}
			if (value < totalCache)
			{
				Clear(totalCache - value);
			}
			else if (value > m_FreeListPool.capacity)
			{
				m_FreeListPool.capacity = value;
				m_ObjectsQueuePool.capacity = value;
			}
			m_MaxCache = value;
		}
	}

	public ClassLruPool(int maxCache = 12000)
	{
		maxCache = Math.Max(maxCache, 1000);
		m_FreeListPool = new SharedListPool<int>(maxCache);
		m_ObjectsQueuePool = new SharedListPool<object>(maxCache);
		m_ObjectsQueue = m_ObjectsQueuePool.GetList();
		m_TypesMap = new Dictionary<Type, int>(1500);
		m_Pools = new TypePool[1500];
		m_MaxCache = maxCache;
	}

	public T Get<T>() where T : class, IClass
	{
		return Get(typeof(T)) as T;
	}

	public IClass Get(Type type)
	{
		if (type == null || !typeof(IClass).IsAssignableFrom(type))
		{
			return null;
		}
		return GetFromPool(ref GetPool(type));
	}

	public void Free(IClass obj)
	{
		if (obj != null)
		{
			obj.OnReset();
			ref TypePool pool = ref GetPool(obj.GetType());
			if (pool.cacheCount >= Math.Max(1200, pool.maxCacheInPool))
			{
				RemoveOneInPool(ref pool);
			}
			else if (totalCache >= m_MaxCache)
			{
				RemoveOneOldestCache();
			}
			FreeToPool(ref pool, obj);
		}
	}

	public void SetMaxCacheInPool(Type type, int maxCacheInPool, Func<object> createFunc = null)
	{
		SetMaxCacheInPool(ref GetPool(type), maxCacheInPool, createFunc);
	}

	public void RegisterCreateFunc(Type type, Func<object> createFunc)
	{
		SetCreateFuncInPool(ref GetPool(type), createFunc);
	}

	public void Store(Type type, int maxCacheInPool, Func<object> createFunc = null)
	{
		if (type == null || !typeof(IClass).IsAssignableFrom(type))
		{
			MJLog.LogError("[ClassManager] Stored type {0} is not IClass", type);
			return;
		}
		ref TypePool pool = ref GetPool(type);
		SetMaxCacheInPool(ref pool, maxCacheInPool, createFunc);
		Store(ref pool, maxCacheInPool);
	}

	public void AutoRelease()
	{
		if (!enableAutoRelease)
		{
			return;
		}
		if (totalCache <= autoReleaseMaxCache)
		{
			m_AutoReleaseTimer = 0f;
			return;
		}
		m_AutoReleaseTimer += Time.time;
		if (m_AutoReleaseTimer >= autoReleaseTriggerTime)
		{
			m_AutoReleaseTimer = 0f;
			int discardNum = Math.Min(totalCache - autoReleaseMaxCache, autoReleaseNumber);
			Clear(discardNum);
		}
	}

	public void Clear()
	{
		for (int i = 0; i < m_CurTypeCount; i++)
		{
			ref TypePool reference = ref m_Pools[i];
			reference.discardCount += (uint)reference.cacheList.Count;
			reference.cacheList.Clear();
		}
		m_ObjectsQueue.Clear();
	}

	public void Clear(int discardNum)
	{
		discardNum = Math.Min(discardNum, totalCache);
		for (int i = 0; i < discardNum; i++)
		{
			RemoveOneOldestCache();
		}
	}

	public void Dispose()
	{
	}

	private ref TypePool GetPool(Type type)
	{
		if (m_TypesMap.TryGetValue(type, out var value))
		{
			return ref m_Pools[value];
		}
		if (m_CurTypeCount >= m_Pools.Length)
		{
			TypePool[] array = new TypePool[Math.Max(m_Pools.Length * 2, 1500)];
			Array.Copy(m_Pools, array, m_Pools.Length);
			m_Pools = array;
		}
		value = m_CurTypeCount++;
		ref TypePool reference = ref m_Pools[value];
		InitTypePool(ref reference, type);
		m_TypesMap.set_Item(type, value);
		return ref reference;
	}

	private void RemoveOneOldestCache()
	{
		if (m_ObjectsQueue.Count > 0)
		{
			object obj = m_ObjectsQueue.get_Item(0);
			if (m_TypesMap.TryGetValue(obj.GetType(), out var value))
			{
				RemoveOneInPool(ref m_Pools[value]);
				return;
			}
			MJLog.LogError("[ClassManager] Logic error in ClassManager! RemoveOneCache {0}", obj.GetType().FullName);
			m_ObjectsQueue.Dequeue();
		}
	}

	public void LogToStream(StreamWriter writer)
	{
		writer.WriteLine("Type,Using Count,Cache Count,Using Peak,Cache Peak,Get Count,Free Count,Max Cache,New Count,Discard Count,Gc without Free,Repeat Free");
		ClassPoolsInfo classPoolsInfo = default;
		for (int i = 0; i < m_CurTypeCount; i++)
		{
			ref TypePool reference = ref m_Pools[i];
			writer.Write('"');
			writer.Write(reference.type.FullName);
			writer.Write('"');
			writer.Write(',');
			writer.Write(reference.usingCount);
			writer.Write(',');
			writer.Write(reference.cacheCount);
			writer.Write(',');
			writer.Write(reference.usingPeak);
			writer.Write(',');
			writer.Write(reference.cachePeak);
			writer.Write(',');
			writer.Write(reference.getCount);
			writer.Write(',');
			writer.Write(reference.freeCount);
			writer.Write(',');
			writer.Write(reference.maxCacheInPool);
			writer.Write(',');
			writer.Write(reference.newCount);
			writer.Write(',');
			writer.Write(reference.discardCount);
			writer.Write(',');
			writer.Write(reference.gcWithoutFreeCount);
			writer.Write(',');
			writer.Write(reference.repeatFreeCount);
			writer.WriteLine();
			classPoolsInfo.AddPool(ref reference);
		}
		writer.WriteLine($"Total,{classPoolsInfo.usingCount},{classPoolsInfo.cacheSumCount},{classPoolsInfo.usingPeak},{classPoolsInfo.cachePeak},{classPoolsInfo.getCount},{classPoolsInfo.freeCount},{classPoolsInfo.maxCacheInPool},{classPoolsInfo.newCount},{classPoolsInfo.discardCount},{classPoolsInfo.gcWithoutFreeCount},{classPoolsInfo.repeatFreeCount}");
	}

	public ClassPoolsInfo GetSumInfo()
	{
		ClassPoolsInfo result = default;
		for (int i = 0; i < m_CurTypeCount; i++)
		{
			result.AddPool(ref m_Pools[i]);
		}
		result.cacheCount = m_ObjectsQueue.Count;
		result.maxCacheCount = maxCache;
		result.poolsCount = m_CurTypeCount;
		return result;
	}

	private void InitTypePool(ref TypePool pool, Type type)
	{
		pool.type = type;
		pool.cacheList = m_FreeListPool.GetList();
	}

	private IClass GetFromPool(ref TypePool pool)
	{
		object obj;
		if (pool.cacheList.Count > 0)
		{
			int key = pool.cacheList.Dequeue();
			obj = m_ObjectsQueue.UnsafeGetByKey(key);
			m_ObjectsQueue.UnsafeRemoveByKey(key);
		}
		else if (pool.createFunc != null)
		{
			obj = pool.createFunc();
			pool.newCount++;
		}
		else
		{
			obj = Activator.CreateInstance(pool.type);
			pool.newCount++;
		}
		IClass obj2 = obj as IClass;
		if (obj2 != null && obj.GetType() == pool.type)
		{
			obj2.objIndex = ++pool.currentIndex;
			obj2.version++;
			pool.usingCount++;
			if (pool.usingCount > pool.usingPeak)
			{
				pool.usingPeak = pool.usingCount;
			}
		}
		else
		{
			obj2 = null;
			MJLog.LogError("[ClassManager] Get {0} but return {1}!", pool.type.FullName, obj?.GetType().FullName ?? "null");
		}
		return obj2;
	}

	private void RemoveOneInPool(ref TypePool pool)
	{
		if (pool.cacheList.Count > 0)
		{
			int key = pool.cacheList.Dequeue();
			m_ObjectsQueue.UnsafeRemoveByKey(key);
			pool.discardCount++;
		}
		else
		{
			MJLog.LogError("[ClassManager] RemoveOneInPool but pool is empty! {0}", pool.type.FullName);
		}
	}

	private void FreeToPool(ref TypePool pool, IClass obj)
	{
		if (obj.objIndex != 0)
		{
			obj.objIndex = 0u;
			obj.version++;
			pool.usingCount--;
			pool.freeCount++;
			m_ObjectsQueue.Add(obj, out var key);
			pool.cacheList.Enqueue(key);
			if (pool.cacheList.Count > pool.cachePeak)
			{
				pool.cachePeak = (uint)pool.cacheList.Count;
			}
		}
		else
		{
			pool.repeatFreeCount++;
		}
	}

	private void SetMaxCacheInPool(ref TypePool pool, int maxCacheInPool, Func<object> createFunc = null)
	{
		if (maxCacheInPool > 0)
		{
			pool.maxCacheInPool = maxCacheInPool;
		}
		if (createFunc != null)
		{
			SetCreateFuncInPool(ref pool, createFunc);
		}
	}

	private void Store(ref TypePool pool, int storeCount)
	{
		int num = (int)((float)storeCount * storePercent) - pool.cacheCount;
		if (totalCache + num > maxCache)
		{
			num = maxCache - totalCache;
		}
		for (int i = 0; i < num; i++)
		{
			object item = ((pool.createFunc == null) ? Activator.CreateInstance(pool.type) : pool.createFunc());
			pool.newCount++;
			pool.freeCount++;
			m_ObjectsQueue.Add(item, out var key);
			pool.cacheList.Enqueue(key);
			if (pool.cacheList.Count > pool.cachePeak)
			{
				pool.cachePeak = (uint)pool.cacheList.Count;
			}
		}
	}

	private void SetCreateFuncInPool(ref TypePool pool, Func<object> createFunc)
	{
		pool.createFunc = createFunc;
	}

	private void DisposePool(ref TypePool pool)
	{
	}
}
