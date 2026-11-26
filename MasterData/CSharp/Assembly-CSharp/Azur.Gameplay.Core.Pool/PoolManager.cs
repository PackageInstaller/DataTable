using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

public class PoolManager
{
	private HashSet<IManagedPool> _commonPools;

	private HashSet<WeakReference<IManagedPool>> _weakPoolReferences;

	private float _lastClearTime;

	public static PoolManager Instance { get; private set; }

	private void Ctor()
	{
		_commonPools = new HashSet<IManagedPool>();
		_weakPoolReferences = new HashSet<WeakReference<IManagedPool>>();
	}

	public static PoolManager CreateInstance()
	{
		if (Instance == null)
		{
			Instance = new PoolManager();
			Instance.Ctor();
		}
		return Instance;
	}

	public void Init()
	{
		LogicUpdateCtrl.Instance.AddLogicUpdate(OnUpdate);
		Instance._lastClearTime = Time.time;
	}

	private void OnUpdate(UpdateMonitor monitor)
	{
		float time = Time.time;
		if (time - _lastClearTime > 20f)
		{
			foreach (IManagedPool commonPool in _commonPools)
			{
				commonPool?.AutoCheck(time);
			}
			List<WeakReference<IManagedPool>> list = null;
			foreach (WeakReference<IManagedPool> weakPoolReference in _weakPoolReferences)
			{
				if (weakPoolReference.TryGetTarget(out var target))
				{
					target.AutoCheck(time);
					continue;
				}
				if (list == null)
				{
					list = new List<WeakReference<IManagedPool>>();
				}
				list.Add(weakPoolReference);
			}
			if (list != null)
			{
				foreach (WeakReference<IManagedPool> item in list)
				{
					_weakPoolReferences.Remove(item);
				}
			}
		}
		monitor.complete = true;
	}

	internal void AddCommonPool(IManagedPool managedPool)
	{
		managedPool.GetCacheTypeHash();
		if (!_commonPools.Add(managedPool))
		{
			throw new Exception("CommonPool 冲突！");
		}
	}

	internal void AddPoolWeakRef(IManagedPool pool)
	{
		_weakPoolReferences.Add(new WeakReference<IManagedPool>(pool));
	}

	internal void RemovePoolWeakRef(IManagedPool pool)
	{
		foreach (WeakReference<IManagedPool> weakPoolReference in _weakPoolReferences)
		{
			if (weakPoolReference.TryGetTarget(out var target) && target == pool)
			{
				_weakPoolReferences.Remove(weakPoolReference);
				break;
			}
		}
	}

	public T FastGet<T>() where T : class, new()
	{
		if (CommonPool<T>.Instance == null)
		{
			CommonPool<T>.CreateInstance(new PoolSetting
			{
				maxCacheCount = 5,
				minKeepCount = 0,
				releaseInternal = 10f
			});
		}
		return CommonPool<T>.Instance.Get();
	}

	public void FastRecycle<T>(T obj) where T : class, new()
	{
		if (obj != null)
		{
			if (CommonPool<T>.Instance == null)
			{
				MJLog.LogError("[PoolManager] {0}:{1}|{2} Type Mismatch , or recycled a non-pooled element", "FastRecycle", typeof(T), obj.GetType());
			}
			else
			{
				CommonPool<T>.Instance.Recycle(obj);
			}
		}
	}

	public void ReleaseAllPools()
	{
		float time = Time.time;
		foreach (IManagedPool commonPool in _commonPools)
		{
			commonPool.Set2MinCount(time);
		}
		foreach (WeakReference<IManagedPool> weakPoolReference in _weakPoolReferences)
		{
			if (weakPoolReference.TryGetTarget(out var target))
			{
				target.Set2MinCount(time);
			}
		}
	}

	public void ClearAllCache()
	{
		foreach (IManagedPool commonPool in _commonPools)
		{
			commonPool.ReleaseAll();
		}
		foreach (WeakReference<IManagedPool> weakPoolReference in _weakPoolReferences)
		{
			if (weakPoolReference.TryGetTarget(out var target))
			{
				target.ReleaseAll();
			}
		}
	}
}
