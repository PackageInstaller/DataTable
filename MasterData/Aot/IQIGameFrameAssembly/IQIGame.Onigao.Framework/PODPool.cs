using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class PODPool<T> : PODPool where T : class, IPOD, new()
{
	private readonly ConcurrentQueue<T> _pool = new ConcurrentQueue<T>();

	private int _maxCount;

	private volatile int _nowCount;

	private static readonly PODPool<T> Instance = new PODPool<T>();

	public static int PoolCount => Instance._nowCount;

	protected override Type PoolType => typeof(T);

	private PODPool()
	{
	}

	public static Func<T> Init(int maxCount)
	{
		Instance._maxCount = (int)((double)maxCount * PODPool.Factor);
		return Instance._Get;
	}

	public static T Get()
	{
		return Instance._Get();
	}

	public static void Put(T pod)
	{
		Instance._Put(pod);
	}

	public static void Clear()
	{
		Instance.ClearPool();
	}

	private T _Get()
	{
		_pool.TryDequeue(out var result);
		if (result == null)
		{
			return new T();
		}
		Interlocked.Decrement(ref _nowCount);
		return result;
	}

	private void _Put(T data)
	{
		if (_maxCount == 0)
		{
			Debug.LogError($"{typeof(PODPool<T>)} is not Init");
			return;
		}
		if (data == null)
		{
			LogGame.LogError($"{typeof(PODPool<T>)} Put data is null");
			return;
		}
		data.Clear();
		if (Interlocked.Increment(ref _nowCount) <= _maxCount)
		{
			_pool.Enqueue(data);
		}
		else
		{
			Interlocked.Decrement(ref _nowCount);
		}
	}

	protected override void ClearPool()
	{
		_pool.Clear();
		_nowCount = 0;
	}

	protected override void PutData(IPOD pod)
	{
		_Put(pod as T);
	}
}
public abstract class PODPool
{
	public static double Factor = 1.0;

	private static readonly Dictionary<Type, PODPool> _allPools = new Dictionary<Type, PODPool>();

	protected abstract Type PoolType { get; }

	protected PODPool()
	{
		_allPools.Add(PoolType, this);
	}

	public static void ClearAll()
	{
		foreach (PODPool value in _allPools.Values)
		{
			value.ClearPool();
		}
	}

	protected abstract void ClearPool();

	protected abstract void PutData(IPOD pod);
}
