namespace VGame.Function.Network
{
	[FriendOf(typeof(ZoneSession))]
	public static class ZoneSessionSystem
	{
		[EntitySystem]
		public class VGame_Model_Network_ZoneSession_AwakeSystem : AwakeSystem<ZoneSession>
		{
			protected override void Awake(ZoneSession self)
			{
				ZoneSessionSystem.Awake((ZoneSession)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoReloginAfterReconnect>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneSession self;

			private long <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = ((ZoneSession)(self)).ConnectionVersion;
					}
					try
					{
						int num2 = ((num != 0) ? 14 : 6);
						int num4 = default;
						ETTask<NetworkResult<ZoneLoginResp>> eTTask = default;
						NetworkResult<ZoneLoginResp> networkResult = default;
						IResp resp = default;
						while (true)
						{
							int num5;
							switch (num2)
							{
							case 5:
							{
								int num3 = num4;
								Log.Warning((string)(ZString.Concat((string)("[ZoneSession] 重连后重新登录失败, retCode="), (num3))));
								((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_OnZoneDisconnect
								{
									data = num3
								}));
								ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
								goto end_IL_006d;
							}
							default:
								Log.Info((string)("[ZoneSession] 重连成功，开始重新登录 Zone Server..."));
								eTTask = ((ETTask<NetworkResult<ZoneLoginResp>>)(LoginHelper.Login((ZoneLoginReq)(LoginHelper.CreateLoginRequest((ZoneSession)(self), ((uint)2), (string)(""), (EnumGenderType)(ExprUtility.Multiply((-1691519837), (0))))), (ZoneSession)(self), (null), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null), (ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_02ab;
							case 6:
								eTTask = (ETTask<NetworkResult<ZoneLoginResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02ab;
							case 13:
								if (((ZoneSession)(self)).ConnectionVersion == <version>5__2)
								{
									num2 = 2;
									continue;
								}
								goto IL_01dc;
							case 2:
								if (((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->ErrorCode == (1))
								{
									goto IL_01dc;
								}
								num2 = 10;
								continue;
							case 9:
								Log.Info((string)("[ZoneSession] 重连后重新登录成功"));
								((ZoneSession)(self)).CompleteRecovery();
								goto end_IL_006d;
							case 7:
								if (((ZoneSession)(self)).IsConnectReconnecting())
								{
									goto end_IL_006d;
								}
								num2 = 13;
								continue;
							case 12:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneLoginResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								num5 = ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode;
								break;
							case 0:
								num5 = ((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->ErrorCode;
								break;
							case 8:
								if (((IResp)(resp)).RetInfo != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_02e8;
							case 10:
								num2 = ((!((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 9);
								continue;
							case 11:
								networkResult = ((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).GetResult();
								if (((Entity)(self)).IsDisposed)
								{
									goto end_IL_006d;
								}
								num2 = 7;
								continue;
							case 4:
								ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
								goto end_IL_006d;
							case 3:
								{
									resp = ((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->Data;
									if (resp != null)
									{
										num2 = 8;
										continue;
									}
									goto IL_02e8;
								}
								IL_02ab:
								num2 = 11;
								continue;
								IL_01dc:
								num2 = 4;
								continue;
								IL_02e8:
								num2 = 0;
								continue;
							}
							num4 = num5;
							num2 = 5;
							continue;
							end_IL_006d:
							break;
						}
					}
					catch (Exception ex)
					{
						int num2 = 3;
						Exception ex2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								ex2 = ex;
								if (!((Entity)(self)).IsDisposed)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								if (((ZoneSession)(self)).IsConnectReconnecting())
								{
									break;
								}
								num2 = 1;
								continue;
							case 1:
								num2 = ((((ZoneSession)(self)).ConnectionVersion == <version>5__2) ? 4 : 0);
								continue;
							case 0:
								ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
								break;
							case 4:
								Log.Warning((string)(ZString.Concat((string)("[ZoneSession] DoReloginAfterReconnect exception: "), (Exception)(ex2))));
								((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_OnZoneDisconnect
								{
									data = self._DisConnectError
								}));
								ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitRecoveryAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ZoneSession self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010a;
						case 4:
						{
							ETTask<bool> eTTask2 = ETTask<bool>.Create((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							self.recoveryWaiters.Add(eTTask2);
							eTTask = ((ETTask<bool>)(eTTask2)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_010a;
						}
						default:
							num2 = ((!self.isRecovering) ? 5 : 4);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_010a:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ZoneBeat>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneSession self;

			private GCloudConnection <conn>5__2;

			private ServerTimeClock.CalibrationToken <token>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_01d5;
					}
					int num2 = 6;
					float realtimeSinceStartup = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							self._forceBeat = (byte)(0) != 0;
							goto end_IL_002d;
						case 5:
							num2 = ((!self._heartbeatInFlight) ? 4 : 7);
							continue;
						case 3:
							Log.Info((string)("[ZoneBeat] 未登录，不发送心跳包"));
							goto end_IL_002d;
						case 0:
							self._forceBeat = (byte)(0) != 0;
							self._lastBeatTime = realtimeSinceStartup;
							num2 = ((!self._islogin) ? 3 : 1);
							continue;
						case 2:
							if (realtimeSinceStartup - self._lastBeatTime < self._BeatInterval)
							{
								goto end_IL_002d;
							}
							goto IL_00b6;
						default:
							if (!((ZoneSession)(self)).IsConnOK)
							{
								goto end_IL_002d;
							}
							num2 = 5;
							continue;
						case 4:
							realtimeSinceStartup = ET.Game.realtimeSinceStartup;
							if (!self._forceBeat)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b6;
						case 1:
							{
								Log.Info((string)(ZString.Concat((string)("[ZoneBeat] 发送心跳包了...."), (Time.time))));
								<conn>5__2 = self.zoneConn;
								self._heartbeatInFlight = (byte)(1) != 0;
								break;
							}
							IL_00b6:
							num2 = 0;
							continue;
						}
						goto IL_01d5;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_01d5:
					NetworkResult<ZoneHeartBeatResp> networkResult = default;
					try
					{
						num2 = ((num != 0) ? 4 : 2);
						ETTask<NetworkResult<ZoneHeartBeatResp>> eTTask = default;
						ZoneHeartBeatResp zoneHeartBeatResp = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								((ZoneSession)(self)).SyncServerTimeToTimeHelper();
								goto end_IL_01d5;
							case 0:
								networkResult = ((ETTask<NetworkResult<ZoneHeartBeatResp>>)(eTTask)).GetResult();
								num2 = (((NetworkResult<ZoneHeartBeatResp>*)((nint)(&networkResult)))->IsSuccess ? 3 : 5);
								continue;
							case 1:
								if (((ServerTimeClock)(((ZoneSession)(self)).ServerTimeClock)).Calibrate((((ZoneHeartBeatResp)(zoneHeartBeatResp)).SvrTime), (<token>5__3)))
								{
									num2 = 6;
									continue;
								}
								goto end_IL_01d5;
							default:
								<token>5__3 = ((ServerTimeClock)(((ZoneSession)(self)).ServerTimeClock)).BeginCalibration();
								eTTask = ((ETTask<NetworkResult<ZoneHeartBeatResp>>)(((NetworkComponent)(self.networkManager)).SendAsync<ZoneHeartBeatResp>(((uint)(51384322)), (IMsg)(((ZoneSession)(self)).beatReq), (((byte)(0))) != 0, (-652000555), (-1), (NetworkErrorHandle)(HeartbeatSendErrorHandler), (NetworkReceiveErrorHandle)(HeartbeatReceiveErrorHandler)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneHeartBeatResp>>)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_0249;
							case 7:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneHeartBeatResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								zoneHeartBeatResp = ((NetworkResult<ZoneHeartBeatResp>*)((nint)(&networkResult)))->Data;
								if (zoneHeartBeatResp != null)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_01d5;
							case 2:
								eTTask = (ETTask<NetworkResult<ZoneHeartBeatResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0249;
							case 5:
								{
									<token>5__3 = default;
									break;
								}
								IL_0249:
								num2 = 0;
								continue;
							}
							break;
						}
						goto IL_0485;
						end_IL_01d5:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								self._heartbeatInFlight = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					goto end_IL_0024;
					IL_0485:
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							ZoneSessionSystem.OnHeartbeatFailed((ZoneSession)(self), (GCloudConnection)(<conn>5__2), (((NetworkResult<ZoneHeartBeatResp>*)((nint)(&networkResult)))->ErrorCode));
							goto end_IL_0443;
						case 2:
							if (((NetworkResult<ZoneHeartBeatResp>*)((nint)(&networkResult)))->ErrorCode == 2)
							{
								break;
							}
							goto end_IL_0443;
						default:
							if (((NetworkResult<ZoneHeartBeatResp>*)((nint)(&networkResult)))->ErrorCode != 3)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						num2 = 0;
						continue;
						end_IL_0443:
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<conn>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<conn>5__2 = null;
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

		private static readonly NetworkErrorHandle HeartbeatSendErrorHandler = (NET_ERROR_TYPE errorType) =>
		{
			Log.Warning((string)(ZString.Concat((string)("[ZoneBeat] 心跳发送失败, errorType="), (NET_ERROR_TYPE)((int)errorType))));
		};

		private static readonly NetworkReceiveErrorHandle HeartbeatReceiveErrorHandler = (string retMsg, int retCode) =>
		{
			Log.Warning((string)(ZString.Concat((string)("[ZoneBeat] 心跳返回错误, retCode="), (retCode), (string)(", retMsg="), (string)(retMsg))));
		};

		[EntitySystem]
		private static void Awake(this ZoneSession self)
		{
			self.networkManager = ((Entity)(((Entity)(self)).Parent)).GetComponent<NetworkComponent>();
			self._beginTime = ET.Game.realtimeSinceStartup;
			int num = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((392712500));
			Reconnector reconnector = ((Entity)(self)).AddChild<Reconnector>((((byte)num)) != 0);
			TraceRt.ViewExit();
			self._reconnector = reconnector;
			((Reconnector)(self._reconnector)).Feedback = (IReconnectorFeedback)(ClientReconnectorFeedback.Instance);
			((Reconnector)(self._reconnector)).IgMSDKLogin = (((byte)(1))) != 0;
		}

		public static void Update(this ZoneSession self)
		{
			((ETTask)(((ZoneSession)(self)).ZoneBeat())).Coroutine();
		}

		public static GCloudConnection CreateZoneConnection(this ZoneSession self, string url = "")
		{
			self.zoneConn = ((NetworkComponent)(self.networkManager)).CreateConnection((2), (string)(url), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(1))) != 0);
			return self.zoneConn;
		}

		public static void ZoneDisconnect(this ZoneSession self, int code)
		{
						goto __obf_state_194_default;
			__obf_state_194_2:
				{
					Log.Info((string)(ZString.Concat((string)("[ZoneConnection] remove _OnDisconnected function! connected is "), ((((GCloudConnection)(self.zoneConn)).IsConnected ? ((byte)1) : ((byte)0))) != 0)));
					self._isReconnectedCheckStart = (byte)(0) != 0;
					GCloudConnection zoneConn = self.zoneConn;
					((GCloudConnection)(zoneConn)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Remove(((GCloudConnection)(zoneConn)).OnDisconnectedCallback, new OnDisconnectedDelegate(self._OnDisconnected)));
					((GCloudConnection)(self.zoneConn)).DisconnectError = (code);
					((GCloudConnection)(self.zoneConn)).Disconnect();
					goto IL_001d;
				}
			__obf_state_194_default:
				((ZoneSession)(self)).ServerPushError = (code);
				if (((ZoneSession)(self)).IsConnOK)
				{
					goto __obf_state_194_2;
				}
				goto IL_001d;
			__obf_state_194_1:
				{
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
					return;
				}
			IL_001d:
				goto __obf_state_194_1;


		}

		public static bool ZoneLogin(this ZoneSession self)
		{
			int num = 1;
			NetworkComponent networkComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = 6;
					break;
				default:
					if (!self._islogin)
					{
						num = 0;
						break;
					}
					goto IL_005c;
				case 4:
					((NetworkComponent)(networkComponent)).ResetDisconnectPopupState();
					goto case 2;
				case 5:
				{
					self._ServerPushError = 0;
					((ZoneSession)(self)).isLogin = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					self._ShowReconnectTip = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					NetworkComponent networkManager = self.networkManager;
					if (networkManager == null)
					{
						networkComponent = networkManager;
						num = 2;
					}
					else
					{
						networkComponent = networkManager;
						num = 4;
					}
					break;
				}
				case 0:
					if (!((ZoneSession)(self)).IsConnOK)
					{
						goto IL_005c;
					}
					num = 5;
					break;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_005c:
					num = 3;
					break;
				}
			}
		}

		public static bool IsConnectReconnecting(this ZoneSession self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Reconnector)(self._reconnector)).IsReconnecting();
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((self._reconnector != null) ? 2 : 0);
			}
		}

		public static bool IsRecovering(this ZoneSession self)
		{
			return self.isRecovering;
		}

		[AsyncStateMachine(typeof(<WaitRecoveryAsync>d__7))]
		public unsafe static ETTask<bool> WaitRecoveryAsync(this ZoneSession self)
		{
			<WaitRecoveryAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ZoneSessionSystem.<WaitRecoveryAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void BeginRecovery(this ZoneSession self)
		{
			self.isRecovering = (byte)(1) != 0;
		}

		public static void CompleteRecovery(this ZoneSession self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.isRecovering)
					{
						break;
					}
					return;
				case 0:
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static void EndRecovery(this ZoneSession self, bool success)
		{
			ETTask<bool>[] array = default;
			int num2 = default;
						goto __obf_state_195_default;
			__obf_state_195_default:
				self.isRecovering = (byte)(0) != 0;
				if (self.recoveryWaiters.Count == 0)
				{
					return;
				}
				goto __obf_state_195_2;
			__obf_state_195_2:
				{
					Log.Info((string)(ZString.Concat((string)("[ZoneSession] 断线恢复结束, success="), ((success ? ((byte)1) : ((byte)0))) != 0, (string)(", 等待协议数="), (self.recoveryWaiters.Count))));
					ETTask<bool>[] array2 = self.recoveryWaiters.ToArray();
					self.recoveryWaiters.Clear();
					array = array2;
					num2 = 0;
					goto IL_00a1;
				}
			__obf_state_195_3:
				if (num2 < array.Length)
				{
					goto __obf_state_195_0;
				}
				return;
			__obf_state_195_0:
				{
					((ETTask<bool>)(array[num2])).SetResult(((success ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a1;
				}
			IL_00a1:
				goto __obf_state_195_3;


		}

		public static void AbortRecoveryAndBackToLogin(this ZoneSession self)
		{
			int num = 3;
			Reconnector reconnector = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((Reconnector)(reconnector)).StopReconnect();
					goto case 0;
				case 2:
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
					TraceRt.ViewEnter((127566615));
					UIHelper.ClearMessageBox();
					TraceRt.ViewExit();
					SDKUtil.LogoutGame((((byte)(0))) != 0);
					return;
				}
				Log.Warning((string)("[ZoneSession] 自动重连失败，玩家选择返回登录界面"));
				Reconnector reconnector2 = self._reconnector;
				if (reconnector2 == null)
				{
					reconnector = reconnector2;
					num = 0;
				}
				else
				{
					reconnector = reconnector2;
					num = 1;
				}
			}
		}

		public static void RetryReconnect(this ZoneSession self)
		{
						goto __obf_state_196_default;
			__obf_state_196_1:
				((Reconnector)(self._reconnector)).StartReconnect((GCloudConnection)(self.zoneConn), (Action<int>)(new Action<int>(self.OnReconnectRes)), ((self._ShowReconnectTip ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_196_default:
				if (self._reconnector != null)
				{
					goto __obf_state_196_0;
				}
				return;
			__obf_state_196_0:
				if (self.zoneConn != null)
				{
					goto __obf_state_196_1;
				}
				return;


		}

		public static void StartReconnectCheck(this ZoneSession self)
		{
						goto __obf_state_197_default;
			__obf_state_197_1:
				{
					GCloudConnection zoneConn = self.zoneConn;
					((GCloudConnection)(zoneConn)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Combine(((GCloudConnection)(zoneConn)).OnDisconnectedCallback, new OnDisconnectedDelegate(self._OnDisconnected)));
					return;
				}
			__obf_state_197_default:
				if (!self._isReconnectedCheckStart)
				{
					goto __obf_state_197_0;
				}
				return;
			__obf_state_197_0:
				self._isReconnectedCheckStart = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				if (self.zoneConn != null)
				{
					goto __obf_state_197_1;
				}
				return;


		}

		public static bool ZoneLogout(this ZoneSession self)
		{
			bool result = default;
						goto __obf_state_198_default;
			__obf_state_198_3:
				{
					self._isReconnectedCheckStart = (byte)(0) != 0;
					GCloudConnection zoneConn = self.zoneConn;
					((GCloudConnection)(zoneConn)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Remove(((GCloudConnection)(zoneConn)).OnDisconnectedCallback, new OnDisconnectedDelegate(self._OnDisconnected)));
					((GCloudConnection)(self.zoneConn)).Disconnect();
					goto IL_00d6;
				}
			__obf_state_198_default:
				result = (byte)(0) != 0;
				if (self._islogin)
				{
					goto __obf_state_198_0;
				}
				goto IL_007e;
			__obf_state_198_0:
				self._islogin = (byte)(0) != 0;
				((Reconnector)(self._reconnector)).StopReconnect();
				result = (byte)(1) != 0;
				goto IL_007e;
			__obf_state_198_1:
				if (self.zoneConn != null)
				{
					goto __obf_state_198_3;
				}
				goto IL_00d6;
			__obf_state_198_4:
				{
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return result;
				}
			IL_00d6:
				goto __obf_state_198_4;
			IL_007e:
				goto __obf_state_198_1;


		}

		private static void _OnDisconnected(this ZoneSession self, GCloudConnection connection)
		{
			UnityEngine.Debug.Log(("[ZoneSession] _OnDisconnected ! "));
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((default));
			((ZoneSession)(self)).HandleDisconnect((GCloudConnection)(connection));
		}

		public static void HandleDisconnect(this ZoneSession self, GCloudConnection connection)
		{
			int num = 8;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					if (!NetWorkUtils.IsTokenError((ConnectorErrorCode)(self._DisConnectError)))
					{
						num = 2;
						break;
					}
					goto IL_01a4;
				case 9:
					num2 = 1;
					goto IL_0207;
				case 3:
					num2 = (((GCloudConnection)(connection)).IsGoToLogin() ? 1 : 0);
					goto IL_0207;
				case 4:
					ZoneSessionSystem.OnReconnectRes((ZoneSession)(self), (self._DisConnectError));
					return;
				case 5:
					flag = (byte)num3 != 0;
					UnityEngine.Debug.Log((ZString.Concat((string)("[ZoneSession] HandleDisconnect: DisconnectError="), (self._DisConnectError), (string)(", isFatalDisconnect="), ((((GCloudConnection)(connection)).IsGoToLogin() ? ((byte)1) : ((byte)0))) != 0, (string)(", ServerPushError="), (self._ServerPushError), (string)(", notrc="), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					if (((ZoneSession)(self)).ZoneDisConnectHandler != null)
					{
						num = 7;
					}
					else
					{
						num = ((!flag) ? 0 : 6);
					}
					break;
				default:
					self._DisConnectError = ((GCloudConnection)(connection)).DisconnectError;
					num = ((!self._islogin) ? 10 : 1);
					break;
				case 2:
					if (self._ServerPushError == 0)
					{
						num = 3;
						break;
					}
					goto IL_01a4;
				case 7:
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((ZoneSession)(self)).ZoneDisConnectHandler(self._reconnector, connection, self.OnReconnectRes, flag);
					if (!flag)
					{
						return;
					}
					num = 4;
					break;
				case 6:
					ZoneSessionSystem.NotifyZoneDisconnected((ZoneSession)(self));
					return;
				case 10:
					UnityEngine.Debug.Log((ZString.Concat((string)("[ZoneSession] HandleDisconnect: 未登录，跳过重连逻辑, DisconnectError="), (self._DisConnectError))));
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
					return;
				case 0:
					{
						ZoneSessionSystem.BeginRecovery((ZoneSession)(self));
						((Reconnector)(self._reconnector)).StartReconnect((GCloudConnection)(self.zoneConn), (Action<int>)(new Action<int>(self.OnReconnectRes)), ((self._ShowReconnectTip ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01a4:
					num = 9;
					break;
					IL_0207:
					num3 = num2;
					num = 5;
					break;
				}
			}
		}

		private static void NotifyZoneDisconnected(this ZoneSession self)
		{
			int num = 3;
			Reconnector reconnector2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Reconnector)(reconnector2)).StopReconnect();
					goto case 0;
				default:
					num3 = ((self._DisConnectError == 0) ? 2 : self._DisConnectError);
					num = 1;
					break;
				case 1:
				{
					num2 = num3;
					self._ServerPushError = 0;
					Reconnector reconnector = self._reconnector;
					if (reconnector == null)
					{
						reconnector2 = reconnector;
						num = 0;
					}
					else
					{
						reconnector2 = reconnector;
						num = 4;
					}
					break;
				}
				case 0:
					num = 2;
					break;
				case 2:
					Log.Warning((string)(ZString.Concat((string)("[ZoneSession] Connect 断开且不能重连，通知返回登录, code="), (num2))));
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_OnZoneDisconnect
					{
						data = num2
					}));
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public static void TestReconnect(this ZoneSession self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._reconnector != null)
					{
						break;
					}
					return;
				case 1:
					((GCloudConnection)(self.zoneConn)).Disconnect();
					return;
				}
				num = 1;
			}
		}

		public static void TryReconnect(this ZoneSession self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._reconnector != null)
					{
						break;
					}
					return;
				case 0:
					((GCloudConnection)(self.zoneConn)).Disconnect();
					return;
				}
				num = 0;
			}
		}

		private static void OnReconnectRes(this ZoneSession self, int code)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					self._islogin = (byte)(0) != 0;
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_OnReconnectedGame
					{
						data = self._DisConnectError
					}));
					((ETTask)(ZoneSessionSystem.DoReloginAfterReconnect((ZoneSession)(self)))).Coroutine();
					return;
				default:
					self._DisConnectError = code;
					self._ServerPushError = 0;
					num = ((code == 0) ? 1 : 0);
					break;
				case 0:
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).FireEvent((new Evt_OnZoneDisconnect
					{
						data = self._DisConnectError
					}));
					ZoneSessionSystem.EndRecovery((ZoneSession)(self), (((byte)(0))) != 0);
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<DoReloginAfterReconnect>d__21))]
		private unsafe static ETTask DoReloginAfterReconnect(this ZoneSession self)
		{
			<DoReloginAfterReconnect>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZoneSessionSystem.<DoReloginAfterReconnect>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ZoneBeat>d__24))]
		public unsafe static ETTask ZoneBeat(this ZoneSession self)
		{
			<ZoneBeat>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZoneSessionSystem.<ZoneBeat>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static void SyncServerTimeToTimeHelper(this ZoneSession self)
		{
			if (self == null)
			{
				return;
			}
			ulong num2 = default;
						goto __obf_state_199_default;
			__obf_state_199_default:
				if (((ZoneSession)(self)).ServerTimeClock != null)
				{
					goto __obf_state_199_0;
				}
				return;
			__obf_state_199_0:
				if (!((ServerTimeClock)(((ZoneSession)(self)).ServerTimeClock)).TryGetServerTime(out *(ulong*)((UIntPtr)(&num2))) || num2 == 0L)
				{
					return;
				}
				goto __obf_state_199_2;
			__obf_state_199_2:
				((TimeInfo)(Singleton<TimeInfo>.Instance)).ServerMinusClientTime = ((long)num2 * (long)(1000) - TimeHelper.ClientNow());
				return;


		}

		private static void OnHeartbeatFailed(this ZoneSession self, GCloudConnection conn, int errorCode)
		{
						goto __obf_state_200_default;
			__obf_state_200_default:
				if (((Entity)(self)).IsDisposed || conn == null)
				{
					return;
				}
				goto __obf_state_200_2;
			__obf_state_200_1:
				if (!self._islogin)
				{
					return;
				}
				goto __obf_state_200_4;
			__obf_state_200_0:
				if (!((GCloudConnection)(conn)).IsConnected)
				{
					return;
				}
				goto __obf_state_200_1;
			__obf_state_200_2:
				if (conn != self.zoneConn)
				{
					return;
				}
				goto __obf_state_200_0;
			__obf_state_200_4:
				Log.Warning((string)(ZString.Concat((string)("[ZoneBeat] 心跳失败(errorType="), (errorCode), (string)(")，判定连接已失效，主动断开并重连"))));
				((GCloudConnection)(conn)).DisconnectByClient((2));
				return;


		}

		public static void OnApplicationPause(this ZoneSession self)
		{
			int num = 2;
			Reconnector reconnector = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((Reconnector)(reconnector)).OnApplicationPause();
					return;
				}
				Reconnector reconnector2 = self._reconnector;
				if (reconnector2 == null)
				{
					reconnector = reconnector2;
					num = 1;
				}
				else
				{
					reconnector = reconnector2;
					num = 0;
				}
			}
		}

		public static void OnApplicationResume(this ZoneSession self)
		{
			int num = 3;
			Reconnector reconnector = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ZoneSession)(self)).IsConnOK)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((Reconnector)(reconnector)).OnApplicationResume();
					goto case 5;
				case 4:
					if (self._islogin)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					Log.Info((string)("[ZoneSession] 回前台，立即补发心跳探活"));
					self._forceBeat = (byte)(1) != 0;
					return;
				case 5:
					num = 4;
					continue;
				}
				Reconnector reconnector2 = self._reconnector;
				if (reconnector2 == null)
				{
					reconnector = reconnector2;
					num = 5;
				}
				else
				{
					reconnector = reconnector2;
					num = 0;
				}
			}
		}

