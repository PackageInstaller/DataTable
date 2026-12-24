namespace VGame.Model
{
	public sealed class FSPComponent : Entity, IAwake<ushort, uint>, IDestroy
	{
		public delegate void FSPTimeoutListener(FSPComponent target, int val);

		public delegate void ConnectListener(bool succ);

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Connect>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FSPComponent <>4__this;

			public string host;

			public int port;

			private TaskAwaiter<(string ipv4, string ipv6)> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FSPComponent fSPComponent = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					TaskAwaiter<(string, string)> taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							Log.Info((string)("[PVP][PVPClient.Connect]无法建立连接，需要先关闭上一次连接！"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
							num2 = ((fSPComponent.m_Socket == null) ? 4 : 3);
							continue;
						case 1:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0117;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<(string, string)>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 4:
							Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.Connect]建立基础连接， host = {0}, port = {1}"), (host), (port))));
							fSPComponent.m_Host = host;
							fSPComponent.m_Port = port;
							fSPComponent.m_Ip = null;
							fSPComponent.m_WaitForReconnect = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							taskAwaiter = ((HttpDnsManager)(Singleton<HttpDnsManager>.Instance)).QueryHostByNameAsync((string)(host)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0117;
						case 0:
							{
								var (text, text2) = taskAwaiter.GetResult();
								try
								{
									num2 = 3;
									while (true)
									{
										switch (num2)
										{
										case 2:
											fSPComponent.m_Ip = ((VGame.Model.UdpSocket)(fSPComponent.m_Socket)).ip;
											((FSPCodecClient)(fSPComponent.m_FSPCodec)).ResetSendQueuePosition();
											fSPComponent.m_IsRunning = (byte)(1) != 0;
											fSPComponent.m_isConnected = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											Log.Info((string)("[PVP][PVPClient.Connect]创建接收线程"));
											fSPComponent.m_ThreadReceive = new Thread(fSPComponent.Thread_Receive)
											{
												IsBackground = ((byte)(1) != 0)
											};
											fSPComponent.m_ThreadReceive.Start();
											Log.Info((string)("[PVP][PVPClient.Connect]创建发送线程"));
											fSPComponent.m_ThreadSend = new Thread(fSPComponent.Thread_Send)
											{
												IsBackground = ((byte)(1) != 0)
											};
											fSPComponent.m_ThreadSend.Start();
											fSPComponent.m_lastSendFlagTicks = 0;
											((FSPComponent)(fSPComponent)).EnableFSPSend = (((byte)(1))) != 0;
											if (fSPComponent.m_useMNA)
											{
												num2 = 1;
												break;
											}
											goto IL_044a;
										case 1:
											Log.Info((string)("[PVP][PVPClient.Connect] GSDKManager.StartSpeed"));
											goto IL_044a;
										case 0:
											Log.Error((string)(ZString.Format((string)("[PVP][PVPClient.Connect]无法连接当前Host:{0}, ipv4:{1}, ipv6:{2}"), (string)(fSPComponent.m_Host), (string)(text), (string)(text2))));
											((FSPComponent)(fSPComponent)).Close();
											flag = (byte)(0) != 0;
											goto end_IL_01e0;
										default:
											Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.Connect]创建UdpSocket, host:{0}, ipv4:{1}, ipv6:{2}"), (string)(fSPComponent.m_Host), (string)(text), (string)(text2))));
											fSPComponent.m_Socket = ((FSPComponent)(fSPComponent)).CreateSocket();
											fSPComponent.m_HostEndPoint = ((VGame.Model.UdpSocket)(fSPComponent.m_Socket)).Connect((string)(text), (string)(text2), (fSPComponent.m_Port));
											num2 = ((fSPComponent.m_HostEndPoint != null) ? 2 : 0);
											break;
										}
										continue;
										end_IL_01e0:
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
									{
										Exception ex2 = ex;
										Log.Error((string)(ZString.Concat((string)("[PVP][PVPClient.Connect] Exception："), (Exception)(ex2))));
										((FSPComponent)(fSPComponent)).Close();
										break;
									}
									}
									goto IL_044a;
								}
								break;
							}
							IL_044a:
							flag = 0 switch
							{
								_ => (byte)(1) != 0, 
							};
							break;
							IL_0117:
							num2 = 0;
							continue;
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private long m_lastRecvTimeTicks;

		public const int PING_DELAY_MAX = 4095;

		public const int PING_DELAY_NOWIFI_FLAG = 4096;

		public static string PVP_DELAY_STAT_MESSAGEBOX_KEY = "PVP_DELAY_STAT_MESSAGEBOX_KEY";

		public static int PING_DELAY_STAT_COUNT_LIMIT = 10;

		public static int PING_DELAY_STAT_ADD_LIMIT = 5000;

		public static int PING_DELAY_STAT_THRESHOLD = 500;

		public static int PING_DELAY_STAT_AVG_THRESHOLD = 150;

		public static int PING_DELAY_STAT_THRESHOLD_COUNT_LIMIT = 3;

		public static bool ENABLE_CHECK_SENDTREAD_SUSPEND = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public static int CHECK_SENDTREAD_SUSPEND_TIMEOUT = 10000000;

		public static int CHECK_SENDTREAD_SUSPEND_TICKS = 1000000;

		public static int PING_VERIFY_AUTH_TIMEOUT = 1000;

		public static int THREAD_JOIN_TIME_OUT = 100;

		public static int THREAD_RECV_INTERVAL_MIN = 80000;

		public static int TEST_MissingReceiveCount = ExprUtility.Multiply((-1691519837), (0));

		public static int TEST_SimulateDelayMS = ExprUtility.Multiply((-1691519837), (0));

		private StringBuilder m_logCollection;

		private long m_lastSendTimeTicks;

		public long m_lastSendFlagTicks;

		public bool m_IsRunning;

		private bool m_isConnected;

		private Thread m_ThreadSend;

		private Thread m_ThreadReceive;

		private ulong m_gameSID;

		private bool m_useMNA;

		public static int SocketReceiveSleep = 0x7FE0CA88 ^ 2145438343;

		public UdpSocket m_Socket;

		private IPEndPoint m_HostEndPoint;

		public string m_Host;

		public string m_Ip;

		public long m_lastCheckSuspendTicks;

		public long m_lastCheckSuspendSendFlagTicks;

		public long m_lastNoNetworkRetryTicks;

		public bool m_isReconnecting;

		public int m_Port;

		private uint m_lastWaitRecvCmdSeq;

		private long m_lastWaitRecvCmdTicks;

		public int m_UDPTryTimes;

		public bool m_bTimeOut;

		public bool m_bTryingToReconnect;

		public int m_timeOutLoadingCode = -1;

		private long m_totalDelayTime;

		private int m_totalDelayCount;

		private int m_statDelayThresholdTimes;

		private long m_phaseDelayStart;

		private long m_phaseTotalTime;

		private int m_phaseDelayCount;

		public int m_lastPingDelay;

		private int m_recvID;

		public FSPCodecClient m_FSPCodec;

		private bool m_UseCheckSum_Recv;

		private bool m_UseCheckSum_Send;

		public Cryptor m_Cryptor;

		private FrameSync.Network.Core.NetBuffer m_ReceiveBufferTemp = new FrameSync.Network.Core.NetBuffer(4096);

		private bool m_EnableFSPSend = (byte)(1) != 0;

		public bool m_WaitForReconnect;

		public bool m_WaitForSendAuth;

		private FSPTimeoutListener m_FSPTimeoutHandler;

		public int m_SendIntervalDefault = ExprUtility.Multiply((-1637440739), (-1612686977));

		public int m_SendIntervalWifi = 99;

		public bool m_UseWifiOptimize;

		public static long CHECK_TIMEOUT_INTERVAL_TICKS = ExprUtility.Multiply((844946979), (919615360));

		public static long FSP_TIMEOUT_TICKS = ExprUtility.Multiply((1217364899), (-1706758400));

		public uint m_CheckFSPTimeoutSeq;

		private long m_CheckFSPTimeoutStartTicks;

		private long m_CheckFSPTimeoutLastTicks;

		private long m_CheckFSPTimeoutReconnTicks;

		private bool m_IsFSPTimeout;

		private bool m_EnableFSPTimeout = (byte)(1) != 0;

		public bool IsConnOK => m_isConnected;

		public bool IsTimeout
		{
			get
			{
				return m_bTimeOut;
			}
			set
			{
				m_bTimeOut = value;
			}
		}

		public bool EnableFSPSend
		{
			get
			{
				return m_EnableFSPSend;
			}
			set
			{
								goto __obf_state_1217_default;
				__obf_state_1217_default:
					Log.Info((string)(ZString.Concat((string)("[PVP][PVPClient.EnableFSPSend] Set = "), ((value ? ((byte)1) : ((byte)0))) != 0)));
					if (m_EnableFSPSend != value)
					{
						goto __obf_state_1217_2;
					}
					return;
				__obf_state_1217_2:
					m_EnableFSPSend = value;
					if (m_IsFSPTimeout & value)
					{
						goto __obf_state_1217_1;
					}
					return;
				__obf_state_1217_1:
					m_CheckFSPTimeoutStartTicks = DateTime.Now.Ticks;
					m_CheckFSPTimeoutReconnTicks = m_CheckFSPTimeoutStartTicks;
					return;


			}
		}

		public int PingData => m_lastPingDelay;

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

		private UdpSocket CreateSocket()
		{
			UdpSocket udpSocket = new UdpSocket((AddressFamily)2, (byte)(0) != 0, this);
			((VGame.Model.UdpSocket)(udpSocket)).Bind((ExprUtility.Multiply((-1691519837), (0))));
			return udpSocket;
		}

		public void SetFSPTimeoutListenerInThread(FSPTimeoutListener handler)
		{
			m_FSPTimeoutHandler = handler;
		}

		public void SetFSPAuthInfo(int authKey, uint authId)
		{
			Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.SetFSPAuthInfo]authId={0}, authKey={1}"), (authId), (authKey))));
			((FSPCodecClient)(m_FSPCodec)).SetAuthInfo((authKey), (authId));
			((FSPCodecClient)(m_FSPCodec)).VerifyAuth();
		}

		public void VerifyAuth()
		{
			m_WaitForSendAuth = (byte)(0) != 0;
			((FSPCodecClient)(m_FSPCodec)).VerifyAuth();
		}

		public void SetFSPRoundControlCommand(int beginKey, int endKey)
		{
			((FSPCodecClient)(m_FSPCodec)).SetRoundControlCommand((beginKey), (endKey));
		}

		public void Close()
		{
			((FSPComponent)(this)).Disconnect();
			m_FSPTimeoutHandler = null;
			m_WaitForReconnect = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			m_WaitForSendAuth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			m_bTryingToReconnect = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			m_timeOutLoadingCode = -1;
		}

		[AsyncStateMachine(typeof(<Connect>d__80))]
		public unsafe ETTask<bool> Connect(string host, int port, string openId)
		{
			<Connect>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.host = host;
			obj.port = port;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(FSPComponent.<Connect>d__80*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Thread_Receive()
		{
			Exception ex2 = default;
			while (true)
			{
				switch (0)
				{
				}
				if (!m_IsRunning)
				{
					return;
				}
				try
				{
					switch (0)
					{
					}
					((FSPComponent)(this)).Recv();
					if (SocketReceiveSleep > 0)
					{
						Thread.Sleep(SocketReceiveSleep);
					}
				}
				catch (Exception ex)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							((FSPComponent)(this)).AddLogError((string)(ZString.Format((string)("[PVP][PVPClient.Thread_Receive] catch a exception running={0}, msg={1}"), ((m_IsRunning ? ((byte)1) : ((byte)0))) != 0, (string)(ex2.Message))));
							goto IL_00b1;
						case 1:
							if (m_IsRunning)
							{
								Thread.Sleep(500);
							}
							goto end_IL_0058;
						default:
							{
								ex2 = ex;
								if (NetDebuger.EnableLog)
								{
									num = 2;
									break;
								}
								goto IL_00b1;
							}
							IL_00b1:
							num = 1;
							break;
						}
						continue;
						end_IL_0058:
						break;
					}
				}
			}
		}

		private void Recv()
		{
			FrameSync.Network.Core.NetBuffer netBuffer = default;
			uint num3 = default;
			uint num4 = default;
			long ticks = default;
			long num2 = default;
						goto __obf_state_1218_default;
			__obf_state_1218_17:
				if (m_lastWaitRecvCmdSeq > (uint)(0))
				{
					goto __obf_state_1218_15;
				}
				return;
			__obf_state_1218_14:
				((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.DoReceive] Begin recvid={0}, size={1}, ip={2}, seq={3}, ack={4}, lastRecvSeq={5}, lastPingSeq={6}, delay:{7}, curTicks:{8}, buff:{9}"), (m_recvID), (((FrameSync.Network.Core.NetBuffer)(netBuffer)).Length), (IPEndPoint)(m_HostEndPoint), (num3), (num4), (((FSPCodecClient)(m_FSPCodec)).LastRecvSeq), (m_lastWaitRecvCmdSeq), (ExprUtility.Divide((ticks - m_lastWaitRecvCmdTicks), (10000))), (ticks), (string)(((FrameSync.Network.Core.NetBuffer)(netBuffer)).ToHexString()))));
				goto IL_014d;
			__obf_state_1218_2:
				((FSPCodecClient)(m_FSPCodec)).WriteToRecvQueue((FrameSync.Network.Core.NetBuffer)(netBuffer), (m_recvID));
				if (NetDebuger.EnableLog)
				{
					goto __obf_state_1218_16;
				}
				goto IL_0166;
			__obf_state_1218_default:
				if (TEST_SimulateDelayMS > 0)
				{
					goto __obf_state_1218_11;
				}
				goto IL_036d;
			__obf_state_1218_5:
				m_lastRecvTimeTicks = ticks;
				netBuffer = ((FSPComponent)(this)).ReceiveBuffer();
				if (netBuffer == null)
				{
					return;
				}
				goto __obf_state_1218_4;
			__obf_state_1218_0:
				m_lastWaitRecvCmdSeq = (uint)ExprUtility.Multiply((-1691519837), (0));
				m_lastWaitRecvCmdTicks = 0;
				return;
			__obf_state_1218_8:
				ticks = DateTime.Now.Ticks;
				if (ticks - m_lastRecvTimeTicks < THREAD_RECV_INTERVAL_MIN)
				{
					return;
				}
				goto __obf_state_1218_5;
			__obf_state_1218_7:
				m_statDelayThresholdTimes += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0200;
			__obf_state_1218_3:
				m_totalDelayTime += num2;
				m_totalDelayCount += 1;
				m_phaseTotalTime = ExprUtility.Add((m_phaseTotalTime), (num2));
				m_phaseDelayCount += 1;
				if (m_phaseDelayStart == 0L)
				{
					goto __obf_state_1218_12;
				}
				goto IL_00fb;
			__obf_state_1218_13:
				if (m_Socket == null)
				{
					return;
				}
				goto __obf_state_1218_8;
			__obf_state_1218_11:
				Thread.Sleep(TEST_SimulateDelayMS / 2);
				goto IL_036d;
			__obf_state_1218_10:
				num2 = PING_DELAY_STAT_ADD_LIMIT;
				goto IL_0076;
			__obf_state_1218_9:
				if (num2 > PING_DELAY_STAT_THRESHOLD)
				{
					goto __obf_state_1218_7;
				}
				goto IL_0200;
			__obf_state_1218_15:
				if (num4 >= m_lastWaitRecvCmdSeq)
				{
					goto __obf_state_1218_6;
				}
				return;
			__obf_state_1218_16:
				((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.DoReceive] End recvid={0}, curTicks={1}"), (m_recvID), (ticks))));
				goto IL_0166;
			__obf_state_1218_4:
				((FrameSync.Network.Core.NetBuffer)(netBuffer)).Position = (ExprUtility.Multiply((-1691519837), (0)));
				num3 = ((FrameSync.Network.Core.NetBuffer)(netBuffer)).ReadUInt();
				num4 = ((FrameSync.Network.Core.NetBuffer)(netBuffer)).ReadUInt();
				if (NetDebuger.EnableLog)
				{
					goto __obf_state_1218_14;
				}
				goto IL_014d;
			__obf_state_1218_12:
				m_phaseDelayStart = ticks;
				goto IL_00fb;
			__obf_state_1218_6:
				{
					num2 = (ticks - m_lastWaitRecvCmdTicks) / 10000;
					((FSPComponent)(this)).UpdatePingValue((num2));
					if (num2 > PING_DELAY_STAT_ADD_LIMIT)
					{
						goto __obf_state_1218_10;
					}
					goto IL_0076;
				}
			IL_014d:
				goto __obf_state_1218_2;
			IL_036d:
				goto __obf_state_1218_13;
			IL_0076:
				goto __obf_state_1218_3;
			IL_00fb:
				goto __obf_state_1218_9;
			IL_0200:
				goto __obf_state_1218_0;
			IL_0166:
				goto __obf_state_1218_17;


		}

		private FrameSync.Network.Core.NetBuffer ReceiveBuffer()
		{
			int num = 1;
			FrameSync.Network.Core.NetBuffer receiveBufferTemp = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Cryptor)(m_Cryptor)).Decrypt((((FrameSync.Network.Core.NetBuffer)(receiveBufferTemp)).GetBytes()), (((FrameSync.Network.Core.NetBuffer)(receiveBufferTemp)).Length));
					break;
				case 3:
					if (!FSPCryptor.ValidCheckSum((FrameSync.Network.Core.NetBuffer)(receiveBufferTemp)))
					{
						return null;
					}
					goto IL_006c;
				default:
					num2 = 0;
					num2 = ((VGame.Model.UdpSocket)(m_Socket)).ReceiveFrom((((FrameSync.Network.Core.NetBuffer)(m_ReceiveBufferTemp)).GetBytes()), (((FrameSync.Network.Core.NetBuffer)(m_ReceiveBufferTemp)).Capacity));
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return null;
				case 0:
					((FrameSync.Network.Core.NetBuffer)(m_ReceiveBufferTemp)).AddLength((num2), (0));
					((FrameSync.Network.Core.NetBuffer)(m_ReceiveBufferTemp)).Position = (ExprUtility.Multiply((-1691519837), (0)));
					receiveBufferTemp = m_ReceiveBufferTemp;
					if (m_UseCheckSum_Recv)
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				case 2:
					{
						if (m_Cryptor != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_006c:
					num = 2;
					continue;
				}
				break;
			}
			return receiveBufferTemp;
		}

		public int ReceiveFSP(out List<SyncFrame> listFrames)
		{
			int num = 7;
			int num2 = default;
			SyncFrame syncFrame = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= listFrames.Count)
					{
						goto IL_0041;
					}
					num = 2;
					break;
				case 4:
					Log.Error((string)(ZString.Concat((string)("[PVP][PVPClient.ReceiveFSP]["), (num2), (string)("]Frame = null, Maybe MultiThread Problem!"))));
					goto IL_0091;
				case 2:
					syncFrame = listFrames[num2];
					num = ((syncFrame != null) ? 3 : 4);
					break;
				case 0:
					num2 = 0;
					goto IL_0129;
				case 9:
					num2 += 1;
					goto IL_0129;
				default:
					if (m_IsRunning)
					{
						num = 5;
						break;
					}
					goto IL_0039;
				case 3:
					Log.Info((string)(ZString.Concat((string)("[PVP][PVPClient.ReceiveFSP]["), (num2), (string)("]Frame = "), (string)(syncFrame.ToString()))));
					goto IL_0091;
				case 8:
					return listFrames.Count;
				case 5:
					listFrames = ((FSPCodecClient)(m_FSPCodec)).ReadFromRecvQueue();
					if (listFrames == null)
					{
						goto IL_0039;
					}
					if (NetDebuger.EnableLog)
					{
						num = 0;
						break;
					}
					goto IL_0041;
				case 6:
					{
						listFrames = null;
						return 0;
					}
					IL_0041:
					num = 8;
					break;
					IL_0091:
					num = 9;
					break;
					IL_0039:
					num = 6;
					break;
					IL_0129:
					num = 1;
					break;
				}
			}
		}

		public void Disconnect()
		{
			switch (0)
			{
			}
			m_IsRunning = (byte)(0) != 0;
			m_isConnected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((FSPComponent)(this)).EnableFSPSend = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			m_lastWaitRecvCmdSeq = (uint)(0);
			m_lastWaitRecvCmdTicks = 0;
			m_lastPingDelay = ExprUtility.Multiply((-1691519837), (0));
			try
			{
								goto __obf_state_1219_default;
				__obf_state_1219_2:
					if (m_ThreadSend != null)
					{
						goto __obf_state_1219_5;
					}
					goto IL_00fa;
				__obf_state_1219_4:
					((VGame.Model.UdpSocket)(m_Socket)).Close();
					m_Socket = null;
					return;
				__obf_state_1219_default:
					if (m_ThreadReceive != null)
					{
						goto __obf_state_1219_0;
					}
					goto IL_0114;
				__obf_state_1219_5:
					m_ThreadSend.Interrupt();
					m_ThreadSend.Join(THREAD_JOIN_TIME_OUT);
					m_ThreadSend = null;
					goto IL_00fa;
				__obf_state_1219_0:
					m_ThreadReceive.Interrupt();
					m_ThreadReceive.Join(THREAD_JOIN_TIME_OUT);
					m_ThreadReceive = null;
					goto IL_0114;
				__obf_state_1219_1:
					{
						if (m_Socket != null)
						{
							goto __obf_state_1219_4;
						}
						return;
					}
				IL_00fa:
					goto __obf_state_1219_1;
				IL_0114:
					goto __obf_state_1219_2;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Error((string)(ZString.Concat((string)("[PVP][PVPClient.Disconnect], Exception:"), (Exception)(ex2))));
			}
		}

		private void Thread_Send()
		{
			Exception ex2 = default;
			while (true)
			{
				switch (0)
				{
				}
				if (!m_IsRunning)
				{
					return;
				}
				try
				{
					switch (0)
					{
					default:
						((FSPComponent)(this)).DoSend();
						break;
					}
				}
				catch (Exception ex)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							((FSPComponent)(this)).AddLogError((string)(ZString.Concat((string)("[PVP][PVPClient.Thread_Send]Send Error:"), (string)(ex2.Message))));
							Thread.Sleep(10);
							break;
						default:
							ex2 = ex;
							if (m_IsRunning)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				switch (0)
				{
				}
				bool lockTaken = (byte)(0) != 0;
				try
				{
					switch (0)
					{
					}
					Monitor.Enter(this, ref lockTaken);
					try
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								Monitor.Wait(this, m_SendIntervalDefault);
								break;
							default:
								num = ((!m_UseWifiOptimize) ? 2 : 1);
								continue;
							case 1:
								Monitor.Wait(this, m_SendIntervalWifi);
								break;
							}
							break;
						}
					}
					catch (Exception ex3)
					{
						switch (0)
						{
						}
						Exception ex4 = ex3;
						((FSPComponent)(this)).AddLogError((string)(ZString.Concat((string)("[PVP][PVPClient.Thread_Send]Wait For Send Internal Error:"), (string)(ex4.Message))));
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(this);
					}
				}
			}
		}

		private unsafe void DoSend()
		{
			int num2 = default;
			FrameSync.Network.Core.NetBuffer netBuffer = default;
			bool flag = default;
						goto __obf_state_1220_default;
			__obf_state_1220_5:
				num2 = ((FSPComponent)(this)).SendBuffer((FrameSync.Network.Core.NetBuffer)(netBuffer), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				if (((FSPCodecClient)(m_FSPCodec)).WaitRecvCmdSEQ != 0)
				{
					goto __obf_state_1220_2;
				}
				goto IL_010e;
			__obf_state_1220_12:
				m_lastWaitRecvCmdSeq = ((FSPCodecClient)(m_FSPCodec)).WaitRecvCmdSEQ;
				m_lastWaitRecvCmdTicks = DateTime.Now.Ticks;
				goto IL_010e;
			__obf_state_1220_4:
				if (((FrameSync.Network.Core.NetBuffer)(netBuffer)).Length > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1220_5;
				}
				goto IL_022b;
			__obf_state_1220_0:
				((FSPComponent)(this)).CheckFSPTimeout();
				return;
			__obf_state_1220_2:
				if (m_lastWaitRecvCmdSeq == 0)
				{
					goto __obf_state_1220_1;
				}
				goto IL_010e;
			__obf_state_1220_8:
				m_lastSendFlagTicks = DateTime.Now.Ticks;
				m_lastSendTimeTicks = m_lastSendFlagTicks;
				flag = (byte)(0) != 0;
				netBuffer = ((FSPCodecClient)(m_FSPCodec)).ReadFromSendQueue(out *(bool*)((UIntPtr)(&flag)));
				if (netBuffer != null)
				{
					goto __obf_state_1220_4;
				}
				goto IL_022b;
			__obf_state_1220_11:
				if (m_IsRunning)
				{
					goto __obf_state_1220_0;
				}
				return;
			__obf_state_1220_9:
				Thread.Sleep(ExprUtility.Divide((TEST_SimulateDelayMS), (2)));
				goto IL_01bd;
			__obf_state_1220_default:
				if (TEST_SimulateDelayMS > 0)
				{
					goto __obf_state_1220_9;
				}
				goto IL_01bd;
			__obf_state_1220_1:
				if (num2 > 0)
				{
					goto __obf_state_1220_12;
				}
				goto IL_010e;
			__obf_state_1220_7:
				m_lastSendFlagTicks = 0;
				if (m_EnableFSPTimeout)
				{
					goto __obf_state_1220_11;
				}
				return;
			__obf_state_1220_6:
				netBuffer = null;
				if (m_EnableFSPSend)
				{
					goto __obf_state_1220_8;
				}
				return;
			__obf_state_1220_3:
				{
					((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.DoSend] buffer={0}, CurrentSEQ={1}, ConfirmSEQ={2}, pingSeq={3}"), (((FrameSync.Network.Core.NetBuffer)(netBuffer)).Length), (((FSPCodecClient)(m_FSPCodec)).CurrentSEQ), (((FSPCodecClient)(m_FSPCodec)).ConfirmSEQ), (m_lastWaitRecvCmdSeq))));
					goto IL_022b;
				}
			IL_022b:
				goto __obf_state_1220_7;
			IL_010e:
				if (NetDebuger.EnableLog)
				{
					goto __obf_state_1220_3;
				}
				goto IL_022b;
			IL_01bd:
				goto __obf_state_1220_6;


		}

		private int SendBuffer(FrameSync.Network.Core.NetBuffer buffer, bool isReSend)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (m_UseCheckSum_Send)
					{
						num = ((!isReSend) ? 5 : 4);
						break;
					}
					goto IL_00aa;
				case 5:
					FSPCryptor.AddCheckSum((FrameSync.Network.Core.NetBuffer)(buffer));
					goto IL_00aa;
				case 0:
					((Cryptor)(m_Cryptor)).Encrypt((((FrameSync.Network.Core.NetBuffer)(buffer)).GetBytes()), (((FrameSync.Network.Core.NetBuffer)(buffer)).Length));
					goto IL_0029;
				case 4:
					FSPCryptor.ModifyCheckSum((FrameSync.Network.Core.NetBuffer)(buffer));
					goto IL_00aa;
				default:
					if (m_Cryptor != null && !isReSend)
					{
						num = 0;
						break;
					}
					goto IL_0029;
				case 1:
					{
						int num2 = 0;
						try
						{
							num2 = 0 switch
							{
								_ => ((VGame.Model.UdpSocket)(m_Socket)).SendTo((((FrameSync.Network.Core.NetBuffer)(buffer)).GetBytes()), (((FrameSync.Network.Core.NetBuffer)(buffer)).Length)), 
							};
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								((FSPComponent)(this)).AddLogError((string)(ZString.Concat((string)("[PVP][PVPClient.SendBuffer]"), (string)(ex2.ToString()))));
								break;
							}
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((FSPComponent)(this)).AddLogError((string)(ZString.Format((string)("[PVP][PVPClient.SendBuffer]数据发送失败, IP={0}, Size={1}"), (IPEndPoint)(m_HostEndPoint), (((FrameSync.Network.Core.NetBuffer)(buffer)).Length))));
								break;
							default:
								if (num2 <= 0 && NetDebuger.EnableLog)
								{
									goto IL_016b;
								}
								break;
							}
							break;
							IL_016b:
							num = 0;
						}
						return num2;
					}
					IL_0029:
					num = 2;
					break;
					IL_00aa:
					num = 1;
					break;
				}
			}
		}

		public void SendFSP(short vkey, int clientFrameID, int arg)
		{
			short num = vkey;
			int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = arg;
			((FSPComponent)(this)).SendFSP(((num)), (clientFrameID), (array));
		}

		public void SendFSP(short vkey, int clientFrameID, int[] args)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((FSPCodecClient)(m_FSPCodec)).WriteToSendQueue(((vkey)), (args), (clientFrameID)))
					{
						num = 2;
						break;
					}
					return;
				default:
					if (m_IsRunning)
					{
						num = 0;
						break;
					}
					return;
				case 2:
				{
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						switch (0)
						{
						}
						Monitor.Enter(this, ref lockTaken);
						Monitor.Pulse(this);
						return;
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(this);
						}
					}
				}
				}
			}
		}

		private void CheckFSPTimeout()
		{
			int num;
			if (NetDebuger.EnableLog)
			{
				num = 22;
				goto IL_000c;
			}
			goto IL_0144;
			IL_0144:
			num = 8;
			goto IL_000c;
			IL_000c:
			long num3 = default;
			long ticks = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_IsFSPTimeout = (byte)(0) != 0;
					if (m_FSPTimeoutHandler != null)
					{
						if (NetDebuger.EnableLog)
						{
							num = 20;
							continue;
						}
						goto IL_05bb;
					}
					return;
				case 7:
					if (num3 >= FSP_TIMEOUT_TICKS)
					{
						num = 21;
						continue;
					}
					goto IL_008f;
				case 15:
					m_CheckFSPTimeoutStartTicks = ticks;
					m_CheckFSPTimeoutReconnTicks = ticks;
					m_WaitForSendAuth = (byte)(1) != 0;
					m_bTryingToReconnect = (byte)(1) != 0;
					goto IL_0455;
				case 5:
					m_FSPTimeoutHandler(this, -1);
					return;
				case 9:
					((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.CheckFSPTimeout]Timeout进行中: {0}ms, CurrentSEQ = {1}, ConfirmSEQ = {2}, StartTicks={3}"), (num2), (((FSPCodecClient)(m_FSPCodec)).CurrentSEQ), (((FSPCodecClient)(m_FSPCodec)).ConfirmSEQ), (m_CheckFSPTimeoutStartTicks))));
					goto IL_0455;
				case 3:
					Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.CheckFSPTimeout]Timeout尝试重连, {0}ms, CurrentSEQ = {1}, ConfirmSEQ = {2}"), (num2), (((FSPCodecClient)(m_FSPCodec)).CurrentSEQ), (((FSPCodecClient)(m_FSPCodec)).ConfirmSEQ))));
					return;
				case 23:
					if (m_IsFSPTimeout)
					{
						num = 19;
						continue;
					}
					return;
				case 19:
					if (ExprUtility.Subtract((ticks), (m_CheckFSPTimeoutReconnTicks)) >= FSP_TIMEOUT_TICKS)
					{
						num = 25;
						continue;
					}
					return;
				case 10:
					m_IsFSPTimeout = (byte)(1) != 0;
					num2 = 0;
					if (NetDebuger.EnableLog)
					{
						num = 17;
						continue;
					}
					goto IL_05d3;
				case 17:
					((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.CheckFSPTimeout]Timeout开始! 追加一个授权验证 CurrentSEQ = {0}, ConfirmSEQ = {1}, StartTicks = {2}"), (((FSPCodecClient)(m_FSPCodec)).CurrentSEQ), (((FSPCodecClient)(m_FSPCodec)).ConfirmSEQ), (m_CheckFSPTimeoutStartTicks))));
					goto IL_05d3;
				case 20:
					((FSPComponent)(this)).AddLog((string)("[PVP][PVPClient.CheckFSPTimeout]invoke TimeoutHandler, ms:-1"));
					goto IL_05bb;
				case 4:
					m_CheckFSPTimeoutSeq = ((FSPCodecClient)(m_FSPCodec)).CurrentSEQ;
					num = ((m_CheckFSPTimeoutSeq != ((FSPCodecClient)(m_FSPCodec)).ConfirmSEQ) ? 12 : 2);
					continue;
				case 12:
					m_CheckFSPTimeoutStartTicks = DateTime.Now.Ticks;
					m_CheckFSPTimeoutLastTicks = m_CheckFSPTimeoutStartTicks;
					return;
				case 6:
					((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.CheckFSPTimeout]2秒检测：nowticks={0}, startTicks={1}, d={2}, timeout={3}"), (ticks), (m_CheckFSPTimeoutStartTicks), (num3), ((m_IsFSPTimeout ? ((byte)1) : ((byte)0))) != 0)));
					goto IL_0314;
				case 13:
					m_CheckFSPTimeoutSeq = (uint)(0);
					m_CheckFSPTimeoutStartTicks = 0;
					m_CheckFSPTimeoutReconnTicks = 0;
					m_WaitForSendAuth = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (m_IsFSPTimeout)
					{
						num = 1;
						continue;
					}
					return;
				case 21:
					if (m_IsFSPTimeout)
					{
						if (NetDebuger.EnableLog)
						{
							num = 9;
							continue;
						}
						goto IL_0455;
					}
					num = 10;
					continue;
				case 11:
					num3 = ticks - m_CheckFSPTimeoutStartTicks;
					num2 = (int)ExprUtility.Divide((num3), (10000));
					if (NetDebuger.EnableLog)
					{
						num = 6;
						continue;
					}
					goto IL_0314;
				case 14:
					((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.CheckFSPTimeout]invoke TimeoutHandler, ms:{0}"), (num2))));
					goto IL_0449;
				case 25:
					m_CheckFSPTimeoutReconnTicks = ticks;
					m_WaitForReconnect = (byte)(1) != 0;
					if (NetDebuger.EnableLog)
					{
						num = 3;
						continue;
					}
					return;
				case 8:
					num = ((m_CheckFSPTimeoutSeq != 0) ? 24 : 4);
					continue;
				case 24:
					ticks = DateTime.Now.Ticks;
					num3 = ticks - m_CheckFSPTimeoutLastTicks;
					if (num3 >= CHECK_TIMEOUT_INTERVAL_TICKS)
					{
						num = 16;
						continue;
					}
					return;
				case 2:
					m_CheckFSPTimeoutSeq = (uint)(0);
					return;
				case 0:
					if (m_FSPTimeoutHandler == null)
					{
						goto IL_008f;
					}
					if (NetDebuger.EnableLog)
					{
						num = 14;
						continue;
					}
					goto IL_0449;
				case 16:
					m_CheckFSPTimeoutLastTicks = ticks;
					num = ((m_CheckFSPTimeoutSeq <= ((FSPCodecClient)(m_FSPCodec)).ConfirmSEQ) ? 13 : 11);
					continue;
				case 18:
					{
						m_FSPTimeoutHandler(this, num2);
						goto IL_008f;
					}
					IL_05bb:
					num = 5;
					continue;
					IL_05d3:
					num = 15;
					continue;
					IL_008f:
					num = 23;
					continue;
					IL_0449:
					num = 18;
					continue;
					IL_0314:
					num = 7;
					continue;
					IL_0455:
					num = 0;
					continue;
				}
				break;
			}
			((FSPComponent)(this)).AddLog((string)(ZString.Format((string)("[PVP][PVPClient.CheckFSPTimeout]check, timeoutSeq={0}, CurSeq={1}, ConSeq={2}, starttick={3}, lasttick={4}, reconntick={5}"), (m_CheckFSPTimeoutSeq), (((FSPCodecClient)(m_FSPCodec)).CurrentSEQ), (((FSPCodecClient)(m_FSPCodec)).ConfirmSEQ), (m_CheckFSPTimeoutStartTicks), (m_CheckFSPTimeoutLastTicks), (m_CheckFSPTimeoutReconnTicks))));
			goto IL_0144;
		}

		public void ResetFSPTimeout()
		{
			m_CheckFSPTimeoutStartTicks = DateTime.Now.Ticks;
			m_CheckFSPTimeoutReconnTicks = m_CheckFSPTimeoutStartTicks;
		}

		private void CheckPingValue(long curTicks)
		{
			long num2 = default;
						goto __obf_state_1221_default;
			__obf_state_1221_1:
				((FSPComponent)(this)).UpdatePingValue((num2));
				return;
			__obf_state_1221_default:
				if (m_lastWaitRecvCmdTicks > 0)
				{
					goto __obf_state_1221_2;
				}
				return;
			__obf_state_1221_2:
				num2 = ExprUtility.Divide((curTicks - m_lastWaitRecvCmdTicks), (10000));
				if (num2 > m_lastPingDelay)
				{
					goto __obf_state_1221_1;
				}
				return;


		}

		private void UpdatePingValue(long delay)
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				long num3;
				switch (num)
				{
				default:
					if (delay >= 4095)
					{
						num = 0;
						break;
					}
					num3 = delay;
					goto IL_0040;
				case 0:
					num3 = 4095;
					goto IL_0040;
				case 2:
					{
						delay = num2;
						m_lastPingDelay = (int)delay;
						return;
					}
					IL_0040:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		public void AddLog(string log)
		{
			if (!NetDebuger.EnableLog)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_logCollection == null)
					{
						num = 1;
						break;
					}
					goto IL_0045;
				case 1:
					m_logCollection = new StringBuilder();
					goto IL_0045;
				case 2:
					{
						StringBuilder logCollection = m_logCollection;
						bool lockTaken = (byte)(0) != 0;
						try
						{
							switch (0)
							{
							}
							Monitor.Enter(logCollection, ref lockTaken);
							m_logCollection.AppendFormat("[L] {0} {1}\r\n", DateTime.Now.ToString("HH:mm:ss.fff"), log);
							return;
						}
						finally
						{
							if (lockTaken)
							{
								Monitor.Exit(logCollection);
							}
						}
					}
					IL_0045:
					num = 2;
					break;
				}
			}
		}

		public void AddLogError(string log)
		{
			if (!NetDebuger.EnableLog)
			{
				return;
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_logCollection = new StringBuilder();
					goto IL_0033;
				default:
					if (m_logCollection == null)
					{
						num = 1;
						break;
					}
					goto IL_0033;
				case 0:
					{
						StringBuilder logCollection = m_logCollection;
						bool lockTaken = (byte)(0) != 0;
						try
						{
							switch (0)
							{
							}
							Monitor.Enter(logCollection, ref lockTaken);
							m_logCollection.AppendFormat("[E] {0} {1}\r\n", DateTime.Now.ToString("HH:mm:ss.fff"), log);
							return;
						}
						finally
						{
							if (lockTaken)
							{
								Monitor.Exit(logCollection);
							}
						}
					}
					IL_0033:
					num = 0;
					break;
				}
			}
		}

		public void PrintLog()
		{
			if (!NetDebuger.EnableLog)
			{
				return;
			}
			int num = 0;
			string text;
			while (true)
			{
				switch (num)
				{
				default:
					text = string.Empty;
					if (m_logCollection != null)
					{
						goto IL_0040;
					}
					break;
				case 1:
				{
					StringBuilder logCollection = m_logCollection;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						switch (0)
						{
						default:
							Monitor.Enter(logCollection, ref lockTaken);
							text = m_logCollection.ToString();
							m_logCollection.Length = ExprUtility.Multiply((-1691519837), (0));
							break;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(logCollection);
						}
					}
					break;
				}
				}
				break;
				IL_0040:
				num = 1;
			}
			switch (0)
			{
			}
			Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.PrintLog], SendFlag:{0}, SendTicks:{1}, RecvTicks:{2}, CurTicks:{3}, DELAY:{4} \r\n{5}"), (m_lastSendFlagTicks), (m_lastSendTimeTicks), (m_lastRecvTimeTicks), (DateTime.Now.Ticks), (m_lastPingDelay), (string)(text))));
		}
	}
}
