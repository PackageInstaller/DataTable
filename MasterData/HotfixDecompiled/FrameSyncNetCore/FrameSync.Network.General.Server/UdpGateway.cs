namespace FrameSync.Network.General.Server
{
	public class UdpGateway : IGateway, ILogTag
	{
		public static int SessionActiveTimeout = 5;

		private MapList<uint, UdpSession> m_mapSession;

		private bool m_IsRunning = false;

		private ISessionListener m_listener;

		private int m_port;

		private Socket m_socket = null;

		private SocketAsyncEventArgs m_saeReceive = null;

		private NetBufferWriter m_bufferReceive = null;

		private SocketAsyncEventArgsPool m_pool;

		private static long m_lastSessionId = 0L;

		private int m_lastClearSessionTime = 0;

		public string LOG_TAG { get; protected set; }

		public IPEndPoint LocalEndPoint { get; private set; }

		public UdpGateway(int port, ISessionListener listener)
		{
			LOG_TAG = "UdpGateway<" + port + ">";
			this.Log("port:{0}", port);
			m_bufferReceive = new NetBufferWriter();
			m_pool = new SocketAsyncEventArgsPool(NetDefine.PacketBufferSize, 10000);
			m_port = port;
			m_listener = listener;
			m_mapSession = new MapList<uint, UdpSession>();
			Start();
		}

		public void Clean()
		{
			this.Log();
			m_mapSession.Clear();
			Close();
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
			Dictionary<uint, UdpSession> dictionary = m_mapSession.AsDictionary();
			int num = 0;
			foreach (KeyValuePair<uint, UdpSession> item in dictionary)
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
			this.Log(e.SocketError.ToString());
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
				NetMessage netMessage = new NetMessage();
				if (netMessage.Deserialize(m_bufferReceive))
				{
					lock (m_mapSession)
					{
						UdpSession udpSession = null;
						if (netMessage.head.sid == 0)
						{
							udpSession = new UdpSession(NewSessionID(), m_pool, m_listener);
							m_mapSession.Add(udpSession.Id, udpSession);
						}
						else
						{
							udpSession = m_mapSession[netMessage.head.sid];
							if (udpSession == null)
							{
								udpSession = new UdpSession(NewSessionID(), m_pool, m_listener);
								m_mapSession.Add(udpSession.Id, udpSession);
							}
						}
						if (udpSession != null)
						{
							udpSession.Active(m_socket, (IPEndPoint)e.RemoteEndPoint);
							udpSession.DoReceiveInGateway(netMessage);
						}
						else
						{
							Debuger.LogWarning("无效的包! sid:{0}", netMessage.head.sid);
							UdpSession.ReturnErrorMessage(m_socket, (IPEndPoint)e.RemoteEndPoint, NetErrorCode.SessionExpire, "Session Expired!");
						}
					}
				}
				else
				{
					Debuger.LogError("反序列化失败！");
				}
			}
			ReceiveAsync();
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
			CleanReceive();
		}

		public void Tick()
		{
			if (!m_IsRunning)
			{
				return;
			}
			lock (m_mapSession)
			{
				int num = (int)TimeUtils.GetTotalMillisecondsSince1970();
				if (num - m_lastClearSessionTime > SessionActiveTimeout * 1000 / 2)
				{
					m_lastClearSessionTime = num;
					ClearNoActiveSession();
				}
				List<UdpSession> list = m_mapSession.AsList();
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					list[i].Tick(num);
				}
			}
		}

		private void ClearNoActiveSession()
		{
			List<UdpSession> list = m_mapSession.AsList();
			Dictionary<uint, UdpSession> dictionary = m_mapSession.AsDictionary();
			int count = list.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				UdpSession udpSession = list[num];
				if (!udpSession.IsActived)
				{
					list.RemoveAt(num);
					dictionary.Remove(udpSession.Id);
					udpSession.Clean();
				}
			}
		}
	}
}
