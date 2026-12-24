namespace VGame.Battle.Function
{
	public static class BattleContentLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadBattleContentAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			public Func<Scene, ETTask> setupUpperLayerComponents;

			public Action<Scene> preserveShowcasePositions;

			public System.Action createPreBattleStage;

			private Scene <currentScene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						0 => 9, 
						1 => 4, 
						2 => 0, 
						_ => 6, 
					};
					ETTask eTTask = default;
					Func<Scene, ETTask> func2 = default;
					ETTask eTTask2 = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a5;
						case 2:
						{
							((ETTask)(eTTask)).GetResult();
							BattleContentLoader.StopManualLogicTick((Scene)(clientScene));
							<currentScene>5__2 = ((Scene)(clientScene)).CurrentScene();
							Func<Scene, ETTask> func = setupUpperLayerComponents;
							if (func == null)
							{
								func2 = func;
								num2 = 8;
							}
							else
							{
								func2 = func;
								num2 = 11;
							}
							continue;
						}
						case 11:
							obj2 = func2(<currentScene>5__2);
							goto IL_0374;
						case 5:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0081;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0081;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleContentLoader.<LoadBattleContentAsync>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleContentLoader.<LoadBattleContentAsync>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 12:
							eTTask2 = (ETTask)obj;
							if (eTTask2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0153;
						case 8:
							obj2 = null;
							goto IL_0374;
						case 13:
							BattleContentLoader.SetupBattleComponents((Scene)(<currentScene>5__2));
							eTTask = ((ETTask)(BattleContentLoader.SetupBattleSkeletonAsync((Scene)(<currentScene>5__2), (Action<Scene>)(preserveShowcasePositions), (System.Action)(createPreBattleStage)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a5;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleContentLoader.<LoadBattleContentAsync>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02de;
						default:
							eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SceneChangeLoadBattle
							{
								Stage = (EBattleResStage)2,
								bSkipMainScene = ((byte)(0) != 0)
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_02de;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0153;
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0374:
							obj = obj2;
							num2 = 12;
							continue;
							IL_02de:
							num2 = 2;
							continue;
							IL_0153:
							num2 = 13;
							continue;
							IL_01a5:
							num2 = 14;
							continue;
							IL_0081:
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
		private struct <SetupBattleSkeletonAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene currentScene;

			public Action<Scene> preserveShowcasePositions;

			public System.Action createPreBattleStage;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 13 : 4);
					BattleScriptComponent battleScriptComponent2 = default;
					ETTask eTTask = default;
					BattleScriptComponent battleScriptComponent3 = default;
					BattleRecordComponent battleRecordComponent2 = default;
					Action<Scene> action2 = default;
					BattleScriptComponent battleScriptComponent5 = default;
					int num3 = default;
					while (true)
					{
						BattleScriptComponent battleScriptComponent7;
						int num4;
						BattleScriptComponent battleScriptComponent4;
						switch (num2)
						{
						case 12:
							battleScriptComponent7 = battleScriptComponent2;
							goto IL_02b0;
						case 0:
							((BattleScriptComponent)(BattleContentLoader.InitBattleTeams((Scene)(currentScene), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).PrepareRecordedBattle();
							((BattleSessionHost)(BattleSessionHost.Instance)).OnInitPreBattleCompleted((Scene)(currentScene));
							break;
						case 7:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0285;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleContentLoader.<SetupBattleSkeletonAsync>d__6*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0169;
						case 5:
							battleScriptComponent4 = battleScriptComponent3;
							if (createPreBattleStage != null)
							{
								battleScriptComponent3 = battleScriptComponent4;
								num2 = 3;
								continue;
							}
							goto IL_02d7;
						case 10:
							num4 = (((BattleRecordComponent)(battleRecordComponent2)).StartsAtFormalBattle ? 1 : 0);
							goto IL_0285;
						case 3:
							battleScriptComponent4 = battleScriptComponent3;
							createPreBattleStage();
							goto IL_02d7;
						case 8:
							battleScriptComponent7 = battleScriptComponent2;
							action2(currentScene);
							goto IL_02b0;
						case 9:
						{
							BattleScriptComponent battleScriptComponent6 = battleScriptComponent3;
							((BattleScriptComponent)(battleScriptComponent6)).SetPreBattleState((EPreBattleState)(6));
							eTTask = ((ETTask)(((BattleScriptComponent)(battleScriptComponent6)).InitPreBattle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0169;
						}
						case 11:
							battleScriptComponent4 = battleScriptComponent5;
							if (((BattleScriptComponent)(battleScriptComponent4)).preBattleType != EPreBattleType.NoPreBattle)
							{
								battleScriptComponent3 = battleScriptComponent4;
								num2 = 5;
								continue;
							}
							goto IL_02d7;
						case 6:
							num2 = ((num3 == 0) ? 2 : 0);
							continue;
						default:
						{
							BattleRecordComponent battleRecordComponent = ((Entity)(currentScene)).GetComponent<BattleRecordComponent>();
							if (battleRecordComponent == null)
							{
								battleRecordComponent2 = battleRecordComponent;
								num2 = 7;
							}
							else
							{
								battleRecordComponent2 = battleRecordComponent;
								num2 = 10;
							}
							continue;
						}
						case 2:
						{
							BattleScriptComponent battleScriptComponent = BattleContentLoader.InitBattleTeams((Scene)(currentScene), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							Action<Scene> action = preserveShowcasePositions;
							if (action == null)
							{
								action2 = action;
								battleScriptComponent2 = battleScriptComponent;
								num2 = 12;
							}
							else
							{
								action2 = action;
								battleScriptComponent2 = battleScriptComponent;
								num2 = 8;
							}
							continue;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02d7:
							battleScriptComponent3 = battleScriptComponent4;
							num2 = 9;
							continue;
							IL_0169:
							num2 = 1;
							continue;
							IL_0285:
							num3 = num4;
							num2 = 6;
							continue;
							IL_02b0:
							battleScriptComponent5 = battleScriptComponent7;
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

		public const bool DeferMainSceneToStage2 = true;

		[AsyncStateMachine(typeof(<LoadBattleContentAsync>d__1))]
		public unsafe static ETTask LoadBattleContentAsync(Scene clientScene, Func<Scene, ETTask> setupUpperLayerComponents = null, Action<Scene> preserveShowcasePositions = null, System.Action createPreBattleStage = null)
		{
			<LoadBattleContentAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.setupUpperLayerComponents = setupUpperLayerComponents;
			obj.preserveShowcasePositions = preserveShowcasePositions;
			obj.createPreBattleStage = createPreBattleStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleContentLoader.<LoadBattleContentAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void StartManualLogicTick(Scene clientScene)
		{
			int num = 1;
			WorldComponent worldComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					worldComponent = ((Entity)(((Scene)(clientScene)).CurrentScene())).GetComponent<WorldComponent>();
					if (worldComponent == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(((Entity)(clientScene)).RootDispatcher())).RegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(worldComponent.EnterFrameShowcase)), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static void StopManualLogicTick(Scene clientScene)
		{
			int num = 1;
			WorldComponent worldComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					worldComponent = ((Entity)(((Scene)(clientScene)).CurrentScene())).GetComponent<WorldComponent>();
					if (worldComponent == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(((Entity)(clientScene)).RootDispatcher())).UnRegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(worldComponent.EnterFrameShowcase)));
					return;
				}
				num = 0;
			}
		}

		public static void SetupBattleComponents(Scene currentScene)
		{
						goto __obf_state_9_default;
			__obf_state_9_1:
				((Entity)(currentScene)).AddComponent<BattlePlayerComponent, int>((1), (((byte)(0))) != 0);
				return;
			__obf_state_9_3:
				((Entity)(currentScene)).AddComponent<BattleStatisticComponent>((((byte)(0))) != 0);
				goto IL_0063;
			__obf_state_9_default:
				if (((Entity)(currentScene)).GetComponent<BattleStatisticComponent>() == null)
				{
					goto __obf_state_9_3;
				}
				goto IL_0063;
			__obf_state_9_0:
				{
					if (((Entity)(currentScene)).GetComponent<BattlePlayerComponent>() == null)
					{
						goto __obf_state_9_1;
					}
					return;
				}
			IL_0063:
				goto __obf_state_9_0;


		}

		internal static BattleScriptComponent InitBattleTeams(Scene currentScene, bool showPanel)
		{
			int num = 6;
			BattleExecutionContext battleExecutionContext = default;
			IBattleWorldOutput battleWorldOutput = default;
			TeamComponent teamComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					IBattleWorldOutput battleWorldOutput2 = ((BattleExecutionContext)(battleExecutionContext)).World;
					if (battleWorldOutput2 == null)
					{
						battleWorldOutput = battleWorldOutput2;
						num = 5;
					}
					else
					{
						battleWorldOutput = battleWorldOutput2;
						num = 4;
					}
					break;
				}
				case 1:
					num = 7;
					break;
				case 7:
				{
					BattleExecutionContext battleExecutionContext2 = ((Entity)(currentScene)).BattleContext();
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 8;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 3;
					}
					break;
				}
				case 0:
					((TeamComponent)(teamComponent2)).LogBattleReadinessAudit((string)("beforeInitBattleTeam"));
					goto case 1;
				default:
				{
					TeamComponent teamComponent = ((Entity)(currentScene)).GetComponent<TeamComponent>();
					if (teamComponent == null)
					{
						teamComponent2 = teamComponent;
						num = 1;
					}
					else
					{
						teamComponent2 = teamComponent;
						num = 0;
					}
					break;
				}
				case 4:
					((IBattleWorldOutput)(battleWorldOutput)).CommitAndPresent();
					goto case 5;
				case 5:
				case 8:
					num = 2;
					break;
				case 2:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(currentScene)).GetComponent<BattleScriptComponent>();
					((BattleScriptComponent)(battleScriptComponent)).InitBattleTeam(((((showPanel ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return battleScriptComponent;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<SetupBattleSkeletonAsync>d__6))]
		public unsafe static ETTask SetupBattleSkeletonAsync(Scene currentScene, Action<Scene> preserveShowcasePositions = null, System.Action createPreBattleStage = null)
		{
			<SetupBattleSkeletonAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.currentScene = currentScene;
			obj.preserveShowcasePositions = preserveShowcasePositions;
			obj.createPreBattleStage = createPreBattleStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleContentLoader.<SetupBattleSkeletonAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
