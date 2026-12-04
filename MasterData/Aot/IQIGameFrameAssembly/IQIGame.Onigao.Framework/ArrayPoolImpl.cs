using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class ArrayPoolImpl<T>
{
	private readonly Stack<T[]> pool = new Stack<T[]>();

	private int _arrLength;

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

	public ArrayPoolImpl(int arrLength, int poolSize = 20)
	{
		_arrLength = arrLength;
		_poolSize = poolSize;
	}

	public T[] Get()
	{
		if (pool.Count > 0)
		{
			return pool.Pop();
		}
		return new T[_arrLength];
	}

	public void Put(T[] list)
	{
		if (list == null)
		{
			LogGame.LogError("ListPool Put list is null");
			return;
		}
		Array.Clear(list, 0, _arrLength);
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
