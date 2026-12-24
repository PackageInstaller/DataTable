namespace FrameSync.Network.Core
{
	public class SocketAsyncEventArgsPool
	{
		private readonly int m_poolSize;

		private readonly int m_packedBufferSize;

		private readonly Stack<SocketAsyncEventArgs> m_pool = new Stack<SocketAsyncEventArgs>();

		public SocketAsyncEventArgsPool(int packetBufferSize, int poolSize)
		{
			m_packedBufferSize = packetBufferSize;
			m_poolSize = poolSize;
		}

		public SocketAsyncEventArgs Acquire()
		{
			SocketAsyncEventArgs e = null;
			lock (m_pool)
			{
				if (m_pool.Count > 0)
				{
					return m_pool.Pop();
				}
			}
			e = new SocketAsyncEventArgs();
			e.SetBuffer(new byte[m_packedBufferSize], 0, m_packedBufferSize);
			return e;
		}

		public void Release(SocketAsyncEventArgs e)
		{
			lock (m_pool)
			{
				if (m_pool.Count < m_poolSize)
				{
					m_pool.Push(e);
					return;
				}
			}
			e.Dispose();
		}

		public void Clear()
		{
			lock (m_pool)
			{
				SocketAsyncEventArgs e = null;
				while (m_pool.Count > 0)
				{
					e = m_pool.Pop();
					e.Dispose();
				}
			}
		}
	}
}
