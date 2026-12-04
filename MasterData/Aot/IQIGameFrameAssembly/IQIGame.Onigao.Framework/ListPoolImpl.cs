using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class ListPoolImpl<T>
{
	private readonly Stack<List<T>> pool = new Stack<List<T>>();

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

	public ListPoolImpl(int poolSize = 20)
	{
		_poolSize = poolSize;
	}

	public List<T> Get()
	{
		if (pool.Count > 0)
		{
			return pool.Pop();
		}
		return new List<T>();
	}

	public void Put(List<T> list)
	{
		if (list == null)
		{
			LogGame.LogError("ListPool Put list is null");
			return;
		}
		list.Clear();
		if (pool.Count < _poolSize)
		{
			pool.Push(list);
		}
	}

	public void Clear()
	{
		pool.Clear();
	}
}
