namespace VGame.Function
{
	[FriendOf(typeof(FSPComponent))]
	public static class FSPComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_FSPComponent_ushort_uint_AwakeSystem : AwakeSystem<FSPComponent, ushort, uint>
		{
			protected override void Awake(FSPComponent self, ushort sid, uint secretNum)
			{
				FSPComponentSystem.Awake((FSPComponent)(self), ((sid)), (secretNum));
			}
		}

		[EntitySystem]
		public class VGame_Model_FSPComponent_DestroySystem : DestroySystem<FSPComponent>
		{
			protected override void Destroy(FSPComponent self)
			{
				FSPComponentSystem.Destroy((FSPComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Reconnect>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FSPComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 6);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							self.m_isReconnecting = (byte)(1) != 0;
							((FSPComponent)(self)).Disconnect();
							eTTask = ((ETTask<bool>)(((FSPComponent)(self)).Connect((string)(self.m_Host), (self.m_Port), (string)(((PlayerComponent)(((Entity)(self)).PlayerComp())).OpenID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01df;
						case 2:
							((FSPComponent)(self)).VerifyAuth();
							self.m_WaitForReconnect = (byte)(0) != 0;
							break;
						case 0:
							Log.Info((string)("[PVP][PVPClient.Reconnect]Is Not Runing!"));
							break;
						default:
							FSPComponent.TEST_MissingReceiveCount = ExprUtility.Multiply((-1691519837), (0));
							Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.Reconnect]重新连接, reconn:{0}"), ((self.m_WaitForReconnect ? ((byte)1) : ((byte)0))) != 0)));
							num2 = (self.m_IsRunning ? 4 : 0);
							continue;
						case 7:
						{
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							self.m_isReconnecting = (byte)(0) != 0;
							num2 = (flag ? 2 : 1);
							continue;
						}
						case 1:
							self.m_IsRunning = (byte)(1) != 0;
							Log.Warning((string)("[PVP][PVPClient.Reconnect] Connect失败，等待下次节流重试~"));
							self.m_WaitForReconnect = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 5:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01df;
							}
							IL_01df:
							num2 = 7;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReconnectManually>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FSPComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0090;
						default:
							self.m_IsRunning = (byte)(1) != 0;
							self.m_UDPTryTimes = ExprUtility.Multiply((-1691519837), (0));
							eTTask = ((ETTask)(((FSPComponent)(self)).Reconnect())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0090;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0090:
							num2 = 3;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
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

		private static readonly int DefaultTimeOutLoadingCode = "FSPTimeOutLoadingCore".GetHashCode();

		[EntitySystem]
		private static void Awake(this FSPComponent self, ushort sid, uint secretNum)
		{
			self.m_FSPCodec = new FSPCodecClient(self);
			((FSPCodecClient)(self.m_FSPCodec)).SetSessionId(((sid)));
			((FSPComponent)(self)).SetFSPRoundControlCommand((ExprUtility.Add((1638725381), (-1638724979))), (403));
			((FSPComponent)(self)).SetFSPAuthInfo((ExprUtility.Xor((-553149154), (-553149301))), (secretNum));
			((FSPComponent)(self)).SetFSPTimeoutListenerInThread((FSPComponent.FSPTimeoutListener)(new FSPComponent.FSPTimeoutListener(OnFSPTimeOut)));
			BattleStateComponent battleStateComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleStateComponent>();
			((FSPComponent)(self)).SetCryptKey((((BattleStateComponent)(battleStateComponent)).EncKey));
		}

		[EntitySystem]
		private static void Destroy(this FSPComponent self)
		{
			int num = 2;
			UdpSocket udpSocket = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UdpSocket)(udpSocket)).Dispose();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					self.m_Socket = null;
					return;
				}
				((FSPComponent)(self)).Close();
				UdpSocket socket = self.m_Socket;
				if (socket == null)
				{
					udpSocket = socket;
					num = 1;
				}
				else
				{
					udpSocket = socket;
					num = 0;
				}
			}
		}

		public static void SetCryptKey(this FSPComponent self, byte[] key)
		{
			int num;
			if (key != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					self.m_Cryptor = new Cryptor(key);
					return;
				case 1:
					self.m_Cryptor = null;
					return;
				}
				if (key.Length == 0)
				{
					break;
				}
				num = 2;
			}
			goto IL_0039;
		}

