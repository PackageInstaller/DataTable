namespace YIUIFramework
{
	public class ObjCache<In, Out>
	{
		private Stack<Out> m_pool;

		protected Func<In, Out> m_createCallback;

		public ObjCache(Func<In, Out> createCallback, int capacity = 0)
		{
			m_pool = ((capacity > 0) ? new Stack<Out>(capacity) : new Stack<Out>());
			m_createCallback = createCallback;
		}

		public Out Get(In k)
		{
			if (m_pool.Count <= 0)
			{
				return m_createCallback(k);
			}
			return m_pool.Pop();
		}

		public void Put(Out value)
		{
			m_pool.Push(value);
		}

		public void Clear(bool disposeItem = false)
		{
			if (disposeItem)
			{
				foreach (Out item in m_pool)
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

		public void Clear(Action<Out> disposeAction)
		{
			while (m_pool.Count >= 1)
			{
				disposeAction?.Invoke(m_pool.Pop());
			}
			m_pool.Clear();
		}
	}
}
