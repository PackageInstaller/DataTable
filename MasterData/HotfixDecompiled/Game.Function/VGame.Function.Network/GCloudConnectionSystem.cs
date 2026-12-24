namespace VGame.Function.Network
{
	[FriendOf(typeof(GCloudConnection))]
	public static class GCloudConnectionSystem
	{
		[EntitySystem]
		public class VGame_Model_Network_GCloudConnection_AwakeSystem : AwakeSystem<GCloudConnection>
		{
			protected override void Awake(GCloudConnection self)
			{
				GCloudConnectionSystem.Awake((GCloudConnection)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <QueryHostByName>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string host;

			public GCloudConnection self;

			private TaskAwaiter<(string ipv4, string ipv6)> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					OnConnectErrorDelegate onConnectErrorDelegate2 = default;
					string text3 = default;
					string text = default;
					TaskAwaiter<(string, string)> taskAwaiter = default;
					ConnectorResult connectorResult = default;
					string text2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							UnityEngine.Debug.LogWarning(("[Network] Apollo connector is null, CreateConnector failed!"));
							OnConnectErrorDelegate onConnectErrorDelegate = ((GCloudConnection)(self)).OnErrorCallback;
							if (onConnectErrorDelegate == null)
							{
								onConnectErrorDelegate2 = onConnectErrorDelegate;
								num2 = 11;
							}
							else
							{
								onConnectErrorDelegate2 = onConnectErrorDelegate;
								num2 = 8;
							}
							continue;
						}
						default:
							text3 = null;
							text = null;
							taskAwaiter = ((HttpDnsManager)(Singleton<HttpDnsManager>.Instance)).QueryHostByNameAsync((string)(host)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 10;
								continue;
							}
							break;
						case 8:
							onConnectErrorDelegate2(self, 1836908196 ^ 0x6D7CFE6F, (NET_ERROR_TYPE)5, (OperationType)ExprUtility.Xor((-2097817526), (-2097817525)));
							goto end_IL_0030;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<(string, string)>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 15:
							UnityEngine.Debug.LogWarning(("[Network] _OnHttpDnsResult Failed, 将直接将hostname传入给GCloudConnector!"));
							goto IL_0415;
						case 5:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							break;
						case 13:
							GCloudConnectionSystem.ClearTimeoutFuncs((GCloudConnection)(self));
							UnityEngine.Debug.LogWarning((ZString.Concat((string)("[Connect] Connect Failed With Result "), (string)(connectorResult.ToString()))));
							if (((GCloudConnection)(self)).OnErrorCallback != null)
							{
								num2 = 9;
								continue;
							}
							goto end_IL_0030;
						case 14:
							(text3, text) = taskAwaiter.GetResult();
							self.isHttpDns = (byte)(0) != 0;
							text2 = ((GCloudConnection)(self)).URL;
							if (string.IsNullOrEmpty(text3))
							{
								num2 = 4;
								continue;
							}
							goto IL_042b;
						case 9:
							GCloudConnection.LastErrorDetail = ZString.Concat((string)("Connector - Extend:"), (connectorResult.Extend), (string)(", Extend2:"), (connectorResult.Extend2), (string)(", Reason:"), (string)(connectorResult.Reason));
							((GCloudConnection)(self)).OnErrorCallback(self, (int)connectorResult.ErrorCode, (NET_ERROR_TYPE)5, (OperationType)ExprUtility.Xor((-2097817526), (-2097817525)));
							goto end_IL_0030;
						case 7:
							GCloudConnectionSystem.CreateConnection((GCloudConnection)(self));
							num2 = ((self.connector != null) ? 1 : 2);
							continue;
						case 12:
							Log.LogInfo((string)(ZString.Concat((string)("[Network] _OnHttpDnsResult Success, ipv4 = "), (string)(text3), (string)(" , ipv6 = "), (string)(text))));
							num2 = (string.IsNullOrEmpty(text3) ? 0 : 6);
							continue;
						case 6:
							text2 = ZString.Concat((string)(self.proto), (string)(text3), (string)(":"), (string)(self.port));
							goto IL_0415;
						case 0:
							text2 = ZString.Concat((string)(self.proto), (string)("["), (string)(text), (string)("]:"), (string)(self.port));
							goto IL_0415;
						case 1:
						{
							self.isConnecting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							ChannelType platform = ((GCloudConnection)(self)).Config.Platform;
							GCloudConnection.LastConnectUrl = text2;
							Log.LogInfo((string)(ZString.Concat((string)("[Network] lastConnectUrl = "), (string)(GCloudConnection.LastConnectUrl))));
							connectorResult = ((IConnector)(self.connector)).Connect(((int)platform), (string)(text2), (((byte)(1))) != 0);
							if (!((ConnectorResult)(connectorResult)).IsSuccess())
							{
								num2 = 13;
								continue;
							}
							goto end_IL_0030;
						}
						case 11:
							goto end_IL_0030;
						case 4:
							{
								if (!string.IsNullOrEmpty(text))
								{
									goto IL_042b;
								}
								num2 = 15;
								continue;
							}
							IL_0415:
							num2 = 7;
							continue;
							IL_042b:
							num2 = 12;
							continue;
						}
						num2 = 14;
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[EntitySystem]
		private static void Awake(this GCloudConnection self)
		{
			self.receiveStream = new NetStream(self.maxReceiveBufferSize);
		}

		public static void Connect(this GCloudConnection self, bool IgMSDKLogin = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((GCloudConnection)(self)).DisconnectError = (0);
					num = (IgMSDKLogin ? 1 : 2);
					break;
				case 1:
					GCloudConnectionSystem.ApolloConnect((GCloudConnection)(self), (0));
					return;
				case 2:
					GCloudConnectionSystem.ApolloConnect((GCloudConnection)(self), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
			}
		}

		private static void ApolloConnect(this GCloudConnection self, int code)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((GCloudConnection)(self)).OnErrorCallback == null)
					{
						return;
					}
					num = 7;
					break;
				case 5:
					if (!self.isConnecting)
					{
						num = 2;
						break;
					}
					return;
				default:
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_GCloudAuthorizationResult
					{
						Code = code
					}));
					num = ((code != 0) ? 6 : 5);
					break;
				case 3:
					UnityEngine.Debug.LogWarning(("[Network] Connection is _isHttpDns."));
					return;
				case 2:
					if (!self.isConnected)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((GCloudConnection)(self)).DisconnectError = (0);
					GCloudConnectionSystem._DestroyConnection((GCloudConnection)(self));
					num = (self.isHttpDns ? 3 : 0);
					break;
				case 7:
					((GCloudConnection)(self)).OnErrorCallback(self, code, (NET_ERROR_TYPE)5, (OperationType)3);
					return;
				case 0:
					((GCloudConnection)(self)).ConnectionVersion = (((IdGenerater)(Singleton<IdGenerater>.Instance)).GenerateInstanceId());
					self.isHttpDns = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ETTask)(GCloudConnectionSystem.QueryHostByName((GCloudConnection)(self), (string)(self.host)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<QueryHostByName>d__3))]
		private unsafe static ETTask QueryHostByName(this GCloudConnection self, string host)
		{
			<QueryHostByName>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.host = host;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GCloudConnectionSystem.<QueryHostByName>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void CreateConnection(this GCloudConnection self)
		{
			try
			{
				switch (0)
				{
				default:
					self.connector = ((IGCloud)(IGCloud.Instance)).CreateConnector((ConnectorType)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (((byte)(0))) != 0, (0));
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogError((ex.Message));
					break;
				}
			}
			int num = 3;
			Action<IConnector> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (self.connector != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					((IConnector)(self.connector)).ConnectEvent += (ResultEventHandler)(new ResultEventHandler(self.OnConnected));
					((IConnector)(self.connector)).DisconnectEvent += (ResultEventHandler)(new ResultEventHandler(self.OnDisconnected));
					((IConnector)(self.connector)).StateChangedEvent += (StateChangedEventHandler)(new StateChangedEventHandler(self.OnStateChanged));
					ConnectorInitInfo connectorInitInfo = new ConnectorInitInfo();
					connectorInitInfo.MaxSendMessageSize = (uint)(102400);
					connectorInitInfo.MaxRecvMessageSize = (uint)(102400);
					connectorInitInfo.EncMethod = (EncryptMethod)3;
					connectorInitInfo.KeyMakingMethod = (KeyMaking)2;
					connectorInitInfo.DH = "";
					connectorInitInfo.Timeout = (uint)(10);
					connectorInitInfo.ClearBufferWhenReconnect = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((IConnector)(self.connector)).Initialize((ConnectorInitInfo)(connectorInitInfo));
					((IConnector)(self.connector)).SetProtocolVersion((ExprUtility.Multiply((-1698596379), (-1555418321))), (11));
					Action<IConnector> action2 = ((GCloudConnection)(self)).SetupAuth;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 2;
					}
					break;
				}
				case 2:
					action(self.connector);
					return;
				}
			}
		}

		private static void OnConnected(this GCloudConnection self, ConnectorResult result)
		{
			int num = 9;
			System.Action action2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					self.failedHost = self.host;
					self.failedCount = 1;
					goto IL_0155;
				case 2:
					num = 0;
					break;
				case 7:
					self.failedCount += 1;
					goto IL_0155;
				default:
				{
					object[] array = new object[2];
					array[0] = result.ToString();
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((GCloudConnection)(self)).URL;
					UnityEngine.Debug.LogFormat((string)("[Login] ApolloConnection,  OnConnected, ret:{0}, url:{1}"), (array));
					GCloudConnectionSystem.ClearTimeoutFuncs((GCloudConnection)(self));
					num = ((!((ConnectorResult)(result)).IsSuccess()) ? 1 : 10);
					break;
				}
				case 4:
					((GCloudConnection)(self)).OnConnectedCallback(self);
					return;
				case 1:
					Log.LogWarning((string)(ZString.Concat((string)("[Login] ApolloConnection, Connect fail. Result = "), (string)(result.ToString()), (string)(((GCloudConnection)(self)).URL))));
					num = ((self.failedHost == self.host) ? 7 : 5);
					break;
				case 3:
					GCloudConnection.LastErrorDetail = ZString.Concat((string)("Connector - Extend:"), (result.Extend), (string)(", Extend2:"), (result.Extend2), (string)(", Reason:"), (string)(result.Reason));
					((GCloudConnection)(self)).OnErrorCallback(self, (int)result.ErrorCode, (NET_ERROR_TYPE)5, (OperationType)(1));
					return;
				case 8:
					action2();
					goto case 2;
				case 6:
					if (((GCloudConnection)(self)).OnErrorCallback != null)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if (((GCloudConnection)(self)).OnConnectedCallback != null)
					{
						num = 4;
						break;
					}
					return;
				case 10:
					{
						self.isConnected = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						System.Action action = ((GCloudConnection)(self)).OnAuthenticated;
						if (action == null)
						{
							action2 = action;
							num = 2;
						}
						else
						{
							action2 = action;
							num = 8;
						}
						break;
					}
					IL_0155:
					num = 6;
					break;
				}
			}
		}

		private static void OnDisconnected(this GCloudConnection self, ConnectorResult result)
		{
						goto __obf_state_202_default;
			__obf_state_202_2:
				((GCloudConnection)(self)).Disconnect();
				return;
			__obf_state_202_3:
				((GCloudConnection)(self)).DoReceive();
				goto IL_0021;
			__obf_state_202_0:
				((GCloudConnection)(self)).DisconnectError = ((int)result.ErrorCode);
				Log.LogWarning((string)(ZString.Concat((string)("Disconnected. Result = "), (string)(result.ToString()), (string)(", Extend: "), (result.Extend), (string)(", Extend2: "), (result.Extend2), (string)(" Url ="), (string)(((GCloudConnection)(self)).URL))));
				GCloudConnectionSystem.ClassifyDisconnectError((GCloudConnection)(self), (ConnectorResult)(result));
				if ((ConnectorResult)(result) != (ConnectorErrorCode)(2))
				{
					goto __obf_state_202_3;
				}
				goto IL_0021;
			__obf_state_202_default:
				{
					if (((GCloudConnection)(self)).IsConnected)
					{
						goto __obf_state_202_0;
					}
					return;
				}
			IL_0021:
				goto __obf_state_202_2;


		}

		private static void OnStateChanged(this GCloudConnection self, ConnectorState state, ConnectorResult result)
		{
			int num = 5;
			Action<ConnectorState, ConnectorResult> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					Log.LogInfo((string)(ZString.Concat((string)("=[GCloudConnection] Connected: "), ((((IConnector)(self.connector)).Connected ? ((byte)1) : ((byte)0))) != 0, (string)(", State: "), (ConnectorState)((int)state), (string)(", ErrorCode: "), (ConnectorErrorCode)((int)result.ErrorCode), (string)(", Extend: "), (result.Extend), (string)(", Extend2: "), (result.Extend2))));
					switch (state)
					{
					case ConnectorState.Error:
						num = 1;
						goto end_IL_0007;
					case ConnectorState.Reconnected:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_010e;
				case 6:
					GCloudConnectionSystem.OnError((GCloudConnection)(self), (ConnectorResult)(result));
					goto IL_010e;
				case 1:
					GCloudConnectionSystem.ClassifyDisconnectError((GCloudConnection)(self), (ConnectorResult)(result));
					GCloudConnectionSystem.OnError((GCloudConnection)(self), (ConnectorResult)(result));
					goto IL_010e;
				case 3:
				{
					Action<ConnectorState, ConnectorResult> action2 = ((GCloudConnection)(self)).OnStateChangedNotify;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 4;
					}
					break;
				}
				case 2:
					return;
				case 0:
					if (!((ConnectorResult)(result)).IsSuccess())
					{
						num = 6;
						break;
					}
					goto IL_010e;
				case 4:
					{
						action(state, result);
						return;
					}
					IL_010e:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private static void ClassifyDisconnectError(this GCloudConnection self, ConnectorResult result)
		{
			int num = 8;
			ConnectorErrorCode errorCode = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (result.Extend == 7)
					{
						num = 9;
						break;
					}
					return;
				case 0:
					self.isGoToLogin = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 1:
					if (errorCode != (ConnectorErrorCode)(213))
					{
						goto IL_0039;
					}
					return;
				case 5:
					if (errorCode != (ConnectorErrorCode)2)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					switch (ExprUtility.Subtract(((int)errorCode), (204)))
					{
					case 1:
						num = 7;
						goto end_IL_0007;
					case 0:
					case 3:
						return;
					}
					goto IL_0039;
				case 6:
					self.isGoToLogin = (byte)(1) != 0;
					return;
				case 9:
					self.isGoToLogin = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 3:
					if (NetErrorUtils.IsTokenError((ConnectorErrorCode)((int)result.ErrorCode)))
					{
						num = 0;
						break;
					}
					return;
				default:
					self.isGoToLogin = (byte)(0) != 0;
					errorCode = result.ErrorCode;
					num = (((int)errorCode > (207)) ? 2 : 5);
					break;
				case 2:
					{
						num = ((errorCode != (ConnectorErrorCode)(212)) ? 1 : 6);
						break;
					}
					IL_0039:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private static void OnError(this GCloudConnection self, ConnectorResult result)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_GCloudConnectTimeout
					{
						Url = GCloudConnection.LastConnectUrl
					}));
					return;
				case 4:
					if (((GCloudConnection)(self)).OnErrorCallback != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					GCloudConnection.LastErrorDetail = ZString.Concat((string)("Connector - Extend:"), (result.Extend), (string)(", Extend2:"), (result.Extend2), (string)(", Reason:"), (string)(result.Reason));
					((GCloudConnection)(self)).OnErrorCallback(self, (int)result.ErrorCode, (NET_ERROR_TYPE)5, (OperationType)(0));
					if ((ConnectorResult)(result) == (ConnectorErrorCode)(3))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					GCloudConnectionSystem.OnDisconnected((GCloudConnection)(self), (ConnectorResult)(result));
					return;
				default:
					GCloudConnectionSystem.ClearTimeoutFuncs((GCloudConnection)(self));
					Log.LogWarning((string)(ZString.Concat((string)("Error. Result = "), (string)(result.ToString()))));
					num = (((GCloudConnection)(self)).IsConnected ? 2 : 4);
					break;
				}
			}
		}

		private static void _DestroyConnection(this GCloudConnection self)
		{
						goto __obf_state_203_default;
			__obf_state_203_2:
				((IConnector)(self.connector)).Disconnect();
				goto IL_00f3;
			__obf_state_203_3:
				if (((IConnector)(self.connector)).Connected)
				{
					goto __obf_state_203_2;
				}
				goto IL_00f3;
			__obf_state_203_1:
				((IConnector)(self.connector)).ConnectEvent -= (ResultEventHandler)(new ResultEventHandler(self.OnConnected));
				((IConnector)(self.connector)).DisconnectEvent -= (ResultEventHandler)(new ResultEventHandler(self.OnDisconnected));
				((IConnector)(self.connector)).StateChangedEvent -= (StateChangedEventHandler)(new StateChangedEventHandler(self.OnStateChanged));
				((IGCloud)(IGCloud.Instance)).DestroyConnector((IConnector)(self.connector));
				self.connector = null;
				self.isConnected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				self.isConnecting = (byte)(0) != 0;
				return;
			__obf_state_203_default:
				{
					if (self.connector != null)
					{
						goto __obf_state_203_3;
					}
					return;
				}
			IL_00f3:
				goto __obf_state_203_1;


		}

		public static void Disconnect(this GCloudConnection self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((GCloudConnection)(self)).OnDisconnectedCallback != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((GCloudConnection)(self)).OnDisconnectedCallback(self);
					return;
				}
				bool isConnected = self.isConnected;
				GCloudConnectionSystem._DestroyConnection((GCloudConnection)(self));
				GCloudConnectionSystem.ClearTimeoutFuncs((GCloudConnection)(self));
				if (isConnected)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public static void DisconnectByClient(this GCloudConnection self, int errorCode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.isConnected)
					{
						return;
					}
					break;
				case 1:
					self.isGoToLogin = (byte)(0) != 0;
					((GCloudConnection)(self)).DisconnectError = (errorCode);
					((GCloudConnection)(self)).Disconnect();
					return;
				}
				num = 1;
			}
		}

		private static void ClearTimeoutFuncs(this GCloudConnection self)
		{
			self.isConnecting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static bool IsGoToLogin(this GCloudConnection self)
		{
			return self.isGoToLogin;
		}

		public static bool IsTokenExist(this GCloudConnection self, int platformId)
		{
			return (byte)(0) != 0;
		}

		public static void Login(this GCloudConnection self)
		{
		}

		public static bool SetAccount(this GCloudConnection self, int platformId)
		{
			return (byte)(1) != 0;
		}

		public unsafe static void DoReceive(this GCloudConnection self)
		{
			bool flag = default;
			int count = default;
			int num2 = default;
			bool flag2 = default;
			long position = default;
						goto __obf_state_204_default;
			__obf_state_204_default:
				if (self.connector == null)
				{
					return;
				}
				goto __obf_state_204_3;
			__obf_state_204_1:
				flag = ((IConnector)(self.connector)).Read(ref self.recieveBuffer, ref *(int*)((UIntPtr)(&count)));
				if (self.recieveBuffer != null)
				{
					goto __obf_state_204_2;
				}
				goto IL_0091;
			__obf_state_204_6:
				self.recieveBuffer = new byte[self.maxReceiveBufferSize];
				goto IL_01ba;
			__obf_state_204_5:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				count = 0;
				if (self.recieveBuffer == null)
				{
					goto __obf_state_204_6;
				}
				goto IL_01ba;
			__obf_state_204_2:
				self.receiveStream.Write(self.recieveBuffer, 0, count);
				flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_0091;
			__obf_state_204_0:
				((GCloudConnection)(self)).OnDatagramArrive(self.receiveStream);
				((NetStream)(self.receiveStream)).PositionToZero((self.ResetReceiveBufferSize));
				return;
			__obf_state_204_3:
				position = self.receiveStream.Position;
				flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				num2 = 0;
				flag = (byte)(0) != 0;
				goto IL_01d2;
			__obf_state_204_4:
				{
					self.receiveStream.Position = position;
					if (((GCloudConnection)(self)).OnDatagramArrive != null)
					{
						goto __obf_state_204_0;
					}
					return;
				}
			IL_0091:
				if (!flag)
				{
					if (!flag2)
					{
						return;
					}
					goto __obf_state_204_4;
				}
				goto IL_01d2;
			IL_01d2:
				goto __obf_state_204_5;
			IL_01ba:
				goto __obf_state_204_1;


		}

		public static bool DoSend(this GCloudConnection self, ClientHead head, object message, MemoryStream bodyStream)
		{
			int num = 6;
			byte[] array = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((GCloudConnection)(self)).OnErrorCallback(self, 2, (NET_ERROR_TYPE)2, (OperationType)2);
					goto IL_010f;
				case 5:
					return (byte)(0) != 0;
				default:
					((ClientHead)(head)).WriteBytes((self.outheadArr));
					self.messageStream.Write(self.outheadArr, ExprUtility.Multiply((-1691519837), (0)), self.outheadArr.Length);
					bodyStream.WriteTo(self.messageStream);
					array = new byte[self.messageStream.Length];
					_ = self.messageStream.Length;
					Array.Copy(self.messageStream.GetBuffer(), array, self.messageStream.Length);
					GCloudConnectionSystem.clearStreams((GCloudConnection)(self));
					num = ((self.connector != null) ? 1 : 3);
					break;
				case 2:
					if (((GCloudConnection)(self)).OnErrorCallback != null)
					{
						num = 4;
						break;
					}
					goto IL_010f;
				case 1:
					num = (((IConnector)(self.connector)).Write((array), (array.Length)) ? 0 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_010f:
					num = 5;
					break;
				}
			}
		}

		public static bool TryDoSend(this GCloudConnection self, uint cmdId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = (((GCloudConnection)(self)).IsConnected ? 1 : 0);
			}
		}

		private static void clearStreams(this GCloudConnection self)
		{
			self.messageStream.Position = ExprUtility.Multiply((-1691519837), (0));
			self.messageStream.SetLength(0);
		}
	}
}
