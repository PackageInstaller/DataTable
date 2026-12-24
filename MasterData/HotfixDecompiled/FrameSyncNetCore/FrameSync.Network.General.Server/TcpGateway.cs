namespace FrameSync.Network.General.Server
{
	public class TcpGateway : IGateway
	{
		public static int SessionActiveTimeout = 5;

		private MapList<long, TcpSession> m_mapSession;

		private bool m_IsRunning = false;

		private ISessionListener m_listener;

		private int m_port;

		private bool m_waitReStart = false;

		private const int BACKLOG = 500;

		private Socket m_socket = null;

		private readonly SocketAsyncEventArgs m_saeAccept = null;

		private SocketAsyncEventArgsPool m_saePool;

		private static long m_lastSessionId = 0L;

		private int m_lastClearSessionTime = 0;

		public TcpGateway(int port, ISessionListener listener)
		{
			Debuger.Log("port:{0}", port);
			m_saePool = new SocketAsyncEventArgsPool(NetDefine.PacketBufferSize, 10000);
			m_saeAccept = new SocketAsyncEventArgs();
			m_saeAccept.Completed += OnAcceptCompleted;
			m_port = port;
			m_listener = listener;
			m_mapSession = new MapList<long, TcpSession>();
			Start();
		}

		public void Clean()
		{
			Debuger.Log();
			m_mapSession.Clear();
			Close();
		}

		public void Dump()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<long, TcpSession> dictionary = m_mapSession.AsDictionary();
			int num = 0;
			foreach (KeyValuePair<long, TcpSession> item in dictionary)
			{
				num++;
				ISession value = item.Value;
				stringBuilder.AppendLine("\t" + num + "." + value.ToString());
			}
			Debuger.LogWarning("\nGateway Sessions ({0}):\n{1}", m_mapSession.Count, stringBuilder);
		}

		private uint NewSessionID()
		{
			return (uint)Interlocked.Increment(ref m_lastSessionId);
		}

		public void Start()
		{
			Debuger.LogWarning("");
			m_waitReStart = false;
			m_IsRunning = true;
			if (m_socket == null)
			{
				m_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				m_socket.Bind(new IPEndPoint(IPAddress.Any, m_port));
				m_socket.Listen(500);
				AcceptAsync();
			}
		}

		private void AcceptAsync()
		{
			if (m_socket == null)
			{
				return;
			}
			bool flag = true;
			try
			{
				flag = m_socket.AcceptAsync(m_saeAccept);
			}
			catch (Exception ex)
			{
				Debuger.LogError(ex.Message);
			}
			if (!flag)
			{
				ThreadPool.QueueUserWorkItem((object _) =>
				{
					OnAcceptCompleted(this, m_saeAccept);
				});
			}
		}

		private void OnAcceptCompleted(object sender, SocketAsyncEventArgs e)
		{
			Socket socket = null;
			if (e.SocketError == SocketError.Success)
			{
				socket = e.AcceptSocket;
			}
			e.AcceptSocket = null;
			if (socket != null)
			{
				uint sid = NewSessionID();
				TcpSession tcpSession = new TcpSession(sid, m_saePool, m_listener);
				tcpSession.Active(socket);
				lock (m_mapSession)
				{
					m_mapSession.Add(tcpSession.Id, tcpSession);
				}
			}
			AcceptAsync();
		}

		private void Close()
		{
			Debuger.LogWarning("");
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
		}

		private void ReStart()
		{
			Debuger.LogWarning("");
			Close();
			m_waitReStart = true;
		}

		public ISession GetSession(long sid)
		{
			ISession result = null;
			lock (m_mapSession)
			{
				result = m_mapSession[sid];
			}
			return result;
		}

		public void Tick()
		{
			if (m_IsRunning)
			{
				lock (m_mapSession)
				{
					int num = (int)TimeUtils.GetTotalMillisecondsSince1970();
					if (num - m_lastClearSessionTime > SessionActiveTimeout * 1000 / 2)
					{
						m_lastClearSessionTime = num;
						ClearNoActiveSession();
					}
					List<TcpSession> list = m_mapSession.AsList();
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						list[i].Tick(num);
					}
					return;
				}
			}
			if (m_waitReStart)
			{
				Start();
			}
		}

		private void ClearNoActiveSession()
		{
			List<TcpSession> list = m_mapSession.AsList();
			Dictionary<long, TcpSession> dictionary = m_mapSession.AsDictionary();
			int count = list.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				TcpSession tcpSession = list[num];
				if (!tcpSession.IsActived)
				{
					list.RemoveAt(num);
					dictionary.Remove(tcpSession.Id);
					tcpSession.Clean();
				}
			}
		}
	}
}
