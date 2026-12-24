namespace VGame.Core.Pool
{
	public static class StackPool<T>
	{
		private static readonly ObjectPool<Stack<T>> s_StackPool = new ObjectPool<Stack<T>>(null, (Stack<T> l) =>
		{
			l.Clear();
		});

		public static Stack<T> Get()
		{
			return s_StackPool.Get();
		}

		public static PooledObject<Stack<T>> Get(out Stack<T> v)
		{
			return s_StackPool.Get(out v);
		}

		public static void Release(Stack<T> toRelease)
		{
			s_StackPool.Release(toRelease);
		}

		public static void Clear()
		{
			s_StackPool.Clear();
		}

		public static string GetDebugInfo()
		{
			return s_StackPool.GetDebugInfo();
		}
	}
}
