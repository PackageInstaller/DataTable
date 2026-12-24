namespace VGame.YIUI.ColorOverlay
{
	[Event(SceneType.Client)]
	public class HideColorOverlayEvent : AAsyncEvent<Evt_HideColorOverlay>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_HideColorOverlay arg;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					ColorOverlayPanel colorOverlayPanel = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ColorOverlayPanel)(colorOverlayPanel)).SetFadeOut((arg.FadeOut));
							goto IL_01a6;
						case 7:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("ColorOverlayPanel"), ((((arg.WithoutTween ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_006e;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006e;
						default:
							colorOverlayPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<ColorOverlayPanel>();
							if (colorOverlayPanel != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_01a6;
						case 6:
							((ColorOverlayPanel)(colorOverlayPanel)).ForceHide();
							goto IL_01a6;
						case 0:
							num2 = (arg.WithoutTween ? 6 : 1);
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006e:
							num2 = 3;
							continue;
							IL_01a6:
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
		protected unsafe override ETTask Run(Scene scene, Evt_HideColorOverlay arg)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.arg = arg;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
