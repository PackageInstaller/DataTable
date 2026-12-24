namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class SwitchSystemDomainFailedEvent : AAsyncEvent<Evt_SwitchSystemDomainFailed>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Scene scene;

			internal void <Run>b__0(MessageBoxCallbackData _)
			{
				SystemDomainComponent systemDomainComponent = ((Entity)(this.scene)).SystemDomainComp();
				TraceRt.ViewEnter((535657653));
				((SystemDomainComponent)(systemDomainComponent)).ForceResetDomains();
				TraceRt.ViewExit();
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Scene scene = this.scene;
				TraceRt.ViewEnter((51456723));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
				TraceRt.ViewExit();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_SwitchSystemDomainFailed evt;

			private <>c__DisplayClass0_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num2 = ((evt.DomainContext.NextDomainType == (ESystemDomainType)(101)) ? 2 : 3);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							num2 = ((evt.DomainContext != null) ? 5 : 7);
							continue;
						case 7:
							Log.LogError((string)("[System][Domain] 非法系统切换上下文"));
							break;
						case 2:
							Log.LogError((string)("[System][Domain] 切换至登录系统失败，无法恢复"));
							break;
						default:
							<>8__1 = new <>c__DisplayClass0_0();
							<>8__1.scene = scene;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_005f;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								string text = Lang.GetText((300214), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								string text2 = Lang.GetText((300834), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								Action<MessageBoxCallbackData> action = (MessageBoxCallbackData _) =>
								{
									SystemDomainComponent systemDomainComponent = ((Entity)(<>8__1.scene)).SystemDomainComp();
									TraceRt.ViewEnter((535657653));
									((SystemDomainComponent)(systemDomainComponent)).ForceResetDomains();
									TraceRt.ViewExit();
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = <>8__1.scene;
									TraceRt.ViewEnter((51456723));
									((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
									TraceRt.ViewExit();
								};
								int num3 = 1;
								int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
								int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
								int num6 = 0;
								int num7 = 1;
								TraceRt.ViewEnter((252932543));
								UIHelper.ShowMessageBoxWithSubtitle((string)(text), (string)(text2), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num3), (MessageBoxType)(num4), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num5)) != 0, (BtnColor)(num6), (BtnColor)(num7));
								TraceRt.ViewExit();
								break;
							}
							IL_005f:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		protected unsafe override ETTask Run(Scene scene, Evt_SwitchSystemDomainFailed evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SwitchSystemDomainFailedEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
