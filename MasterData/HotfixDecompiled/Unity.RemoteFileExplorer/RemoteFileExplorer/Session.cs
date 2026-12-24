namespace RemoteFileExplorer
{
	public abstract class Session
	{
		private string m_Host;

		private int m_Port;

		private ConnectStatus m_Status = ConnectStatus.Disconnect;

		private Octets m_SendOctets;

		private Thread m_SendThread;

		private AutoResetEvent m_SendResetEvent;

		private ConcurrentQueue<Package> m_SendQueue;

		private Thread m_PackThread;

		private AutoResetEvent m_PackResetEvent;

		private Octets m_ReceiveOctets;

		private byte[] m_ReceiveBuffer;

		private Thread m_ReceiveThread;

		protected ConcurrentQueue<Package> m_ReceiveQueue;

		private Thread m_UnpackThread;

		private AutoResetEvent m_UnpackResetEvent;

		public ConnectStatus Status
		{
			get
			{
				return m_Status;
			}
			protected set
			{
				if (m_Status != value && OnConnectStatusChanged != null)
				{
					OnConnectStatusChanged(value);
				}
				m_Status = value;
			}
		}

		public abstract TcpClient CurrentClient { get; }

		protected virtual int MinHeaderLength => Package.Header.Length;

		protected virtual int MaxFrameLength => int.MaxValue;

		public event Action<ConnectStatus> OnConnectStatusChanged;

		public virtual void Send(Package package)
		{
			if (m_SendQueue != null)
			{
				m_SendQueue.Enqueue(package);
				m_PackResetEvent.Set();
			}
		}

		public void StartTransferThreads()
		{
			bool flag = m_Status != ConnectStatus.Connected;
			m_Status = ConnectStatus.Connected;
			StartSendThread();
			StartReceiveThread();
			if (flag && OnConnectStatusChanged != null)
			{
				OnConnectStatusChanged(m_Status);
			}
		}

		public void StartSendThread()
		{
			m_SendOctets = Singleton<OctetsPool>.Instance.Get(1048576);
			m_SendResetEvent = new AutoResetEvent(initialState: false);
			m_SendThread = new Thread(SendThreadFunction)
			{
				IsBackground = true
			};
			m_SendThread.Start();
			m_SendQueue = new ConcurrentQueue<Package>();
			m_PackResetEvent = new AutoResetEvent(initialState: false);
			m_PackThread = new Thread(PackThreadFunction)
			{
				IsBackground = true
			};
			m_PackThread.Start();
		}

		protected virtual void OnRawFrame(Octets octets)
		{
			Package package = new Package();
			package.Deserialize(octets);
			Receive(package);
		}

		protected virtual void OnBadFrameLength(int length)
		{
		}

		protected void SendRaw(byte[] data, int offset, int length)
		{
			if (m_SendOctets != null && Status == ConnectStatus.Connected)
			{
				lock (m_SendOctets)
				{
					m_SendOctets.Push(data, offset, length);
				}
				m_SendResetEvent.Set();
			}
		}

		public void SendThreadFunction()
		{
			while (Status == ConnectStatus.Connected)
			{
				m_SendResetEvent.WaitOne();
				while (Status == ConnectStatus.Connected && m_SendOctets.Length > 0)
				{
					Octets octets;
					lock (m_SendOctets)
					{
						int num = Math.Min(m_SendOctets.Length, CurrentClient.SendBufferSize);
						octets = Singleton<OctetsPool>.Instance.Get(num);
						m_SendOctets.Erase(0, num, octets);
					}
					try
					{
						CurrentClient.GetStream().Write(octets.Buffer, 0, octets.Length);
						Singleton<OctetsPool>.Instance.Release(octets);
					}
					catch
					{
						if (Status != ConnectStatus.Disconnect)
						{
							Close();
						}
					}
				}
			}
		}

		public void PackThreadFunction()
		{
			while (Status == ConnectStatus.Connected)
			{
				m_PackResetEvent.WaitOne();
				Package result;
				while (m_SendQueue.TryDequeue(out result))
				{
					lock (m_SendOctets)
					{
						Octets octets = result.Serialize();
						m_SendOctets.Push(octets);
						Singleton<OctetsPool>.Instance.Release(octets);
						m_SendResetEvent.Set();
					}
				}
			}
		}

		public void StartReceiveThread()
		{
			m_ReceiveOctets = Singleton<OctetsPool>.Instance.Get(1048576);
			m_ReceiveBuffer = new byte[CurrentClient.ReceiveBufferSize];
			m_ReceiveThread = new Thread(ReceiveThreadFunction)
			{
				IsBackground = true
			};
			m_ReceiveThread.Start();
			m_UnpackResetEvent = new AutoResetEvent(initialState: false);
			m_UnpackThread = new Thread(UnpackThreadFunction)
			{
				IsBackground = true
			};
			m_UnpackThread.Start();
		}

		public void ReceiveThreadFunction()
		{
			while (Status == ConnectStatus.Connected)
			{
				int num = 0;
				try
				{
					num = CurrentClient.GetStream().Read(m_ReceiveBuffer, 0, m_ReceiveBuffer.Length);
				}
				catch
				{
					if (Status != ConnectStatus.Disconnect)
					{
						Close();
					}
					break;
				}
				if (num == 0)
				{
					Close();
				}
				else if (num > 0)
				{
					lock (m_ReceiveOctets)
					{
						m_ReceiveOctets.Push(m_ReceiveBuffer, num);
						m_UnpackResetEvent.Set();
					}
				}
			}
		}

		public void UnpackThreadFunction()
		{
			while (Status == ConnectStatus.Connected)
			{
				m_UnpackResetEvent.WaitOne();
				Octets octets;
				for (; Status == ConnectStatus.Connected; OnRawFrame(octets))
				{
					int num;
					lock (m_ReceiveOctets)
					{
						if (m_ReceiveOctets.Length < MinHeaderLength)
						{
							break;
						}
						num = (int)BitConverter.ToUInt32(m_ReceiveOctets.Buffer, 0);
						goto IL_005d;
					}
					IL_005d:
					if (num < MinHeaderLength || num > MaxFrameLength)
					{
						OnBadFrameLength(num);
						Close();
						return;
					}
					lock (m_ReceiveOctets)
					{
						if (m_ReceiveOctets.Length < num)
						{
							break;
						}
						octets = Singleton<OctetsPool>.Instance.Get(num);
						m_ReceiveOctets.Erase(0, num, octets);
						continue;
					}
				}
			}
		}

		public virtual void Receive(Package package)
		{
			if (m_ReceiveQueue == null)
			{
				m_ReceiveQueue = new ConcurrentQueue<Package>();
			}
			m_ReceiveQueue.Enqueue(package);
		}

		public virtual void Close()
		{
			Status = ConnectStatus.Disconnect;
			if (m_SendResetEvent != null)
			{
				m_SendResetEvent.Set();
			}
			if (m_PackResetEvent != null)
			{
				m_PackResetEvent.Set();
			}
			if (m_UnpackResetEvent != null)
			{
				m_UnpackResetEvent.Set();
			}
		}
	}
}
