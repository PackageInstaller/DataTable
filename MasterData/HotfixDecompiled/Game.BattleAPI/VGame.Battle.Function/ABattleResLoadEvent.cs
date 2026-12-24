namespace VGame.Battle.Function
{
	public abstract class ABattleResLoadEvent : EventWithRes2<Evt_SceneChangeLoadBattle>
	{
		private struct LoadPlan
		{
			public bool Split;

			public bool BackgroundCombatRes;

			public bool DeferCharacterRes;

			public EPreBattleType PreBattleType;

			public EBattleResStage Stage;
		}

		private struct CharacterCollectScratch
		{
			public Evt_SceneChangeLoadBattle Evt;

			public LoadPlan Plan;

			public HashSet<int> PresentIds;

			public Dictionary<int, int> CharacterCnt;

			public HashSet<string> ConfigSet;

			public List<string> RmList;

			public HashSet<string> HurtSeen;

			public List<int> GraphSkills;

			public List<int> LinkIds;

			public List<BattleCharacterLoad> LinkLoads;

			public SkillMgrComponent SkillMgr;

			public BattleResContext ResCtx;

			public PreBattlePresentationAssets PreBattleAssets;

			public int LoadedCount;

			public int SkippedCount;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitTerrainIfNeeded>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_SceneChangeLoadBattle args;

			public ABattleResLoadEvent <>4__this;

			public Scene currentScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ABattleResLoadEvent aBattleResLoadEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 12 : 11);
					ETTask eTTask = default;
					TerrainComponent terrainComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((TerrainComponent)(terrainComponent)).InitTerrainBasic())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0253;
						case 9:
							eTTask = ((ETTask)(((TerrainComponent)(terrainComponent)).InitTerrain())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0199;
						case 1:
							((ETTask)(eTTask)).GetResult();
							Log.Info((string)("SceneChangeLoadBattleEvent Run InitTerrain"));
							goto IL_02a8;
						default:
							num2 = ((num == (1)) ? 5 : 10);
							continue;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0253;
						case 6:
							((ETTask)(eTTask)).GetResult();
							Log.Info((string)("SceneChangeLoadBattleEvent Run InitTerrainBasic"));
							goto IL_02a8;
						case 3:
							((ABattleResLoadEvent)(aBattleResLoadEvent)).OnTerrainSkipped();
							break;
						case 13:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<InitTerrainIfNeeded>d__75*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0199;
						case 7:
							((ABattleResLoadEvent)(aBattleResLoadEvent)).OnTerrainBegin();
							terrainComponent = ((Entity)(currentScene)).GetComponent<TerrainComponent>();
							num2 = (((int)args.Stage == (1)) ? 2 : 9);
							continue;
						case 10:
							if (!args.bOutsideBattle)
							{
								num2 = 0;
								continue;
							}
							goto IL_0171;
						case 0:
							if ((int)args.Stage != 2)
							{
								num2 = 7;
								continue;
							}
							goto IL_0171;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<InitTerrainIfNeeded>d__75*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 8:
							{
								((ABattleResLoadEvent)(aBattleResLoadEvent)).OnTerrainLoaded();
								break;
							}
							IL_02a8:
							num2 = 8;
							continue;
							IL_0171:
							num2 = 3;
							continue;
							IL_0253:
							num2 = 6;
							continue;
							IL_0199:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadCutScene>d__62 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<LoadCutScene>d__62*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0044;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public ABattleResLoadEvent <>4__this;

			public Evt_SceneChangeLoadBattle args;

			private Scene <currentScene>5__2;

			private ETTask <loadSceneTask>5__3;

			private ETTask <loadCutSceneTask>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ABattleResLoadEvent aBattleResLoadEvent = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 5, 
						4 => 4, 
						0 => 19, 
						3 => 17, 
						2 => 14, 
						_ => 3, 
					};
					ETTask eTTask = default;
					GameScene gameScene = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<Run>d__65*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c8;
						case 16:
							Log.Error((string)(ZString.Format((string)("[BattleFlow] TbGameScene 缺少 id={0} 的配置，本次战斗不会加载场景与地形。请检查进战斗时传入的 sceneId"), ((int)((Entity)(<currentScene>5__2)).Id))));
							goto IL_0398;
						case 12:
							((ETTask)(eTTask)).GetResult();
							((ABattleResLoadEvent)(aBattleResLoadEvent)).OnSerializedLoaded();
							((ABattleResLoadEvent)(aBattleResLoadEvent)).SyncLoadingSkills((Scene)(scene));
							eTTask = ((ETTask)(((ABattleResLoadEvent)(aBattleResLoadEvent)).InitTerrainIfNeeded((Scene)(<currentScene>5__2), (args)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0143;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b6;
						case 13:
							((ETTask)(eTTask)).GetResult();
							((ABattleResLoadEvent)(aBattleResLoadEvent)).OnPreInstantiateLoaded();
							eTTask = ((ETTask)(((ABattleResLoadEvent)(aBattleResLoadEvent)).WaitSerializedLoads())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_014f;
						case 18:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<Run>d__65*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<Run>d__65*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(<loadCutSceneTask>5__4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0562;
						case 7:
							gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(<currentScene>5__2)).Id));
							num2 = ((gameScene != null) ? 9 : 16);
							continue;
						default:
							Log.Info((string)("SceneChangeLoadBattleEvent Run"));
							<currentScene>5__2 = ((Scene)(scene)).CurrentScene();
							((ABattleResLoadEvent)(aBattleResLoadEvent)).OnRunBegin((Scene)(scene), (args));
							if (!args.bOutsideBattle)
							{
								num2 = 20;
								continue;
							}
							goto IL_0137;
						case 11:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(<loadSceneTask>5__3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01b6;
						case 9:
							<loadSceneTask>5__3 = ((ABattleResLoadEvent)(aBattleResLoadEvent)).LoadScene((Scene)(scene), (GameScene)(gameScene), (args));
							<loadCutSceneTask>5__4 = ((ABattleResLoadEvent)(aBattleResLoadEvent)).LoadCutScene((Scene)(scene), (args));
							if ((int)args.Stage == 2)
							{
								num2 = 22;
								continue;
							}
							goto IL_044b;
						case 6:
							((ABattleResLoadEvent)(aBattleResLoadEvent)).OnSceneAudio((Scene)(scene), (GameScene)(gameScene), (args));
							eTTask = ((ETTask)(((ABattleResLoadEvent)(aBattleResLoadEvent)).WaitPreInstantiate())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_04c8;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<Run>d__65*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 22:
							((TerrainComponent)(((Entity)(<currentScene>5__2)).GetComponent<TerrainComponent>())).SetupTerrainForBattle();
							Log.Info((string)("SceneChangeLoadBattleEvent Run SetupTerrainForBattle"));
							goto IL_044b;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0562;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014f;
						case 2:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<Run>d__65*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 20:
							ABattleResLoadEvent.ApplySimulatePreBattle((Scene)(scene), (BattleStateComponent)(((Entity)(<currentScene>5__2)).GetComponent<BattleStateComponent>()));
							goto IL_0137;
						case 21:
							((ETTask)(eTTask)).GetResult();
							ABattleResLoadEvent.ReleaseEventLists((args));
							((ABattleResLoadEvent)(aBattleResLoadEvent)).ResetSessionScratch();
							<loadSceneTask>5__3 = null;
							<loadCutSceneTask>5__4 = null;
							goto IL_0398;
						case 1:
							{
								Log.Info((string)("SceneChangeLoadBattleEvent Run Finish"));
								break;
							}
							IL_01b6:
							num2 = 0;
							continue;
							IL_044b:
							num2 = 6;
							continue;
							IL_0143:
							num2 = 11;
							continue;
							IL_0137:
							num2 = 7;
							continue;
							IL_0398:
							num2 = 1;
							continue;
							IL_0562:
							num2 = 21;
							continue;
							IL_04c8:
							num2 = 13;
							continue;
							IL_014f:
							num2 = 12;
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
					<currentScene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<currentScene>5__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitPreInstantiate>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ABattleResLoadEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ABattleResLoadEvent aBattleResLoadEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (aBattleResLoadEvent._PreInstantiateTask != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0058;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 0:
							eTTask = ((ETTask)(aBattleResLoadEvent._PreInstantiateTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_010b;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<WaitPreInstantiate>d__67*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0058;
						case 5:
							{
								Log.Info((string)("SceneChangeLoadBattleEvent Run _PreInstantiateTask"));
								break;
							}
							IL_0058:
							num2 = 5;
							continue;
							IL_010b:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitSerializedLoads>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ABattleResLoadEvent <>4__this;

			private object <>u__1;

			private int <i>5__2;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ABattleResLoadEvent aBattleResLoadEvent = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 4, 
						0 => 23, 
						1 => 16, 
						3 => 10, 
						_ => 17, 
					};
					BattleCharacterLoad battleCharacterLoad = default;
					int num3 = default;
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							battleCharacterLoad = aBattleResLoadEvent._ensuredLoads[num3];
							if (battleCharacterLoad != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_01cf;
						case 25:
							battleCharacterLoad.Ready = (byte)(1) != 0;
							goto IL_01cf;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<WaitSerializedLoads>d__68*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 18:
							num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_00ca;
						case 12:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0456;
						case 5:
							eTTask = ((ETTask)(aBattleResLoadEvent._serializedBytesTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_039e;
						case 21:
							((ETTask)(eTTask)).GetResult();
							goto IL_04f2;
						case 24:
							<i>5__2 = 0;
							goto IL_0155;
						case 20:
							((ETTask)(eTTask)).GetResult();
							goto IL_03f4;
						case 6:
							num2 = ((num3 >= aBattleResLoadEvent._ensuredLoads.Count) ? 14 : 0);
							continue;
						case 1:
							taskAwaiter.GetResult();
							((BattleGraphPreload)(aBattleResLoadEvent._graphPreload)).PushToCache((UnitComponent)(aBattleResLoadEvent._sceneUnitComponent));
							num3 = 0;
							goto IL_00ca;
						case 19:
						{
							int num4 = <i>5__2;
							<i>5__2 = num4 + (1);
							goto IL_0155;
						}
						case 3:
							num = (<>1__state = 3);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref *(ABattleResLoadEvent.<WaitSerializedLoads>d__68*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 11:
							if (aBattleResLoadEvent._serializedAssetTask != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_03f4;
						case 15:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<WaitSerializedLoads>d__68*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0456;
						case 8:
							eTTask2 = aBattleResLoadEvent._characterLoadTasks[<i>5__2];
							if (eTTask2 != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_04da;
						default:
							if (aBattleResLoadEvent._serializedBytesTask != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_04f2;
						case 26:
							taskAwaiter = DeserializeJobThread.WaitForComplete().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_04c2;
						case 22:
							num2 = ((<i>5__2 >= aBattleResLoadEvent._characterLoadTasks.Count) ? 26 : 8);
							continue;
						case 10:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_04c2;
						case 13:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(ABattleResLoadEvent.<WaitSerializedLoads>d__68*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e2;
						case 9:
							eTTask = ((ETTask)(aBattleResLoadEvent._serializedAssetTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_00e2;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_039e;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_04da;
						case 14:
							{
								Log.Info((string)("SceneChangeLoadBattleEvent Run DeserializeJobThread"));
								break;
							}
							IL_00e2:
							num2 = 20;
							continue;
							IL_039e:
							num2 = 21;
							continue;
							IL_01cf:
							num2 = 18;
							continue;
							IL_04c2:
							num2 = 1;
							continue;
							IL_0456:
							num2 = 2;
							continue;
							IL_04da:
							num2 = 19;
							continue;
							IL_00ca:
							num2 = 6;
							continue;
							IL_03f4:
							num2 = 24;
							continue;
							IL_0155:
							num2 = 22;
							continue;
							IL_04f2:
							num2 = 11;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected UnitComponent _sceneUnitComponent;

		private ALoader _serializedLoader;

		private readonly BattleGraphPreload _graphPreload = new BattleGraphPreload();

		private ETTask _serializedBytesTask;

		private ETTask _serializedAssetTask;

		protected ETTask _PreInstantiateTask;

		private Dictionary<string, RMDependency> _rmPath2Data = new Dictionary<string, RMDependency>();

		private Dictionary<string, FSMLoadingData> _fsmPath2Data = new Dictionary<string, FSMLoadingData>();

		private Dictionary<string, int> _skillPath2Count = new Dictionary<string, int>();

		private bool _deferCutscenes;

		protected bool _deferTurnResCommons;

		private readonly List<ETTask> _characterLoadTasks = new List<ETTask>();

		private readonly List<BattleCharacterLoad> _ensuredLoads = new List<BattleCharacterLoad>();

		private readonly List<BattleResSink> _ensuredSinks = new List<BattleResSink>();

		private readonly List<string> _sharedRmPaths = new List<string>();

		protected override bool IsEventLoaderPinned => (byte)(1) != 0;

		protected virtual bool IsEffectPreloadDisabled => (byte)(1) != 0;

		private void ResetSessionScratch()
		{
			((BattleGraphPreload)(_graphPreload)).Clear();
			_sceneUnitComponent = null;
			_serializedLoader = null;
			_serializedBytesTask = null;
			_serializedAssetTask = null;
			_PreInstantiateTask = null;
			_rmPath2Data.Clear();
			_fsmPath2Data.Clear();
			_skillPath2Count.Clear();
			_characterLoadTasks.Clear();
			_ensuredLoads.Clear();
			_ensuredSinks.Clear();
			_sharedRmPaths.Clear();
		}

		protected unsafe override void Init(Scene scene, ref Evt_SceneChangeLoadBattle a)
		{
			Log.Info((string)("SceneChangeLoadBattleEvent Init"));
			((EventWithRes<Evt_SceneChangeLoadBattle>)(this)).Init((Scene)(scene), ref *(Evt_SceneChangeLoadBattle*)((UIntPtr)Unsafe.AsPointer(ref a)));
			((ABattleResLoadEvent)(this)).ResetSessionScratch();
			a.FsmList = ListPool<FSMLoadingData>.Get();
			a.CharacterIdList = ListPool<int>.Get();
			a.PSkillList = ListPool<int>.Get();
			a.MacroList = ListPool<int>.Get();
			a.RefTimelineList = ListPool<string>.Get();
			a.SkillList = ListPool<int>.Get();
			a.AnimDatas = ListPool<string>.Get();
			a.AnimBlends = ListPool<string>.Get();
			a.AnimMetas = ListPool<string>.Get();
			a.EffectJsons = ListPool<string>.Get();
			a.Dependencies = ListPool<RMDependency>.Get();
			a.ListRes = HashSetPool<string>.Get();
			a.ListDependencyRes = HashSetPool<string>.Get();
			a.HurtEffects = ListPool<string>.Get();
			a.Cutscenes = HashSetPool<string>.Get();
			a.RealCharacterIdList = ListPool<int>.Get();
			((ABattleResLoadEvent)(this)).OnInitView((Scene)(scene), ref *(Evt_SceneChangeLoadBattle*)((UIntPtr)Unsafe.AsPointer(ref a)));
		}

		protected virtual void OnInitView(Scene scene, ref Evt_SceneChangeLoadBattle a)
		{
		}

		protected unsafe bool CheckSameTeam(List<int> teamMembers, int[] checkTarget)
		{
			int num = 0;
			HashSet<int> hashSet = default;
			int[] array = default;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			int num6 = default;
			int num2 = default;
			int[] array2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((teamMembers.Count < checkTarget.Length) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
				{
					PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
					try
					{
						num = 7;
						while (true)
						{
							switch (num)
							{
							default:
								array = checkTarget;
								num4 = 0;
								goto IL_02b7;
							case 4:
								num3 = array[num4];
								if (num3 != -1)
								{
									num = 1;
									break;
								}
								goto IL_02e9;
							case 1:
								if (!((HashSet<int>)(hashSet)).Contains((num3)))
								{
									num = 8;
									break;
								}
								goto IL_02e9;
							case 6:
								num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0091;
							case 8:
								num6 = ExprUtility.Multiply((-1691519837), (0));
								num2 = ExprUtility.Multiply((-1691519837), (0));
								array2 = checkTarget;
								num5 = 0;
								goto IL_0091;
							case 3:
								if (array2[num5] == num3)
								{
									num = 0;
									break;
								}
								goto IL_018c;
							case 0:
								num6 += 1;
								goto IL_018c;
							case 5:
								num = ((num5 >= array2.Length) ? 2 : 3);
								break;
							case 2:
								{
									List<int>.Enumerator enumerator = teamMembers.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01ed:
											num = 2;
											while (true)
											{
												switch (num)
												{
												default:
													if (enumerator.Current == num3)
													{
														num = 0;
														continue;
													}
													break;
												case 2:
													if (!enumerator.MoveNext())
													{
														goto end_IL_01cb;
													}
													num = 1;
													continue;
												case 0:
													num2 += 1;
													break;
												}
												goto IL_01ed;
												continue;
												end_IL_01cb:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 4;
									goto IL_025e;
								}
								IL_02b7:
								num = 5;
								goto IL_025e;
								IL_025e:
								while (true)
								{
									switch (num)
									{
									case 5:
										break;
									case 1:
										return (byte)(0) != 0;
									case 3:
										goto end_IL_025e;
									case 2:
										goto IL_02d9;
									default:
										goto IL_02f5;
									case 0:
										return (byte)(1) != 0;
									}
									if (num4 >= array.Length)
									{
										num = 0;
										continue;
									}
									goto IL_0131;
									IL_02f5:
									num = ((num2 < num6) ? 1 : 2);
									continue;
									end_IL_025e:
									break;
								}
								num4 += 1;
								goto IL_02b7;
								IL_02d9:
								((HashSet<int>)(hashSet)).Add((num3));
								goto IL_02e9;
								IL_018c:
								num = 6;
								break;
								IL_0091:
								num = 5;
								break;
								IL_02e9:
								num = 3;
								goto IL_025e;
								IL_0131:
								num = 4;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		protected unsafe override void GetDependentRes(Scene scene, Evt_SceneChangeLoadBattle evt, List<string> lstRes)
		{
			int num = 2;
			int num2 = default;
			HashSet<string> hashSet = default;
			BattleStateComponent battleStateComponent = default;
			object obj2 = default;
			LoadPlan loadPlan = default;
			GameScene gameScene = default;
			BattleSetupData battleSetupData3 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					((EventWithRes<Evt_SceneChangeLoadBattle>)(this)).GetDependentRes((Scene)(scene), (evt), (List<string>)(lstRes));
					Log.Info((string)("SceneChangeLoadBattleEvent GetDependentRes"));
					num = (BattleEntryRequest.Current.DeferCharacterRes ? 1 : 0);
					break;
				case 0:
					num3 = 0;
					goto IL_0099;
				case 1:
					num3 = (((evt.PreloadBackupPresentation ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0099;
				case 3:
					{
						bool flag = (byte)num2 != 0;
						Scene scene2 = ((Scene)(scene)).CurrentScene();
						_deferCutscenes = ((ABattleResLoadEvent)(this)).DeferCutscenes((Scene)(scene2), (evt));
						_deferTurnResCommons = ((ABattleResLoadEvent)(this)).DeferTurnResCommons((Scene)(scene2), (evt));
						PooledObject<HashSet<string>> pooledObject = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
						try
						{
							num = 3;
							while (true)
							{
								BattleSetupData battleSetupData;
								object obj;
								switch (num)
								{
								case 7:
									battleStateComponent = (BattleStateComponent)obj2;
									loadPlan = ((ABattleResLoadEvent)(this)).ResolveLoadPlan((Scene)(scene), (evt), (GameScene)(gameScene), ((flag ? ((byte)1) : ((byte)0))) != 0, (BattleStateComponent)(battleStateComponent));
									if (gameScene != null)
									{
										num = 0;
										break;
									}
									goto IL_01f0;
								case 0:
									if (evt.bOutsideBattle)
									{
										battleSetupData = evt.PreviewSetup;
										goto IL_0252;
									}
									num = 5;
									break;
								case 6:
								{
									BattleSetupData battleSetupData2 = battleSetupData3;
									((ABattleResLoadEvent)(this)).CollectBattleResources((Scene)(scene), (evt), (BattleSetupData)(battleSetupData2), (loadPlan), (HashSet<string>)(hashSet));
									((ABattleResLoadEvent)(this)).StartSerializedLoads((Scene)(scene), (evt));
									_PreInstantiateTask = ((ABattleResLoadEvent)(this)).SchedulePreInstantiateLoads((evt));
									if (!_deferCutscenes)
									{
										num = 2;
										break;
									}
									goto IL_01f0;
								}
								case 1:
									obj = ((Entity)(scene2)).GetComponent<BattleStateComponent>();
									goto IL_0244;
								default:
									gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(scene2)).Id));
									if (evt.bOutsideBattle)
									{
										obj = null;
										goto IL_0244;
									}
									num = 1;
									break;
								case 5:
									battleSetupData = ((BattleStateComponent)(battleStateComponent)).Setup;
									goto IL_0252;
								case 2:
									lstRes.AddRange(evt.Cutscenes);
									goto IL_01f0;
								case 4:
									{
										lstRes.AddRange(hashSet);
										lstRes.AddRange(evt.ListDependencyRes);
										return;
									}
									IL_01f0:
									num = 4;
									break;
									IL_0244:
									obj2 = obj;
									num = 7;
									break;
									IL_0252:
									battleSetupData3 = battleSetupData;
									num = 6;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0099:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}

		private LoadPlan ResolveLoadPlan(Scene scene, Evt_SceneChangeLoadBattle evt, GameScene sceneConf, bool deferCharacterRes, BattleStateComponent battleStateComp)
		{
			int num = 2;
			ref LoadPlan reference2 = default;
			long num3 = default;
			LoadPlan result = default;
			Scene scene3 = default;
			ref LoadPlan reference5 = default;
			ref LoadPlan reference4 = default;
			int backgroundCombatRes = default;
			ref LoadPlan reference7 = default;
			ref LoadPlan reference9 = default;
			int split = default;
			long num6 = default;
			while (true)
			{
				ref LoadPlan reference;
				long num5;
				ref LoadPlan reference3;
				int num2;
				ref LoadPlan reference6;
				int num4;
				switch (num)
				{
				case 4:
					reference = ref reference2;
					if (!((BattleStateComponent)(battleStateComp)).IsSimulateMode())
					{
						reference2 = ref reference;
						num = 10;
						continue;
					}
					goto IL_03ea;
				case 21:
					BattleCharacterLoadsSystem.Reset((((byte)(0))) != 0, (num3));
					result.Split = (byte)(0) != 0;
					result.BackgroundCombatRes = (byte)(0) != 0;
					goto IL_00de;
				case 7:
					if ((int)evt.Stage != 2)
					{
						num = 1;
						continue;
					}
					break;
				default:
					result = new LoadPlan
					{
						DeferCharacterRes = deferCharacterRes,
						PreBattleType = (EPreBattleType)(0),
						Stage = evt.Stage
					};
					num = (((int)evt.Stage == 2) ? 16 : 20);
					continue;
				case 15:
					num5 = ((Entity)(scene3)).InstanceId;
					goto IL_0359;
				case 3:
					reference3 = ref reference5;
					num2 = ((result.PreBattleType == (EPreBattleType)2) ? 1 : 0);
					goto IL_03f7;
				case 11:
					reference4.BackgroundCombatRes = (byte)backgroundCombatRes != 0;
					BattleCharacterLoadsSystem.Reset(((result.Split ? ((byte)1) : ((byte)0))) != 0, (num3));
					goto IL_00de;
				case 18:
					reference3 = ref reference2;
					num2 = 0;
					goto IL_03f7;
				case 16:
					result.Split = BattleCharacterLoads.Split;
					result.BackgroundCombatRes = BattleCharacterLoads.BackgroundCombatRes;
					goto IL_0082;
				case 22:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0359;
				case 12:
					if (deferCharacterRes)
					{
						reference7 = ref result;
						num = 13;
					}
					else
					{
						reference7 = ref result;
						num = 19;
					}
					continue;
				case 0:
					reference9.Split = (byte)split != 0;
					reference = ref result;
					if (result.Split)
					{
						reference2 = ref reference;
						num = 6;
						continue;
					}
					goto IL_03ea;
				case 17:
					num3 = num6;
					result.PreBattleType = ABattleResLoadEvent.PreBattleTypeOf((Scene)(scene));
					num = ((sceneConf != null) ? 12 : 21);
					continue;
				case 19:
					reference6 = ref reference7;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0380;
				case 6:
					reference = ref reference2;
					if ((int)evt.Stage != (1))
					{
						reference2 = ref reference;
						num = 5;
						continue;
					}
					goto IL_03ea;
				case 8:
					reference = ref reference2;
					if (!((BattleStateComponent)(battleStateComp)).IsRecordMode)
					{
						reference2 = ref reference;
						num = 4;
						continue;
					}
					goto IL_03ea;
				case 10:
				{
					ref LoadPlan reference8 = ref reference2;
					if (result.PreBattleType != (EPreBattleType)(1))
					{
						reference5 = ref reference8;
						num = 3;
					}
					else
					{
						reference5 = ref reference8;
						num = 14;
					}
					continue;
				}
				case 14:
					reference3 = ref reference5;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03f7;
				case 13:
					reference6 = ref reference7;
					num4 = (((evt.bOutsideBattle ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0380;
				case 1:
					((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Clear();
					break;
				case 20:
				{
					Scene scene2 = ((Scene)(scene)).CurrentScene();
					if (scene2 == null)
					{
						scene3 = scene2;
						num = 22;
					}
					else
					{
						scene3 = scene2;
						num = 15;
					}
					continue;
				}
				case 5:
					reference = ref reference2;
					if (!((BattleStateComponent)(battleStateComp)).IsPvp())
					{
						reference2 = ref reference;
						num = 8;
						continue;
					}
					goto IL_03ea;
				case 9:
					{
						BattleCharacterLoads.BackgroundCombatRes = result.BackgroundCombatRes;
						goto IL_0082;
					}
					IL_03f7:
					backgroundCombatRes = num2;
					reference4 = ref reference3;
					num = 11;
					continue;
					IL_0359:
					num6 = num5;
					num = 17;
					continue;
					IL_0380:
					split = num4;
					reference9 = ref reference6;
					num = 0;
					continue;
					IL_00de:
					num = 9;
					continue;
					IL_03ea:
					reference2 = ref reference;
					num = 18;
					continue;
					IL_0082:
					num = 7;
					continue;
				}
				break;
			}
			return result;
		}

		private unsafe void CollectBattleResources(Scene scene, Evt_SceneChangeLoadBattle evt, BattleSetupData setup, LoadPlan plan, HashSet<string> configSet)
		{
			switch (0)
			{
			default:
			{
				TeamPresetComponent teamPresetComponent = ((Entity)(scene)).GetComponent<TeamPresetComponent>();
				List<List<int>> list = default;
				PooledObject<List<List<int>>> pooledObject = ListPool<List<int>>.Get(out *(List<List<int>>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						List<int> item = default;
						PooledObject<List<int>> pooledObject2 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&item)));
						try
						{
							switch (0)
							{
							default:
							{
								List<int> item2 = default;
								PooledObject<List<int>> pooledObject3 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&item2)));
								try
								{
									switch (0)
									{
									default:
									{
										list.Add(item);
										list.Add(item2);
										Dictionary<int, List<int>> dictionary = default;
										PooledObject<Dictionary<int, List<int>>> pooledObject4 = DictionaryPool<int, List<int>>.Get(out *(Dictionary<int, List<int>>*)((UIntPtr)(&dictionary)));
										try
										{
											switch (0)
											{
											default:
											{
												BattleBuildConf[] array = new BattleBuildConf[2];
												array[0] = new BattleBuildConf();
												array[ExprUtility.Xor((-2097817526), (-2097817525))] = new BattleBuildConf();
												BattleBuildConf[] array2 = array;
												Dictionary<int, int> dictionary2 = default;
												PooledObject<Dictionary<int, int>> pooledObject5 = DictionaryPool<int, int>.Get(out *(Dictionary<int, int>*)((UIntPtr)(&dictionary2)));
												try
												{
													switch (0)
													{
													default:
													{
														HashSet<int> hashSet = default;
														PooledObject<HashSet<int>> pooledObject6 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
														try
														{
															switch (0)
															{
															default:
															{
																List<int> list2 = default;
																PooledObject<List<int>> pooledObject7 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list2)));
																try
																{
																	int num2 = default;
																																		goto __obf_state_0_default;
																	__obf_state_0_3:
																		if (num2 == 2)
																		{
																			goto __obf_state_0_0;
																		}
																		goto IL_01bd;
																	__obf_state_0_default:
																		num2 = ((ABattleResLoadEvent)(this)).CollectRoster((TeamPresetComponent)(teamPresetComponent), (BattleSetupData)(setup), (evt), (plan), (List<List<int>>)(list), (array2), (Dictionary<int, int>)(dictionary2), (HashSet<int>)(hashSet), (Dictionary<int, List<int>>)(dictionary));
																		if ((int)evt.Stage != ExprUtility.Xor((-2097817526), (-2097817525)))
																		{
																			goto __obf_state_0_3;
																		}
																		goto IL_01bd;
																	__obf_state_0_0:
																		((ABattleResLoadEvent)(this)).CollectSharedSkills((evt), (BattleSetupData)(setup), (plan), (List<List<int>>)(list), (array2), (HashSet<int>)(hashSet), (Dictionary<int, List<int>>)(dictionary), (List<int>)(list2), (HashSet<string>)(configSet));
																		goto IL_01bd;
																	__obf_state_0_2:
																		{
																			((ABattleResLoadEvent)(this)).StoreResContext((List<int>)(list2), (Dictionary<int, List<int>>)(dictionary));
																			evt.CharacterIdList.Add(ExprUtility.Multiply((-1691519837), (0)));
																			((ABattleResLoadEvent)(this)).CollectCharacterResources((Scene)(scene), (evt), (plan), (Dictionary<int, int>)(dictionary2), (HashSet<int>)(hashSet), (HashSet<string>)(configSet));
																			return;
																		}
																	IL_01bd:
																		goto __obf_state_0_2;


																}
																finally
																{
																	switch (0)
																	{
																	default:
																		((IDisposable)pooledObject7/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
																}
															}
															}
														}
														finally
														{
															switch (0)
															{
															default:
																((IDisposable)pooledObject6/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
													}
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)pooledObject5/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
											}
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)pooledObject4/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe int CollectRoster(TeamPresetComponent preSetSys, BattleSetupData setup, Evt_SceneChangeLoadBattle evt, LoadPlan plan, List<List<int>> teamList, BattleBuildConf[] buildConfList, Dictionary<int, int> characterCnt, HashSet<int> presentCharacterIds, Dictionary<int, List<int>> otherSkillDic)
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				List<(int, bool, TeamSaveData, TeamExtraBuildData)>.Enumerator enumerator = ((BattleSetupData)(setup)).TeamDatas.GetEnumerator();
				int num2;
				try
				{
					(int, bool, TeamSaveData, TeamExtraBuildData) current = default;
					while (true)
					{
						IL_0087:
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_004c;
								}
								num2 = 0;
								continue;
							default:
								current = enumerator.Current;
								if (num < 2)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_004c;
							case 1:
								break;
							}
							((TeamPresetComponent)(preSetSys)).Build((BattleBuildConf)(buildConfList[num]), (TeamSaveData)(current.Item3), (BoardData)(null), (TeamExtraBuildData)(current.Item4), (List<ChessBuildResult>)(null));
							num += 1;
							goto IL_0087;
							continue;
							end_IL_004c:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num2 = 10;
				int num9 = default;
				List<int> list2 = default;
				int num8 = default;
				int num7 = default;
				List<int> list = default;
				int num4 = default;
				int num3 = default;
				int num5 = default;
				while (true)
				{
					switch (num2)
					{
					case 0:
						num2 = ((num9 >= list2.Count) ? 14 : 11);
						continue;
					case 6:
						if (!plan.DeferCharacterRes)
						{
							break;
						}
						goto IL_019b;
					case 14:
						num8 += 1;
						goto IL_031a;
					case 1:
						if (!plan.Split)
						{
							num2 = 6;
							continue;
						}
						goto IL_019b;
					case 4:
						((BattleBuildConf)(buildConfList[num8])).GetAllCharactersInBattleConf((List<int>)(teamList[num8]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
						list2 = teamList[num8];
						num9 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0165;
					case 8:
						num2 = ((num8 >= teamList.Count) ? 1 : 4);
						continue;
					case 11:
						num7 = list2[num9];
						num2 = (evt.CharacterIdList.Contains(num7) ? 2 : 9);
						continue;
					case 13:
						num9 += 1;
						goto IL_0165;
					case 2:
						if (!plan.Split)
						{
							num2 = 12;
							continue;
						}
						goto IL_01ba;
					case 7:
						otherSkillDic[num7] = new List<int>();
						goto IL_01ba;
					default:
						characterCnt[0] = ExprUtility.Xor((-2097817526), (-2097817525));
						num8 = 0;
						goto IL_031a;
					case 9:
						evt.CharacterIdList.Add(num7);
						if (!plan.Split)
						{
							num2 = 3;
							continue;
						}
						goto IL_016e;
					case 3:
						characterCnt[num7] = 1;
						goto IL_016e;
					case 12:
					{
						int num6 = num7;
						int key = characterCnt[num6];
						characterCnt[num6] = key + (1);
						goto IL_01ba;
					}
					case 5:
						{
							PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
							try
							{
								num2 = 8;
								while (true)
								{
									switch (num2)
									{
									case 0:
										num2 = ((num4 >= list.Count) ? 4 : 9);
										continue;
									case 5:
										list.Clear();
										((BattleBuildConf)(buildConfList[num3])).GetAllCharactersInBattleConf((List<int>)(list), (((byte)(1))) != 0, (((byte)(0))) != 0);
										num4 = 0;
										goto IL_04c2;
									case 2:
										num2 = ((!characterCnt.ContainsKey(num5)) ? 7 : 1);
										continue;
									case 9:
										num5 = list[num4];
										((HashSet<int>)(presentCharacterIds)).Add((num5));
										if (plan.Split)
										{
											num2 = 2;
											continue;
										}
										goto IL_054c;
									case 7:
										characterCnt[num5] = 1;
										goto IL_054c;
									case 3:
										num4 = ExprUtility.Add((num4), (1));
										goto IL_04c2;
									case 4:
										num3 = ExprUtility.Add((num3), (1));
										goto IL_0451;
									case 1:
									{
										int key = num5;
										int num6 = characterCnt[key];
										characterCnt[key] = num6 + (1);
										goto IL_054c;
									}
									default:
										num3 = 0;
										goto IL_0451;
									case 6:
										{
											if (num3 < buildConfList.Length)
											{
												num2 = 5;
												continue;
											}
											break;
										}
										IL_0451:
										num2 = 6;
										continue;
										IL_054c:
										num2 = 3;
										continue;
										IL_04c2:
										num2 = 0;
										continue;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						IL_016e:
						num2 = 7;
						continue;
						IL_01ba:
						num2 = 13;
						continue;
						IL_031a:
						num2 = 8;
						continue;
						IL_019b:
						num2 = 5;
						continue;
						IL_0165:
						num2 = 0;
						continue;
					}
					break;
				}
				return num;
			}
			}
		}

		private unsafe void CollectSharedSkills(Evt_SceneChangeLoadBattle evt, BattleSetupData setup, LoadPlan plan, List<List<int>> teamList, BattleBuildConf[] buildConfList, HashSet<int> presentCharacterIds, Dictionary<int, List<int>> otherSkillDic, List<int> BonusSceneSkills, HashSet<string> configSet)
		{
			int num = 0;
			int num2 = default;
			int current = default;
			OneCharacterResourceMapping oneCharacterResourceMapping = default;
			int current3 = default;
			CBonusScene current4 = default;
			int num4 = default;
			CFakeSpt current5 = default;
			int num6 = default;
			int num11 = default;
			BattleBuildConf[] array = default;
			HashSet<int> hashSet = default;
			OnePSkillResourceMapping onePSkillResourceMapping = default;
			int current6 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a5;
				case 1:
					{
						List<int>.Enumerator enumerator = teamList[ExprUtility.Subtract((1), (num2))].GetEnumerator();
						try
						{
							while (true)
							{
								IL_022d:
								num = 0;
								while (true)
								{
									List<int>.Enumerator enumerator2;
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_020e;
										}
										num = 1;
										while (true)
										{
											switch (num)
											{
											default:
												current = enumerator.Current;
												oneCharacterResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetCharacterResourceMapping((current));
												if (oneCharacterResourceMapping != null)
												{
													goto IL_0082;
												}
												goto end_IL_0071;
											case 0:
												break;
											}
											goto IL_00be;
											IL_0082:
											num = 0;
											continue;
											end_IL_0071:
											break;
										}
										goto IL_0236;
									default:
										{
											Log.Error((string)(ZString.Format((string)("角色依赖缺少 id：{0}"), (current))));
											break;
										}
										IL_00be:
										enumerator2 = oneCharacterResourceMapping.allResPatch.enemySkillGraphs.GetEnumerator();
										try
										{
											while (true)
											{
												switch (0)
												{
												default:
												{
													if (!enumerator2.MoveNext())
													{
														break;
													}
													switch (0)
													{
													}
													int current2 = enumerator2.Current;
													List<int>.Enumerator enumerator3 = teamList[num2].GetEnumerator();
													try
													{
														while (true)
														{
															IL_013d:
															num = 1;
															while (true)
															{
																switch (num)
																{
																case 0:
																	otherSkillDic[current3].Add(current2);
																	break;
																default:
																	current3 = enumerator3.Current;
																	if (!otherSkillDic[current3].Contains(current2))
																	{
																		num = 0;
																		continue;
																	}
																	break;
																case 1:
																	if (!enumerator3.MoveNext())
																	{
																		goto end_IL_0116;
																	}
																	num = 2;
																	continue;
																}
																goto IL_013d;
																continue;
																end_IL_0116:
																break;
															}
															break;
														}
													}
													finally
													{
														switch (0)
														{
														default:
															((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													continue;
												}
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									goto IL_022d;
									IL_0236:
									num = 1;
									continue;
									end_IL_020e:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						goto IL_0290;
					}
					IL_02c4:
					num2 += 1;
					goto IL_02a5;
					IL_02a5:
					num = 1;
					goto IL_0290;
					IL_0290:
					while (true)
					{
						switch (num)
						{
						case 1:
							if (num2 >= 2)
							{
								goto IL_02d4;
							}
							goto end_IL_0290;
						case 2:
						{
							List<CBonusScene>.Enumerator enumerator4 = ((TbBonusScene)(((Tables)(CfgManager.tables)).TbBonusScene)).DataList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_050c:
									num = 5;
									while (true)
									{
										int num3;
										switch (num)
										{
										case 4:
											num3 = 1;
											goto IL_054d;
										case 1:
											num = (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[1]), (((CBonusScene)(current4)).SelfTeam)) ? 9 : 6);
											continue;
										case 8:
											if (Array.IndexOf(((CBonusScene)(current4)).BattleIDList, ((BattleSetupData)(setup)).BattleId) < 0)
											{
												break;
											}
											goto IL_0426;
										case 5:
											if (!enumerator4.MoveNext())
											{
												goto end_IL_030e;
											}
											num = 0;
											continue;
										case 2:
											BonusSceneSkills.Add(((CBonusScene)(current4)).SkillID);
											break;
										case 9:
											num3 = (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[0]), (((CBonusScene)(current4)).EnemyTeam)) ? 1 : 0);
											goto IL_054d;
										case 11:
											if (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[ExprUtility.Xor((-2097817526), (-2097817525))]), (((CBonusScene)(current4)).EnemyTeam)))
											{
												num = 4;
												continue;
											}
											goto IL_03dc;
										default:
											current4 = enumerator4.Current;
											if (!BonusSceneSkills.Contains(((CBonusScene)(current4)).SkillID))
											{
												num = 3;
												continue;
											}
											break;
										case 10:
											if (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[0]), (((CBonusScene)(current4)).SelfTeam)))
											{
												num = 11;
												continue;
											}
											goto IL_03dc;
										case 3:
											if (((CBonusScene)(current4)).BCheckBattleID)
											{
												num = 8;
												continue;
											}
											goto IL_0426;
										case 7:
											if (num4 != 0)
											{
												num = 2;
												continue;
											}
											break;
										case 6:
											{
												num3 = 0;
												goto IL_054d;
											}
											IL_054d:
											num4 = num3;
											num = 7;
											continue;
											IL_0426:
											num = 10;
											continue;
											IL_03dc:
											num = 1;
											continue;
										}
										goto IL_050c;
										continue;
										end_IL_030e:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							switch (0)
							{
							default:
							{
								List<CFakeSpt>.Enumerator enumerator5 = ((TbFakeSpt)(((Tables)(CfgManager.tables)).TbFakeSpt)).DataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0647:
										num = 5;
										while (true)
										{
											int num5;
											switch (num)
											{
											default:
												current5 = enumerator5.Current;
												if (Array.IndexOf(((CFakeSpt)(current5)).DungeonId, ((BattleSetupData)(setup)).BattleId) >= ExprUtility.Multiply((-1691519837), (0)))
												{
													num = 3;
													continue;
												}
												break;
											case 8:
												if (num6 != 0)
												{
													num = 7;
													continue;
												}
												break;
											case 2:
												num = (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[1]), (((CFakeSpt)(current5)).SelfTeam)) ? 6 : 4);
												continue;
											case 9:
												num5 = 1;
												goto IL_07d8;
											case 6:
												num5 = (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[0]), (((CFakeSpt)(current5)).EnemyTeam)) ? 1 : 0);
												goto IL_07d8;
											case 5:
												if (!enumerator5.MoveNext())
												{
													goto end_IL_05d6;
												}
												num = 0;
												continue;
											case 3:
												if (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[0]), (((CFakeSpt)(current5)).SelfTeam)))
												{
													num = 1;
													continue;
												}
												goto IL_067a;
											case 4:
												num5 = 0;
												goto IL_07d8;
											case 7:
												((HashSet<string>)(configSet)).Add((string)(PathUtil.GetFakeSptPath((string)(((CFakeSpt)(current5)).FileName))));
												break;
											case 1:
												{
													if (((ABattleResLoadEvent)(this)).CheckSameTeam((List<int>)(teamList[1]), (((CFakeSpt)(current5)).EnemyTeam)))
													{
														num = 9;
														continue;
													}
													goto IL_067a;
												}
												IL_067a:
												num = 2;
												continue;
												IL_07d8:
												num6 = num5;
												num = 8;
												continue;
											}
											goto IL_0647;
											continue;
											end_IL_05d6:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										num = ((num11 >= array.Length) ? 1 : 3);
										break;
									default:
										array = buildConfList;
										num11 = 0;
										goto IL_083c;
									case 3:
										((BattleBuildConf)(array[num11])).GetAllPSkillGraphPathInBattleConf((List<int>)(evt.PSkillList), (((byte)(0))) != 0);
										num11 += ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_083c;
									case 1:
										{
											((BattleSetupData)(setup)).GetScenePskillGraphPathList((List<int>)(evt.PSkillList), (((byte)(0))) != 0);
											int num7 = 0;
											PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
											try
											{
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 1:
													{
														int num8 = evt.PSkillList[num7];
														onePSkillResourceMapping = ((CharacterResourceMapping)(ResourceMapping.characterRM)).GetPSkillResourceMapping((num8));
														if (onePSkillResourceMapping != null)
														{
															num = 2;
															break;
														}
														goto IL_0a75;
													}
													default:
														((HashSet<int>)(hashSet)).AddRange((IEnumerable<int>)(evt.PSkillList));
														evt.PSkillList.Clear();
														evt.PSkillList.AddRange(hashSet);
														goto IL_0a87;
													case 2:
														{
															List<int>.Enumerator enumerator = onePSkillResourceMapping.refPSkillsGraphs.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_09a1:
																	num = 2;
																	while (true)
																	{
																		switch (num)
																		{
																		case 1:
																			((HashSet<int>)(hashSet)).Add((current6));
																			evt.PSkillList.Add(current6);
																			break;
																		case 2:
																			if (!enumerator.MoveNext())
																			{
																				goto end_IL_098c;
																			}
																			num = 0;
																			continue;
																		default:
																			current6 = enumerator.Current;
																			if (!((HashSet<int>)(hashSet)).Contains((current6)))
																			{
																				num = 1;
																				continue;
																			}
																			break;
																		}
																		goto IL_09a1;
																		continue;
																		end_IL_098c:
																		break;
																	}
																	break;
																}
															}
															finally
															{
																switch (0)
																{
																default:
																	((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															goto IL_0a75;
														}
														IL_0a87:
														num = 2;
														goto IL_0a34;
														IL_0a75:
														num = 0;
														goto IL_0a34;
														IL_0a34:
														while (true)
														{
															switch (num)
															{
															case 2:
																goto IL_0a62;
															case 1:
															{
																List<int>.Enumerator enumerator = evt.PSkillList.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_0acb:
																		num = 1;
																		while (true)
																		{
																			switch (num)
																			{
																			case 1:
																				if (!enumerator.MoveNext())
																				{
																					goto end_IL_0aa6;
																				}
																				num = 0;
																				continue;
																			}
																			int current7 = enumerator.Current;
																			((HashSet<string>)(configSet)).Add((string)(PathUtil.GetBuffGraphPath((current7))));
																			goto IL_0acb;
																			continue;
																			end_IL_0aa6:
																			break;
																		}
																		break;
																	}
																}
																finally
																{
																	switch (0)
																	{
																	default:
																		((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
																}
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 7:
																		num9 = ExprUtility.Add((num9), (1));
																		goto IL_0c15;
																	case 3:
																		if (!evt.RealCharacterIdList.Contains(num10))
																		{
																			num = 4;
																			break;
																		}
																		goto IL_0bdd;
																	case 6:
																		num10 = evt.CharacterIdList[num9];
																		if (((HashSet<int>)(presentCharacterIds)).Contains((num10)))
																		{
																			num = 3;
																			break;
																		}
																		goto IL_0bdd;
																	case 4:
																		evt.RealCharacterIdList.Add(num10);
																		goto IL_0bdd;
																	default:
																		num = (plan.Split ? 1 : 2);
																		break;
																	case 5:
																		if (num9 < evt.CharacterIdList.Count)
																		{
																			num = 6;
																			break;
																		}
																		return;
																	case 1:
																		num9 = 0;
																		goto IL_0c15;
																	case 2:
																		{
																			evt.RealCharacterIdList.AddRange(evt.CharacterIdList);
																			return;
																		}
																		IL_0c15:
																		num = 5;
																		break;
																		IL_0bdd:
																		num = 7;
																		break;
																	}
																}
															}
															}
															break;
															IL_0a62:
															if (num7 >= evt.PSkillList.Count)
															{
																num = 1;
																continue;
															}
															goto IL_0969;
														}
														num7 += ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_0a87;
														IL_0969:
														num = 1;
														break;
													}
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
										}
										IL_083c:
										num = 2;
										break;
									}
								}
							}
							}
						}
						}
						goto IL_02c4;
						IL_02d4:
						num = 2;
						continue;
						end_IL_0290:
						break;
					}
					num = 1;
					break;
				}
			}
		}

		private unsafe void CollectCharacterResources(Scene scene, Evt_SceneChangeLoadBattle evt, LoadPlan plan, Dictionary<int, int> characterCnt, HashSet<int> presentCharacterIds, HashSet<string> configSet)
		{
			switch (0)
			{
			default:
			{
				HashSet<string> hashSet = default;
				PooledObject<HashSet<string>> pooledObject = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
				try
				{
					switch (0)
					{
					default:
					{
						List<int> list = default;
						PooledObject<List<int>> pooledObject2 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								List<int> linkIds = default;
								PooledObject<List<int>> pooledObject3 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&linkIds)));
								try
								{
									switch (0)
									{
									default:
									{
										List<BattleCharacterLoad> linkLoads = default;
										PooledObject<List<BattleCharacterLoad>> pooledObject4 = ListPool<BattleCharacterLoad>.Get(out *(List<BattleCharacterLoad>*)((UIntPtr)(&linkLoads)));
										try
										{
											int num = 18;
											int num2 = default;
											object obj2 = default;
											int num5 = default;
											object obj4 = default;
											int num7 = default;
											object obj6 = default;
											ref CharacterCollectScratch reference4 = default;
											object preBattleAssets = default;
											CharacterCollectScratch characterCollectScratch = default;
											CharacterCollectScratch characterCollectScratch2 = default;
											int num3 = default;
											ref CharacterCollectScratch reference2 = default;
											SkillMgrComponent skillMgr = default;
											BattleResContext context = default;
											object obj8 = default;
											int num8 = default;
											object obj9 = default;
											int num9 = default;
											object obj10 = default;
											object obj11 = default;
											while (true)
											{
												object obj;
												int num4;
												object obj3;
												int num6;
												object obj5;
												string text;
												ref CharacterCollectScratch reference3;
												object obj7;
												ref CharacterCollectScratch reference;
												switch (num)
												{
												case 19:
													((ABattleResLoadEvent)(this)).CollectHurtEffects((evt), (HashSet<string>)(hashSet));
													goto IL_03dd;
												case 8:
													num2 = 0;
													goto IL_0356;
												case 1:
													obj = obj2;
													num4 = num5;
													obj3 = obj4;
													num6 = num7;
													obj5 = obj6;
													text = "关";
													goto IL_0546;
												case 21:
													reference4.PreBattleAssets = (PreBattlePresentationAssets)preBattleAssets;
													characterCollectScratch = characterCollectScratch2;
													num3 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_03f5;
												case 9:
													reference3 = ref reference2;
													obj7 = null;
													goto IL_050a;
												case 4:
													characterCollectScratch2 = new CharacterCollectScratch
													{
														Evt = evt,
														Plan = plan,
														PresentIds = presentCharacterIds,
														CharacterCnt = characterCnt,
														ConfigSet = configSet,
														RmList = _sharedRmPaths,
														HurtSeen = hashSet,
														GraphSkills = list,
														LinkIds = linkIds,
														LinkLoads = linkLoads,
														SkillMgr = skillMgr,
														ResCtx = context
													};
													reference = ref characterCollectScratch2;
													if (_deferTurnResCommons)
													{
														reference2 = ref reference;
														num = 20;
														break;
													}
													goto IL_04ee;
												case 23:
												{
													int loadedCount = characterCollectScratch.LoadedCount;
													int skippedCount = characterCollectScratch.SkippedCount;
													if (!plan.BackgroundCombatRes)
													{
														obj6 = " 个，两段加载 ";
														num7 = skippedCount;
														obj4 = " 个角色，跳过替补 ";
														num5 = loadedCount;
														obj2 = "[CharRes] 开战按角色加载 ";
														num = 1;
													}
													else
													{
														obj6 = " 个，两段加载 ";
														num7 = skippedCount;
														obj4 = " 个角色，跳过替补 ";
														num5 = loadedCount;
														obj2 = "[CharRes] 开战按角色加载 ";
														num = 16;
													}
													break;
												}
												case 13:
													if (plan.PreBattleType == (EPreBattleType)2)
													{
														num = 15;
														break;
													}
													goto IL_0476;
												case 12:
													((ABattleResLoadEvent)(this)).CollectOneCharacter((evt.CharacterIdList[num3]), ref *(ABattleResLoadEvent.CharacterCollectScratch*)((UIntPtr)(&characterCollectScratch)));
													num3 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_03f5;
												case 10:
													reference = ref reference2;
													if ((int)evt.Stage == 2)
													{
														goto IL_04ee;
													}
													reference2 = ref reference;
													num = 17;
													break;
												case 17:
													reference3 = ref reference2;
													obj7 = ((ABattleResLoadEvent)(this)).GetPreBattlePresentationAssets((Scene)(scene), (evt));
													goto IL_050a;
												default:
													skillMgr = ((Entity)(((Scene)(scene)).CurrentScene())).GetOrAddComponent<SkillMgrComponent>();
													context = BattleCharacterLoads.Context;
													BattleCharacterLoads.DeferCombatRes = (int)evt.Stage == ExprUtility.Xor((-2097817526), (-2097817525));
													if ((int)evt.Stage != 2)
													{
														num = 22;
														break;
													}
													goto IL_0476;
												case 0:
													Log.Info((string)(ZString.Concat((string)(obj8), (num8), (string)(obj9), (num9), (string)(obj10), (string)(obj11))));
													goto IL_03c5;
												case 22:
													if (plan.BackgroundCombatRes)
													{
														num = 13;
														break;
													}
													goto IL_0476;
												case 15:
													context.PreBattleBonus = (byte)(1) != 0;
													goto IL_0476;
												case 20:
													reference = ref reference2;
													if (!evt.bOutsideBattle)
													{
														reference2 = ref reference;
														num = 10;
														break;
													}
													goto IL_04ee;
												case 2:
													num = ((num2 < characterCollectScratch.LinkIds.Count) ? 6 : 7);
													break;
												case 5:
													if ((int)evt.Stage != (1))
													{
														num = 11;
														break;
													}
													goto IL_03dd;
												case 16:
													obj = obj2;
													num4 = num5;
													obj3 = obj4;
													num6 = num7;
													obj5 = obj6;
													text = "开";
													goto IL_0546;
												case 11:
													if (!_deferTurnResCommons)
													{
														num = 19;
														break;
													}
													goto IL_03dd;
												case 7:
													if (plan.Split)
													{
														num = 23;
														break;
													}
													goto IL_03c5;
												case 14:
													num = ((num3 >= evt.CharacterIdList.Count) ? 8 : 12);
													break;
												case 6:
													BattleCharacterLoadsSystem.Link((characterCollectScratch.LinkIds[num2]), (BattleCharacterLoad)(characterCollectScratch.LinkLoads[num2]));
													num2 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_0356;
												case 3:
													{
														ABattleResLoadEvent.CollectGraphRefs((evt), (plan), (HashSet<string>)(configSet), (List<int>)(list));
														return;
													}
													IL_0356:
													num = 2;
													break;
													IL_03dd:
													num = 3;
													break;
													IL_04ee:
													reference2 = ref reference;
													num = 9;
													break;
													IL_050a:
													preBattleAssets = obj7;
													reference4 = ref reference3;
													num = 21;
													break;
													IL_03f5:
													num = 14;
													break;
													IL_03c5:
													num = 5;
													break;
													IL_0546:
													obj11 = text;
													obj10 = obj5;
													num9 = num6;
													obj9 = obj3;
													num8 = num4;
													obj8 = obj;
													num = 0;
													break;
													IL_0476:
													num = 4;
													break;
												}
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)pooledObject4/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe void CollectHurtEffects(Evt_SceneChangeLoadBattle evt, HashSet<string> seen)
		{
			switch (0)
			{
			default:
			{
				((ABattleResLoadEvent)(this)).CollectRoundEffects((evt));
				List<string> list = default;
				PooledObject<List<string>> pooledObject = ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						IList<string> list2 = list;
						TbEffect.GetAllEffects(in *(IList<string>*)((UIntPtr)(&list2)));
						List<string>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							string current = default;
							while (true)
							{
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if (((HashSet<string>)(seen)).Add((string)(current)))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										evt.HurtEffects.Add(current);
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void CollectGraphRefs(Evt_SceneChangeLoadBattle evt, LoadPlan plan, HashSet<string> configSet, List<int> graphSkills)
		{
			int num = 5;
			int num3 = default;
			List<int> list2 = default;
			int num2 = default;
			while (true)
			{
				List<int> list;
				switch (num)
				{
				case 6:
					((HashSet<string>)(configSet)).Add((string)(PathUtil.GetMacroGraphPath((evt.MacroList[num3]), (((byte)(1))) != 0)));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012e;
				case 2:
					BattleCharacterResCollector.CollectGraphRefs((List<int>)(list2), (List<int>)(evt.PSkillList), (List<int>)(evt.MacroList), (List<string>)(evt.RefTimelineList));
					num3 = 0;
					goto IL_012e;
				case 0:
					num2 = 0;
					goto IL_0192;
				case 4:
					((HashSet<string>)(configSet)).Add((string)(PathUtil.GetTimelineReferencePath((string)(evt.RefTimelineList[num2]), (((byte)(1))) != 0)));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0192;
				case 7:
					if (num2 < evt.RefTimelineList.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					list = evt.SkillList;
					break;
				case 3:
					num = ((num3 < evt.MacroList.Count) ? 6 : 0);
					continue;
				default:
					{
						evt.MacroList.Clear();
						evt.RefTimelineList.Clear();
						if (!plan.Split)
						{
							num = 1;
							continue;
						}
						list = graphSkills;
						break;
					}
					IL_0192:
					num = 7;
					continue;
					IL_012e:
					num = 3;
					continue;
				}
				list2 = list;
				num = 2;
			}
		}

		private void CollectOneCharacter(int id, ref CharacterCollectScratch scratch)
		{
			int num = 26;
			CBattleSettle cBattleSettle = default;
			List<int> skillList = default;
			int num6 = default;
			BattleResSink battleResSink = default;
			bool flag2 = default;
			List<string> list = default;
			int num8 = default;
			List<int> processIds = default;
			int num7 = default;
			LoadPlan plan = default;
			Evt_SceneChangeLoadBattle evt = default;
			BattleCharacterLoad battleCharacterLoad = default;
			int value = default;
			bool flag = default;
			int num3 = default;
			int num10 = default;
			int num5 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num4;
				int num9;
				int num2;
				switch (num)
				{
				case 35:
					obj2 = ((CBattleSettle)(cBattleSettle)).AnimList;
					goto IL_0847;
				case 16:
					scratch.GraphSkills.Add(skillList[num6]);
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_07f0;
				case 38:
					battleResSink = new BattleResSink();
					num = ((!flag2) ? 9 : 40);
					break;
				case 12:
					if (num6 >= skillList.Count)
					{
						goto IL_027f;
					}
					num = 16;
					break;
				case 5:
					num4 = (((HashSet<int>)(scratch.PresentIds)).Contains((id)) ? 1 : 0);
					goto IL_081d;
				case 28:
					((HashSet<string>)(scratch.ConfigSet)).Add((string)(list[num8]));
					num8 += 1;
					goto IL_0435;
				case 18:
					processIds = battleResSink.ProcessIds;
					num7 = 0;
					goto IL_0305;
				case 8:
					if (plan.Split && id != 0)
					{
						num = 44;
						break;
					}
					goto IL_02f9;
				case 41:
					num9 = (((HashSet<int>)(scratch.PresentIds)).Contains((id)) ? 1 : 0);
					goto IL_0855;
				case 34:
					obj2 = null;
					goto IL_0847;
				case 24:
					((ABattleResLoadEvent)(this)).MergeSink((evt), (BattleResSink)(battleResSink), (HashSet<string>)(scratch.ConfigSet), (List<string>)(scratch.RmList), (HashSet<string>)(scratch.HurtSeen), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((ABattleResLoadEvent)(this)).EnqueueCharacterLoad((BattleCharacterLoad)(battleCharacterLoad), (BattleResSink)(battleResSink));
					scratch.LoadedCount += ExprUtility.Xor((-2097817526), (-2097817525));
					return;
				case 4:
					if (plan.BackgroundCombatRes)
					{
						num = 46;
						break;
					}
					goto IL_0371;
				default:
					evt = scratch.Evt;
					plan = scratch.Plan;
					if (plan.Split && id != 0)
					{
						num = 42;
						break;
					}
					goto IL_05a5;
				case 30:
					battleCharacterLoad.NeedCombatRes = (byte)(1) != 0;
					battleCharacterLoad.Count = value;
					goto IL_07d4;
				case 10:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0435;
				case 33:
					BattleCharacterLoadsSystem.AddLogicCopies((id), (value));
					goto IL_02f9;
				case 11:
					num4 = 1;
					goto IL_081d;
				case 17:
					if ((int)plan.Stage != (1))
					{
						num = 0;
						break;
					}
					goto IL_07d4;
				case 6:
				{
					CBattleSettle cBattleSettle2 = ((TbBattleSettle)(((Tables)(CfgManager.tables)).TbBattleSettle)).GetOrDefault((id));
					if (cBattleSettle2 == null)
					{
						cBattleSettle = cBattleSettle2;
						num = 34;
					}
					else
					{
						cBattleSettle = cBattleSettle2;
						num = 35;
					}
					break;
				}
				case 3:
					if (plan.Split)
					{
						num = 4;
						break;
					}
					goto IL_0371;
				case 42:
					if (!((HashSet<int>)(scratch.PresentIds)).Contains((id)))
					{
						num = 25;
						break;
					}
					goto IL_05a5;
				case 31:
					Log.Error((string)(ZString.Concat((string)("[CharRes] 角色 "), (id), (string)(" 退回共用加载"))));
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_05b1;
				case 14:
					flag = (byte)num3 != 0;
					if (plan.Split)
					{
						num = 39;
						break;
					}
					goto IL_074c;
				case 29:
					if (num8 >= list.Count)
					{
						goto IL_05c9;
					}
					num = 28;
					break;
				case 2:
					num = ((num7 < processIds.Count) ? 43 : 24);
					break;
				case 7:
					flag2 = (byte)num10 != 0;
					battleCharacterLoad = null;
					if (plan.Split && id != 0)
					{
						num = 21;
						break;
					}
					goto IL_05b1;
				case 25:
					scratch.SkippedCount += 1;
					if (plan.BackgroundCombatRes)
					{
						num = 23;
						break;
					}
					return;
				case 36:
				{
					EBattleResStage eBattleResStage = (EBattleResStage)num5;
					BattleCharacterResCollector.Collect((id), (value), (EBattleResStage)(((byte)eBattleResStage)), ((flag ? ((byte)1) : ((byte)0))) != 0, (BattleResContext)(scratch.ResCtx), (BattleResSink)(battleResSink), (PreBattlePresentationAssets)(scratch.PreBattleAssets));
					((ABattleResLoadEvent)(this)).ReplaySkillLoads((SkillMgrComponent)(scratch.SkillMgr), (BattleResSink)(battleResSink));
					if (plan.Split)
					{
						num = 20;
						break;
					}
					goto IL_027f;
				}
				case 15:
					((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Add((id));
					return;
				case 19:
					if (!plan.Split || id == 0)
					{
						num = 1;
					}
					else if (battleCharacterLoad != null)
					{
						num = ((!flag2) ? 17 : 30);
					}
					else
					{
						num = 37;
					}
					break;
				case 32:
					num9 = 0;
					goto IL_0855;
				case 39:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_074c;
				case 45:
					if (!scratch.CharacterCnt.TryGetValue(id, out value))
					{
						num = 47;
						break;
					}
					goto IL_0199;
				case 20:
					skillList = battleResSink.SkillList;
					num6 = 0;
					goto IL_07f0;
				case 27:
					((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Add((id));
					goto IL_0497;
				case 44:
					if ((int)evt.Stage != 2)
					{
						num = 33;
						break;
					}
					goto IL_02f9;
				case 46:
					if ((int)evt.Stage != 2 && id != 0)
					{
						num = 41;
						break;
					}
					goto IL_0371;
				case 43:
					scratch.LinkIds.Add(processIds[num7]);
					scratch.LinkLoads.Add(battleCharacterLoad);
					num7 += 1;
					goto IL_0305;
				case 23:
					if ((int)evt.Stage != 2)
					{
						num = 15;
						break;
					}
					return;
				case 37:
					((ABattleResLoadEvent)(this)).MergeSink((evt), (BattleResSink)(battleResSink), (HashSet<string>)(scratch.ConfigSet), (List<string>)(scratch.RmList), (HashSet<string>)(scratch.HurtSeen), (((byte)(1))) != 0);
					return;
				case 13:
					num = ((!plan.DeferCharacterRes || id == 0) ? 11 : 5);
					break;
				case 21:
					battleCharacterLoad = BattleCharacterLoadsSystem.Ensure((id), (((byte)(1))) != 0);
					if (battleCharacterLoad == null)
					{
						num = 31;
						break;
					}
					goto IL_05b1;
				case 9:
					num2 = (int)plan.Stage;
					goto IL_0863;
				case 47:
					value = 1;
					goto IL_0199;
				case 22:
					list = (List<string>)obj;
					if (list != null)
					{
						num = 10;
						break;
					}
					goto IL_05c9;
				case 40:
					num2 = 1;
					goto IL_0863;
				case 0:
					battleCharacterLoad.NeedCombatRes = (byte)(0) != 0;
					goto IL_07d4;
				case 1:
					{
						((ABattleResLoadEvent)(this)).MergeSink((evt), (BattleResSink)(battleResSink), (HashSet<string>)(scratch.ConfigSet), (List<string>)(scratch.RmList), (HashSet<string>)(scratch.HurtSeen), (((byte)(1))) != 0);
						return;
					}
					IL_081d:
					num3 = num4;
					num = 14;
					break;
					IL_0863:
					num5 = num2;
					num = 36;
					break;
					IL_027f:
					num = 19;
					break;
					IL_07d4:
					num = 18;
					break;
					IL_0199:
					if (id != 0)
					{
						num = 6;
						break;
					}
					goto IL_05c9;
					IL_07f0:
					num = 12;
					break;
					IL_05a5:
					num = 13;
					break;
					IL_0371:
					num = 32;
					break;
					IL_0855:
					num10 = num9;
					num = 7;
					break;
					IL_0847:
					obj = obj2;
					num = 22;
					break;
					IL_02f9:
					num = 3;
					break;
					IL_05c9:
					num = 8;
					break;
					IL_0305:
					num = 2;
					break;
					IL_074c:
					num = 45;
					break;
					IL_05b1:
					if (flag2)
					{
						num = 27;
						break;
					}
					goto IL_0497;
					IL_0497:
					num = 38;
					break;
					IL_0435:
					num = 29;
					break;
				}
			}
		}

		private unsafe void StartSerializedLoads(Scene scene, Evt_SceneChangeLoadBattle evt)
		{
			int num = 1;
			ALoader aLoader = default;
			HashSet<string> hashSet = default;
			string text = default;
			HashSet<string> hashSet2 = default;
			string text2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UnitComponent)(_sceneUnitComponent)).SkillCache.Clear();
					((UnitComponent)(_sceneUnitComponent)).FSMCache.Clear();
					goto IL_001c;
				default:
					aLoader = (_serializedLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("BattleSerializedDatas"), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0));
					_sceneUnitComponent = ((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<UnitComponent>();
					if ((int)evt.Stage != 2)
					{
						num = 2;
						break;
					}
					goto IL_001c;
				case 0:
					{
						PooledObject<HashSet<string>> pooledObject = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
						try
						{
							switch (0)
							{
							default:
							{
								List<int>.Enumerator enumerator = evt.SkillList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0169:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 0:
												((BattleGraphPreload)(_graphPreload)).WantSkill((ALoader)(aLoader), (string)(text));
												((ALoader)(aLoader)).AddLoadTask((string)(text), (Action<string>)(_graphPreload.OnSkillLoaded));
												break;
											case 2:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_0113;
											default:
												text = PathUtil.GetSkillGraphPath((enumerator.Current));
												if (((HashSet<string>)(hashSet)).Add((string)(text)))
												{
													num = 0;
													continue;
												}
												break;
											}
											goto IL_0169;
											continue;
											end_IL_0113:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								default:
								{
									List<string>.Enumerator enumerator2 = _sharedRmPaths.GetEnumerator();
									try
									{
										while (true)
										{
											IL_021d:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_0201;
												}
												string current = enumerator2.Current;
												((ALoader)(aLoader)).AddLoadTask((string)(current), (Action<string>)(new Action<string>(OnLoadedRMDependency)));
												goto IL_021d;
												continue;
												end_IL_0201:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									default:
										((ABattleResLoadEvent)(this)).ScheduleAnimBlendLoads((ALoader)(aLoader), (List<string>)(evt.AnimBlends));
										enumerator2 = evt.AnimMetas.GetEnumerator();
										try
										{
											while (true)
											{
												IL_02da:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_02c7;
														}
														num = 0;
														continue;
													}
													string current2 = enumerator2.Current;
													((ALoader)(aLoader)).AddLoadTask((string)(current2), (Action<string>)(new Action<string>(OnLoadedAnimMeta)));
													goto IL_02da;
													continue;
													end_IL_02c7:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										switch (0)
										{
										default:
										{
											PooledObject<HashSet<string>> pooledObject2 = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet2)));
											try
											{
												switch (0)
												{
												default:
												{
													List<FSMLoadingData>.Enumerator enumerator3 = evt.FsmList.GetEnumerator();
													try
													{
														while (true)
														{
															IL_03e9:
															num = 2;
															while (true)
															{
																switch (num)
																{
																case 1:
																	((BattleGraphPreload)(_graphPreload)).WantFsm((ALoader)(aLoader), (string)(text2));
																	((ALoader)(aLoader)).AddLoadTask((string)(text2), (Action<string>)(_graphPreload.OnFsmLoaded));
																	break;
																case 2:
																	if (!enumerator3.MoveNext())
																	{
																		goto end_IL_03a5;
																	}
																	num = 0;
																	continue;
																default:
																	text2 = PathUtil.GetFSMPath((enumerator3.Current.FsmId));
																	if (((HashSet<string>)(hashSet2)).Add((string)(text2)))
																	{
																		num = 1;
																		continue;
																	}
																	break;
																}
																goto IL_03e9;
																continue;
																end_IL_03a5:
																break;
															}
															break;
														}
													}
													finally
													{
														switch (0)
														{
														default:
															((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													num = 2;
													while (true)
													{
														switch (num)
														{
														case 1:
															num = ((num2 < _ensuredLoads.Count) ? 4 : 0);
															break;
														case 4:
															_characterLoadTasks.Add(((ALoader)(_ensuredLoads[num2].Loader)).StartLoadTaskAsync((Action<float>)(null)));
															num2 += 1;
															goto IL_04ba;
														case 5:
														{
															ALoader loader = _ensuredLoads[num3].Loader;
															((ABattleResLoadEvent)(this)).EnqueueCharacterAssets((ALoader)(loader), (BattleResSink)(_ensuredSinks[num3]));
															_characterLoadTasks.Add(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null)));
															num3 += ExprUtility.Xor((-2097817526), (-2097817525));
															goto IL_0494;
														}
														case 3:
															if (num3 < _ensuredLoads.Count)
															{
																num = 5;
																break;
															}
															return;
														case 0:
															((ABattleResLoadEvent)(this)).ScheduleListResLoads((ALoader)(aLoader), (HashSet<string>)(evt.ListRes));
															_serializedAssetTask = ((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null));
															num3 = ExprUtility.Multiply((-1691519837), (0));
															goto IL_0494;
														default:
															{
																((ABattleResLoadEvent)(this)).ScheduleEffectInfoLoads((ALoader)(aLoader), (List<string>)(evt.EffectJsons));
																((BattleGraphPreload)(_graphPreload)).ApplyCounts((Dictionary<string, int>)(_skillPath2Count), (Dictionary<string, FSMLoadingData>)(_fsmPath2Data));
																_serializedBytesTask = ((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(((ABattleResLoadEvent)(this)).GetSerializedLoadProgress()));
																num2 = 0;
																goto IL_04ba;
															}
															IL_0494:
															num = 3;
															break;
															IL_04ba:
															num = 1;
															break;
														}
													}
												}
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
										}
										}
									}
								}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_001c:
					num = 0;
					break;
				}
			}
		}

		protected static EPreBattleType PreBattleTypeOf(Scene scene)
		{
			int num = 1;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (EPreBattleType)(0);
				case 2:
					return ((BattleScriptComponent)(battleScriptComponent)).preBattleType;
				}
				BattleScriptComponent battleScriptComponent2 = ((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<BattleScriptComponent>();
				if (battleScriptComponent2 == null)
				{
					battleScriptComponent = battleScriptComponent2;
					num = 0;
				}
				else
				{
					battleScriptComponent = battleScriptComponent2;
					num = 2;
				}
			}
		}

		private void StoreResContext(List<int> bonusSceneSkills, Dictionary<int, List<int>> otherSkillDic)
		{
			int num = 0;
			int num4 = default;
			BattleResContext context = default;
			int num3 = default;
			List<int> value = default;
			List<int> list = default;
			int capacity = default;
			KeyValuePair<int, List<int>> current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num4 >= bonusSceneSkills.Count) ? 2 : 1);
					break;
				case 1:
					context.BonusSceneSkills.Add(bonusSceneSkills[num4]);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0034;
				default:
					context = BattleCharacterLoads.Context;
					context.DeferSkillAnims = _deferTurnResCommons;
					context.EffectPreloadDisabled = ((ABattleResLoadEvent)(this)).IsEffectPreloadDisabled;
					context.BonusSceneSkills.Clear();
					num4 = 0;
					goto IL_0034;
				case 2:
					{
						Dictionary<int, List<int>> otherSkills = context.OtherSkills;
						otherSkills.Clear();
						Dictionary<int, List<int>>.Enumerator enumerator = otherSkillDic.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									int num2;
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 4:
										if (num3 >= value.Count)
										{
											goto IL_010e;
										}
										num = 6;
										continue;
									case 6:
										list.Add(value[num3]);
										num3 += 1;
										goto IL_0105;
									case 7:
										num2 = ExprUtility.Multiply((-1691519837), (0));
										break;
									case 5:
										goto end_IL_00d9;
									case 0:
										num3 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0105;
									case 1:
										list = new List<int>(capacity);
										if (value != null)
										{
											num = 0;
											continue;
										}
										goto IL_010e;
									default:
										{
											current = enumerator.Current;
											value = current.Value;
											if (value != null)
											{
												num2 = value.Count;
												break;
											}
											num = 7;
											continue;
										}
										IL_010e:
										num = 5;
										continue;
										IL_0105:
										num = 4;
										continue;
									}
									capacity = num2;
									num = 1;
									continue;
									end_IL_00d9:
									break;
								}
								otherSkills.Add(current.Key, list);
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0034:
					num = 3;
					break;
				}
			}
		}

		private void ReplaySkillLoads(SkillMgrComponent skillMgr, BattleResSink sink)
		{
			int num = 2;
			int num2 = default;
			List<int> skillOwners = default;
			List<List<int>> skillGroups = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= skillOwners.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					skillOwners = sink.SkillOwners;
					skillGroups = sink.SkillGroups;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					((SkillMgrComponent)(skillMgr)).StartLoad((skillOwners[num2]), (List<int>)(skillGroups[num2]));
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				num = 0;
			}
		}

		private unsafe void MergeSink(Evt_SceneChangeLoadBattle evt, BattleResSink sink, HashSet<string> configSet, List<string> rmList, HashSet<string> hurtSeen, bool full)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, FSMLoadingData>.Enumerator enumerator = sink.FsmByPath.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0043:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0032;
								}
								num = 0;
								continue;
							}
							KeyValuePair<string, FSMLoadingData> current = enumerator.Current;
							_fsmPath2Data[current.Key] = current.Value;
							goto IL_0043;
							continue;
							end_IL_0032:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					Dictionary<string, RMDependency>.Enumerator enumerator2 = sink.RmByPath.GetEnumerator();
					try
					{
						while (true)
						{
							IL_012f:
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00e6;
								}
								KeyValuePair<string, RMDependency> current2 = enumerator2.Current;
								_rmPath2Data[current2.Key] = current2.Value;
								goto IL_012f;
								continue;
								end_IL_00e6:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						Dictionary<string, int>.Enumerator enumerator3 = sink.SkillCopies.GetEnumerator();
						int num;
						try
						{
							while (true)
							{
								IL_01bf:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator3.MoveNext())
										{
											goto end_IL_019a;
										}
										num = 0;
										continue;
									}
									KeyValuePair<string, int> current3 = enumerator3.Current;
									((ABattleResLoadEvent)(this)).AddSkillPreloadCount((string)(current3.Key), (current3.Value));
									goto IL_01bf;
									continue;
									end_IL_019a:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 11;
						string text4 = default;
						int num6 = default;
						List<int> realCharacterIdList = default;
						int num7 = default;
						int item = default;
						List<string> hurtEffects = default;
						int num5 = default;
						List<RMDependency> dependencies = default;
						int num2 = default;
						List<FSMLoadingData> fsmList = default;
						int num3 = default;
						List<string> effectJsons = default;
						List<string> rmPaths = default;
						int num4 = default;
						List<string> animBlends = default;
						int num10 = default;
						List<string> animMetas = default;
						int num8 = default;
						List<int> skillList = default;
						int num9 = default;
						string text5 = default;
						while (true)
						{
							HashSet<string>.Enumerator enumerator4;
							switch (num)
							{
							case 12:
								evt.HurtEffects.Add(text4);
								break;
							case 6:
								num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_02ee;
							case 7:
								realCharacterIdList = sink.RealCharacterIdList;
								num6 = 0;
								goto IL_02ee;
							case 8:
								num7 += 1;
								goto IL_02cd;
							case 1:
								item = realCharacterIdList[num6];
								if (!evt.RealCharacterIdList.Contains(item))
								{
									num = 5;
									continue;
								}
								goto IL_0384;
							case 13:
								num = ((num7 >= hurtEffects.Count) ? 7 : 3);
								continue;
							case 0:
								num = ((num5 >= dependencies.Count) ? 10 : 9);
								continue;
							case 4:
								if (num6 >= realCharacterIdList.Count)
								{
									if (full)
									{
										num = 2;
										continue;
									}
									goto IL_0843;
								}
								num = 1;
								continue;
							case 9:
								evt.Dependencies.Add(dependencies[num5]);
								num5 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_03ca;
							default:
								dependencies = sink.Dependencies;
								num5 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_03ca;
							case 3:
								text4 = hurtEffects[num7];
								if (((HashSet<string>)(hurtSeen)).Add((string)(text4)))
								{
									num = 12;
									continue;
								}
								break;
							case 10:
								hurtEffects = sink.HurtEffects;
								num7 = 0;
								goto IL_02cd;
							case 5:
								evt.RealCharacterIdList.Add(item);
								goto IL_0384;
							case 2:
								{
									enumerator4 = sink.ConfigPaths.GetEnumerator();
									try
									{
										while (true)
										{
											IL_04ab:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_0461;
												}
												string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->Current;
												((HashSet<string>)(configSet)).Add((string)(text));
												goto IL_04ab;
												continue;
												end_IL_0461:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											num = ((num2 < fsmList.Count) ? 3 : 2);
											continue;
										default:
											fsmList = sink.FsmList;
											num2 = 0;
											goto IL_051a;
										case 3:
											evt.FsmList.Add(fsmList[num2]);
											num2 += ExprUtility.Xor((-2097817526), (-2097817525));
											goto IL_051a;
										case 2:
											break;
											IL_051a:
											num = 1;
											continue;
										}
										break;
									}
									enumerator4 = sink.ListRes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_05d5:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->MoveNext())
													{
														goto end_IL_0591;
													}
													num = 0;
													continue;
												}
												string text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->Current;
												((HashSet<string>)(evt.ListRes)).Add((string)(text2));
												goto IL_05d5;
												continue;
												end_IL_0591:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 5:
											num = ((num3 < effectJsons.Count) ? 6 : 3);
											continue;
										case 6:
											evt.EffectJsons.Add(effectJsons[num3]);
											num3 = ExprUtility.Add((num3), (1));
											goto IL_06d9;
										case 0:
											rmList.Add(rmPaths[num4]);
											num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0651;
										case 3:
											rmPaths = sink.RmPaths;
											num4 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_0651;
										case 4:
											num = ((num4 < rmPaths.Count) ? 0 : 1);
											continue;
										default:
											effectJsons = sink.EffectJsons;
											num3 = 0;
											goto IL_06d9;
										case 1:
											break;
											IL_06d9:
											num = 5;
											continue;
											IL_0651:
											num = 4;
											continue;
										}
										break;
									}
									enumerator4 = sink.ListDependencyRes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_079d:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_0769;
												}
												string text3 = ((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->Current;
												((HashSet<string>)(evt.ListDependencyRes)).Add((string)(text3));
												goto IL_079d;
												continue;
												end_IL_0769:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 4;
									goto IL_07f8;
								}
								IL_0384:
								num = 6;
								continue;
								IL_02cd:
								num = 13;
								continue;
								IL_02ee:
								num = 4;
								continue;
								IL_03ca:
								num = 0;
								continue;
								IL_0843:
								num = 6;
								goto IL_07f8;
								IL_07f8:
								while (true)
								{
									switch (num)
									{
									case 0:
										animBlends = sink.AnimBlends;
										num10 = 0;
										goto IL_0865;
									case 1:
										num = ((num10 < animBlends.Count) ? 2 : 7);
										continue;
									case 9:
										evt.AnimMetas.Add(animMetas[num8]);
										num8 = ExprUtility.Add((num8), (1));
										goto IL_096e;
									case 5:
										evt.SkillList.Add(skillList[num9]);
										num9 += 1;
										goto IL_084c;
									case 8:
										num = ((num9 < skillList.Count) ? 5 : 0);
										continue;
									case 3:
										break;
									case 2:
										evt.AnimBlends.Add(animBlends[num10]);
										num10 = ExprUtility.Add((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
										goto IL_0865;
									default:
										skillList = sink.SkillList;
										num9 = 0;
										goto IL_084c;
									case 7:
										animMetas = sink.AnimMetas;
										num8 = 0;
										goto IL_096e;
									case 6:
										{
											enumerator4 = sink.Cutscenes.GetEnumerator();
											try
											{
												while (true)
												{
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (!((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->MoveNext())
															{
																return;
															}
															num = 1;
															continue;
														case 2:
															((HashSet<string>)(evt.ListRes)).Add((string)(text5));
															break;
														default:
															text5 = ((HashSet<string>.Enumerator*)((nint)(&enumerator4)))->Current;
															((HashSet<string>)(evt.Cutscenes)).Add((string)(text5));
															if (!_deferCutscenes)
															{
																num = 2;
																continue;
															}
															break;
														}
														break;
													}
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
										}
										IL_0865:
										num = 1;
										continue;
										IL_084c:
										num = 8;
										continue;
										IL_096e:
										num = 3;
										continue;
									}
									if (num8 >= animMetas.Count)
									{
										break;
									}
									num = 9;
								}
								goto IL_0843;
							}
							num = 8;
						}
					}
					}
				}
				}
			}
			}
		}

		private unsafe void EnqueueCharacterLoad(BattleCharacterLoad load, BattleResSink sink)
		{
			int num = 5;
			ALoader loader = default;
			List<string> rmPaths = default;
			int num5 = default;
			int num4 = default;
			List<string> animMetas = default;
			HashSet<string> hashSet = default;
			List<FSMLoadingData> fsmList = default;
			int num3 = default;
			string text = default;
			List<int> skillList = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ALoader)(loader)).AddLoadTask((string)(rmPaths[num5]), (Action<string>)(new Action<string>(OnLoadedRMDependency)));
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0087;
				case 0:
					num = ((num5 < rmPaths.Count) ? 1 : 4);
					break;
				case 3:
					num = ((num4 >= animMetas.Count) ? 6 : 2);
					break;
				default:
					loader = load.Loader;
					load.Ready = (byte)(0) != 0;
					rmPaths = sink.RmPaths;
					num5 = 0;
					goto IL_0087;
				case 4:
					animMetas = sink.AnimMetas;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0038;
				case 2:
					((ALoader)(loader)).AddLoadTask((string)(animMetas[num4]), (Action<string>)(new Action<string>(OnLoadedAnimMeta)));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0038;
				case 6:
					{
						((ABattleResLoadEvent)(this)).ScheduleEffectInfoLoads((ALoader)(loader), (List<string>)(sink.EffectJsons));
						((ABattleResLoadEvent)(this)).ScheduleAnimBlendLoads((ALoader)(loader), (List<string>)(sink.AnimBlends));
						PooledObject<HashSet<string>> pooledObject = HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 4:
									fsmList = sink.FsmList;
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_02c8;
								case 5:
									text = PathUtil.GetSkillGraphPath((skillList[num2]));
									if (((HashSet<string>)(hashSet)).Add((string)(text)))
									{
										num = 6;
										break;
									}
									goto IL_0301;
								case 2:
									num = ((num2 >= skillList.Count) ? 4 : 5);
									break;
								case 7:
								{
									string text2 = PathUtil.GetFSMPath((fsmList[num3].FsmId));
									((BattleGraphPreload)(_graphPreload)).WantFsm((ALoader)(loader), (string)(text2));
									((ALoader)(loader)).AddLoadTask((string)(text2), (Action<string>)(_graphPreload.OnFsmLoaded));
									num3 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_02c8;
								}
								default:
									skillList = sink.SkillList;
									num2 = 0;
									goto IL_0332;
								case 6:
									((BattleGraphPreload)(_graphPreload)).WantSkill((ALoader)(loader), (string)(text));
									((ALoader)(loader)).AddLoadTask((string)(text), (Action<string>)(_graphPreload.OnSkillLoaded));
									goto IL_0301;
								case 8:
									num = ((num3 >= fsmList.Count) ? 0 : 7);
									break;
								case 3:
									num2 += 1;
									goto IL_0332;
								case 0:
									{
										_ensuredLoads.Add(load);
										_ensuredSinks.Add(sink);
										return;
									}
									IL_02c8:
									num = 8;
									break;
									IL_0332:
									num = 2;
									break;
									IL_0301:
									num = 3;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0038:
					num = 3;
					break;
					IL_0087:
					num = 0;
					break;
				}
			}
		}

		private unsafe void EnqueueCharacterAssets(ALoader loader, BattleResSink sink)
		{
			switch (0)
			{
			default:
			{
				((ABattleResLoadEvent)(this)).ScheduleListResLoads((ALoader)(loader), (HashSet<string>)(sink.ListRes));
				HashSet<string>.Enumerator enumerator = sink.ConfigPaths.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0085:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_0040;
								}
								num = 1;
								continue;
							}
							string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
							((ALoader)(loader)).AddLoadTask((string)(text));
							goto IL_0085;
							continue;
							end_IL_0040:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
					enumerator = sink.ListDependencyRes.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							string text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
							((ALoader)(loader)).AddLoadTask((string)(text2));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
			}
			}
		}

		private void OnLoadedRMDependency(string path)
		{
			RMDependency value = default;
						goto __obf_state_1_default;
			__obf_state_1_default:
				if (_rmPath2Data.TryGetValue(path, out value))
				{
					goto __obf_state_1_0;
				}
				return;
			__obf_state_1_0:
				if (!BattleCharacterResCollector.ScheduleRmDeserialize((string)(path), (RMDependency)(value)))
				{
					goto __obf_state_1_2;
				}
				return;
			__obf_state_1_2:
				((ABattleResLoadEvent)(this)).OnLoadedEffectInfoDependency((string)(path), (RMDependency)(value));
				return;


		}

		protected virtual void OnLoadedEffectInfoDependency(string path, RMDependency data)
		{
		}

		protected virtual void CollectRoundEffects(Evt_SceneChangeLoadBattle evt)
		{
		}

		protected virtual PreBattlePresentationAssets GetPreBattlePresentationAssets(Scene scene, Evt_SceneChangeLoadBattle evt)
		{
			return null;
		}

		protected virtual void ScheduleAnimBlendLoads(ALoader loader, List<string> paths)
		{
			int num2 = default;
						goto __obf_state_2_default;
			__obf_state_2_default:
				num2 = 0;
				goto IL_0038;
			__obf_state_2_2:
				if (num2 < paths.Count)
				{
					goto __obf_state_2_0;
				}
				return;
			__obf_state_2_0:
				{
					((ALoader)(loader)).AddLoadTask((string)(paths[num2]), (Action<string>)(null));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_2_2;


		}

		protected virtual void ScheduleEffectInfoLoads(ALoader loader, List<string> paths)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ALoader)(loader)).AddLoadTask((string)(paths[num2]), (Action<string>)(null));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 0:
					if (num2 >= paths.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 0;
			}
		}

		protected virtual void ScheduleListResLoads(ALoader loader, HashSet<string> paths)
		{
		}

		protected virtual bool DeferCutscenes(Scene currentScene, Evt_SceneChangeLoadBattle evt)
		{
			return (byte)(0) != 0;
		}

		protected virtual bool DeferTurnResCommons(Scene currentScene, Evt_SceneChangeLoadBattle evt)
		{
			return (byte)(0) != 0;
		}

		protected virtual Action<float> GetSerializedLoadProgress()
		{
			return null;
		}

		protected virtual ETTask SchedulePreInstantiateLoads(Evt_SceneChangeLoadBattle evt)
		{
			return null;
		}

		private void AddSkillPreloadCount(string path, int cnt)
		{
			int num = 2;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (cnt <= 0)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					_skillPath2Count[path] = ExprUtility.Add((value), (cnt));
					return;
				case 0:
					num = ((!_skillPath2Count.TryGetValue(path, out value)) ? 4 : 1);
					break;
				default:
					if (!string.IsNullOrEmpty(path))
					{
						num = 3;
						break;
					}
					return;
				case 4:
					_skillPath2Count[path] = cnt;
					return;
				}
			}
		}

		protected virtual void OnLoadedAnimBlend(string path)
		{
		}

		private void OnLoadedAnimMeta(string path)
		{
			CustomDeserializeJob customDeserializeJob = CustomDeserializeJob.GetFromPool();
			customDeserializeJob.ProfilerTag = string.Intern("OnLoadedAnimMeta");
			customDeserializeJob.path = path;
			customDeserializeJob.deserializeFunc = Singleton<GameCfgDataCache>.Instance.DeserializeData<Dictionary<int, AnimationMeta>>;
			((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
		}

		protected virtual void OnLoadedEffectInfo(string path)
		{
		}

		protected virtual void OnLoadedBattleJumpText(string path)
		{
		}

		protected virtual void OnLoadedBattleUI(string path)
		{
		}

		protected virtual void OnLoadedHurtEffect(string path)
		{
		}

		protected override void OnResLoading(float progress)
		{
		}

		protected override void OnResLoading2(float progress)
		{
		}

		protected virtual ETTask LoadScene(Scene scene, GameScene sceneConf, Evt_SceneChangeLoadBattle args)
		{
			return ETTask.CompletedTask;
		}

		[AsyncStateMachine(typeof(<LoadCutScene>d__62))]
		protected unsafe virtual ETTask LoadCutScene(Scene scene, Evt_SceneChangeLoadBattle args)
		{
			<LoadCutScene>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ABattleResLoadEvent.<LoadCutScene>d__62*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnRunBegin(Scene scene, Evt_SceneChangeLoadBattle args)
		{
		}

		protected virtual void OnSceneAudio(Scene scene, GameScene sceneConf, Evt_SceneChangeLoadBattle args)
		{
		}

		[AsyncStateMachine(typeof(<Run>d__65))]
		protected unsafe override ETTask Run(Scene scene, Evt_SceneChangeLoadBattle args)
		{
			<Run>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ABattleResLoadEvent.<Run>d__65*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ApplySimulatePreBattle(Scene scene, BattleStateComponent battleStateComp)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleStateComponent)(battleStateComp)).IsSimulateMode())
					{
						return;
					}
					break;
				case 1:
					((BattleScriptComponent)(((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<BattleScriptComponent>())).preBattleType = (EPreBattleType)(0);
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<WaitPreInstantiate>d__67))]
		private unsafe ETTask WaitPreInstantiate()
		{
			<WaitPreInstantiate>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ABattleResLoadEvent.<WaitPreInstantiate>d__67*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitSerializedLoads>d__68))]
		private unsafe ETTask WaitSerializedLoads()
		{
			<WaitSerializedLoads>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ABattleResLoadEvent.<WaitSerializedLoads>d__68*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SyncLoadingSkills(Scene scene)
		{
			Log.Info((string)("SceneChangeLoadBattleEvent Run SyncLoadingSkill start"));
			((SkillMgrComponent)(((Entity)(((Scene)(scene)).CurrentScene())).GetOrAddComponent<SkillMgrComponent>())).SyncLoadingSkill();
			Log.Info((string)("SceneChangeLoadBattleEvent Run SyncLoadingSkill end"));
		}

		protected virtual void OnPreInstantiateLoaded()
		{
		}

		protected virtual void OnSerializedLoaded()
		{
		}

		protected virtual void OnTerrainBegin()
		{
		}

		protected virtual void OnTerrainLoaded()
		{
		}

		protected virtual void OnTerrainSkipped()
		{
		}

		[AsyncStateMachine(typeof(<InitTerrainIfNeeded>d__75))]
		private unsafe ETTask InitTerrainIfNeeded(Scene currentScene, Evt_SceneChangeLoadBattle args)
		{
			<InitTerrainIfNeeded>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.currentScene = currentScene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ABattleResLoadEvent.<InitTerrainIfNeeded>d__75*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ReleaseEventLists(Evt_SceneChangeLoadBattle args)
		{
						goto __obf_state_3_default;
			__obf_state_3_7:
				if (args.Cutscenes != null)
				{
					goto __obf_state_3_17;
				}
				goto IL_03a2;
			__obf_state_3_4:
				if (args.ListDependencyRes != null)
				{
					goto __obf_state_3_31;
				}
				goto IL_019f;
			__obf_state_3_27:
				ListPool<int>.Release((List<int>)(args.PSkillList));
				goto IL_029d;
			__obf_state_3_16:
				ListPool<int>.Release((List<int>)(args.CharacterIdList));
				goto IL_0202;
			__obf_state_3_default:
				if (args.CharacterIdList != null)
				{
					goto __obf_state_3_16;
				}
				goto IL_0202;
			__obf_state_3_8:
				if (args.AnimMetas != null)
				{
					goto __obf_state_3_15;
				}
				goto IL_01f7;
			__obf_state_3_0:
				if (args.FsmList != null)
				{
					goto __obf_state_3_2;
				}
				goto IL_009c;
			__obf_state_3_18:
				ListPool<string>.Release((List<string>)(args.EffectJsons));
				goto IL_0247;
			__obf_state_3_19:
				if (args.AnimBlends != null)
				{
					goto __obf_state_3_3;
				}
				goto IL_01cc;
			__obf_state_3_30:
				if (args.RefTimelineList != null)
				{
					goto __obf_state_3_24;
				}
				goto IL_0367;
			__obf_state_3_31:
				HashSetPool<string>.Release((HashSet<string>)(args.ListDependencyRes));
				goto IL_019f;
			__obf_state_3_11:
				if (args.EffectJsons != null)
				{
					goto __obf_state_3_18;
				}
				goto IL_0247;
			__obf_state_3_12:
				ListPool<int>.Release((List<int>)(args.RealCharacterIdList));
				return;
			__obf_state_3_25:
				if (args.ListRes != null)
				{
					goto __obf_state_3_28;
				}
				goto IL_03bf;
			__obf_state_3_10:
				ListPool<string>.Release((List<string>)(args.HurtEffects));
				goto IL_02c8;
			__obf_state_3_17:
				HashSetPool<string>.Release((HashSet<string>)(args.Cutscenes));
				goto IL_03a2;
			__obf_state_3_24:
				ListPool<string>.Release((List<string>)(args.RefTimelineList));
				goto IL_0367;
			__obf_state_3_2:
				ListPool<FSMLoadingData>.Release((List<FSMLoadingData>)(args.FsmList));
				goto IL_009c;
			__obf_state_3_15:
				ListPool<string>.Release((List<string>)(args.AnimMetas));
				goto IL_01f7;
			__obf_state_3_13:
				if (args.AnimDatas != null)
				{
					goto __obf_state_3_21;
				}
				goto IL_03ec;
			__obf_state_3_23:
				ListPool<int>.Release((List<int>)(args.MacroList));
				goto IL_0397;
			__obf_state_3_1:
				ListPool<RMDependency>.Release((List<RMDependency>)(args.Dependencies));
				goto IL_031d;
			__obf_state_3_5:
				if (args.Dependencies != null)
				{
					goto __obf_state_3_1;
				}
				goto IL_031d;
			__obf_state_3_20:
				if (args.PSkillList != null)
				{
					goto __obf_state_3_27;
				}
				goto IL_029d;
			__obf_state_3_26:
				if (args.SkillList != null)
				{
					goto __obf_state_3_6;
				}
				goto IL_00c7;
			__obf_state_3_29:
				if (args.MacroList != null)
				{
					goto __obf_state_3_23;
				}
				goto IL_0397;
			__obf_state_3_14:
				if (args.HurtEffects != null)
				{
					goto __obf_state_3_10;
				}
				goto IL_02c8;
			__obf_state_3_6:
				ListPool<int>.Release((List<int>)(args.SkillList));
				goto IL_00c7;
			__obf_state_3_21:
				ListPool<string>.Release((List<string>)(args.AnimDatas));
				goto IL_03ec;
			__obf_state_3_3:
				ListPool<string>.Release((List<string>)(args.AnimBlends));
				goto IL_01cc;
			__obf_state_3_22:
				if (args.RealCharacterIdList != null)
				{
					goto __obf_state_3_12;
				}
				return;
			__obf_state_3_28:
				{
					HashSetPool<string>.Release((HashSet<string>)(args.ListRes));
					goto IL_03bf;
				}
			IL_009c:
				goto __obf_state_3_26;
			IL_019f:
				goto __obf_state_3_14;
			IL_01f7:
				goto __obf_state_3_11;
			IL_00c7:
				goto __obf_state_3_20;
			IL_031d:
				goto __obf_state_3_25;
			IL_0397:
				goto __obf_state_3_30;
			IL_03ec:
				goto __obf_state_3_19;
			IL_02c8:
				goto __obf_state_3_7;
			IL_0202:
				goto __obf_state_3_0;
			IL_03bf:
				goto __obf_state_3_4;
			IL_029d:
				goto __obf_state_3_29;
			IL_0367:
				goto __obf_state_3_13;
			IL_01cc:
				goto __obf_state_3_8;
			IL_0247:
				goto __obf_state_3_5;
			IL_03a2:
				goto __obf_state_3_22;


		}
	}
}
