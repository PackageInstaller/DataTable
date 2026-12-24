namespace YIUIFramework
{
	public class ObjCache<T>
	{
		private Stack<T> m_pool;

		protected Func<T> m_createCallback;

		public ObjCache(Func<T> createCallback, int capacity = 0)
		{
			m_pool = ((capacity > 0) ? new Stack<T>(capacity) : new Stack<T>());
			m_createCallback = createCallback;
		}

		public T Get()
		{
			if (m_pool.Count <= 0)
			{
				return m_createCallback();
			}
			return m_pool.Pop();
		}

		public void Put(T value)
		{
			m_pool.Push(value);
		}

		public void Clear(bool disposeItem = false)
		{
			if (disposeItem)
			{
				foreach (T item in m_pool)
				{
					if (item is IDisposer disposer)
					{
						disposer.Dispose();
					}
					else if (item is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			m_pool.Clear();
		}

		public void Clear(Action<T> disposeAction)
		{
			while (m_pool.Count >= 1)
			{
				disposeAction?.Invoke(m_pool.Pop());
			}
			m_pool.Clear();
		}
	}
}
