namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class EnterShowcasePVPEvent : EventWithRes<Evt_EnterShowcasePVP>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_EnterShowcasePVP args;

			public EnterShowcasePVPEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnterShowcasePVPEvent enterShowcasePVPEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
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
							BattleEntryData battleEntryData = PVPBattleEntryHelper.PrepareBattleState((Scene)(scene), (args.sceneId));
							int seed = ((BattleEntryData)(battleEntryData)).Seed;
							TraceRt.ViewEnter((135049122));
							EngineRuntime engineRuntime = new EngineRuntime(seed);
							TraceRt.ViewExit();
							EngineRuntime engineRuntime2 = engineRuntime;
							bool useLockstep = args.useLockstep;
							eTTask = ((ETTask)(ShowcaseBattleEntryFlow.RunAsync((Scene)(scene), (EngineRuntime)(engineRuntime2), (ShowcaseBattleEntryOptions)(new ShowcaseBattleEntryOptions
							{
								Entry = battleEntryData,
								EntryPanelName = "PeakTeamEditorPanel",
								WaitEntryConfirm = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
								GetResLoader = enterShowcasePVPEvent.GetLoader,
								StageOneSceneCreatedAsync = (Scene currentScene) => PVPBattleEntryHelper.ConnectLockstepAsync((Scene)(currentScene), ((useLockstep ? ((byte)1) : ((byte)0))) != 0),
								SetupFrameDriverAsync = <Run>g__SetupFrameDriverAsync|3_0,
								WaitBattleSyncAsync = PVPBattleEntryHelper.WaitAllPlayersLoadedAsync
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0055;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0055;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0055:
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

		private const string EntryPanelName = "PeakTeamEditorPanel";

		protected override bool IsEventLoaderPinned => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[AsyncStateMachine(typeof(<Run>d__3))]
		protected unsafe override ETTask Run(Scene scene, Evt_EnterShowcasePVP args)
		{
			<Run>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterShowcasePVPEvent.<Run>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
