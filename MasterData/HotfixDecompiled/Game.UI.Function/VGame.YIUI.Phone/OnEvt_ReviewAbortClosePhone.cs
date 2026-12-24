namespace VGame.YIUI.Phone
{
	[Event(SceneType.Client)]
	public class OnEvt_ReviewAbortClosePhone : AAsyncEvent<Evt_ReviewAbortClosePhone>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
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
					int num2;
					if (num == 0)
					{
						num2 = 2;
						goto IL_0030;
					}
					if (!PhoneOpenHelper.UseNewPhone)
					{
						num2 = 4;
						goto IL_0030;
					}
					goto end_IL_0024;
					IL_0030:
					PhonePanel phonePanel = default;
					object obj2 = default;
					ETTask eTTask = default;
					PanelMgr panelMgr2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 1:
							phonePanel = (PhonePanel)obj2;
							if (phonePanel == null)
							{
								break;
							}
							num2 = 7;
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = ((ETTask)(((PhonePanel)(phonePanel)).CloseForReviewAbort())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0076;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 0:
							obj = null;
							goto IL_0185;
						case 6:
							obj = ((PanelMgr)(panelMgr2)).GetPanel<PhonePanel>();
							goto IL_0185;
						default:
						{
							PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
							if (panelMgr == null)
							{
								panelMgr2 = panelMgr;
								num2 = 0;
							}
							else
							{
								panelMgr2 = panelMgr;
								num2 = 6;
							}
							continue;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0076:
							num2 = 3;
							continue;
							IL_0185:
							obj2 = obj;
							num2 = 1;
							continue;
						}
						break;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_ReviewAbortClosePhone evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
