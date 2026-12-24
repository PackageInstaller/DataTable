namespace FrameSync.Network.General
{
	public class TcpConnectionBase : ILogTag
	{
		private int m_actived = 0;

		private Socket m_socket;

		private SocketAsyncEventArgsPool m_pool;

		private SocketAsyncEventArgs m_saeSend = null;

		private NetPacket m_currSendingPacket = null;

		private Queue<NetPacket> m_queueSend;

		private NetBufferWriter m_bufferSend;

		private int m_sending = 0;

		private SocketAsyncEventArgs m_saeReceive = null;

		private Queue<NetMessage> m_queueReceive;

		private NetBufferWriter m_bufferReceive;

		public string LOG_TAG { get; protected set; }

		public uint Id { get; protected set; }

		public IPEndPoint LocalEndPoint { get; private set; }

		public IPEndPoint RemoteEndPoint { get; private set; }

		public bool IsActived => Thread.VolatileRead(ref m_actived) == 1;

		public ushort Ping { get; set; }

		public TcpConnectionBase(SocketAsyncEventArgsPool pool = null)
		{
			LOG_TAG = "TcpConnectionBase";
			m_pool = pool;
			if (m_pool == null)
			{
				m_pool = new SocketAsyncEventArgsPool(NetDefine.PacketBufferSize, 0);
			}
			m_queueSend = new Queue<NetPacket>();
			m_bufferSend = new NetBufferWriter(new byte[0]);
			m_queueReceive = new Queue<NetMessage>();
			m_bufferReceive = new NetBufferWriter(new byte[NetDefine.ReceiveBufferMinSize]);
		}

		public virtual void Clean()
		{
			this.Log();
			m_actived = 0;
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

		public void Active(Socket socket)
		{
			if (m_actived == 0)
			{
				m_socket = socket;
				socket.NoDelay = true;
				socket.LingerState = new LingerOption(enable: false, 0);
				socket.ReceiveBufferSize = NetDefine.SocketBufferSize;
				socket.SendBufferSize = NetDefine.SocketBufferSize;
				RemoteEndPoint = (IPEndPoint)socket.RemoteEndPoint;
				LocalEndPoint = (IPEndPoint)socket.LocalEndPoint;
				m_saeSend = m_pool.Acquire();
				m_saeSend.Completed += OnSendCompleted;
				m_saeReceive = m_pool.Acquire();
				m_saeReceive.Completed += OnReceiveCompleted;
				m_actived = 1;
				BeginSend();
				BeginReceive();
			}
		}

		public void Close()
		{
			this.Log();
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
			if (Interlocked.CompareExchange(ref m_actived, 0, 1) == 1)
			{
				Disconnect();
			}
		}

		private void Disconnect()
		{
			this.Log();
			m_actived = 0;
			m_sending = 0;
			CleanSend();
			CleanReceive();
			SocketAsyncEventArgs e = new SocketAsyncEventArgs();
			e.Completed += OnDisconnectCompleted;
			bool flag = false;
			try
			{
				m_socket.Shutdown(SocketShutdown.Both);
				flag = m_socket.DisconnectAsync(e);
			}
			catch (Exception)
			{
			}
			if (!flag)
			{
				ThreadPool.QueueUserWorkItem((object _) =>
				{
					OnDisconnectCompleted(this, e);
				});
			}
		}

		private void OnDisconnectCompleted(object sender, SocketAsyncEventArgs e)
		{
			this.Log(e.SocketError.ToString());
			e.Completed -= OnDisconnectCompleted;
			e.Dispose();
			try
			{
				m_socket.Close();
			}
			catch (Exception)
			{
			}
			OnDisconnected();
		}

		protected virtual void OnDisconnected()
		{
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
			if (m_sending == 0 && m_actived == 1)
			{
				lock (m_queueSend)
				{
					if (m_currSendingPacket == null && m_queueSend.Count > 0)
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
			if (m_sending != 0)
			{
				return;
			}
			lock (m_queueSend)
			{
				if (m_currSendingPacket == null && m_queueSend.Count > 0)
				{
					m_currSendingPacket = m_queueSend.Dequeue();
					SendInternal(m_saeSend);
				}
			}
		}

		private void SendInternal(SocketAsyncEventArgs e)
		{
			this.LogVerbose("{0}", e.SocketError);
			m_sending = 1;
			NetPacket currSendingPacket = m_currSendingPacket;
			int count = Math.Min(currSendingPacket.Bytes.Length - currSendingPacket.SentSize, e.Buffer.Length);
			bool flag = false;
			try
			{
				Buffer.BlockCopy(currSendingPacket.Bytes, currSendingPacket.SentSize, e.Buffer, 0, count);
				e.SetBuffer(0, count);
				flag = m_socket.SendAsync(e);
			}
			catch (Exception ex)
			{
				this.LogError("发送数据出错：{0}", ex.Message);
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
				Disconnect();
				OnSendError(-1, e.SocketError.ToString());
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
					this.LogError("发送数据出错：{0}", ex.Message);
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
				OnSendSuccess();
				TrySendNext();
			}
		}

		protected virtual void OnSendError(int errcode, string info)
		{
			this.LogError("{0}:{1}", errcode, info);
		}

		protected virtual void OnSendSuccess()
		{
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
				flag = m_socket.ReceiveAsync(m_saeReceive);
			}
			catch (Exception ex)
			{
				this.LogError("接收数据出错：{0}", ex.Message);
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
				Disconnect();
				OnReceiveError(-1, e.SocketError.ToString());
				return;
			}
			if (e.BytesTransferred < 1)
			{
				Disconnect();
				OnReceiveError(-1, "收到的字节为0");
				return;
			}
			if (m_bufferReceive.Capacity < m_bufferReceive.Length + e.BytesTransferred)
			{
				m_bufferReceive.AdjustCapacity((m_bufferReceive.Length + e.BytesTransferred) * 2);
			}
			m_bufferReceive.SetPositionToLength();
			m_bufferReceive.WriteBytes(e.Buffer, 0, e.BytesTransferred);
			this.LogVerbose("Received Length:{0}", m_bufferReceive.Length);
			while (m_bufferReceive.Length > 0)
			{
				m_bufferReceive.Position = 0;
				NetMessage netMessage = new NetMessage();
				if (netMessage.Deserialize(m_bufferReceive))
				{
					m_bufferReceive.Arrangement();
					lock (m_queueReceive)
					{
						m_queueReceive.Enqueue(netMessage);
					}
					continue;
				}
				this.LogVerbose("Cannot Deserialize One Message!");
				break;
			}
			ReceiveInternal();
		}

		protected virtual void OnReceiveError(int errcode, string info)
		{
			this.LogError("{0}:{1}", errcode, info);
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
	}
}
