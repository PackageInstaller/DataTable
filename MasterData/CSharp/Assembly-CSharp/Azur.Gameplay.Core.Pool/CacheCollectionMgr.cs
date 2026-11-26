using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

public class CacheCollectionMgr
{
	private static CacheCollectionMgr _instance;

	private readonly List<WeakReference<ICacheCollection>> _cacheList;

	private int _scanIdx;

	private readonly CacheGCOccludeMask _cacheGCOccludeMask;

	private bool _debugTraceWeakRefForever;

	public CacheGCDeep? simulateGCDeep;

	public static CacheCollectionMgr me => _instance ?? (_instance = new CacheCollectionMgr());

	public float runningTime { get; private set; }

	public int cacheCollectionCount => _cacheList.Count;

	public int cacheObjectCount
	{
		get
		{
			int num = 0;
			foreach (WeakReference<ICacheCollection> cache in _cacheList)
			{
				num += (cache.TryGetTarget(out var target) ? target.count : 0);
			}
			return num;
		}
	}

	public int cacheObjectWeakRefCount
	{
		get
		{
			int num = 0;
			foreach (WeakReference<ICacheCollection> cache in _cacheList)
			{
				num += (cache.TryGetTarget(out var target) ? target.weakRefCount : 0);
			}
			return num;
		}
	}

	public bool debugDisableUpdate { get; set; }

	public bool debugTraceWeakRefForever
	{
		get
		{
			return _debugTraceWeakRefForever;
		}
		set
		{
			if (_debugTraceWeakRefForever == value)
			{
				return;
			}
			_debugTraceWeakRefForever = value;
			foreach (WeakReference<ICacheCollection> cache in _cacheList)
			{
				if (cache.TryGetTarget(out var target))
				{
					target.SetWeakReference(value);
				}
			}
		}
	}

	private CacheCollectionMgr()
	{
		_cacheList = new List<WeakReference<ICacheCollection>>();
		_scanIdx = 0;
		_cacheGCOccludeMask = CacheGCOccludeMask.None;
		_cacheGCOccludeMask |= CacheGCOccludeMask.Standalone;
	}

	internal void Init()
	{
		UpdateSource.AddUpdateEventHandler(_Update, "CacheCollectionMgr");
	}

	internal void _AddCollection(ICacheCollection c)
	{
		_cacheList.Add(new WeakReference<ICacheCollection>(c));
	}

	internal void _RemoveCollection(ICacheCollection c)
	{
		int num = _cacheList.FindIndex((WeakReference<ICacheCollection> r) => r.TryGetTarget(out var target) && target == c);
		if (num >= 0)
		{
			_cacheList.RemoveAt(num);
		}
	}

	private void _Update()
	{
		runningTime = Time.time;
		if (debugDisableUpdate || _cacheList.Count == 0)
		{
			return;
		}
		CacheGCDeep cacheGCDeep = simulateGCDeep ?? _SuggestGCDeep();
		int num = cacheGCDeep switch
		{
			CacheGCDeep.Deepest => _cacheList.Count, 
			CacheGCDeep.Deep => Mathf.Max(1, _cacheList.Count / 5), 
			_ => Mathf.Max(1, _cacheList.Count / 200), 
		};
		while (num-- > 0 && _cacheList.Count > 0)
		{
			if (_scanIdx >= _cacheList.Count)
			{
				_scanIdx = 0;
			}
			if (!_cacheList.get_Item(_scanIdx).TryGetTarget(out var target))
			{
				_cacheList.RemoveAt(_scanIdx);
				continue;
			}
			_scanIdx++;
			if ((target.cacheGCOccludeMask & _cacheGCOccludeMask) == 0)
			{
				target.GC(cacheGCDeep);
			}
		}
	}

	private CacheGCDeep _SuggestGCDeep()
	{
		return CacheGCDeep.Normal;
	}

	public void GMClear()
	{
		foreach (WeakReference<ICacheCollection> cache in _cacheList)
		{
			if (cache.TryGetTarget(out var target))
			{
				target.Clear();
			}
		}
	}
}
