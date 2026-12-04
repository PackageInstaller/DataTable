using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class DictionaryPoolImpl<TKey, TValue>
{
	private readonly Stack<Dictionary<TKey, TValue>> pool = new Stack<Dictionary<TKey, TValue>>();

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

	public DictionaryPoolImpl(int poolSize = 10)
	{
		_poolSize = poolSize;
	}

	public Dictionary<TKey, TValue> Get()
	{
		if (pool.Count > 0)
		{
			return pool.Pop();
		}
		return new Dictionary<TKey, TValue>();
	}

	public void Put(Dictionary<TKey, TValue> obj)
	{
		if (obj == null)
		{
			LogGame.LogError("DictionaryPool.Put obj is null");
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
