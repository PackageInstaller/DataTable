namespace VGame.FunctionView.NewbieGuide
{
	public static class GuideNodeLayerBlock
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitEventDoneAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask openTask;

			public string source;

			public string panelName;

			public int session;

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
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00c8;
								default:
									eTTask = ((ETTask)(openTask)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_00c8;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_00c8:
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
								Log.Error((string)(ZString.Format((string)("[引导拦截][节点等待] 打开界面事件异常，直接放锁 source:{0} panel:{1} err:{2}"), (string)(source), (string)(panelName), (Exception)(ex2))));
								break;
							}
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_01b6;
									}
									break;
								case 0:
									GuideNodeLayerBlock.NotifyOpened((string)(panelName), (session), (string)(source));
									break;
								}
								break;
								IL_01b6:
								num2 = 0;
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
		private struct <WatchPanelOpenTimeoutAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int session;

			public string source;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (session == s_Session && s_Code != 0)
							{
								num2 = 1;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1500), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0137;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 1:
							{
								Log.Warning((string)(ZString.Format((string)("[引导拦截][节点等待] 超时{0}秒面板仍未打开，强制放锁 source:{1} panel:{2}"), (-1719887780), (string)(source), (string)(s_PanelName))));
								GuideNodeLayerBlock.End((string)(source));
								break;
							}
							IL_0137:
							num2 = 4;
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

		private const float PanelOpenTimeoutSec = 1.5f;

		private static int s_Code;

		private static string s_PanelName;

		private static int s_Session;

		public static void BeginWaitPanel(string panelName, string source)
		{
			if (s_Code != 0)
			{
				return;
			}
			int num = 0;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((PanelMgr)(panelMgr)).HasOpened((string)(panelName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						return;
					}
					num = 1;
					break;
				default:
					panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					num = ((panelMgr == null) ? 2 : 3);
					break;
				case 2:
					Log.Warning((string)(ZString.Format((string)("[引导拦截][节点等待] 屏蔽未生效 原因:PanelMgr 未就绪 source:{0}"), (string)(source))));
					return;
				case 1:
					s_Code = ((PanelMgr)(panelMgr)).BanLayerOptionForever();
					s_PanelName = panelName;
					((ETTask)(GuideNodeLayerBlock.WatchPanelOpenTimeoutAsync((s_Session = ExprUtility.Add((s_Session), (1))), (string)(source)))).Coroutine();
					return;
				}
			}
		}

		public static void ReleaseWhenEventDone(string panelName, ETTask openTask, string source)
		{
			switch ((openTask == null) ? 0 : 1)
			{
			default:
				GuideNodeLayerBlock.End((string)(source));
				break;
			case 1:
				((ETTask)(GuideNodeLayerBlock.WaitEventDoneAsync((string)(panelName), (ETTask)(openTask), (s_Session), (string)(source)))).Coroutine();
				break;
			}
		}

		[AsyncStateMachine(typeof(<WaitEventDoneAsync>d__6))]
		private unsafe static ETTask WaitEventDoneAsync(string panelName, ETTask openTask, int session, string source)
		{
			<WaitEventDoneAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.panelName = panelName;
			obj.openTask = openTask;
			obj.session = session;
			obj.source = source;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideNodeLayerBlock.<WaitEventDoneAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void NotifyPanelBlockStarted(string panelName)
		{
			GuideNodeLayerBlock.NotifyOpened((string)(panelName), (s_Session), (string)("面板打开屏蔽生效"));
		}

		private static void NotifyOpened(string panelName, int session, string source)
		{
			if (s_Code == 0)
			{
				return;
			}
						goto __obf_state_397_default;
			__obf_state_397_default:
				if (session != s_Session)
				{
					return;
				}
				goto __obf_state_397_2;
			__obf_state_397_2:
				if (string.Equals(s_PanelName, panelName, (StringComparison)(4)))
				{
					goto __obf_state_397_1;
				}
				return;
			__obf_state_397_1:
				GuideNodeLayerBlock.End((string)(source));
				return;


		}

		public static void End(string source)
		{
			if (s_Code == 0)
			{
				return;
			}
			int num = 0;
			PanelMgr panelMgr = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((PanelMgr)(panelMgr)).RecoverLayerOptionForever((num2));
					return;
				}
				num2 = s_Code;
				s_Code = ExprUtility.Multiply((-1691519837), (0));
				s_PanelName = null;
				s_Session += 1;
				PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
				if (panelMgr2 == null)
				{
					panelMgr = panelMgr2;
					num = 1;
				}
				else
				{
					panelMgr = panelMgr2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<WatchPanelOpenTimeoutAsync>d__10))]
		private unsafe static ETTask WatchPanelOpenTimeoutAsync(int session, string source)
		{
			<WatchPanelOpenTimeoutAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.session = session;
			obj.source = source;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideNodeLayerBlock.<WatchPanelOpenTimeoutAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
