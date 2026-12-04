using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public static class HashSetPool<T>
{
	private static readonly HashSetPoolImpl<T> _pool = new HashSetPoolImpl<T>(50);

	public static HashSet<T> Get()
	{
		return _pool.Get();
	}

	public static void Put(HashSet<T> set)
	{
		_pool.Put(set);
	}

	public static void Clear()
	{
		_pool.Clear();
	}
}
