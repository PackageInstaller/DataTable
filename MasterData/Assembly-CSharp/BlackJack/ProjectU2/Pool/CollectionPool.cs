using System.Collections.Generic;

namespace BlackJack.ProjectU2.Pool;

public class CollectionPool<TCollection, TItem> where TCollection : class, ICollection<TItem>, new()
{
	internal static readonly ObjectPool<TCollection> s_pool = new ObjectPool<TCollection>(() => new TCollection(), null, (TCollection p1) =>
	{
		p1.Clear();
	});

	public static TCollection Get()
	{
		return s_pool.Get();
	}

	public static void Release(TCollection p1)
	{
		s_pool.Release(p1);
	}

	public static PooledObject<TCollection> Get(out TCollection p1)
	{
		return s_pool.Get(out p1);
	}
}
