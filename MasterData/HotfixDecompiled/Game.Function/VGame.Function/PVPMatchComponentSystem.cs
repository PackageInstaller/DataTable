namespace VGame.Function
{
	[FriendOf(typeof(PVPMatchComponent))]
	public static class PVPMatchComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CancelMatch>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPMatchComponent self;

			private PVPArenaComponent <arena>5__2;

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
						goto IL_00cf;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((PVPMatchComponent)(self)).Cancelling = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							break;
						default:
							<arena>5__2 = ((Entity)(self)).PVPArenaComp();
							if (((PVPArenaComponent)(<arena>5__2)).IsMatching())
							{
								num2 = 2;
								continue;
							}
							goto end_IL_002d;
						case 2:
							if (!((PVPMatchComponent)(self)).Cancelling)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_002d;
						}
						goto IL_00cf;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00cf:
					try
					{
						num2 = ((num != 0) ? 8 : 1);
						object obj3 = default;
						RetInfo retInfo2 = default;
						NetworkResult<ZoneFightPvpCancelMatchResp> networkResult = default;
						ZoneFightPvpCancelMatchResp zoneFightPvpCancelMatchResp2 = default;
						object obj = default;
						object obj5 = default;
						int? num4 = default;
						ETTask<NetworkResult<ZoneFightPvpCancelMatchResp>> eTTask = default;
						while (true)
						{
							object obj2;
							int? num3;
							switch (num2)
							{
							case 0:
								obj2 = obj3;
								num3 = null;
								goto IL_0314;
							case 7:
								obj2 = obj3;
								num3 = ((RetInfo)(retInfo2)).RetCode;
								goto IL_0314;
							case 5:
							{
								ZoneFightPvpCancelMatchResp zoneFightPvpCancelMatchResp = ((NetworkResult<ZoneFightPvpCancelMatchResp>*)((nint)(&networkResult)))->Data;
								if (zoneFightPvpCancelMatchResp == null)
								{
									zoneFightPvpCancelMatchResp2 = zoneFightPvpCancelMatchResp;
									obj = "[PVP] CancelMatch 请求失败 retCode={0} netError={1}，本地退出匹配";
									num2 = 3;
								}
								else
								{
									zoneFightPvpCancelMatchResp2 = zoneFightPvpCancelMatchResp;
									obj = "[PVP] CancelMatch 请求失败 retCode={0} netError={1}，本地退出匹配";
									num2 = 10;
								}
								continue;
							}
							case 3:
								obj2 = obj;
								num3 = null;
								goto IL_0314;
							case 9:
							{
								object obj6 = obj5;
								int? num5 = num4;
								Log.LogWarning((string)(obj6), (num5.GetValueOrDefault()), (((NetworkResult<ZoneFightPvpCancelMatchResp>*)((nint)(&networkResult)))->ErrorCode));
								goto IL_0113;
							}
							case 1:
								eTTask = (ETTask<NetworkResult<ZoneFightPvpCancelMatchResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01c7;
							case 10:
							{
								object obj4 = obj;
								RetInfo retInfo = ((ZoneFightPvpCancelMatchResp)(zoneFightPvpCancelMatchResp2)).RetInfo;
								if (retInfo == null)
								{
									retInfo2 = retInfo;
									obj3 = obj4;
									num2 = 0;
								}
								else
								{
									retInfo2 = retInfo;
									obj3 = obj4;
									num2 = 7;
								}
								continue;
							}
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPvpCancelMatchResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 6:
								networkResult = ((ETTask<NetworkResult<ZoneFightPvpCancelMatchResp>>)(eTTask)).GetResult();
								if (!((NetworkResult<ZoneFightPvpCancelMatchResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
								{
									num2 = 5;
									continue;
								}
								goto IL_0113;
							default:
							{
								ZoneFightPvpCancelMatchReq zoneFightPvpCancelMatchReq = new ZoneFightPvpCancelMatchReq();
								eTTask = ((ETTask<NetworkResult<ZoneFightPvpCancelMatchResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPvpCancelMatchResp>(((uint)51396610), (IMsg)(zoneFightPvpCancelMatchReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneFightPvpCancelMatchResp>>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01c7;
							}
							case 4:
								{
									((PVPArenaComponent)(<arena>5__2)).OnMatchCanceled();
									break;
								}
								IL_0314:
								num4 = num3;
								obj5 = obj2;
								num2 = 9;
								continue;
								IL_01c7:
								num2 = 6;
								continue;
								IL_0113:
								num2 = 4;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((PVPMatchComponent)(self)).Cancelling = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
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
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<arena>5__2 = null;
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
		private struct <RequestStartMatch>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPArenaComponent self;

			private ZoneFightPvpStartMatchReq <req>5__2;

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
					int num2 = ((num != 0) ? 10 : 6);
					ETTask<NetworkResult<ZoneFightPvpStartMatchResp>> eTTask = default;
					object obj2 = default;
					object obj6 = default;
					int? num5 = default;
					NetworkResult<ZoneFightPvpStartMatchResp> networkResult = default;
					object obj3 = default;
					ZoneFightPvpStartMatchResp zoneFightPvpStartMatchResp = default;
					RetInfo retInfo2 = default;
					while (true)
					{
						object obj4;
						int? num3;
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPvpStartMatchResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneFightPvpStartMatchResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 0:
							obj4 = obj2;
							num3 = null;
							goto IL_02bb;
						case 1:
						{
							object obj5 = obj6;
							int? num4 = num5;
							Log.LogWarning((string)(obj5), (num4.GetValueOrDefault()), (((NetworkResult<ZoneFightPvpStartMatchResp>*)((nint)(&networkResult)))->ErrorCode), (((ZoneFightPvpStartMatchReq)(<req>5__2)).FightType));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						case 8:
							obj4 = obj3;
							num3 = null;
							goto IL_02bb;
						case 3:
						{
							ZoneFightPvpStartMatchResp zoneFightPvpStartMatchResp2 = ((NetworkResult<ZoneFightPvpStartMatchResp>*)((nint)(&networkResult)))->Data;
							if (zoneFightPvpStartMatchResp2 == null)
							{
								zoneFightPvpStartMatchResp = zoneFightPvpStartMatchResp2;
								obj2 = "[PVP] StartMatch 失败 retCode={0} netError={1} fightType={2}";
								num2 = 0;
							}
							else
							{
								zoneFightPvpStartMatchResp = zoneFightPvpStartMatchResp2;
								obj2 = "[PVP] StartMatch 失败 retCode={0} netError={1} fightType={2}";
								num2 = 4;
							}
							continue;
						}
						case 2:
							obj4 = obj3;
							num3 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_02bb;
						default:
							<req>5__2 = new ZoneFightPvpStartMatchReq();
							((ZoneFightPvpStartMatchReq)(<req>5__2)).FightType = ((int)((PVPArenaComponent)(self)).GetFightType());
							eTTask = ((ETTask<NetworkResult<ZoneFightPvpStartMatchResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPvpStartMatchResp>(((uint)51396609), (IMsg)(<req>5__2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPvpStartMatchResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0137;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneFightPvpStartMatchResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneFightPvpStartMatchResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 9);
							continue;
						case 4:
						{
							object obj = obj2;
							RetInfo retInfo = ((ZoneFightPvpStartMatchResp)(zoneFightPvpStartMatchResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								obj3 = obj;
								num2 = 8;
							}
							else
							{
								retInfo2 = retInfo;
								obj3 = obj;
								num2 = 2;
							}
							continue;
						}
						case 9:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_02bb:
							num5 = num3;
							obj6 = obj4;
							num2 = 1;
							continue;
							IL_0137:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<req>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<req>5__2 = null;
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
		private struct <StartMatch>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPMatchComponent self;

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
					int num2 = ((num == 0) ? 4 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((PVPMatchComponent)(self)).BeginLocalMatch();
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(((Entity)(self)).PVPArenaComp())).RequestStartMatch())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0098;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 1:
							((PVPMatchComponent)(self)).MatchStartTime = (0);
							flag = (byte)(0) != 0;
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 1 : 5);
							continue;
						case 5:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0098:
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

		[AsyncStateMachine(typeof(<RequestStartMatch>d__0))]
		public unsafe static ETTask<bool> RequestStartMatch(this PVPArenaComponent self)
		{
			<RequestStartMatch>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPMatchComponentSystem.<RequestStartMatch>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void BeginLocalMatch(this PVPMatchComponent self)
		{
			((PVPMatchComponent)(self)).MatchStartTime = (((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow());
			((PVPMatchComponent)(self)).TimeoutNotified = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		[AsyncStateMachine(typeof(<StartMatch>d__2))]
		public unsafe static ETTask<bool> StartMatch(this PVPMatchComponent self)
		{
			<StartMatch>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPMatchComponentSystem.<StartMatch>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnMatchFailed(this PVPMatchComponent self, string reason = "")
		{
			((PVPArenaComponent)(((Entity)(self)).PVPArenaComp())).OnMatchFailed((string)(reason));
		}

		[AsyncStateMachine(typeof(<CancelMatch>d__4))]
		public unsafe static ETTask CancelMatch(this PVPMatchComponent self)
		{
			<CancelMatch>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPMatchComponentSystem.<CancelMatch>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsTimeout(this PVPMatchComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow() - ((PVPMatchComponent)(self)).MatchStartTime > (long)((PVPMatchComponent)(self)).MatchTimeout * (long)ExprUtility.Multiply((654786763), (-1431824712));
				}
				num = ((((PVPMatchComponent)(self)).MatchStartTime == 0L) ? 1 : 2);
			}
		}

		public static void OnMatchTimeout(this PVPMatchComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PVPMatchComponent)(self)).TimeoutNotified)
					{
						return;
					}
					break;
				case 0:
					((PVPMatchComponent)(self)).TimeoutNotified = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					Log.LogWarning((string)("[PVP] 匹配超时 {0}s，主动取消"), (((PVPMatchComponent)(self)).MatchTimeout));
					((ETTask)(((PVPMatchComponent)(self)).CancelMatch())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		public static bool ConsumeTimeoutNotice(this PVPMatchComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (((PVPMatchComponent)(self)).TimeoutNotified ? 1 : 2);
					break;
				case 1:
					((PVPMatchComponent)(self)).TimeoutNotified = (((byte)(0))) != 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}
	}
}
