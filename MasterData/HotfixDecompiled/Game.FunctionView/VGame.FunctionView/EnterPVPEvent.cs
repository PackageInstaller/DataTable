namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class EnterPVPEvent : AAsyncEvent<Evt_EnterPVP>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Scene scene;

			public EngineRuntime engine;

			public Evt_EnterPVP args;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_EnterPVP args;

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
							<>c__DisplayClass0_0 CS$<>8__locals8 = new <>c__DisplayClass0_0();
							CS$<>8__locals8.scene = this.scene;
							CS$<>8__locals8.args = args;
							BattleEntryData battleEntryData = PVPBattleEntryHelper.PrepareBattleState((Scene)(CS$<>8__locals8.scene), (CS$<>8__locals8.args.sceneId));
							int seed = ((BattleEntryData)(battleEntryData)).Seed;
							TraceRt.ViewEnter((367412161));
							EngineRuntime engine = new EngineRuntime(seed);
							TraceRt.ViewExit();
							CS$<>8__locals8.engine = engine;
							Scene scene = CS$<>8__locals8.scene;
							Func<ETTask> func2 = func;
							Func<ETTask> func3 = waitAllPlayerLoading;
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((329179560));
							ETTask eTTask2 = SceneChangeHelper.GotoBattleAsync((Scene)(scene), (BattleEntryData)(battleEntryData), (Func<ETTask>)(func2), (Func<ETTask>)(func3), (string)(""), (EBattleLoadMode)(num3));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0052;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0052;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0052:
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
		protected unsafe override ETTask Run(Scene scene, Evt_EnterPVP args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterPVPEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
