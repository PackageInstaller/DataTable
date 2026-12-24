namespace YIUIFramework
{
	public class SingleTypePool<PoolKey, T> where T : IPoolable
	{
		public Stack<T> pool = new Stack<T>();

		public Func<PoolKey, T> CreateFunc;

		private PoolKey _poolKey;

		public SingleTypePool(PoolKey poolKey)
		{
			_poolKey = poolKey;
		}

		public T Allocate()
		{
			if (pool.Count <= 0)
			{
				return CreateFunc(_poolKey);
			}
			T result = pool.Pop();
			result.IsRecycled = false;
			return result;
		}

		public void Recycle(T obj)
		{
			obj.IsRecycled = true;
			obj.OnRecycled();
			pool.Push(obj);
		}

		public void Clear()
		{
			pool.Clear();
		}
	}
}
