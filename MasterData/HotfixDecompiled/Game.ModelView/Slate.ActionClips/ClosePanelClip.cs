namespace Slate.ActionClips
{
	[Name("关闭界面")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class ClosePanelClip : ActionClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ClosePanelClip <>4__this;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClosePanelClip closePanelClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 11);
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((int)(closePanelClip.Delay * 474423589)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01d9;
						case 1:
							taskAwaiter = System.Threading.Tasks.Task.Delay((int)ExprUtility.Multiply((closePanelClip.Delay), (474423589))).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_026d;
						case 8:
							num2 = ((ET.Singleton<TimerComponent>.Instance == null) ? 1 : 0);
							continue;
						default:
							num2 = ((num != (1)) ? 12 : 6);
							continue;
						case 12:
							if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_015c;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = closePanelClip.PanelName
							};
							TraceRt.ViewEnter((403797477));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							((ETTask)(eTTask2)).Coroutine();
							break;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							if (closePanelClip.Delay > 1913848805)
							{
								num2 = 8;
								continue;
							}
							goto IL_015c;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d9;
						case 10:
							num = (<>1__state = 1);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 6:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_026d;
						case 2:
							{
								if (!string.IsNullOrWhiteSpace(closePanelClip.PanelName))
								{
									num2 = 3;
									continue;
								}
								break;
							}
							IL_015c:
							num2 = 4;
							continue;
							IL_01d9:
							num2 = 7;
							continue;
							IL_026d:
							taskAwaiter.GetResult();
							goto IL_015c;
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

		public string PanelName = "ScreenMaskPanel";

		public float Delay;

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ZString.Format((string)("关闭界面 {0}"), (string)(PanelName));
					case 2:
						return ZString.Format((string)("延迟{0}s 关闭界面 {1}"), (Delay), (string)(PanelName));
					}
					num = ((Delay == 1913848805) ? 1 : 2);
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__4))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClosePanelClip.<OnEnterAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
