namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ShowFxEvent : EventWithRes<Evt_ShowFx>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_ShowFx a;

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
					int num2 = ((num == 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0109;
						default:
							if (!a.FxInfo.removed)
							{
								num2 = 6;
								continue;
							}
							goto IL_0114;
						case 2:
							((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartEffect((FxInfo)(a.FxInfo));
							goto IL_0054;
						case 5:
							((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).DiscardEffect((FxInfo)(a.FxInfo));
							goto IL_0054;
						case 6:
							if (!FxEventGuard.IsStale((Scene)(scene), (FxInfo)(a.FxInfo)))
							{
								num2 = 2;
								continue;
							}
							goto IL_0114;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0109;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
							num2 = 3;
							continue;
							IL_0109:
							num2 = 1;
							continue;
							IL_0114:
							num2 = 5;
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

		protected override bool IsEventLoaderPinned => (byte)(1) != 0;

		protected override void GetDependentRes(Scene scene, Evt_ShowFx evt, List<string> lstRes)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Evt_ShowFx evt_ShowFx = evt;
					TraceRt.ViewEnter((171837985));
					((EventWithRes<Evt_ShowFx>)(this)).GetDependentRes((Scene)(scene), (evt_ShowFx), (List<string>)(lstRes));
					TraceRt.ViewExit();
					if (evt.LoadRes)
					{
						break;
					}
					return;
				}
				case 0:
				{
					string path = evt.FxInfo.path;
					lstRes.Add(path);
					return;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Run>d__3))]
		protected unsafe override ETTask Run(Scene scene, Evt_ShowFx a)
		{
			<Run>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowFxEvent.<Run>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