		public static void OnNetworkFrozen(this ZoneSession self, float frozenSeconds)
		{
			int num = 2;
			Reconnector reconnector = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((Reconnector)(reconnector)).ShiftWaitingTime((frozenSeconds));
					return;
				}
				Reconnector reconnector2 = self._reconnector;
				if (reconnector2 == null)
				{
					reconnector = reconnector2;
					num = 0;
				}
				else
				{
					reconnector = reconnector2;
					num = 1;
				}
			}
		}

		public static void Relogin(this ZoneSession self)
		{
			ZoneSessionSystem.SendRoleListReqByRelogin((ZoneSession)(self));
		}

		private static void SendRoleListReqByRelogin(this ZoneSession self)
		{
		}

		private static void OnSendErr(this ZoneSession self, NET_ERROR_TYPE errortype)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (errortype != (NET_ERROR_TYPE)(4))
					{
						break;
					}
					return;
				case 1:
				{
					Action<MessageBoxCallbackData> action = self.OnSendErrMsgBox;
					int num2 = 1;
					int num3 = 1;
					int num4 = 1;
					int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					TraceRt.ViewEnter((260970395));
					UIHelper.ShowMessageBox((string)("网络连接错误"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("重新登录"), (string)("取 消"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(null));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		private static void OnSendErrMsgBox(this ZoneSession self, MessageBoxCallbackData btn)
		{
			SDKUtil.LogoutGame((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private static void OnRoleListResponse(this ZoneSession self, object message)
		{
		}

		public static void RefreshToken(this ZoneSession self)
		{
			((GCloudConnection)(self.zoneConn)).Connect((((byte)(0))) != 0);
		}

		public static void RefreshAccessTokenSync(this ZoneSession self)
		{
		}

		public static int GetUniqID(this ZoneSession self, uint logintype)
		{
						goto __obf_state_201_default;
			__obf_state_201_default:
				if (logintype == (uint)2)
				{
					goto __obf_state_201_1;
				}
				goto IL_0028;
			__obf_state_201_3:
				self.uniqid = (int)((Rnd)(Rnd.Instance)).Range((1), (2147483647));
				goto IL_0078;
			__obf_state_201_1:
				if (self.uniqid == 0)
				{
					goto IL_0028;
				}
				goto IL_0078;
			__obf_state_201_2:
				{
					return self.uniqid;
				}
			IL_0078:
				goto __obf_state_201_2;
			IL_0028:
				goto __obf_state_201_3;


		}
	}
}
