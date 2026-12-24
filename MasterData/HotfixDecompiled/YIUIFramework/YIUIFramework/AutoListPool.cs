namespace YIUIFramework
{
	public static class AutoListPool<T>
	{
		private class ListPool : Recycler
		{
			private List<List<T>> m_pool = new List<List<T>>(5);

			private int m_index;

			public List<T> Get()
			{
				List<T> list;
				if (m_index == m_pool.Count)
				{
					list = new List<T>();
					m_pool.Add(list);
				}
				else
				{
					list = m_pool[m_index];
				}
				m_index++;
				Dirty = true;
				AutoListPool.g_dirty = true;
				list.Clear();
				return list;
			}

			public override void Recycle()
			{
				if (m_index != 0)
				{
					for (int i = 0; i < m_pool.Count; i++)
					{
						m_pool[i].Clear();
					}
					m_index = 0;
					Dirty = false;
				}
			}
		}

		private static ListPool g_pool;

		static AutoListPool()
		{
			g_pool = new ListPool();
			AutoListPool.g_recyclers.Add(g_pool);
		}

		public static List<T> Get()
		{
			return g_pool.Get();
		}
	}
}
