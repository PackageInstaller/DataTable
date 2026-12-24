namespace YIUIFramework
{
	public class HashSetPool<T>
	{
		private static Stack<HashSet<T>> g_pool = new Stack<HashSet<T>>(5);

		public static HashSet<T> Get()
		{
			lock (g_pool)
			{
				return (g_pool.Count == 0) ? new HashSet<T>() : g_pool.Pop();
			}
		}

		public static HashSet<T> Get(T[] initData)
		{
			HashSet<T> hashSet = Get();
			for (int i = 0; i < initData.Length; i++)
			{
				hashSet.Add(initData[i]);
			}
			return hashSet;
		}

		public static HashSet<T> Get(IList<T> initData)
		{
			HashSet<T> hashSet = Get();
			for (int i = 0; i < initData.Count; i++)
			{
				hashSet.Add(initData[i]);
			}
			return hashSet;
		}

		public static void Put(HashSet<T> list)
		{
			list.Clear();
			lock (g_pool)
			{
				g_pool.Push(list);
			}
		}
	}
}
