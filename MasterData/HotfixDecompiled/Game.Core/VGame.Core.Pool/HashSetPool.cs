namespace VGame.Core.Pool
{
	public static class HashSetPool<T>
	{
		private static readonly ObjectPool<HashSet<T>> s_HashSetPool = new ObjectPool<HashSet<T>>(null, (HashSet<T> l) =>
		{
			l.Clear();
		});

		public static HashSet<T> Get()
		{
			return s_HashSetPool.Get();
		}

		public static PooledObject<HashSet<T>> Get(out HashSet<T> v)
		{
			return s_HashSetPool.Get(out v);
		}

		public static void Release(HashSet<T> toRelease)
		{
			s_HashSetPool.Release(toRelease);
		}

		public static void Clear()
		{
			s_HashSetPool.Clear();
		}

		public static string GetDebugInfo()
		{
			return s_HashSetPool.GetDebugInfo();
		}
	}
}
