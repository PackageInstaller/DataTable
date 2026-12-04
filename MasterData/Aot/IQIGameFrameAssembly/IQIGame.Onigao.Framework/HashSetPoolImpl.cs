using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class HashSetPoolImpl<T>
{
	private readonly Stack<HashSet<T>> pool = new Stack<HashSet<T>>();

	private int _poolSize;

	public int PoolSize
	{
		get
		{
			return _poolSize;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException();
			}
			_poolSize = value;
		}
	}

	public HashSetPoolImpl(int poolSize = 20)
	{
		_poolSize = poolSize;
	}

	public HashSet<T> Get()
	{
		if (pool.Count > 0)
		{
			return pool.Pop();
		}
		return new HashSet<T>();
	}

	public void Put(HashSet<T> obj)
	{
		if (obj == null)
		{
			LogGame.LogError("HashSetPool.Put obj is null");
			return;
		}
		obj.Clear();
		if (pool.Count < _poolSize)
		{
			pool.Push(obj);
		}
	}

	public void Clear()
	{
		pool.Clear();
	}
}