		public static void OpStart(this FSPComponent self)
		{
			Log.Info((string)("LockStepComponent PVP_CONTROL_START"));
			((FSPComponent)(self)).SendFSP((((short)(407))), (ExprUtility.Multiply((-1691519837), (0))), (0));
		}

		public static void ChangeTacticStart(this FSPComponent self, int changeType, int timeoutMS, int changeIndex)
		{
			Log.Info((string)(ZString.Format((string)("LockStepComponent PVP_CHANGE_TACTIC_START, type: {0}, timeout: {1}, index: {2}"), (changeType), (timeoutMS), (changeIndex))));
			VKeyArgPool instance = VKeyArgPool.Instance;
			int num = 3;
			TraceRt.ViewEnter((ExprUtility.Xor((-361817472), (-165418553))));
			int[] array = ((VKeyArgPool)(instance)).GetArgs((num));
			TraceRt.ViewExit();
			int[] array2 = array;
			array2[0] = changeType;
			array2[1] = timeoutMS;
			array2[2] = changeIndex;
			((FSPComponent)(self)).SendFSP((((short)(100))), (0), (array2));
			VKeyArgPool instance2 = VKeyArgPool.Instance;
			TraceRt.ViewEnter((368629286));
			((VKeyArgPool)(instance2)).ReturnArgs((array2));
			TraceRt.ViewExit();
		}

		public static void ChangeTacticEnd(this FSPComponent self, int changeType, int changeIndex)
		{
			Log.Info((string)(ZString.Format((string)("LockStepComponent PVP_CHANGE_TACTIC_END, type: {0} index: {1}"), (changeType), (changeIndex))));
			VKeyArgPool instance = VKeyArgPool.Instance;
			int num = 2;
			TraceRt.ViewEnter((194132008));
			int[] array = ((VKeyArgPool)(instance)).GetArgs((num));
			TraceRt.ViewExit();
			int[] array2 = array;
			array2[0] = changeType;
			array2[ExprUtility.Xor((-2097817526), (-2097817525))] = changeIndex;
			((FSPComponent)(self)).SendFSP((((short)(101))), (0), (array2));
			VKeyArgPool instance2 = VKeyArgPool.Instance;
			TraceRt.ViewEnter((61020132));
			((VKeyArgPool)(instance2)).ReturnArgs((array2));
			TraceRt.ViewExit();
		}

		private static void OnFSPTimeOut(this FSPComponent self, int timeMS)
		{
						goto __obf_state_111_default;
			__obf_state_111_1:
				self.m_UDPTryTimes = ExprUtility.Multiply((-1691519837), (0));
				self.m_lastNoNetworkRetryTicks = 0;
				self.m_bTimeOut = (byte)(0) != 0;
				self.m_bTryingToReconnect = (byte)(0) != 0;
				self.m_WaitForReconnect = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;
			__obf_state_111_default:
				Log.Info((string)(ZString.Format((string)("FSPComponent.OnFSPTimeOut timeMS:{0}, times:{1}"), (timeMS), (self.m_UDPTryTimes))));
				if (timeMS > LockStepDefine.UDP_TIME_OUT_MS)
				{
					goto __obf_state_111_0;
				}
				goto IL_00bd;
			__obf_state_111_0:
				self.m_bTryingToReconnect = (byte)(1) != 0;
				self.m_WaitForReconnect = (byte)(1) != 0;
				goto IL_00bd;
			__obf_state_111_3:
				{
					if (timeMS < 0)
					{
						goto __obf_state_111_1;
					}
					return;
				}
			IL_00bd:
				goto __obf_state_111_3;


		}

