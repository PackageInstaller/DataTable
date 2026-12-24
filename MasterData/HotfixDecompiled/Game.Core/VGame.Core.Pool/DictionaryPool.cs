namespace VGame.Core.Pool
{
	public static class DictionaryPool<T, K>
	{
		private static readonly ObjectPool<Dictionary<T, K>> s_DictPool = new ObjectPool<Dictionary<T, K>>(null, (Dictionary<T, K> l) =>
		{
			l.Clear();
		});

		public static Dictionary<T, K> Get()
		{
			return s_DictPool.Get();
		}

		public static PooledObject<Dictionary<T, K>> Get(out Dictionary<T, K> v)
		{
			return s_DictPool.Get(out v);
		}

		public static void Release(Dictionary<T, K> toRelease)
		{
			s_DictPool.Release(toRelease);
		}

		public static void Clear()
		{
			s_DictPool.Clear();
		}

		public static string GetDebugInfo()
		{
			return s_DictPool.GetDebugInfo();
		}
	}
}
