namespace YIUIFramework
{
	public class TypePool<T> where T : IPoolable, new()
	{
		public Stack<T> pool = new Stack<T>();

		public static TypePool<T> Instance { get; set; } = new TypePool<T>();

		public T Allocate()
		{
			if (pool.Count <= 0)
			{
				return new T();
			}
			T result = pool.Pop();
			result.IsRecycled = false;
			return result;
		}

		public void Recycle(T obj)
		{
			obj.OnRecycled();
			pool.Push(obj);
			obj.IsRecycled = true;
		}

		public void Clear()
		{
			pool.Clear();
		}
	}
}
