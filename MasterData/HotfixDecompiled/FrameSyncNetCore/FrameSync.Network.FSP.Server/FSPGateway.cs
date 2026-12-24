namespace FrameSync.Network.FSP.Server
{
	public class FSPGateway : ILogTag
	{
		public static int SessionActiveTimeout = 5;

		private MapList<uint, FSPSession> m_mapSession;

		private bool m_IsRunning = false;

		private int m_port;

		private Socket m_socket = null;

		private SocketAsyncEventArgs m_saeReceive = null;

		private NetBufferWriter m_bufferReceive = null;

		private SocketAsyncEventArgsPool m_pool;

		private static long m_lastSessionId = 0L;

		private int m_lastClearSessionTime = 0;

		public string LOG_TAG { get; protected set; }

		public IPEndPoint LocalEndPoint { get; private set; }

		private uint NewSessionID()
		{
			return (uint)Interlocked.Increment(ref m_lastSessionId);
		}

		public FSPGateway(SocketAsyncEventArgsPool pool, int port)
		{
			LOG_TAG = "FSPGateway<" + port + ">";
			this.Log("port:{0}", port);
			m_bufferReceive = new NetBufferWriter();
			m_pool = pool;
			m_port = port;
			m_mapSession = new MapList<uint, FSPSession>();
		}

		public void Clean()
		{
			this.Log();
			Stop();
		}

		private void CleanReceive()
		{
			this.Log();
			if (m_saeReceive != null)
			{
				m_saeReceive.Completed -= OnReceiveCompleted;
				m_pool.Release(m_saeReceive);
				m_saeReceive = null;
			}
		}

		public void Dump()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<uint, FSPSession> dictionary = m_mapSession.AsDictionary();
			int num = 0;
			foreach (KeyValuePair<uint, FSPSession> item in dictionary)
			{
				num++;
				FSPSession value = item.Value;
				stringBuilder.AppendLine("\t" + num + "." + value.ToString());
			}
			Debuger.LogWarning("\nGateway Sessions ({0}):\n{1}", m_mapSession.Count, stringBuilder);
		}

		public void Start()
		{
			this.LogWarning("");
			m_IsRunning = true;
			if (m_socket == null)
			{
				m_socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				m_socket.Bind(new IPEndPoint(IPAddress.Any, m_port));
				LocalEndPoint = m_socket.LocalEndPoint as IPEndPoint;
				m_port = LocalEndPoint.Port;
				m_saeReceive = m_pool.Acquire();
				m_saeReceive.Completed += OnReceiveCompleted;
				m_saeReceive.RemoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
				ReceiveAsync();
			}
		}

		public void Stop()
		{
			Debuger.LogWarning("");
			m_mapSession.Clear();
			m_IsRunning = false;
			if (m_socket != null)
			{
				try
				{
					m_socket.Shutdown(SocketShutdown.Both);
				}
				catch (Exception ex)
				{
					Debuger.LogWarning(ex.Message + ex.StackTrace);
				}
				m_socket.Close();
				m_socket = null;
			}
			CleanReceive();
		}

		internal FSPSession AddSession(uint sid = 0u)
		{
			lock (m_mapSession)
			{
				if (sid == 0)
				{
					sid = NewSessionID();
				}
				else if (m_mapSession.ContainsKey(sid))
				{
					Debuger.LogError("Sid已经存在了：{0}", sid);
					return null;
				}
				Debuger.Log("SID = " + sid);
				FSPSession fSPSession = new FSPSession(sid, m_pool);
				m_mapSession.Add(sid, fSPSession);
				return fSPSession;
			}
		}

		private void ReceiveAsync()
		{
			if (m_socket == null)
			{
				return;
			}
			bool flag = true;
			try
			{
				flag = m_socket.ReceiveFromAsync(m_saeReceive);
			}
			catch (Exception ex)
			{
				Debuger.LogError(ex.Message);
			}
			if (!flag)
			{
				ThreadPool.QueueUserWorkItem((object _) =>
				{
					OnReceiveCompleted(this, m_saeReceive);
				});
			}
		}

		private void OnReceiveCompleted(object sender, SocketAsyncEventArgs e)
		{
			if (e.SocketError != SocketError.Success)
			{
				this.LogWarning(e.SocketError.ToString());
			}
			else if (e.BytesTransferred == 0)
			{
				this.LogWarning("收到的数据长度为0");
			}
			else
			{
				m_bufferReceive.Attach(e.Buffer, e.BytesTransferred);
				m_bufferReceive.Position = 4;
				uint num = m_bufferReceive.ReadUShort();
				FSPSession fSPSession = m_mapSession[num];
				if (fSPSession == null)
				{
					Debuger.LogWarning(" 收到一个未知的SID = {0}", num);
				}
				else
				{
					if (NetDebuger.EnableLog)
					{
						Debuger.Log("SID={0}, IP={1}, Size={2}, Buffer={3}", fSPSession.Id, e.RemoteEndPoint, m_bufferReceive.Length, m_bufferReceive.ToHexString());
					}
					fSPSession.Active(m_socket, (IPEndPoint)e.RemoteEndPoint);
					fSPSession.DoReceiveInGateway(m_bufferReceive);
					if (NetDebuger.EnableLog)
					{
						Debuger.Log("SID={0}, Seq={1}, Ack={2}", fSPSession.Id, fSPSession.FSPCodec.LastRecvSeq, fSPSession.FSPCodec.LastRecvAck);
					}
				}
			}
			ReceiveAsync();
		}

		public void Tick()
		{
			if (!m_IsRunning)
			{
				return;
			}
			lock (m_mapSession)
			{
				List<FSPSession> list = m_mapSession.AsList();
				for (int i = 0; i < list.Count; i++)
				{
					list[i].Tick();
				}
				int num = (int)TimeUtils.GetTotalMillisecondsSince1970();
				if (num - m_lastClearSessionTime > SessionActiveTimeout * 1000 / 2)
				{
					m_lastClearSessionTime = num;
					ClearNoActiveSession();
				}
			}
		}

		private void ClearNoActiveSession()
		{
			List<FSPSession> list = m_mapSession.AsList();
			Dictionary<uint, FSPSession> dictionary = m_mapSession.AsDictionary();
			int count = list.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				FSPSession fSPSession = list[num];
				if (!fSPSession.IsActived)
				{
					list.RemoveAt(num);
					dictionary.Remove(fSPSession.Id);
					fSPSession.Clean();
				}
			}
		}
	}
}
