namespace FrameSync.Network.General.Client
{
	public class UdpConnection : IConnection, ILogTag
	{
		private int m_actived = 0;

		private Socket m_socket;

		private SocketAsyncEventArgsPool m_pool;

		private List<IPEndPoint> m_listRemoteEndPoint;

		private int m_currRemoteEndPointIndex = -1;

		private int m_localPort;

		private SocketAsyncEventArgs m_saeSend = null;

		private NetPacket m_currSendingPacket = null;

		private Queue<NetPacket> m_queueSend;

		private NetBufferWriter m_bufferSend;

		private int m_sending = 0;

		private SocketAsyncEventArgs m_saeReceive = null;

		private Queue<NetMessage> m_queueReceive;

		private NetBufferWriter m_bufferReceive;

		public string LOG_TAG { get; protected set; }

		public Signal<IConnection, int, string> onSendError { get; private set; }

		public Signal<IConnection, int, string> onReceiveError { get; private set; }

		public Signal<IConnection, int, string> onServerError { get; private set; }

		public Signal<NetMessage> onReceive { get; private set; }

		public uint Id { get; protected set; }

		public IPEndPoint LocalEndPoint { get; private set; }

		public IPEndPoint RemoteEndPoint { get; private set; }

		public ushort Ping { get; set; }

		public bool IsActived => Thread.VolatileRead(ref m_actived) == 1;

		public UdpConnection(int localPort, SocketAsyncEventArgsPool pool)
		{
			LOG_TAG = "UdpConnection[" + 0 + "," + localPort + "]";
			this.Log("connId:{0}, localPort:{1}", 0, localPort);
			onReceive = new Signal<NetMessage>();
			onSendError = new Signal<IConnection, int, string>();
			onReceiveError = new Signal<IConnection, int, string>();
			onServerError = new Signal<IConnection, int, string>();
			m_listRemoteEndPoint = new List<IPEndPoint>();
			m_currRemoteEndPointIndex = -1;
			m_pool = new SocketAsyncEventArgsPool(NetDefine.PacketBufferSize, 0);
			m_queueSend = new Queue<NetPacket>();
			m_bufferSend = new NetBufferWriter(new byte[0]);
			m_queueReceive = new Queue<NetMessage>();
			m_bufferReceive = new NetBufferWriter(new byte[NetDefine.ReceiveBufferMinSize]);
			m_localPort = localPort;
		}

		public void Clean()
		{
			this.Log();
			onReceive.RemoveAllListeners();
			onReceiveError.RemoveAllListeners();
			onSendError.RemoveAllListeners();
			onServerError.RemoveAllListeners();
			Close();
		}

