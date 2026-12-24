namespace YIUIFramework
{
	public class AutoRecycleObjPool<T>
	{
		private class PoolVo
		{
			public int Timeout;

			public T Value;
		}

		private Action<T> m_clearCallback;

		private Func<T> m_newCallback;

		private ITimeProvider m_timer;

		private int m_lastUpdateTime;

		private List<PoolVo> m_uses;

		private List<PoolVo> m_frees;

		public AutoRecycleObjPool(ITimeProvider timer, Func<T> newCallback, Action<T> clearCallback)
		{
			m_timer = timer;
			m_newCallback = newCallback;
			m_clearCallback = clearCallback;
			m_uses = new List<PoolVo>();
			m_frees = new List<PoolVo>();
		}

		public T Get()
		{
			Update();
			PoolVo poolVo;
			if (m_frees.Count > 0)
			{
				poolVo = m_frees.Pop();
			}
			else
			{
				poolVo = new PoolVo();
				poolVo.Value = m_newCallback();
			}
			poolVo.Timeout = m_timer.Time + 1;
			m_uses.Add(poolVo);
			return poolVo.Value;
		}

		public void Update()
		{
			int num = m_uses.Count;
			if (num < 1)
			{
				return;
			}
			int time = m_timer.Time;
			if (m_lastUpdateTime == time)
			{
				return;
			}
			m_lastUpdateTime = time;
			for (int i = 0; i < num; i++)
			{
				PoolVo poolVo = m_uses[i];
				if (time >= poolVo.Timeout)
				{
					m_uses.FastRemoveAt(i);
					m_clearCallback(poolVo.Value);
					m_frees.Add(poolVo);
					num--;
					i--;
				}
			}
		}
	}
}
