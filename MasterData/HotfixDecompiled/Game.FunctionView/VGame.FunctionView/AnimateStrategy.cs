namespace VGame.FunctionView
{
	public class AnimateStrategy : ICutToStrategy
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AfterTransition>d__3 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = SceneUtil.FirstClientScene();
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "ScreenTransitionPanel"
							};
							TraceRt.ViewEnter((311297918));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bd;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00bd:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BeforeTransition>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AnimateStrategy <>4__this;

			public CutToNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AnimateStrategy animateStrategy = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = SceneUtil.FirstClientScene();
							Evt_ShowUIPanel<ScreenTransitionStyle, float, bool> evt_ShowUIPanel = new Evt_ShowUIPanel<ScreenTransitionStyle, float, bool>
							{
								PanelName = "ScreenTransitionPanel",
								p1 = animateStrategy.Style,
								p2 = node.fadeDuration,
								p3 = ((byte)(0) != 0)
							};
							TraceRt.ViewEnter((223854392));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0050;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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

		public ScreenTransitionStyle Style;

		public AnimateStrategy(ScreenTransitionStyle style)
		{
			Style = style;
		}

		[AsyncStateMachine(typeof(<BeforeTransition>d__2))]
		public unsafe ETTask BeforeTransition(CutToNode node)
		{
			<BeforeTransition>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AnimateStrategy.<BeforeTransition>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AfterTransition>d__3))]
		public unsafe ETTask AfterTransition(CutToNode node)
		{
			<AfterTransition>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AnimateStrategy.<AfterTransition>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
