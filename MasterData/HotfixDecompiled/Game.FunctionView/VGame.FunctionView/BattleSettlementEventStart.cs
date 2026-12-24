namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class BattleSettlementEventStart : AAsyncEvent<Evt_BattleSettlementStart>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CommonSettle>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettleData settleData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(BattleSettleUtils.OpenBattleSettlementPanel((BattleSettleUtils.GetCommonSettleData((BattleSettleData)(settleData)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f2;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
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
							IL_00f2:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrologueBattleSettle>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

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
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							BattleSettleComponent battleSettleComponent = ((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<BattleSettleComponent>();
							eTTask = ((ETTask)(BattleSettleUtils.OpenBattleSettlementPanel((new BattleSettlementData
							{
								SettleData = ((BattleSettleComponent)(battleSettleComponent)).GetBattleSettleData()
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0112;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0112;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0112:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public BattleSettlementEventStart <>4__this;

			public Evt_BattleSettlementStart evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementEventStart battleSettlementEventStart = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 22, 
						2 => 19, 
						3 => 20, 
						4 => 12, 
						1 => 15, 
						_ => 18, 
					};
					ETTask eTTask = default;
					CDungeonConf cDungeonConf = default;
					CurrentScenesComponent currentScenesComponent = default;
					BattleSettleData battleSettleData = default;
					int num4 = default;
					int num3 = default;
					EDungeonType eDungeonType = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (BattleTestRuntimeContext.Active)
							{
								num2 = 9;
								break;
							}
							goto IL_0684;
						case 16:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 8:
							if (((CDungeonConf)(cDungeonConf)).FinishType == (EBattleFinishType)2)
							{
								goto IL_06f5;
							}
							goto IL_076a;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0746;
						case 6:
							((PVPArenaComponent)(((Entity)(this.scene)).PVPArenaComp())).OnBattleSettleStart();
							goto end_IL_0037;
						case 24:
						{
							long num5 = ((Entity)(((CurrentScenesComponent)(currentScenesComponent)).Scene)).Id;
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = this.scene;
							Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
							{
								sceneId = (int)num5
							};
							TraceRt.ViewEnter((354733946));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene3), (evt_EnterPVE));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								break;
							}
							goto IL_0404;
						}
						case 4:
							eTTask = ((ETTask)(((BattleSettlementEventStart)(battleSettlementEventStart)).CommonSettle((BattleSettleData)(battleSettleData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_0746;
						case 29:
							((CultivationComponent)(((Entity)(this.scene)).CultivationComp())).TransferToNextStageWhenBattleSettleStart((cfg.Cultivation.EScheduleStageType)(ExprUtility.Add((1441111153), (-1441110643))));
							goto end_IL_0037;
						case 1:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = ((Entity)(this.scene)).ClientScene();
							Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
							{
								dungeonID = num4,
								stageType = (CommonState)23,
								signalState = (SignalStateType)ExprUtility.Multiply((-1691519837), (0))
							};
							TraceRt.ViewEnter((176082449));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_BattleAudio));
							TraceRt.ViewExit();
							goto IL_06f5;
						}
						case 2:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 9:
							if (BattleTestRuntimeContext.SuppressNetwork)
							{
								goto end_IL_0037;
							}
							goto IL_0684;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0449;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 21:
							num3 = PlayerPrefs.GetInt((string)(BattleSettleConst.TestBattleSettleKey), (-1));
							num2 = ((num3 <= 0) ? 25 : 17);
							break;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04ac;
						case 25:
							currentScenesComponent = ((Entity)(((Entity)(this.scene)).ClientScene())).GetComponent<CurrentScenesComponent>();
							if (currentScenesComponent != null)
							{
								num2 = 24;
								break;
							}
							goto end_IL_0037;
						case 28:
						{
							Scene scene = ((Scene)(this.scene)).CurrentScene();
							BattleScriptComponentViewSystem.SetBattleHudLocked((Scene)(scene), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
							battleSettleData = ((BattleSettleComponent)(((Entity)(scene)).GetComponent<BattleSettleComponent>())).GetBattleSettleData();
							DungeonComponent dungeonComponent = ((Entity)(this.scene)).DungeonComp();
							num4 = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
							eDungeonType = ((DungeonComponent)(dungeonComponent)).GetDungeonType();
							Log.LogInfo((string)("[Battle][Settle] 战斗流程：开始结算，战斗 ID：{0}，战斗类型：{1}"), (num4), (EDungeonType)((int)eDungeonType));
							cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((num4));
							if (cDungeonConf != null)
							{
								num2 = 8;
								break;
							}
							goto IL_076a;
						}
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0250;
						case 17:
							eTTask = ((ETTask)(((BattleSettlementEventStart)(battleSettlementEventStart)).UseTestBattleSettle((Scene)(this.scene), (evt), (num3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0449;
						case 7:
							((CultivationComponent)(((Entity)(this.scene)).CultivationComp())).TransferToNextStageWhenBattleSettleStart((cfg.Cultivation.EScheduleStageType)(537900291 ^ 0x200FB563));
							goto end_IL_0037;
						case 23:
							eTTask = ((ETTask)(((BattleSettlementEventStart)(battleSettlementEventStart)).CommonSettle((BattleSettleData)(battleSettleData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								break;
							}
							goto IL_04ac;
						case 14:
							Log.LogWarning((string)("[Battle][Settle] 战斗流程：开始结算，未知战斗类型：{0}"), (EDungeonType)((int)eDungeonType));
							goto end_IL_0037;
						case 27:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0404;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 11:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 30:
							eTTask = ((ETTask)(((BattleSettlementEventStart)(battleSettlementEventStart)).PrologueBattleSettle((Scene)(this.scene), (BattleSettleData)(battleSettleData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 26;
								break;
							}
							goto IL_0250;
						case 26:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							{
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_0746:
							num2 = 5;
							break;
							IL_0250:
							num2 = 16;
							break;
							IL_076a:
							num2 = 1;
							break;
							IL_04ac:
							num2 = 10;
							break;
							IL_06f5:
							switch (eDungeonType)
							{
							case EDungeonType.Coach:
								num2 = 4;
								break;
							case EDungeonType.Unknown:
								num2 = 21;
								break;
							case EDungeonType.Cultivation:
								num2 = 29;
								break;
							default:
								num2 = 14;
								break;
							case EDungeonType.CultivationNight:
								num2 = 7;
								break;
							case EDungeonType.VtuberChallenge:
								num2 = 23;
								break;
							case EDungeonType.Prologue:
								num2 = 30;
								break;
							case EDungeonType.FairMatchPVP:
							case EDungeonType.CustomRoom:
							case EDungeonType.Ladder:
								num2 = 6;
								break;
							}
							break;
							IL_0449:
							num2 = 0;
							break;
							IL_0684:
							num2 = 28;
							break;
							IL_0404:
							num2 = 27;
							break;
						}
						continue;
						end_IL_0037:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UseTestBattleSettle>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public int testSettleResult;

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
					BattleSettleData battleSettleData = default;
					ETTask eTTask = default;
					BattleSettlementData battleSettlementData = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (battleSettleData.Characters != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_006c;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							BattleSettleComponent battleSettleComponent = ((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<BattleSettleComponent>();
							battleSettlementData = default;
							battleSettleData = ((BattleSettleComponent)(battleSettleComponent)).GetBattleSettleData();
							if (battleSettleData != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_006c;
						}
						case 5:
						{
							battleSettlementData.SettleData = battleSettleData;
							battleSettlementData.SettleData.MatchResult = (EBattleResultType)testSettleResult;
							BattleSettlementReward item = new BattleSettlementReward
							{
								RewardNameTextId = 300802,
								rewardNum = 3600,
								suffix = "PT"
							};
							BattleSettlementReward item2 = new BattleSettlementReward
							{
								RewardNameTextId = 300803,
								rewardNum = 120,
								suffix = ""
							};
							BattleSettlementUnlock item3 = new BattleSettlementUnlock
							{
								unlockName = "心得卡商店LV.2"
							};
							BattleSettlementUnlock item4 = new BattleSettlementUnlock
							{
								unlockName = "芯盒功能：模拟战"
							};
							BattleSettlementUnlock item5 = new BattleSettlementUnlock
							{
								unlockName = "训练区域：长岭图书馆，录音室"
							};
							battleSettlementData.RewardList = new List<BattleSettlementReward> { item, item2 };
							battleSettlementData.UnlockList = new List<BattleSettlementUnlock> { item3, item4, item5 };
							eTTask = ((ETTask)(BattleSettleUtils.OpenBattleSettlementPanel((battleSettlementData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0059;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						case 2:
							if (battleSettleData.Characters.Count != 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_006c;
						case 7:
							Log.Error((string)("[Settle] UseTestBattleSettle cached settle data is empty"));
							break;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0059:
							num2 = 4;
							continue;
							IL_006c:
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
		protected unsafe override ETTask Run(Scene scene, Evt_BattleSettlementStart evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettlementEventStart.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CommonSettle>d__1))]
		private unsafe ETTask CommonSettle(BattleSettleData settleData)
		{
			<CommonSettle>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.settleData = settleData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettlementEventStart.<CommonSettle>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UseTestBattleSettle>d__2))]
		private unsafe ETTask UseTestBattleSettle(Scene scene, Evt_BattleSettlementStart evt, int testSettleResult)
		{
			<UseTestBattleSettle>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.testSettleResult = testSettleResult;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettlementEventStart.<UseTestBattleSettle>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrologueBattleSettle>d__3))]
		private unsafe ETTask PrologueBattleSettle(Scene scene, BattleSettleData settleData)
		{
			<PrologueBattleSettle>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettlementEventStart.<PrologueBattleSettle>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
