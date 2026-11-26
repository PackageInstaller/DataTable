using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

public class CacheQueue<T> : ICacheCollection, IDisposable where T : class
{
	private struct CacheItem
	{
		public T Value;

		public float time;
	}

	private readonly Queue<CacheItem> m_CacheItems;

	private int m_MaxSize;

	private Action<T> m_ActionOnDestroy;

	private bool m_CollectionCheck;

	private readonly float m_CacheDur;

	public int Count => ((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Count;

	public string name { get; }

	public CacheGCOccludeMask cacheGCOccludeMask { get; set; }

	public int count => Count;

	public CacheHealth health
	{
		get
		{
			int num = ((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Count;
			if (num >= m_MaxSize / 2)
			{
				if (num >= m_MaxSize)
				{
					if (num >= m_MaxSize * 2)
					{
						return CacheHealth.Bad;
					}
					return CacheHealth.Critical;
				}
				return CacheHealth.Normal;
			}
			return CacheHealth.Good;
		}
	}

	public int weakRefCount => 0;

	public CacheQueue(string collectionName, Action<T> onDestroy, int maxSize = 1000, int defaultCapacity = 10, float cacheDur = 20f, bool collectionCheck = true, bool __forbidAutoGC = false)
	{
		name = collectionName;
		m_CacheItems = (Queue<CacheItem>)(object)new Queue<CacheQueue<CacheItem>.CacheItem>(defaultCapacity);
		m_MaxSize = Mathf.Max(1, maxSize);
		m_ActionOnDestroy = onDestroy;
		m_CacheDur = Mathf.Max(1f, cacheDur);
		m_CollectionCheck = collectionCheck;
		if (!__forbidAutoGC)
		{
			CacheCollectionMgr.me._AddCollection(this);
		}
	}

	~CacheQueue()
	{
		if (m_CacheItems != null)
		{
			_ = ((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Count;
			_ = 0;
		}
		((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Clear();
		m_ActionOnDestroy = null;
	}

	public T Dequeue()
	{
		if (((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Count > 0)
		{
			return ((CacheItem)((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Dequeue()).Value;
		}
		return null;
	}

	public void Enqueue(T element)
	{
		if (element != null)
		{
			if (((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Count >= m_MaxSize)
			{
				DestroyItem(((CacheItem)((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Dequeue()).Value);
			}
			((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Enqueue((CacheQueue<CacheItem>.CacheItem)new CacheItem
			{
				Value = element,
				time = CacheCollectionMgr.me.runningTime
			});
		}
	}

	public unsafe void Clear()
	{
		CacheItem cacheItem = default;
		while (((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).TryDequeue(ref *(CacheQueue<CacheItem>.CacheItem*)(&cacheItem)))
		{
			DestroyItem(cacheItem.Value);
		}
	}

	void ICacheCollection.GC(CacheGCDeep deep)
	{
		if (Count <= 0)
		{
			return;
		}
		switch (health)
		{
		case CacheHealth.Critical:
			deep = CacheGCDeep.Deepest;
			break;
		case CacheHealth.Bad:
			if (deep == CacheGCDeep.Normal)
			{
				deep = CacheGCDeep.Deep;
			}
			break;
		}
		float cacheDur = m_CacheDur;
		cacheDur = deep switch
		{
			CacheGCDeep.Deepest => cacheDur * 0.5f, 
			CacheGCDeep.Deep => cacheDur * 0.25f, 
			_ => cacheDur, 
		};
		while (((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Count > 0)
		{
			CacheItem cacheItem = (CacheItem)((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Peek();
			if (!(CacheCollectionMgr.me.runningTime < cacheDur + cacheItem.time))
			{
				((Queue<CacheQueue<CacheItem>.CacheItem>)(object)m_CacheItems).Dequeue();
				DestroyItem(cacheItem.Value);
				continue;
			}
			break;
		}
	}

	void ICacheCollection.SetWeakReference(bool traceForever)
	{
	}

	public void Dispose()
	{
		Clear();
		m_ActionOnDestroy = null;
		CacheCollectionMgr.me._RemoveCollection(this);
	}

	private void DestroyItem(T item)
	{
		try
		{
			m_ActionOnDestroy?.Invoke(item);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex, ELogModule.CommonPool);
		}
	}
}
