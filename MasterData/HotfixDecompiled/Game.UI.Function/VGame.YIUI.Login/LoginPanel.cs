namespace VGame.YIUI.Login
{
	[PanelEvent]
	public sealed class LoginPanel : LoginPanelBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<MessageBoxCallbackData> <>9__28_0;

			public static Action<MessageBoxCallbackData> <>9__29_0;

			internal void <OnEventExitGameAction>b__28_0(MessageBoxCallbackData data)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (data.style == (MessageBoxStyle)(1))
						{
							break;
						}
						return;
					case 0:
						Log.LogInfo((string)("[LoginPanel] user confirmed exit game"));
						Application.Quit();
						return;
					}
					num = 0;
				}
			}

			internal void <OnEventUI_ResRepairClickAction>b__29_0(MessageBoxCallbackData data)
			{
				switch (0)
				{
				}
				if (data.style == (MessageBoxStyle)(1))
				{
					LoginPanel.OnResRepairConfirmed();
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass42_0
		{
			public LoginPanel <>4__this;

			public LoginSDKModule loginModule;

			public int fallbackChannelId;

			public Action<string, string, int> onTokenRefreshed;

			public Action<bool> onDone;

			internal void <AutoTestFallbackManualQQLogin>b__0(MSDKLoginRet loginRet)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (<>4__this._autoTestManualLoginHandler != null)
						{
							goto IL_002d;
						}
						break;
					case 1:
						((LoginSDKModule)(loginModule)).UnregisterLoginResultCallback((Action<MSDKLoginRet>)(<>4__this._autoTestManualLoginHandler));
						<>4__this._autoTestManualLoginHandler = null;
						break;
					}
					break;
					IL_002d:
					num = 1;
				}
				try
				{
					if (loginRet != null)
					{
						num = 7;
						goto IL_006a;
					}
					goto IL_016e;
					IL_016e:
					num = 5;
					goto IL_006a;
					IL_006a:
					Action<bool> action2 = default;
					object obj3 = default;
					Action<string, string, int> action4 = default;
					int num5 = default;
					int num6 = default;
					object obj = default;
					int num2 = default;
					while (true)
					{
						object obj2;
						int num3;
						int num4;
						switch (num)
						{
						case 6:
							action2((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
							return;
						case 4:
							obj2 = obj3;
							num3 = ((MSDKBaseRet)(loginRet)).RetCode;
							goto IL_0280;
						case 9:
							obj2 = obj3;
							num3 = -1;
							goto IL_0280;
						case 2:
							num = 11;
							continue;
						case 12:
							num4 = fallbackChannelId;
							goto IL_0240;
						default:
							if (((MSDKBaseRet)(loginRet)).RetCode == 0)
							{
								num = 8;
								continue;
							}
							break;
						case 1:
							return;
						case 13:
							num = ((((MSDKLoginRet)(loginRet)).ChannelId > 0) ? 14 : 12);
							continue;
						case 5:
							if (loginRet == null)
							{
								obj3 = "[AutoTest] QQTokenLogin fallback: manual login failed (retCode={0}).";
								num = 9;
							}
							else
							{
								obj3 = "[AutoTest] QQTokenLogin fallback: manual login failed (retCode={0}).";
								num = 4;
							}
							continue;
						case 10:
							action4(((MSDKLoginRet)(loginRet)).OpenId, ((MSDKLoginRet)(loginRet)).Token, num5);
							goto case 2;
						case 0:
						{
							num5 = num6;
							Log.Info((string)(ZString.Format((string)("[AutoTest] QQTokenLogin fallback: manual login SUCCESS, openId={0}, channelId={1}. Writing back token and rebooting."), (string)(((MSDKLoginRet)(loginRet)).OpenId), (num5))));
							Action<string, string, int> action3 = onTokenRefreshed;
							if (action3 == null)
							{
								action4 = action3;
								num = 2;
							}
							else
							{
								action4 = action3;
								num = 10;
							}
							continue;
						}
						case 8:
							if (!string.IsNullOrEmpty(((MSDKLoginRet)(loginRet)).Token))
							{
								num = 13;
								continue;
							}
							break;
						case 11:
							((LoginPanel)(<>4__this)).AutoTestRebootAfterTokenWriteback();
							return;
						case 14:
							num4 = ((MSDKLoginRet)(loginRet)).ChannelId;
							goto IL_0240;
						case 3:
							{
								Log.Error((string)(ZString.Format((string)(obj), (num2))));
								Action<bool> action = onDone;
								if (action == null)
								{
									action2 = action;
									num = 1;
								}
								else
								{
									action2 = action;
									num = 6;
								}
								continue;
							}
							IL_0280:
							num2 = num3;
							obj = obj2;
							num = 3;
							continue;
							IL_0240:
							num6 = num4;
							num = 0;
							continue;
						}
						break;
					}
					goto IL_016e;
				}
				catch (Exception ex)
				{
					num = 2;
					Action<bool> action5 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
							action5((byte)(0) != 0);
							return;
						}
						Exception ex2 = ex;
						Log.Error((string)(ZString.Concat((string)("[AutoTest] QQTokenLogin fallback handler error: "), (string)(ex2.ToString()))));
						Action<bool> action6 = onDone;
						if (action6 == null)
						{
							action5 = action6;
							num = 0;
						}
						else
						{
							action5 = action6;
							num = 1;
						}
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoTestAutoLoginWithTokenEntry>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public string qqToken;

			public string qqOpenId;

			public LoginPanel <>4__this;

			public Action<bool> onDone;

			public Action<string, string, int> onTokenRefreshed;

			public int qqChannelId;

			public int[] zoneIds;

			private object <>u__1;

			private List<ServerItemInfo>.Enumerator <>7__wrap1;

			private ServerItemInfo <info>5__3;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 1;
						try
						{
							int num2 = ((num != 0) ? 7 : 9);
							MSDKLoginRet mSDKLoginRet2 = default;
							MSDKLoginRet mSDKLoginRet3 = default;
							Action<bool> action2 = default;
							List<ServerItemInfo> list = default;
							MSDKLoginRet mSDKLoginRet7 = default;
							MSDKLoginRet mSDKLoginRet6 = default;
							int num4 = default;
							ETTask<bool> awaiter = default;
							Action<bool> action = default;
							Action<bool> action8 = default;
							ETTask<bool?> awaiter2 = default;
							Action<bool> action6 = default;
							bool? flag = default;
							while (true)
							{
								MSDKLoginRet mSDKLoginRet4;
								MSDKLoginRet mSDKLoginRet5;
								int num3;
								switch (num2)
								{
								case 2:
									if (!string.IsNullOrEmpty(qqToken))
									{
										num2 = 13;
										continue;
									}
									goto IL_03a1;
								case 16:
								{
									Define.directLogin = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									Define.autoTestDirectLogin = (byte)(0) != 0;
									MSDKLoginRet mSDKLoginRet = new MSDKLoginRet();
									((MSDKLoginRet)(mSDKLoginRet)).OpenId = (string)(qqOpenId);
									((MSDKLoginRet)(mSDKLoginRet)).Token = (string)(qqToken);
									if (qqChannelId <= ExprUtility.Multiply((-1691519837), (0)))
									{
										mSDKLoginRet2 = mSDKLoginRet;
										mSDKLoginRet3 = mSDKLoginRet;
										num2 = 1;
									}
									else
									{
										mSDKLoginRet2 = mSDKLoginRet;
										mSDKLoginRet3 = mSDKLoginRet;
										num2 = 3;
									}
									continue;
								}
								case 15:
									goto end_IL_0063;
								case 5:
								{
									Log.Error((string)("[AutoTest] QQTokenLogin: login environment not ready within timeout."));
									Action<bool> action4 = onDone;
									if (action4 == null)
									{
										action2 = action4;
										num2 = 15;
									}
									else
									{
										action2 = action4;
										num2 = 4;
									}
									continue;
								}
								case 12:
									goto end_IL_0063;
								case 4:
									action2((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
									goto end_IL_0063;
								case 11:
									<>7__wrap1 = list.GetEnumerator();
									break;
								case 18:
									Log.Info((string)("[AutoTest] QQTokenLogin: token/openId empty, falling back to manual QQ login."));
									((LoginPanel)(loginPanel)).AutoTestFallbackManualQQLogin((Action<bool>)(onDone), (Action<string, string, int>)(onTokenRefreshed), (qqChannelId));
									goto end_IL_0063;
								case 0:
								{
									MSDKLoginRet accountInfo = mSDKLoginRet7;
									((MSDKLoginRet)(mSDKLoginRet6)).ChannelId = (num4);
									NetworkComponent.AccountInfo = accountInfo;
									NetworkComponent.OpenId = qqOpenId;
									LoginHelper.CurrentChannelType = (ChannelType)2;
									((HttpDnsManager)(ET.Singleton<HttpDnsManager>.Instance)).SetOpenId((string)(qqOpenId));
									awaiter = ((ETTask<bool>)(LoginPanel.AutoTestWaitLoginReady())).GetAwaiter();
									if (!((ETTask<bool>)(awaiter)).IsCompleted)
									{
										num2 = 17;
										continue;
									}
									goto IL_0285;
								}
								case 13:
									if (string.IsNullOrEmpty(qqOpenId))
									{
										goto IL_03a1;
									}
									num2 = 16;
									continue;
								case 3:
									mSDKLoginRet4 = mSDKLoginRet3;
									mSDKLoginRet5 = mSDKLoginRet2;
									num3 = qqChannelId;
									goto IL_0415;
								case 9:
									awaiter = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0285;
								case 10:
								{
									Log.Error((string)("[AutoTest] QQTokenLogin: no Idc server available (Dev servers are excluded for on-device login)."));
									Action<bool> action3 = onDone;
									if (action3 == null)
									{
										action = action3;
										num2 = 12;
									}
									else
									{
										action = action3;
										num2 = 6;
									}
									continue;
								}
								case 1:
									mSDKLoginRet4 = mSDKLoginRet3;
									mSDKLoginRet5 = mSDKLoginRet2;
									num3 = 2;
									goto IL_0415;
								case 14:
									num2 = (((ETTask<bool>)(awaiter)).GetResult() ? 8 : 5);
									continue;
								case 6:
									action((byte)(0) != 0);
									goto end_IL_0063;
								case 17:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								case 8:
									list = LoginPanel.AutoTestOrderServers((zoneIds));
									num2 = ((list.Count == 0) ? 10 : 11);
									continue;
								default:
									{
										if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num2 = 2;
											continue;
										}
										break;
									}
									IL_0285:
									num2 = 14;
									continue;
									IL_0415:
									num4 = num3;
									mSDKLoginRet6 = mSDKLoginRet5;
									mSDKLoginRet7 = mSDKLoginRet4;
									num2 = 0;
									continue;
									IL_03a1:
									num2 = 18;
									continue;
								}
								try
								{
									num2 = 7;
									while (true)
									{
										switch (num2)
										{
										case 1:
											break;
										case 10:
										{
											Action<bool> action7 = onDone;
											if (action7 == null)
											{
												action8 = action7;
												num2 = 9;
											}
											else
											{
												action8 = action7;
												num2 = 8;
											}
											continue;
										}
										case 2:
											awaiter2 = (ETTask<bool?>)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_04e4;
										case 9:
											break;
										case 3:
											action6((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
											break;
										case 8:
											action8((byte)(0) != 0);
											break;
										case 12:
											num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
											<>u__1 = awaiter2;
											<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										case 6:
										{
											Log.Info((string)(ZString.Format((string)("[AutoTest] QQTokenLogin: SUCCESS on ZoneID={0} ({1})"), (<info>5__3.ZoneID), (string)(<info>5__3.ZoneName))));
											Action<bool> action5 = onDone;
											if (action5 == null)
											{
												action6 = action5;
												num2 = 1;
											}
											else
											{
												action6 = action5;
												num2 = 3;
											}
											continue;
										}
										case 13:
											Log.LogWarning((string)(ZString.Format((string)("[AutoTest] QQTokenLogin: failed on ZoneID={0}, try next."), (<info>5__3.ZoneID))));
											<info>5__3 = null;
											goto IL_0508;
										case 0:
											if (<>7__wrap1.MoveNext())
											{
												num2 = 4;
												continue;
											}
											goto IL_07c2;
										case 5:
											flag = ((ETTask<bool?>)(awaiter2)).GetResult();
											num2 = ((!flag.HasValue) ? 10 : 11);
											continue;
										default:
											if (num != (1))
											{
												goto IL_0508;
											}
											num2 = 2;
											continue;
										case 11:
											num2 = (flag.Value ? 6 : 13);
											continue;
										case 4:
											{
												<info>5__3 = <>7__wrap1.Current;
												Log.Info((string)(ZString.Format((string)("[AutoTest] QQTokenLogin: trying ZoneID={0} ({1}) url={2}"), (<info>5__3.ZoneID), (string)(<info>5__3.ZoneName), (string)(<info>5__3.ServerUrl))));
												awaiter2 = ((ETTask<bool?>)(((LoginPanel)(loginPanel)).TryEnterGameAsync((ChannelType)(2), (ServerItemInfo)(<info>5__3)))).GetAwaiter();
												if (!((ETTask<bool?>)(awaiter2)).IsCompleted)
												{
													num2 = 12;
													continue;
												}
												goto IL_04e4;
											}
											IL_04e4:
											num2 = 5;
											continue;
											IL_0508:
											num2 = 0;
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
											((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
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
								IL_07c2:
								switch (0)
								{
								default:
									<>7__wrap1 = default;
									Log.LogWarning((string)("[AutoTest] QQTokenLogin: all servers failed (token likely stale), falling back to manual QQ login."));
									((LoginPanel)(loginPanel)).AutoTestFallbackManualQQLogin((Action<bool>)(onDone), (Action<string, string, int>)(onTokenRefreshed), (qqChannelId));
									break;
								}
								break;
								continue;
								end_IL_0063:
								break;
							}
						}
						catch (Exception ex)
						{
							int num2 = 1;
							Action<bool> action9 = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									break;
								default:
								{
									Exception ex2 = ex;
									Log.Error((string)(ZString.Concat((string)("[AutoTest] QQTokenLogin: unexpected error: "), (string)(ex2.ToString()))));
									Action<bool> action10 = onDone;
									if (action10 == null)
									{
										action9 = action10;
										num2 = 2;
									}
									else
									{
										action9 = action10;
										num2 = 0;
									}
									continue;
								}
								case 0:
									action9((byte)(0) != 0);
									break;
								}
								break;
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception exception = ex3;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoTestRebootDelayed>d__44 : IAsyncStateMachine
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
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 2 : 0);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0100;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0100;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										Log.Info((string)("[AutoTest] QQTokenLogin: rebooting game to run token direct-login on next start."));
										SDKUtil.RebootGame();
										break;
									}
									IL_0100:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Concat((string)("[AutoTest] QQTokenLogin: reboot error: "), (string)(ex2.ToString()))));
								break;
							}
							}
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
		private struct <AutoTestTryLoginServer>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ServerItemInfo info;

			public LoginPanel <>4__this;

			public ChannelType channel;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					bool flag2 = default;
					ETTask<bool?> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							flag2 = info != null;
							if (flag2)
							{
								num2 = 1;
								continue;
							}
							goto IL_0055;
						case 0:
							flag2 = (int?)((ETTask<bool?>)(eTTask)).GetResult() == ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0055;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask<bool?>)(((LoginPanel)(loginPanel)).TryEnterGameAsync((ChannelType)((int)channel), (ServerItemInfo)(info)))).GetAwaiter();
							if (!((ETTask<bool?>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0067;
						case 3:
							eTTask = (ETTask<bool?>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0067;
						case 4:
							{
								flag = flag2;
								break;
							}
							IL_0055:
							num2 = 4;
							continue;
							IL_0067:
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
		private struct <AutoTestWaitLoginReady>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private int <waited>5__2;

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
					int num2;
					if (num != 0)
					{
						num2 = 0;
						goto IL_002d;
					}
					num2 = 4;
					goto IL_016c;
					IL_0258:
					num2 = 5;
					goto IL_016c;
					IL_0058:
					if (YIUIComponent.Instance != null && YIUIComponent.ClientScene != null)
					{
						num2 = 1;
						goto IL_002d;
					}
					goto IL_0270;
					IL_002d:
					List<ServerItemInfo> list = default;
					YIUI_LoginComponent yIUI_LoginComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							goto IL_0064;
						case 2:
							goto IL_00ab;
						}
						break;
						IL_00ab:
						VGame.Core.Pool.PooledObject<List<ServerItemInfo>> pooledObject = VGame.Core.Pool.ListPool<ServerItemInfo>.Get(out list);
						try
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									flag = (byte)(1) != 0;
									goto end_IL_00b8;
								default:
									((YIUI_LoginComponent)(yIUI_LoginComponent)).GetVisibleServerList((List<ServerItemInfo>)(list));
									if (list.Count > 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
							goto IL_0270;
							end_IL_00b8:;
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						goto end_IL_0024;
						IL_0064:
						yIUI_LoginComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
						if (yIUI_LoginComponent != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0270;
					}
					<waited>5__2 = 0;
					goto IL_0258;
					IL_0270:
					num2 = 0;
					goto IL_016c;
					IL_016c:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((300), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_018d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							break;
						case 5:
							goto IL_0240;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 3:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								goto end_IL_0024;
							}
							IL_018d:
							num2 = 2;
							continue;
						}
						break;
						IL_0240:
						if (<waited>5__2 >= 30000)
						{
							num2 = 3;
							continue;
						}
						goto IL_0058;
					}
					((ETTask)(eTTask)).GetResult();
					<waited>5__2 = ExprUtility.Add((<waited>5__2), (300));
					goto IL_0258;
					end_IL_0024:;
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
		private struct <EnterGame>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoginPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 13 : 9);
					Transform transform = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							((ETTask)(((LoginPanel)(loginPanel)).StartNewbieStory((null)))).Coroutine();
							goto end_IL_0037;
						case 3:
							transform = TransformFindHelper.FindDeepChild((GameObject)(((UnityEngine.Component)(((GlobalComponent)(GlobalComponent.Instance)).Global)).gameObject), (string)("Splash"));
							if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
							{
								num2 = 14;
								break;
							}
							goto IL_02b5;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 14:
							UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
							goto IL_02b5;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0420;
						case 4:
						{
							PlayerComponent playerComponent = ((Entity)(YIUIComponent.Instance)).PlayerComp();
							((Entity)(YIUIComponent.Instance)).NewbieGuideComp();
							if (((PlayerComponent)(playerComponent)).IsNewPlayer())
							{
								num2 = (Index.Define.autoRegister ? 10 : 8);
							}
							else
							{
								num2 = 6;
							}
							break;
						}
						case 10:
							if (((CharacterComponent)(((Entity)(YIUIComponent.Instance)).CharacterComp())).GetUnlockedIPCharacterCount() < 3)
							{
								num2 = 5;
								break;
							}
							goto IL_02c1;
						case 2:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = SceneUtil.FirstClientScene();
							TraceRt.ViewEnter((113837853));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (default));
							TraceRt.ViewExit();
							((BasePanel)(loginPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							eTTask = ((ETTask)(LoginHelper.GotoLobbyNewPlayer())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0420;
						}
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014c;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((BasePanel)(loginPanel)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							eTTask = ((ETTask)(LoginHelper.GotoLobbyNormal())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								break;
							}
							goto IL_014c;
						case 5:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = SceneUtil.FirstClientScene();
							TraceRt.ViewEnter((492871442));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							goto IL_02c1;
						}
						default:
							{
								num2 = ((num != (1)) ? 3 : 1);
								break;
							}
							IL_0420:
							num2 = 7;
							break;
							IL_014c:
							num2 = 12;
							break;
							IL_02c1:
							num2 = 2;
							break;
							IL_02b5:
							num2 = 4;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <FetchDefaultServerFromDirAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoginPanel <>4__this;

			private YIUI_LoginComponent <loginComp>5__2;

			private DirZoneInfo <selected>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 2;
						try
						{
							int num2 = num switch
							{
								2 => 9, 
								0 => 17, 
								1 => 25, 
								_ => 28, 
							};
							string item2 = default;
							int item = default;
							ETTask<NetworkResult<DirCSGetInfoResp>> eTTask3 = default;
							int num10 = default;
							int num13 = default;
							NetworkResult<DirCSGetInfoResp> networkResult2 = default;
							DirCSGetInfoResp dirCSGetInfoResp3 = default;
							DirCSGetInfoResp dirCSGetInfoResp = default;
							RetInfo retInfo2 = default;
							DirCSGetInfoResp dirCSGetInfoResp2 = default;
							ETTask<NetworkResult<DirCSGetListResp>> eTTask2 = default;
							object obj6 = default;
							NetworkResult<DirCSGetListResp> networkResult = default;
							DirCSGetListResp dirCSGetListResp2 = default;
							int? num9 = default;
							object obj5 = default;
							RetInfo retInfo3 = default;
							ETTask<(int, string)> eTTask = default;
							object obj4 = default;
							while (true)
							{
								int num8;
								object obj2;
								object obj;
								object obj3;
								int? num7;
								switch (num2)
								{
								case 0:
								{
									string text = ZString.Format((string)("Dir 连接失败：{0}({1})"), (string)(item2), (item));
									int num5 = 0;
									int num6 = 0;
									TraceRt.ViewEnter((256901837));
									UIHelper.ShowTips((string)(text), (TipsMode)(num5), (num6));
									TraceRt.ViewExit();
									break;
								}
								case 25:
									eTTask3 = (ETTask<NetworkResult<DirCSGetInfoResp>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_063b;
								case 16:
								{
									num10 = num13;
									DirCSGetInfoResp dirCSGetInfoResp5 = ((NetworkResult<DirCSGetInfoResp>*)((nint)(&networkResult2)))->Data;
									if (dirCSGetInfoResp5 == null)
									{
										dirCSGetInfoResp3 = dirCSGetInfoResp5;
										num2 = 29;
									}
									else
									{
										dirCSGetInfoResp3 = dirCSGetInfoResp5;
										num2 = 34;
									}
									continue;
								}
								case 20:
									num8 = ((NetworkResult<DirCSGetInfoResp>*)((nint)(&networkResult2)))->ErrorCode;
									goto IL_0918;
								case 44:
								{
									RetInfo retInfo = ((DirCSGetInfoResp)(dirCSGetInfoResp)).RetInfo;
									if (retInfo == null)
									{
										retInfo2 = retInfo;
										num2 = 38;
									}
									else
									{
										retInfo2 = retInfo;
										num2 = 21;
									}
									continue;
								}
								case 8:
									if (((RepeatedField<DirZoneInfo>)(((DirCSGetInfoResp)(dirCSGetInfoResp2)).RegZones)).Count > 0)
									{
										num2 = 1;
										continue;
									}
									goto IL_07d7;
								case 23:
									num = (<>1__state = 1);
									<>u__1 = eTTask3;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
									return;
								default:
									<loginComp>5__2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
									if (<loginComp>5__2 != null)
									{
										num2 = 31;
										continue;
									}
									break;
								case 5:
									num = (<>1__state = 2);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 24:
									if (<selected>5__3 == null)
									{
										num2 = 22;
										continue;
									}
									goto IL_0565;
								case 42:
									if (obj6 != null)
									{
										num2 = 11;
										continue;
									}
									goto IL_088c;
								case 6:
								{
									<selected>5__3 = null;
									bool flag = (uint)((DirCSGetInfoResp)(((NetworkResult<DirCSGetInfoResp>*)((nint)(&networkResult2)))->Data)).ShowZoneList > (uint)(0);
									((LoginPanel)(loginPanel)).SetSelectServerActive(((flag ? ((byte)1) : ((byte)0))) != 0);
									Log.Info((string)(ZString.Format((string)("当前是否显示选服：{0}"), ((flag ? ((byte)1) : ((byte)0))) != 0)));
									dirCSGetInfoResp2 = ((NetworkResult<DirCSGetInfoResp>*)((nint)(&networkResult2)))->Data;
									if (((DirCSGetInfoResp)(dirCSGetInfoResp2)).RegZones != null)
									{
										num2 = 8;
										continue;
									}
									goto IL_07d7;
								}
								case 12:
								{
									DirCSGetListResp dirCSGetListResp = ((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->Data;
									if (dirCSGetListResp == null)
									{
										dirCSGetListResp2 = dirCSGetListResp;
										num2 = 18;
									}
									else
									{
										dirCSGetListResp2 = dirCSGetListResp;
										num2 = 32;
									}
									continue;
								}
								case 43:
									networkResult = ((ETTask<NetworkResult<DirCSGetListResp>>)(eTTask2)).GetResult();
									if (((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
									{
										num2 = 12;
										continue;
									}
									goto IL_088c;
								case 27:
									if (((DirZoneInfo)(((DirCSGetInfoResp)(dirCSGetInfoResp2)).ZoneInfo)).ZoneId != 0)
									{
										num2 = 33;
										continue;
									}
									goto IL_0565;
								case 29:
									obj2 = null;
									goto IL_095e;
								case 1:
									<selected>5__3 = LoginPanel.PickLatestRegZone((IList<DirZoneInfo>)(((DirCSGetInfoResp)(dirCSGetInfoResp2)).RegZones));
									goto IL_07d7;
								case 37:
									eTTask3 = ((ETTask<NetworkResult<DirCSGetInfoResp>>)(DirHelper.GetZoneInfoAsync((Scene)(YIUIComponent.ClientScene)))).GetAwaiter();
									if (!((ETTask<NetworkResult<DirCSGetInfoResp>>)(eTTask3)).IsCompleted)
									{
										num2 = 23;
										continue;
									}
									goto IL_063b;
								case 2:
									networkResult2 = ((ETTask<NetworkResult<DirCSGetInfoResp>>)(eTTask3)).GetResult();
									num2 = (((NetworkResult<DirCSGetInfoResp>*)((nint)(&networkResult2)))->IsCompleteSuccess ? 6 : 10);
									continue;
								case 7:
								{
									int? num14 = num9;
									if (num14.HasValue)
									{
										num8 = num14.GetValueOrDefault();
										goto IL_0918;
									}
									num2 = 20;
									continue;
								}
								case 32:
									obj = ((DirCSGetListResp)(dirCSGetListResp2)).ZoneInfo;
									goto IL_09a4;
								case 33:
									<selected>5__3 = ((DirCSGetInfoResp)(dirCSGetInfoResp2)).ZoneInfo;
									goto IL_0565;
								case 10:
								{
									DirCSGetInfoResp dirCSGetInfoResp4 = ((NetworkResult<DirCSGetInfoResp>*)((nint)(&networkResult2)))->Data;
									if (dirCSGetInfoResp4 == null)
									{
										dirCSGetInfoResp = dirCSGetInfoResp4;
										num2 = 26;
									}
									else
									{
										dirCSGetInfoResp = dirCSGetInfoResp4;
										num2 = 44;
									}
									continue;
								}
								case 36:
								{
									string text2 = (string)obj5;
									string text3 = ZString.Format((string)("拉取大区信息失败：{0}({1})"), (string)(text2), (num10));
									int num11 = 0;
									int num12 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((479429248));
									UIHelper.ShowTips((string)(text3), (TipsMode)(num11), (num12));
									TraceRt.ViewExit();
									break;
								}
								case 14:
									obj3 = "GetZoneInfo 失败";
									goto IL_097a;
								case 34:
								{
									RetInfo retInfo4 = ((DirCSGetInfoResp)(dirCSGetInfoResp3)).RetInfo;
									if (retInfo4 == null)
									{
										retInfo3 = retInfo4;
										num2 = 35;
									}
									else
									{
										retInfo3 = retInfo4;
										num2 = 3;
									}
									continue;
								}
								case 21:
									num7 = ((RetInfo)(retInfo2)).RetCode;
									goto IL_090a;
								case 26:
									num7 = null;
									goto IL_090a;
								case 9:
									eTTask2 = (ETTask<NetworkResult<DirCSGetListResp>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03b6;
								case 39:
									num2 = ((<selected>5__3 == null) ? 41 : 19);
									continue;
								case 38:
									num7 = null;
									goto IL_090a;
								case 3:
									obj2 = ((RetInfo)(retInfo3)).RetMsg;
									goto IL_095e;
								case 17:
									eTTask = (ETTask<(int, string)>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_072d;
								case 11:
									if (((RepeatedField<DirZoneInfo>)(((DirCSGetListResp)(((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->Data)).ZoneInfo)).Count > 0)
									{
										num2 = 45;
										continue;
									}
									goto IL_088c;
								case 22:
									if (((DirCSGetInfoResp)(dirCSGetInfoResp2)).ZoneInfo != null)
									{
										num2 = 27;
										continue;
									}
									goto IL_0565;
								case 15:
									obj3 = obj4;
									if (obj3 == null)
									{
										obj5 = obj3;
										num2 = 14;
										continue;
									}
									goto IL_097a;
								case 4:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 31:
								{
									ChannelType currentChannelType = LoginHelper.CurrentChannelType;
									eTTask = ((ETTask<(int, string)>)(DirHelper.ConnectDirAsync((Scene)(YIUIComponent.ClientScene), (ChannelType)((int)currentChannelType), (string)(loginPanel.DirUrl)))).GetAwaiter();
									if (!((ETTask<(int, string)>)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_072d;
								}
								case 35:
									obj2 = null;
									goto IL_095e;
								case 45:
									<selected>5__3 = ((RepeatedField<DirZoneInfo>)(((DirCSGetListResp)(((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->Data)).ZoneInfo))[(0)];
									goto IL_088c;
								case 41:
								{
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((254417191));
									UIHelper.ShowTips((string)("当前没有可用的大区"), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									break;
								}
								case 30:
									if (<selected>5__3 == null)
									{
										num2 = 13;
										continue;
									}
									goto IL_088c;
								case 13:
									eTTask2 = ((ETTask<NetworkResult<DirCSGetListResp>>)(DirHelper.GetZoneListPageAsync((Scene)(YIUIComponent.ClientScene), (1), (1)))).GetAwaiter();
									if (!((ETTask<NetworkResult<DirCSGetListResp>>)(eTTask2)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_03b6;
								case 18:
									obj = null;
									goto IL_09a4;
								case 40:
								{
									(int, string) tuple = ((ETTask<(int, string)>)(eTTask)).GetResult();
									item = tuple.Item1;
									item2 = tuple.Item2;
									num2 = ((item == 0) ? 37 : 0);
									continue;
								}
								case 19:
									{
										ServerItemInfo serverItemInfo = new ServerItemInfo
										{
											ServerID = ((DirZoneInfo)(<selected>5__3)).ZoneId,
											ZoneID = ((DirZoneInfo)(<selected>5__3)).ZoneId,
											ServerName = ((DirZoneInfo)(<selected>5__3)).ZoneName,
											ZoneName = ((DirZoneInfo)(<selected>5__3)).ZoneName,
											ServerUrl = string.Empty
										};
										((YIUI_LoginComponent)(<loginComp>5__2)).UpdateSelectedServer((ServerItemInfo)(serverItemInfo));
										((LoginPanel)(loginPanel)).UpdateServerInfo((ServerItemInfo)(serverItemInfo));
										<loginComp>5__2 = null;
										<selected>5__3 = null;
										break;
									}
									IL_063b:
									num2 = 2;
									continue;
									IL_07d7:
									num2 = 24;
									continue;
									IL_072d:
									num2 = 40;
									continue;
									IL_03b6:
									num2 = 43;
									continue;
									IL_090a:
									num9 = num7;
									num2 = 7;
									continue;
									IL_088c:
									num2 = 39;
									continue;
									IL_097a:
									obj5 = obj3;
									num2 = 36;
									continue;
									IL_0918:
									num13 = num8;
									num2 = 16;
									continue;
									IL_0565:
									num2 = 30;
									continue;
									IL_09a4:
									obj6 = obj;
									num2 = 42;
									continue;
									IL_095e:
									obj4 = obj2;
									num2 = 15;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex));
								break;
							}
						}
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LoginPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((LoginPanel)(loginPanel)).ResetNewbieEntry();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f6;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00f6:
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
		private struct <OpenServerSelectDefault>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoginPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask<PopupServerSelectView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							List<ServerItemInfo> list = new List<ServerItemInfo>();
							((YIUI_LoginComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>())).GetVisibleServerList((List<ServerItemInfo>)(list));
							if (list.Count > (1))
							{
								num2 = 3;
								continue;
							}
							break;
						}
						case 3:
							eTTask = ((ETTask<PopupServerSelectView>)(((BasePanel)(loginPanel)).OpenViewAsync<PopupServerSelectView>())).GetAwaiter();
							if (!((ETTask<PopupServerSelectView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0054;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask<PopupServerSelectView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 1:
							{
								((ETTask<PopupServerSelectView>)(eTTask)).GetResult();
								break;
							}
							IL_0054:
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
		private struct <OpenServerSelectFromDir>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoginPanel <>4__this;

			private YIUI_LoginComponent <loginComp>5__2;

			private VGame.Core.Pool.PooledObject<List<DirZoneInfo>> <__allZones>5__3;

			private List<DirZoneInfo> <allZones>5__4;

			private VGame.Core.Pool.PooledObject<List<DirZoneInfo>> <__regZones>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				try
				{
					int num2 = 0;
					int num5 = default;
					string text = default;
					ETTask<(int, string)> eTTask = default;
					ChannelType currentChannelType = default;
					List<DirZoneInfo> list = default;
					ETTask<(int, string)> eTTask3 = default;
					int item = default;
					string item2 = default;
					DirZoneInfo dirZoneInfo = default;
					int num10 = default;
					ETTask<PopupServerSelectView> eTTask2 = default;
					List<ServerItemInfo> list2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((106291340));
							UIHelper.ShowTips((string)("正在拉取服务器列表，请稍后..."), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0032;
						}
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							num2 = ((!loginPanel._isFetchingServerList) ? 3 : 1);
							continue;
						case 3:
							loginPanel._isFetchingServerList = (byte)(1) != 0;
							break;
						}
						try
						{
							num2 = ((num != 0) ? 6 : 3);
							while (true)
							{
								switch (num2)
								{
								case 5:
									(num5, text) = ((ETTask<(int, string)>)(eTTask)).GetResult();
									if (num5 != 0)
									{
										num2 = 7;
										continue;
									}
									goto IL_020e;
								case 3:
									eTTask = (ETTask<(int, string)>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02db;
								case 2:
									<loginComp>5__2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
									if (<loginComp>5__2 == null)
									{
										goto end_IL_0107;
									}
									num2 = 8;
									continue;
								case 4:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 7:
								{
									string text2 = ZString.Format((string)("Dir 连接失败：{0}({1})"), (string)(text), (num5));
									int num6 = 0;
									int num7 = 0;
									TraceRt.ViewEnter((208421318));
									UIHelper.ShowTips((string)(text2), (TipsMode)(num6), (num7));
									TraceRt.ViewExit();
									goto end_IL_0107;
								}
								case 1:
									eTTask = ((ETTask<(int, string)>)(DirHelper.ConnectDirAsync((Scene)(YIUIComponent.ClientScene), (ChannelType)((int)currentChannelType), (string)(loginPanel.DirUrl)))).GetAwaiter();
									if (!((ETTask<(int, string)>)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_02db;
								case 0:
									<__allZones>5__3 = VGame.Core.Pool.ListPool<DirZoneInfo>.Get(out <allZones>5__4);
									break;
								default:
									if ((uint)(num - (1)) > (uint)(1))
									{
										num2 = 2;
										continue;
									}
									break;
								case 8:
									{
										currentChannelType = LoginHelper.CurrentChannelType;
										if (!DirHelper.IsDirConnected((Scene)(YIUIComponent.ClientScene)))
										{
											num2 = 1;
											continue;
										}
										goto IL_020e;
									}
									IL_02db:
									num2 = 5;
									continue;
									IL_020e:
									num2 = 0;
									continue;
								}
								try
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if ((uint)(num - (1)) > (uint)(1))
											{
												goto IL_0386;
											}
											break;
										case 1:
											<__regZones>5__5 = VGame.Core.Pool.ListPool<DirZoneInfo>.Get(out list);
											break;
										}
										break;
										IL_0386:
										num2 = 1;
									}
									try
									{
										num2 = 5;
										while (true)
										{
											switch (num2)
											{
											case 7:
											{
												(int, string) tuple2 = ((ETTask<(int, string)>)(eTTask3)).GetResult();
												item = tuple2.Item1;
												item2 = tuple2.Item2;
												num2 = ((item != 0) ? 8 : 10);
												continue;
											}
											case 19:
												dirZoneInfo = <allZones>5__4[num10];
												if (dirZoneInfo != null)
												{
													num2 = 9;
													continue;
												}
												goto IL_0822;
											case 18:
												eTTask2 = ((ETTask<PopupServerSelectView>)(((BasePanel)(loginPanel)).OpenViewAsync<PopupServerSelectView>())).GetAwaiter();
												if (!((ETTask<PopupServerSelectView>)(eTTask2)).IsCompleted)
												{
													num2 = 1;
													continue;
												}
												goto IL_05ff;
											case 8:
											{
												string text3 = ZString.Format((string)("拉取服务器列表失败：{0}({1})"), (string)(item2), (item));
												int num11 = 0;
												int num12 = 0;
												TraceRt.ViewEnter((164977848));
												UIHelper.ShowTips((string)(text3), (TipsMode)(num11), (num12));
												TraceRt.ViewExit();
												goto end_IL_0399;
											}
											default:
												num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 12);
												continue;
											case 12:
												eTTask3 = (ETTask<(int, string)>)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_073e;
											case 6:
												num = (<>1__state = 1);
												<>u__1 = eTTask3;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask3)), ref this);
												return;
											case 14:
												((LoginPanel)(loginPanel)).OnLoginServerChanged((new Evt_UI_LoginServerChanged
												{
													SelectedInfo = list2[0]
												}));
												goto end_IL_0399;
											case 16:
												num2 = ((num10 >= <allZones>5__4.Count) ? 13 : 19);
												continue;
											case 0:
												eTTask3 = ((ETTask<(int, string)>)(DirHelper.GetAllZoneListAsync((Scene)(YIUIComponent.ClientScene), (List<DirZoneInfo>)(<allZones>5__4), (List<DirZoneInfo>)(list)))).GetAwaiter();
												if (!((ETTask<(int, string)>)(eTTask3)).IsCompleted)
												{
													num2 = 6;
													continue;
												}
												goto IL_073e;
											case 9:
												list2.Add(new ServerItemInfo
												{
													ServerID = ((DirZoneInfo)(dirZoneInfo)).ZoneId,
													ZoneID = ((DirZoneInfo)(dirZoneInfo)).ZoneId,
													ServerName = ((DirZoneInfo)(dirZoneInfo)).ZoneName,
													ZoneName = ((DirZoneInfo)(dirZoneInfo)).ZoneName,
													ServerUrl = string.Empty
												});
												goto IL_0822;
											case 4:
												num2 = ((num == 2) ? 17 : 0);
												continue;
											case 11:
												num2 = ((list2.Count != (1)) ? 18 : 14);
												continue;
											case 10:
												list2 = new List<ServerItemInfo>(<allZones>5__4.Count);
												num10 = 0;
												goto IL_0405;
											case 17:
												eTTask2 = (ETTask<PopupServerSelectView>)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_05ff;
											case 3:
												num10 += 1;
												goto IL_0405;
											case 2:
											{
												int num8 = ExprUtility.Multiply((-1691519837), (0));
												int num9 = 0;
												TraceRt.ViewEnter((1640269962 ^ 0x766795CB));
												UIHelper.ShowTips((string)("当前没有可用大区"), (TipsMode)(num8), (num9));
												TraceRt.ViewExit();
												goto end_IL_0399;
											}
											case 13:
												<loginComp>5__2.RemoteServerList = list2;
												num2 = ((list2.Count <= 0) ? 2 : 11);
												continue;
											case 1:
												num = (<>1__state = 2);
												<>u__1 = eTTask2;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
												return;
											case 15:
												{
													((ETTask<PopupServerSelectView>)(eTTask2)).GetResult();
													break;
												}
												IL_073e:
												num2 = 7;
												continue;
												IL_0405:
												num2 = 16;
												continue;
												IL_0822:
												num2 = 3;
												continue;
												IL_05ff:
												num2 = 15;
												continue;
											}
											break;
										}
										goto IL_0901;
										end_IL_0399:;
									}
									finally
									{
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 0:
												((IDisposable)<__regZones>5__5/*cast due to constrained. prefix*/).Dispose();
												break;
											default:
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													num2 = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_08e3;
											}
											break;
										case 1:
											((IDisposable)<__allZones>5__3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_08e3:
										num2 = 1;
									}
								}
								break;
								IL_0901:
								switch (0)
								{
								default:
									<loginComp>5__2 = null;
									<__allZones>5__3 = default;
									<allZones>5__4 = null;
									<__regZones>5__5 = default;
									break;
								}
								break;
								continue;
								end_IL_0107:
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
								default:
									if (num < 0)
									{
										goto IL_0976;
									}
									break;
								case 1:
									loginPanel._isFetchingServerList = (byte)(0) != 0;
									break;
								}
								break;
								IL_0976:
								num2 = 1;
							}
						}
						break;
						continue;
						end_IL_0032:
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
		private struct <StartNewbieStory>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoginPanel <>4__this;

			public int? progress;

			private object <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				try
				{
					int num2 = 2;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (loginPanel._newbieEntryToken != null)
							{
								goto end_IL_0032;
							}
							num2 = 1;
							continue;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							<token>5__2 = new object();
							loginPanel._newbieEntryToken = <token>5__2;
							break;
						}
						try
						{
							num2 = ((num != 0) ? 10 : 0);
							while (true)
							{
								switch (num2)
								{
								case 5:
									num2 = (progress.HasValue ? 2 : 6);
									break;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0282;
								case 4:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_00a7;
								case 2:
									eTTask = ((ETTask)(NewbieHelper.OnPlayStory((2000101), (progress.Value), (System.Action)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 8;
										break;
									}
									goto IL_01dd;
								case 3:
									((Selectable)(((LoginPanelBase)(loginPanel)).u_ComBtnEnterGameUIButton)).interactable = (((byte)(0))) != 0;
									goto IL_028e;
								case 11:
									if ((UnityEngine.Object)(((LoginPanelBase)(loginPanel)).u_ComBtnEnterGameUIButton) != (UnityEngine.Object)(null))
									{
										num2 = 3;
										break;
									}
									goto IL_028e;
								case 7:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_00a7;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01dd;
								case 9:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 8:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 1);
									break;
								case 6:
									{
										eTTask = ((ETTask)(NewbieHelper.NewbieEnterGame((System.Action)(null)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 9;
											break;
										}
										goto IL_0282;
									}
									IL_01dd:
									num2 = 4;
									break;
									IL_0282:
									num2 = 7;
									break;
									IL_028e:
									num2 = 5;
									break;
								}
								continue;
								end_IL_00a7:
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
								case 2:
									if (loginPanel._newbieEntryToken == <token>5__2)
									{
										num2 = 1;
										continue;
									}
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 1:
									((LoginPanel)(loginPanel)).ResetNewbieEntry();
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0032:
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
					<token>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<token>5__2 = null;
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
		private struct <TryEnterGameAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool?> <>t__builder;

			public LoginPanel <>4__this;

			public ServerItemInfo testServer;

			public ChannelType channel;

			private YIUI_LoginComponent <login>5__2;

			private ETCancellationToken <attempt>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoginPanel loginPanel = <>4__this;
				bool? flag;
				try
				{
					int num2 = 4;
					ETTask eTTask = default;
					bool? flag2 = default;
					object obj2 = default;
					ETTask<bool?> eTTask2 = default;
					object obj4 = default;
					Exception ex = default;
					Exception ex2 = default;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out int num5);
					int result = default;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out Exception obj5);
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (loginPanel._newbieEntryToken == null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0107;
						case 1:
							if (((ETCancellationToken)(loginPanel._enteringGame)).IsCancel())
							{
								goto IL_0060;
							}
							goto IL_0107;
						case 5:
							<login>5__2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
							<attempt>5__3 = (loginPanel._enteringGame = new ETCancellationToken());
							break;
						case 3:
							if (!loginPanel._openingScene)
							{
								num2 = 0;
								continue;
							}
							goto IL_0107;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 6:
							if (loginPanel._enteringGame != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0060;
						case 2:
							{
								flag = null;
								goto end_IL_0032;
							}
							IL_0060:
							num2 = 5;
							continue;
							IL_0107:
							num2 = 2;
							continue;
						}
						try
						{
							num2 = ((num != 0) ? 4 : 14);
							while (true)
							{
								object obj;
								switch (num2)
								{
								case 1:
								{
									loginPanel._openingScene = (byte)(1) != 0;
									int num3 = ExprUtility.Multiply((-1691519837), (0));
									int num4 = 0;
									TraceRt.ViewEnter((501246386));
									UIHelper.ShowTips((string)("登录成功"), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(((LoginPanel)(loginPanel)).EnterGame())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 15;
										continue;
									}
									goto IL_0189;
								}
								case 3:
									flag = flag2;
									break;
								case 2:
								{
									string text = (string)obj2;
									eTTask2 = ((ETTask<bool?>)(((YIUI_LoginComponent)(<login>5__2)).LoginSelectedServerAsync((Scene)(YIUIComponent.ClientScene), (ChannelType)((int)channel), (string)(text), (ETCancellationToken)(<attempt>5__3), (System.Action)(new System.Action(loginPanel.OnUnregistered)), (((testServer != null) ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
									if (!((ETTask<bool?>)(eTTask2)).IsCompleted)
									{
										num2 = 10;
										continue;
									}
									goto IL_0329;
								}
								case 5:
									((YIUI_LoginComponent)(<login>5__2)).UpdateSelectedServer((ServerItemInfo)(testServer));
									LoginHelper.CurrentChannelType = channel;
									goto IL_03f6;
								case 17:
									if (testServer != null)
									{
										goto IL_0471;
									}
									num2 = 0;
									continue;
								case 11:
									if (testServer != null)
									{
										num2 = 5;
										continue;
									}
									goto IL_03f6;
								case 15:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									num2 = ((num != (1)) ? 11 : 9);
									continue;
								case 8:
									flag2 = ((ETTask<bool?>)(eTTask2)).GetResult();
									num2 = ((!((ETCancellationToken)(<attempt>5__3)).IsCancel()) ? 12 : 7);
									continue;
								case 14:
									eTTask2 = (ETTask<bool?>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0329;
								case 10:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 6:
									obj = string.Empty;
									goto IL_050a;
								case 13:
								{
									YIUI_LoginComponent yIUI_LoginComponent = <login>5__2;
									yIUI_LoginComponent.SelectedServerChanged = (System.Action)Delegate.Combine(yIUI_LoginComponent.SelectedServerChanged, new System.Action(<attempt>5__3.Cancel));
									if (YIUI_LoginComponentSystem.ShouldUseDir())
									{
										num2 = 17;
										continue;
									}
									goto IL_0471;
								}
								case 9:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0189;
								case 12:
									num2 = (((int?)flag2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
									continue;
								case 7:
									flag = null;
									break;
								case 0:
									obj = loginPanel.DirUrl;
									if (obj == null)
									{
										obj2 = obj;
										num2 = 6;
										continue;
									}
									goto IL_050a;
								case 16:
									{
										((ETTask)(eTTask)).GetResult();
										flag = (byte)(1) != 0;
										break;
									}
									IL_0471:
									obj = null;
									goto IL_050a;
									IL_050a:
									obj2 = obj;
									num2 = 2;
									continue;
									IL_03f6:
									num2 = 13;
									continue;
									IL_0189:
									num2 = 16;
									continue;
									IL_0329:
									num2 = 8;
									continue;
								}
								break;
							}
						}
						catch (object obj3) when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							obj4 = obj3;
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 0:
									ex = ex2;
									num5 = ((((testServer == null) ? 1u : 0u) > (uint)(0)) ? 1 : 0);
									goto IL_05b5;
								case 1:
									num5 = 0;
									goto IL_05b5;
								case 3:
									{
										return (byte)result != 0;
									}
									IL_05b5:
									result = num5;
									num2 = 3;
									continue;
								}
								obj5 = obj4 as Exception;
								if (obj5 == null)
								{
									ex2 = obj5;
									num2 = 1;
								}
								else
								{
									ex2 = obj5;
									num2 = 0;
								}
							}
						}).Invoke())
						{
							object obj6 = obj3;
							switch (0)
							{
							default:
								Log.Error((Exception)(ex));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 1:
									loginPanel._enteringGame = null;
									loginPanel._openingScene = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									break;
								case 0:
								{
									YIUI_LoginComponent yIUI_LoginComponent2 = <login>5__2;
									yIUI_LoginComponent2.SelectedServerChanged = (System.Action)Delegate.Remove(yIUI_LoginComponent2.SelectedServerChanged, new System.Action(<attempt>5__3.Cancel));
									if (loginPanel._enteringGame == <attempt>5__3)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								default:
									if (num < 0)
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
						end_IL_0032:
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
					<login>5__2 = null;
					<attempt>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<login>5__2 = null;
				<attempt>5__3 = null;
				((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((flag));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private float _lastLoginTimeStamp;

		private float _limitTime = 1908845755;

		private bool _isLoggingIn;

		private ETCancellationToken _enteringGame;

		private bool _openingScene;

		private object _newbieEntryToken;

		private bool _isQrcodeViewActive;

		private bool _isFetchingServerList;

		private int LoginError_UserCancle = ExprUtility.Add((-985988531), (985288525));

		private string DirUrl = "tcp://9.135.145.244:8062";

		private const int AUTOTEST_LOGIN_READY_TIMEOUT_MS = 30000;

		private const int AUTOTEST_LOGIN_POLL_INTERVAL_MS = 300;

		private Action<MSDKLoginRet> _autoTestManualLoginHandler;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add("VGameUI/Login/Prefabs/Items/ServerListItem.prefab");
		}

		protected override void Initialize()
		{
			int num = 2;
			LoginSDKModule loginSDKModule = default;
			ET.EventSystem eventSystem2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((LoginPanel)(this)).InitDirUrl();
					loginSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>();
					if (loginSDKModule != null)
					{
						num = 5;
						break;
					}
					goto IL_014c;
				case 4:
				{
					ET.EventSystem eventSystem = eventSystem2;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((ExprUtility.Add((1153882618), (-718718441))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					return;
				}
				case 0:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					if (eventSystem3 == null)
					{
						eventSystem2 = eventSystem3;
						num = 1;
					}
					else
					{
						eventSystem2 = eventSystem3;
						num = 4;
					}
					break;
				}
				case 3:
					Define.directLogin = Index.Define.directLogin;
					Define.editorOpenId = Index.Define.editorOpenId;
					((TMP_Text)(((LoginPanelBase)(this)).u_ComTxtGameVerTextMeshProUGUI)).text = (string)(((VersionManager)(VersionManager.Instance)).GetVersionTxt());
					((LoginPanel)(this)).InitLoginDefaultUI();
					((LoginPanel)(this))._AutoLogin();
					if (YIUIComponent.ClientScene != null)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					return;
				case 5:
					{
						((LoginSDKModule)(loginSDKModule)).RegisterLoginResultCallback((Action<MSDKLoginRet>)(new Action<MSDKLoginRet>(OnLoginResultCallback)));
						((LoginSDKModule)(loginSDKModule)).RegisterLogOutResultCallback((Action<int>)(new Action<int>(OnLogOutResultCallback)));
						goto IL_014c;
					}
					IL_014c:
					num = 3;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_LoginServerChanged>)(new Action<Evt_UI_LoginServerChanged>(OnLoginServerChanged)), (((byte)(0))) != 0);
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "OpinionEntryPanel"
					};
					TraceRt.ViewEnter((314852892));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					((Animator)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator)).Play((string)("LoginPanel_Show"));
					break;
				default:
					if ((UnityEngine.Object)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				}
				if (YIUIComponent.ClientScene != null)
				{
					num = 1;
					continue;
				}
				break;
			}
		}

		protected override void OnDisable()
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UI_LoginServerChanged>)(new Action<Evt_UI_LoginServerChanged>(OnLoginServerChanged)));
					return;
				default:
					if ((UnityEngine.Object)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0025;
				case 2:
					{
						((Animator)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator)).Play((string)("LoginPanel_Hide"));
						goto IL_0025;
					}
					IL_0025:
					if (YIUIComponent.ClientScene != null)
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		protected override void OnClose()
		{
			int num = 3;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
					{
						PanelName = "OpinionEntryPanel"
					};
					TraceRt.ViewEnter((277538826));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					if (YIUIComponent.ClientScene != null)
					{
						num = 2;
						break;
					}
					return;
				default:
				{
					ETCancellationToken enteringGame = _enteringGame;
					if (enteringGame == null)
					{
						eTCancellationToken = enteringGame;
						num = 1;
					}
					else
					{
						eTCancellationToken = enteringGame;
						num = 0;
					}
					break;
				}
				case 0:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			LoginSDKModule loginSDKModule = default;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 3;
					continue;
				case 0:
					((LoginSDKModule)(loginSDKModule)).UnregisterLoginResultCallback((Action<MSDKLoginRet>)(new Action<MSDKLoginRet>(OnLoginResultCallback)));
					((LoginSDKModule)(loginSDKModule)).UnregisterLogOutResultCallback((Action<int>)(new Action<int>(OnLogOutResultCallback)));
					return;
				case 4:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 2;
				case 3:
					loginSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>();
					if (loginSDKModule != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				ETCancellationToken enteringGame = _enteringGame;
				if (enteringGame == null)
				{
					eTCancellationToken = enteringGame;
					num = 2;
				}
				else
				{
					eTCancellationToken = enteringGame;
					num = 4;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventUi_WeChatClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((75566730));
					UIHelper.ShowTips((string)("点击太快了，请稍后尝试！"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = ((ET.Game.realtimeSinceStartup - _lastLoginTimeStamp < _limitTime) ? 2 : 1);
					break;
				case 1:
					_lastLoginTimeStamp = ET.Game.realtimeSinceStartup;
					((LoginPanel)(this)).Login((ChannelType)(1));
					return;
				}
			}
		}

		protected override void OnEventUi_QQClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((ET.Game.realtimeSinceStartup - _lastLoginTimeStamp < _limitTime) ? 2 : 1);
					break;
				case 2:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((260878896));
					UIHelper.ShowTips((string)("点击太快了，请稍后尝试！"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					_lastLoginTimeStamp = ET.Game.realtimeSinceStartup;
					((LoginPanel)(this)).Login((ChannelType)(2));
					return;
				}
			}
		}

		protected override void OnEventUi_ServerClickAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (YIUI_LoginComponentSystem.ShouldUseDir() ? 2 : 0);
					break;
				case 2:
					((ETTask)(((LoginPanel)(this)).OpenServerSelectFromDir())).Coroutine();
					return;
				case 0:
					((ETTask)(((LoginPanel)(this)).OpenServerSelectDefault())).Coroutine();
					return;
				}
			}
		}

		protected override void OnEventAgePromptAction()
		{
			CSystemOpenConf cSystemOpenConf = default;
			string text2 = default;
			string text = default;
						goto __obf_state_551_default;
			__obf_state_551_3:
				if (((CSystemOpenConf)(cSystemOpenConf)).IsClose == (1))
				{
					return;
				}
				goto __obf_state_551_2;
			__obf_state_551_default:
				cSystemOpenConf = ((TbSystemOpenConf)(((Tables)(CfgManager.tables)).TbSystemOpenConf)).GetOrDefault((ESystemType)(17));
				if (cSystemOpenConf == null)
				{
					return;
				}
				goto __obf_state_551_3;
			__obf_state_551_0:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AgePromptPanel, string, string>((string)(text2), (string)(text), (EWindowOpenOption)(0)))).Coroutine();
				return;
			__obf_state_551_2:
				text = Lang.GetText((1000001), (((byte)(0))) != 0);
				text2 = Lang.GetText((1000002), (((byte)(0))) != 0);
				if (text != null && text2 != null)
				{
					goto __obf_state_551_0;
				}
				return;


		}

		protected override void OnEventUI_NoticeClickAction()
		{
			Log.LogInfo((string)("On Notice btn click"));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AnnouncementLoginPanel>((EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventUI_QrcodeLoginClickAction()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					_isQrcodeViewActive = (_isQrcodeViewActive ? 1 : 0) == 0;
					if ((UnityEngine.Object)(((LoginPanelBase)(this)).u_ComQRCodeViewRectTransform) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_008f;
				case 1:
					((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComQRCodeViewRectTransform)).gameObject)).SetActive(((_isQrcodeViewActive ? ((byte)1) : ((byte)0))) != 0);
					goto IL_008f;
				case 0:
					num = ((!_isQrcodeViewActive) ? 3 : 2);
					break;
				case 2:
					((Animator)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator)).Play((string)("QRCodeView_Show"));
					return;
				case 3:
					{
						((Animator)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator)).Play((string)("QRCodeView_Hide"));
						return;
					}
					IL_008f:
					num = 0;
					break;
				}
			}
		}

		protected override void OnEventUi_QQQrcodeClickAction()
		{
			((LoginSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>())).QRCodeLogin((ChannelType)(2));
		}

		protected override void OnEventUi_WechatQrcodeClickAction()
		{
			((LoginSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>())).QRCodeLogin((ChannelType)(1));
		}

		protected override void OnEventU_EnterGameClickAction()
		{
			((ETTask<bool?>)(((LoginPanel)(this)).TryEnterGameAsync((ChannelType)((int)LoginHelper.CurrentChannelType), (ServerItemInfo)(null)))).Coroutine();
		}

		protected override void OnEventLogOutAction()
		{
			SDKUtil.LogoutGame((((byte)(1))) != 0);
		}

		protected override void OnEventExitGameAction()
		{
			int num = 0;
			Action<MessageBoxCallbackData> action2 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj5;
				object obj6;
				Action<MessageBoxCallbackData> action3;
				switch (num)
				{
				default:
					obj5 = "退出游戏";
					obj6 = "确定要退出游戏吗？";
					action3 = <>c.<>9__28_0;
					if (action3 == null)
					{
						action2 = action3;
						obj4 = obj6;
						obj2 = obj5;
						num = 1;
						break;
					}
					goto IL_005d;
				case 1:
					obj5 = obj2;
					obj6 = obj4;
					action3 = (<>c.<>9__28_0 = (MessageBoxCallbackData data) =>
					{
						int num7 = 1;
						while (true)
						{
							switch (num7)
							{
							default:
								if (data.style != (MessageBoxStyle)(1))
								{
									return;
								}
								break;
							case 0:
								Log.LogInfo((string)("[LoginPanel] user confirmed exit game"));
								Application.Quit();
								return;
							}
							num7 = 0;
						}
					});
					goto IL_005d;
				case 2:
					{
						object obj = obj2;
						object obj3 = obj4;
						Action<MessageBoxCallbackData> action = action2;
						int num2 = 3;
						int num3 = 1;
						int num4 = 1;
						int num5 = 0;
						int num6 = 1;
						TraceRt.ViewEnter((261362443));
						UIHelper.ShowMessageBoxWithSubtitle((string)(obj), (string)(obj3), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("提示"), (string)("退出"), (string)("取消"), (((byte)num4)) != 0, (BtnColor)(num5), (BtnColor)(num6));
						TraceRt.ViewExit();
						return;
					}
					IL_005d:
					action2 = action3;
					obj4 = obj6;
					obj2 = obj5;
					num = 2;
					break;
				}
			}
		}

		protected override void OnEventUI_ResRepairClickAction()
		{
			int num = 0;
			Action<MessageBoxCallbackData> action2 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj5;
				object obj6;
				Action<MessageBoxCallbackData> action3;
				switch (num)
				{
				default:
					obj5 = Lang.GetText((300837), (((byte)(0))) != 0);
					obj6 = Lang.GetText((300835), (((byte)(0))) != 0);
					action3 = <>c.<>9__29_0;
					if (action3 == null)
					{
						action2 = action3;
						obj4 = obj6;
						obj2 = obj5;
						num = 2;
						break;
					}
					goto IL_008a;
				case 2:
					obj5 = obj2;
					obj6 = obj4;
					action3 = (<>c.<>9__29_0 = (MessageBoxCallbackData data) =>
					{
						switch (0)
						{
						default:
							if (data.style == (MessageBoxStyle)(1))
							{
								LoginPanel.OnResRepairConfirmed();
							}
							break;
						}
					});
					goto IL_008a;
				case 1:
					{
						object obj = obj2;
						object obj3 = obj4;
						Action<MessageBoxCallbackData> action = action2;
						int num2 = 3;
						int num3 = 1;
						string text = Lang.GetText((300836), (((byte)(0))) != 0);
						string text2 = Lang.GetText((300034), (((byte)(0))) != 0);
						int num4 = 1;
						int num5 = ExprUtility.Multiply((-1691519837), (0));
						int num6 = 1;
						TraceRt.ViewEnter((158202901));
						UIHelper.ShowMessageBoxWithSubtitle((string)(obj), (string)(obj3), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("提示"), (string)(text), (string)(text2), (((byte)num4)) != 0, (BtnColor)(num5), (BtnColor)(num6));
						TraceRt.ViewExit();
						return;
					}
					IL_008a:
					action2 = action3;
					obj4 = obj6;
					obj2 = obj5;
					num = 1;
					break;
				}
			}
		}

		private static void OnResRepairConfirmed()
		{
			ResLoadRepairFlag.SetResLoadFailed();
			Application.Quit();
		}

		[AsyncStateMachine(typeof(<OpenServerSelectFromDir>d__31))]
		private unsafe ETTask OpenServerSelectFromDir()
		{
			<OpenServerSelectFromDir>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenServerSelectDefault>d__32))]
		private unsafe ETTask OpenServerSelectDefault()
		{
			<OpenServerSelectDefault>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Login(ChannelType channelType)
		{
			int num = 2;
			LoginSDKModule loginSDKModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_isLoggingIn ? 1 : 3);
					break;
				case 1:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((964065058), (-673188361))));
					UIHelper.ShowTips((string)("正在登录，请稍后..."), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					((LoginSDKModule)(loginSDKModule))._ManualLogin((ChannelType)((int)channelType));
					return;
				case 3:
					_isLoggingIn = (byte)(1) != 0;
					LoginHelper.CurrentChannelType = channelType;
					loginSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>();
					num = ((loginSDKModule != null) ? 0 : 4);
					break;
				case 4:
					((LoginPanel)(this)).ShowBeginGameView();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<TryEnterGameAsync>d__34))]
		private unsafe ETTask<bool?> TryEnterGameAsync(ChannelType channel, ServerItemInfo testServer = null)
		{
			<TryEnterGameAsync>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool?>.Create();
			obj.<>4__this = this;
			obj.channel = channel;
			obj.testServer = testServer;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool?>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool?>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AutoTestTryLoginServer>d__37))]
		public unsafe ETTask<bool> AutoTestTryLoginServer(ServerItemInfo info, ChannelType channel)
		{
			<AutoTestTryLoginServer>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.info = info;
			obj.channel = channel;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AutoTestWaitLoginReady>d__38))]
		private unsafe static ETTask<bool> AutoTestWaitLoginReady()
		{
			<AutoTestWaitLoginReady>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static List<ServerItemInfo> AutoTestOrderServers(int[] zoneIds)
		{
			int num = 0;
			List<ServerItemInfo> list3 = default;
			YIUI_LoginComponent yIUI_LoginComponent = default;
			List<ServerItemInfo> list = default;
			List<ServerItemInfo> list2 = default;
			ServerItemInfo current = default;
			int[] array = default;
			int num2 = default;
			ServerItemInfo current2 = default;
			ServerItemInfo current3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list3 = new List<ServerItemInfo>();
					yIUI_LoginComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
					if (yIUI_LoginComponent == null)
					{
						return list3;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<ServerItemInfo>> pooledObject = VGame.Core.Pool.ListPool<ServerItemInfo>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							((YIUI_LoginComponent)(yIUI_LoginComponent)).GetVisibleServerList((List<ServerItemInfo>)(list));
							VGame.Core.Pool.PooledObject<List<ServerItemInfo>> pooledObject2 = VGame.Core.Pool.ListPool<ServerItemInfo>.Get(out list2);
							try
							{
								int num3;
								List<ServerItemInfo>.Enumerator enumerator;
								switch (0)
								{
								default:
									{
										enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0117:
												num = 2;
												while (true)
												{
													switch (num)
													{
													default:
														current = enumerator.Current;
														if (current.ZoneType == (EServerEnvType)(1))
														{
															num = 1;
															continue;
														}
														break;
													case 2:
														if (enumerator.MoveNext())
														{
															num = 0;
															continue;
														}
														goto end_IL_00b9;
													case 1:
														list2.Add(current);
														break;
													}
													goto IL_0117;
													continue;
													end_IL_00b9:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										if (zoneIds != null)
										{
											num = 1;
											goto IL_0156;
										}
										goto IL_0277;
									}
									IL_0156:
									switch (num)
									{
									case 0:
										goto IL_019f;
									}
									array = zoneIds;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_029b;
									IL_019f:
									num3 = array[num2];
									enumerator = list2.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01d1:
											num = 1;
											while (true)
											{
												switch (num)
												{
												default:
													current2 = enumerator.Current;
													if (current2.ZoneID == num3)
													{
														num = 3;
														continue;
													}
													break;
												case 3:
													if (!list3.Contains(current2))
													{
														num = 2;
														continue;
													}
													break;
												case 1:
													if (!enumerator.MoveNext())
													{
														goto end_IL_01b8;
													}
													num = 0;
													continue;
												case 2:
													list3.Add(current2);
													goto end_IL_01b8;
												}
												goto IL_01d1;
												continue;
												end_IL_01b8:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 0;
									goto IL_0262;
									IL_0277:
									num = 1;
									goto IL_0262;
									IL_0262:
									switch (num)
									{
									case 2:
										goto IL_02a4;
									case 1:
										enumerator = list2.GetEnumerator();
										try
										{
											while (true)
											{
												IL_02ed:
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 0:
														list3.Add(current3);
														break;
													case 2:
														if (!enumerator.MoveNext())
														{
															goto end_IL_02c3;
														}
														num = 1;
														continue;
													default:
														current3 = enumerator.Current;
														if (!list3.Contains(current3))
														{
															num = 0;
															continue;
														}
														break;
													}
													goto IL_02ed;
													continue;
													end_IL_02c3:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										return 0 switch
										{
											_ => list3, 
										};
									}
									num2 += 1;
									goto IL_029b;
									IL_02a4:
									if (num2 < array.Length)
									{
										num = 0;
										goto IL_0156;
									}
									goto IL_0277;
									IL_029b:
									num = 2;
									goto IL_0262;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<AutoTestAutoLoginWithTokenEntry>d__40))]
		public void AutoTestAutoLoginWithTokenEntry(int[] zoneIds, string qqOpenId, string qqToken, int qqChannelId, Action<bool> onDone, Action<string, string, int> onTokenRefreshed)
		{
			<AutoTestAutoLoginWithTokenEntry>d__40 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.zoneIds = zoneIds;
			stateMachine.qqOpenId = qqOpenId;
			stateMachine.qqToken = qqToken;
			stateMachine.qqChannelId = qqChannelId;
			stateMachine.onDone = onDone;
			stateMachine.onTokenRefreshed = onTokenRefreshed;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void AutoTestFallbackManualQQLogin(Action<bool> onDone, Action<string, string, int> onTokenRefreshed, int fallbackChannelId)
		{
			int num = 3;
			Action<bool> action2 = default;
			<>c__DisplayClass42_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action2((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					return;
				default:
					obj = new <>c__DisplayClass42_0();
					obj.<>4__this = this;
					obj.fallbackChannelId = fallbackChannelId;
					obj.onTokenRefreshed = onTokenRefreshed;
					obj.onDone = onDone;
					obj.loginModule = ((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>();
					num = ((obj.loginModule == null) ? 2 : 4);
					break;
				case 2:
				{
					Log.Error((string)("[AutoTest] QQTokenLogin fallback: LoginSDKModule unavailable."));
					Action<bool> action = obj.onDone;
					if (action == null)
					{
						action2 = action;
						num = 0;
					}
					else
					{
						action2 = action;
						num = 1;
					}
					break;
				}
				case 0:
					return;
				case 4:
					_autoTestManualLoginHandler = obj.<AutoTestFallbackManualQQLogin>b__0;
					((LoginSDKModule)(obj.loginModule)).RegisterLoginResultCallback((Action<MSDKLoginRet>)(_autoTestManualLoginHandler));
					Log.Info((string)("[AutoTest] QQTokenLogin fallback: launching manual QQ login..."));
					((LoginPanel)(this)).Login((ChannelType)(2));
					return;
				}
			}
		}

		private void AutoTestRebootAfterTokenWriteback()
		{
			((ETTask)(((LoginPanel)(this)).AutoTestRebootDelayed())).Coroutine();
		}

		[AsyncStateMachine(typeof(<AutoTestRebootDelayed>d__44))]
		private unsafe ETTask AutoTestRebootDelayed()
		{
			<AutoTestRebootDelayed>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void OnUnregistered()
		{
			int num = 7;
			Transform transform = default;
			Scene clientScene = default;
			YIUI_LoginComponent yIUI_LoginComponent = default;
			object obj = default;
			while (true)
			{
				string text3;
				switch (num)
				{
				case 5:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					goto IL_0034;
				default:
					clientScene = YIUIComponent.ClientScene;
					num = (Index.Define.autoRegister ? 8 : 2);
					break;
				case 6:
					text3 = ((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId;
					goto IL_01bf;
				case 8:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = clientScene;
					TraceRt.ViewEnter((441284342));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (default));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					num = ((Index.Define.newbieJumpTo == -1) ? 3 : 4);
					break;
				case 4:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = clientScene;
					Evt_JumpToNewbieStage evt_JumpToNewbieStage = new Evt_JumpToNewbieStage
					{
						stage = Index.Define.newbieJumpTo
					};
					TraceRt.ViewEnter((359487216));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_JumpToNewbieStage));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					yIUI_LoginComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
					if (!Define.directLogin)
					{
						num = 6;
						break;
					}
					text3 = Define.editorOpenId;
					goto IL_01bf;
				case 3:
					transform = TransformFindHelper.FindDeepChild((GameObject)(((UnityEngine.Component)(((GlobalComponent)(GlobalComponent.Instance)).Global)).gameObject), (string)("Splash"));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0034;
				case 0:
					{
						string text = (string)obj;
						string text2 = ZString.Concat((string)("[Newbie]"), (string)(text), (((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref yIUI_LoginComponent.ServerIDCache)))->Value), (string)("_PrefaceProgress"));
						((ETTask)(((LoginPanel)(this)).StartNewbieStory((PlayerPrefs.GetInt((string)(text2)))))).Coroutine();
						((ConnectorComponent)(((Entity)(clientScene)).GetComponent<ConnectorComponent>())).CloseConnection();
						return;
					}
					IL_01bf:
					obj = text3;
					num = 0;
					break;
					IL_0034:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<StartNewbieStory>d__46))]
		private unsafe ETTask StartNewbieStory(int? progress = null)
		{
			<StartNewbieStory>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.progress = progress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResetNewbieEntry()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Selectable)(((LoginPanelBase)(this)).u_ComBtnEnterGameUIButton)).interactable = (((byte)(1))) != 0;
					return;
				}
				_newbieEntryToken = null;
				if ((UnityEngine.Object)(((LoginPanelBase)(this)).u_ComBtnEnterGameUIButton) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<EnterGame>d__48))]
		private unsafe ETTask EnterGame()
		{
			<EnterGame>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitDefaultServer()
		{
			int num = 2;
			YIUI_LoginComponent yIUI_LoginComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((LoginPanel)(this)).SetSelectServerActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((LoginPanel)(this)).UpdateServerInfo((ServerItemInfo)(null));
					((ETTask)(((LoginPanel)(this)).FetchDefaultServerFromDirAsync())).Coroutine();
					return;
				case 3:
					num = (YIUI_LoginComponentSystem.ShouldUseDir() ? 0 : 1);
					continue;
				case 1:
				{
					ServerItemInfo serverItemInfo = ((YIUI_LoginComponent)(yIUI_LoginComponent)).GetDefaultServer();
					((YIUI_LoginComponent)(yIUI_LoginComponent)).UpdateSelectedServer((ServerItemInfo)(serverItemInfo));
					((LoginPanel)(this)).UpdateServerInfo((ServerItemInfo)(serverItemInfo));
					return;
				}
				}
				yIUI_LoginComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
				if (yIUI_LoginComponent != null)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<FetchDefaultServerFromDirAsync>d__50))]
		private unsafe ETTask FetchDefaultServerFromDirAsync()
		{
			<FetchDefaultServerFromDirAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static DirZoneInfo PickLatestRegZone(IList<DirZoneInfo> regZones)
		{
			DirZoneInfo dirZoneInfo2 = default;
			uint num3 = default;
			DirZoneInfo dirZoneInfo = default;
			int num2 = default;
						goto __obf_state_552_default;
			__obf_state_552_5:
				if (((DirZoneInfo)(dirZoneInfo2)).LastLoginTime > num3)
				{
					goto IL_0028;
				}
				goto IL_005a;
			__obf_state_552_0:
				dirZoneInfo = dirZoneInfo2;
				num3 = ((DirZoneInfo)(dirZoneInfo2)).LastLoginTime;
				goto IL_005a;
			__obf_state_552_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00b5;
			__obf_state_552_default:
				dirZoneInfo = null;
				num3 = (uint)(0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b5;
			__obf_state_552_2:
				dirZoneInfo2 = regZones[num2];
				if (dirZoneInfo2 != null)
				{
					if (dirZoneInfo != null)
					{
						goto __obf_state_552_5;
					}
					goto IL_0028;
				}
				goto IL_005a;
			__obf_state_552_3:
				{
					if (num2 < regZones.Count)
					{
						goto __obf_state_552_2;
					}
					return dirZoneInfo;
				}
			IL_0028:
				goto __obf_state_552_0;
			IL_005a:
				goto __obf_state_552_1;
			IL_00b5:
				goto __obf_state_552_3;


		}

		private void OnLoginServerChanged(Evt_UI_LoginServerChanged evt)
		{
			int num = 0;
			YIUI_LoginComponent yIUI_LoginComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					yIUI_LoginComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
					if (yIUI_LoginComponent == null)
					{
						return;
					}
					break;
				case 1:
					((YIUI_LoginComponent)(yIUI_LoginComponent)).UpdateSelectedServer((ServerItemInfo)(evt.SelectedInfo));
					((LoginPanel)(this)).UpdateServerInfo((ServerItemInfo)(evt.SelectedInfo));
					return;
				}
				num = 1;
			}
		}

		private void UpdateServerInfo(ServerItemInfo info)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((LoginPanelBase)(this)).u_ComText_ServerNameTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}-{1}"), (string)(info.ServerName), (string)(info.ZoneName)));
					return;
				case 2:
					((TMP_Text)(((LoginPanelBase)(this)).u_ComText_ServerNameTextMeshProUGUI)).text = (string)("无可用服务器");
					return;
				}
				if ((UnityEngine.Object)(((LoginPanelBase)(this)).u_ComText_ServerNameTextMeshProUGUI) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = ((info == null) ? 2 : 0);
			}
		}

		private void OnLoginResultCallback(MSDKLoginRet loginRet)
		{
			int num = 10;
			Scene scene2 = default;
			LocalStorageComponent localStorageComponent = default;
			object obj3 = default;
			CErrorInfo cErrorInfo = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				string text2;
				switch (num)
				{
				case 17:
					obj4 = null;
					goto IL_0556;
				case 5:
					num = ((((MSDKBaseRet)(loginRet)).RetCode != 2) ? 11 : 2);
					break;
				case 1:
					LoginHelper.CurrentChannelType = (ChannelType)(0);
					MSDKBeaconUtil.ReportPlatformLogin((((byte)(0))) != 0, (string)(((MSDKLoginRet)(loginRet)).Channel.ToString()), (((MSDKBaseRet)(loginRet)).RetCode), (string)(((MSDKBaseRet)(loginRet)).RetMsg));
					num = (LoginSDKModule.UseWeGameLogin ? 8 : 7);
					break;
				case 12:
					obj4 = ((Entity)(scene2)).LocalStorageComp();
					goto IL_0556;
				case 8:
					((LoginPanel)(this)).ShowWeGameLoginFailed((MSDKLoginRet)(loginRet));
					return;
				default:
					_isLoggingIn = (byte)(0) != 0;
					num = ((((MSDKBaseRet)(loginRet)).RetCode == 0) ? 3 : 1);
					break;
				case 21:
					LoginHelper.CurrentChannelType = (ChannelType)2;
					goto IL_0069;
				case 19:
					((LoginPanel)(this)).ShowLoginReadyView();
					return;
				case 0:
					LoginHelper.CurrentChannelType = (ChannelType)(1);
					goto IL_0069;
				case 14:
					localStorageComponent = (LocalStorageComponent)obj3;
					if (localStorageComponent != null)
					{
						num = 20;
						break;
					}
					goto IL_00f3;
				case 11:
				{
					string text4 = ZString.Format((string)("error code:{0}, error message:{1}"), (((MSDKBaseRet)(loginRet)).RetCode), (string)(((MSDKBaseRet)(loginRet)).RetMsg));
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					int num7 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((-1603384045), (-479786477))));
					UIHelper.ShowTips((string)(text4), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					cErrorInfo = ((TbErrorInfo)(((Tables)(CfgManager.tables)).TbErrorInfo)).GetOrDefault((LoginError_UserCancle));
					if (cErrorInfo != null)
					{
						num = 16;
						break;
					}
					text2 = string.Empty;
					goto IL_0563;
				case 20:
					((LocalStorageComponent)(localStorageComponent)).SetStringGlobalPref((string)("OpenId"), (string)(((MSDKLoginRet)(loginRet)).OpenId), (string)("OpenId"));
					((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)("ServerID"), (0), (string)("ServerID"));
					((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)("ZoneID"), (0), (string)("ZoneID"));
					((LocalStorageComponent)(localStorageComponent)).SetLongGlobalPref((string)("GID"), (0), (string)("GID"));
					goto IL_00f3;
				case 4:
				{
					string text3 = ((VersionManager)(VersionManager.Instance)).ResVersion;
					CrashSightAgent.AddSceneData((string)("K#ResVersion"), (string)(text3));
					return;
				}
				case 16:
					text2 = ((CErrorInfo)(cErrorInfo)).Text;
					goto IL_0563;
				case 18:
					LoginHelper.CurrentChannelType = (ChannelType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0069;
				case 15:
				{
					MSDKBeaconUtil.ReportPlatformLogin((((byte)(1))) != 0, (string)(LoginHelper.CurrentChannelType.ToString()), (((MSDKBaseRet)(loginRet)).RetCode), (string)(null));
					NetworkComponent.OpenId = ((MSDKLoginRet)(loginRet)).OpenId;
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 17;
					}
					else
					{
						scene2 = scene;
						num = 12;
					}
					break;
				}
				case 9:
				{
					string text = ZString.Format((string)("{0},欢迎进入游戏"), (string)(((MSDKLoginRet)(loginRet)).UserName));
					int num4 = ExprUtility.Add((1943620627), (-1943618627));
					int num5 = 0;
					TraceRt.ViewEnter((58133306));
					UIHelper.ShowCommonTipsWithIcon((string)(text), (string)("Common/iconPhone"), (num4), (string)(""), (CommonTipsPanelType)(num5));
					TraceRt.ViewExit();
					((LoginPanel)(this)).ShowBeginGameView();
					CrashSightAgent.SetUserId((string)(((MSDKLoginRet)(loginRet)).OpenId));
					if (VersionManager.Instance != null)
					{
						num = 4;
						break;
					}
					return;
				}
				case 7:
					num = ((((MSDKBaseRet)(loginRet)).MethodNameId != 111) ? 5 : 19);
					break;
				case 13:
					num = ((!(((MSDKLoginRet)(loginRet)).Channel == "QQ")) ? 18 : 21);
					break;
				case 6:
				{
					object obj = obj2;
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((84537909));
					UIHelper.ShowTips((string)(obj), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					{
						num = ((!(((MSDKLoginRet)(loginRet)).Channel == "WeChat")) ? 13 : 0);
						break;
					}
					IL_00f3:
					num = 9;
					break;
					IL_0069:
					num = 15;
					break;
					IL_0556:
					obj3 = obj4;
					num = 14;
					break;
					IL_0563:
					obj2 = text2;
					num = 6;
					break;
				}
			}
		}

		private void OnLogOutResultCallback(int retCode)
		{
			int num = 1;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((LoginPanel)(this)).ResetNewbieEntry();
					LoginHelper.CurrentChannelType = (ChannelType)(0);
					num = (LoginSDKModule.UseWeGameLogin ? 5 : 3);
					break;
				case 3:
					((LoginPanel)(this)).ShowLoginReadyView();
					return;
				case 4:
				{
					Log.LogInfo((string)("[LoginPanel] Logout successful from callback"));
					ETCancellationToken enteringGame = _enteringGame;
					if (enteringGame == null)
					{
						eTCancellationToken = enteringGame;
						num = 0;
					}
					else
					{
						eTCancellationToken = enteringGame;
						num = 6;
					}
					break;
				}
				case 0:
					num = 2;
					break;
				default:
					Log.LogInfo((string)(ZString.Format((string)("[LoginPanel] Login result callback received, retCode: {0}"), (retCode))));
					num = ((retCode != 0) ? 7 : 4);
					break;
				case 6:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 0;
				case 5:
					((LoginPanel)(this)).InitLoginDefaultUI();
					((LoginPanel)(this))._AutoLogin();
					return;
				case 7:
				{
					Log.LogWarning((string)(ZString.Format((string)("[LoginPanel] LogOut failed from callback, retCode: {0}"), (retCode))));
					string text = ZString.Format((string)("Switch account failed, error code:{0}"), (retCode));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((110748879));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private void InitLoginDefaultUI()
		{
			Log.LogInfo((string)("[LoginPanel] InitLoginDefaultUI"));
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComContainer_ServerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBottomRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComQRCodeViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtnQrcodeLoginButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtnLogOutButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtn_ExitGameBtnTransform)).gameObject)).SetActive(((SDKUtil.IsPCPlatform ? ((byte)1) : ((byte)0))) != 0);
		}

		private void InitDirUrl()
		{
			int num = 8;
			List<CDirUrlInfo> list = default;
			GameEnvironment vGameEnv = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					DirUrl = ((CDirUrlInfo)(list[0])).PreUrl;
					goto IL_0181;
				case 6:
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_014a;
				case 5:
					num = ((vGameEnv != (GameEnvironment)3) ? 2 : 7);
					break;
				default:
					list = ((TbDirUrlInfo)(((Tables)(CfgManager.tables)).TbDirUrlInfo)).DataList;
					if (list != null)
					{
						num = 6;
						break;
					}
					goto IL_014a;
				case 0:
					Log.Info((string)(ZString.Format((string)("[LoginPanel] [InitDirUrl],环境{0}使用DirUrl{1}"), (GameEnvironment)((int)GameOptions.VGameEnv), (string)(DirUrl))));
					return;
				case 4:
					vGameEnv = GameOptions.VGameEnv;
					num = ((vGameEnv != (GameEnvironment)2) ? 5 : 3);
					break;
				case 3:
					DirUrl = ((CDirUrlInfo)(list[ExprUtility.Multiply((-1691519837), (0))])).AuditUrl;
					goto IL_0181;
				case 2:
					DirUrl = ((CDirUrlInfo)(list[ExprUtility.Multiply((-1691519837), (0))])).Url;
					goto IL_0181;
				case 1:
					{
						Log.Error((string)(ZString.Format((string)("[LoginPanel] [InitDirUrl],DirUrl配置表没有有效值!使用默认DirUrl{0}"), (string)(DirUrl))));
						return;
					}
					IL_0181:
					num = 0;
					break;
					IL_014a:
					num = 1;
					break;
				}
			}
		}

		private void SetSelectServerActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtn_ServerListRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ShowBeginGameView()
		{
			Log.LogInfo((string)("[LoginPanel] ShowBeginGameView"));
			((LoginPanel)(this)).InitDefaultServer();
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComContainer_ServerRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtnQrcodeLoginButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBottomRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComQRCodeViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtnLogOutButton)).gameObject)).SetActive(((((LoginSDKModule.UseWeGameLogin ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((Animator)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator)).Play((string)("Panel_Container_Server_Show"));
		}

		private void ShowLoginReadyView()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					Log.LogInfo((string)("[LoginPanel] ShowLoginReadyView"));
					_isLoggingIn = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((!LoginSDKModule.UseWeGameLogin) ? 0 : 1);
					break;
				case 1:
					((LoginPanel)(this)).InitLoginDefaultUI();
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComContainer_ServerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBottomRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComQRCodeViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtnLogOutButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((LoginPanelBase)(this)).u_ComBtnQrcodeLoginButton)).gameObject)).SetActive((((byte)(1))) != 0);
					((Animator)(((LoginPanelBase)(this)).u_ComLoginPanelAnimator)).Play((string)("BottomBtnGroup_Show"));
					return;
				}
			}
		}

		private void _AutoLogin()
		{
			_isLoggingIn = LoginSDKModule.UseWeGameLogin;
			((LoginSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>()))._AutoLogin();
		}

		private void ShowWeGameLoginFailed(MSDKLoginRet loginRet)
		{
			int num = 1;
			object obj2 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				int num7;
				string text2;
				switch (num)
				{
				default:
					((LoginPanel)(this)).InitLoginDefaultUI();
					obj3 = "WeGame 登录失败，错误码：{0}\n{1}";
					num7 = ((MSDKBaseRet)(loginRet)).RetCode;
					text2 = ((MSDKBaseRet)(loginRet)).RetMsg;
					if (text2 == null)
					{
						obj2 = text2;
						num2 = num7;
						obj = obj3;
						num = 2;
						break;
					}
					goto IL_0063;
				case 2:
					obj3 = obj;
					num7 = num2;
					text2 = string.Empty;
					goto IL_0063;
				case 0:
					{
						string text = ZString.Format((string)(obj), (num2), (string)(obj2));
						Action<MessageBoxCallbackData> action = (MessageBoxCallbackData data) =>
						{
							int num8;
							if (data != null)
							{
								num8 = 1;
								goto IL_0008;
							}
							goto IL_004b;
							IL_004b:
							num8 = 2;
							goto IL_0008;
							IL_0008:
							while (true)
							{
								switch (num8)
								{
								case 0:
									Application.Quit();
									return;
								case 2:
									((LoginPanel)(this))._AutoLogin();
									return;
								}
								if (data.style != (MessageBoxStyle)2)
								{
									break;
								}
								num8 = 0;
							}
							goto IL_004b;
						};
						int num3 = 3;
						int num4 = 1;
						int num5 = 1;
						int num6 = 1;
						TraceRt.ViewEnter((503290506));
						UIHelper.ShowMessageBox((string)(text), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num3), (MessageBoxType)(num4), (string)("重试"), (string)("退出游戏"), (((byte)num5)) != 0, (BtnColor)(num6), (System.Action)(null));
						TraceRt.ViewExit();
						return;
					}
					IL_0063:
					obj2 = text2;
					num2 = num7;
					obj = obj3;
					num = 0;
					break;
				}
			}
		}
	}
}
