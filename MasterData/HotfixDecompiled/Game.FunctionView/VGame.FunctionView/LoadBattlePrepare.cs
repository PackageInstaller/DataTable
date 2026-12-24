namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class LoadBattlePrepare : AAsyncEvent<Evt_LoadBattlePrepare>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_LoadBattlePrepare evt;

			private PreBattleViewComponent <preBattleView>5__2;

			private Scene <currentScene>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 1);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
						{
							Scene scene4 = <currentScene>5__3;
							int num5 = num3;
							int num6 = 0;
							TraceRt.ViewEnter((126079502));
							BattleAPI.SetTeamState((Scene)(scene4), (num5), (ETeamState)(num6));
							TraceRt.ViewExit();
							Scene scene5 = <currentScene>5__3;
							int num7 = num3;
							TraceRt.ViewEnter((492112792));
							BattleAPI.ClearPassiveSkill((Scene)(scene5), (num7));
							TraceRt.ViewExit();
							BattleLineupGate.RebuildTeam((Scene)(<currentScene>5__3), (num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0293;
						}
						case 3:
							if (!((PreBattleViewComponent)(<preBattleView>5__2)).IsLoadedUnit)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
						{
							<currentScene>5__3 = ((Scene)(this.scene)).CurrentScene();
							Scene scene = <currentScene>5__3;
							TraceRt.ViewEnter((ExprUtility.Multiply((670437889), (1750549550))));
							BattleAPI.PreviewEnsureWorld((Scene)(scene));
							TraceRt.ViewExit();
							Scene scene2 = <currentScene>5__3;
							int num4 = 0;
							TraceRt.ViewEnter((260136525));
							BattleAPI.PreviewEnsureSimulation((Scene)(scene2), (num4));
							TraceRt.ViewExit();
							LoadBattlePrepare.SpawnTerrainInfo((Scene)(this.scene), (evt));
							((PreBattleViewComponent)(<preBattleView>5__2)).CreateStage();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = <currentScene>5__3;
							Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
							{
								state = (EPreBattleState)(0)
							};
							TraceRt.ViewEnter((426752920));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene3), (evt_PreBattleUIStateChange));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((TerrainViewComponent)(((Entity)(<currentScene>5__3)).GetComponent<TerrainViewComponent>())).WaitComplete())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_011b;
						}
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (PreviewSceneQuery.TryMyTeamId((Scene)(<currentScene>5__3), out *(int*)((UIntPtr)(&num3))))
							{
								num2 = 6;
								continue;
							}
							goto IL_0293;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<preBattleView>5__2 = ((Entity)(((Scene)(this.scene)).CurrentScene())).GetComponent<PreBattleViewComponent>();
							if (<preBattleView>5__2 != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011b;
						case 0:
							{
								((PreBattleViewComponent)(<preBattleView>5__2)).IsLoadedUnit = (((byte)(1))) != 0;
								break;
							}
							IL_0293:
							num2 = 0;
							continue;
							IL_011b:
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
					<preBattleView>5__2 = null;
					<currentScene>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<preBattleView>5__2 = null;
				<currentScene>5__3 = null;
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

		private static int distance = 1000;

		[AsyncStateMachine(typeof(<Run>d__1))]
		protected unsafe override ETTask Run(Scene scene, Evt_LoadBattlePrepare evt)
		{
			<Run>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LoadBattlePrepare.<Run>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SpawnTerrainInfo(Scene scene, Evt_LoadBattlePrepare evt)
		{
			int num = 4;
			(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) tuple = default;
			BattleSetupData battleSetupData = default;
			int num3 = default;
			bool item = default;
			DungeonComponent dungeonComponent = default;
			int num9 = default;
			int num6 = default;
			Scene scene3 = default;
			GameScene gameScene = default;
			object obj2 = default;
			IPCharacterEnum iPCharacterEnum = default;
			int num4 = default;
			while (true)
			{
				int num5;
				object obj;
				int num2;
				switch (num)
				{
				case 8:
					tuple = ((BattleSetupData)(battleSetupData)).TeamDatas[num3];
					item = tuple.Item2;
					num = ((dungeonComponent == null) ? 5 : 7);
					continue;
				case 2:
					num5 = 0;
					goto IL_0260;
				case 9:
					num9 = num6;
					if (num3 == 0)
					{
						obj = null;
						break;
					}
					num = 6;
					continue;
				default:
					scene3 = ((Scene)(scene)).CurrentScene();
					battleSetupData = ((PreBattleViewComponent)(((Entity)(scene3)).GetComponent<PreBattleViewComponent>())).PreviewSetup;
					dungeonComponent = ((Entity)(((Entity)(scene)).ClientScene())).GetComponent<DungeonComponent>();
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(scene3)).Id));
					if (evt.type != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						continue;
					}
					num5 = (int)evt.IPCharacterEnum;
					goto IL_0260;
				case 0:
				{
					CChallengeTeamConf cChallengeTeamConf = (CChallengeTeamConf)obj2;
					Scene scene2 = scene3;
					bool flag = num3 == 0;
					bool flag2 = item;
					int num7 = 1;
					int item2 = tuple.Item1;
					TeamSaveData item3 = tuple.Item3;
					VGame.Battle.Model.TeamExtraBuildData item4 = tuple.Item4;
					int num8 = num9;
					IPCharacterEnum iPCharacterEnum2 = iPCharacterEnum;
					int num10 = distance;
					TraceRt.ViewEnter((18511805));
					BattleAPI.PreviewCreateTeam((Scene)(scene2), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, (num7), (item2), (TeamSaveData)(item3), (VGame.Battle.Model.TeamExtraBuildData)(item4), (num8), (CChallengeTeamConf)(cChallengeTeamConf), (IPCharacterEnum)((int)iPCharacterEnum2), (num10));
					TraceRt.ViewExit();
					num3 += 1;
					goto IL_0038;
				}
				case 5:
					num2 = 0;
					goto IL_026e;
				case 3:
					iPCharacterEnum = (IPCharacterEnum)num4;
					num3 = 0;
					goto IL_0038;
				case 1:
					if (num3 >= ((BattleSetupData)(battleSetupData)).TeamDatas.Count)
					{
						return;
					}
					num = 8;
					continue;
				case 6:
					obj = ((TBChallengeTeamConf)(((Tables)(CfgManager.tables)).TBChallengeTeamConf)).GetOrDefault((((GameScene)(gameScene)).ChallengeTeamID));
					break;
				case 7:
					{
						num2 = ((DungeonComponent)(dungeonComponent)).GetFans(((((item ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						goto IL_026e;
					}
					IL_0260:
					num4 = num5;
					num = 3;
					continue;
					IL_026e:
					num6 = num2;
					num = 9;
					continue;
					IL_0038:
					num = 1;
					continue;
				}
				obj2 = obj;
				num = 0;
			}
		}
	}
}
