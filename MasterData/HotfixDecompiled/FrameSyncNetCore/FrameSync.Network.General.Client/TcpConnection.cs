namespace FrameSync.Network.General.Client
{
	public class TcpConnection : TcpConnectionBase, IConnection
	{
		private List<IPEndPoint> m_listRemoteEndPoint;

		private int m_currRemoteEndPointIndex = -1;

		private int m_localPort;

		private int m_maxReconnCnt = 0;

		private int m_curReconnIndex = 0;

		public Signal<IConnection> onConnecting { get; private set; }

		public Signal<IConnection> onConnectSuccess { get; private set; }

		public Signal<IConnection, int> onConnectError { get; private set; }

		public Signal<IConnection> onDisconnected { get; private set; }

		public Signal<IConnection, int, string> onSendError { get; private set; }

		public Signal<IConnection> onSendSuccess { get; private set; }

		public Signal<IConnection, int, string> onReceiveError { get; private set; }

		public Signal<IConnection, int, string> onServerError { get; private set; }

		public Signal<NetMessage> onReceive { get; private set; }

		public TcpConnection(int localPort, SocketAsyncEventArgsPool pool, int maxReconnCnt = 0)
			: base(pool)
		{
			LOG_TAG = "TcpConnection[" + 0 + "," + localPort + "]";
			this.Log("connId:{0}, localPort:{1}, maxReconnCnt", 0, localPort, maxReconnCnt);
			m_maxReconnCnt = maxReconnCnt;
			onReceive = new Signal<NetMessage>();
			onConnectSuccess = new Signal<IConnection>();
			onConnectError = new Signal<IConnection, int>();
			onDisconnected = new Signal<IConnection>();
			onSendSuccess = new Signal<IConnection>();
			onSendError = new Signal<IConnection, int, string>();
			onConnecting = new Signal<IConnection>();
			onReceiveError = new Signal<IConnection, int, string>();
			onServerError = new Signal<IConnection, int, string>();
			m_listRemoteEndPoint = new List<IPEndPoint>();
			m_currRemoteEndPointIndex = -1;
			m_localPort = localPort;
		}

		public override void Clean()
		{
			base.Clean();
			onReceive.RemoveAllListeners();
			onConnectSuccess.RemoveAllListeners();
			onConnectError.RemoveAllListeners();
			onDisconnected.RemoveAllListeners();
			onSendSuccess.RemoveAllListeners();
			onSendError.RemoveAllListeners();
			onConnecting.RemoveAllListeners();
			onReceiveError.RemoveAllListeners();
			onServerError.RemoveAllListeners();
			m_listRemoteEndPoint.Clear();
			GC.SuppressFinalize(this);
		}

		public void Connect(string remoteIP, int remotePort)
		{
			this.Log("{0}:{1}", remoteIP, remotePort);
			IPAddress address = null;
			if (!IPAddress.TryParse(remoteIP, out address))
			{
				this.LogError("无法解析为有效的IPAddress:{0}", remoteIP);
				return;
			}
			m_listRemoteEndPoint.Clear();
			m_listRemoteEndPoint.Add(new IPEndPoint(address, remotePort));
			m_currRemoteEndPointIndex = 0;
			ConnectInternal(m_listRemoteEndPoint[m_currRemoteEndPointIndex]);
		}

		public void Connect(IPEndPoint[] listRemoteEndPoint)
		{
			if (listRemoteEndPoint.Length == 0)
			{
				this.LogError("参数错误：listRemoteEndPoint.Length = 0");
				return;
			}
			m_listRemoteEndPoint.Clear();
			m_listRemoteEndPoint.AddRange(listRemoteEndPoint);
			m_currRemoteEndPointIndex = 0;
			ConnectInternal(m_listRemoteEndPoint[m_currRemoteEndPointIndex]);
		}

		private void TryReconnect()
		{
			this.Log();
			if (!IsActived)
			{
				if (m_maxReconnCnt == 0 || m_curReconnIndex < m_maxReconnCnt)
				{
					m_curReconnIndex++;
					if (m_listRemoteEndPoint.Count > 0)
					{
						m_currRemoteEndPointIndex++;
						m_currRemoteEndPointIndex %= m_listRemoteEndPoint.Count;
						ConnectInternal(m_listRemoteEndPoint[m_currRemoteEndPointIndex]);
					}
				}
				else
				{
					onConnectError.Invoke(this, 6);
				}
			}
			else
			{
				this.LogWarning("当前连接还在，不能重连！");
			}
		}

		private void ConnectInternal(IPEndPoint remoteEndPoint)
		{
			this.Log();
			onConnecting.Invoke(this);
			Socket socket = new Socket(remoteEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, m_localPort);
			try
			{
				socket.Bind(iPEndPoint);
			}
			catch (Exception)
			{
				this.LogWarning("指定的Port无法绑定:{0}", iPEndPoint);
			}
			SocketAsyncEventArgs e = new SocketAsyncEventArgs();
			e.UserToken = socket;
			e.RemoteEndPoint = remoteEndPoint;
			e.Completed += OnConnectCompleted;
			bool flag = false;
			try
			{
				flag = socket.ConnectAsync(e);
			}
			catch (Exception ex2)
			{
				this.LogWarning(ex2.Message);
			}
			if (!flag)
			{
				ThreadPool.QueueUserWorkItem((object _) =>
				{
					OnConnectCompleted(null, e);
				});
			}
		}

		private void OnConnectCompleted(object sender, SocketAsyncEventArgs e)
		{
			this.Log(e.SocketError.ToString());
			Socket socket = e.UserToken as Socket;
			SocketError socketError = e.SocketError;
			e.UserToken = null;
			e.Completed -= OnConnectCompleted;
			e.Dispose();
			if (socketError != SocketError.Success)
			{
				socket.Close();
				this.LogWarning("连接失败：{0}", socketError);
				OnConnectError((int)socketError);
				return;
			}
			Active(socket);
			LOG_TAG = "TcpConnection[" + Id + "," + LocalEndPoint.Port + "]";
			this.Log("连接成功！");
			onConnectSuccess.Invoke(this);
		}

		private void OnConnectError(int errcode)
		{
			this.LogWarning(errcode.ToString());
			onConnectError.Invoke(this, errcode);
			ThreadPool.QueueUserWorkItem((object _) =>
			{
				TryReconnect();
			});
		}

		protected override void OnDisconnected()
		{
			base.OnDisconnected();
			onDisconnected.Invoke(this);
		}

		protected override void OnSendError(int errcode, string info)
		{
			this.LogWarning("{0}:{1}", errcode, info);
			onSendError.Invoke(this, errcode, info);
		}

		protected override void OnSendSuccess()
		{
			onSendSuccess.Invoke(this);
		}

		protected override void OnReceiveError(int errcode, string info)
		{
			this.LogWarning("{0}:{1}", errcode, info);
			onReceiveError.Invoke(this, errcode, info);
		}

		public void Tick()
		{
			for (NetMessage netMessage = Receive(); netMessage != null; netMessage = Receive())
			{
				if (Id != netMessage.head.sid)
				{
					Id = netMessage.head.sid;
					LOG_TAG = "TcpConnection[" + Id + "," + m_localPort + "]";
					this.LogWarning("SessionId发生变化：{0}", Id);
				}
				onReceive.Invoke(netMessage);
			}
		}
	}
}
