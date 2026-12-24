namespace YIUIFramework
{
	public class MultipleTypePool<PoolKey, T> where T : class, IPoolable
	{
		private Dictionary<PoolKey, SingleTypePool<PoolKey, T>> multiplePool = new Dictionary<PoolKey, SingleTypePool<PoolKey, T>>();

		public static MultipleTypePool<PoolKey, T> Instance = new MultipleTypePool<PoolKey, T>();

		public T Allocate(PoolKey poolKey)
		{
			if (!multiplePool.ContainsKey(poolKey))
			{
				multiplePool[poolKey] = new SingleTypePool<PoolKey, T>(poolKey);
				multiplePool[poolKey].CreateFunc = HandleQueryCommon<PoolKey, T>.CreateNew;
			}
			return multiplePool[poolKey].Allocate();
		}

		public bool Recycle(T t, PoolKey poolKey)
		{
			if (t == null || t.IsRecycled)
			{
				return false;
			}
			if (!multiplePool.ContainsKey(poolKey))
			{
				multiplePool[poolKey] = new SingleTypePool<PoolKey, T>(poolKey);
			}
			multiplePool[poolKey].Recycle(t);
			return true;
		}

		public void Clear()
		{
			foreach (SingleTypePool<PoolKey, T> value in multiplePool.Values)
			{
				value.Clear();
			}
			multiplePool.Clear();
		}
	}
}
