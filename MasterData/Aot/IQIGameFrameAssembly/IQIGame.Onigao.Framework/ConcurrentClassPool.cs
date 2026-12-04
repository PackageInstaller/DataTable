using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ConcurrentClassPool<T> : ConcurrentClassPool where T : class, IConcurrentReusableClass, new()
{
	private readonly ConcurrentQueue<T> _pool = new ConcurrentQueue<T>();

	private int _maxCount;

	private volatile int _nowCount;

	private static readonly ConcurrentClassPool<T> Instance = new ConcurrentClassPool<T>();

	public static int PoolCount => Instance._nowCount;

	protected override Type PoolType => typeof(T);

	private ConcurrentClassPool()
	{
	}

	public static void Init(int maxCount)
	{
		Instance._maxCount = (int)((double)maxCount * ConcurrentClassPool.Factor);
	}

	public static T Get()
	{
		return Instance._Get();
	}

	public static void Put(T data)
	{
		Instance._Put(data);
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
			Debug.LogError($"{typeof(ConcurrentClassPool<T>)} is not Init");
			return;
		}
		if (data == null)
		{
			LogGame.LogError($"{typeof(ConcurrentClassPool<T>)} Put data is null");
			return;
		}
		try
		{
			data.OnReset();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			return;
		}
		if (Interlocked.Increment(ref _nowCount) <= _maxCount)
		{
			_pool.Enqueue(data);
			return;
		}
		Interlocked.Decrement(ref _nowCount);
		if (data is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}

	protected override void ClearPool()
	{
		_pool.Clear();
		_nowCount = 0;
	}

	protected override void PutData(IConcurrentReusableClass data)
	{
		_Put(data as T);
	}
}
public abstract class ConcurrentClassPool
{
	public static double Factor = 1.0;

	private static readonly Dictionary<Type, ConcurrentClassPool> _allPools = new Dictionary<Type, ConcurrentClassPool>();

	protected abstract Type PoolType { get; }

	protected ConcurrentClassPool()
	{
		_allPools.Add(PoolType, this);
	}

	public static void PutAutoType(IConcurrentReusableClass data)
	{
		if (data == null)
		{
			LogGame.LogError($"{typeof(ConcurrentClassPool)} PutAutoType data is null");
			return;
		}
		Type type = data.GetType();
		if (_allPools.TryGetValue(type, out var value))
		{
			value.PutData(data);
			return;
		}
		throw new Exception($"{typeof(ConcurrentClassPool)} PutAutoType pool is not exist");
	}

	public static void ClearAll()
	{
		foreach (ConcurrentClassPool value in _allPools.Values)
		{
			value.ClearPool();
		}
	}

	protected abstract void ClearPool();

	protected abstract void PutData(IConcurrentReusableClass data);
}
