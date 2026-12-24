namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class StartupSequenceEvent : AAsyncEvent<Evt_StartStartupSequence>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public StartupSequenceEvent <>4__this;

			private object <>7__wrap1;

			private int <>7__wrap2;

			private Scene <clientScene>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StartupSequenceEvent startupSequenceEvent = <>4__this;
				try
				{
					int num2 = 1;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (num != ExprUtility.Add((2018297415), (-2018297411)))
							{
								num2 = 2;
								continue;
							}
							num2 = 4;
							break;
						case 2:
							<>7__wrap2 = 0;
							goto IL_009c;
						default:
							{
								if ((uint)num > (uint)3)
								{
									num2 = 0;
									continue;
								}
								goto IL_009c;
							}
							IL_009c:
							try
							{
								num2 = num switch
								{
									1 => 6, 
									3 => 5, 
									0 => 3, 
									2 => 12, 
									_ => 9, 
								};
								while (true)
								{
									switch (num2)
									{
									case 12:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0110;
									default:
									{
										Log.Info((string)("开始启动流程"));
										<clientScene>5__4 = ((Entity)(this.scene)).ClientScene();
										ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
										Scene scene = <clientScene>5__4;
										Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
										{
											PanelName = "BackGroundPanel"
										};
										TraceRt.ViewEnter((ExprUtility.Xor((1455660505), (1311407103))));
										ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
										TraceRt.ViewExit();
										eTTask = ((ETTask)(eTTask2)).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 7;
											continue;
										}
										goto IL_0383;
									}
									case 7:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 4:
										((ETTask)(eTTask)).GetResult();
										eTTask = ((ETTask)(((StartupSequenceEvent)(startupSequenceEvent)).ShowWarningSplash((Scene)(<clientScene>5__4)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 8;
											continue;
										}
										goto IL_0377;
									case 5:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0377;
									case 11:
										((ETTask)(eTTask)).GetResult();
										eTTask = ((ETTask)(((StartupSequenceEvent)(startupSequenceEvent)).ShowCDDSplash((Scene)(<clientScene>5__4)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 0;
											continue;
										}
										goto IL_0110;
									case 8:
										num = (<>1__state = 3);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 0:
										num = (<>1__state = 2);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 2:
										num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 3:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0383;
									case 6:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_01b5;
									case 10:
										((ETTask)(eTTask)).GetResult();
										Log.Info((string)("黑色背景面板已打开"));
										eTTask = ((ETTask)(((StartupSequenceEvent)(startupSequenceEvent)).ShowTencentSplash((Scene)(<clientScene>5__4)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 2;
											continue;
										}
										goto IL_01b5;
									case 1:
										{
											((ETTask)(eTTask)).GetResult();
											Log.Info((string)("启动流程完成"));
											<clientScene>5__4 = null;
											break;
										}
										IL_0110:
										num2 = 4;
										continue;
										IL_01b5:
										num2 = 11;
										continue;
										IL_0383:
										num2 = 10;
										continue;
										IL_0377:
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
									<>7__wrap1 = ex2;
									<>7__wrap2 = 1;
									break;
								}
								}
							}
							num2 = 5;
							break;
						}
						break;
					}
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_05e9;
						case 1:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
						{
							Exception ex3 = (Exception)<>7__wrap1;
							Log.Error((string)(ZString.Format((string)("启动流程出现异常: {0}"), (Exception)(ex3))));
							Scene scene2 = ((Entity)(this.scene)).ClientScene();
							eTTask = ((ETTask)(((StartupSequenceEvent)(startupSequenceEvent)).ShowLoginPanel((Scene)(scene2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_05ac;
						}
						default:
						{
							int num3 = <>7__wrap2;
							if (num3 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							goto IL_05e9;
						}
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05ac;
						case 3:
							{
								<>7__wrap1 = null;
								break;
							}
							IL_05e9:
							num2 = 3;
							continue;
							IL_05ac:
							num2 = 0;
							continue;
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
		private struct <ShowCDDSplash>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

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
							int num2 = ((num != 0) ? 3 : 1);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0152;
								case 0:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
								{
									Log.Info((string)("显示CDD画面"));
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = clientScene;
									Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
									{
										PanelName = "Splash_CDDPanel"
									};
									TraceRt.ViewEnter((473973131));
									ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0152;
								}
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										Log.Info((string)("CDD画面显示完成"));
										break;
									}
									IL_0152:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("显示CDD画面时出现异常: {0}"), (Exception)(ex2))));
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
		private struct <ShowLoginPanel>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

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
							int num2 = ((num != 0) ? 2 : 0);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0119;
								default:
								{
									Log.Info((string)("显示登录界面"));
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = clientScene;
									Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
									{
										PanelName = "LoginPanel"
									};
									TraceRt.ViewEnter((9837978));
									ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0119;
								}
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										Log.Info((string)("登录界面显示完成"));
										break;
									}
									IL_0119:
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
								Log.Error((string)(ZString.Format((string)("显示登录界面时出现异常: {0}"), (Exception)(ex2))));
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
		private struct <ShowTencentSplash>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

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
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0105;
								default:
								{
									Log.Info((string)("显示腾讯游戏启动画面"));
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = clientScene;
									Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
									{
										PanelName = "Splash_TencentPanel"
									};
									TraceRt.ViewEnter((7845031));
									ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0105;
								}
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										Log.Info((string)("腾讯游戏启动画面显示完成"));
										break;
									}
									IL_0105:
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
								Log.Error((string)(ZString.Format((string)("显示腾讯游戏启动画面时出现异常: {0}"), (Exception)(ex2))));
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
		private struct <ShowWarningSplash>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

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
							int num2 = ((num != 0) ? 3 : 1);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0072;
								default:
								{
									Log.Info((string)("显示游戏忠告界面"));
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = clientScene;
									Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
									{
										PanelName = "Splash_WarningPanel"
									};
									TraceRt.ViewEnter((397933407));
									ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0072;
								}
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										Log.Info((string)("游戏忠告界面处理完成"));
										break;
									}
									IL_0072:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("显示游戏忠告界面时出现异常: {0}"), (Exception)(ex2))));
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_StartStartupSequence evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StartupSequenceEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowTencentSplash>d__1))]
		private unsafe ETTask ShowTencentSplash(Scene clientScene)
		{
			<ShowTencentSplash>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StartupSequenceEvent.<ShowTencentSplash>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowCDDSplash>d__2))]
		private unsafe ETTask ShowCDDSplash(Scene clientScene)
		{
			<ShowCDDSplash>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StartupSequenceEvent.<ShowCDDSplash>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowWarningSplash>d__3))]
		private unsafe ETTask ShowWarningSplash(Scene clientScene)
		{
			<ShowWarningSplash>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StartupSequenceEvent.<ShowWarningSplash>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowLoginPanel>d__4))]
		private unsafe ETTask ShowLoginPanel(Scene clientScene)
		{
			<ShowLoginPanel>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StartupSequenceEvent.<ShowLoginPanel>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
