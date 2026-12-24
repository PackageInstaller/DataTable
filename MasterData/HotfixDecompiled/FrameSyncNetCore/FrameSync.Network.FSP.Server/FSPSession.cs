namespace FrameSync.Network.FSP.Server
{
	internal class FSPSession : ILogTag
	{
		public delegate void UDPCustomListener(FSPSession target, byte[] bytes, int size);

		private int m_actived = 0;

		private FSPCodecServer m_FSPCodec;

		private Socket m_socket;

		private SocketAsyncEventArgsPool m_pool;

		private SocketAsyncEventArgs m_saeSend = null;

		private NetPacket m_currSendingPacket = null;

		private Queue<NetPacket> m_queueSend;

		private int m_sending = 0;

		private NetBuffer m_bufferSendCustom = new NetBuffer(4096);

		private Queue<byte[]> m_queueReceiveCustom = new Queue<byte[]>();

		private UDPCustomListener m_UDPCustomListener;

		public string LOG_TAG { get; protected set; }

		public uint AuthToken { get; set; }

		public uint Id { get; protected set; }

		public IPEndPoint LocalEndPoint { get; private set; }

		public IPEndPoint RemoteEndPoint { get; private set; }

		public ushort Ping { get; set; }

		public bool IsActived => Thread.VolatileRead(ref m_actived) == 1;

		public FSPCodecServer FSPCodec => m_FSPCodec;

		public FSPSession(uint sid, SocketAsyncEventArgsPool pool)
		{
			LOG_TAG = "FSPSession[" + sid + "]";
			this.Log();
			Id = sid;
			m_FSPCodec = new FSPCodecServer();
			m_FSPCodec.SetSID(sid);
			m_pool = pool;
			m_queueSend = new Queue<NetPacket>();
		}

		public override string ToString()
		{
			return "FSPSession[" + Id + "," + RemoteEndPoint.Port + "]";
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

		public void ClearRound()
		{
			m_FSPCodec.ClearRound();
		}

		public void SetUDPCustomListener(UDPCustomListener listener)
		{
			m_UDPCustomListener = listener;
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

		public bool SendCustom(byte[] bytes, int size)
		{
			this.Log();
			if (m_bufferSendCustom.Capacity < bytes.Length + 4)
			{
				this.LogError("发送Buffer大小不够！");
				return false;
			}
			m_bufferSendCustom.Clear();
			m_bufferSendCustom.WriteUShort(0);
			m_bufferSendCustom.WriteUShort(0);
			m_bufferSendCustom.WriteBytes(bytes, 0, size);
			SendBuffer(m_bufferSendCustom);
			return true;
		}

		public bool SendFSP(SyncFrame msg)
		{
			this.Log();
			m_FSPCodec.WriteToSendQueue(msg);
			NetBuffer netBuffer = m_FSPCodec.ReadFromSendQueue();
			if (netBuffer == null || netBuffer.Length <= 0)
			{
				Debuger.LogError("FSPCodec解析出错了！");
				return false;
			}
			if (NetDebuger.EnableLog)
			{
				Debuger.Log("SID={0}, IP={1}, Size={2}, Seq={3}, Ack={4}, Buffer={5} ", Id, RemoteEndPoint, netBuffer.Length, FSPCodec.CurrentSEQ, FSPCodec.LastRecvSeq, netBuffer.ToHexString());
			}
			SendBuffer(netBuffer);
			return true;
		}

		private void SendBuffer(NetBuffer buffer)
		{
			buffer.Position = 0;
			NetPacket item = new NetPacket(buffer.ReadBytes(buffer.Length));
			lock (m_queueSend)
			{
				m_queueSend.Enqueue(item);
			}
			if (m_sending != 0 || m_actived != 1 || m_currSendingPacket != null)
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
			this.Log(e.SocketError.ToString());
			if (e.SocketError != SocketError.Success)
			{
				this.LogError("发送数据出错：{0}", e.SocketError);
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
				TrySendNext();
			}
		}

		internal void DoReceiveInGateway(NetBuffer buffer)
		{
			buffer.Position = 0;
			ushort num = buffer.ReadUShort();
			ushort num2 = buffer.ReadUShort();
			if (num == 0 && num2 == 0)
			{
				ReceiveUDPCustomMessage(buffer);
			}
			else
			{
				m_FSPCodec.WriteToRecvQueue(buffer);
			}
		}

		public List<ClientOperation> Receive()
		{
			return m_FSPCodec.ReadFromRecvQueue();
		}

		public void Tick()
		{
			PumpUDPCustomMessage();
		}

		private void ReceiveUDPCustomMessage(NetBuffer buffer)
		{
			buffer.Position = 0;
			buffer.Skip(6);
			byte[] item = buffer.ReadBytes(buffer.BytesAvailable);
			lock (m_queueReceiveCustom)
			{
				m_queueReceiveCustom.Enqueue(item);
			}
		}

		private void PumpUDPCustomMessage()
		{
			lock (m_queueReceiveCustom)
			{
				while (m_queueReceiveCustom.Count > 0)
				{
					byte[] array = m_queueReceiveCustom.Dequeue();
					if (m_UDPCustomListener != null)
					{
						m_UDPCustomListener(this, array, array.Length);
					}
				}
			}
		}
	}
}
