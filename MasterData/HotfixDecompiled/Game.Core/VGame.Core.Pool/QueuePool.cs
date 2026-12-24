namespace VGame.Core.Pool
{
	public static class QueuePool<T>
	{
		private static readonly ObjectPool<Queue<T>> s_QueuePool = new ObjectPool<Queue<T>>(null, (Queue<T> l) =>
		{
			l.Clear();
		});

		public static Queue<T> Get()
		{
			return s_QueuePool.Get();
		}

		public static PooledObject<Queue<T>> Get(out Queue<T> v)
		{
			return s_QueuePool.Get(out v);
		}

		public static void Release(Queue<T> toRelease)
		{
			s_QueuePool.Release(toRelease);
		}

		public static void Clear()
		{
			s_QueuePool.Clear();
		}

		public static string GetDebugInfo()
		{
			return s_QueuePool.GetDebugInfo();
		}
	}
}
