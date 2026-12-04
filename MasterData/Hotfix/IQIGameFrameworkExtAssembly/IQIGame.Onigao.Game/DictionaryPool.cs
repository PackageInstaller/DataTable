using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public static class DictionaryPool<K, V>
{
	private static readonly DictionaryPoolImpl<K, V> pool = new DictionaryPoolImpl<K, V>(50);

	public static Dictionary<K, V> Get()
	{
		return pool.Get();
	}

	public static void Put(Dictionary<K, V> obj)
	{
		pool.Put(obj);
	}

	public static void Clear()
	{
		pool.Clear();
	}
}
