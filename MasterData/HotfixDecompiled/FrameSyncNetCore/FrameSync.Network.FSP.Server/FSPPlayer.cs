namespace FrameSync.Network.FSP.Server
{
	internal class FSPPlayer
	{
		private uint m_id;

		private FSPSession m_Session = null;

		private int m_LastAddFrameId = 0;

		private Queue<SyncFrame> m_FrameCache = null;

		public uint Id => m_id;

		public uint Sid
		{
			get
			{
				if (m_Session != null)
				{
					return m_Session.Id;
				}
				return 0u;
			}
		}

		public FSPPlayer(uint playerId, FSPSession session)
		{
			m_id = playerId;
			m_Session = session;
			m_FrameCache = new Queue<SyncFrame>();
			m_Session.SetUDPCustomListener(OnCustomMessage);
		}

		public void Dispose()
		{
			m_Session.SetUDPCustomListener(null);
			m_Session = null;
			m_FrameCache.Clear();
		}

		private void OnCustomMessage(FSPSession session, byte[] bytes, int size)
		{
			Debuger.Log("size:{0}", size);
			m_Session.SendCustom(new byte[200], 78);
		}

		public void ClearRound()
		{
			m_FrameCache.Clear();
			m_LastAddFrameId = 0;
			if (m_Session != null)
			{
				m_Session.ClearRound();
			}
		}

		public List<ClientOperation> Receive()
		{
			if (m_Session != null)
			{
				return m_Session.Receive();
			}
			return null;
		}

		public int Send(SyncFrame frame)
		{
			if (frame != null && !m_FrameCache.Contains(frame))
			{
				m_FrameCache.Enqueue(frame);
			}
			while (m_FrameCache.Count > 0)
			{
				if (TryAddToSession(m_FrameCache.Peek()))
				{
					m_FrameCache.Dequeue();
					continue;
				}
				return -1;
			}
			return 1;
		}

		private bool TryAddToSession(SyncFrame frame)
		{
			if (frame.frameId != 0 && frame.frameId <= m_LastAddFrameId)
			{
				return true;
			}
			if (m_Session != null && m_Session.SendFSP(frame))
			{
				m_LastAddFrameId = frame.frameId;
				return true;
			}
			return false;
		}

		public bool IsLose()
		{
			return false;
		}
	}
}
