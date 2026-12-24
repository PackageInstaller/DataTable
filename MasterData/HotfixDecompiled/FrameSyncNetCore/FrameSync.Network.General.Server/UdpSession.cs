namespace FrameSync.Network.General.Server
{
	public class UdpSession : ISession, ILogTag
	{
		private int m_actived = 0;

		private Socket m_socket;

		private SocketAsyncEventArgsPool m_pool;

		private ISessionListener m_listener;

		private SocketAsyncEventArgs m_saeSend = null;

		private NetPacket m_currSendingPacket = null;

		private Queue<NetPacket> m_queueSend;

		private NetBufferWriter m_bufferSend;

		private int m_sending = 0;

		private Queue<NetMessage> m_queueReceive;

		public string LOG_TAG { get; protected set; }

		public Signal<ISession, int> onSendError { get; private set; }

		public Signal<ISession, int> onReceiveError { get; private set; }

		public uint AuthToken { get; set; }

		public uint Id { get; protected set; }

		public IPEndPoint LocalEndPoint { get; private set; }

		public IPEndPoint RemoteEndPoint { get; private set; }

		public ushort Ping { get; set; }

		public bool IsActived => Thread.VolatileRead(ref m_actived) == 1;

		public UdpSession(uint sid, SocketAsyncEventArgsPool pool, ISessionListener listener)
		{
			LOG_TAG = "UdpSession[" + sid + "]";
			this.Log();
			onSendError = new Signal<ISession, int>();
			onReceiveError = new Signal<ISession, int>();
			m_pool = pool;
			m_queueSend = new Queue<NetPacket>();
			m_bufferSend = new NetBufferWriter(new byte[0]);
			m_queueReceive = new Queue<NetMessage>();
			Id = sid;
			m_listener = listener;
		}

		public override string ToString()
		{
			return "UdpSession[" + Id + "," + RemoteEndPoint.Port + "]";
		}

		public virtual void Clean()
		{
			this.Log();
			m_socket = null;
			m_actived = 0;
			CleanSend();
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

		public void Active(Socket socket, IPEndPoint remoteEndPoint)
		{
			RemoteEndPoint = remoteEndPoint;
			if (Interlocked.CompareExchange(ref m_actived, 1, 0) == 0)
			{
				m_socket = socket;
				LocalEndPoint = (IPEndPoint)socket.LocalEndPoint;
				m_saeSend = m_pool.Acquire();
				m_saeSend.Completed += OnSendCompleted;
				m_saeSend.RemoteEndPoint = remoteEndPoint;
				BeginSend();
			}
		}

		public bool Send(NetMessage msg)
		{
			this.Log();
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
			this.Log();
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
			this.Log(e.SocketError.ToString());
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
			this.Log(e.SocketError.ToString());
			if (e.SocketError != SocketError.Success)
			{
				this.LogWarning("发送数据出错：{0}", e.SocketError);
				onSendError.Invoke(this, -1);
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
					flag = m_socket.SendToAsync(e);
				}
				catch (Exception ex)
				{
					this.LogWarning("发送数据出错：{0}", ex.Message);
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

		internal static void ReturnErrorMessage(Socket socket, IPEndPoint remoteEndPoint, NetErrorCode errcode, string errinfo = "")
		{
			NetErrorMessage netErrorMessage = new NetErrorMessage();
			netErrorMessage.code = (int)errcode;
			netErrorMessage.info = errinfo;
			NetMessage netMessage = new NetMessage();
			netMessage.head.index = 0u;
			netMessage.head.cmd = 0u;
			netMessage.head.token = 0u;
			netMessage.head.sid = 0u;
			netMessage.content = PBSerializer.NSerialize(netErrorMessage);
			netMessage.head.dataSize = (uint)netMessage.content.Length;
			NetBuffer netBuffer = new NetBuffer(new byte[netMessage.Length]);
			netMessage.Serialize(netBuffer);
			socket.SendTo(netBuffer.GetBytes(), remoteEndPoint);
		}

		internal void DoReceiveInGateway(NetMessage msg)
		{
			lock (m_queueReceive)
			{
				m_queueReceive.Enqueue(msg);
			}
		}

		public NetMessage Receive()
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

		public void Tick(int currentMS)
		{
			for (NetMessage netMessage = Receive(); netMessage != null; netMessage = Receive())
			{
				m_listener.OnReceive(this, netMessage);
			}
		}
	}
}
