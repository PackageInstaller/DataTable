namespace VGame.YIUI.Login
{
	public static class AutoTestLoginBridge
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitPanelAndStartWithToken>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<bool> onDone;

			public int[] zoneIds;

			public string qqOpenId;

			public string qqToken;

			public int qqChannelId;

			public Action<string, string, int> onTokenRefreshed;

			private int <waited>5__2;

			private LoginPanel <panel>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 8 : 2);
							ref <WaitPanelAndStartWithToken>d__3 reference = default;
							PanelMgr panelMgr2 = default;
							ETTask eTTask = default;
							ref <WaitPanelAndStartWithToken>d__3 reference3 = default;
							object obj2 = default;
							Action<bool> action = default;
							while (true)
							{
								ref <WaitPanelAndStartWithToken>d__3 reference2;
								object obj;
								switch (num2)
								{
								case 12:
									reference2 = ref reference;
									obj = ((PanelMgr)(panelMgr2)).GetPanel<LoginPanel>();
									goto IL_02cd;
								case 1:
									break;
								case 4:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 6:
									if (<waited>5__2 >= 30000)
									{
										goto IL_0225;
									}
									num2 = 0;
									continue;
								default:
									<waited>5__2 = ExprUtility.Multiply((-1691519837), (0));
									<panel>5__3 = null;
									goto IL_00b3;
								case 11:
									eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((300), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_018d;
								case 3:
									reference3.<panel>5__3 = (LoginPanel)obj2;
									if (<panel>5__3 == null)
									{
										num2 = 11;
										continue;
									}
									goto IL_0225;
								case 10:
								{
									Log.Error((string)("[AutoTest] AutoTestLoginBridge: LoginPanel instance not found within timeout."));
									Action<bool> action2 = onDone;
									if (action2 == null)
									{
										action = action2;
										num2 = 1;
									}
									else
									{
										action = action2;
										num2 = 7;
									}
									continue;
								}
								case 13:
									reference2 = ref reference;
									obj = null;
									goto IL_02cd;
								case 7:
									action((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
									break;
								case 0:
								{
									PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
									if (panelMgr == null)
									{
										panelMgr2 = panelMgr;
										reference = ref this;
										num2 = 13;
									}
									else
									{
										panelMgr2 = panelMgr;
										reference = ref this;
										num2 = 12;
									}
									continue;
								}
								case 5:
									((ETTask)(eTTask)).GetResult();
									<waited>5__2 += 300;
									goto IL_00b3;
								case 9:
									num2 = ((<panel>5__3 == null) ? 10 : 14);
									continue;
								case 8:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_018d;
								case 14:
									{
										((LoginPanel)(<panel>5__3)).AutoTestAutoLoginWithTokenEntry((zoneIds), (string)(qqOpenId), (string)(qqToken), (qqChannelId), (Action<bool>)(onDone), (Action<string, string, int>)(onTokenRefreshed));
										<panel>5__3 = null;
										break;
									}
									IL_018d:
									num2 = 5;
									continue;
									IL_00b3:
									num2 = 6;
									continue;
									IL_0225:
									num2 = 9;
									continue;
									IL_02cd:
									obj2 = obj;
									reference3 = ref reference2;
									num2 = 3;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							int num2 = 1;
							object obj3 = default;
							Exception ex3 = default;
							object obj7 = default;
							object obj6 = default;
							Action<bool> action3 = default;
							while (true)
							{
								object obj4;
								object obj5;
								switch (num2)
								{
								case 5:
									break;
								case 2:
									obj4 = obj3;
									obj5 = ex3.ToString();
									goto IL_03ef;
								case 4:
								{
									Log.Error((string)((string)obj7 + (string)obj6));
									Action<bool> action4 = onDone;
									if (action4 == null)
									{
										action3 = action4;
										num2 = 5;
									}
									else
									{
										action3 = action4;
										num2 = 3;
									}
									continue;
								}
								case 0:
									obj4 = obj3;
									obj5 = null;
									goto IL_03ef;
								case 3:
									action3((byte)(0) != 0);
									break;
								default:
									{
										Exception ex2 = ex;
										if (ex2 == null)
										{
											ex3 = ex2;
											obj3 = "[AutoTest] AutoTestLoginBridge.StartAutoLoginWithToken error: ";
											num2 = 0;
										}
										else
										{
											ex3 = ex2;
											obj3 = "[AutoTest] AutoTestLoginBridge.StartAutoLoginWithToken error: ";
											num2 = 2;
										}
										continue;
									}
									IL_03ef:
									obj6 = obj5;
									obj7 = obj4;
									num2 = 4;
									continue;
								}
								break;
							}
						}
						break;
					}
				}
				catch (Exception ex4)
				{
					switch (0)
					{
					}
					Exception ex5 = ex4;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex5));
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

		private const int PANEL_WAIT_TIMEOUT_MS = 30000;

		private const int PANEL_WAIT_INTERVAL_MS = 300;

		public static void StartAutoLoginWithToken(int[] zoneIds, string qqOpenId, string qqToken, int qqChannelId, Action<bool> onDone, Action<string, string, int> onTokenRefreshed)
		{
			((ETTask)(AutoTestLoginBridge.WaitPanelAndStartWithToken((zoneIds), (string)(qqOpenId), (string)(qqToken), (qqChannelId), (Action<bool>)(onDone), (Action<string, string, int>)(onTokenRefreshed)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<WaitPanelAndStartWithToken>d__3))]
		private unsafe static ETTask WaitPanelAndStartWithToken(int[] zoneIds, string qqOpenId, string qqToken, int qqChannelId, Action<bool> onDone, Action<string, string, int> onTokenRefreshed)
		{
			<WaitPanelAndStartWithToken>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.zoneIds = zoneIds;
			obj.qqOpenId = qqOpenId;
			obj.qqToken = qqToken;
			obj.qqChannelId = qqChannelId;
			obj.onDone = onDone;
			obj.onTokenRefreshed = onTokenRefreshed;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
