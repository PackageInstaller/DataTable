using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public static class ListPool<T>
{
	private static readonly ListPoolImpl<T> _pool = new ListPoolImpl<T>(50);

	public static List<T> Get()
	{
		return _pool.Get();
	}

	public static void Put(List<T> list)
	{
		_pool.Put(list);
	}

	public static void Clear()
	{
		_pool.Clear();
	}
}
