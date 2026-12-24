namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class PVPShowPanelArenaPhaseChangeEvent_Handler : AAsyncEvent<PVPShowPanelArenaPhaseChangeEvent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReturnToLobbyEntryAsync>d__1 : IAsyncStateMachine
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
					int num2 = num switch
					{
						1 => 0, 
						2 => 5, 
						0 => 8, 
						_ => 3, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							Log.Warning((string)("[PVP] 进入玩法失败，返回大厅入口"));
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_027f;
						case 2:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0198;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0198;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027f;
						default:
							_ = YIUIComponent.ClientScene;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01f7;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f7;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01f7:
							num2 = 2;
							continue;
							IL_027f:
							num2 = 6;
							continue;
							IL_0198:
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

			public PVPShowPanelArenaPhaseChangeEvent args;

			public Scene scene;

			private PVPArenaComponent <arena>5__2;

			private object <>u__1;

			private bool <isEntry>5__3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					PVPPhaseEntity pVPPhaseEntity = default;
					ETTask eTTask = default;
					object obj;
					object obj2 = default;
					PVPBattleComponent pVPBattleComponent = default;
					PVPSettlementComponent pVPSettlementComponent2 = default;
					object obj3 = default;
					object obj4;
					int num2;
					switch (num)
					{
					default:
					{
						num2 = 2;
						EPVPArenaPhase toPhase = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								break;
							default:
								goto IL_00dc;
							case 0:
								Log.Error((string)("[PVP] ShowPanelArenaPhaseChange: PVPArenaComponent 缺失"));
								goto end_IL_0024;
							}
							break;
							IL_00dc:
							toPhase = args.ToPhase;
							<arena>5__2 = ((Entity)(scene)).PVPArenaComp();
							num2 = ((<arena>5__2 == null) ? 0 : 1);
						}
						pVPPhaseEntity = ((Entity)(<arena>5__2)).GetChild<PVPPhaseEntity>((((PVPArenaComponent)(<arena>5__2)).CurrentPhaseEntityId));
						switch (toPhase - ExprUtility.Xor((-2097817526), (-2097817525)))
						{
						case EPVPArenaPhase.None:
							goto IL_0119;
						case EPVPArenaPhase.CoreBoxSelect:
							goto IL_04eb;
						case EPVPArenaPhase.CharacterSelect:
							goto IL_07b7;
						case EPVPArenaPhase.PlayEntryAnim:
							goto IL_07c3;
						case EPVPArenaPhase.FinalSettlement:
							goto IL_0893;
						case EPVPArenaPhase.Battle:
							goto IL_08ab;
						case EPVPArenaPhase.RoomHall:
							goto IL_0a0d;
						case EPVPArenaPhase.PreBattle:
							goto IL_0b00;
						case EPVPArenaPhase.ShowEntry:
						case EPVPArenaPhase.CoreBoxMain:
						case EPVPArenaPhase.Matching:
						case EPVPArenaPhase.RoundSettlement:
							break;
						}
						goto end_IL_0024;
					}
					case 0:
					case 1:
					case 2:
						break;
					case 3:
						try
						{
							num2 = 0;
							PreBattleViewComponent preBattleViewComponent = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 5:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0539;
								case 4:
									preBattleViewComponent = ((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<PreBattleViewComponent>();
									if (preBattleViewComponent != null)
									{
										num2 = 3;
										break;
									}
									goto end_IL_0539;
								default:
									num2 = ((num == 3) ? 2 : 4);
									break;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_066d;
								case 3:
									{
										List<PVPBattleCharacterData> list = ((PVPArenaComponent)(<arena>5__2)).GetConfirmedSelectCharacters();
										List<PVPBattleCharacterData> list2 = ((PVPArenaComponent)(<arena>5__2)).GetRoundCandidateCharacters();
										eTTask = ((ETTask)(((PreBattleViewComponent)(preBattleViewComponent)).EnterPVPSelect((List<PVPBattleCharacterData>)(list), (List<PVPBattleCharacterData>)(list2)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 1;
											break;
										}
										goto IL_066d;
									}
									IL_066d:
									num2 = 5;
									break;
								}
								continue;
								end_IL_0539:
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
								case 0:
									if (<isEntry>5__3)
									{
										PVPEnterLoadProgress.End();
									}
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 12;
						goto IL_06eb;
					case 5:
						num2 = 5;
						goto IL_06eb;
					case 4:
						{
							num2 = 15;
							goto IL_06eb;
						}
						IL_0119:
						PVPEnterLoadProgress.Begin();
						break;
						IL_0b00:
						if (pVPPhaseEntity == null)
						{
							obj = null;
							goto IL_0bb3;
						}
						num2 = 8;
						goto IL_06eb;
						IL_0bb3:
						obj2 = obj;
						num2 = 6;
						goto IL_06eb;
						IL_06eb:
						while (true)
						{
							switch (num2)
							{
							case 22:
								Log.Error((string)("[PVP] RoundSettlement 阶段：PVPSettlementData 为空，跳过结算面板"));
								goto end_IL_0024;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_07ab;
							case 9:
								num = (<>1__state = 4);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 8:
								break;
							case 0:
								if (args.FromPhase == (EPVPArenaPhase)9)
								{
									num2 = 14;
									continue;
								}
								goto end_IL_0024;
							case 10:
								PVPEnterLoadProgress.Begin();
								PVPEnterLoadProgress.End();
								goto end_IL_0024;
							case 6:
								goto IL_084b;
							case 16:
								Log.Error((string)("[PVP] Battle 阶段：PVPBattleComponent 缺失"));
								goto end_IL_0024;
							case 21:
								goto IL_0876;
							case 3:
								goto IL_0882;
							case 20:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0024;
							case 11:
							{
								ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene4 = YIUIComponent.ClientScene;
								Evt_ShowUIPanel evt_ShowUIPanel2 = new Evt_ShowUIPanel
								{
									PanelName = "SelectCoreBoxPanel"
								};
								TraceRt.ViewEnter((255188604));
								((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene4), (evt_ShowUIPanel2));
								TraceRt.ViewExit();
								goto end_IL_0024;
							}
							case 14:
							{
								ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene3 = YIUIComponent.ClientScene;
								PVPShowPeakTeamEditorPanelEvent pVPShowPeakTeamEditorPanelEvent = new PVPShowPeakTeamEditorPanelEvent
								{
									Mode = 0
								};
								TraceRt.ViewEnter((ExprUtility.Multiply((-689975755), (-283555793))));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(clientScene3), (pVPShowPeakTeamEditorPanelEvent));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 17;
									continue;
								}
								goto IL_07ab;
							}
							case 13:
								((ETTask)(((PVPBattleComponent)(pVPBattleComponent)).StartBattle())).Coroutine();
								goto end_IL_0024;
							case 4:
								goto IL_09c8;
							case 15:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_089f;
							case 19:
								if (args.FromPhase == EPVPArenaPhase.None)
								{
									num2 = 10;
									continue;
								}
								goto end_IL_0024;
							case 18:
								goto IL_0a51;
							case 1:
								eTTask = ((ETTask)(BattleSettleUtils.OpenBattleSettlementPanel((BattleSettleUtils.GetPvpSettleData((BattleSettleData)(BattleSettleUtils.CreateSettleDataFromBattle(((((PVPArenaComponent)(<arena>5__2)).CurBattleIsWin ? ((byte)1) : ((byte)0))) != 0, (Scene)(((Scene)(scene)).CurrentScene())))))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_089f;
							case 17:
								num = (<>1__state = 5);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
							{
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene2 = YIUIComponent.ClientScene;
								Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
								{
									PanelName = "PVPSelectCharacterPanel"
								};
								TraceRt.ViewEnter((530795859));
								((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								goto end_IL_0024;
							}
							case 2:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0024;
							case 7:
								{
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									TraceRt.ViewEnter((42673107));
									((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
									TraceRt.ViewExit();
									goto end_IL_0024;
								}
								IL_089f:
								num2 = 20;
								continue;
								IL_07ab:
								num2 = 2;
								continue;
							}
							break;
							IL_0a51:
							PVPSettlementComponent pVPSettlementComponent = ((Entity)(pVPPhaseEntity)).GetComponent<PVPSettlementComponent>();
							if (pVPSettlementComponent == null)
							{
								pVPSettlementComponent2 = pVPSettlementComponent;
								num2 = 4;
							}
							else
							{
								pVPSettlementComponent2 = pVPSettlementComponent;
								num2 = 3;
							}
							continue;
							IL_0876:
							num2 = ((obj3 == null) ? 22 : 1);
							continue;
							IL_084b:
							pVPBattleComponent = (PVPBattleComponent)obj2;
							num2 = ((pVPBattleComponent != null) ? 13 : 16);
						}
						obj = ((Entity)(pVPPhaseEntity)).GetComponent<PVPBattleComponent>();
						goto IL_0bb3;
						IL_0a0d:
						num2 = 7;
						goto IL_06eb;
						IL_08ab:
						if (pVPPhaseEntity != null)
						{
							num2 = 18;
							goto IL_06eb;
						}
						obj4 = null;
						goto IL_0bdd;
						IL_09c8:
						obj4 = null;
						goto IL_0bdd;
						IL_0882:
						obj4 = ((PVPSettlementComponent)(pVPSettlementComponent2)).PVPSettlementData;
						goto IL_0bdd;
						IL_0893:
						num2 = 0;
						goto IL_06eb;
						IL_07c3:
						num2 = 11;
						goto IL_06eb;
						IL_07b7:
						num2 = 19;
						goto IL_06eb;
						IL_04eb:
						switch (0)
						{
						}
						<isEntry>5__3 = args.FromPhase == (EPVPArenaPhase)ExprUtility.Multiply((-1691519837), (0));
						if (<isEntry>5__3)
						{
							PVPEnterLoadProgress.Begin();
						}
						goto case 3;
						IL_0bdd:
						obj3 = obj4;
						num2 = 21;
						goto IL_06eb;
					}
					try
					{
						num2 = num switch
						{
							1 => 9, 
							0 => 12, 
							2 => 2, 
							_ => 3, 
						};
						ETTask<bool> eTTask3 = default;
						PreBattleViewComponent preBattleViewComponent2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask3 = ((ETTask<bool>)(((PVPArenaComponent)(<arena>5__2)).PVPArenaEnterConfirm())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask3)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_01fe;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask3;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
								return;
							case 7:
								((ETTask)(PVPShowPanelArenaPhaseChangeEvent_Handler.ReturnToLobbyEntryAsync())).Coroutine();
								break;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02d5;
							case 11:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 12:
								eTTask3 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01fe;
							case 4:
								eTTask = ((ETTask)(((PreBattleViewComponent)(preBattleViewComponent2)).EnterPVPSelect((List<PVPBattleCharacterData>)(((PVPArenaComponent)(<arena>5__2)).GetConfirmedSelectCharacters()), (List<PVPBattleCharacterData>)(((PVPArenaComponent)(<arena>5__2)).GetRoundCandidateCharacters())))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0359;
							case 13:
								num2 = ((!((ETTask<bool>)(eTTask3)).GetResult()) ? 7 : 10);
								continue;
							case 1:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 6:
								eTTask = ((ETTask)(((PVPArenaComponent)(<arena>5__2)).SwitchPhase((EPVPArenaPhase)(ExprUtility.Add((2018297415), (-2018297411)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_02d5;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0359;
							case 0:
								((ETTask)(eTTask)).GetResult();
								goto IL_03ba;
							case 10:
								PVPEnterLoadProgress.StageEnterConfirm();
								preBattleViewComponent2 = ((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<PreBattleViewComponent>();
								if (preBattleViewComponent2 != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_03ba;
							case 8:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_02d5:
								num2 = 8;
								continue;
								IL_03ba:
								num2 = 6;
								continue;
								IL_01fe:
								num2 = 13;
								continue;
								IL_0359:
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
							if (num < 0)
							{
								PVPEnterLoadProgress.End();
							}
							break;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<arena>5__2 = null;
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
		protected unsafe override ETTask Run(Scene scene, PVPShowPanelArenaPhaseChangeEvent args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPShowPanelArenaPhaseChangeEvent_Handler.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReturnToLobbyEntryAsync>d__1))]
		private unsafe static ETTask ReturnToLobbyEntryAsync()
		{
			<ReturnToLobbyEntryAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPShowPanelArenaPhaseChangeEvent_Handler.<ReturnToLobbyEntryAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
