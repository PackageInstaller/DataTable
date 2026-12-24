namespace FrameSync.Network.FSP.Client
{
	public class FSPClient : ILogTag
	{
		public delegate void FSPTimeoutListener(FSPClient target, int val);

		public delegate void UDPCustomListener(FSPClient target, byte[] bytes, int size);

		public static int LastRemotePort = 0;

		public static string LastRemoteHost = "";

		public static string LastRemoteHostIP = "";

		public static float LastFSPStartTimeSinceGameStart = 0f;

		public static int SocketReceiveSleep = 10;

		private bool m_IsRunning = false;

		private Thread m_ThreadSend;

		private Thread m_ThreadReceive;

		private UdpSocket m_Socket;

		private string m_Host;

		private int m_Port;

		private IPEndPoint m_HostEndPoint = null;

		private ushort m_SessionId = 0;

		private bool m_UseEmptyFrameAckAvoid = false;

		private FSPCodec m_FSPCodec;

		private bool m_UseCheckSum_Recv = false;

		private bool m_UseCheckSum_Send = false;

		private FSPCryptor m_Cryptor;

		private NetBuffer m_ReceiveBufferTemp = new NetBuffer(4096);

		private bool m_EnableFSPSend = true;

		private bool m_WaitForReconnect = false;

		private bool m_WaitForSendAuth = false;

		private FSPTimeoutListener m_FSPTimeoutHandler;

		private int m_SendIntervalDefault = 99;

		private int m_SendIntervalWifi = 99;

		private bool m_UseWifiOptimize = false;

		private NetBuffer m_SendBufferCustom = new NetBuffer(4096);

		private Queue<byte[]> m_ReceiveBufferCustom = new Queue<byte[]>();

		private UDPCustomListener m_UDPCustomListener;

		private static long FSP_TIMEOUT_CHECK_TICKS = 5000000L;

		private static long FSP_TIMEOUT_TICKS = 20000000L;

		private ushort m_CheckFSPTimeoutSeq = 0;

		private long m_CheckFSPTimeoutStartTicks = 0L;

		private long m_CheckFSPTimeoutLastTicks = 0L;

		private long m_CheckFSPTimeoutReconnTicks = 0L;

		private bool m_IsFSPTimeout = false;

		private bool m_EnableFSPTimeout = true;

		public string LOG_TAG { get; private set; }

		public int Ping { get; private set; }

		public bool IsRunning => m_IsRunning;

		public bool EnableFSPSend
		{
			get
			{
				return m_EnableFSPSend;
			}
			set
			{
				if (m_EnableFSPSend != value)
				{
					m_EnableFSPSend = value;
					if (m_IsFSPTimeout & value)
					{
						m_CheckFSPTimeoutStartTicks = DateTime.Now.Ticks;
						m_CheckFSPTimeoutReconnTicks = m_CheckFSPTimeoutStartTicks;
					}
				}
			}
		}

		public bool EnableFSPTimeout
		{
			get
			{
				return m_EnableFSPTimeout;
			}
			set
			{
				m_EnableFSPTimeout = value;
			}
		}

		public FSPClient()
		{
			LOG_TAG = "FSPClient<?>";
			m_FSPCodec = new FSPCodec();
			LastRemotePort = 0;
			LastRemoteHost = "";
			LastRemoteHostIP = "";
			LastFSPStartTimeSinceGameStart = FrameSyncTime.GetTimeSinceStartup();
		}

		public void Close()
		{
			this.Log();
			Disconnect();
			m_FSPTimeoutHandler = null;
			m_WaitForReconnect = false;
			m_WaitForSendAuth = false;
			m_UDPCustomListener = null;
		}

		private UdpSocket CreateSocket(AddressFamily family, string host, int port)
		{
			UdpSocket udpSocket = null;
			if (family == AddressFamily.InterNetwork)
			{
				udpSocket = new UdpSocket(family);
				udpSocket.Bind();
			}
			else
			{
				udpSocket = new UdpSocket(family);
				udpSocket.Bind();
			}
			return udpSocket;
		}

		public void SetCryptKey(byte[] key)
		{
			this.Log("{0}", key != null && key.Length != 0);
			if (key != null && key.Length != 0)
			{
				m_Cryptor = new FSPCryptor(key);
			}
			else
			{
				m_Cryptor = null;
			}
		}

		public void SetCheckSumEnable(bool checkSend, bool checkRecv)
		{
			m_UseCheckSum_Send = checkSend;
			m_UseCheckSum_Recv = checkRecv;
		}

		public void SetSessionId(ushort sid)
		{
			LOG_TAG = "FSPClient<" + sid.ToString("d4") + ">";
			m_SessionId = sid;
			m_FSPCodec.SetSessionId(sid);
		}

		public void SetSendInterval(int defaultValue, int wifiValue)
		{
			this.Log("default = {0}, wifi = {1} ", defaultValue, wifiValue);
			m_SendIntervalDefault = defaultValue;
			if (m_SendIntervalDefault <= 0)
			{
				m_SendIntervalDefault = 99;
			}
			m_SendIntervalWifi = wifiValue;
			if (m_SendIntervalWifi <= 0)
			{
				m_SendIntervalWifi = m_SendIntervalDefault;
			}
		}

		public void SetCheckSumEnable(bool enable)
		{
			this.Log(enable.ToString());
			m_UseCheckSum_Send = enable;
			m_UseCheckSum_Recv = enable;
		}

		public void SetEmptyFrameAckAvoid(bool enable)
		{
			this.Log(enable.ToString());
			m_UseEmptyFrameAckAvoid = enable;
			m_FSPCodec.SetEmptyFrameAckAvoid(m_UseEmptyFrameAckAvoid);
		}

		public void SetFSPTimeoutListenerInThread(FSPTimeoutListener handler)
		{
			m_FSPTimeoutHandler = handler;
		}

		public void SetFSPAuthInfo(short authId)
		{
			this.Log("authId:{0}", authId);
			m_FSPCodec.SetAuthInfo(authId);
			m_FSPCodec.VerifyAuth();
		}

		public void SetUDPCustomListener(UDPCustomListener listener)
		{
			m_UDPCustomListener = listener;
		}

		public void VerifyAuth()
		{
			m_WaitForSendAuth = false;
			m_FSPCodec.VerifyAuth();
		}

		public void Reconnect()
		{
			this.Log("重新连接");
			m_WaitForReconnect = false;
			Disconnect();
			Connect(m_Host, m_Port);
			m_FSPCodec.VerifyAuth();
		}

		public bool Connect(string host, int port)
		{
			if (m_Socket != null)
			{
				this.LogError("无法建立连接，需要先关闭上一次连接！");
				return false;
			}
			this.Log("建立基础连接， host = {0}, port = {1}", host, port);
			m_Host = host;
			m_Port = port;
			try
			{
				this.Log("获取Host对应的IPEndPoint");
				m_HostEndPoint = IPUtils.GetHostEndPoint(m_Host, m_Port);
				if (m_HostEndPoint == null)
				{
					this.LogError("无法将Host解析为IP！");
					Close();
					return false;
				}
				this.Log(" HostEndPoint = {0}", m_HostEndPoint.ToString());
				m_IsRunning = true;
				this.Log("创建UdpSocket, AddressFamily = {0}", m_HostEndPoint.AddressFamily);
				m_Socket = CreateSocket(m_HostEndPoint.AddressFamily, m_Host, m_Port);
				this.Log("创建接收线程");
				m_ThreadReceive = new Thread(Thread_Receive)
				{
					IsBackground = true
				};
				m_ThreadReceive.Start();
				this.Log("创建发送线程");
				m_ThreadSend = new Thread(Thread_Send)
				{
					IsBackground = true
				};
				m_ThreadSend.Start();
			}
			catch (Exception ex)
			{
				this.LogError(ex.Message + ex.StackTrace);
				Close();
				return false;
			}
			LastRemotePort = port;
			LastRemoteHost = host;
			LastRemoteHostIP = m_HostEndPoint.Address.ToString();
			return true;
		}

		private void Disconnect()
		{
			this.Log();
			m_IsRunning = false;
			if (m_ThreadReceive != null)
			{
				m_ThreadReceive.Interrupt();
				m_ThreadReceive = null;
			}
			if (m_ThreadSend != null)
			{
				m_ThreadSend.Interrupt();
				m_ThreadSend = null;
			}
			if (m_Socket != null)
			{
				m_Socket.Close();
				m_Socket = null;
			}
			m_HostEndPoint = null;
		}

		public void Stop()
		{
			m_IsRunning = false;
		}

		private void Thread_Receive()
		{
			this.Log("Begin......");
			while (m_IsRunning)
			{
				try
				{
					if (!DoReceive() && SocketReceiveSleep > 0)
					{
						Thread.Sleep(SocketReceiveSleep);
					}
				}
				catch (Exception ex)
				{
					if (m_IsRunning)
					{
						this.LogError(ex.Message);
						Thread.Sleep(500);
					}
				}
			}
			this.Log("End!");
		}

		private bool DoReceive()
		{
			NetBuffer netBuffer = ReceiveBuffer();
			if (netBuffer == null)
			{
				return false;
			}
			netBuffer.Position = 0;
			ushort num = netBuffer.ReadUShort();
			ushort num2 = netBuffer.ReadUShort();
			if (num == 0 && num2 == 0)
			{
				ReceiveUDPCustomMessage(netBuffer);
			}
			else
			{
				m_FSPCodec.WriteToRecvQueue(netBuffer);
			}
			return true;
		}

		private NetBuffer ReceiveBuffer()
		{
			int num = 0;
			IPEndPoint remoteEP = m_HostEndPoint;
			num = m_Socket.ReceiveFrom(m_ReceiveBufferTemp.GetBytes(), m_ReceiveBufferTemp.Capacity, ref remoteEP);
			if (num <= 0)
			{
				return null;
			}
			m_ReceiveBufferTemp.AddLength(num, 0);
			m_ReceiveBufferTemp.Position = 0;
			NetBuffer receiveBufferTemp = m_ReceiveBufferTemp;
			if (m_UseCheckSum_Recv && !FSPCryptor.ValidCheckSum(receiveBufferTemp))
			{
				return null;
			}
			if (m_Cryptor != null)
			{
				m_Cryptor.Decrypt(receiveBufferTemp.GetBytes(), receiveBufferTemp.Length);
			}
			if (NetDebuger.EnableLog)
			{
				this.Log("Size={0}, IP={1}, Buffer={2}", receiveBufferTemp.Length, remoteEP, receiveBufferTemp.ToHexString());
			}
			return receiveBufferTemp;
		}

		public int ReceiveFSP(out List<SyncFrame> listFrames)
		{
			if (m_IsRunning)
			{
				listFrames = m_FSPCodec.ReadFromRecvQueue();
				if (listFrames != null)
				{
					if (NetDebuger.EnableLog)
					{
						for (int i = 0; i < listFrames.Count; i++)
						{
							SyncFrame syncFrame = listFrames[i];
							if (syncFrame != null)
							{
								this.Log("[" + i + "]Frame = " + syncFrame.ToString());
							}
							else
							{
								this.LogError("[" + i + "]Frame = null, Maybe MultiThread Problem!");
							}
						}
					}
					return listFrames.Count;
				}
			}
			listFrames = null;
			return 0;
		}

		private void Thread_Send()
		{
			this.Log("Begin......");
			while (m_IsRunning)
			{
				try
				{
					DoSend();
				}
				catch (Exception ex)
				{
					if (m_IsRunning)
					{
						this.LogError(ex.Message);
						Thread.Sleep(10);
					}
				}
				lock (this)
				{
					try
					{
						if (m_UseWifiOptimize)
						{
							Monitor.Wait(this, m_SendIntervalWifi);
						}
						else
						{
							Monitor.Wait(this, m_SendIntervalDefault);
						}
					}
					catch (Exception ex2)
					{
						this.LogError(ex2.Message);
					}
				}
			}
			this.Log("End! ");
		}

		private void DoSend()
		{
			NetBuffer netBuffer = null;
			if (m_FSPCodec == null)
			{
				return;
			}
			if (m_EnableFSPSend)
			{
				bool isSendBufferChanged = false;
				netBuffer = m_FSPCodec.ReadFromSendQueue(out isSendBufferChanged);
				if (netBuffer != null && netBuffer.Length > 0)
				{
					int num = SendBuffer(netBuffer, !isSendBufferChanged);
				}
				if (m_EnableFSPTimeout)
				{
					CheckFSPTimeout();
				}
			}
			else
			{
				this.Log("m_EnableFSPSend = {0}", m_EnableFSPSend);
			}
		}

		private int SendBuffer(NetBuffer buffer, bool isReSend)
		{
			if (m_Cryptor != null && !isReSend)
			{
				m_Cryptor.Encrypt(buffer.GetBytes(), buffer.Length);
			}
			if (m_UseCheckSum_Send)
			{
				if (isReSend)
				{
					FSPCryptor.ModifyCheckSum(buffer);
				}
				else
				{
					FSPCryptor.AddCheckSum(buffer);
				}
			}
			if (NetDebuger.EnableLog)
			{
				this.Log("Size={0}, IP={1}, Buffer={2}", buffer.Length, m_HostEndPoint, buffer.ToHexString());
			}
			int num = 0;
			try
			{
				num = m_Socket.SendTo(buffer.GetBytes(), buffer.Length, m_HostEndPoint);
			}
			catch (Exception ex)
			{
				this.LogWarning(ex.ToString());
			}
			if (num <= 0 && NetDebuger.EnableLog)
			{
				this.LogWarning("数据发送失败, IP={0}, Size={1}", m_HostEndPoint, buffer.Length);
			}
			return num;
		}

		public bool SendFSP(short clientFrameId, short vkey, short arg)
		{
			if (arg != 0)
			{
				return SendFSP(clientFrameId, vkey, new int[1] { arg });
			}
			return SendFSP(clientFrameId, vkey, new int[0]);
		}

		public bool SendFSP(short clientFrameId, short vkey, int[] args)
		{
			if (m_IsRunning && m_FSPCodec.WriteToSendQueue(clientFrameId, vkey, args))
			{
				if (NetDebuger.EnableLog)
				{
					ushort currentSEQ = m_FSPCodec.CurrentSEQ;
					this.Log("vkey = {0}, arg = {1}, seq = {2}", vkey, args, currentSEQ);
				}
				lock (this)
				{
					Monitor.Pulse(this);
				}
				return true;
			}
			return false;
		}

		public bool SendCustom(byte[] bytes, int size)
		{
			this.Log();
			if (m_SendBufferCustom.Capacity < bytes.Length + 6)
			{
				this.LogError("发送Buffer大小不够！");
				return false;
			}
			m_SendBufferCustom.Clear();
			m_SendBufferCustom.WriteUShort(0);
			m_SendBufferCustom.WriteUShort(0);
			m_SendBufferCustom.WriteUShort(m_SessionId);
			m_SendBufferCustom.WriteBytes(bytes, 0, size);
			return SendBuffer(m_SendBufferCustom, isReSend: false) > 0;
		}

		private void CheckFSPTimeout()
		{
			if (m_CheckFSPTimeoutSeq == 0)
			{
				m_CheckFSPTimeoutSeq = m_FSPCodec.CurrentSEQ;
				if (m_CheckFSPTimeoutSeq == m_FSPCodec.ConfirmSEQ)
				{
					m_CheckFSPTimeoutSeq = 0;
					return;
				}
				m_CheckFSPTimeoutStartTicks = DateTime.Now.Ticks;
				m_CheckFSPTimeoutLastTicks = m_CheckFSPTimeoutStartTicks;
				return;
			}
			if (LoopNumber.LoopUshortMoreThan(m_FSPCodec.ConfirmSEQ + 1, m_CheckFSPTimeoutSeq))
			{
				m_CheckFSPTimeoutSeq = 0;
				m_CheckFSPTimeoutStartTicks = 0L;
				m_CheckFSPTimeoutReconnTicks = 0L;
				m_WaitForSendAuth = false;
				if (m_IsFSPTimeout)
				{
					m_IsFSPTimeout = false;
					this.LogWarning("Timeout结束!");
					if (m_FSPTimeoutHandler != null)
					{
						m_FSPTimeoutHandler(this, -1);
					}
				}
				return;
			}
			long ticks = DateTime.Now.Ticks;
			long num = ticks - m_CheckFSPTimeoutLastTicks;
			if (num < FSP_TIMEOUT_CHECK_TICKS)
			{
				return;
			}
			m_CheckFSPTimeoutLastTicks = ticks;
			m_WaitForSendAuth = true;
			num = ticks - m_CheckFSPTimeoutStartTicks;
			int num2 = (int)(num / 10000);
			if (num >= FSP_TIMEOUT_TICKS)
			{
				if (!m_IsFSPTimeout)
				{
					m_IsFSPTimeout = true;
					this.LogWarning("Timeout开始! CurrentSEQ = {0}, ConfirmSEQ = {1}", m_FSPCodec.CurrentSEQ, m_FSPCodec.ConfirmSEQ);
					num2 = 0;
					m_CheckFSPTimeoutStartTicks = ticks;
					m_CheckFSPTimeoutReconnTicks = ticks;
					m_WaitForSendAuth = true;
				}
				else
				{
					this.LogWarning("Timeout进行中: {0}ms, CurrentSEQ = {1}, ConfirmSEQ = {2}", num2, m_FSPCodec.CurrentSEQ, m_FSPCodec.ConfirmSEQ);
				}
				if (m_FSPTimeoutHandler != null)
				{
					m_FSPTimeoutHandler(this, num2);
				}
			}
			if (m_IsFSPTimeout && ticks - m_CheckFSPTimeoutReconnTicks >= FSP_TIMEOUT_TICKS)
			{
				m_CheckFSPTimeoutReconnTicks = ticks;
				m_WaitForReconnect = true;
				this.Log("Timeout尝试重连, {0}ms, CurrentSEQ = {1}, ConfirmSEQ = {2}", num2, m_FSPCodec.CurrentSEQ, m_FSPCodec.ConfirmSEQ);
			}
		}

		public void ResetFSPTimeout()
		{
			m_CheckFSPTimeoutStartTicks = DateTime.Now.Ticks;
			m_CheckFSPTimeoutReconnTicks = m_CheckFSPTimeoutStartTicks;
		}

		public void Tick()
		{
			if (!m_IsRunning)
			{
				return;
			}
			if (m_SendIntervalDefault != m_SendIntervalWifi)
			{
			}
			if (m_WaitForReconnect)
			{
				if (NetUtils.GetIsNetworkAvailable())
				{
					Reconnect();
				}
				else
				{
					this.Log("等待重连，但是网络不可用！");
				}
			}
			if (m_WaitForSendAuth)
			{
				this.Log("m_CheckFSPTimeoutSeq = {0}", m_CheckFSPTimeoutSeq);
				VerifyAuth();
			}
			PumpUDPCustomMessage();
		}

		private void ReceiveUDPCustomMessage(NetBuffer buffer)
		{
			buffer.Position = 0;
			buffer.Skip(4);
			byte[] item = buffer.ReadBytes(buffer.BytesAvailable);
			lock (m_ReceiveBufferCustom)
			{
				m_ReceiveBufferCustom.Enqueue(item);
			}
		}

		private void PumpUDPCustomMessage()
		{
			lock (m_ReceiveBufferCustom)
			{
				while (m_ReceiveBufferCustom.Count > 0)
				{
					byte[] array = m_ReceiveBufferCustom.Dequeue();
					if (m_UDPCustomListener != null)
					{
						m_UDPCustomListener(this, array, array.Length);
					}
				}
			}
		}
	}
}
