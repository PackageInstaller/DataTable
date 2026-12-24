namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class EnterShowcasePVEEvent : EventWithRes<Evt_EnterShowcasePVE>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<Scene> <>9__3_0;

			internal void <Run>b__3_0(Scene clientScene)
			{
				PVEBattleEntryHelper.PostEnterBattle((Scene)(clientScene), (((byte)(1))) != 0);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_EnterShowcasePVE args;

			public EnterShowcasePVEEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnterShowcasePVEEvent enterShowcasePVEEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 3);
					ETTask eTTask = default;
					Scene scene4 = default;
					EngineRuntime engineRuntime4 = default;
					ShowcaseBattleEntryOptions showcaseBattleEntryOptions7 = default;
					ShowcaseBattleEntryOptions showcaseBattleEntryOptions6 = default;
					Scene scene5 = default;
					EngineRuntime engineRuntime5 = default;
					ShowcaseBattleEntryOptions showcaseBattleEntryOptions10 = default;
					ShowcaseBattleEntryOptions showcaseBattleEntryOptions8 = default;
					object entryPanelName = default;
					Action<Scene> onEnteredBattle = default;
					ShowcaseBattleEntryOptions showcaseBattleEntryOptions4 = default;
					ShowcaseBattleEntryOptions showcaseBattleEntryOptions2 = default;
					EngineRuntime engineRuntime2 = default;
					Scene scene2 = default;
					while (true)
					{
						Scene scene6;
						EngineRuntime engineRuntime6;
						ShowcaseBattleEntryOptions showcaseBattleEntryOptions11;
						ShowcaseBattleEntryOptions showcaseBattleEntryOptions9;
						string text;
						Scene scene;
						EngineRuntime engineRuntime;
						ShowcaseBattleEntryOptions showcaseBattleEntryOptions;
						ShowcaseBattleEntryOptions showcaseBattleEntryOptions3;
						Action<Scene> action;
						switch (num2)
						{
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							scene6 = scene4;
							engineRuntime6 = engineRuntime4;
							showcaseBattleEntryOptions11 = showcaseBattleEntryOptions7;
							showcaseBattleEntryOptions9 = showcaseBattleEntryOptions6;
							text = "PVETeamEditorPanel";
							goto IL_02b6;
						case 4:
							scene = scene5;
							engineRuntime = engineRuntime5;
							showcaseBattleEntryOptions = showcaseBattleEntryOptions10;
							showcaseBattleEntryOptions8.EntryPanelName = (string)entryPanelName;
							showcaseBattleEntryOptions.GetResLoader = enterShowcasePVEEvent.GetLoader;
							showcaseBattleEntryOptions.StageTwoLoadingPanelName = args.stageTwoLoadingPanelName;
							showcaseBattleEntryOptions.WaitEntryConfirm = args.waitEntryConfirm;
							showcaseBattleEntryOptions.WaitBattleSyncAsync = BattleAPI.WaitCatchUpFrames;
							showcaseBattleEntryOptions3 = showcaseBattleEntryOptions;
							action = <>c.<>9__3_0;
							if (action == null)
							{
								onEnteredBattle = action;
								showcaseBattleEntryOptions4 = showcaseBattleEntryOptions3;
								showcaseBattleEntryOptions2 = showcaseBattleEntryOptions;
								engineRuntime2 = engineRuntime;
								scene2 = scene;
								num2 = 2;
								continue;
							}
							goto IL_02e2;
						case 5:
						{
							Scene scene7 = scene2;
							EngineRuntime engineRuntime7 = engineRuntime2;
							ShowcaseBattleEntryOptions showcaseBattleEntryOptions12 = showcaseBattleEntryOptions2;
							showcaseBattleEntryOptions4.OnEnteredBattle = onEnteredBattle;
							eTTask = ((ETTask)(ShowcaseBattleEntryFlow.RunAsync((Scene)(scene7), (EngineRuntime)(engineRuntime7), (ShowcaseBattleEntryOptions)(showcaseBattleEntryOptions12)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00cd;
						}
						case 7:
							scene6 = scene4;
							engineRuntime6 = engineRuntime4;
							showcaseBattleEntryOptions11 = showcaseBattleEntryOptions7;
							showcaseBattleEntryOptions9 = showcaseBattleEntryOptions6;
							text = args.entryPanelName;
							goto IL_02b6;
						default:
						{
							BattleEntryData entry = PVEBattleEntryHelper.PrepareBattleState((Scene)(this.scene), (args.sceneId), (args.seed), (string)(args.fakeSptName), ((args.bCloseAnimStream ? ((byte)1) : ((byte)0))) != 0, ((args.IsReconnect ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							Scene scene3 = this.scene;
							int seed = args.seed;
							TraceRt.ViewEnter((97345953));
							EngineRuntime engineRuntime3 = new EngineRuntime(seed);
							TraceRt.ViewExit();
							ShowcaseBattleEntryOptions showcaseBattleEntryOptions5 = new ShowcaseBattleEntryOptions
							{
								Entry = entry
							};
							if (!string.IsNullOrWhiteSpace(args.entryPanelName))
							{
								showcaseBattleEntryOptions6 = showcaseBattleEntryOptions5;
								showcaseBattleEntryOptions7 = showcaseBattleEntryOptions5;
								engineRuntime4 = engineRuntime3;
								scene4 = scene3;
								num2 = 7;
							}
							else
							{
								showcaseBattleEntryOptions6 = showcaseBattleEntryOptions5;
								showcaseBattleEntryOptions7 = showcaseBattleEntryOptions5;
								engineRuntime4 = engineRuntime3;
								scene4 = scene3;
								num2 = 6;
							}
							continue;
						}
						case 2:
							scene = scene2;
							engineRuntime = engineRuntime2;
							showcaseBattleEntryOptions = showcaseBattleEntryOptions2;
							showcaseBattleEntryOptions3 = showcaseBattleEntryOptions4;
							action = (<>c.<>9__3_0 = (Scene clientScene) =>
							{
								PVEBattleEntryHelper.PostEnterBattle((Scene)(clientScene), (((byte)(1))) != 0);
							});
							goto IL_02e2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02b6:
							entryPanelName = text;
							showcaseBattleEntryOptions8 = showcaseBattleEntryOptions9;
							showcaseBattleEntryOptions10 = showcaseBattleEntryOptions11;
							engineRuntime5 = engineRuntime6;
							scene5 = scene6;
							num2 = 4;
							continue;
							IL_00cd:
							num2 = 1;
							continue;
							IL_02e2:
							onEnteredBattle = action;
							showcaseBattleEntryOptions4 = showcaseBattleEntryOptions3;
							showcaseBattleEntryOptions2 = showcaseBattleEntryOptions;
							engineRuntime2 = engineRuntime;
							scene2 = scene;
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

		private const string DefaultEntryPanelName = "PVETeamEditorPanel";

		protected override bool IsEventLoaderPinned => (byte)(1) != 0;

		[AsyncStateMachine(typeof(<Run>d__3))]
		protected unsafe override ETTask Run(Scene scene, Evt_EnterShowcasePVE args)
		{
			<Run>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterShowcasePVEEvent.<Run>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
