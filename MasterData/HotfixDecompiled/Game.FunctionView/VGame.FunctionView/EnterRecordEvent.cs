namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class EnterRecordEvent : AEnterRecordEvent
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<Scene> <>9__0_1;

			internal void <EnterBattleScene>b__0_1(Scene currentScene)
			{
				int num = 0;
				TraceRt.ViewEnter((157249181));
				((Entity)(currentScene)).AddComponent<BattleScriptViewComponent>((((byte)num)) != 0);
				TraceRt.ViewExit();
				int num2 = 0;
				TraceRt.ViewEnter((ExprUtility.Xor((-2017634867), (-1778658345))));
				((Entity)(currentScene)).AddComponent<BattleVoiceControlComponent>((((byte)num2)) != 0);
				TraceRt.ViewExit();
				int num3 = 0;
				TraceRt.ViewEnter((262071955));
				((Entity)(currentScene)).AddComponent<BattleSettleComponent>((((byte)num3)) != 0);
				TraceRt.ViewExit();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Scene battleScene;

			public Scene clientScene;

			public VGame.Battle.Model.DungeonRecord record;

			public bool skipOpening;

			internal ETTask <EnterBattleScene>b__0()
			{
				int num = 1;
				Action<Scene> action2 = default;
				VGame.Battle.Model.DungeonRecord dungeonRecord2 = default;
				Scene scene2 = default;
				while (true)
				{
					Scene scene3;
					VGame.Battle.Model.DungeonRecord dungeonRecord3;
					Action<Scene> action3;
					switch (num)
					{
					default:
						battleScene = ((Scene)(clientScene)).CurrentScene();
						scene3 = battleScene;
						dungeonRecord3 = record;
						action3 = <>c.<>9__0_1;
						if (action3 == null)
						{
							action2 = action3;
							dungeonRecord2 = dungeonRecord3;
							scene2 = scene3;
							num = 2;
							break;
						}
						goto IL_0075;
					case 2:
						scene3 = scene2;
						dungeonRecord3 = dungeonRecord2;
						action3 = (<>c.<>9__0_1 = (Scene currentScene) =>
						{
							int num2 = 0;
							TraceRt.ViewEnter((157249181));
							((Entity)(currentScene)).AddComponent<BattleScriptViewComponent>((((byte)num2)) != 0);
							TraceRt.ViewExit();
							int num3 = 0;
							TraceRt.ViewEnter((ExprUtility.Xor((-2017634867), (-1778658345))));
							((Entity)(currentScene)).AddComponent<BattleVoiceControlComponent>((((byte)num3)) != 0);
							TraceRt.ViewExit();
							int num4 = 0;
							TraceRt.ViewEnter((262071955));
							((Entity)(currentScene)).AddComponent<BattleSettleComponent>((((byte)num4)) != 0);
							TraceRt.ViewExit();
						});
						goto IL_0075;
					case 0:
						{
							Scene scene = scene2;
							VGame.Battle.Model.DungeonRecord dungeonRecord = dungeonRecord2;
							Action<Scene> action = action2;
							bool flag = skipOpening;
							TraceRt.ViewEnter((88829859));
							BattleDirectEnter.SetupRecordBattleComponents((Scene)(scene), (VGame.Battle.Model.DungeonRecord)(dungeonRecord), (Action<Scene>)(action), ((flag ? ((byte)1) : ((byte)0))) != 0);
							TraceRt.ViewExit();
							return null;
						}
						IL_0075:
						action2 = action3;
						dungeonRecord2 = dungeonRecord3;
						scene2 = scene3;
						num = 0;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterBattleScene>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Scene> <>t__builder;

			public Scene clientScene;

			public VGame.Battle.Model.DungeonRecord record;

			public bool skipOpening;

			private <>c__DisplayClass0_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Scene scene;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Scene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							Log.Warning((string)("录像版本或战斗补丁与当前环境不同，将按当前配置回放，结果和哈希可能不同。"));
							goto IL_00d7;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						default:
							<>8__1 = new <>c__DisplayClass0_0();
							<>8__1.clientScene = clientScene;
							<>8__1.record = record;
							<>8__1.skipOpening = skipOpening;
							if (!RecordSafeSaveSystem.MatchesCurrentConfig((VGame.Battle.Model.DungeonRecord)(<>8__1.record)))
							{
								num2 = 1;
								continue;
							}
							goto IL_00d7;
						case 0:
						{
							<>8__1.battleScene = null;
							Scene scene2 = <>8__1.clientScene;
							VGame.Battle.Model.DungeonRecord dungeonRecord = <>8__1.record;
							TraceRt.ViewEnter((372681795));
							BattleEntryData battleEntryData = ((VGame.Battle.Model.DungeonRecord)(dungeonRecord)).CreateReplayEntry();
							TraceRt.ViewExit();
							Func<ETTask> func = () =>
							{
								int num4 = 1;
								Action<Scene> action2 = default;
								VGame.Battle.Model.DungeonRecord dungeonRecord3 = default;
								Scene scene4 = default;
								while (true)
								{
									Scene scene5;
									VGame.Battle.Model.DungeonRecord dungeonRecord4;
									Action<Scene> action3;
									switch (num4)
									{
									default:
										<>8__1.battleScene = ((Scene)(<>8__1.clientScene)).CurrentScene();
										scene5 = <>8__1.battleScene;
										dungeonRecord4 = <>8__1.record;
										action3 = <>c.<>9__0_1;
										if (action3 == null)
										{
											action2 = action3;
											dungeonRecord3 = dungeonRecord4;
											scene4 = scene5;
											num4 = 2;
											break;
										}
										goto IL_0075;
									case 2:
										scene5 = scene4;
										dungeonRecord4 = dungeonRecord3;
										action3 = (<>c.<>9__0_1 = (Scene currentScene) =>
										{
											int num5 = 0;
											TraceRt.ViewEnter((157249181));
											((Entity)(currentScene)).AddComponent<BattleScriptViewComponent>((((byte)num5)) != 0);
											TraceRt.ViewExit();
											int num6 = 0;
											TraceRt.ViewEnter((ExprUtility.Xor((-2017634867), (-1778658345))));
											((Entity)(currentScene)).AddComponent<BattleVoiceControlComponent>((((byte)num6)) != 0);
											TraceRt.ViewExit();
											int num7 = 0;
											TraceRt.ViewEnter((262071955));
											((Entity)(currentScene)).AddComponent<BattleSettleComponent>((((byte)num7)) != 0);
											TraceRt.ViewExit();
										});
										goto IL_0075;
									case 0:
										{
											Scene scene3 = scene4;
											VGame.Battle.Model.DungeonRecord dungeonRecord2 = dungeonRecord3;
											Action<Scene> action = action2;
											bool flag = <>8__1.skipOpening;
											TraceRt.ViewEnter((88829859));
											BattleDirectEnter.SetupRecordBattleComponents((Scene)(scene3), (VGame.Battle.Model.DungeonRecord)(dungeonRecord2), (Action<Scene>)(action), ((flag ? ((byte)1) : ((byte)0))) != 0);
											TraceRt.ViewExit();
											return (ETTask)null;
										}
										IL_0075:
										action2 = action3;
										dungeonRecord3 = dungeonRecord4;
										scene4 = scene5;
										num4 = 0;
										break;
									}
								}
							};
							int num3 = 0;
							TraceRt.ViewEnter((308215307));
							ETTask eTTask2 = SceneChangeHelper.GotoBattleAsync((Scene)(scene2), (BattleEntryData)(battleEntryData), (Func<ETTask>)(func), (Func<ETTask>)(null), (string)(""), (EBattleLoadMode)(num3));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ef;
						}
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								scene = <>8__1.battleScene;
								break;
							}
							IL_00d7:
							num2 = 0;
							continue;
							IL_00ef:
							num2 = 2;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<Scene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<Scene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Scene)(scene));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Scene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<EnterBattleScene>d__0))]
		protected unsafe override ETTask<Scene> EnterBattleScene(Scene clientScene, VGame.Battle.Model.DungeonRecord record, bool skipOpening)
		{
			<EnterBattleScene>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Scene>.Create();
			obj.clientScene = clientScene;
			obj.record = record;
			obj.skipOpening = skipOpening;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Scene>*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterRecordEvent.<EnterBattleScene>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Scene>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
