namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class AfterCreateClientScene_AddComponent : AAsyncEvent<Evt_AfterCreateClientScene>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							Scene scene = this.scene;
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((115962286));
							((Entity)(scene)).AddComponent<UIEventComponent>((((byte)num3)) != 0);
							TraceRt.ViewExit();
							Scene scene2 = this.scene;
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((99574497));
							((Entity)(scene2)).AddComponent<InputComponent>((((byte)num4)) != 0);
							TraceRt.ViewExit();
							Scene scene3 = this.scene;
							int num5 = 1;
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((262491267));
							((Entity)(scene3)).AddComponent<StoryComponent, bool>((((byte)num5)) != 0, (((byte)num6)) != 0);
							TraceRt.ViewExit();
							Scene scene4 = this.scene;
							int num7 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Multiply((1447097269), (124415023))));
							((Entity)(scene4)).AddComponent<DisplayComponent>((((byte)num7)) != 0);
							TraceRt.ViewExit();
							Scene scene5 = this.scene;
							int num8 = 0;
							TraceRt.ViewEnter((358394838));
							((Entity)(scene5)).AddComponent<StoryVariableComponent>((((byte)num8)) != 0);
							TraceRt.ViewExit();
							((SDKManager)(SDKManager.Instance)).Initialize((Scene)(this.scene));
							CoreReportBridge.SetSink((ICoreReportSink)(new SdkCoreReportSink()));
							Scene scene6 = this.scene;
							int num9 = 0;
							TraceRt.ViewEnter((249234571));
							YIUIComponent yIUIComponent = ((Entity)(scene6)).AddComponent<YIUIComponent>((((byte)num9)) != 0);
							TraceRt.ViewExit();
							int num10 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((3167282));
							((Entity)(yIUIComponent)).AddComponent<EventDispatcherComponent>((((byte)num10)) != 0);
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((YIUIComponent)(yIUIComponent)).Init())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004c;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004c;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004c:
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_AfterCreateClientScene args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AfterCreateClientScene_AddComponent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
