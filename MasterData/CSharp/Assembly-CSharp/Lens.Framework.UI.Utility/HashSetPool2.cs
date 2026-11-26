using System.Collections.Generic;

namespace Lens.Framework.UI.Utility;

public static class HashSetPool2<T>
{
	private static readonly ObjectPool<HashSet<T>> s_pool = new ObjectPool<HashSet<T>>(null, (HashSet<T> l) =>
	{
		l.Clear();
	});

	public static HashSet<T> Get()
	{
		return s_pool.Get();
	}

	public static void Release(HashSet<T> toRelease)
	{
		s_pool.Release(toRelease);
	}
}
