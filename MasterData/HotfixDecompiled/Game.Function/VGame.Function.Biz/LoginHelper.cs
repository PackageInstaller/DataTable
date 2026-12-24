namespace VGame.Function.Biz
{
	public static class LoginHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static NetworkReceiveErrorHandle <>9__5_1;

			public static Action<MessageBoxCallbackData> <>9__19_0;

			internal void <LoginRoleAsync>b__5_1(string _, int _)
			{
			}

			internal void <OnConnectError>b__19_0(MessageBoxCallbackData _)
			{
				SDKUtil.HandleLoginTicketExpired();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public ETTask<(int, string)> tcs;

			internal void <ZoneConnect>b__2()
			{
				Complete((0), (string)(string.Empty));
			}

			internal void <ZoneConnect>b__3(int code, string message)
			{
				Complete((code), (string)(message));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public ETCancellationToken cancellation;

			public ZoneSession session;

			public Action<int> showRegistrationError;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <>c__DisplayClass4_1
		{
			public ZoneLoginReq req;

			public NetworkComponent network;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public Scene scene;

			internal void <LoginRoleAsync>b__0(NET_ERROR_TYPE error)
			{
				LoginHelper.OnRoleLoginSendError((Scene)(scene), (NET_ERROR_TYPE)((int)error));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public ETCancellationToken cancellation;

			public ZoneSession zoneSession;

			public long sessionId;

			public long version;

			public NetworkErrorHandle sendErrorHandle;

			public NetworkReceiveErrorHandle receiveErrorHandle;

			internal void <Login>b__0(NET_ERROR_TYPE error)
			{
								goto __obf_state_220_default;
				__obf_state_220_default:
					if (!((ETCancellationToken)(cancellation)).IsCancel())
					{
						goto __obf_state_220_1;
					}
					return;
				__obf_state_220_2:
					sendErrorHandle(error);
					return;
				__obf_state_220_1:
					if (LoginHelper.IsSameLoginConnection((ZoneSession)(zoneSession), (sessionId), (version)))
					{
						goto __obf_state_220_2;
					}
					return;


			}

			internal void <Login>b__1(string msg, int code)
			{
								goto __obf_state_221_default;
				__obf_state_221_default:
					if (!((ETCancellationToken)(cancellation)).IsCancel())
					{
						goto __obf_state_221_0;
					}
					return;
				__obf_state_221_1:
					receiveErrorHandle(msg, code);
					return;
				__obf_state_221_0:
					if (LoginHelper.IsLoginConnectionActive((ZoneSession)(zoneSession), (sessionId), (version)))
					{
						goto __obf_state_221_1;
					}
					return;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoLobbyNewPlayer>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							Log.Info((string)("GotoLobbyNewPlayer"));
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(SceneUtil.FirstClientScene()), (ESystemDomainType)(1), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0109;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0109;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0109:
							num2 = 1;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoLobbyNormal>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private Scene <scene>5__2;

			private DungeonComponent <dungeonComp>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						6 => 27, 
						2 => 28, 
						5 => 5, 
						1 => 25, 
						4 => 21, 
						3 => 16, 
						0 => 9, 
						_ => 2, 
					};
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					CultivationComponent cultivationComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06cd;
						case 4:
							((ETTask)(eTTask2)).GetResult();
							break;
						case 21:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03a4;
						case 19:
							((ETTask<bool>)(eTTask)).GetResult();
							cultivationComponent = ((Entity)(<scene>5__2)).CultivationComp();
							num2 = ((((CultivationComponent)(cultivationComponent)).GetCultivationScriptCompleteCount() > ExprUtility.Multiply((-1691519837), (0))) ? 26 : 24);
							continue;
						case 11:
							num = (<>1__state = 5);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							eTTask = ((ETTask<bool>)(LoginHelper.TryResumeFirstGloryMemorySaveAsync((Scene)(<scene>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00e3;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028b;
						case 15:
							eTTask = ((ETTask<bool>)(LoginHelper.TryResumeCultivationBattleSettle((Scene)(<scene>5__2), (DungeonComponent)(<dungeonComp>5__3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_00b0;
						case 23:
							eTTask2 = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(<scene>5__2), (ESystemDomainType)(2), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_06cd;
						case 27:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_067a;
						case 26:
							eTTask2 = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(<scene>5__2), (ESystemDomainType)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_03a4;
						case 25:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 6:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 15;
								continue;
							}
							break;
						case 22:
							eTTask2 = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(<scene>5__2), (ESystemDomainType)(1), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_067a;
						default:
							Log.Info((string)("GotoLobbyNormal"));
							<scene>5__2 = SceneUtil.FirstClientScene();
							<dungeonComp>5__3 = ((Entity)(<scene>5__2)).DungeonComp();
							eTTask = ((ETTask<bool>)(((DungeonComponent)(<dungeonComp>5__3)).TryResumePveFight())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_028b;
						case 24:
							num2 = ((!CultivationUtil.IsValidScriptState((EnumCultivateScriptState)((int)((CultivationComponent)(cultivationComponent)).GetScriptState())) || DisableForcedCultivation) ? 22 : 23);
							continue;
						case 20:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 28:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e3;
						case 10:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							num2 = 13;
							continue;
						case 7:
							((ETTask)(eTTask2)).GetResult();
							break;
						case 14:
							num = (<>1__state = 4);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 16:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0245;
						case 13:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(<dungeonComp>5__3)).EnsureResumePveFightEnd())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0245;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							break;
						case 17:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 18;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 6);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 8:
							{
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_028b:
							num2 = 6;
							continue;
							IL_0245:
							num2 = 19;
							continue;
							IL_00e3:
							num2 = 10;
							continue;
							IL_06cd:
							num2 = 3;
							continue;
							IL_067a:
							num2 = 7;
							continue;
							IL_03a4:
							num2 = 4;
							continue;
							IL_00b0:
							num2 = 0;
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
					<scene>5__2 = null;
					<dungeonComp>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scene>5__2 = null;
				<dungeonComp>5__3 = null;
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
		private struct <Login>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>> <>t__builder;

			public ETCancellationToken cancellation;

			public ZoneSession zoneSession;

			public NetworkErrorHandle sendErrorHandle;

			public NetworkReceiveErrorHandle receiveErrorHandle;

			public ZoneLoginReq req;

			private <>c__DisplayClass8_0 <>8__1;

			private NetworkResult<ZoneLoginResp> <result>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NetworkResult<ZoneLoginResp> networkResult;
				try
				{
					int num2 = 9;
					NetworkErrorHandle networkErrorHandle = default;
					object obj = default;
					int num3 = default;
					object obj3 = default;
					RetInfo retInfo2 = default;
					ETTask<NetworkResult<ZoneLoginResp>> eTTask = default;
					NetworkComponent networkComponent = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							NetworkErrorHandle networkErrorHandle2 = <>8__1.sendErrorHandle;
							if (networkErrorHandle2 == null)
							{
								networkErrorHandle = networkErrorHandle2;
								num2 = 5;
							}
							else
							{
								networkErrorHandle = networkErrorHandle2;
								num2 = 6;
							}
							continue;
						}
						case 10:
							<>8__1.sessionId = ((Entity)(<>8__1.zoneSession)).InstanceId;
							((ZoneSession)(<>8__1.zoneSession)).PendingLoginVersion = (<>8__1.version);
							break;
						case 4:
							num2 = ((!((ZoneSession)(<>8__1.zoneSession)).IsConnOK) ? 0 : 7);
							continue;
						case 8:
							networkResult = NetworkResult<ZoneLoginResp>.Failure((4));
							goto end_IL_002b;
						case 3:
							<>8__1 = new <>c__DisplayClass8_0();
							<>8__1.cancellation = cancellation;
							<>8__1.zoneSession = zoneSession;
							<>8__1.sendErrorHandle = sendErrorHandle;
							<>8__1.receiveErrorHandle = receiveErrorHandle;
							num2 = ((!((ETCancellationToken)(<>8__1.cancellation)).IsCancel()) ? 4 : 2);
							continue;
						case 1:
							networkResult = NetworkResult<ZoneLoginResp>.Failure((1));
							goto end_IL_002b;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 2:
							networkResult = NetworkResult<ZoneLoginResp>.Failure((4));
							goto end_IL_002b;
						case 7:
							<>8__1.version = ((ZoneSession)(<>8__1.zoneSession)).ConnectionVersion;
							num2 = ((((ZoneSession)(<>8__1.zoneSession)).PendingLoginVersion == <>8__1.version) ? 1 : 10);
							continue;
						case 5:
							num2 = 8;
							continue;
						case 6:
							networkErrorHandle((NET_ERROR_TYPE)ExprUtility.Add((2018297415), (-2018297411)));
							goto case 5;
						}
						try
						{
							num2 = ((num != 0) ? 1 : 29);
							while (true)
							{
								object obj2;
								int num4;
								switch (num2)
								{
								case 20:
									Log.Info((string)(ZString.Concat((string)(obj), (num3))));
									goto IL_097b;
								case 18:
									obj2 = obj3;
									num4 = ((RetInfo)(retInfo2)).RetCode;
									goto IL_09a7;
								case 12:
									((ZoneLoginReq)(req)).LoginUniqId = (((ZoneSession)(<>8__1.zoneSession)).GetUniqID(((uint)((ZoneLoginReq)(req)).LoginType)));
									goto IL_08c7;
								case 10:
									((ZoneSession)(<>8__1.zoneSession)).LoginType = (((ZoneLoginReq)(req)).LoginType);
									if (((ZoneLoginReq)(req)).LoginUniqId == 0L)
									{
										num2 = 12;
										continue;
									}
									goto IL_08c7;
								case 29:
									eTTask = (ETTask<NetworkResult<ZoneLoginResp>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0407;
								case 19:
									if (!LoginHelper.IsLoginConnectionActive((ZoneSession)(<>8__1.zoneSession), (<>8__1.sessionId), (<>8__1.version)))
									{
										goto IL_048f;
									}
									goto IL_0566;
								case 8:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneLoginResp>>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 26:
									networkComponent = ((Entity)(((Entity)(<>8__1.zoneSession)).Root())).GetComponent<NetworkComponent>();
									if (<>8__1.sendErrorHandle == null)
									{
										num2 = 23;
										continue;
									}
									goto IL_0539;
								case 6:
									networkResult = NetworkResult<ZoneLoginResp>.Failure((4));
									break;
								case 7:
									VGameReport.ReportLoginStep((LoginStep)(23), (Dictionary<string, string>)(null));
									goto IL_0483;
								case 3:
									if (!((ZoneLoginResp)(((NetworkResult<ZoneLoginResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <result>5__2)))->Data)).IsRelogin)
									{
										num2 = 7;
										continue;
									}
									goto IL_0483;
								case 21:
									num2 = ((!((ZoneSession)(<>8__1.zoneSession)).IsConnOK) ? 28 : 9);
									continue;
								case 17:
									((ETTask)(eTTask2)).GetResult();
									if (!((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
									{
										num2 = 19;
										continue;
									}
									goto IL_048f;
								case 15:
								{
									RetInfo retInfo = ((ZoneLoginResp)(((NetworkResult<ZoneLoginResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <result>5__2)))->Data)).RetInfo;
									if (retInfo == null)
									{
										retInfo2 = retInfo;
										obj3 = "[LoginPlugin] rsp ret of ZoneLoginResp : ";
										num2 = 4;
									}
									else
									{
										retInfo2 = retInfo;
										obj3 = "[LoginPlugin] rsp ret of ZoneLoginResp : ";
										num2 = 18;
									}
									continue;
								}
								case 11:
									VGameReport.reportLoginEvent((string)(""), (string)(((GCloudConnection)(((ZoneSession)(<>8__1.zoneSession)).ZoneConn)).URL), (string)("Game_Login"), (0), (string)(string.Empty));
									eTTask = ((ETTask<NetworkResult<ZoneLoginResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneLoginResp>(((uint)(51384321)), (IMsg)(req), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)((NetworkErrorHandle)((NET_ERROR_TYPE error) =>
									{
																				goto __obf_state_222_default;
										__obf_state_222_default:
											if (((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
											{
												return;
											}
											goto __obf_state_222_1;
										__obf_state_222_2:
											<>8__1.sendErrorHandle(error);
											return;
										__obf_state_222_1:
											if (!LoginHelper.IsSameLoginConnection((ZoneSession)(<>8__1.zoneSession), (<>8__1.sessionId), (<>8__1.version)))
											{
												return;
											}
											goto __obf_state_222_2;


									})), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string msg, int code) =>
									{
																				goto __obf_state_223_default;
										__obf_state_223_default:
											if (((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
											{
												return;
											}
											goto __obf_state_223_0;
										__obf_state_223_1:
											<>8__1.receiveErrorHandle(msg, code);
											return;
										__obf_state_223_0:
											if (!LoginHelper.IsLoginConnectionActive((ZoneSession)(<>8__1.zoneSession), (<>8__1.sessionId), (<>8__1.version)))
											{
												return;
											}
											goto __obf_state_223_1;


									}))))).GetAwaiter();
									if (!((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_0407;
								case 4:
									obj2 = obj3;
									num4 = 0;
									goto IL_09a7;
								case 0:
									if (((NetworkResult<ZoneLoginResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <result>5__2)))->IsCompleteSuccess)
									{
										num2 = 21;
										continue;
									}
									goto IL_0566;
								case 24:
									<>8__1.receiveErrorHandle = networkComponent.DefaultReceiveErrorHandler;
									goto IL_05fb;
								case 25:
									networkResult = NetworkResult<ZoneLoginResp>.Failure((ExprUtility.Add((2018297415), (-2018297411))));
									break;
								case 16:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0775;
								case 27:
									if (<>8__1.receiveErrorHandle == null)
									{
										num2 = 24;
										continue;
									}
									goto IL_05fb;
								default:
									num2 = ((num != (1)) ? 26 : 16);
									continue;
								case 9:
									((ZoneSession)(<>8__1.zoneSession)).CompleteRecovery();
									eTTask2 = ((ETTask)(LoginHelper.OnLoginComplete((ZoneSession)(<>8__1.zoneSession), (ZoneLoginResp)(((NetworkResult<ZoneLoginResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <result>5__2)))->Data), (<>8__1.sessionId), (<>8__1.version), (ETCancellationToken)(<>8__1.cancellation)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 22;
										continue;
									}
									goto IL_0775;
								case 5:
									if (((NetworkResult<ZoneLoginResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <result>5__2)))->IsSuccess)
									{
										num2 = 3;
										continue;
									}
									goto IL_097b;
								case 28:
									networkResult = NetworkResult<ZoneLoginResp>.Failure((4));
									break;
								case 22:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 13:
									if (LoginHelper.IsSameLoginConnection((ZoneSession)(<>8__1.zoneSession), (<>8__1.sessionId), (<>8__1.version)))
									{
										num2 = 5;
										continue;
									}
									goto IL_04d9;
								case 23:
									<>8__1.sendErrorHandle = networkComponent.DefaultSendErrorHandler;
									goto IL_0539;
								case 14:
								{
									NetworkResult<ZoneLoginResp> networkResult2 = ((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).GetResult();
									<result>5__2 = networkResult2;
									if (!((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
									{
										num2 = 13;
										continue;
									}
									goto IL_04d9;
								}
								case 2:
									{
										networkResult = <result>5__2;
										break;
									}
									IL_04d9:
									num2 = 25;
									continue;
									IL_0539:
									num2 = 27;
									continue;
									IL_048f:
									num2 = 6;
									continue;
									IL_0566:
									num2 = 2;
									continue;
									IL_0775:
									num2 = 17;
									continue;
									IL_05fb:
									num2 = 10;
									continue;
									IL_0407:
									num2 = 14;
									continue;
									IL_097b:
									num2 = 0;
									continue;
									IL_08c7:
									num2 = 11;
									continue;
									IL_09a7:
									num3 = num4;
									obj = obj2;
									num2 = 20;
									continue;
									IL_0483:
									num2 = 15;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((ZoneSession)(<>8__1.zoneSession)).PendingLoginVersion = (0);
									break;
								case 3:
									if (((Entity)(<>8__1.zoneSession)).InstanceId == <>8__1.sessionId)
									{
										num2 = 2;
										continue;
									}
									break;
								default:
									if (num < 0)
									{
										num2 = 3;
										continue;
									}
									break;
								case 2:
									if (((ZoneSession)(<>8__1.zoneSession)).PendingLoginVersion == <>8__1.version)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_002b:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((networkResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoginRoleAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Scene scene;

			public int zoneId;

			public ETCancellationToken cancellation;

			private <>c__DisplayClass5_0 <>8__1;

			public System.Action onUnregistered;

			private ZoneSession <session>5__2;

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
					int num2 = ((num != 0) ? 14 : 12);
					ZoneLoginReq zoneLoginReq2 = default;
					ZoneSession zoneSession2 = default;
					object obj2 = default;
					NetworkErrorHandle networkErrorHandle2 = default;
					ETTask<NetworkResult<ZoneLoginResp>> eTTask = default;
					ZoneLoginResp zoneLoginResp = default;
					NetworkResult<ZoneLoginResp> networkResult = default;
					LocalStorageComponent localStorageComponent2 = default;
					NetworkReceiveErrorHandle networkReceiveErrorHandle2 = default;
					RetInfo retInfo = default;
					while (true)
					{
						ZoneLoginReq zoneLoginReq;
						ZoneSession zoneSession;
						object obj;
						NetworkErrorHandle networkErrorHandle;
						NetworkReceiveErrorHandle networkReceiveErrorHandle;
						switch (num2)
						{
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 13:
							num2 = 2;
							continue;
						case 6:
							zoneLoginReq = zoneLoginReq2;
							zoneSession = zoneSession2;
							obj = obj2;
							networkErrorHandle = networkErrorHandle2;
							networkReceiveErrorHandle = (<>c.<>9__5_1 = (string _, int _) =>
							{
							});
							goto IL_047c;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneLoginResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							zoneLoginResp = ((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->Data;
							if (((ZoneLoginResp)(zoneLoginResp)).RoleInfo != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0342;
						case 20:
							num2 = (((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 3 : 18);
							continue;
						case 15:
							((LocalStorageComponent)(localStorageComponent2)).SetLongGlobalPref((string)("GID"), ((long)((PlayerComponent)(((Entity)(<session>5__2)).PlayerComp())).GID), (string)("GID"));
							goto case 13;
						case 7:
							onUnregistered();
							goto IL_02f1;
						case 2:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 19:
							if (((ETCancellationToken)(cancellation)).IsCancel())
							{
								goto IL_019a;
							}
							num2 = 20;
							continue;
						case 8:
							eTTask = ((ETTask<NetworkResult<ZoneLoginResp>>)(LoginHelper.Login((ZoneLoginReq)(zoneLoginReq2), (ZoneSession)(zoneSession2), ((byte[])obj2), (NetworkErrorHandle)(networkErrorHandle2), (NetworkReceiveErrorHandle)(networkReceiveErrorHandle2), (ETCancellationToken)(cancellation)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_028f;
						case 17:
							retInfo = ((ZoneLoginResp)(zoneLoginResp)).RetInfo;
							num2 = ((((RetInfo)(retInfo)).RetCode != -300101) ? 9 : 7);
							continue;
						case 9:
							LoginHelper.OnRoleLoginRejected((Scene)(<>8__1.scene), (ZoneSession)(<session>5__2), (RetInfo)(retInfo));
							goto IL_02f1;
						case 11:
							networkResult = ((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->IsSuccess)
							{
								num2 = 19;
								continue;
							}
							goto IL_019a;
						case 18:
							num2 = (((ZoneSession)(<session>5__2)).IsConnOK ? 5 : 4);
							continue;
						case 1:
							((VideoManager)(VideoManager.Instance)).RecordDefaultVideoSecretKey((string)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(zoneLoginResp)).RoleInfo)).VideoDefaultSecretKey));
							goto IL_0342;
						case 3:
						{
							LocalStorageComponent localStorageComponent = ((Entity)(<>8__1.scene)).LocalStorageComp();
							if (localStorageComponent == null)
							{
								localStorageComponent2 = localStorageComponent;
								num2 = 13;
							}
							else
							{
								localStorageComponent2 = localStorageComponent;
								num2 = 15;
							}
							continue;
						}
						case 10:
							flag = (byte)(0) != 0;
							break;
						case 12:
							eTTask = (ETTask<NetworkResult<ZoneLoginResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028f;
						default:
							<>8__1 = new <>c__DisplayClass5_0();
							<>8__1.scene = scene;
							((NetworkComponent)(((Entity)(<>8__1.scene)).GetComponent<NetworkComponent>())).SetZoneId((zoneId));
							<session>5__2 = ((Entity)(<>8__1.scene)).GetComponent<ZoneSession>();
							zoneLoginReq = LoginHelper.CreateLoginRequest((ZoneSession)(<session>5__2), ((uint)(0)), (string)(""), (EnumGenderType)(0));
							zoneSession = <session>5__2;
							obj = null;
							networkErrorHandle = (NET_ERROR_TYPE error) =>
							{
								LoginHelper.OnRoleLoginSendError((Scene)(<>8__1.scene), (NET_ERROR_TYPE)((int)error));
							};
							networkReceiveErrorHandle = <>c.<>9__5_1;
							if (networkReceiveErrorHandle == null)
							{
								networkReceiveErrorHandle2 = networkReceiveErrorHandle;
								networkErrorHandle2 = networkErrorHandle;
								obj2 = obj;
								zoneSession2 = zoneSession;
								zoneLoginReq2 = zoneLoginReq;
								num2 = 6;
								continue;
							}
							goto IL_047c;
						case 0:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_02f1:
							num2 = 0;
							continue;
							IL_047c:
							networkReceiveErrorHandle2 = networkReceiveErrorHandle;
							networkErrorHandle2 = networkErrorHandle;
							obj2 = obj;
							zoneSession2 = zoneSession;
							zoneLoginReq2 = zoneLoginReq;
							num2 = 8;
							continue;
							IL_0342:
							num2 = 17;
							continue;
							IL_028f:
							num2 = 11;
							continue;
							IL_019a:
							num2 = 10;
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
					<>8__1 = null;
					<session>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<session>5__2 = null;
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
		private struct <OnLoginComplete>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneSession zoneSession;

			public ZoneLoginResp resp;

			public ETCancellationToken cancellation;

			public long sessionId;

			public long version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 12 : 13);
					object obj12 = default;
					int num31 = default;
					int num30 = default;
					int num29 = default;
					int num28 = default;
					ETTask eTTask = default;
					object obj4 = default;
					int num4 = default;
					int num6 = default;
					RoleLoginResumeInfoMsg roleLoginResumeInfoMsg = default;
					object obj14 = default;
					int num33 = default;
					int num35 = default;
					int num37 = default;
					int num18 = default;
					int num16 = default;
					int num14 = default;
					object obj7 = default;
					object obj2 = default;
					ETTask<bool> eTTask2 = default;
					object obj10 = default;
					int num23 = default;
					int num22 = default;
					int num21 = default;
					int num20 = default;
					object obj8 = default;
					object obj9 = default;
					object obj5 = default;
					int num8 = default;
					int num9 = default;
					int num10 = default;
					int num11 = default;
					int num12 = default;
					while (true)
					{
						object obj15;
						int num38;
						int num39;
						int num40;
						int num41;
						int num42;
						object obj3;
						int num3;
						int num5;
						int num7;
						object obj6;
						int num13;
						int num15;
						int num17;
						int num19;
						object obj;
						string text;
						switch (num2)
						{
						case 10:
							obj15 = obj12;
							num38 = num31;
							num39 = num30;
							num40 = num29;
							num41 = num28;
							num42 = 0;
							goto IL_0776;
						case 20:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						case 2:
							obj3 = obj4;
							num3 = num4;
							num5 = num6;
							num7 = ((RoleLoginResumeInfoMsg)(roleLoginResumeInfoMsg)).DungeonId;
							goto IL_06f8;
						case 11:
							if (!LoginHelper.IsLoginConnectionActive((ZoneSession)(zoneSession), (sessionId), (version)))
							{
								break;
							}
							num2 = 9;
							continue;
						case 8:
						{
							object obj13 = obj14;
							int num32 = num33;
							int num34 = num35;
							int num36 = num37;
							if (roleLoginResumeInfoMsg == null)
							{
								num18 = num36;
								num16 = num34;
								num14 = num32;
								obj7 = obj13;
								num2 = 21;
							}
							else
							{
								num18 = num36;
								num16 = num34;
								num14 = num32;
								obj7 = obj13;
								num2 = 3;
							}
							continue;
						}
						case 3:
							obj6 = obj7;
							num13 = num14;
							num15 = num16;
							num17 = num18;
							num19 = ((RoleLoginResumeInfoMsg)(roleLoginResumeInfoMsg)).DungeonType;
							goto IL_0734;
						case 19:
							obj = obj2;
							text = ((GCloudConnection)(((ZoneSession)(zoneSession)).ZoneConn)).URL;
							goto IL_07aa;
						case 4:
							obj15 = obj12;
							num38 = num31;
							num39 = num30;
							num40 = num29;
							num41 = num28;
							num42 = ((RoleLoginResumeInfoMsg)(roleLoginResumeInfoMsg)).DungeonState;
							goto IL_0776;
						case 18:
							((ETTask<bool>)(eTTask2)).GetResult();
							if (((ETCancellationToken)(cancellation)).IsCancel())
							{
								break;
							}
							num2 = 11;
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 5:
						{
							((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).InitializeFromLogin((((RoleLoginInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).PlayerInfo)).SvrTime));
							((ZoneSession)(zoneSession)).SyncServerTimeToTimeHelper();
							LoginHelper.SyncLoginInfo((ZoneSession)(zoneSession), (ZoneLoginResp)(resp));
							roleLoginResumeInfoMsg = ((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).ResumeInfo;
							bool flag = ((ZoneLoginResp)(resp)).IsRelogin;
							bool flag2 = roleLoginResumeInfoMsg == null;
							if (roleLoginResumeInfoMsg == null)
							{
								num6 = (flag2 ? 1 : 0);
								num4 = (flag ? 1 : 0);
								obj4 = "[PVPResume][Login] complete isRelogin={0} resumeNull={1} dungeonId={2} dungeonType={3} dungeonState={4}";
								num2 = 16;
							}
							else
							{
								num6 = (flag2 ? 1 : 0);
								num4 = (flag ? 1 : 0);
								obj4 = "[PVPResume][Login] complete isRelogin={0} resumeNull={1} dungeonId={2} dungeonType={3} dungeonState={4}";
								num2 = 2;
							}
							continue;
						}
						case 9:
						{
							((LocalStorageComponent)(((Entity)(((Entity)(zoneSession)).ClientScene())).LocalStorageComp())).InitAccountStorage((((PlayerComponent)(((Entity)(zoneSession)).PlayerComp())).GetUserID()));
							((ZoneSession)(zoneSession)).ZoneLogin();
							((ZoneSession)(zoneSession)).StartReconnectCheck();
							TssDataReporteHandle.Start((Scene)(((Entity)(zoneSession)).ClientScene()));
							CosTmpKeyHandle.Start((Scene)(((Entity)(zoneSession)).ClientScene()));
							Log.Info((string)(ZString.Format((string)("ZoneLoginResp, GID: {0}"), (((PlayerComponent)(((Entity)(zoneSession)).PlayerComp())).GID))));
							((ZoneSession)(zoneSession)).ZoneDisConnectHandler = (OnZoneDisConnect)(null);
							Log.Info((string)(ZString.Concat((string)("[LoginComplete] OpenId="), (string)(((PlayerComponent)(((Entity)(zoneSession)).PlayerComp())).OpenID), (string)(", Role="), (string)(((RoleLoginInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).PlayerInfo)).Name))));
							string text2 = NetworkComponent.EPConfig.Platform.ToString();
							if (((ZoneSession)(zoneSession)).ZoneConn == null)
							{
								obj2 = text2;
								num2 = 6;
							}
							else
							{
								obj2 = text2;
								num2 = 19;
							}
							continue;
						}
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 17 : 5);
							continue;
						case 15:
						{
							object obj11 = obj10;
							int num24 = num23;
							int num25 = num22;
							int num26 = num21;
							int num27 = num20;
							if (roleLoginResumeInfoMsg == null)
							{
								num28 = num27;
								num29 = num26;
								num30 = num25;
								num31 = num24;
								obj12 = obj11;
								num2 = 10;
							}
							else
							{
								num28 = num27;
								num29 = num26;
								num30 = num25;
								num31 = num24;
								obj12 = obj11;
								num2 = 4;
							}
							continue;
						}
						case 1:
						{
							VGameReport.reportLoginEvent((string)(obj8), (string)(obj9), (string)("Login_Success"), (ExprUtility.Multiply((-1691519837), (0))), (string)(""));
							VGameReport.ReportLoginStep((LoginStep)(19), (Dictionary<string, string>)(null));
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(zoneSession)).ClientScene();
							Evt_LoginData evt_LoginData = new Evt_LoginData
							{
								result = (LoginResult)(0),
								isRelogin = (((ZoneSession)(zoneSession)).LoginType == 2),
								data = ((ZoneLoginResp)(resp)).RoleInfo
							};
							TraceRt.ViewEnter((ExprUtility.Add((-886660916), (915429863))));
							ETTask eTTask3 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_LoginData));
							TraceRt.ViewExit();
							((ETTask)(eTTask3)).Coroutine();
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(zoneSession)).ClientScene();
							TraceRt.ViewEnter((491623013));
							ETTask eTTask4 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_009d;
						}
						case 21:
							obj6 = obj7;
							num13 = num14;
							num15 = num16;
							num17 = num18;
							num19 = 0;
							goto IL_0734;
						case 14:
							Log.LogInfo((string)(obj5), (((byte)num8)) != 0, (((byte)num9)) != 0, (num10), (num11), (num12));
							((ETTask<bool>)(LoginHelper.SyncSystemStoryInfo((ZoneSession)(zoneSession)))).Coroutine();
							eTTask2 = ((ETTask<bool>)(((StoryVariableComponent)(((Entity)(((Entity)(zoneSession)).ClientScene())).GetComponent<StoryVariableComponent>())).InitVariableFromServer())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0613;
						case 12:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0613;
						case 16:
							obj3 = obj4;
							num3 = num4;
							num5 = num6;
							num7 = 0;
							goto IL_06f8;
						case 6:
							obj = obj2;
							text = "";
							goto IL_07aa;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0613:
							num2 = 18;
							continue;
							IL_0734:
							num20 = num19;
							num21 = num17;
							num22 = num15;
							num23 = num13;
							obj10 = obj6;
							num2 = 15;
							continue;
							IL_0776:
							num12 = num42;
							num11 = num41;
							num10 = num40;
							num9 = num39;
							num8 = num38;
							obj5 = obj15;
							num2 = 14;
							continue;
							IL_06f8:
							num37 = num7;
							num35 = num5;
							num33 = num3;
							obj14 = obj3;
							num2 = 8;
							continue;
							IL_009d:
							num2 = 0;
							continue;
							IL_07aa:
							obj9 = text;
							obj8 = obj;
							num2 = 1;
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
		private struct <RegisterAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ETCancellationToken cancellation;

			public Action<int> showRegistrationError;

			public int zoneId;

			public Scene scene;

			public string name;

			public EnumGenderType gender;

			private <>c__DisplayClass4_0 <>8__1;

			public string zoneUrl;

			private <>c__DisplayClass4_1 <>8__2;

			private long <sessionId>5__2;

			private long <version>5__3;

			private object <>u__1;

			private long <retryVersion>5__4;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = 2;
					ETTask<NetworkResult<ZoneLoginResp>> eTTask = default;
					NetworkResult<ZoneLoginResp> networkResult = default;
					int num3 = default;
					string text = default;
					LocalStorageComponent localStorageComponent2 = default;
					ETTask<(int, string)> eTTask4 = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)3)
							{
								num2 = 5;
								continue;
							}
							break;
						case 0:
							flag = (byte)(0) != 0;
							goto end_IL_002b;
						case 5:
							<>8__1 = new <>c__DisplayClass4_0();
							<>8__1.cancellation = cancellation;
							<>8__1.showRegistrationError = showRegistrationError;
							if (zoneId != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_01df;
						case 4:
							flag = (byte)(0) != 0;
							goto end_IL_002b;
						case 7:
							<sessionId>5__2 = ((Entity)(<>8__1.session)).InstanceId;
							((ZoneSession)(<>8__1.session)).PendingRegistration = (ETCancellationToken)(<>8__1.cancellation);
							break;
						case 8:
							if (<>8__1.cancellation == null)
							{
								num2 = 3;
								continue;
							}
							goto IL_005c;
						case 3:
							<>8__1.cancellation = new ETCancellationToken();
							goto IL_005c;
						case 1:
							if (!((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
							{
								num2 = 9;
								continue;
							}
							goto IL_01df;
						case 9:
							<>8__1.session = ((Entity)(scene)).GetComponent<ZoneSession>();
							if (((ZoneSession)(<>8__1.session)).PendingRegistration != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0193;
						case 6:
							{
								if (!((ETCancellationToken)(((ZoneSession)(<>8__1.session)).PendingRegistration)).IsCancel())
								{
									num2 = 4;
									continue;
								}
								goto IL_0193;
							}
							IL_0193:
							num2 = 8;
							continue;
							IL_01df:
							num2 = 0;
							continue;
							IL_005c:
							num2 = 7;
							continue;
						}
						try
						{
							num2 = num switch
							{
								3 => 7, 
								2 => 8, 
								1 => 5, 
								0 => 11, 
								_ => 31, 
							};
							while (true)
							{
								switch (num2)
								{
								case 11:
									eTTask = (ETTask<NetworkResult<ZoneLoginResp>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03d1;
								case 22:
									networkResult = ((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).GetResult();
									goto IL_0364;
								case 13:
									LoginHelper.OnConnectError((num3), (string)(text));
									flag = (byte)(0) != 0;
									break;
								case 19:
									((LocalStorageComponent)(localStorageComponent2)).SetLongGlobalPref((string)("GID"), ((long)((PlayerComponent)(((Entity)(<>8__1.session)).PlayerComp())).GID), (string)("GID"));
									goto case 0;
								case 17:
								{
									LocalStorageComponent localStorageComponent = ((Entity)(scene)).LocalStorageComp();
									if (localStorageComponent == null)
									{
										localStorageComponent2 = localStorageComponent;
										num2 = 0;
									}
									else
									{
										localStorageComponent2 = localStorageComponent;
										num2 = 19;
									}
									continue;
								}
								case 23:
								{
									int num4 = 0;
									int num5 = 0;
									TraceRt.ViewEnter((464041785));
									UIHelper.ShowTips((string)("服务器 Url 为空"), (TipsMode)(num4), (num5));
									TraceRt.ViewExit();
									flag = (byte)(0) != 0;
									break;
								}
								case 10:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneLoginResp>>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 21:
									eTTask = ((ETTask<NetworkResult<ZoneLoginResp>>)(Send(ref <>8__2))).GetAwaiter();
									if (!((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).IsCompleted)
									{
										num2 = 10;
										continue;
									}
									goto IL_098d;
								case 9:
								{
									ETTask<(int, string)> eTTask3 = LoginHelper.ZoneConnect((Scene)(scene), (ChannelType)((int)CurrentChannelType), (string)(zoneUrl), (ETCancellationToken)(<>8__1.cancellation));
									<retryVersion>5__4 = ((ZoneSession)(<>8__1.session)).ConnectionVersion;
									eTTask4 = ((ETTask<(int, string)>)(eTTask3)).GetAwaiter();
									if (!((ETTask<(int, string)>)(eTTask4)).IsCompleted)
									{
										num2 = 14;
										continue;
									}
									goto IL_0307;
								}
								case 0:
									num2 = 25;
									continue;
								case 2:
									if (LoginHelper.IsSameLoginConnection((ZoneSession)(<>8__1.session), (<sessionId>5__2), (<version>5__3)))
									{
										num2 = 15;
										continue;
									}
									goto IL_0364;
								case 32:
									networkResult = ((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).GetResult();
									if (!((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->IsSuccess)
									{
										num2 = 26;
										continue;
									}
									goto IL_0364;
								case 5:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0732;
								case 1:
									num2 = (string.IsNullOrEmpty(zoneUrl) ? 23 : 9);
									continue;
								case 16:
									if (((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
									{
										num2 = 30;
										continue;
									}
									goto IL_052f;
								case 33:
									(num3, text) = ((ETTask<(int, string)>)(eTTask4)).GetResult();
									if (!((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
									{
										num2 = 4;
										continue;
									}
									goto IL_092d;
								case 3:
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									break;
								case 28:
									if (!((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
									{
										num2 = 2;
										continue;
									}
									goto IL_0364;
								case 27:
									if (LoginHelper.IsSameLoginConnection((ZoneSession)(<>8__1.session), (<sessionId>5__2), (<version>5__3)))
									{
										num2 = 1;
										continue;
									}
									goto IL_0313;
								case 24:
									flag = (byte)(0) != 0;
									break;
								case 15:
									if (!((ZoneSession)(<>8__1.session)).IsConnOK)
									{
										num2 = 12;
										continue;
									}
									goto IL_0364;
								case 30:
									if (!((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
									{
										num2 = 17;
										continue;
									}
									goto IL_052f;
								case 26:
									if (((NetworkResult<ZoneLoginResp>*)((nint)(&networkResult)))->ErrorCode != (1))
									{
										num2 = 28;
										continue;
									}
									goto IL_0364;
								case 12:
									eTTask2 = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(<>8__1.cancellation)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 20;
										continue;
									}
									goto IL_0732;
								default:
									<>8__2.network = ((Entity)(scene)).GetComponent<NetworkComponent>();
									((NetworkComponent)(<>8__2.network)).SetZoneId((zoneId));
									<version>5__3 = ((ZoneSession)(<>8__1.session)).ConnectionVersion;
									<>8__2.req = LoginHelper.CreateLoginRequest((ZoneSession)(<>8__1.session), ((uint)ExprUtility.Xor((-2097817526), (-2097817525))), (string)(name), (EnumGenderType)((int)gender));
									eTTask = ((ETTask<NetworkResult<ZoneLoginResp>>)(Send(ref <>8__2))).GetAwaiter();
									if (!((ETTask<NetworkResult<ZoneLoginResp>>)(eTTask)).IsCompleted)
									{
										num2 = 29;
										continue;
									}
									goto IL_03d1;
								case 6:
									flag = (byte)(0) != 0;
									break;
								case 8:
									eTTask4 = (ETTask<(int, string)>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0307;
								case 14:
									num = (<>1__state = 2);
									<>u__1 = eTTask4;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask4)), ref this);
									return;
								case 18:
									((ETTask)(eTTask2)).GetResult();
									if (!((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
									{
										num2 = 27;
										continue;
									}
									goto IL_0313;
								case 7:
									eTTask = (ETTask<NetworkResult<ZoneLoginResp>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_098d;
								case 20:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 29:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneLoginResp>>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 4:
									if (LoginHelper.IsSameLoginConnection((ZoneSession)(<>8__1.session), (<sessionId>5__2), (<retryVersion>5__4)))
									{
										num2 = ((num3 != 0) ? 13 : 21);
										continue;
									}
									goto IL_092d;
								case 25:
									{
										flag = (byte)(1) != 0;
										break;
									}
									IL_0307:
									num2 = 33;
									continue;
									IL_0364:
									num2 = 16;
									continue;
									IL_098d:
									num2 = 22;
									continue;
									IL_0313:
									num2 = 6;
									continue;
									IL_092d:
									num2 = 3;
									continue;
									IL_052f:
									num2 = 24;
									continue;
									IL_03d1:
									num2 = 32;
									continue;
									IL_0732:
									num2 = 18;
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
								case 3:
									((ZoneSession)(<>8__1.session)).PendingRegistration = (ETCancellationToken)(null);
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									if (((Entity)(<>8__1.session)).InstanceId == <sessionId>5__2)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									if (((ZoneSession)(<>8__1.session)).PendingRegistration == <>8__1.cancellation)
									{
										num2 = 3;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_002b:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <SyncSystemStoryInfo>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ZoneSession zoneSession;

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
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((SystemStoryComponent)(((Entity)(zoneSession)).SystemStoryComp())).RequestSystemStoryInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_007b;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007b;
						case 1:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007b:
							num2 = 1;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryResumeCultivationBattleSettle>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent dungeonComp;

			public Scene clientScene;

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
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					EDungeonType eDungeonType = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0115;
						case 8:
							num2 = (((DungeonComponent)(dungeonComp)).NeedsResumeBattleButEnd() ? 4 : 6);
							continue;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 2:
							if (eDungeonType != (EDungeonType)7)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e0;
						default:
							eDungeonType = ((DungeonComponent)(dungeonComp)).GetDungeonType();
							if (eDungeonType != (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							goto IL_00e0;
						case 4:
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(clientScene), (ESystemDomainType)(2), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0115;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0115:
							num2 = 5;
							continue;
							IL_00e0:
							num2 = 8;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryResumeFirstGloryMemorySaveAsync>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Scene scene;

			private Evt_TryResumeFirstGloryMemorySave <evt>5__2;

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
					int num2 = ((num != 0) ? 3 : 1);
					GloryMemoryComponent gloryMemoryComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (!((GloryMemoryComponent)(gloryMemoryComponent)).HasUnsaveTeam())
							{
								goto IL_0120;
							}
							num2 = 4;
							continue;
						default:
							gloryMemoryComponent = ((Entity)(this.scene)).GloryMemoryComp();
							if (((GloryMemoryComponent)(gloryMemoryComponent)).IsFirstGloryMemory())
							{
								num2 = 2;
								continue;
							}
							goto IL_0120;
						case 4:
						{
							<evt>5__2 = new Evt_TryResumeFirstGloryMemorySave
							{
								Result = new GloryMemoryResumeSaveResult()
							};
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = this.scene;
							Evt_TryResumeFirstGloryMemorySave evt_TryResumeFirstGloryMemorySave = <evt>5__2;
							TraceRt.ViewEnter((311468242));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_TryResumeFirstGloryMemorySave));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0188;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0188;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = <evt>5__2.Result.Handled;
								break;
							}
							IL_0188:
							num2 = 5;
							continue;
							IL_0120:
							num2 = 6;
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
					<evt>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<evt>5__2 = default;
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
		private struct <ZoneConnect>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(int, string)> <>t__builder;

			public ETCancellationToken cancellation;

			public string url;

			public Scene clientScene;

			public ChannelType platform;

			private <>c__DisplayClass2_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(int, string) tuple;
				try
				{
					if (num == 0)
					{
						goto IL_01a7;
					}
					int num2 = 2;
					ConnectorComponent connectorComponent = default;
					ETCancellationToken eTCancellationToken = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							url = ZString.Concat((string)("tcp://"), (string)(url));
							goto IL_00a6;
						default:
							<>8__1 = new <>c__DisplayClass2_0();
							num2 = (((ETCancellationToken)(cancellation)).IsCancel() ? 5 : 1);
							continue;
						case 3:
						{
							connectorComponent = ((Entity)(clientScene)).GetComponent<ConnectorComponent>();
							((ConnectorComponent)(connectorComponent)).Url = (string)(url);
							ETCancellationToken eTCancellationToken2 = cancellation;
							if (eTCancellationToken2 == null)
							{
								eTCancellationToken = eTCancellationToken2;
								num2 = 4;
							}
							else
							{
								eTCancellationToken = eTCancellationToken2;
								num2 = 0;
							}
							continue;
						}
						case 0:
							((ETCancellationToken)(eTCancellationToken)).Add((System.Action)(new System.Action(Cancel)));
							break;
						case 1:
							<>8__1.tcs = ETTask<(int, string)>.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (!url.StartsWith("tcp://"))
							{
								num2 = 6;
								continue;
							}
							goto IL_00a6;
						case 5:
							tuple = (4, string.Empty);
							goto end_IL_0030;
						case 4:
							break;
							IL_00a6:
							num2 = 3;
							continue;
						}
						goto IL_01a7;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_01a7:
					try
					{
						num2 = ((num == 0) ? 3 : 0);
						ETTask<(int, string)> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask<(int, string)>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_027f;
							default:
								((ConnectorComponent)(connectorComponent)).Connect((2), (ChannelType)((int)platform), (System.Action)((System.Action)(() =>
								{
									Complete((0), (string)(string.Empty));
								})), (Action<int, string>)((Action<int, string>)((int code, string message) =>
								{
									Complete((code), (string)(message));
								})), (((byte)(0))) != 0);
								eTTask = ((ETTask<(int, string)>)(<>8__1.tcs)).GetAwaiter();
								if (!((ETTask<(int, string)>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_027f;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								{
									tuple = ((ETTask<(int, string)>)(eTTask)).GetResult();
									break;
								}
								IL_027f:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						ETCancellationToken eTCancellationToken4 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								break;
							case 2:
							{
								ETCancellationToken eTCancellationToken3 = cancellation;
								if (eTCancellationToken3 == null)
								{
									eTCancellationToken4 = eTCancellationToken3;
									num2 = 1;
								}
								else
								{
									eTCancellationToken4 = eTCancellationToken3;
									num2 = 3;
								}
								continue;
							}
							case 3:
								((ETCancellationToken)(eTCancellationToken4)).Remove((System.Action)(new System.Action(Cancel)));
								break;
							default:
								if (num < 0)
								{
									num2 = 2;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
				void Cancel()
				{
					Complete((4), (string)(string.Empty));
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static bool DisableForcedCultivation;

		public static ChannelType CurrentChannelType;

		[AsyncStateMachine(typeof(<ZoneConnect>d__2))]
		public unsafe static ETTask<(int, string)> ZoneConnect(Scene clientScene, ChannelType platform, string url, ETCancellationToken cancellation = null)
		{
			<ZoneConnect>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(int, string)>.Create();
			obj.clientScene = clientScene;
			obj.platform = platform;
			obj.url = url;
			obj.cancellation = cancellation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<ZoneConnect>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ZoneLoginReq CreateLoginRequest(ZoneSession zoneSession, uint logintype, string name = "", EnumGenderType gender = EnumGenderType.EGenderTypePrivate)
		{
			int num = 5;
			ZoneLoginReq zoneLoginReq4 = default;
			MSDKLoginRet accountInfo = default;
			ZoneLoginReq zoneLoginReq2 = default;
			ZoneLoginReq zoneLoginReq7 = default;
			string text = default;
			ClientPayMsg clientPayMsg = default;
			string text2 = default;
			while (true)
			{
				ZoneLoginReq zoneLoginReq3;
				ZoneLoginReq zoneLoginReq5;
				ZoneLoginReq zoneLoginReq6;
				switch (num)
				{
				case 1:
					zoneLoginReq3 = zoneLoginReq4;
					if (((MSDKLoginRet)(accountInfo)).Pf != null)
					{
						zoneLoginReq2 = zoneLoginReq3;
						num = 7;
						break;
					}
					goto IL_014c;
				case 6:
					zoneLoginReq5 = zoneLoginReq7;
					text = SDKUtil.GetQQPayToken((string)(((PlayerComponent)(((Entity)(zoneSession)).PlayerComp())).QQPayToken));
					if (text != null)
					{
						zoneLoginReq4 = zoneLoginReq5;
						num = 4;
						break;
					}
					goto IL_0130;
				case 0:
					zoneLoginReq6 = zoneLoginReq7;
					((ClientPayMsg)(clientPayMsg)).AccessInfo = (string)(text2);
					goto IL_0114;
				case 2:
					zoneLoginReq6 = zoneLoginReq2;
					text2 = SDKUtil.GetAccessToken();
					if (text2 != null)
					{
						zoneLoginReq7 = zoneLoginReq6;
						num = 0;
						break;
					}
					goto IL_0114;
				case 4:
					zoneLoginReq5 = zoneLoginReq4;
					((ClientPayMsg)(clientPayMsg)).PayToken = (string)(text);
					goto IL_0130;
				case 7:
					zoneLoginReq3 = zoneLoginReq2;
					((ClientPayMsg)(clientPayMsg)).PfStr = (string)(((MSDKLoginRet)(accountInfo)).Pf);
					goto IL_014c;
				default:
					zoneLoginReq3 = new ZoneLoginReq();
					((ZoneLoginReq)(zoneLoginReq3)).ClientType = (2);
					clientPayMsg = new ClientPayMsg();
					accountInfo = NetworkComponent.AccountInfo;
					if (accountInfo != null)
					{
						zoneLoginReq2 = zoneLoginReq3;
						num = 2;
						break;
					}
					goto IL_014c;
				case 3:
					{
						ZoneLoginReq zoneLoginReq = zoneLoginReq2;
						((ZoneLoginReq)(zoneLoginReq)).PayMsg = (ClientPayMsg)(clientPayMsg);
						((ZoneLoginReq)(zoneLoginReq)).LoginType = ((int)logintype);
						((ZoneLoginReq)(zoneLoginReq)).RegName = (string)(name);
						((ZoneLoginReq)(zoneLoginReq)).Gender = ((int)gender);
						((ZoneLoginReq)(zoneLoginReq)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
						((ClientVersionMsg)(((ZoneLoginReq)(zoneLoginReq)).ClientVersion)).AppVersion = (LoginHelper.GetClientAppVersion());
						((ClientVersionMsg)(((ZoneLoginReq)(zoneLoginReq)).ClientVersion)).ResVersion = (LoginHelper.GetClientResVersion());
						((ClientVersionMsg)(((ZoneLoginReq)(zoneLoginReq)).ClientVersion)).ApkVersion = (VersionUtil.toSimpleVersion((string)(VersionPath.ApkVersion)));
						((ZoneLoginReq)(zoneLoginReq)).OssMsg = (OssInfo)(((EventSystem)(Singleton<EventSystem>.Instance)).Invoke<Evt_GI_GetOssInfo, OssInfo>((default)));
						return zoneLoginReq;
					}
					IL_0130:
					zoneLoginReq4 = zoneLoginReq5;
					num = 1;
					break;
					IL_0114:
					zoneLoginReq7 = zoneLoginReq6;
					num = 6;
					break;
					IL_014c:
					zoneLoginReq2 = zoneLoginReq3;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RegisterAsync>d__4))]
		public unsafe static ETTask<bool> RegisterAsync(Scene scene, int zoneId, string zoneUrl, string name, EnumGenderType gender, ETCancellationToken cancellation, Action<int> showRegistrationError)
		{
			<RegisterAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.scene = scene;
			obj.zoneId = zoneId;
			obj.zoneUrl = zoneUrl;
			obj.name = name;
			obj.gender = gender;
			obj.cancellation = cancellation;
			obj.showRegistrationError = showRegistrationError;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<RegisterAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoginRoleAsync>d__5))]
		public unsafe static ETTask<bool> LoginRoleAsync(Scene scene, int zoneId, ETCancellationToken cancellation, System.Action onUnregistered)
		{
			<LoginRoleAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.scene = scene;
			obj.zoneId = zoneId;
			obj.cancellation = cancellation;
			obj.onUnregistered = onUnregistered;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<LoginRoleAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void OnRoleLoginSendError(Scene scene, NET_ERROR_TYPE error)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((error == (NET_ERROR_TYPE)3) ? 2 : 1);
					break;
				case 2:
					NetWorkUtils.ShowErrorMessage((string)("登录请求超时，请重新登陆"), ((int)error), (Scene)(scene), (System.Action)(null));
					return;
				case 1:
					NetWorkUtils.ShowErrorMessage((string)("网络连接断开"), ((int)error), (Scene)(scene), (System.Action)(null));
					TraceRt.ViewEnter((0x103DF344 ^ 516071471));
					UIHelper.ClearMessageBox();
					TraceRt.ViewExit();
					SDKUtil.LogoutGame((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		private static void OnRoleLoginRejected(Scene scene, ZoneSession session, RetInfo error)
		{
			int num = 7;
			int num2 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (NetWorkUtils.IsLoginTicketExpired((num2)) ? 6 : 0);
					break;
				case 6:
					((ZoneSession)(session)).ZoneDisconnect((104));
					((ZoneSession)(session)).ClearToken = (((byte)(1))) != 0;
					obj = (SDKUtil.IsPCPlatform ? "登录信息已过期，请重新启动游戏" : "登录信息已过期，请重新登录");
					num = 4;
					break;
				case 5:
				{
					string text = ZString.Concat((string)("账号被封禁\n"), (string)(((RetInfo)(error)).RetMsg));
					int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num5 = 0;
					TraceRt.ViewEnter((339583022));
					UIHelper.ShowMessagePopup((string)(text), (Action<CommonPopupCallbackData>)(null), (MessageBoxStyle)(num3), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num4)) != 0, (null), (CommonPopupState)(num5));
					TraceRt.ViewExit();
					goto IL_0169;
				}
				case 4:
					NetWorkUtils.ShowErrorMessage((string)(obj), (num2), (Scene)(scene), (System.Action)(new System.Action(SDKUtil.HandleLoginTicketExpired)));
					goto IL_0169;
				case 0:
					num = ((num2 != ExprUtility.Multiply((2095140911), (-721463276))) ? 3 : 5);
					break;
				case 3:
					NetWorkUtils.ShowErrorMessageFromServer((string)(((RetInfo)(error)).RetMsg), (num2), (Scene)(scene), (System.Action)(null));
					goto IL_0169;
				default:
					num2 = ((RetInfo)(error)).RetCode;
					if (!LoginHelper.TryHandleVersionError((ZoneSession)(session), (num2), (string)(((RetInfo)(error)).RetMsg)))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					{
						((ConnectorComponent)(((Entity)(scene)).GetComponent<ConnectorComponent>())).CloseConnection();
						return;
					}
					IL_0169:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Login>d__8))]
		public unsafe static ETTask<NetworkResult<ZoneLoginResp>> Login(ZoneLoginReq req, ZoneSession zoneSession, byte[] client_state = null, NetworkErrorHandle sendErrorHandle = null, NetworkReceiveErrorHandle receiveErrorHandle = null, ETCancellationToken cancellation = null)
		{
			<Login>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>.Create();
			obj.req = req;
			obj.zoneSession = zoneSession;
			obj.sendErrorHandle = sendErrorHandle;
			obj.receiveErrorHandle = receiveErrorHandle;
			obj.cancellation = cancellation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<Login>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<NetworkResult<ZoneLoginResp>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsSameLoginConnection(ZoneSession zoneSession, long sessionId, long version)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ZoneSession)(zoneSession)).ConnectionVersion == version;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((((Entity)(zoneSession)).InstanceId == sessionId) ? 1 : 0);
			}
		}

		private static bool IsLoginConnectionActive(ZoneSession zoneSession, long sessionId, long version)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ZoneSession)(zoneSession)).IsConnOK;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!LoginHelper.IsSameLoginConnection((ZoneSession)(zoneSession), (sessionId), (version))) ? 0 : 1);
			}
		}

		[AsyncStateMachine(typeof(<OnLoginComplete>d__11))]
		private unsafe static ETTask OnLoginComplete(ZoneSession zoneSession, ZoneLoginResp resp, long sessionId, long version, ETCancellationToken cancellation)
		{
			<OnLoginComplete>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.zoneSession = zoneSession;
			obj.resp = resp;
			obj.sessionId = sessionId;
			obj.version = version;
			obj.cancellation = cancellation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<OnLoginComplete>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SyncLoginInfo(ZoneSession zoneSession, ZoneLoginResp resp)
		{
			PlayerComponent playerComponent = ((Entity)(zoneSession)).PlayerComp();
			((VideoManager)(VideoManager.Instance)).RecordDefaultVideoSecretKey((string)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).VideoDefaultSecretKey));
			((PlayerComponent)(playerComponent)).SyncPlayerInfoFromLogin((RoleLoginInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).PlayerInfo), (((ZoneLoginResp)(resp)).LoginType));
			((PlayerComponent)(playerComponent)).SyncDailyClearCfg((DayAndWeekClearCfg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).DayAndWeekClearCfg));
			((PlayerComponent)(playerComponent)).SyncMyIdolInfoFromLogin((RoleLoginMyidolInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).MyidolInfo));
			((PlayerComponent)(playerComponent)).SyncVtuberChallengeBatchesFromLogin((RoleLoginActInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).ActInfo));
			((SystemEntryComponent)(((Entity)(zoneSession)).SystemEntryComp())).SyncFromLogin((RoleLoginSystemInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).SystemInfo));
			((FunctionUnlockComponent)(((Entity)(zoneSession)).FunctionUnlockComp())).SyncFromLogin((RoleLoginSystemInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).SystemInfo));
			((DungeonComponent)(((Entity)(zoneSession)).DungeonComp())).SyncFromLogin((RoleLoginResumeInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).ResumeInfo));
			((CultivationComponent)(((Entity)(zoneSession)).CultivationComp())).SyncFromLogin((RoleLoginCultivateInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).CultivateInfo));
			((ScenarioComponent)(((Entity)(zoneSession)).ScenarioComp())).SyncCommissionClaimableFromLogin((RoleLoginCultivateInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).CultivateInfo));
			((GloryMemoryComponent)(((Entity)(zoneSession)).GloryMemoryComp())).SyncUnsaveTeamIdListFromLogin((RoleLoginCultivateInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).CultivateInfo));
			((GloryMemoryComponent)(((Entity)(zoneSession)).GloryMemoryComp())).SyncSaveStateFromLogin((RoleLoginGloryMemoryInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).GloryMemoryInfo));
			((RedPointComponent)(((Entity)(zoneSession)).RedPointComp())).SyncFromGloryMemoryLoginInfo((RoleLoginGloryMemoryInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).GloryMemoryInfo));
			((GloryMemoryComponent)(((Entity)(zoneSession)).GloryMemoryComp())).ReconcileTempTeamRedPoint();
			((RedPointComponent)(((Entity)(zoneSession)).RedPointComp())).SyncFromAssistCardLoginInfo((RoleLoginAssistCardInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).AssistCardInfo));
			((CharacterComponent)(((Entity)(zoneSession)).CharacterComp())).SyncFromLogin((RoleLoginVtuberInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).VtuberInfo));
			((RedPointComponent)(((Entity)(zoneSession)).RedPointComp())).SyncFromVtuberLoginInfo((RoleLoginVtuberInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).VtuberInfo));
			((CoachComponent)(((Entity)(zoneSession)).CoachComp())).SyncFromLogin((RoleLoginCoachTowerInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).CoachTowerInfo));
			((MyIdolComponent)(((Entity)(zoneSession)).MyIdolComp())).SyncFromLogin((RoleLoginMyidolInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).MyidolInfo));
			((MyIdolComponent)(((Entity)(zoneSession)).MyIdolComp())).SyncFromLoginDayAndWeekClearCfg((DayAndWeekClearCfg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).DayAndWeekClearCfg));
			((BackpackComponent)(((Entity)(zoneSession)).BackpackComp())).SyncItemList((RepeatedField<ItemMsg>)(((RoleLoginItemInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).ItemInfo)).VirtualItem), (RepeatedField<ItemMsg>)(((RoleLoginItemInfoMsg)(((ZoneLoginRoleInfo)(((ZoneLoginResp)(resp)).RoleInfo)).ItemInfo)).MainBagItemList));
		}

		[AsyncStateMachine(typeof(<SyncSystemStoryInfo>d__13))]
		private unsafe static ETTask<bool> SyncSystemStoryInfo(ZoneSession zoneSession)
		{
			<SyncSystemStoryInfo>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.zoneSession = zoneSession;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<SyncSystemStoryInfo>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoLobbyNewPlayer>d__14))]
		public unsafe static ETTask GotoLobbyNewPlayer()
		{
			<GotoLobbyNewPlayer>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<GotoLobbyNewPlayer>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoLobbyNormal>d__15))]
		public unsafe static ETTask GotoLobbyNormal()
		{
			<GotoLobbyNormal>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<GotoLobbyNormal>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryResumeCultivationBattleSettle>d__16))]
		private unsafe static ETTask<bool> TryResumeCultivationBattleSettle(Scene clientScene, DungeonComponent dungeonComp)
		{
			<TryResumeCultivationBattleSettle>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.clientScene = clientScene;
			obj.dungeonComp = dungeonComp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<TryResumeCultivationBattleSettle>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<TryResumeFirstGloryMemorySaveAsync>d__17))]
		private unsafe static ETTask<bool> TryResumeFirstGloryMemorySaveAsync(Scene scene)
		{
			<TryResumeFirstGloryMemorySaveAsync>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoginHelper.<TryResumeFirstGloryMemorySaveAsync>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool TryHandleVersionError(ZoneSession session, int code, string serverMessage)
		{
			int num = 4;
			string text2 = default;
			object obj2 = default;
			string text = default;
			object obj = default;
			object obj4 = default;
			SvrErrorCode svrErrorCode = default;
			bool flag = default;
			CErrorInfo cErrorInfo2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 3:
					obj3 = null;
					goto IL_027d;
				case 5:
					text2 = (string)obj2;
					num = (string.IsNullOrEmpty(text2) ? 8 : 12);
					break;
				case 2:
					text = (string)obj;
					goto IL_0139;
				case 8:
					if (!string.IsNullOrEmpty(serverMessage))
					{
						num = 1;
						break;
					}
					goto IL_0139;
				case 7:
					return (byte)(0) != 0;
				case 0:
					obj4 = ((code == -300130) ? "当前程序版本过低，请重启更新客户端" : "资源版本过低，请重启更新资源");
					num = 11;
					break;
				case 14:
					return (byte)(1) != 0;
				case 16:
					obj = ((code != ExprUtility.Xor((-141335515), (141037463))) ? "您当前版本不是最新，请重启更新客户端" : "版本异常，请重启更新客户端");
					num = 2;
					break;
				case 10:
					if ((uint)ExprUtility.Subtract(((int)svrErrorCode), (-300110)) > (uint)(1))
					{
						num = 7;
					}
					else
					{
						num = ((!flag) ? 6 : 14);
					}
					break;
				case 9:
					obj3 = ((CErrorInfo)(cErrorInfo2)).Text;
					goto IL_027d;
				case 11:
					text = (string)obj4;
					if (!flag)
					{
						num = 15;
						break;
					}
					goto IL_0139;
				default:
					flag = ((ZoneSession)(session)).LoginType == (1);
					svrErrorCode = (SvrErrorCode)code;
					num = (((uint)ExprUtility.Subtract(((int)svrErrorCode), (-300131)) > (uint)(1)) ? 10 : 0);
					break;
				case 6:
					text = serverMessage;
					if (string.IsNullOrEmpty(text))
					{
						num = 16;
						break;
					}
					goto IL_0139;
				case 1:
					text = serverMessage;
					goto IL_0139;
				case 12:
					text = text2;
					goto IL_0139;
				case 15:
				{
					CErrorInfo cErrorInfo = ((TbErrorInfo)(((Tables)(CfgManager.tables)).TbErrorInfo)).GetOrDefault((code));
					if (cErrorInfo == null)
					{
						cErrorInfo2 = cErrorInfo;
						num = 3;
					}
					else
					{
						cErrorInfo2 = cErrorInfo;
						num = 9;
					}
					break;
				}
				case 13:
					{
						((ZoneSession)(session)).ZoneDisconnect((code));
						NetWorkUtils.ShowErrorMessage((string)(text), (code), (Scene)(((Entity)(session)).ClientScene()), (System.Action)(new System.Action(SDKUtil.RebootGame)));
						return (byte)(1) != 0;
					}
					IL_027d:
					obj2 = obj3;
					num = 5;
					break;
					IL_0139:
					num = 13;
					break;
				}
			}
		}

		public static void OnConnectError(int errCode, string err)
		{
			int num = 1;
			Action<MessageBoxCallbackData> action3 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				Action<MessageBoxCallbackData> action;
				switch (num)
				{
				case 2:
					if (errCode != 106)
					{
						num = 4;
						break;
					}
					goto IL_0046;
				case 9:
					if (errCode != 2)
					{
						num = 0;
						break;
					}
					goto IL_0046;
				case 3:
					obj = "登录信息已过期，请重新启动游戏";
					action = <>c.<>9__19_0;
					if (action == null)
					{
						action3 = action;
						obj2 = obj;
						num = 5;
						break;
					}
					goto IL_01c8;
				case 4:
					if (errCode != 107)
					{
						num = 9;
						break;
					}
					goto IL_0046;
				default:
					Log.Warning((string)(ZString.Concat((string)("网络异常 onConnectError"), (string)(err), (string)(" ,code:"), (errCode), (string)(", url:"), (string)(GCloudConnection.LastConnectUrl), (string)(", "), (string)(GCloudConnection.LastErrorDetail))));
					if (SDKUtil.IsPCPlatform)
					{
						num = 6;
						break;
					}
					goto IL_003e;
				case 0:
					ExprUtility.Add((2138361805), (-2138361779));
					goto IL_0046;
				case 6:
					if (NetWorkUtils.IsLoginTicketExpired((errCode)))
					{
						num = 3;
						break;
					}
					goto IL_003e;
				case 7:
				{
					object obj3 = obj2;
					Action<MessageBoxCallbackData> action2 = action3;
					int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num5 = 1;
					int num6 = 1;
					int num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					TraceRt.ViewEnter((450044029));
					UIHelper.ShowMessageBox((string)(obj3), (Action<MessageBoxCallbackData>)(action2), (MessageBoxStyle)(num4), (MessageBoxType)(num5), (string)("退出"), (string)(""), (((byte)num6)) != 0, (BtnColor)(num7), (System.Action)(null));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					obj = obj2;
					action = (<>c.<>9__19_0 = (MessageBoxCallbackData _) =>
					{
						SDKUtil.HandleLoginTicketExpired();
					});
					goto IL_01c8;
				case 8:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						int num3 = 0;
						TraceRt.ViewEnter((200068891));
						UIHelper.ShowTips((string)(err), (TipsMode)(num2), (num3));
						TraceRt.ViewExit();
						SDKUtil.LogoutGame((((byte)(1))) != 0);
						return;
					}
					IL_01c8:
					action3 = action;
					obj2 = obj;
					num = 7;
					break;
					IL_003e:
					num = 2;
					break;
					IL_0046:
					num = 8;
					break;
				}
			}
		}

		public static int GetClientAppVersion()
		{
			return VersionUtil.toSimpleVersion((string)(VersionManager.AppVersion));
		}

		public static int GetClientResVersion()
		{
			return VersionUtil.toSimpleVersion((string)(((VersionManager)(VersionManager.Instance)).ResVersion));
		}
	}
}
