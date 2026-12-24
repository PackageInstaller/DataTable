namespace VGame.UniScript.Impl
{
	[Obsolete("此类已废弃，不在维护。统一使用 AT_PlayCutscene")]
	public class AT_PlayGameEndCutsceneHandler : ASimpleTaskHandler<AT_PlayGameEndCutscene>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public Scene scene;

			public GameObject cutsceneObj;

			public int agentId;

			public int enemyId;

			internal void <PlayCutsceneAsync>b__0(Cutscene.StopMode stopMode)
			{
								goto __obf_state_28_default;
				__obf_state_28_default:
					if (ET.Singleton<ET.EventSystem>.Instance == null)
					{
						return;
					}
					goto __obf_state_28_3;
				__obf_state_28_0:
					((BattleSceneManager)(BattleSceneManager.Instance)).SetCurrentSceneActive((((byte)(1))) != 0);
					goto IL_00dd;
				__obf_state_28_3:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = this.scene;
						Evt_OnPlayGameEndCutsceneFinish evt_OnPlayGameEndCutsceneFinish = new Evt_OnPlayGameEndCutsceneFinish
						{
							cutscene = cutsceneObj,
							PlayerId = agentId,
							EnemyId = enemyId
						};
						TraceRt.ViewEnter((137268387));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_OnPlayGameEndCutsceneFinish));
						TraceRt.ViewExit();
						if ((UnityEngine.Object)(BattleSceneManager.Instance) != (UnityEngine.Object)(null))
						{
							goto __obf_state_28_0;
						}
						goto IL_00dd;
					}
				__obf_state_28_1:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)("music_battle_state"), (string)("None"));
						return;
					}
				IL_00dd:
					goto __obf_state_28_1;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCutsceneAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AT_PlayGameEndCutscene task;

			private <>c__DisplayClass1_0 <>8__1;

			private int <agentConfigId>5__2;

			private bool <bIsAttackOriginalMat>5__3;

			private bool <bIsHitOriginalMat>5__4;

			private int <attackTeamIdx>5__5;

			private Cutscene <cutscene>5__6;

			private object <>u__1;

			private int <i>5__7;

			private CharacterActorGroup <characterActorGroup>5__8;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					UnitView unitView2 = default;
					ETTask<GameObject> eTTask2 = default;
					int num4 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					ETTask eTTask = default;
					bool flag3 = default;
					bool flag2 = default;
					UnitView unitView = default;
					int num6 = default;
					int num5 = default;
					ICutsceneGroupPrepare cutsceneGroupPrepare = default;
					CutsceneGroup cutsceneGroup = default;
					int num9 = default;
					int num10 = default;
					CutsceneGroup cutsceneGroup2 = default;
					List<CutsceneGroup>.Enumerator enumerator;
					int num2;
					float num13 = default;
					switch (num)
					{
					default:
						num2 = 36;
						goto IL_0030;
					case 2:
						num2 = 31;
						goto IL_0030;
					case 0:
						num2 = 14;
						goto IL_0030;
					case 3:
						num2 = 25;
						goto IL_0030;
					case 1:
						num2 = 5;
						goto IL_0030;
					case 5:
						num2 = 3;
						goto IL_0b08;
					case 4:
						{
							num2 = 1;
							goto IL_0b08;
						}
						IL_0030:
						while (true)
						{
							int num8;
							int num7;
							switch (num2)
							{
							default:
								<>8__1 = new <>c__DisplayClass1_0();
								<>8__1.agentId = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
								if (<>8__1.agentId == 0)
								{
									goto end_IL_0748;
								}
								num2 = 18;
								continue;
							case 16:
								num8 = (((UnitView)(unitView2)).ChangeColor ? 1 : 0);
								goto IL_09f8;
							case 7:
								num8 = 0;
								goto IL_09f8;
							case 14:
								eTTask2 = (ETTask<GameObject>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0570;
							case 12:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 28:
								num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((<>8__1.agentId));
								if (num4 < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto end_IL_0748;
								}
								num2 = 2;
								continue;
							case 26:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 25:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03d8;
							case 8:
								if (<i>5__7 >= <cutscene>5__6.groups.Count)
								{
									goto IL_0179;
								}
								num2 = 9;
								continue;
							case 13:
							{
								Scene scene2 = <>8__1.scene;
								TraceRt.ViewEnter((53330224));
								BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
								TraceRt.ViewExit();
								battleWorldSnapshot = battleWorldSnapshot2;
								if (battleWorldSnapshot != null)
								{
									num2 = 28;
									continue;
								}
								goto end_IL_0748;
							}
							case 24:
								<bIsAttackOriginalMat>5__3 = (flag3 ? 1 : 0) == 0;
								<bIsHitOriginalMat>5__4 = (flag2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								goto IL_0525;
							case 34:
								num7 = (((UnitView)(unitView)).ChangeColor ? 1 : 0);
								goto IL_09ce;
							case 23:
								((ETTask)(eTTask)).GetResult();
								if (!<bIsHitOriginalMat>5__4)
								{
									num2 = 30;
									continue;
								}
								goto IL_0179;
							case 21:
								<>8__1.enemyId = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((num6));
								if (<>8__1.enemyId != 0)
								{
									num2 = 6;
									continue;
								}
								goto end_IL_0748;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_067a;
							case 15:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 17:
								<attackTeamIdx>5__5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num5));
								Log.LogInfo((string)("playgameendcutscene bIsAttackOriginalMat={0} bIsHitOriginalMat={1} bAttack={2} attackTeamIdx={3}"), ((<bIsAttackOriginalMat>5__3 ? ((byte)1) : ((byte)0))) != 0, ((<bIsHitOriginalMat>5__4 ? ((byte)1) : ((byte)0))) != 0, ((task.bAttack ? ((byte)1) : ((byte)0))) != 0, (<attackTeamIdx>5__5));
								eTTask2 = ((ETTask<GameObject>)(ResManager.InstantiatePrefabAsync((GameObject)(AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(task.res))), (Transform)(null), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask<GameObject>)(eTTask2)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_0570;
							case 31:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_073b;
							case 27:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								break;
							case 9:
								goto IL_0531;
							case 32:
								num7 = 0;
								goto IL_09ce;
							case 2:
								<agentConfigId>5__2 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4)).ConfigId;
								num5 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4)).Group;
								num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OtherTeamOf((num5));
								if (num6 == 0)
								{
									goto end_IL_0748;
								}
								num2 = 21;
								continue;
							case 29:
								<characterActorGroup>5__8.CharacterID = <agentConfigId>5__2;
								eTTask = ((ETTask)(((CharacterHostActorGroup)(<characterActorGroup>5__8)).Prepare())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 15;
									continue;
								}
								goto IL_067a;
							case 22:
								((ETTask)(eTTask)).GetResult();
								goto IL_04f5;
							case 1:
								eTTask = ((ETTask)(((ICutsceneGroupPrepare)(cutsceneGroupPrepare)).Prepare())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 26;
									continue;
								}
								goto IL_03d8;
							case 30:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = <>8__1.scene;
								Evt_ChangeEnemyMat evt_ChangeEnemyMat = new Evt_ChangeEnemyMat
								{
									CutsceneGroup = <characterActorGroup>5__8
								};
								TraceRt.ViewEnter((325112610));
								ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ChangeEnemyMat));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask3)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 27;
									continue;
								}
								goto IL_073b;
							}
							case 18:
								<>8__1.scene = BattleViewActor.Scene;
								if (<>8__1.scene == null)
								{
									goto end_IL_0748;
								}
								num2 = 13;
								continue;
							case 19:
								<bIsAttackOriginalMat>5__3 = (flag2 ? 1 : 0) == 0;
								<bIsHitOriginalMat>5__4 = (flag3 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								goto IL_0525;
							case 20:
								goto IL_07ae;
							case 3:
								goto IL_07be;
							case 35:
							{
								GameObject cutsceneObj = ((ETTask<GameObject>)(eTTask2)).GetResult();
								<>8__1.cutsceneObj = cutsceneObj;
								((Transform)(((GameObject)(<>8__1.cutsceneObj)).transform)).eulerAngles = (Vector3.zero);
								((Transform)(((GameObject)(<>8__1.cutsceneObj)).transform)).position = (Vector3.zero);
								((GameObject)(<>8__1.cutsceneObj)).Active((((byte)(0))) != 0);
								<cutscene>5__6 = ((GameObject)(<>8__1.cutsceneObj)).GetComponent<Cutscene>();
								bool flag = <attackTeamIdx>5__5 == 0;
								((CutsceneBlackboard)(<cutscene>5__6.Blackboard)).AddBoolParameter((string)("bAttack"), ((flag ? ((byte)1) : ((byte)0))) != 0);
								<i>5__7 = 0;
								goto IL_0262;
							}
							case 33:
								cutsceneGroupPrepare = cutsceneGroup as ICutsceneGroupPrepare;
								if (cutsceneGroupPrepare != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_04f5;
							case 11:
								((ETTask)(eTTask)).GetResult();
								goto IL_0179;
							case 6:
								goto IL_08f8;
							case 10:
							{
								<characterActorGroup>5__8 = null;
								int num3 = <i>5__7;
								<i>5__7 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0262;
							}
							case 0:
								goto end_IL_0030;
								IL_0262:
								num2 = 8;
								continue;
								IL_03d8:
								num2 = 22;
								continue;
								IL_04f5:
								num2 = 10;
								continue;
								IL_073b:
								num2 = 11;
								continue;
								IL_067a:
								num2 = 23;
								continue;
								IL_0570:
								num2 = 35;
								continue;
								IL_09ce:
								num9 = num7;
								num2 = 4;
								continue;
								IL_0525:
								num2 = 17;
								continue;
								IL_0179:
								num2 = 20;
								continue;
								IL_09f8:
								num10 = num8;
								num2 = 3;
								continue;
							}
							flag2 = (byte)num9 != 0;
							UnitView unitView3 = UnitViewRegistry.ViewOf((<>8__1.enemyId));
							if (unitView3 == null)
							{
								unitView2 = unitView3;
								num2 = 7;
							}
							else
							{
								unitView2 = unitView3;
								num2 = 16;
							}
							continue;
							IL_08f8:
							<bIsAttackOriginalMat>5__3 = (byte)(0) != 0;
							<bIsHitOriginalMat>5__4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							UnitView unitView4 = UnitViewRegistry.ViewOf((<>8__1.agentId));
							if (unitView4 == null)
							{
								unitView = unitView4;
								num2 = 32;
							}
							else
							{
								unitView = unitView4;
								num2 = 34;
							}
							continue;
							IL_07ae:
							if (!<bIsAttackOriginalMat>5__3)
							{
								num2 = 0;
								continue;
							}
							goto IL_0c29;
							IL_0531:
							cutsceneGroup = <cutscene>5__6.groups[<i>5__7];
							<characterActorGroup>5__8 = cutsceneGroup as CharacterActorGroup;
							num2 = ((UnityEngine.Object)(<characterActorGroup>5__8) ? 29 : 33);
							continue;
							IL_07be:
							flag3 = (byte)num10 != 0;
							num2 = (task.bAttack ? 19 : 24);
							continue;
							end_IL_0030:
							break;
						}
						cutsceneGroup2 = null;
						enumerator = <cutscene>5__6.groups.GetEnumerator();
						try
						{
							CutsceneGroup current = default;
							while (true)
							{
								IL_0a92:
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									case 3:
										if (((CutsceneGroup)(current)).Tag.Equals("attacker"))
										{
											num2 = 0;
											continue;
										}
										break;
									case 0:
										cutsceneGroup2 = current;
										goto end_IL_0a27;
									case 2:
										if (enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										goto end_IL_0a27;
									default:
										current = enumerator.Current;
										if (!string.IsNullOrEmpty(((CutsceneGroup)(current)).Tag))
										{
											num2 = 3;
											continue;
										}
										break;
									}
									goto IL_0a92;
									continue;
									end_IL_0a27:
									break;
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
										goto IL_0ad8;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0ad8:
								num2 = 0;
							}
						}
						num2 = 11;
						goto IL_0b08;
						IL_0c29:
						num2 = 7;
						goto IL_0b08;
						IL_0b08:
						while (true)
						{
							float num11;
							switch (num2)
							{
							case 12:
								num = (<>1__state = 5);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
							{
								float num12 = num13;
								task.RuntimeStartTimeOverride = null;
								((Cutscene)(<cutscene>5__6)).Play((num12), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
								{
																		goto __obf_state_29_default;
									__obf_state_29_default:
										if (ET.Singleton<ET.EventSystem>.Instance == null)
										{
											return;
										}
										goto __obf_state_29_3;
									__obf_state_29_0:
										((BattleSceneManager)(BattleSceneManager.Instance)).SetCurrentSceneActive((((byte)(1))) != 0);
										goto IL_00dd;
									__obf_state_29_3:
										{
											ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
											Scene scene4 = <>8__1.scene;
											Evt_OnPlayGameEndCutsceneFinish evt_OnPlayGameEndCutsceneFinish = new Evt_OnPlayGameEndCutsceneFinish
											{
												cutscene = <>8__1.cutsceneObj,
												PlayerId = <>8__1.agentId,
												EnemyId = <>8__1.enemyId
											};
											TraceRt.ViewEnter((137268387));
											((ET.EventSystem)(eventSystem3)).Publish((Scene)(scene4), (evt_OnPlayGameEndCutsceneFinish));
											TraceRt.ViewExit();
											if ((UnityEngine.Object)(BattleSceneManager.Instance) != (UnityEngine.Object)(null))
											{
												goto __obf_state_29_0;
											}
											goto IL_00dd;
										}
									__obf_state_29_1:
										{
											((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)("music_battle_state"), (string)("None"));
											return;
										}
									IL_00dd:
										goto __obf_state_29_1;


								})));
								eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_0c8b;
							}
							case 7:
								if ((UnityEngine.Object)(BattleSceneManager.Instance) != (UnityEngine.Object)(null))
								{
									num2 = 8;
									continue;
								}
								goto IL_0cc0;
							case 9:
								((ETTask)(eTTask)).GetResult();
								break;
							case 13:
								num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 6:
								if ((UnityEngine.Object)(((CutsceneGroup)(cutsceneGroup2)).actor))
								{
									num2 = 2;
									continue;
								}
								break;
							case 5:
							{
								((GameObject)(<>8__1.cutsceneObj)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								float? runtimeStartTimeOverride = task.RuntimeStartTimeOverride;
								if (runtimeStartTimeOverride.HasValue)
								{
									num11 = runtimeStartTimeOverride.GetValueOrDefault();
									goto IL_0e55;
								}
								num2 = 0;
								continue;
							}
							case 0:
								num11 = task.startTime;
								goto IL_0e55;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0c8b;
							case 8:
								((BattleSceneManager)(BattleSceneManager.Instance)).SetCurrentSceneActive((((byte)(0))) != 0);
								goto IL_0cc0;
							case 2:
							{
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene3 = <>8__1.scene;
								Evt_ChangeEnemyMat evt_ChangeEnemyMat2 = new Evt_ChangeEnemyMat
								{
									CutsceneGroup = cutsceneGroup2
								};
								TraceRt.ViewEnter((124551795));
								ETTask eTTask4 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene3), (evt_ChangeEnemyMat2));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask4)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 13;
									continue;
								}
								goto IL_0d10;
							}
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0d10;
							default:
								if ((UnityEngine.Object)(cutsceneGroup2))
								{
									num2 = 6;
									continue;
								}
								break;
							case 10:
								{
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0b08;
								}
								IL_0c8b:
								num2 = 10;
								continue;
								IL_0d10:
								num2 = 9;
								continue;
								IL_0cc0:
								num2 = 5;
								continue;
								IL_0e55:
								num13 = num11;
								num2 = 4;
								continue;
							}
							goto IL_0c29;
							continue;
							end_IL_0b08:
							break;
						}
						break;
						end_IL_0748:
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
					<cutscene>5__6 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<cutscene>5__6 = null;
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

		protected override void OnExecute(AT_PlayGameEndCutscene task)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)("music_battle_state"), (string)("end"));
			((ETTask)(((AT_PlayGameEndCutsceneHandler)(this)).PlayCutsceneAsync((AT_PlayGameEndCutscene)(task)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayCutsceneAsync>d__1))]
		private unsafe ETTask PlayCutsceneAsync(AT_PlayGameEndCutscene task)
		{
			<PlayCutsceneAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.task = task;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AT_PlayGameEndCutsceneHandler.<PlayCutsceneAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
