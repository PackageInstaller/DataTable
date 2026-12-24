namespace VGame.YIUI.Login
{
	[FriendOf(typeof(YIUI_LoginComponent))]
	public static class YIUI_LoginComponentSystem
	{
		[Event(SceneType.Client)]
		public class QuitGameEvent : AEvent<Evt_RequestQuitGame>
		{
			protected override void Run(Scene scene, Evt_RequestQuitGame args)
			{
				int num;
				if (scene != null)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0075;
				IL_0075:
				num = 3;
				goto IL_0008;
				IL_0008:
				DataAnalysisComponent dataAnalysisComponent2 = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						((DataAnalysisComponent)(dataAnalysisComponent2)).ClearOssLogQueue();
						break;
					case 0:
						SDKUtil.LogoutGame((((byte)(1))) != 0);
						goto IL_0087;
					default:
					{
						DataAnalysisComponent dataAnalysisComponent = ((Entity)(scene)).DataAnalysisComp();
						if (dataAnalysisComponent == null)
						{
							dataAnalysisComponent2 = dataAnalysisComponent;
							num = 4;
						}
						else
						{
							dataAnalysisComponent2 = dataAnalysisComponent;
							num = 5;
						}
						continue;
					}
					case 4:
						break;
					case 3:
						if (args.isLogOut)
						{
							num = 0;
							continue;
						}
						goto IL_0087;
					case 1:
						{
							Application.Quit();
							return;
						}
						IL_0087:
						num = 1;
						continue;
					}
					break;
				}
				goto IL_0075;
			}
		}

		[Event(SceneType.Client)]
		public class ConnectServerEvent : AAsyncEvent<Evt_ConnectServer>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ConnectServer args;

				private YIUI_LoginComponent <loginComp>5__2;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 7 : 13);
						Action<bool> action3 = default;
						Action<bool> action = default;
						ETTask<(int, string)> eTTask = default;
						Action<bool> action4 = default;
						int item = default;
						string item2 = default;
						Action<bool> action2 = default;
						string serverUrl = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								break;
							case 15:
								break;
							case 17:
								action3((byte)(0) != 0);
								break;
							case 12:
								num2 = ((((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <loginComp>5__2.ZoneIDCache)))->Value != 0) ? 0 : 9);
								continue;
							case 6:
								action((byte)(1) != 0);
								break;
							case 7:
								eTTask = (ETTask<(int, string)>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_026c;
							case 3:
								action4((byte)(0) != 0);
								break;
							case 8:
							{
								(int, string) tuple = ((ETTask<(int, string)>)(eTTask)).GetResult();
								item = tuple.Item1;
								item2 = tuple.Item2;
								num2 = ((item != 0) ? 14 : 12);
								continue;
							}
							case 10:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 14:
							{
								LoginHelper.OnConnectError((item), (string)(item2));
								Action<bool> resultCallback2 = args.resultCallback;
								if (resultCallback2 == null)
								{
									action2 = resultCallback2;
									num2 = 2;
								}
								else
								{
									action2 = resultCallback2;
									num2 = 1;
								}
								continue;
							}
							case 2:
								break;
							case 9:
							{
								int num5 = ExprUtility.Multiply((-1691519837), (0));
								int num6 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((9307189));
								UIHelper.ShowTips((string)("服务器 Zone ID 为空"), (TipsMode)(num5), (num6));
								TraceRt.ViewExit();
								Action<bool> resultCallback4 = args.resultCallback;
								if (resultCallback4 == null)
								{
									action4 = resultCallback4;
									num2 = 5;
								}
								else
								{
									action4 = resultCallback4;
									num2 = 3;
								}
								continue;
							}
							default:
								<loginComp>5__2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_LoginComponent>();
								serverUrl = <loginComp>5__2.ServerUrl;
								num2 = ((!string.IsNullOrEmpty(serverUrl)) ? 4 : 11);
								continue;
							case 16:
								break;
							case 1:
								action2((byte)(0) != 0);
								break;
							case 11:
							{
								int num3 = ExprUtility.Multiply((-1691519837), (0));
								int num4 = 0;
								TraceRt.ViewEnter((ExprUtility.Multiply((604478437), (1808641418))));
								UIHelper.ShowTips((string)("服务器 Url 为空"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								Action<bool> resultCallback3 = args.resultCallback;
								if (resultCallback3 == null)
								{
									action3 = resultCallback3;
									num2 = 15;
								}
								else
								{
									action3 = resultCallback3;
									num2 = 17;
								}
								continue;
							}
							case 4:
								eTTask = ((ETTask<(int, string)>)(LoginHelper.ZoneConnect((Scene)(YIUIComponent.ClientScene), (ChannelType)((int)LoginHelper.CurrentChannelType), (string)(serverUrl), (ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask<(int, string)>)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_026c;
							case 0:
								{
									Action<bool> resultCallback = args.resultCallback;
									if (resultCallback == null)
									{
										action = resultCallback;
										num2 = 16;
									}
									else
									{
										action = resultCallback;
										num2 = 6;
									}
									continue;
								}
								IL_026c:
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
						<loginComp>5__2 = null;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					<loginComp>5__2 = null;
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

			[AsyncStateMachine(typeof(<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_ConnectServer args)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.args = args;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <>c__DisplayClass5_0
		{
			public ETCancellationToken cancellation;

			public ZoneSession session;

			public long sessionId;

			public long version;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoginSelectedServerAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool?> <>t__builder;

			public ETCancellationToken cancellation;

			public YIUI_LoginComponent self;

			public string dirUrl;

			public Scene scene;

			public ChannelType channel;

			private <>c__DisplayClass5_0 <>8__1;

			public bool tryNextServer;

			public System.Action onUnregistered;

			private int <zoneId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool? flag;
				try
				{
					int num2 = num switch
					{
						0 => 19, 
						1 => 7, 
						2 => 26, 
						_ => 13, 
					};
					ETTask<(int, string)> eTTask2 = default;
					int item = default;
					string item2 = default;
					ETTask<bool> eTTask = default;
					string text = default;
					ETTask<string> eTTask3 = default;
					while (true)
					{
						switch (num2)
						{
						case 18:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 8:
						{
							(int, string) tuple = ((ETTask<(int, string)>)(eTTask2)).GetResult();
							item = tuple.Item1;
							item2 = tuple.Item2;
							if (IsCurrent(ref <>8__1))
							{
								num2 = ((item == 0) ? 16 : 6);
							}
							else
							{
								num2 = 31;
							}
							continue;
						}
						case 27:
							num2 = ((!IsCurrent(ref <>8__1)) ? 28 : 20);
							continue;
						case 7:
							eTTask2 = (ETTask<(int, string)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05fe;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 28:
							flag = null;
							break;
						case 3:
							text = ((ETTask<string>)(eTTask3)).GetResult();
							if (text != null)
							{
								num2 = 23;
								continue;
							}
							goto IL_0437;
						case 20:
							if (tryNextServer)
							{
								num2 = 0;
								continue;
							}
							goto IL_0246;
						case 22:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 17;
								continue;
							}
							goto IL_0460;
						default:
							<>8__1.cancellation = cancellation;
							<zoneId>5__2 = ((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ZoneIDCache)))->Value;
							if (dirUrl != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_06af;
						case 29:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 21:
							self.ServerUrl = text;
							goto IL_06af;
						case 30:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((311722773));
							UIHelper.ShowTips((string)("服务器 Url 为空"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							if (tryNextServer)
							{
								num2 = 5;
								continue;
							}
							goto IL_01a0;
						}
						case 15:
							LoginHelper.OnConnectError((item), (string)(item2));
							goto IL_0460;
						case 25:
						{
							<>8__1.session = ((Entity)(scene)).GetComponent<ZoneSession>();
							<>8__1.sessionId = ((Entity)(<>8__1.session)).InstanceId;
							ETTask<(int, string)> eTTask4 = LoginHelper.ZoneConnect((Scene)(scene), (ChannelType)((int)channel), (string)(self.ServerUrl), (ETCancellationToken)(<>8__1.cancellation));
							<>8__1.version = ((ZoneSession)(<>8__1.session)).ConnectionVersion;
							eTTask2 = ((ETTask<(int, string)>)(eTTask4)).GetAwaiter();
							if (!((ETTask<(int, string)>)(eTTask2)).IsCompleted)
							{
								num2 = 29;
								continue;
							}
							goto IL_05fe;
						}
						case 23:
							if (((ETCancellationToken)(<>8__1.cancellation)).IsCancel())
							{
								goto IL_0437;
							}
							num2 = 21;
							continue;
						case 17:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 10:
							Log.LogWarning((string)(ZString.Format((string)("[AutoTest] AutoLogin: ZoneConnect failed code={0} msg={1}"), (item), (string)(item2))));
							goto IL_0460;
						case 11:
							flag = (byte)(0) != 0;
							break;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 19:
							eTTask3 = (ETTask<string>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_040c;
						case 24:
							eTTask3 = ((ETTask<string>)(YIUI_LoginComponentSystem.ResolveZoneUrlAsync((Scene)(scene), (ChannelType)((int)channel), (string)(dirUrl), (<zoneId>5__2), (ETCancellationToken)(<>8__1.cancellation)))).GetAwaiter();
							if (!((ETTask<string>)(eTTask3)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_040c;
						case 2:
							eTTask = ((ETTask<bool>)(LoginHelper.LoginRoleAsync((Scene)(scene), (<zoneId>5__2), (ETCancellationToken)(<>8__1.cancellation), (System.Action)(onUnregistered)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01df;
						case 5:
							YIUI_LoginComponentSystem.CloseTestConnection((Scene)(scene));
							goto IL_01a0;
						case 6:
							num2 = (tryNextServer ? 10 : 15);
							continue;
						case 14:
							DirHelper.DisconnectDir((Scene)(scene));
							goto IL_01eb;
						case 31:
							flag = null;
							break;
						case 9:
							num2 = (string.IsNullOrEmpty(self.ServerUrl) ? 30 : 25);
							continue;
						case 26:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01df;
						case 16:
							if (dirUrl != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_01eb;
						case 0:
							YIUI_LoginComponentSystem.CloseTestConnection((Scene)(scene));
							goto IL_0246;
						case 1:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_0460:
							num2 = 27;
							continue;
							IL_01eb:
							num2 = 2;
							continue;
							IL_0246:
							num2 = 1;
							continue;
							IL_01df:
							num2 = 22;
							continue;
							IL_0437:
							num2 = 18;
							continue;
							IL_040c:
							num2 = 3;
							continue;
							IL_01a0:
							num2 = 11;
							continue;
							IL_05fe:
							num2 = 8;
							continue;
							IL_06af:
							num2 = 9;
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
					<>8__1 = default;
					((ETAsyncTaskMethodBuilder<bool?>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ResolveZoneUrlAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			public int zoneId;

			public Scene scene;

			public ChannelType channel;

			public string dirUrl;

			public ETCancellationToken cancellation;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				string text;
				try
				{
					int num2 = ((num != 0) ? 27 : 1);
					DirPhysicalZoneAddr dirPhysicalZoneAddr = default;
					RetInfo retInfo = default;
					ETTask<NetworkResult<DirCSEnterZoneResp>> eTTask = default;
					NetworkResult<DirCSEnterZoneResp> networkResult = default;
					ETTask<(int, string)> eTTask2 = default;
					int num11 = default;
					string text2 = default;
					int num10 = default;
					object obj6 = default;
					object obj3 = default;
					int num4 = default;
					int num12 = default;
					int num6 = default;
					DirCSEnterZoneResp dirCSEnterZoneResp = default;
					object obj = default;
					while (true)
					{
						int num3;
						object obj2;
						int num7;
						object obj5;
						int num5;
						object obj4;
						switch (num2)
						{
						case 22:
							if (!string.IsNullOrEmpty(((DirPhysicalZoneAddr)(dirPhysicalZoneAddr)).Ip))
							{
								num2 = 18;
								continue;
							}
							goto IL_02a9;
						case 4:
							num3 = ((RetInfo)(retInfo)).RetCode;
							goto IL_05e1;
						case 13:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 29:
							num3 = ((NetworkResult<DirCSEnterZoneResp>*)((nint)(&networkResult)))->ErrorCode;
							goto IL_05e1;
						case 26:
							eTTask = (ETTask<NetworkResult<DirCSEnterZoneResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05a4;
						case 11:
							if (!DirHelper.IsDirConnected((Scene)(scene)))
							{
								num2 = 7;
								continue;
							}
							goto IL_0227;
						case 3:
						{
							int num13 = 0;
							int num14 = 0;
							TraceRt.ViewEnter((0x463AD033 ^ 1126221507));
							UIHelper.ShowTips((string)("请选择服务器"), (TipsMode)(num13), (num14));
							TraceRt.ViewExit();
							text = null;
							break;
						}
						case 8:
							text = null;
							break;
						case 15:
							num2 = (((NetworkResult<DirCSEnterZoneResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 12 : 2);
							continue;
						case 28:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 23:
							LoginHelper.OnConnectError((num11), (string)(ZString.Concat((string)("Dir 连接失败："), (string)(text2))));
							text = null;
							break;
						case 17:
							obj2 = null;
							goto IL_05d3;
						case 21:
							(num11, text2) = ((ETTask<(int, string)>)(eTTask2)).GetResult();
							if (((ETCancellationToken)(cancellation)).IsCancel())
							{
								num2 = 25;
								continue;
							}
							if (num11 != 0)
							{
								num2 = 23;
								continue;
							}
							goto IL_0227;
						case 19:
							num7 = num10;
							obj5 = obj6;
							if (obj5 == null)
							{
								obj3 = obj5;
								num4 = num7;
								num2 = 14;
								continue;
							}
							goto IL_062b;
						case 31:
						{
							int num15 = num12;
							if (retInfo == null)
							{
								num6 = num15;
								num2 = 9;
							}
							else
							{
								num6 = num15;
								num2 = 24;
							}
							continue;
						}
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 16 : 26);
							continue;
						case 16:
							num2 = ((zoneId != 0) ? 11 : 3);
							continue;
						case 20:
							networkResult = ((ETTask<NetworkResult<DirCSEnterZoneResp>>)(eTTask)).GetResult();
							num2 = (((ETCancellationToken)(cancellation)).IsCancel() ? 8 : 15);
							continue;
						case 18:
							if (((DirPhysicalZoneAddr)(dirPhysicalZoneAddr)).Port <= 0)
							{
								goto IL_02a9;
							}
							num2 = 6;
							continue;
						case 0:
							eTTask = ((ETTask<NetworkResult<DirCSEnterZoneResp>>)(DirHelper.EnterZoneAsync((Scene)(scene), (zoneId)))).GetAwaiter();
							if (!((ETTask<NetworkResult<DirCSEnterZoneResp>>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_05a4;
						case 2:
						{
							DirCSEnterZoneResp dirCSEnterZoneResp2 = ((NetworkResult<DirCSEnterZoneResp>*)((nint)(&networkResult)))->Data;
							if (dirCSEnterZoneResp2 == null)
							{
								dirCSEnterZoneResp = dirCSEnterZoneResp2;
								num2 = 17;
							}
							else
							{
								dirCSEnterZoneResp = dirCSEnterZoneResp2;
								num2 = 10;
							}
							continue;
						}
						case 1:
							eTTask2 = (ETTask<(int, string)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021b;
						case 9:
							num5 = num6;
							obj4 = null;
							goto IL_060b;
						case 5:
						{
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							int num9 = 0;
							TraceRt.ViewEnter((293864987));
							UIHelper.ShowTips((string)("Dir 返回的物理大区地址非法"), (TipsMode)(num8), (num9));
							TraceRt.ViewExit();
							text = null;
							break;
						}
						case 14:
							num7 = num4;
							obj5 = "EnterZone 失败";
							goto IL_062b;
						case 24:
							num5 = num6;
							obj4 = ((RetInfo)(retInfo)).RetMsg;
							goto IL_060b;
						case 12:
							dirPhysicalZoneAddr = ((DirCSEnterZoneResp)(((NetworkResult<DirCSEnterZoneResp>*)((nint)(&networkResult)))->Data)).ZoneInfo;
							if (dirPhysicalZoneAddr != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_02a9;
						case 32:
							LoginHelper.OnConnectError((num4), (string)(obj3));
							text = null;
							break;
						case 10:
							obj2 = ((DirCSEnterZoneResp)(dirCSEnterZoneResp)).RetInfo;
							goto IL_05d3;
						case 7:
							eTTask2 = ((ETTask<(int, string)>)(DirHelper.ConnectDirAsync((Scene)(scene), (ChannelType)((int)channel), (string)(dirUrl)))).GetAwaiter();
							if (!((ETTask<(int, string)>)(eTTask2)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_021b;
						case 30:
							retInfo = (RetInfo)obj;
							num2 = ((retInfo == null) ? 29 : 4);
							continue;
						case 25:
							text = null;
							break;
						case 6:
							{
								text = ZString.Format((string)("tcp://{0}:{1}"), (string)(((DirPhysicalZoneAddr)(dirPhysicalZoneAddr)).Ip), (((DirPhysicalZoneAddr)(dirPhysicalZoneAddr)).Port));
								break;
							}
							IL_060b:
							obj6 = obj4;
							num10 = num5;
							num2 = 19;
							continue;
							IL_021b:
							num2 = 21;
							continue;
							IL_05d3:
							obj = obj2;
							num2 = 30;
							continue;
							IL_05e1:
							num12 = num3;
							num2 = 31;
							continue;
							IL_02a9:
							num2 = 5;
							continue;
							IL_0227:
							num2 = 0;
							continue;
							IL_05a4:
							num2 = 20;
							continue;
							IL_062b:
							obj3 = obj5;
							num4 = num7;
							num2 = 32;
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
					((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((string)(text));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		internal static bool ShouldUseDir()
		{
						goto __obf_state_555_default;
			__obf_state_555_default:
				if (GameOptions.VGameEnv != (GameEnvironment)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_555_0;
				}
				goto IL_0058;
			__obf_state_555_1:
				return GameOptions.VGameEnv == (GameEnvironment)2;
			__obf_state_555_0:
				if (GameOptions.VGameEnv != (GameEnvironment)3)
				{
					goto __obf_state_555_1;
				}
				goto IL_0058;
			__obf_state_555_3:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0058:
				goto __obf_state_555_3;


		}

		public unsafe static (int, int, string) GetSelectedServer(this YIUI_LoginComponent self)
		{
			return (((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ServerIDCache)))->Value, ((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ZoneIDCache)))->Value, self.ServerUrl);
		}

		public static void UpdateSelectedServer(this YIUI_LoginComponent self, ServerItemInfo info)
		{
			if (info != null)
			{
				switch (0)
				{
				}
				YIUI_LoginComponentSystem.SetSelectedServer((YIUI_LoginComponent)(self), (info.ServerID), (info.ZoneID), (string)(info.ServerUrl));
			}
		}

		public static void ClearSelectedServer(this YIUI_LoginComponent self)
		{
			YIUI_LoginComponentSystem.SetSelectedServer((YIUI_LoginComponent)(self), (0), (0), (string)(string.Empty));
		}

		private unsafe static void SetSelectedServer(YIUI_LoginComponent self, int serverId, int zoneId, string url)
		{
			int num = 0;
			System.Action action = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					action();
					return;
				case 2:
					num2 = 1;
					goto IL_00e1;
				case 5:
				{
					System.Action selectedServerChanged = self.SelectedServerChanged;
					if (selectedServerChanged == null)
					{
						action = selectedServerChanged;
						num = 4;
					}
					else
					{
						action = selectedServerChanged;
						num = 1;
					}
					break;
				}
				default:
					num = ((((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ServerIDCache)))->Value == serverId) ? 6 : 2);
					break;
				case 4:
					return;
				case 3:
				{
					int num3 = num4;
					((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ServerIDCache)))->Value = (serverId);
					((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ZoneIDCache)))->Value = (zoneId);
					self.ServerUrl = url;
					if (num3 != 0)
					{
						num = 5;
						break;
					}
					return;
				}
				case 6:
					{
						num2 = ((((((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ZoneIDCache)))->Value == zoneId) ? 1 : 0) == 0) ? 1 : 0);
						goto IL_00e1;
					}
					IL_00e1:
					num4 = num2;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoginSelectedServerAsync>d__5))]
		internal unsafe static ETTask<bool?> LoginSelectedServerAsync(this YIUI_LoginComponent self, Scene scene, ChannelType channel, string dirUrl, ETCancellationToken cancellation, System.Action onUnregistered, bool tryNextServer)
		{
			<LoginSelectedServerAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool?>.Create();
			obj.self = self;
			obj.scene = scene;
			obj.channel = channel;
			obj.dirUrl = dirUrl;
			obj.cancellation = cancellation;
			obj.onUnregistered = onUnregistered;
			obj.tryNextServer = tryNextServer;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool?>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool?>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void CloseTestConnection(Scene scene)
		{
			try
			{
				switch (0)
				{
				}
				((ConnectorComponent)(((Entity)(scene)).GetComponent<ConnectorComponent>())).CloseConnection();
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogWarning((string)(ZString.Concat((string)("[AutoTest] AutoLogin: CloseConnection error: "), (string)(ex2.Message))));
			}
		}

		[AsyncStateMachine(typeof(<ResolveZoneUrlAsync>d__7))]
		private unsafe static ETTask<string> ResolveZoneUrlAsync(Scene scene, ChannelType channel, string dirUrl, int zoneId, ETCancellationToken cancellation)
		{
			<ResolveZoneUrlAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			obj.scene = scene;
			obj.channel = channel;
			obj.dirUrl = dirUrl;
			obj.zoneId = zoneId;
			obj.cancellation = cancellation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void GetVisibleServerList(this YIUI_LoginComponent self, List<ServerItemInfo> serverList)
		{
			int num = 0;
			GameEnvironment vGameEnv = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					YIUI_LoginComponentSystem.AddDevServerList((List<ServerItemInfo>)(serverList));
					return;
				case 2:
					YIUI_LoginComponentSystem.AddAuditServerList((List<ServerItemInfo>)(serverList));
					return;
				default:
					serverList.Clear();
					vGameEnv = GameOptions.VGameEnv;
					num = ((vGameEnv != GameEnvironment.Dev) ? 1 : 3);
					break;
				case 1:
					if (vGameEnv == (GameEnvironment)2)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		private static void AddDevServerList(List<ServerItemInfo> serverList)
		{
			switch (0)
			{
			default:
			{
				List<CServerInfo>.Enumerator enumerator = ((TbServerInfo)(((Tables)(CfgManager.tables)).TbServerInfo)).DataList.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						CServerInfo current = enumerator.Current;
						List<ZoneInfo>.Enumerator enumerator2 = ((CServerInfo)(current)).ZoneList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_009b:
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_008a;
										}
										num = 0;
										continue;
									}
									ZoneInfo current2 = enumerator2.Current;
									ServerItemInfo item = new ServerItemInfo
									{
										ServerID = ((CServerInfo)(current)).ID,
										ServerUrl = ((CServerInfo)(current)).Url,
										ServerName = ((CServerInfo)(current)).Name,
										ZoneID = ((ZoneInfo)(current2)).ZoneID,
										ZoneName = ((ZoneInfo)(current2)).Name,
										ZoneType = ((CServerInfo)(current)).Type
									};
									serverList.Add(item);
									goto IL_009b;
									continue;
									end_IL_008a:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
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
			}
			}
		}

		private static void AddAuditServerList(List<ServerItemInfo> serverList)
		{
			switch (0)
			{
			default:
			{
				List<CAuditServerInfo>.Enumerator enumerator = ((TbAuditServerInfo)(((Tables)(CfgManager.tables)).TbAuditServerInfo)).DataList.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						CAuditServerInfo current = enumerator.Current;
						List<ZoneInfo>.Enumerator enumerator2 = ((CAuditServerInfo)(current)).ZoneList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ab:
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0087;
										}
										num = 0;
										continue;
									}
									ZoneInfo current2 = enumerator2.Current;
									ServerItemInfo item = new ServerItemInfo
									{
										ServerID = ((CAuditServerInfo)(current)).ID,
										ServerUrl = ((CAuditServerInfo)(current)).Url,
										ServerName = ((CAuditServerInfo)(current)).Name,
										ZoneID = ((ZoneInfo)(current2)).ZoneID,
										ZoneName = ((ZoneInfo)(current2)).Name,
										ZoneType = ((CAuditServerInfo)(current)).Type
									};
									serverList.Add(item);
									goto IL_00ab;
									continue;
									end_IL_0087:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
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
			}
			}
		}

		public unsafe static ServerItemInfo GetDefaultServer(this YIUI_LoginComponent self)
		{
			switch (0)
			{
			default:
			{
				List<ServerItemInfo> list = default;
				VGame.Core.Pool.PooledObject<List<ServerItemInfo>> pooledObject = VGame.Core.Pool.ListPool<ServerItemInfo>.Get(out list);
				try
				{
					switch (0)
					{
					default:
					{
						((YIUI_LoginComponent)(self)).GetVisibleServerList((List<ServerItemInfo>)(list));
						int num = ((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ServerIDCache)))->Value;
						int num2 = ((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.ZoneIDCache)))->Value;
						List<ServerItemInfo>.Enumerator enumerator = list.GetEnumerator();
						int num3;
						try
						{
							ServerItemInfo current = default;
							while (true)
							{
								IL_00ca:
								num3 = 2;
								while (true)
								{
									switch (num3)
									{
									case 1:
										if (current.ZoneID == num2)
										{
											num3 = 0;
											continue;
										}
										break;
									case 0:
										return current;
									case 2:
										if (enumerator.MoveNext())
										{
											num3 = 3;
											continue;
										}
										goto end_IL_0086;
									default:
										current = enumerator.Current;
										if (current.ServerID == num)
										{
											num3 = 1;
											continue;
										}
										break;
									}
									goto IL_00ca;
									continue;
									end_IL_0086:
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
						num3 = 0;
						while (true)
						{
							switch (num3)
							{
							case 1:
								return list[0];
							default:
								num3 = ((list.Count <= 0) ? 2 : 1);
								break;
							case 2:
								((YIUI_LoginComponent)(self)).ClearSelectedServer();
								return null;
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
		}
	}
}