		public static bool IsRunning(this FSPComponent self)
		{
			return self.m_IsRunning;
		}

		public unsafe static void RoundBegin(this FSPComponent self)
		{
			int num = 2;
			Scene scene = default;
			BattleStateComponent battleStateComponent = default;
			object obj2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				object obj;
				switch (num)
				{
				default:
				{
					Scene scene2 = ((Entity)(self)).DomainScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 5;
					}
					break;
				}
				case 4:
					battleStateComponent = (BattleStateComponent)obj2;
					if (battleStateComponent != null)
					{
						num = 0;
						break;
					}
					num4 = -1;
					goto IL_00b1;
				case 1:
					obj = null;
					goto IL_00a3;
				case 5:
					obj = ((Entity)(scene)).GetComponent<BattleStateComponent>();
					goto IL_00a3;
				case 0:
				{
					SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
					num4 = ((SID*)((nint)(&sID)))->RoleIndex;
					goto IL_00b1;
				}
				case 3:
					{
						int num2 = num3;
						DateTime now = DateTime.Now;
						Log.Info((string)(ZString.Format((string)("[PVP][Round] 发出 PVP_ROUND_BEGIN local={0} fsp={1} {2:00}:{3:00}:{4:00}.{5:000}"), (num2), ((self.m_IsRunning ? ((byte)1) : ((byte)0))) != 0, (now.Hour), (now.Minute), (now.Second), (now.Millisecond))));
						((FSPComponent)(self)).SendFSP((((short)(402))), (0), (ExprUtility.Multiply((-1691519837), (0))));
						return;
					}
					IL_00a3:
					obj2 = obj;
					num = 4;
					break;
					IL_00b1:
					num3 = num4;
					num = 3;
					break;
				}
			}
		}

		public static void Stop(this FSPComponent self)
		{
			Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.Stop], running:{0}"), ((self.m_IsRunning ? ((byte)1) : ((byte)0))) != 0)));
			self.m_IsRunning = (byte)(0) != 0;
		}

		public static void EnterFrame(this FSPComponent self)
		{
			int num = 6;
			long ticks = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (!self.m_WaitForReconnect)
					{
						num = 13;
						break;
					}
					goto IL_0069;
				case 13:
					if (!((FSPComponent)(self)).CheckSendThreadSuspend())
					{
						goto IL_0061;
					}
					goto IL_0069;
				case 7:
					Log.Info((string)("[PVP][PVPClient.Tick]等待重连，但是网络不可用！"));
					goto IL_0061;
				case 8:
					if (!self.m_WaitForSendAuth)
					{
						num = 10;
						break;
					}
					goto IL_00c7;
				case 11:
					num = (NetworkInterface.GetIsNetworkAvailable() ? 1 : 7);
					break;
				case 15:
					if (self.m_SendIntervalDefault != self.m_SendIntervalWifi)
					{
						num = 5;
						break;
					}
					goto IL_02cc;
				case 1:
					if (!self.m_isReconnecting)
					{
						num = 0;
						break;
					}
					goto IL_0061;
				case 14:
					Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.Tick] VerifyAuth, m_CheckFSPTimeoutSeq:{0}, pingDelay:{1}"), (self.m_CheckFSPTimeoutSeq), (self.m_lastPingDelay))));
					((FSPComponent)(self)).VerifyAuth();
					goto IL_00d2;
				case 0:
					((ETTask)(((FSPComponent)(self)).Reconnect())).Coroutine();
					goto IL_0061;
				case 4:
					self.m_lastNoNetworkRetryTicks = ticks;
					self.m_UDPTryTimes += 1;
					Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.Tick]重连尝试次数:{0}"), (self.m_UDPTryTimes))));
					num = ((self.m_UDPTryTimes > LockStepDefine.UDP_RECONNECT_TIMES) ? 3 : 11);
					break;
				default:
					if (!self.m_IsRunning)
					{
						return;
					}
					num = 15;
					break;
				case 3:
					self.m_bTimeOut = (byte)(1) != 0;
					((FSPComponent)(self)).EnableFSPSend = (((byte)(0))) != 0;
					self.m_bTryingToReconnect = (byte)(0) != 0;
					self.m_WaitForReconnect = (byte)(0) != 0;
					((FSPComponent)(self)).Stop();
					Log.Warning((string)("[PVP][PVPClient.Tick] 超过最大重连次数，触发Timeout"));
					goto IL_0061;
				case 5:
					self.m_UseWifiOptimize = NetCheck.IsWifi();
					goto IL_02cc;
				case 12:
				{
					ticks = DateTime.Now.Ticks;
					long num2 = ExprUtility.Multiply((LockStepDefine.UDP_TIME_OUT_MS), (10000));
					if (ticks - self.m_lastNoNetworkRetryTicks >= num2)
					{
						num = 4;
						break;
					}
					goto IL_0061;
				}
				case 10:
					if (self.m_lastPingDelay > FSPComponent.PING_VERIFY_AUTH_TIMEOUT)
					{
						goto IL_00c7;
					}
					goto IL_00d2;
				case 2:
					{
						((FSPComponent)(self)).PrintLog();
						return;
					}
					IL_0069:
					num = 12;
					break;
					IL_00c7:
					num = 14;
					break;
					IL_00d2:
					num = 2;
					break;
					IL_02cc:
					num = 9;
					break;
					IL_0061:
					num = 8;
					break;
				}
			}
		}

		public static bool CheckSendThreadSuspend(this FSPComponent self)
		{
			int num;
			if (FSPComponent.ENABLE_CHECK_SENDTREAD_SUSPEND)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00b6;
			IL_00b6:
			num = 0;
			goto IL_000b;
			IL_000b:
			long lastSendFlagTicks = default;
			long ticks = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Info((string)(ZString.Format((string)("[PVP][PVPClient.CheckSendThreadSuspend] Suspend, last:{0}, now:{1}"), (lastSendFlagTicks), (ticks))));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					if (lastSendFlagTicks >= self.m_lastCheckSuspendSendFlagTicks)
					{
						num = 4;
						continue;
					}
					break;
				default:
					ticks = DateTime.Now.Ticks;
					if (ExprUtility.Subtract((ticks), (self.m_lastCheckSuspendTicks)) > FSPComponent.CHECK_SENDTREAD_SUSPEND_TICKS)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					self.m_lastCheckSuspendSendFlagTicks = lastSendFlagTicks;
					if (ticks - lastSendFlagTicks > FSPComponent.CHECK_SENDTREAD_SUSPEND_TIMEOUT)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					self.m_lastCheckSuspendTicks = ticks;
					lastSendFlagTicks = self.m_lastSendFlagTicks;
					if (lastSendFlagTicks > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			goto IL_00b6;
		}

		[AsyncStateMachine(typeof(<Reconnect>d__12))]
		public unsafe static ETTask Reconnect(this FSPComponent self)
		{
			<Reconnect>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FSPComponentSystem.<Reconnect>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void CheckReconnecting(this FSPComponent self)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (self.m_timeOutLoadingCode == -1)
					{
						num = 0;
						break;
					}
					return;
				default:
					num = (self.m_bTryingToReconnect ? 2 : 1);
					break;
				case 1:
					if (self.m_timeOutLoadingCode != -1)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					self.m_timeOutLoadingCode = DefaultTimeOutLoadingCode;
					return;
				case 3:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_HideMiniLoading evt_HideMiniLoading = new Evt_HideMiniLoading
					{
						Code = self.m_timeOutLoadingCode
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((-1975818011), (814471983))));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HideMiniLoading));
					TraceRt.ViewExit();
					self.m_timeOutLoadingCode = -1;
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<ReconnectManually>d__15))]
		public unsafe static ETTask ReconnectManually(this FSPComponent self)
		{
			<ReconnectManually>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FSPComponentSystem.<ReconnectManually>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