		private void CleanSend()
		{
			this.Log();
			m_currSendingPacket = null;
			if (m_saeSend != null)
			{
				m_saeSend.Completed -= OnSendCompleted;
				m_pool.Release(m_saeSend);
				m_saeSend = null;
			}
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

		public void Close()
		{
			this.Log();
			m_actived = 0;
			if (m_socket != null)
			{
				try
				{
					m_socket.Shutdown(SocketShutdown.Both);
				}
				catch (Exception ex)
				{
					this.LogWarning(ex.Message);
				}
				m_socket.Close();
				m_socket = null;
			}
			CleanSend();
			CleanReceive();
		}

		private void TryReconnect()
		{
			this.Log();
			if (!IsActived)
			{
				m_currRemoteEndPointIndex++;
				m_currRemoteEndPointIndex %= m_listRemoteEndPoint.Count;
				ConnectInternal(m_listRemoteEndPoint[m_currRemoteEndPointIndex]);
			}
			else
			{
				this.LogWarning("当前连接还在，不能重连！");
			}
		}

		private void ConnectInternal(IPEndPoint remoteEndPoint)
		{
			this.Log();
			Socket socket = new Socket(remoteEndPoint.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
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
			ThreadPool.QueueUserWorkItem((object _) =>
			{
				OnConnectCompleted(null, e);
			});
		}

		private void OnConnectCompleted(object sender, SocketAsyncEventArgs e)
		{
			this.LogVerbose(e.SocketError.ToString());
			Socket socket = e.UserToken as Socket;
			SocketError socketError = e.SocketError;
			e.UserToken = null;
			e.Completed -= OnConnectCompleted;
			e.Dispose();
			Active(socket, (IPEndPoint)e.RemoteEndPoint);
			LOG_TAG = "UdpConnection[" + Id + "," + LocalEndPoint.Port + "]";
			this.LogVerbose("连接成功！");
		}

		public void Active(Socket socket, IPEndPoint remoteEndPoint)
		{
			if (Interlocked.CompareExchange(ref m_actived, 1, 0) == 0)
			{
				m_socket = socket;
				socket.ReceiveBufferSize = NetDefine.SocketBufferSize;
				socket.SendBufferSize = NetDefine.SocketBufferSize;
				RemoteEndPoint = remoteEndPoint;
				LocalEndPoint = (IPEndPoint)socket.LocalEndPoint;
				m_saeSend = m_pool.Acquire();
				m_saeSend.Completed += OnSendCompleted;
				m_saeSend.RemoteEndPoint = remoteEndPoint;
				m_saeReceive = m_pool.Acquire();
				m_saeReceive.Completed += OnReceiveCompleted;
				m_saeReceive.RemoteEndPoint = remoteEndPoint;
				BeginSend();
				BeginReceive();
			}
		}

		public bool Send(NetMessage msg)
		{
			this.LogVerbose();
			msg.head.sid = Id;
			m_bufferSend.Attach(new byte[msg.Length], 0);
			msg.Serialize(m_bufferSend);
			NetPacket item = new NetPacket(m_bufferSend.GetBytes());
			lock (m_queueSend)
			{
				m_queueSend.Enqueue(item);
			}
			if (m_sending == 0 && m_actived == 1 && m_currSendingPacket == null)
			{
				lock (m_queueSend)
				{
					if (m_queueSend.Count > 0)
					{
						m_currSendingPacket = m_queueSend.Dequeue();
						SendInternal(m_saeSend);
					}
				}
			}
			return true;
		}

		protected void BeginSend()
		{
			TrySendNext();
		}

		private void TrySendNext()
		{
			this.LogVerbose();
			if (m_sending != 0 || m_currSendingPacket != null)
			{
				return;
			}
			lock (m_queueSend)
			{
				if (m_queueSend.Count > 0)
				{
					m_currSendingPacket = m_queueSend.Dequeue();
					SendInternal(m_saeSend);
				}
			}
		}

		private void SendInternal(SocketAsyncEventArgs e)
		{
			this.LogVerbose(e.SocketError.ToString());
			m_sending = 1;
			NetPacket currSendingPacket = m_currSendingPacket;
			int count = Math.Min(currSendingPacket.Bytes.Length - currSendingPacket.SentSize, e.Buffer.Length);
			bool flag = false;
			try
			{
				Buffer.BlockCopy(currSendingPacket.Bytes, currSendingPacket.SentSize, e.Buffer, 0, count);
				e.SetBuffer(0, count);
				flag = m_socket.SendToAsync(e);
			}
			catch (Exception ex)
			{
				this.LogWarning("发送数据出错：{0}", ex.Message);
				onSendError.InvokeSafe(this, -1, ex.Message);
			}
			if (!flag)
			{
				ThreadPool.QueueUserWorkItem((object _) =>
				{
					OnSendCompleted(this, e);
				});
			}
		}

		private void OnSendCompleted(object sender, SocketAsyncEventArgs e)
		{
			this.LogVerbose(e.SocketError.ToString());
			if (e.SocketError != SocketError.Success)
			{
				this.LogWarning("发送失败！{0}", e.SocketError);
				onSendError.InvokeSafe(this, -1, e.SocketError.ToString());
				m_currSendingPacket = null;
				m_sending = 0;
				TrySendNext();
				return;
			}
			NetPacket currSendingPacket = m_currSendingPacket;
			currSendingPacket.SentSize += e.BytesTransferred;
			if (e.Offset + e.BytesTransferred < e.Count)
			{
				bool flag = true;
				try
				{
					e.SetBuffer(e.Offset + e.BytesTransferred, e.Count - e.BytesTransferred - e.Offset);
					flag = m_socket.SendAsync(e);
				}
				catch (Exception ex)
				{
					this.LogWarning("发送数据出错：{0}", ex.Message);
					onSendError.InvokeSafe(this, -1, ex.Message);
				}
				if (!flag)
				{
					ThreadPool.QueueUserWorkItem((object _) =>
					{
						OnSendCompleted(this, e);
					});
				}
			}
			else if (!currSendingPacket.IsSent)
			{
				SendInternal(e);
			}
			else
			{
				m_currSendingPacket = null;
				m_sending = 0;
				TrySendNext();
			}
		}

		protected void BeginReceive()
		{
			ReceiveInternal();
		}

		private void ReceiveInternal()
		{
			this.LogVerbose();
			bool flag = false;
			try
			{
				flag = m_socket.ReceiveFromAsync(m_saeReceive);
			}
			catch (Exception ex)
			{
				this.LogWarning("接收数据出错：{0}", ex.Message);
				onReceiveError.InvokeSafe(this, -1, ex.Message);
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
			this.LogVerbose(e.SocketError.ToString());
			if (e.SocketError != SocketError.Success)
			{
				this.LogWarning("接收出错！{0}", e.SocketError);
				onReceiveError.InvokeSafe(this, 1, e.SocketError.ToString());
				ReceiveInternal();
				return;
			}
			if (e.BytesTransferred < 1)
			{
				this.LogWarning("接收出错！{0}", e.SocketError);
				onReceiveError.InvokeSafe(this, 1, e.SocketError.ToString());
				ReceiveInternal();
				return;
			}
			m_bufferReceive.Attach(e.Buffer, e.BytesTransferred);
			NetMessage netMessage = new NetMessage();
			if (netMessage.Deserialize(m_bufferReceive))
			{
				lock (m_queueReceive)
				{
					m_queueReceive.Enqueue(netMessage);
				}
			}
			else
			{
				this.LogError("反序列化失败！");
				onReceiveError.InvokeSafe(this, 5, "反序列化失败");
			}
			ReceiveInternal();
		}

		private NetMessage Receive()
		{
			NetMessage netMessage = null;
			lock (m_queueReceive)
			{
				if (m_queueReceive.Count > 0)
				{
					return m_queueReceive.Dequeue();
				}
			}
			return null;
		}

		public void Tick()
		{
			for (NetMessage netMessage = Receive(); netMessage != null; netMessage = Receive())
			{
				if (netMessage.head.cmd == 0)
				{
					NetErrorMessage netErrorMessage = PBSerializer.NDeserialize<NetErrorMessage>(netMessage.content);
					this.LogWarning("服务器返回错误:{0},{1}", netErrorMessage.code, netErrorMessage.info);
					HandleServerError(netErrorMessage.code);
					onServerError.InvokeSafe(this, netErrorMessage.code, netErrorMessage.info);
				}
				else
				{
					if (Id != netMessage.head.sid)
					{
						Id = netMessage.head.sid;
						LOG_TAG = "UdpConnection[" + Id + "," + m_localPort + "]";
						this.LogWarning("SessionId发生变化：{0}", Id);
					}
					onReceive.InvokeSafe(netMessage);
				}
			}
		}

		private void HandleServerError(int errcode)
		{
			if (errcode == 4)
			{
				Id = 0u;
				LOG_TAG = "UdpConnection[" + Id + "," + m_localPort + "]";
				this.LogWarning("SessionId发生变化：{0}", Id);
			}
		}
	}
}
