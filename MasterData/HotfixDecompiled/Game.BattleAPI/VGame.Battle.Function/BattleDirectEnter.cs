namespace VGame.Battle.Function
{
	public static class BattleDirectEnter
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterRecordBattleAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Scene> <>t__builder;

			public DungeonRecord record;

			public Scene clientScene;

			public Action<Scene> addView;

			public bool skipOpening;

			private GameScene <sceneConf>5__2;

			private BattleSceneEntrySetup <entry>5__3;

			private Scene <currentScene>5__4;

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
					int num2 = ((num != 0) ? 11 : 13);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							throw new InvalidOperationException("录像数据为空");
						case 13:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0252;
						case 9:
							throw new InvalidOperationException($"场景 {record.sceneId} 加载前检查没通过，见日志");
						case 4:
						{
							CurrentScenesComponent currentScenesComponent = ((Entity)(clientScene)).GetComponent<CurrentScenesComponent>();
							<currentScene>5__4 = SceneFactory.CreateCurrentScene((record.sceneId), (((Scene)(clientScene)).Zone), (string)(((CBasesScene)(<sceneConf>5__2)).SceneReskey), (CurrentScenesComponent)(currentScenesComponent), (ISceneEntrySetup)(<entry>5__3));
							((Entity)(<currentScene>5__4)).AddComponent<LogicComponent>((((byte)(0))) != 0);
							BattleDirectEnter.SetupRecordBattleComponents((Scene)(<currentScene>5__4), (DungeonRecord)(record), (Action<Scene>)(addView), ((skipOpening ? ((byte)1) : ((byte)0))) != 0);
							SceneComponent sceneComponent = ((Entity)(clientScene)).GetComponent<SceneComponent>();
							sceneComponent.CurrentSceneID = record.sceneId;
							sceneComponent.CurrentSceneType = ((GameScene)(<sceneConf>5__2)).SceneType;
							EngineRuntime.Pause = (byte)(1) != 0;
							break;
						}
						case 7:
							<sceneConf>5__2 = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault((record.sceneId));
							if (<sceneConf>5__2 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0323;
						case 12:
							throw new InvalidOperationException($"场景 {record.sceneId} 不是战斗场景");
						case 5:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 2 : 9);
							continue;
						case 0:
							throw new InvalidOperationException("Cannot switch scenes while a battle worker is still running.");
						case 3:
							num2 = ((record != null) ? 7 : 6);
							continue;
						case 8:
							<entry>5__3 = new BattleSceneEntrySetup(((DungeonRecord)(record)).CreateReplayEntry());
							eTTask = ((ETTask<bool>)(((BattleSceneEntrySetup)(<entry>5__3)).PrepareAsync((Scene)(clientScene)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0252;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Scene>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(BattleDirectEnter.<EnterRecordBattleAsync>d__0*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							if (((GameScene)(<sceneConf>5__2)).SceneType == (ESceneType)(4))
							{
								num2 = 8;
								continue;
							}
							goto IL_0323;
						case 2:
							num2 = ((!BattleDirectEnter.DisposeCurrentBattle((Scene)(clientScene))) ? 0 : 4);
							continue;
						default:
							{
								if ((uint)(num - (1)) > (uint)(1))
								{
									num2 = 3;
									continue;
								}
								break;
							}
							IL_0252:
							num2 = 5;
							continue;
							IL_0323:
							num2 = 12;
							continue;
						}
						break;
					}
					try
					{
						num2 = 2;
						ETTask eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = 1);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<Scene>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(BattleDirectEnter.<EnterRecordBattleAsync>d__0*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 5:
								num2 = ((num != 2) ? 0 : 1);
								continue;
							case 6:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04f6;
							case 1:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0476;
							case 8:
								num = (<>1__state = 2);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<Scene>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(BattleDirectEnter.<EnterRecordBattleAsync>d__0*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							default:
								num2 = ((num != (1)) ? 5 : 6);
								continue;
							case 0:
								eTTask2 = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (default)))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_04f6;
							case 7:
								((ETTask)(eTTask2)).GetResult();
								eTTask2 = ((ETTask)(BattleContentLoader.SetupBattleSkeletonAsync((Scene)(<currentScene>5__4), (Action<Scene>)(null), (System.Action)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_0476;
							case 4:
								{
									((ETTask)(eTTask2)).GetResult();
									break;
								}
								IL_04f6:
								num2 = 7;
								continue;
								IL_0476:
								num2 = 4;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_05e9;
								}
								break;
							case 0:
								EngineRuntime.Pause = (byte)(0) != 0;
								break;
							}
							break;
							IL_05e9:
							num2 = 0;
						}
					}
					scene = 0 switch
					{
						_ => <currentScene>5__4, 
					};
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<sceneConf>5__2 = null;
					<entry>5__3 = null;
					<currentScene>5__4 = null;
					((ETAsyncTaskMethodBuilder<Scene>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<sceneConf>5__2 = null;
				<entry>5__3 = null;
				<currentScene>5__4 = null;
				((ETAsyncTaskMethodBuilder<Scene>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult((Scene)(scene));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Scene>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<EnterRecordBattleAsync>d__0))]
		public unsafe static ETTask<Scene> EnterRecordBattleAsync(Scene clientScene, DungeonRecord record, Action<Scene> addView = null, bool skipOpening = false)
		{
			<EnterRecordBattleAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Scene>.Create();
			obj.clientScene = clientScene;
			obj.record = record;
			obj.addView = addView;
			obj.skipOpening = skipOpening;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Scene>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleDirectEnter.<EnterRecordBattleAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Scene>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SetupRecordBattleComponents(Scene currentScene, DungeonRecord record, Action<Scene> addView, bool skipOpening)
		{
						goto __obf_state_37_default;
			__obf_state_37_1:
				Log.Info((string)("Battle record replay worker not configured; using single-thread playback."));
				goto IL_002a;
			__obf_state_37_default:
				{
					((Entity)(currentScene)).AddComponent<WorldComponent>((((byte)(0))) != 0);
					((Entity)(currentScene)).AddComponent<PassiveSkillMgrComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(currentScene)).GetOrAddComponent<TeamComponent>();
					EngineRuntime engineRuntime = new EngineRuntime(record.seed);
					((Entity)(currentScene)).AddComponent<BattleComponent, EngineRuntime>((EngineRuntime)(engineRuntime), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					BattleScriptComponent battleScriptComponent = ((Entity)(currentScene)).AddComponent<BattleScriptComponent, EngineRuntime>((EngineRuntime)(engineRuntime), (((byte)(0))) != 0);
					((BattleScriptComponent)(battleScriptComponent)).preBattleType = (EPreBattleType)(ExprUtility.Multiply((-1691519837), (0)));
					((BattleScriptComponent)(battleScriptComponent)).SetNormalBattleSkipOpening(((skipOpening ? ((byte)1) : ((byte)0))) != 0);
					if (addView != null)
					{
						goto __obf_state_37_4;
					}
					goto IL_010a;
				}
			__obf_state_37_4:
				addView(currentScene);
				goto IL_010a;
			__obf_state_37_3:
				if (!((BattlePlayerComponent)(((Entity)(currentScene)).AddComponent<BattlePlayerComponent, int>((1), (((byte)(0))) != 0))).TryConfigureRecordReplayWorkerIfEnabled())
				{
					goto __obf_state_37_1;
				}
				goto IL_002a;
			__obf_state_37_2:
				{
					BattleRecordComponent battleRecordComponent = ((Entity)(currentScene)).AddComponent<BattleRecordComponent>((((byte)(0))) != 0);
					((BattleRecordComponent)(battleRecordComponent)).StartsAtFormalBattle = ((skipOpening ? ((byte)1) : ((byte)0))) != 0;
					((BattleRecordComponent)(battleRecordComponent)).SetRecord((DungeonRecord)(record));
					((Entity)(currentScene)).AddComponent<BattleStatisticComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_002a:
				goto __obf_state_37_2;
			IL_010a:
				goto __obf_state_37_3;


		}

		public static bool DisposeCurrentBattle(Scene clientScene)
		{
			Scene scene = default;
			CurrentScenesComponent currentScenesComponent = default;
						goto __obf_state_38_default;
			__obf_state_38_2:
				((DisposeObject)(scene)).Dispose();
				((CurrentScenesComponent)(currentScenesComponent)).Scene = (Scene)(null);
				goto IL_0080;
			__obf_state_38_default:
				currentScenesComponent = ((Entity)(clientScene)).GetComponent<CurrentScenesComponent>();
				scene = ((CurrentScenesComponent)(currentScenesComponent)).Scene;
				if (BattleSceneWorkerLifecycle.TryStopBeforeSceneDispose((Scene)(scene)))
				{
					if (scene != null)
					{
						goto __obf_state_38_2;
					}
					goto IL_0080;
				}
				goto __obf_state_38_3;
			__obf_state_38_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_38_1:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0080:
				goto __obf_state_38_1;


		}
	}
}
