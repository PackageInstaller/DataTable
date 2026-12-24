namespace VGame.Core.Pool
{
	public static class ListPool<T>
	{
		private static readonly ObjectPool<List<T>> s_ListPool = new ObjectPool<List<T>>(null, (List<T> l) =>
		{
			l?.Clear();
		});

		public static List<T> Get()
		{
			return s_ListPool.Get();
		}

		public static PooledObject<List<T>> Get(out List<T> v)
		{
			return s_ListPool.Get(out v);
		}

		public static void Release(List<T> toRelease)
		{
			s_ListPool.Release(toRelease);
		}

		public static void Clear()
		{
			s_ListPool.Clear();
		}

		public static string GetDebugInfo()
		{
			return s_ListPool.GetDebugInfo();
		}
	}
}
