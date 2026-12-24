namespace VGame.YIUI.PVETeamEditor
{
	[PanelEvent]
	public sealed class PVETeamEditorPanel : PVETeamEditorPanelBase, IYIUIOpen<BattleTeamEditorPageData, cfg.Coach.CCoachLevel, int, int>, IYIUIOpen, IYIUIOpen<BattleTeamEditorPageData, VtuberChallengeEditorEntryData>
	{
		private enum EChallengeStep
		{
			TeamSelect,
			Ready
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <<RequestAndStartBattle>b__88_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			public PVETeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 4;
								break;
							}
							goto end_IL_0034;
						case 4:
							((PVETeamEditorPanelBase)(pVETeamEditorPanel)).OnEventClickChallengeAction();
							goto end_IL_0034;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ca;
						default:
							{
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_00ca;
							}
							IL_00ca:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0034:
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

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<OnEventClickChallengeAction>b__87_0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 0 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0090;
							default:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0090;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0090:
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
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

			public static readonly <>c <>9 = new <>c();

			public static Func<MessageBoxStyle, Func<ETTask>, ETTask> <>9__87_0;

			public static Action<Item_Tactic> <>9__140_0;

			[AsyncStateMachine(typeof(<<OnEventClickChallengeAction>b__87_0>d))]
			internal unsafe ETTask <OnEventClickChallengeAction>b__87_0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<OnEventClickChallengeAction>b__87_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			internal void <InitStrategyDetailsTips>b__140_0(Item_Tactic item)
			{
				((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)(0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass141_0
		{
			public int round;

			public int idx0;

			public int idx1;

			public int idx2;

			internal void <ShowStrategyDetailsTips>b__0(Item_Tactic item)
			{
				int num = 2;
				Item_Tactic item_Tactic2 = default;
				int num5 = default;
				Item_Tactic item_Tactic3 = default;
				int num6 = default;
				GameObject gameObject3 = default;
				GameObject gameObject = default;
				int num2 = default;
				while (true)
				{
					Item_Tactic item_Tactic;
					int num3;
					GameObject gameObject2;
					int num4;
					switch (num)
					{
					case 5:
						item_Tactic = item_Tactic2;
						num3 = ((num5 < round) ? 1 : 0);
						goto IL_0139;
					default:
						((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						num5 = YIUI_BattleTeamEditorComponentSystem.TacticSlotOrder((item.tacticData.idx), (idx0), (idx1), (idx2));
						if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
						{
							item_Tactic2 = item;
							num = 5;
						}
						else
						{
							item_Tactic2 = item;
							num = 1;
						}
						break;
					case 6:
					{
						((Item_Tactic)(item_Tactic3)).EnableMask((((byte)num6)) != 0);
						((Item_Tactic)(item)).EnableRightDragTag((((byte)(0))) != 0);
						GameObject ownerGameObject = item.OwnerGameObject;
						if (num5 >= 0)
						{
							gameObject3 = ownerGameObject;
							num = 4;
						}
						else
						{
							gameObject3 = ownerGameObject;
							num = 3;
						}
						break;
					}
					case 4:
						gameObject2 = gameObject3;
						num4 = ((((num5 > 2) ? 1 : 0) == 0) ? 1 : 0);
						goto IL_0161;
					case 3:
						gameObject2 = gameObject3;
						num4 = 0;
						goto IL_0161;
					case 1:
						item_Tactic = item_Tactic2;
						num3 = 0;
						goto IL_0139;
					case 0:
						{
							((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
							return;
						}
						IL_0161:
						num2 = num4;
						gameObject = gameObject2;
						num = 0;
						break;
						IL_0139:
						num6 = num3;
						item_Tactic3 = item_Tactic;
						num = 6;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass141_1
		{
			public int round;

			public int idx0;

			public int idx1;

			public int idx2;

			public bool hasRecommendedTactic;

			public TacticInfo recommendedTactic;

			internal void <ShowStrategyDetailsTips>b__1(Item_Tactic item)
			{
				int num = 0;
				bool flag2 = default;
				int num6 = default;
				int num5 = default;
				int num2 = default;
				while (true)
				{
					int num4;
					int num3;
					switch (num)
					{
					case 2:
						flag2 = (byte)num6 != 0;
						((Item_Tactic)(item)).EnableMask(((flag2 ? ((byte)1) : ((byte)0))) != 0);
						num = ((!hasRecommendedTactic) ? 4 : 1);
						break;
					case 6:
						num4 = ((num5 < round) ? 1 : 0);
						goto IL_0100;
					default:
						num5 = YIUI_BattleTeamEditorComponentSystem.TacticSlotOrder((item.tacticData.idx), (idx0), (idx1), (idx2));
						num = ((num5 >= 0) ? 6 : 5);
						break;
					case 4:
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_010d;
					case 5:
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0100;
					case 1:
						num3 = ((item.tacticData.idx == recommendedTactic.idx) ? 1 : 0);
						goto IL_010d;
					case 3:
						{
							bool flag = (byte)num2 != 0;
							((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((((flag2 ? 1 : 0) == 0) & flag) ? ((byte)1) : ((byte)0))) != 0);
							((Item_Tactic)(item)).EnableRightDragTag((((byte)(1))) != 0);
							((GameObject)(item.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							return;
						}
						IL_010d:
						num2 = num3;
						num = 3;
						break;
						IL_0100:
						num6 = num4;
						num = 2;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterBattleAsync>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public int session;

			private bool <started>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<started>5__2 = (byte)(0) != 0;
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_004c;
							}
							break;
						}
						break;
						IL_004c:
						num2 = 1;
					}
					try
					{
						num2 = ((num == 0) ? 8 : 7);
						ETTask eTTask = default;
						DungeonComponent dungeonComponent = default;
						object obj = default;
						Scene scene = default;
						while (true)
						{
							object obj2;
							switch (num2)
							{
							case 12:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 9:
								((ETTask)(eTTask)).GetResult();
								goto IL_01db;
							case 13:
								((ETTask)(eTTask)).GetResult();
								goto IL_01db;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015d;
							case 5:
								dungeonComponent = (DungeonComponent)obj;
								num2 = ((dungeonComponent != null) ? 3 : 0);
								continue;
							case 11:
								obj2 = ((Entity)(scene)).DungeonComp();
								goto IL_03ac;
							case 4:
								obj2 = null;
								goto IL_03ac;
							case 1:
								eTTask = ((ETTask)(((DungeonComponent)(dungeonComponent)).EnterVtuberChallengeBattleAsync((((byte)(0))) != 0, (((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_015d;
							default:
								num2 = ((num == (1)) ? 14 : 10);
								continue;
							case 3:
								num2 = (pVETeamEditorPanel._isVtuberChallengeMode ? 1 : 15);
								continue;
							case 15:
								eTTask = ((ETTask)(((DungeonComponent)(dungeonComponent)).EnterCoachBattleAsync((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0378;
							case 2:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
							{
								Log.Error((string)("[PVETeamEditor] 开始挑战失败：DungeonComponent 为空"));
								int num3 = 0;
								int num4 = 0;
								TraceRt.ViewEnter((25260975));
								UIHelper.ShowTips((string)("进入战斗失败，请稍后重试"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							case 14:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0378;
							case 10:
							{
								((ETTask)(((PVETeamEditorPanel)(pVETeamEditorPanel)).EnterWatchdogAsync((session)))).Coroutine();
								Scene clientScene = YIUIComponent.ClientScene;
								if (clientScene == null)
								{
									scene = clientScene;
									num2 = 4;
								}
								else
								{
									scene = clientScene;
									num2 = 11;
								}
								continue;
							}
							case 6:
								{
									<started>5__2 = (byte)(1) != 0;
									break;
								}
								IL_03ac:
								obj = obj2;
								num2 = 5;
								continue;
								IL_01db:
								num2 = 6;
								continue;
								IL_0378:
								num2 = 13;
								continue;
								IL_015d:
								num2 = 9;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception arg = ex;
							Log.Error((string)($"[PVETeamEditor] 开始挑战异常：{arg}"));
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((267894478));
							UIHelper.ShowTips((string)("进入战斗失败，请稍后重试"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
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
								if (session == pVETeamEditorPanel._enterSession)
								{
									num2 = 3;
									continue;
								}
								break;
							case 2:
								((PVETeamEditorPanel)(pVETeamEditorPanel)).ExitEnteringState();
								break;
							case 3:
								if (!<started>5__2)
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <EnterCoreBoxStepAsync>d__122 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private (TeamSaveData SaveData, VGame.Battle.Model.TeamExtraBuildData ExtraBuildData) <slotData>5__2;

			private int <waited>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 27);
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
					Scene scene = default;
					(TeamSaveData, VGame.Battle.Model.TeamExtraBuildData)? tuple2 = default;
					(TeamSaveData, VGame.Battle.Model.TeamExtraBuildData)? tuple3 = default;
					ETTask eTTask = default;
					VtuberRegionIconContext vtuberRegionIconContext = default;
					object obj9 = default;
					object obj7 = default;
					object obj5 = default;
					object obj3 = default;
					TeamSaveData teamSaveData = default;
					(int, int) regionIconSlot = default;
					int slotID = default;
					object obj11 = default;
					object obj12 = default;
					object obj8 = default;
					GloryMemoryComponent gloryMemoryComponent = default;
					while (true)
					{
						object obj13;
						object obj;
						object obj2;
						object obj4;
						(TeamSaveData, VGame.Battle.Model.TeamExtraBuildData)? tuple;
						switch (num2)
						{
						case 1:
							if (teamExtraBuildData == <slotData>5__2.ExtraBuildData)
							{
								num2 = 23;
								continue;
							}
							goto IL_0172;
						case 4:
							obj13 = ((Entity)(scene)).DungeonComp();
							goto IL_0644;
						case 7:
							tuple2 = tuple3;
							if (tuple2.HasValue)
							{
								num2 = 8;
								continue;
							}
							goto IL_0172;
						case 27:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c8;
						case 16:
						{
							VtuberRegionIconContext vtuberRegionIconContext2 = pVETeamEditorPanel._vtuberRegionIconContext;
							if (vtuberRegionIconContext2 == null)
							{
								vtuberRegionIconContext = vtuberRegionIconContext2;
								num2 = 28;
							}
							else
							{
								vtuberRegionIconContext = vtuberRegionIconContext2;
								num2 = 22;
							}
							continue;
						}
						case 3:
							if (!pVETeamEditorPanel._teamSwitchPending)
							{
								num2 = 9;
								continue;
							}
							goto IL_0172;
						case 30:
							obj = ((DungeonComponent)(obj9)).GetTeamExtraBuildData((((byte)(1))) != 0);
							goto IL_069e;
						case 31:
						{
							object obj6 = obj7;
							if (obj6 == null)
							{
								obj5 = obj6;
								obj3 = obj6;
								num2 = 0;
							}
							else
							{
								obj5 = obj6;
								obj3 = obj6;
								num2 = 2;
							}
							continue;
						}
						case 23:
						{
							IReadOnlyDictionary<Vector2_Int, (string, Color, int)> icons = ((VtuberRegionIconContext)(pVETeamEditorPanel._vtuberRegionIconContext)).Resolve((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("BoardEditorPanelPanel"), (TeamSaveData)(teamSaveData), (ExprUtility.Multiply((-1691519837), (0))), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (eBoardEditorOpenMode)(0), (BoardEditorRegionIconContext)(new BoardEditorRegionIconContext("PVETeamEditorPanel", icons)), (EWindowOpenOption)(0)))).Coroutine();
							goto IL_032c;
						}
						case 24:
							if (pVETeamEditorPanel._teamSwitchPending)
							{
								num2 = 29;
								continue;
							}
							goto IL_0375;
						case 34:
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("BoardEditorPanelPanel"), (TeamSaveData)(teamSaveData), (0), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (eBoardEditorOpenMode)(0), (string)("PVETeamEditorPanel"), (EWindowOpenOption)(0)))).Coroutine();
							goto IL_032c;
						case 32:
							((ETTask)(eTTask)).GetResult();
							<waited>5__3 += ExprUtility.Add((-2060908889), (2060908989));
							goto IL_05a9;
						case 0:
							obj2 = obj3;
							obj4 = null;
							goto IL_0672;
						case 5:
							obj13 = null;
							goto IL_0644;
						case 9:
						{
							regionIconSlot = pVETeamEditorPanel._regionIconSlot;
							int teamID = pVETeamEditorPanel._teamID;
							slotID = pVETeamEditorPanel._slotID;
							if (regionIconSlot.Item1 == teamID)
							{
								num2 = 12;
								continue;
							}
							goto IL_0172;
						}
						case 12:
							if (regionIconSlot.Item2 == slotID)
							{
								num2 = 16;
								continue;
							}
							goto IL_0172;
						case 14:
							if (((GameObject)(pVETeamEditorPanel.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 19;
								continue;
							}
							goto IL_0375;
						case 29:
							if (<waited>5__3 < 3000)
							{
								num2 = 25;
								continue;
							}
							goto IL_0375;
						default:
							if (!pVETeamEditorPanel._coreBoxOpening)
							{
								num2 = 33;
								continue;
							}
							break;
						case 11:
						{
							object obj10 = obj11;
							teamSaveData = (TeamSaveData)obj12;
							if (obj10 == null)
							{
								obj9 = obj10;
								num2 = 13;
							}
							else
							{
								obj9 = obj10;
								num2 = 30;
							}
							continue;
						}
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 33:
							<waited>5__3 = 0;
							goto IL_05a9;
						case 15:
							teamExtraBuildData = (VGame.Battle.Model.TeamExtraBuildData)obj8;
							num2 = ((teamSaveData == null) ? 21 : 10);
							continue;
						case 25:
							if ((UnityEngine.Object)(pVETeamEditorPanel.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 14;
								continue;
							}
							goto IL_0375;
						case 10:
							gloryMemoryComponent = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
							if (gloryMemoryComponent != null)
							{
								num2 = 18;
								continue;
							}
							break;
						case 2:
							obj2 = obj3;
							obj4 = ((DungeonComponent)(obj5)).GetTeamSaveData((((byte)(1))) != 0);
							goto IL_0672;
						case 22:
							tuple = vtuberRegionIconContext.TeamData;
							goto IL_06c8;
						case 13:
							obj = null;
							goto IL_069e;
						case 18:
							((GloryMemoryComponent)(gloryMemoryComponent)).BeginCellBoxEdit((pVETeamEditorPanel._teamID), (pVETeamEditorPanel._slotID), (TeamSaveData)(teamSaveData));
							pVETeamEditorPanel._coreBoxOpening = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							pVETeamEditorPanel._awaitingCoreBoxClose = (byte)(1) != 0;
							if (pVETeamEditorPanel._isVtuberChallengeMode)
							{
								num2 = 3;
								continue;
							}
							goto IL_0172;
						case 8:
							<slotData>5__2 = tuple2.GetValueOrDefault();
							if (teamSaveData == <slotData>5__2.SaveData)
							{
								num2 = 1;
								continue;
							}
							goto IL_0172;
						case 21:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((221504436));
							UIHelper.ShowTips((string)("暂无可挑战队伍"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 17:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 5;
							}
							else
							{
								scene = clientScene;
								num2 = 4;
							}
							continue;
						}
						case 28:
							tuple = null;
							goto IL_06c8;
						case 19:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Add((-2060908889), (2060908989))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_04c8;
						case 26:
							{
								((ETTask)(((PVETeamEditorPanel)(pVETeamEditorPanel)).WatchCoreBoxCloseAsync())).Coroutine();
								break;
							}
							IL_04c8:
							num2 = 32;
							continue;
							IL_0375:
							num2 = 17;
							continue;
							IL_032c:
							num2 = 26;
							continue;
							IL_06c8:
							tuple3 = tuple;
							num2 = 7;
							continue;
							IL_0172:
							num2 = 34;
							continue;
							IL_069e:
							obj8 = obj;
							num2 = 15;
							continue;
							IL_0644:
							obj7 = obj13;
							num2 = 31;
							continue;
							IL_0672:
							obj12 = obj4;
							obj11 = obj2;
							num2 = 11;
							continue;
							IL_05a9:
							num2 = 24;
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
					<slotData>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<slotData>5__2 = default;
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
		private struct <EnterWatchdogAsync>d__95 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public int session;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							Log.Error((string)("[PVETeamEditor] 进场超时仍未收到战斗侧信号，强制收界面"));
							pVETeamEditorPanel._countdownDone = (byte)(1) != 0;
							pVETeamEditorPanel._entryReady = (byte)(1) != 0;
							if (!((PVETeamEditorPanel)(pVETeamEditorPanel)).TryEnterClosing())
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						case 1:
							if (pVETeamEditorPanel._closeForBattle)
							{
								goto end_IL_0037;
							}
							num2 = 3;
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						case 2:
							((PVETeamEditorPanel)(pVETeamEditorPanel)).ExitEnteringState();
							goto end_IL_0037;
						case 5:
							if (session != pVETeamEditorPanel._enterSession)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (!pVETeamEditorPanel._enteringBattle)
							{
								goto end_IL_0037;
							}
							num2 = 5;
							break;
						default:
							{
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((35000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_00fc;
							}
							IL_00fc:
							num2 = 7;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <GetSlotDetailAsync>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData> <>t__builder;

			public int teamId;

			public int slotId;

			public PVETeamEditorPanel <>4__this;

			private GloryMemoryComponent <gloryMemory>5__2;

			private GloryMemorySlotDetailData <cached>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				GloryMemorySlotDetailData gloryMemorySlotDetailData;
				try
				{
					int num2 = ((num != 0) ? 9 : 2);
					GloryMemorySlotDetailData gloryMemorySlotDetailData2 = default;
					ETTask<bool> eTTask2 = default;
					ETTask<GloryMemorySlotDetailData> eTTask = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 14:
							if (pVETeamEditorPanel._runningComponent != null)
							{
								num2 = 1;
								continue;
							}
							gloryMemorySlotDetailData2 = null;
							goto IL_01ee;
						case 6:
							gloryMemorySlotDetailData = <cached>5__3;
							break;
						case 0:
							<cached>5__3 = ((GloryMemoryComponent)(<gloryMemory>5__2)).GetSlotDetailDataByTeamIdAndThirdKey((teamId), (slotId));
							flag = <cached>5__3 != null;
							if (!flag)
							{
								num2 = 12;
								continue;
							}
							goto IL_03b9;
						case 12:
							eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(<gloryMemory>5__2)).NetworkComp())).EnsureTeamDetailAsync((teamId), (((byte)(1))) != 0, (pVETeamEditorPanel._vtuberFeatureIpId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_026c;
						case 7:
							if (teamId != 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_02ae;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 8 : 7);
							continue;
						case 1:
							eTTask = ((ETTask<GloryMemorySlotDetailData>)(((CoachRunningComponent)(pVETeamEditorPanel._runningComponent)).GetTeamSlotDetailInfo((teamId), (slotId)))).GetAwaiter();
							if (!((ETTask<GloryMemorySlotDetailData>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0145;
						case 17:
							gloryMemorySlotDetailData = null;
							break;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_026c;
						case 5:
							gloryMemorySlotDetailData = ((GloryMemoryComponent)(<gloryMemory>5__2)).GetSlotDetailDataByTeamIdAndThirdKey((teamId), (slotId));
							break;
						case 8:
							eTTask = (ETTask<GloryMemorySlotDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						case 15:
							gloryMemorySlotDetailData2 = ((ETTask<GloryMemorySlotDetailData>)(eTTask)).GetResult();
							goto IL_01ee;
						case 10:
							num2 = (pVETeamEditorPanel._isVtuberChallengeMode ? 11 : 14);
							continue;
						case 19:
							if (slotId >= 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_02ae;
						case 11:
							<gloryMemory>5__2 = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
							num2 = ((<gloryMemory>5__2 == null) ? 17 : 0);
							continue;
						case 4:
							gloryMemorySlotDetailData = null;
							break;
						case 18:
							flag = (((ETTask<bool>)(eTTask2)).GetResult() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							goto IL_03b9;
						case 16:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							{
								gloryMemorySlotDetailData = gloryMemorySlotDetailData2;
								break;
							}
							IL_02ae:
							num2 = 4;
							continue;
							IL_01ee:
							num2 = 13;
							continue;
							IL_026c:
							num2 = 18;
							continue;
							IL_0145:
							num2 = 15;
							continue;
							IL_03b9:
							num2 = (flag ? 6 : 5);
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
					((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitStrategyDetailsTips>d__140 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 12);
					int num3 = default;
					Action<Item_Tactic> action2 = default;
					int num5 = default;
					object obj4 = default;
					BattleBuildConf battleBuildConf2 = default;
					object obj2 = default;
					Tips_StrategyDetails tips_StrategyDetails2 = default;
					ETTask eTTask = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					while (true)
					{
						Tips_StrategyDetails tips_StrategyDetails;
						object obj;
						BattleBuildConf battleBuildConf;
						object obj3;
						int num4;
						Action<Item_Tactic> action;
						switch (num2)
						{
						case 2:
						{
							BattleBuildConf battleBuildConf3 = YIUI_BattleTeamEditorComponentSystem.TeamConf((BattleWorldSnapshot)(YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot()), (num3));
							tips_StrategyDetails = ((PVETeamEditorPanel)(pVETeamEditorPanel)).MyStrategyDetailsTips;
							obj = null;
							battleBuildConf = battleBuildConf3;
							obj3 = null;
							num4 = num3;
							action = <>c.<>9__140_0;
							if (action == null)
							{
								action2 = action;
								num5 = num4;
								obj4 = obj3;
								battleBuildConf2 = battleBuildConf;
								obj2 = obj;
								tips_StrategyDetails2 = tips_StrategyDetails;
								num2 = 14;
								continue;
							}
							goto IL_03e6;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e8;
						case 8:
							if (((PVETeamEditorPanel)(pVETeamEditorPanel)).MyStrategyDetailsTips != null)
							{
								num2 = 15;
								continue;
							}
							break;
						case 16:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							((Tips_StrategyDetails)(((PVETeamEditorPanel)(pVETeamEditorPanel)).MyStrategyDetailsTips)).FreshDate();
							((PVETeamEditorPanel)(pVETeamEditorPanel)).MyStrategyDetailsTips.OnTacticOrderChanged = pVETeamEditorPanel.OnOutOfBattleTacticOrderChanged;
							break;
						case 14:
							tips_StrategyDetails = tips_StrategyDetails2;
							obj = obj2;
							battleBuildConf = battleBuildConf2;
							obj3 = obj4;
							num4 = num5;
							action = (<>c.<>9__140_0 = (Item_Tactic item) =>
							{
								((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel((((byte)(0))) != 0);
							});
							goto IL_03e6;
						case 13:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							PVETeamEditorPanel.ApplyMyStrategyDetailsBlue((Tips_StrategyDetails)(((PVETeamEditorPanel)(pVETeamEditorPanel)).MyStrategyDetailsTips));
							eTTask = ((ETTask)(((Tips_StrategyDetails)(((PVETeamEditorPanel)(pVETeamEditorPanel)).MyStrategyDetailsTips)).Init((BoardData)(yIUI_BattleTeamEditorComponent.MyBoardData), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.MyBattleConf), (TeamSaveData)(null), (0), (Action<Item_Tactic>)(new Action<Item_Tactic>(pVETeamEditorPanel.ApplyOutOfBattleMyTactic))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01f6;
						case 9:
							if (((PVETeamEditorPanel)(pVETeamEditorPanel)).MyStrategyDetailsTips != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 10:
							yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(pVETeamEditorPanel)).ViewComponent;
							if (yIUI_BattleTeamEditorComponent != null)
							{
								num2 = 4;
								continue;
							}
							break;
						default:
							num2 = ((num != (1)) ? 10 : 1);
							continue;
						case 5:
							eTTask = ((ETTask)(((Tips_StrategyDetails)(tips_StrategyDetails2)).Init((BoardData)(obj2), (BattleBuildConf)(battleBuildConf2), (TeamSaveData)(obj4), (num5), (Action<Item_Tactic>)(action2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_00e8;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f6;
						case 7:
							if (yIUI_BattleTeamEditorComponent.MyBattleConf != null)
							{
								num2 = 8;
								continue;
							}
							break;
						case 4:
							num2 = ((!((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).IsFromSaveData()) ? 0 : 7);
							continue;
						case 0:
							num3 = ((PVETeamEditorPanel)(pVETeamEditorPanel)).MyTeamId;
							if (num3 != 0)
							{
								num2 = 9;
								continue;
							}
							break;
						case 11:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01f6:
							num2 = 6;
							continue;
							IL_03e6:
							action2 = action;
							num5 = num4;
							obj4 = obj3;
							battleBuildConf2 = battleBuildConf;
							obj2 = obj;
							tips_StrategyDetails2 = tips_StrategyDetails;
							num2 = 5;
							continue;
							IL_00e8:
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
		private struct <OnCloseTween>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask2 = ((CommonTeamEditor)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UICommonTeamEditor)).PlayBattleHideAsync();
							goto IL_00ac;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f2;
						default:
							num2 = ((!pVETeamEditorPanel._closeForBattle) ? 3 : 1);
							continue;
						case 3:
							((CommonTeamEditor)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UICommonTeamEditor)).HideStrategyDetails();
							eTTask2 = ((UIAnimationAdapter)(((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UICommonTeamEditor)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0));
							goto IL_00ac;
						case 6:
						{
							ETTask[] array = new ETTask[2];
							array[0] = eTTask2;
							array[1] = ((UIAnimationAdapter)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0));
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01f2;
						}
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((PVETeamEditorPanel)(pVETeamEditorPanel)).SetEnteringMaskVisible((((byte)(0))) != 0);
								break;
							}
							IL_00ac:
							num2 = 6;
							continue;
							IL_01f2:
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
		private struct <OnOpen>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public cfg.Coach.CCoachLevel coachLevel;

			public int teamID;

			public int slotID;

			public BattleTeamEditorPageData pageData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							pVETeamEditorPanel._isVtuberChallengeMode = (byte)(0) != 0;
							pVETeamEditorPanel._challengeStep = (EChallengeStep)(1);
							pVETeamEditorPanel._coachLevel = coachLevel;
							pVETeamEditorPanel._teamID = teamID;
							pVETeamEditorPanel._slotID = slotID;
							pVETeamEditorPanel._vtuberFeatureIpId = ExprUtility.Multiply((-1691519837), (0));
							pVETeamEditorPanel._vtuberRegionIconContext = null;
							eTTask = ((ETTask<bool>)(((PVETeamEditorPanel)(pVETeamEditorPanel)).OpenWithData((BattleTeamEditorPageData)(pageData)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0121;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0121;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0121:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public VtuberChallengeEditorEntryData entryData;

			public BattleTeamEditorPageData pageData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask<bool> eTTask = default;
					PVETeamEditorPanel pVETeamEditorPanel13 = default;
					PVETeamEditorPanel pVETeamEditorPanel11 = default;
					object vtuberRegionIconContext = default;
					PVETeamEditorPanel pVETeamEditorPanel6 = default;
					VtuberChallengeEditorEntryData vtuberChallengeEditorEntryData = default;
					PVETeamEditorPanel pVETeamEditorPanel10 = default;
					int teamID = default;
					PVETeamEditorPanel pVETeamEditorPanel8 = default;
					PVETeamEditorPanel pVETeamEditorPanel12 = default;
					int slotID = default;
					PVETeamEditorPanel pVETeamEditorPanel3 = default;
					int vtuberFeatureIpId = default;
					PVETeamEditorPanel pVETeamEditorPanel2 = default;
					while (true)
					{
						PVETeamEditorPanel pVETeamEditorPanel4;
						int num3;
						PVETeamEditorPanel pVETeamEditorPanel5;
						object obj;
						PVETeamEditorPanel pVETeamEditorPanel7;
						int num4;
						PVETeamEditorPanel pVETeamEditorPanel9;
						int num5;
						switch (num2)
						{
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							pVETeamEditorPanel4 = pVETeamEditorPanel13;
							num3 = entryData.VtuberIpId;
							goto IL_02dc;
						case 4:
							pVETeamEditorPanel11._vtuberRegionIconContext = (VtuberRegionIconContext)vtuberRegionIconContext;
							pVETeamEditorPanel._regionIconSlot = (TeamId: pVETeamEditorPanel._teamID, SlotId: pVETeamEditorPanel._slotID);
							eTTask = ((ETTask<bool>)(((PVETeamEditorPanel)(pVETeamEditorPanel)).OpenWithData((BattleTeamEditorPageData)(pageData)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_00b5;
						case 12:
							pVETeamEditorPanel5 = pVETeamEditorPanel6;
							obj = vtuberChallengeEditorEntryData.RegionIconContext;
							goto IL_030c;
						case 2:
							pVETeamEditorPanel10._teamID = teamID;
							if (entryData == null)
							{
								pVETeamEditorPanel8 = pVETeamEditorPanel;
								num2 = 11;
							}
							else
							{
								pVETeamEditorPanel8 = pVETeamEditorPanel;
								num2 = 10;
							}
							continue;
						case 11:
							pVETeamEditorPanel7 = pVETeamEditorPanel8;
							num4 = 0;
							goto IL_02b0;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b5;
						case 8:
							pVETeamEditorPanel4 = pVETeamEditorPanel13;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02dc;
						case 6:
							pVETeamEditorPanel12._slotID = slotID;
							if (entryData == null)
							{
								pVETeamEditorPanel13 = pVETeamEditorPanel;
								num2 = 8;
							}
							else
							{
								pVETeamEditorPanel13 = pVETeamEditorPanel;
								num2 = 1;
							}
							continue;
						case 3:
						{
							pVETeamEditorPanel3._vtuberFeatureIpId = vtuberFeatureIpId;
							VtuberChallengeEditorEntryData vtuberChallengeEditorEntryData2 = entryData;
							if (vtuberChallengeEditorEntryData2 == null)
							{
								vtuberChallengeEditorEntryData = vtuberChallengeEditorEntryData2;
								pVETeamEditorPanel6 = pVETeamEditorPanel;
								num2 = 14;
							}
							else
							{
								vtuberChallengeEditorEntryData = vtuberChallengeEditorEntryData2;
								pVETeamEditorPanel6 = pVETeamEditorPanel;
								num2 = 12;
							}
							continue;
						}
						case 7:
							pVETeamEditorPanel9 = pVETeamEditorPanel2;
							num5 = 0;
							goto IL_0284;
						case 9:
							pVETeamEditorPanel9 = pVETeamEditorPanel2;
							num5 = entryData.TeamId;
							goto IL_0284;
						case 14:
							pVETeamEditorPanel5 = pVETeamEditorPanel6;
							obj = null;
							goto IL_030c;
						case 10:
							pVETeamEditorPanel7 = pVETeamEditorPanel8;
							num4 = entryData.SlotId;
							goto IL_02b0;
						default:
							pVETeamEditorPanel._isVtuberChallengeMode = (byte)(1) != 0;
							pVETeamEditorPanel._challengeStep = (EChallengeStep)(0);
							pVETeamEditorPanel._coachLevel = null;
							if (entryData == null)
							{
								pVETeamEditorPanel2 = pVETeamEditorPanel;
								num2 = 7;
							}
							else
							{
								pVETeamEditorPanel2 = pVETeamEditorPanel;
								num2 = 9;
							}
							continue;
						case 13:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_02dc:
							vtuberFeatureIpId = num3;
							pVETeamEditorPanel3 = pVETeamEditorPanel4;
							num2 = 3;
							continue;
							IL_0284:
							teamID = num5;
							pVETeamEditorPanel10 = pVETeamEditorPanel9;
							num2 = 2;
							continue;
							IL_030c:
							vtuberRegionIconContext = obj;
							pVETeamEditorPanel11 = pVETeamEditorPanel5;
							num2 = 4;
							continue;
							IL_00b5:
							num2 = 13;
							continue;
							IL_02b0:
							slotID = num4;
							pVETeamEditorPanel12 = pVETeamEditorPanel7;
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenTeamSelectionAsync>d__120 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel CS$<>8__locals4 = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 0 : 2);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_TeamSelectionPanel, TeamSelectionOpenParam>((TeamSelectionOpenParam)(new TeamSelectionOpenParam
									{
										TeamId = CS$<>8__locals4._teamID,
										SlotId = CS$<>8__locals4._slotID,
										OnNextStep = () =>
										{
											((ETTask)(((PVETeamEditorPanel)(CS$<>8__locals4)).EnterCoreBoxStepAsync())).Coroutine();
										}
									}), (EWindowOpenOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0117;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0117;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0117:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									CS$<>8__locals4._teamSelectionOpening = (byte)(0) != 0;
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenTeamSelectionForFlowAsync>d__117 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (!PVETeamEditorPanel.HasAnyTeam())
							{
								break;
							}
							goto IL_018f;
						case 6:
							num2 = ((!pVETeamEditorPanel.openTweenEnded) ? 8 : 1);
							continue;
						case 8:
							if (!((PVETeamEditorPanel)(pVETeamEditorPanel)).CanOpenTeamSelectionForFlow())
							{
								break;
							}
							num2 = 7;
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_018f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						case 7:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0151;
						case 1:
							if (!((PVETeamEditorPanel)(pVETeamEditorPanel)).CanOpenTeamSelectionForFlow())
							{
								break;
							}
							num2 = 0;
							continue;
						case 0:
							{
								((PVETeamEditorPanel)(pVETeamEditorPanel)).OpenTeamSelectionForFlow();
								break;
							}
							IL_0151:
							num2 = 5;
							continue;
							IL_018f:
							num2 = 6;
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
		private struct <OpenWithData>d__79 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public BattleTeamEditorPageData pageData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 11 : 6);
					PVETeamEditorPanel pVETeamEditorPanel2 = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
					PVETeamEditorPanel pVETeamEditorPanel4 = default;
					Scene scene = default;
					ETTask eTTask = default;
					DungeonComponent dungeonComponent = default;
					object obj2 = default;
					object obj3 = default;
					while (true)
					{
						PVETeamEditorPanel pVETeamEditorPanel3;
						object obj4;
						object obj;
						switch (num2)
						{
						case 7:
						{
							PVETeamEditorPanel pVETeamEditorPanel5 = pVETeamEditorPanel2;
							YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(pVETeamEditorPanel)).ViewComponent;
							if (yIUI_BattleTeamEditorComponent == null)
							{
								yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
								pVETeamEditorPanel4 = pVETeamEditorPanel5;
								num2 = 10;
							}
							else
							{
								yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
								pVETeamEditorPanel4 = pVETeamEditorPanel5;
								num2 = 2;
							}
							continue;
						}
						case 10:
							pVETeamEditorPanel3 = pVETeamEditorPanel4;
							obj4 = null;
							goto IL_0448;
						case 3:
							obj = null;
							goto IL_040a;
						case 0:
							obj = ((Entity)(scene)).DungeonComp();
							goto IL_040a;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							pVETeamEditorPanel3 = pVETeamEditorPanel4;
							obj4 = ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent2)).ToPageData();
							goto IL_0448;
						case 12:
							dungeonComponent = (DungeonComponent)obj2;
							pVETeamEditorPanel._isChallenge = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0) != null;
							((PVETeamEditorPanel)(pVETeamEditorPanel)).RegisterCoachCoreBoxEditSession();
							((PVETeamEditorPanel)(pVETeamEditorPanel)).ResetEnteringState();
							((GameObject)(((UnityEngine.Component)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_ComPVE_NoParticipatingTeamsRectTransform)).gameObject)).SetActive(((((pVETeamEditorPanel._isChallenge ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							((PVETeamEditorPanel)(pVETeamEditorPanel)).SetStrategyDetailsMask((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_ComPnl_LeftRectTransform)).gameObject)).SetActive(((pVETeamEditorPanel._isChallenge ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(((CommonTeamEditor)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UICommonTeamEditor)).MyStrategy)).u_ComItem_StrategySetRectTransform)).gameObject)).SetActive(((pVETeamEditorPanel._isChallenge ? ((byte)1) : ((byte)0))) != 0);
							pVETeamEditorPanel3 = pVETeamEditorPanel;
							obj4 = pageData;
							if (obj4 == null)
							{
								obj3 = obj4;
								pVETeamEditorPanel2 = pVETeamEditorPanel3;
								num2 = 7;
								continue;
							}
							goto IL_0448;
						default:
							((PVETeamEditorPanel)(pVETeamEditorPanel)).ResetCoreBoxState();
							pVETeamEditorPanel._isOpened = (byte)(1) != 0;
							pVETeamEditorPanel.openTweenEnded = (byte)(0) != 0;
							if (pVETeamEditorPanel._coachComponent != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_03e2;
						case 8:
						{
							pVETeamEditorPanel2._pageData = (BattleTeamEditorPageData)obj3;
							pVETeamEditorPanel._strategyDetailsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							pVETeamEditorPanel._closeForBattle = (byte)(0) != 0;
							pVETeamEditorPanel._mySlotDetailData = null;
							((CommonTeamEditor)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UICommonTeamEditor)).Open((BattleTeamEditorPageData)(pVETeamEditorPanel._pageData));
							((PVETeamEditorPanel)(pVETeamEditorPanel)).ApplyIdleProgressState();
							((PVETeamEditorPanel)(pVETeamEditorPanel)).ApplyTeamDetailWidgetVisible();
							((ETTask)(((PVETeamEditorPanel)(pVETeamEditorPanel)).RefreshMyTeamSlotDetailAsync())).Coroutine();
							((PVETeamEditorPanel)(pVETeamEditorPanel)).RefreshTeamSide((((byte)(1))) != 0, (DungeonComponent)(dungeonComponent));
							((PVETeamEditorPanel)(pVETeamEditorPanel)).RefreshTeamSide((((byte)(0))) != 0, (DungeonComponent)(dungeonComponent));
							Item_Battle_Rating[] array = new Item_Battle_Rating[2];
							array[ExprUtility.Multiply((-1691519837), (0))] = ((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UIItem_Battle_Rating_1;
							array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UIItem_Battle_Rating_2;
							PVETeamEditorPanel.PlayRatingShowAnim((array));
							eTTask = ((ETTask)(((PVETeamEditorPanel)(pVETeamEditorPanel)).InitStrategyDetailsTips())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00b1;
						}
						case 9:
							pVETeamEditorPanel._runningComponent = ((CoachComponent)(pVETeamEditorPanel._coachComponent)).RunningComp();
							goto IL_03e2;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b1;
						case 1:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 3;
							}
							else
							{
								scene = clientScene;
								num2 = 0;
							}
							continue;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((PVETeamEditorPanel)(pVETeamEditorPanel)).InitExplosivePoint();
								((PVETeamEditorPanel)(pVETeamEditorPanel)).ApplyChallengeStep();
								flag = (byte)(1) != 0;
								break;
							}
							IL_040a:
							obj2 = obj;
							num2 = 12;
							continue;
							IL_00b1:
							num2 = 4;
							continue;
							IL_0448:
							obj3 = obj4;
							pVETeamEditorPanel2 = pVETeamEditorPanel3;
							num2 = 8;
							continue;
							IL_03e2:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayEnterCountdownAsync>d__91 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public int session;

			private int <sec>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 16 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0257;
						case 15:
							if (!pVETeamEditorPanel._enteringBattle)
							{
								goto end_IL_0037;
							}
							num2 = 17;
							break;
						default:
							<sec>5__2 = 10;
							goto IL_036a;
						case 7:
							num2 = ((<sec>5__2 >= ExprUtility.Multiply((-1691519837), (0))) ? 15 : 4);
							break;
						case 18:
							pVETeamEditorPanel._countdownDone = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							if (!((PVETeamEditorPanel)(pVETeamEditorPanel)).TryEnterClosing())
							{
								num2 = 12;
								break;
							}
							goto end_IL_0037;
						case 17:
							if (session != pVETeamEditorPanel._enterSession)
							{
								goto end_IL_0037;
							}
							num2 = 11;
							break;
						case 13:
						{
							int num3 = <sec>5__2;
							<sec>5__2 = num3 - ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_036a;
						}
						case 14:
							if (session != pVETeamEditorPanel._enterSession)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							break;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_00d7;
						case 4:
							if (!pVETeamEditorPanel._enteringBattle)
							{
								goto end_IL_0037;
							}
							num2 = 14;
							break;
						case 3:
							((TMP_Text)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)($"{<sec>5__2}S");
							goto IL_011b;
						case 12:
							((PVETeamEditorPanel)(pVETeamEditorPanel)).ShowWaitingForEntry();
							goto end_IL_0037;
						case 6:
							if (<sec>5__2 > 0)
							{
								num2 = 5;
								break;
							}
							goto IL_0257;
						case 0:
							if (!pVETeamEditorPanel._closeForBattle)
							{
								num2 = 18;
								break;
							}
							goto end_IL_0037;
						case 11:
							if (pVETeamEditorPanel._closeForBattle)
							{
								goto end_IL_0037;
							}
							num2 = 9;
							break;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						case 9:
							if (!(UnityEngine.Object)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_ComBtn_TacticalAdjustmentUIButton) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								break;
							}
							goto end_IL_0037;
						case 10:
							{
								if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
								{
									num2 = 3;
									break;
								}
								goto IL_011b;
							}
							IL_036a:
							num2 = 7;
							break;
							IL_011b:
							num2 = 6;
							break;
							IL_0257:
							num2 = 13;
							break;
							IL_00d7:
							num2 = 1;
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
		private struct <RefreshMyTeamSlotDetailAsync>d__113 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask<GloryMemorySlotDetailData> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if ((UnityEngine.Object)(pVETeamEditorPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						case 5:
						{
							GloryMemorySlotDetailData mySlotDetailData = ((ETTask<GloryMemorySlotDetailData>)(eTTask)).GetResult();
							pVETeamEditorPanel._mySlotDetailData = mySlotDetailData;
							if (pVETeamEditorPanel._mySlotDetailData != null)
							{
								num2 = 4;
								continue;
							}
							break;
						}
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<GloryMemorySlotDetailData>)(((PVETeamEditorPanel)(pVETeamEditorPanel)).GetSlotDetailAsync((pVETeamEditorPanel._teamID), (pVETeamEditorPanel._slotID)))).GetAwaiter();
							if (!((ETTask<GloryMemorySlotDetailData>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0089;
						case 1:
							eTTask = (ETTask<GloryMemorySlotDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 2:
							{
								((PVETeamEditorPanel)(pVETeamEditorPanel)).ApplyMyTeamRating((Item_Battle_Rating)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UIItem_Battle_Rating_1));
								break;
							}
							IL_0089:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestAndStartBattle>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel CS$<>8__locals3 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).StartPveFightAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a5;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a5;
						case 3:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 1 : 2);
							continue;
						case 1:
						{
							CS$<>8__locals3._enteringBattle = (byte)(0) != 0;
							PopupData popupData = new PopupData
							{
								Title = Lang.GetText((300896), (((byte)(0))) != 0),
								ContentText = Lang.GetText((300897), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
								Style = (MessageBoxStyle)7,
								OkLabel = Lang.GetText((300898), (((byte)(0))) != 0),
								CancelLabel = Lang.GetText((300899), (((byte)(0))) != 0),
								PopupState = (CommonPopupState)(1),
								Callback = [AsyncStateMachine(typeof(<<RequestAndStartBattle>b__88_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
								{
									<<RequestAndStartBattle>b__88_0>d obj = default;
									obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj.<>4__this = CS$<>8__locals3;
									obj.style = style;
									obj.closeAction = closeAction;
									obj.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
								}
							};
							TraceRt.ViewEnter((63253748));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							break;
						}
						case 2:
							{
								((PVETeamEditorPanel)(CS$<>8__locals3)).DoEnterBattle();
								break;
							}
							IL_00a5:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <ShowChallengeTeam>d__109 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public int teamId;

			public int slotId;

			private bool <isVtuberChallenge>5__2;

			private VtuberRegionIconContext <regionContext>5__3;

			private GloryMemoryComponent <gloryMemory>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<isVtuberChallenge>5__2 = pVETeamEditorPanel._isVtuberChallengeMode;
							<regionContext>5__3 = pVETeamEditorPanel._vtuberRegionIconContext;
							break;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0066;
							}
							break;
						}
						break;
						IL_0066:
						num2 = 1;
					}
					try
					{
						num2 = ((num != 0) ? 29 : 7);
						ETTask<bool> eTTask2 = default;
						DungeonComponent dungeonComponent = default;
						YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
						GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
						ETTask<GloryMemorySlotDetailData> eTTask = default;
						GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
						DungeonComponent dungeonComponent3 = default;
						DungeonTeamData dungeonTeamData3 = default;
						DungeonTeamData dungeonTeamData5 = default;
						DungeonTeamData dungeonTeamData = default;
						DungeonComponent dungeonComponent7 = default;
						DungeonTeamData dungeonTeamData12 = default;
						DungeonTeamData dungeonTeamData11 = default;
						DungeonComponent dungeonComponent10 = default;
						DungeonTeamData dungeonTeamData16 = default;
						DungeonTeamData dungeonTeamData17 = default;
						TeamSaveData saveData = default;
						object obj2 = default;
						DungeonComponent dungeonComponent4 = default;
						DungeonTeamData dungeonTeamData7 = default;
						DungeonTeamData dungeonTeamData6 = default;
						object obj4 = default;
						while (true)
						{
							bool flag;
							DungeonComponent dungeonComponent2;
							DungeonTeamData dungeonTeamData2;
							DungeonTeamData dungeonTeamData4;
							object obj3;
							object obj;
							DungeonComponent dungeonComponent8;
							DungeonTeamData dungeonTeamData13;
							DungeonTeamData dungeonTeamData14;
							TeamSaveData teamSaveData;
							switch (num2)
							{
							case 27:
								eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(<gloryMemory>5__4)).NetworkComp())).EnsureTeamDetailAsync((teamId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (pVETeamEditorPanel._vtuberFeatureIpId)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_0613;
							case 3:
								((DungeonComponent)(dungeonComponent)).SetCoachDungeonData((CoachDungeonData)(new CoachDungeonData
								{
									GloryTeamId = teamId,
									GlorySlotId = slotId
								}));
								goto IL_027b;
							case 6:
								((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent2)).LoadMyTeamSaveData();
								goto case 15;
							case 11:
								gloryMemorySlotDetailData = ((ETTask<GloryMemorySlotDetailData>)(eTTask)).GetResult();
								gloryMemoryTeamBriefData = ((CoachRunningComponent)(pVETeamEditorPanel._runningComponent)).GetTeamBriefDataById((teamId));
								goto IL_03b7;
							case 20:
								flag = (((ETTask<bool>)(eTTask2)).GetResult() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								goto IL_0214;
							case 14:
								if (<gloryMemory>5__4 != null)
								{
									num2 = 12;
									continue;
								}
								goto IL_0481;
							case 1:
								eTTask = (ETTask<GloryMemorySlotDetailData>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0297;
							case 0:
								dungeonComponent2 = dungeonComponent3;
								dungeonTeamData2 = dungeonTeamData3;
								dungeonTeamData4 = dungeonTeamData5;
								obj3 = gloryMemoryTeamBriefData.BadgeDisplayList;
								goto IL_0837;
							case 10:
								<regionContext>5__3.TeamData = (dungeonComponent.PlayerTeamData.SaveData, dungeonComponent.PlayerTeamData.ExtraBuildData);
								pVETeamEditorPanel._regionIconSlot = (TeamId: teamId, SlotId: slotId);
								goto IL_0208;
							case 24:
								((PVETeamEditorPanel)(pVETeamEditorPanel)).RefreshFromComponent();
								((PVETeamEditorPanel)(pVETeamEditorPanel)).RefreshTeamSide((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (DungeonComponent)(dungeonComponent));
								goto IL_0475;
							case 36:
								obj = dungeonTeamData.SaveData;
								goto IL_0883;
							case 5:
								dungeonComponent2 = dungeonComponent3;
								dungeonTeamData2 = dungeonTeamData3;
								dungeonTeamData4 = dungeonTeamData5;
								obj3 = null;
								goto IL_0837;
							case 17:
								<gloryMemory>5__4 = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
								num2 = (<isVtuberChallenge>5__2 ? 33 : 25);
								continue;
							case 15:
								num2 = 16;
								continue;
							case 8:
								if (<regionContext>5__3 != pVETeamEditorPanel._vtuberRegionIconContext)
								{
									break;
								}
								num2 = 26;
								continue;
							case 7:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0613;
							case 28:
								dungeonComponent8 = dungeonComponent7;
								dungeonTeamData13 = dungeonTeamData12;
								dungeonTeamData14 = dungeonTeamData11;
								teamSaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(gloryMemorySlotDetailData.CellBox)).Info), (((byte)(1))) != 0, (ESaveDataSource)(ExprUtility.Add((2018297415), (-2018297411))));
								goto IL_07ff;
							case 18:
								((GloryMemoryComponent)(<gloryMemory>5__4)).BeginCellBoxEdit((teamId), (slotId), (TeamSaveData)(dungeonComponent.PlayerTeamData.SaveData));
								goto IL_0481;
							case 31:
								dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
								if (<isVtuberChallenge>5__2 != pVETeamEditorPanel._isVtuberChallengeMode)
								{
									break;
								}
								num2 = 8;
								continue;
							case 19:
							{
								DungeonComponent dungeonComponent9 = dungeonComponent10;
								DungeonTeamData dungeonTeamData15 = dungeonTeamData16;
								dungeonTeamData17.SaveData = saveData;
								dungeonTeamData15.ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(gloryMemorySlotDetailData.CellBox)).TeamExtraBuildData));
								if (gloryMemoryTeamBriefData == null)
								{
									dungeonTeamData5 = dungeonTeamData15;
									dungeonTeamData3 = dungeonTeamData15;
									dungeonComponent3 = dungeonComponent9;
									num2 = 5;
								}
								else
								{
									dungeonTeamData5 = dungeonTeamData15;
									dungeonTeamData3 = dungeonTeamData15;
									dungeonComponent3 = dungeonComponent9;
									num2 = 0;
								}
								continue;
							}
							case 23:
								obj = null;
								goto IL_0883;
							case 21:
								gloryMemorySlotDetailData = ((GloryMemoryComponent)(<gloryMemory>5__4)).GetSlotDetailDataByTeamIdAndThirdKey((teamId), (slotId));
								gloryMemoryTeamBriefData = ((GloryMemoryComponent)(<gloryMemory>5__4)).GetTeamBriefDataById((teamId));
								goto IL_03b7;
							case 9:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 37:
								dungeonComponent8 = dungeonComponent7;
								dungeonTeamData13 = dungeonTeamData12;
								dungeonTeamData14 = dungeonTeamData11;
								teamSaveData = ((GloryMemoryComponent)(<gloryMemory>5__4)).GetTeamSaveDataFromSlotDetail((GloryMemorySlotDetailData)(gloryMemorySlotDetailData), (((byte)(0))) != 0);
								goto IL_07ff;
							case 13:
							{
								pVETeamEditorPanel._mySlotDetailData = gloryMemorySlotDetailData;
								DungeonComponent dungeonComponent6 = dungeonComponent;
								DungeonTeamData dungeonTeamData10 = new DungeonTeamData();
								if (!<isVtuberChallenge>5__2)
								{
									dungeonTeamData11 = dungeonTeamData10;
									dungeonTeamData12 = dungeonTeamData10;
									dungeonComponent7 = dungeonComponent6;
									num2 = 28;
								}
								else
								{
									dungeonTeamData11 = dungeonTeamData10;
									dungeonTeamData12 = dungeonTeamData10;
									dungeonComponent7 = dungeonComponent6;
									num2 = 37;
								}
								continue;
							}
							case 26:
								if (<isVtuberChallenge>5__2 != (((DungeonComponent)(dungeonComponent)).GetDungeonType() == (EDungeonType)8))
								{
									break;
								}
								num2 = 22;
								continue;
							case 16:
								if (!<isVtuberChallenge>5__2)
								{
									num2 = 14;
									continue;
								}
								goto IL_0481;
							case 34:
								if (obj2 != null)
								{
									num2 = 18;
									continue;
								}
								goto IL_0481;
							case 4:
								((DungeonComponent)(dungeonComponent)).UpdateVtuberGloryTeamSlot((teamId), (slotId));
								goto IL_027b;
							case 2:
							{
								YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(pVETeamEditorPanel)).ViewComponent;
								if (yIUI_BattleTeamEditorComponent == null)
								{
									yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
									num2 = 15;
								}
								else
								{
									yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
									num2 = 6;
								}
								continue;
							}
							case 32:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 30:
							{
								DungeonComponent dungeonComponent5 = dungeonComponent4;
								DungeonTeamData dungeonTeamData8 = dungeonTeamData7;
								DungeonTeamData dungeonTeamData9 = dungeonTeamData6;
								GloryMemoryDungeonData gloryData = ServerDataConverter.GetGloryMemoryDungeonData((IEnumerable<int>)(obj4));
								TraceRt.ViewDirect((165994882));
								dungeonTeamData9.GloryData = gloryData;
								((DungeonComponent)(dungeonComponent5)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData8), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								if (<regionContext>5__3 != null)
								{
									num2 = 10;
									continue;
								}
								goto IL_0208;
							}
							case 22:
								num2 = ((!<isVtuberChallenge>5__2) ? 3 : 4);
								continue;
							case 25:
								eTTask = ((ETTask<GloryMemorySlotDetailData>)(((CoachRunningComponent)(pVETeamEditorPanel._runningComponent)).GetTeamSlotDetailInfo((teamId), (slotId)))).GetAwaiter();
								if (!((ETTask<GloryMemorySlotDetailData>)(eTTask)).IsCompleted)
								{
									num2 = 32;
									continue;
								}
								goto IL_0297;
							case 33:
								flag = <gloryMemory>5__4 == null;
								if (!flag)
								{
									num2 = 27;
									continue;
								}
								goto IL_0214;
							case 12:
							{
								DungeonTeamData playerTeamData = dungeonComponent.PlayerTeamData;
								if (playerTeamData == null)
								{
									dungeonTeamData = playerTeamData;
									num2 = 23;
								}
								else
								{
									dungeonTeamData = playerTeamData;
									num2 = 36;
								}
								continue;
							}
							default:
								num2 = ((num != (1)) ? 17 : 1);
								continue;
							case 35:
								{
									<gloryMemory>5__4 = null;
									break;
								}
								IL_0883:
								obj2 = obj;
								num2 = 34;
								continue;
								IL_0208:
								num2 = 2;
								continue;
								IL_0837:
								obj4 = obj3;
								dungeonTeamData6 = dungeonTeamData4;
								dungeonTeamData7 = dungeonTeamData2;
								dungeonComponent4 = dungeonComponent2;
								num2 = 30;
								continue;
								IL_0297:
								num2 = 11;
								continue;
								IL_027b:
								num2 = 13;
								continue;
								IL_0481:
								num2 = 24;
								continue;
								IL_0214:
								if (flag)
								{
									break;
								}
								num2 = 21;
								continue;
								IL_03b7:
								if (gloryMemorySlotDetailData != null)
								{
									num2 = 31;
									continue;
								}
								goto IL_0475;
								IL_0613:
								num2 = 20;
								continue;
								IL_0475:
								num2 = 35;
								continue;
								IL_07ff:
								saveData = teamSaveData;
								dungeonTeamData17 = dungeonTeamData14;
								dungeonTeamData16 = dungeonTeamData13;
								dungeonComponent10 = dungeonComponent8;
								num2 = 19;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 1:
								pVETeamEditorPanel._teamSwitchPending = (byte)(0) != 0;
								break;
							case 2:
								if (<regionContext>5__3 == pVETeamEditorPanel._vtuberRegionIconContext)
								{
									num2 = 1;
									continue;
								}
								break;
							case 0:
								if (<isVtuberChallenge>5__2 == pVETeamEditorPanel._isVtuberChallengeMode)
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<regionContext>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<regionContext>5__3 = null;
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
		private struct <ShowStrategyDetailsTips>d__141 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			public bool isMine;

			private Tips_StrategyDetails <tips>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 18, 
						1 => 28, 
						3 => 27, 
						0 => 0, 
						_ => 19, 
					};
					<>c__DisplayClass141_0 obj2 = default;
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					BattleBuildConf battleBuildConf2 = default;
					<>c__DisplayClass141_1 obj = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					ETTask eTTask = default;
					BattleBuildConf battleBuildConf = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					bool flag = default;
					while (true)
					{
						switch (num2)
						{
						case 29:
							obj2 = new <>c__DisplayClass141_0();
							obj2.round = ((PVETeamEditorPanel)(pVETeamEditorPanel)).curRound;
							battleWorldSnapshot2 = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
							battleBuildConf2 = YIUI_BattleTeamEditorComponentSystem.TeamConf((BattleWorldSnapshot)(battleWorldSnapshot2), (((PVETeamEditorPanel)(pVETeamEditorPanel)).EnemyTeamId));
							if (battleBuildConf2 != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_0486;
						case 6:
						{
							int num4 = ((PVETeamEditorPanel)(pVETeamEditorPanel)).MyTeamId;
							int num5 = ((PVETeamEditorPanel)(pVETeamEditorPanel)).EnemyTeamId;
							obj.hasRecommendedTactic = YIUI_BattleTeamEditorComponentSystem.TryGetRecommendedTactic((BattleWorldSnapshot)(battleWorldSnapshot), (num4), (obj.round), (num5), out obj.recommendedTactic);
							YIUI_BattleTeamEditorComponentSystem.ReadTacticSlotIdx((BattleWorldSnapshot)(battleWorldSnapshot), (num4), out obj.idx0, out obj.idx1, out obj.idx2);
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(null), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(null), (num4), (Action<Item_Tactic>)(new Action<Item_Tactic>(obj.<ShowStrategyDetailsTips>b__1))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_0417;
						}
						case 25:
							if (yIUI_BattleTeamEditorComponent.EnemyBattleConf != null)
							{
								num2 = 23;
								continue;
							}
							goto IL_031d;
						case 3:
							if (isMine)
							{
								num2 = 26;
								continue;
							}
							goto IL_0464;
						case 17:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = pVETeamEditorPanel.OnOutOfBattleTacticOrderChanged;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(1))) != 0);
							flag = (byte)(1) != 0;
							goto IL_031d;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 24:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (!isMine)
							{
								num2 = 9;
								continue;
							}
							goto IL_0470;
						case 22:
							((PVETeamEditorPanel)(pVETeamEditorPanel)).SetStrategyDetailsTipsDragInteractable((Tips_StrategyDetails)(<tips>5__2), ((isMine ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0486;
						case 21:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = null;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)(0))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(0))) != 0);
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_0486;
						case 10:
							if (!isMine)
							{
								num2 = 25;
								continue;
							}
							goto IL_031d;
						case 9:
							if (((PVETeamEditorPanel)(pVETeamEditorPanel)).EnemyTeamId != 0)
							{
								num2 = 29;
								continue;
							}
							goto IL_0470;
						case 14:
							if (((PVETeamEditorPanel)(pVETeamEditorPanel)).MyTeamId != 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_0486;
						case 27:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0417;
						case 26:
							if (yIUI_BattleTeamEditorComponent.MyBattleConf != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0464;
						case 2:
							PVETeamEditorPanel.ApplyMyStrategyDetailsBlue((Tips_StrategyDetails)(<tips>5__2));
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(yIUI_BattleTeamEditorComponent.MyBoardData), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.MyBattleConf), (TeamSaveData)(null), (0), (Action<Item_Tactic>)(new Action<Item_Tactic>(pVETeamEditorPanel.ApplyOutOfBattleMyTactic))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_08a3;
						case 5:
							if (<tips>5__2 == null)
							{
								break;
							}
							num2 = 16;
							continue;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							flag = (byte)(0) != 0;
							num2 = ((!((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).IsFromSaveData()) ? 8 : 3);
							continue;
						case 20:
						{
							int num3 = ((PVETeamEditorPanel)(pVETeamEditorPanel)).EnemyTeamId;
							YIUI_BattleTeamEditorComponentSystem.ReadTacticSlotIdx((BattleWorldSnapshot)(battleWorldSnapshot2), (num3), out obj2.idx0, out obj2.idx1, out obj2.idx2);
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(null), (BattleBuildConf)(battleBuildConf2), (TeamSaveData)(null), (num3), (Action<Item_Tactic>)(new Action<Item_Tactic>(obj2.<ShowStrategyDetailsTips>b__0))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0897;
						}
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0897;
						case 1:
							if (isMine)
							{
								num2 = 14;
								continue;
							}
							goto IL_0486;
						case 28:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025b;
						case 13:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(pVETeamEditorPanel)).ViewComponent;
							<tips>5__2 = ((PVETeamEditorPanel)(pVETeamEditorPanel)).GetStrategyDetailsTips(((isMine ? ((byte)1) : ((byte)0))) != 0);
							if (yIUI_BattleTeamEditorComponent == null)
							{
								break;
							}
							num2 = 5;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_08a3;
						case 12:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = null;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)(0))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_031d;
						case 7:
							((ETTask)(eTTask)).GetResult();
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)(1))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(1))) != 0);
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_0486;
						case 15:
							obj = new <>c__DisplayClass141_1();
							obj.round = ((PVETeamEditorPanel)(pVETeamEditorPanel)).curRound;
							battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
							battleBuildConf = YIUI_BattleTeamEditorComponentSystem.TeamConf((BattleWorldSnapshot)(battleWorldSnapshot), (((PVETeamEditorPanel)(pVETeamEditorPanel)).MyTeamId));
							if (battleBuildConf != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0486;
						case 23:
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(null), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.EnemyBattleConf), (TeamSaveData)(null), (ExprUtility.Multiply((-1691519837), (0))), (Action<Item_Tactic>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_025b;
						case 30:
							{
								((Tips_StrategyDetails)(<tips>5__2)).FreshDate();
								((PVETeamEditorPanel)(pVETeamEditorPanel)).SetStrategyDetailsTipsDragInteractable((Tips_StrategyDetails)(<tips>5__2), ((isMine ? ((byte)1) : ((byte)0))) != 0);
								pVETeamEditorPanel._strategyDetailsVisible = (byte)(1) != 0;
								pVETeamEditorPanel._strategyDetailsIsMine = isMine;
								((CommonTeamEditor)(((PVETeamEditorPanelBase)(pVETeamEditorPanel)).u_UICommonTeamEditor)).ShowStrategyDetails(((isMine ? ((byte)1) : ((byte)0))) != 0);
								((PVETeamEditorPanel)(pVETeamEditorPanel)).SetStrategyDetailsMask((((byte)(1))) != 0);
								break;
							}
							IL_0486:
							if (!flag)
							{
								break;
							}
							num2 = 30;
							continue;
							IL_0470:
							num2 = 1;
							continue;
							IL_025b:
							num2 = 12;
							continue;
							IL_0897:
							num2 = 21;
							continue;
							IL_0417:
							num2 = 7;
							continue;
							IL_0464:
							num2 = 10;
							continue;
							IL_08a3:
							num2 = 17;
							continue;
							IL_031d:
							num2 = 22;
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
					<tips>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<tips>5__2 = null;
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
		private struct <WatchCoreBoxCloseAsync>d__123 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVETeamEditorPanel <>4__this;

			private int <i>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVETeamEditorPanel pVETeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 18);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (pVETeamEditorPanel._awaitingCoreBoxClose)
							{
								num2 = 6;
								continue;
							}
							goto IL_00a5;
						case 14:
							if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)(1))) != 0))
							{
								num2 = 4;
								continue;
							}
							goto IL_02eb;
						case 19:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((100), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_037f;
						case 13:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__2;
							<i>5__2 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01d2;
						}
						default:
							num2 = ((num != (1)) ? 8 : 17);
							continue;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto IL_02eb;
						case 8:
							<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01d2;
						case 16:
							if (pVETeamEditorPanel._awaitingCoreBoxClose)
							{
								num2 = 14;
								continue;
							}
							goto IL_02eb;
						case 10:
							if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)(1))) != 0))
							{
								goto IL_009c;
							}
							num2 = 12;
							continue;
						case 15:
							if (<i>5__2 < ExprUtility.Add((-2060908889), (2060908989)))
							{
								num2 = 9;
								continue;
							}
							goto IL_009c;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							Log.Error((string)("[PVETeamEditor] 芯盒面板未能打开，直接进入就绪阶段"));
							goto IL_02eb;
						case 7:
							if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)(1))) != 0))
							{
								goto IL_00a5;
							}
							num2 = 1;
							continue;
						case 9:
							if (pVETeamEditorPanel._awaitingCoreBoxClose)
							{
								num2 = 10;
								continue;
							}
							goto IL_009c;
						case 6:
							if ((UnityEngine.Object)(pVETeamEditorPanel.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_00a5;
						case 1:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((100), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_028b;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_037f;
						case 2:
							{
								((PVETeamEditorPanel)(pVETeamEditorPanel)).CompleteCoreBoxStep();
								break;
							}
							IL_01d2:
							num2 = 15;
							continue;
							IL_028b:
							num2 = 11;
							continue;
							IL_037f:
							num2 = 13;
							continue;
							IL_009c:
							num2 = 16;
							continue;
							IL_00a5:
							num2 = 2;
							continue;
							IL_02eb:
							num2 = 0;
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

		private BattleTeamEditorPageData _pageData;

		private string helpText = "";

		private bool _strategyDetailsVisible;

		private bool _strategyDetailsIsMine;

		private bool _closeForBattle;

		private CoachComponent _coachComponent;

		private CoachRunningComponent _runningComponent;

		private cfg.Coach.CCoachLevel _coachLevel;

		private int _teamID;

		private int _slotID;

		private int _vtuberFeatureIpId;

		private VtuberRegionIconContext _vtuberRegionIconContext;

		private (int TeamId, int SlotId) _regionIconSlot;

		private bool _isChallenge;

		private bool _isVtuberChallengeMode;

		private const int TextIdUnrevealed = 302094;

		private const int TextIdAdjustCoreBox = 1500097;

		private const string RandomExplosionIconPath = "BattleModule/img_round_none.png";

		private const int EnterCountdownSeconds = 10;

		private const int EnterWatchdogMs = 35000;

		private const int TextIdWaitingForEntry = 300880;

		private const int TextStartFightFailedTitle = 300896;

		private const int TextStartFightFailedContent = 300897;

		private const int TextStartFightFailedConfirm = 300898;

		private const int TextStartFightFailedCancel = 300899;

		private bool _enteringBattle;

		private int _enterBlockCode;

		private int _enterSession;

		private bool _countdownDone;

		private bool _entryReady;

		private EChallengeStep _challengeStep = (EChallengeStep)(1);

		private bool _awaitingCoreBoxClose;

		private bool _coreBoxOpening;

		private bool _teamSelectionOpening;

		private bool _teamSwitchPending;

		private GloryMemorySlotDetailData _mySlotDetailData;

		private bool _myTeamDirty;

		private bool _isOpened;

		private bool openTweenEnded;

		private Tips_StrategyDetails MyStrategyDetailsTips => ((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyStrategyDetailsTips;

		private Tips_StrategyDetails EnemyStrategyDetailsTips => ((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyStrategyDetailsTips;

		private RectTransform u_ComNode_TipRectTransform => ((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComNode_TipRectTransform;

		private TextMeshProUGUI u_ComTxt_Round_NumTextMeshProUGUI => ((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Round_NumTextMeshProUGUI;

		private TextMeshProUGUI u_ComTxt_ExplosivePoint_1TextMeshProUGUI => ((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI;

		private Image u_ComImg_Explosive_IconImage => ((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComImg_Explosive_IconImage;

		private TextMeshProUGUI u_ComTxt_Explosive_DetailTextMeshProUGUI => ((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Explosive_DetailTextMeshProUGUI;

		private UIStateBinder u_ComTitleUIStateBinder => ((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTitleUIStateBinder;

		private BattleTeamEditorPanelController _controller
		{
			get
			{
				int num = 0;
				CommonTeamEditor commonTeamEditor = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return ((CommonTeamEditor)(commonTeamEditor)).Controller;
					}
					CommonTeamEditor commonTeamEditor2 = ((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					if (commonTeamEditor2 == null)
					{
						commonTeamEditor = commonTeamEditor2;
						num = 1;
					}
					else
					{
						commonTeamEditor = commonTeamEditor2;
						num = 2;
					}
				}
			}
		}

		private YIUI_BattleTeamEditorComponent ViewComponent => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();

		private int MyTeamId
		{
			get
			{
				int num = 0;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 2:
						return ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).GetMyTeamId();
					}
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((PVETeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent2 == null)
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 1;
					}
					else
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 2;
					}
				}
			}
		}

		private int EnemyTeamId
		{
			get
			{
				int num = 2;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
						return ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).GetEnemyTeamId();
					}
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((PVETeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent2 == null)
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 1;
					}
					else
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 0;
					}
				}
			}
		}

		private int curRound
		{
			get
			{
				int num = 0;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return 0;
					case 1:
						return yIUI_BattleTeamEditorComponent.CurRound;
					}
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((PVETeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent2 == null)
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 2;
					}
					else
					{
						yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
						num = 1;
					}
				}
			}
		}

		public bool IsVtuberChallengeMode => _isVtuberChallengeMode;

		public int VtuberFeatureIpId => _vtuberFeatureIpId;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((PVETeamEditorPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("Character");
			lstRes.Add("Skill");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExplosivePoint.prefab");
		}

		protected override void Initialize()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnGloryMemoryCoreBoxSaved)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				_coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
				((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Bind((IBattleTeamEditorDataSource)(new BattleTeamEditorDataSource(((PVETeamEditorPanel)(this)).ViewComponent)));
				((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnCloseRequested = () =>
				{
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
				};
				((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnDataChanged = () =>
				{
					((PVETeamEditorPanel)(this)).SaveCoachTeamDataToCoreBox((YIUI_BattleTeamEditorComponent)(((PVETeamEditorPanel)(this)).ViewComponent));
					((PVETeamEditorPanel)(this)).RefreshFromComponent();
				};
				((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsRequested = (bool isMine) =>
				{
					((ETTask)(((PVETeamEditorPanel)(this)).ShowStrategyDetailsTips(((isMine ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
				};
				((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsClosed = () =>
				{
					_strategyDetailsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((PVETeamEditorPanel)(this)).SetStrategyDetailsMask((((byte)(0))) != 0);
				};
				((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnHelpClicked = OnEventBtn_HelpAction;
				((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnMyTeamDetailClicked = OnEventClickCheckTeamAction;
				((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnEnemyTeamDetailClicked = OnEventEnemyDetailAction;
				((TMP_Text)(((PVETeamEditorPanelBase)(this)).u_ComTxt_CompleteTextMeshProUGUI)).text = (string)("开始挑战");
				((TMP_Text)(((PVETeamEditorPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)("开始挑战");
				helpText = ((cfg.common.Text)(((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((ExprUtility.Multiply((-1021032391), (-734212329)))))).Zh;
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 6;
					break;
				case 8:
					((PVETeamEditorPanel)(this)).RestoreInterruptedRoleShow();
					return;
				case 11:
					num = 9;
					break;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent10 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent10 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent10;
						num = 18;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent10;
						num = 4;
					}
					break;
				}
				case 3:
					((PVETeamEditorPanel)(this)).RefreshMyTeamFromGloryMemory();
					goto IL_0193;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent5;
						num = 14;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent5;
						num = 13;
					}
					break;
				}
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent4)).RegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)), (((byte)(0))) != 0);
					goto case 11;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent9;
						num = 10;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent9;
						num = 12;
					}
					break;
				}
				case 7:
					((EventDispatcherComponent)(eventDispatcherComponent7)).RegisterEvent((Action<Evt_CoachConfirmChallengeTeam>)(new Action<Evt_CoachConfirmChallengeTeam>(ChangeChallengeTeam)), (((byte)(0))) != 0);
					goto case 1;
				case 10:
					num = 15;
					break;
				case 17:
				{
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent8 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent8;
						num = 11;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent8;
						num = 5;
					}
					break;
				}
				case 14:
					num = 17;
					break;
				case 9:
				{
					EventDispatcherComponent eventDispatcherComponent6 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 1;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent6;
						num = 7;
					}
					break;
				}
				case 16:
					if (_isOpened)
					{
						num = 8;
						break;
					}
					return;
				case 15:
					if (_myTeamDirty)
					{
						num = 3;
						break;
					}
					goto IL_0193;
				case 12:
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<OnClosePanelStart>)(new Action<OnClosePanelStart>(OnPanelCloseStart)), (((byte)(0))) != 0);
					goto case 10;
				case 13:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 14;
				case 18:
					num = 0;
					break;
				case 4:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_BattleEntryReady>)(new Action<Evt_BattleEntryReady>(OnCloseBattleEntryPanel)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto case 18;
					}
					IL_0193:
					num = 16;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num = 9;
					break;
				case 8:
				{
					EventDispatcherComponent eventDispatcherComponent10 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent10 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent10;
						num = 14;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent10;
						num = 12;
					}
					break;
				}
				case 14:
					num = 6;
					break;
				case 1:
					num = 3;
					break;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_BattleEntryReady>)(new Action<Evt_BattleEntryReady>(OnCloseBattleEntryPanel)));
					goto case 13;
				case 11:
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_CoachConfirmChallengeTeam>)(new Action<Evt_CoachConfirmChallengeTeam>(ChangeChallengeTeam)));
					goto case 1;
				case 7:
					return;
				case 10:
					num = 8;
					break;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent6 = eventDispatcherComponent9;
						num = 1;
					}
					else
					{
						eventDispatcherComponent6 = eventDispatcherComponent9;
						num = 11;
					}
					break;
				}
				default:
				{
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent8 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent8;
						num = 10;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent8;
						num = 0;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)));
					goto case 10;
				case 9:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent5;
						num = 7;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent5;
						num = 4;
					}
					break;
				}
				case 12:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)));
					goto case 14;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 13;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<OnClosePanelStart>)(new Action<OnClosePanelStart>(OnPanelCloseStart)));
					return;
				}
			}
		}

		protected override void OnClose()
		{
			_isOpened = (byte)(0) != 0;
			((PVETeamEditorPanel)(this)).ResetEnteringState();
			((PVETeamEditorPanel)(this)).ResetCoreBoxState();
			_vtuberRegionIconContext = null;
			PVETeamEditorPanel.CloseTeamSelectionIfOpen();
		}

		protected override void OnDestroy()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnGloryMemoryCoreBoxSaved)));
					return;
				}
				((PVETeamEditorPanel)(this)).ResetEnteringState();
				_vtuberRegionIconContext = null;
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__77))]
		public unsafe ETTask<bool> OnOpen(BattleTeamEditorPageData pageData, cfg.Coach.CCoachLevel coachLevel, int teamID, int slotID)
		{
			<OnOpen>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pageData = pageData;
			obj.coachLevel = coachLevel;
			obj.teamID = teamID;
			obj.slotID = slotID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__78))]
		public unsafe ETTask<bool> OnOpen(BattleTeamEditorPageData pageData, VtuberChallengeEditorEntryData entryData)
		{
			<OnOpen>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pageData = pageData;
			obj.entryData = entryData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenWithData>d__79))]
		private unsafe ETTask<bool> OpenWithData(BattleTeamEditorPageData pageData)
		{
			<OpenWithData>d__79 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.pageData = pageData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			openTweenEnded = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(ExprUtility.Multiply((-1468429859), (1466438143))));
		}

		protected override void OnOpenTweenEnd()
		{
			((BasePanel)(this)).OnOpenTweenEnd();
			openTweenEnded = (byte)(1) != 0;
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(ExprUtility.Multiply((-1468429859), (1466438143))));
			_strategyDetailsVisible = (byte)(0) != 0;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__83))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCloseBattleEntryPanel(Evt_BattleEntryReady evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_entryReady)
					{
						return;
					}
					break;
				case 1:
					_entryReady = (byte)(1) != 0;
					((PVETeamEditorPanel)(this)).TryEnterClosing();
					return;
				}
				num = 1;
			}
		}

		protected void OnEventBtn_HelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((PVETeamEditorPanel)(this)).u_ComNode_TipRectTransform), (string)(helpText), (string)(""), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventClickCheckTeamAction()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					((PVETeamEditorPanel)(this)).OpenTeamSelectionForFlow();
					return;
				case 3:
					if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<Popup_TeamSelectionPanel>((((byte)(1))) != 0))
					{
						return;
					}
					num = 0;
					break;
				default:
					if (!_teamSelectionOpening)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					num = (_isVtuberChallengeMode ? 4 : 1);
					break;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_TeamSelectionPanel, int, int>((_teamID), (_slotID), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			}
		}

		protected unsafe override void OnEventClickChallengeAction()
		{
			int num = 2;
			Func<MessageBoxStyle, Func<ETTask>, ETTask> callback = default;
			PopupData popupData = default;
			PopupData popupData3 = default;
			while (true)
			{
				PopupData popupData4;
				PopupData popupData2;
				Func<MessageBoxStyle, Func<ETTask>, ETTask> func;
				switch (num)
				{
				default:
					if (_enteringBattle)
					{
						return;
					}
					num = 12;
					break;
				case 1:
					popupData4 = new PopupData
					{
						Title = Lang.GetText((300920), (((byte)(0))) != 0),
						ContentText = Lang.GetText((300918), (((byte)(0))) != 0),
						OkLabel = "确定",
						Style = (MessageBoxStyle)(1)
					};
					popupData2 = popupData4;
					func = <>c.<>9__87_0;
					if (func == null)
					{
						callback = func;
						popupData = popupData2;
						popupData3 = popupData4;
						num = 9;
						break;
					}
					goto IL_02f4;
				case 9:
					popupData4 = popupData3;
					popupData2 = popupData;
					func = (<>c.<>9__87_0 = [AsyncStateMachine(typeof(<>c.<<OnEventClickChallengeAction>b__87_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
					{
						<>c.<<OnEventClickChallengeAction>b__87_0>d obj = default;
						obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
						obj.closeAction = closeAction;
						obj.<>1__state = -1;
						((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
						return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
					});
					goto IL_02f4;
				case 13:
				{
					PopupData popupData5 = popupData3;
					popupData.Callback = callback;
					PopupData popupData6 = popupData5;
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData6), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				case 7:
				{
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = 0;
					TraceRt.ViewEnter((295988534));
					UIHelper.ShowTips((string)("暂无可挑战队伍"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					num = (_isChallenge ? 10 : 11);
					break;
				case 4:
					num = (_isChallenge ? 5 : 7);
					break;
				case 0:
					if (((cfg.Coach.CCoachLevel)(_coachLevel)).Level > _coachComponent.CoachLevel)
					{
						num = 1;
						break;
					}
					goto IL_018c;
				case 12:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					if (_isVtuberChallengeMode)
					{
						num = 8;
						break;
					}
					goto IL_01c5;
				case 8:
					if (_challengeStep == EChallengeStep.TeamSelect)
					{
						num = 4;
						break;
					}
					goto IL_01c5;
				case 5:
					((ETTask)(((PVETeamEditorPanel)(this)).EnterCoreBoxStepAsync())).Coroutine();
					return;
				case 11:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((11029265));
					UIHelper.ShowTips((string)("暂无可挑战队伍"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 10:
					if (!_isVtuberChallengeMode)
					{
						num = 0;
						break;
					}
					goto IL_018c;
				case 3:
					{
						_enteringBattle = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((ETTask)(((PVETeamEditorPanel)(this)).RequestAndStartBattle())).Coroutine();
						return;
					}
					IL_02f4:
					callback = func;
					popupData = popupData2;
					popupData3 = popupData4;
					num = 13;
					break;
					IL_01c5:
					num = 6;
					break;
					IL_018c:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestAndStartBattle>d__88))]
		private unsafe ETTask RequestAndStartBattle()
		{
			<RequestAndStartBattle>d__88 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void DoEnterBattle()
		{
			_enteringBattle = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_countdownDone = (byte)(0) != 0;
			_entryReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_enterBlockCode = ((PanelMgr)(m_PanelMgr)).BanLayerOptionForever();
			((PVETeamEditorPanel)(this)).SetEnteringMaskVisible((((byte)(1))) != 0);
			((PVETeamEditorPanelBase)(this)).ApplyStateAdjustProgress((PVETeamEditorPanelBase.EAdjustProgress)(1));
			int num = (_enterSession += 1);
			((ETTask)(((PVETeamEditorPanel)(this)).PlayEnterCountdownAsync((num)))).Coroutine();
			((ETTask)(((PVETeamEditorPanel)(this)).EnterBattleAsync((num)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EnterBattleAsync>d__90))]
		private unsafe ETTask EnterBattleAsync(int session)
		{
			<EnterBattleAsync>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.session = session;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayEnterCountdownAsync>d__91))]
		private unsafe ETTask PlayEnterCountdownAsync(int session)
		{
			<PlayEnterCountdownAsync>d__91 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.session = session;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void NotifyEntryCountdownDone()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		private bool TryEnterClosing()
		{
						goto __obf_state_353_default;
			__obf_state_353_4:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_353_2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_353_3:
				if (_closeForBattle)
				{
					goto IL_002d;
				}
				goto __obf_state_353_6;
			__obf_state_353_0:
				if (_entryReady)
				{
					goto __obf_state_353_5;
				}
				goto IL_0081;
			__obf_state_353_6:
				if (_countdownDone)
				{
					goto __obf_state_353_0;
				}
				goto IL_0081;
			__obf_state_353_default:
				if (_enteringBattle)
				{
					goto __obf_state_353_3;
				}
				goto IL_002d;
			__obf_state_353_5:
				{
					((PVETeamEditorPanel)(this)).NotifyEntryCountdownDone();
					_closeForBattle = (byte)(1) != 0;
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return (byte)(1) != 0;
				}
			IL_002d:
				goto __obf_state_353_2;
			IL_0081:
				goto __obf_state_353_4;


		}

		private void ShowWaitingForEntry()
		{
			int num = 0;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(textMeshProUGUI)).text = (string)(Lang.GetText((300880), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				}
				textMeshProUGUI = ((PVETeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI;
				if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<EnterWatchdogAsync>d__95))]
		private unsafe ETTask EnterWatchdogAsync(int session)
		{
			<EnterWatchdogAsync>d__95 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.session = session;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResetEnteringState()
		{
			int num = 3;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					continue;
				case 1:
				{
					PanelMgr panelMgr2 = m_PanelMgr;
					if (panelMgr2 == null)
					{
						panelMgr = panelMgr2;
						num = 2;
					}
					else
					{
						panelMgr = panelMgr2;
						num = 4;
					}
					continue;
				}
				case 4:
					((PanelMgr)(panelMgr)).RecoverLayerOptionForever((_enterBlockCode));
					goto case 2;
				case 0:
					_enterBlockCode = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				_enteringBattle = (byte)(0) != 0;
				_countdownDone = (byte)(0) != 0;
				_entryReady = (byte)(0) != 0;
				if (_enterBlockCode == 0)
				{
					return;
				}
				num = 1;
			}
		}

		private void ExitEnteringState()
		{
			((PVETeamEditorPanel)(this)).ResetEnteringState();
			((PVETeamEditorPanel)(this)).ApplyIdleProgressState();
		}

		private void ApplyIdleProgressState()
		{
			int num = 4;
			PVETeamEditorPanel pVETeamEditorPanel2 = default;
			PVETeamEditorPanel pVETeamEditorPanel3 = default;
			int num3 = default;
			while (true)
			{
				PVETeamEditorPanel pVETeamEditorPanel;
				int num2;
				switch (num)
				{
				case 5:
					if (!_isChallenge)
					{
						pVETeamEditorPanel2 = this;
						num = 3;
					}
					else
					{
						pVETeamEditorPanel2 = this;
						num = 0;
					}
					continue;
				case 1:
					((TMP_Text)(((PVETeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				default:
					((PVETeamEditorPanel)(this)).SetEnteringMaskVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					((PVETeamEditorPanelBase)(pVETeamEditorPanel3)).ApplyStateAdjustProgress((PVETeamEditorPanelBase.EAdjustProgress)(num3));
					if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					pVETeamEditorPanel = pVETeamEditorPanel2;
					num2 = 0;
					break;
				case 3:
					pVETeamEditorPanel = pVETeamEditorPanel2;
					num2 = 5;
					break;
				}
				num3 = num2;
				pVETeamEditorPanel3 = pVETeamEditorPanel;
				num = 2;
			}
		}

		private void SetEnteringMaskVisible(bool visible)
		{
			int num = 8;
			Item_TeamState_Tips item_TeamState_Tips4 = default;
			Item_TeamState_Tips item_TeamState_Tips2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((PVETeamEditorPanelBase)(this)).u_ComTeamStatesRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					goto IL_003d;
				case 4:
				{
					Item_TeamState_Tips item_TeamState_Tips3 = ((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2;
					if (item_TeamState_Tips3 == null)
					{
						item_TeamState_Tips4 = item_TeamState_Tips3;
						num = 5;
					}
					else
					{
						item_TeamState_Tips4 = item_TeamState_Tips3;
						num = 7;
					}
					break;
				}
				case 5:
					num = 6;
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((PVETeamEditorPanelBase)(this)).u_ComMidMaskRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0132;
				case 3:
					((Item_TeamState_Tips)(item_TeamState_Tips2)).PrepareShowAnim();
					goto case 9;
				default:
					if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(this)).u_ComMidMaskRectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0132;
				case 6:
					((PVETeamEditorPanel)(this)).PlayTeamStateTipsShow();
					return;
				case 9:
					num = 4;
					break;
				case 7:
					((Item_TeamState_Tips)(item_TeamState_Tips4)).PrepareShowAnim();
					goto case 5;
				case 10:
				{
					Item_TeamState_Tips item_TeamState_Tips = ((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1;
					if (item_TeamState_Tips == null)
					{
						item_TeamState_Tips2 = item_TeamState_Tips;
						num = 9;
					}
					else
					{
						item_TeamState_Tips2 = item_TeamState_Tips;
						num = 3;
					}
					break;
				}
				case 1:
					{
						if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(this)).u_ComTeamStatesRectTransform) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_003d;
					}
					IL_003d:
					if (visible)
					{
						num = 10;
						break;
					}
					return;
					IL_0132:
					num = 1;
					break;
				}
			}
		}

		private void PlayTeamStateTipsShow()
		{
			int num = 5;
			Item_TeamState_Tips item_TeamState_Tips3 = default;
			Item_TeamState_Tips item_TeamState_Tips = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					num = 3;
					continue;
				case 4:
					((Item_TeamState_Tips)(item_TeamState_Tips3)).PlayShowAnim();
					goto case 2;
				case 3:
				{
					Item_TeamState_Tips item_TeamState_Tips2 = ((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2;
					if (item_TeamState_Tips2 == null)
					{
						item_TeamState_Tips = item_TeamState_Tips2;
						num = 0;
					}
					else
					{
						item_TeamState_Tips = item_TeamState_Tips2;
						num = 1;
					}
					continue;
				}
				case 1:
					((Item_TeamState_Tips)(item_TeamState_Tips)).PlayShowAnim();
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30212), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				Item_TeamState_Tips item_TeamState_Tips4 = ((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1;
				if (item_TeamState_Tips4 == null)
				{
					item_TeamState_Tips3 = item_TeamState_Tips4;
					num = 2;
				}
				else
				{
					item_TeamState_Tips3 = item_TeamState_Tips4;
					num = 4;
				}
			}
		}

		private void ApplyTeamDetailWidgetVisible()
		{
			int num = 0;
			CommonTeamEditor commonTeamEditor = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComRightDetailWidgetRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 1:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComRightDetailWidgetRectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComLeftDetailWidgetRectTransform)).gameObject)).SetActive(((_isChallenge ? ((byte)1) : ((byte)0))) != 0);
					goto IL_002a;
				case 4:
					{
						if ((UnityEngine.Object)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComLeftDetailWidgetRectTransform) != (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						goto IL_002a;
					}
					IL_002a:
					num = 1;
					continue;
				}
				commonTeamEditor = ((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor;
				if (commonTeamEditor != null)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		protected override void OnEventEnemyDetailAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((1), (ExprUtility.Multiply((-1691519837), (0))), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventStrategyDetailsAction()
		{
			_strategyDetailsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((PVETeamEditorPanel)(this)).SetStrategyDetailsMask((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComMyStrategyWidgetRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComEnemyStrategyWidgetRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonTeamEditorBase)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComBtn_StrategyDetailsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnFreashTactic(Evt_FreashTactic evt)
		{
			((PVETeamEditorPanel)(this)).RefreshFromComponent();
		}

		private void OnTeamSortChange(Evt_TeamSortChange evt)
		{
			((PVETeamEditorPanel)(this)).RefreshFromComponent();
		}

		private void RefreshFromComponent()
		{
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
						goto __obf_state_354_default;
			__obf_state_354_2:
				((ETTask)(((PVETeamEditorPanel)(this)).ShowStrategyDetailsTips(((_strategyDetailsIsMine ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
				return;
			__obf_state_354_default:
				yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(this)).ViewComponent;
				if (yIUI_BattleTeamEditorComponent == null)
				{
					return;
				}
				goto __obf_state_354_1;
			__obf_state_354_1:
				((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshContextData();
				((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshExplosivePoint();
				_pageData = ((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).ToPageData();
				((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Refresh((BattleTeamEditorPageData)(_pageData));
				((PVETeamEditorPanel)(this)).ApplyTeamDetailWidgetVisible();
				if (_strategyDetailsVisible)
				{
					goto __obf_state_354_2;
				}
				return;


		}

		private void ChangeChallengeTeam(Evt_CoachConfirmChallengeTeam evt)
		{
						goto __obf_state_355_default;
			__obf_state_355_default:
				if (evt.TeamId == _teamID)
				{
					goto __obf_state_355_2;
				}
				goto IL_0043;
			__obf_state_355_2:
				if (evt.SlotId == _slotID)
				{
					return;
				}
				goto IL_0043;
			__obf_state_355_1:
				{
					_teamID = evt.TeamId;
					_slotID = evt.SlotId;
					((PVETeamEditorPanel)(this)).SyncAdditionalDungeonTeamData();
					_teamSwitchPending = (byte)(1) != 0;
					((ETTask)(((PVETeamEditorPanel)(this)).ShowChallengeTeam((evt.TeamId), (evt.SlotId)))).Coroutine();
					return;
				}
			IL_0043:
				goto __obf_state_355_1;


		}

		private void SyncAdditionalDungeonTeamData()
		{
			int num = 3;
			Scene scene = default;
			DungeonComponent dungeonComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((Entity)(scene)).DungeonComp();
					goto IL_00ab;
				case 5:
					dungeonComponent = (DungeonComponent)obj;
					if (dungeonComponent == null)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					((DungeonComponent)(dungeonComponent)).UpdateVtuberGloryTeamSlot((_teamID), (_slotID));
					return;
				case 0:
					obj2 = null;
					goto IL_00ab;
				case 4:
					num = (_isVtuberChallengeMode ? 1 : 6);
					continue;
				case 6:
					{
						((DungeonComponent)(dungeonComponent)).SetCoachDungeonData((CoachDungeonData)(new CoachDungeonData
						{
							GloryTeamId = _teamID,
							GlorySlotId = _slotID
						}));
						return;
					}
					IL_00ab:
					obj = obj2;
					num = 5;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 0;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<ShowChallengeTeam>d__109))]
		private unsafe ETTask ShowChallengeTeam(int teamId, int slotId)
		{
			<ShowChallengeTeam>d__109 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshTeamSide(bool isPlayer, DungeonComponent dungeon)
		{
			int num = (isPlayer ? 5 : 6);
			TextMeshProUGUI textMeshProUGUI10 = default;
			object obj = default;
			string text2 = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI12 = default;
			Item_Battle_Rating item_Battle_Rating = default;
			Item_Battle_Rating item_Battle_Rating3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			Image image = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			Image image2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI8;
				string text;
				TextMeshProUGUI textMeshProUGUI4;
				Image image3;
				TextMeshProUGUI textMeshProUGUI13;
				TextMeshProUGUI textMeshProUGUI11;
				Item_Battle_Rating item_Battle_Rating2;
				switch (num)
				{
				case 8:
				{
					TextMeshProUGUI textMeshProUGUI15 = textMeshProUGUI10;
					string text3 = (string)obj;
					((TMP_Text)(textMeshProUGUI15)).SetText((string)(ZString.Format((string)(text3), (string)(((DungeonComponent)(dungeon)).GetTeamName(((isPlayer ? ((byte)1) : ((byte)0))) != 0)))), (((byte)(1))) != 0);
					text2 = ((DungeonComponent)(dungeon)).GetTeamIcon(((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					if (!string.IsNullOrEmpty(text2))
					{
						num = 12;
						break;
					}
					goto IL_009f;
				}
				case 7:
					textMeshProUGUI8 = textMeshProUGUI9;
					text = "/ {0}";
					goto IL_0252;
				case 13:
					textMeshProUGUI4 = textMeshProUGUI5;
					image3 = ((PVETeamEditorPanelBase)(this)).u_ComImg_IconImage_1;
					goto IL_01fa;
				case 1:
				{
					TextMeshProUGUI textMeshProUGUI14 = textMeshProUGUI12;
					item_Battle_Rating = item_Battle_Rating3;
					if (!isPlayer)
					{
						textMeshProUGUI9 = textMeshProUGUI14;
						num = 3;
					}
					else
					{
						textMeshProUGUI9 = textMeshProUGUI14;
						num = 7;
					}
					break;
				}
				default:
					textMeshProUGUI13 = ((PVETeamEditorPanelBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI_1;
					goto IL_01d0;
				case 3:
					textMeshProUGUI8 = textMeshProUGUI9;
					text = "{0} / ";
					goto IL_0252;
				case 5:
					textMeshProUGUI13 = ((PVETeamEditorPanelBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI;
					goto IL_01d0;
				case 14:
					textMeshProUGUI11 = textMeshProUGUI3;
					item_Battle_Rating2 = ((PVETeamEditorPanelBase)(this)).u_UIItem_Battle_Rating_1;
					goto IL_0226;
				case 12:
					((ETTask)(((Image)(image)).SetImageSpriteByIconStr((string)(text2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_009f;
				case 9:
					textMeshProUGUI11 = textMeshProUGUI3;
					item_Battle_Rating2 = ((PVETeamEditorPanelBase)(this)).u_UIItem_Battle_Rating_2;
					goto IL_0226;
				case 11:
				{
					TextMeshProUGUI textMeshProUGUI6 = textMeshProUGUI7;
					if (!isPlayer)
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 13;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 2;
					}
					break;
				}
				case 0:
					((PVETeamEditorPanel)(this)).ApplyMyTeamRating((Item_Battle_Rating)(item_Battle_Rating));
					return;
				case 2:
					textMeshProUGUI4 = textMeshProUGUI5;
					image3 = ((PVETeamEditorPanelBase)(this)).u_ComImg_IconImage;
					goto IL_01fa;
				case 4:
				{
					TextMeshProUGUI textMeshProUGUI = textMeshProUGUI2;
					image = image2;
					if (!isPlayer)
					{
						textMeshProUGUI3 = textMeshProUGUI;
						num = 9;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI;
						num = 14;
					}
					break;
				}
				case 10:
					{
						((PVETeamEditorPanel)(this)).ApplyEnemyTeamRating((Item_Battle_Rating)(item_Battle_Rating), (DungeonComponent)(dungeon));
						return;
					}
					IL_01fa:
					image2 = image3;
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 4;
					break;
					IL_0252:
					obj = text;
					textMeshProUGUI10 = textMeshProUGUI8;
					num = 8;
					break;
					IL_0226:
					item_Battle_Rating3 = item_Battle_Rating2;
					textMeshProUGUI12 = textMeshProUGUI11;
					num = 1;
					break;
					IL_01d0:
					textMeshProUGUI7 = textMeshProUGUI13;
					num = 11;
					break;
					IL_009f:
					num = (isPlayer ? 0 : 10);
					break;
				}
			}
		}

		private void ApplyMyTeamRating(Item_Battle_Rating ratingItem)
		{
			int num = 14;
			DungeonComponent dungeonComponent2 = default;
			object obj4 = default;
			object obj3 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			object obj6 = default;
			object obj18 = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			string text = default;
			object obj8 = default;
			int valueOrDefault = default;
			object obj16 = default;
			object obj17 = default;
			object obj11 = default;
			int? num3 = default;
			object obj10 = default;
			object obj2 = default;
			while (true)
			{
				object obj14;
				object obj19;
				object obj5;
				int? num2;
				object obj7;
				object obj9;
				switch (num)
				{
				default:
					if (_mySlotDetailData != null)
					{
						num = 7;
						break;
					}
					obj14 = null;
					goto IL_01cb;
				case 13:
					obj19 = dungeonComponent2.PlayerTeamData;
					goto IL_01f5;
				case 5:
				{
					object obj12 = obj4;
					VGame.Battle.Model.TeamExtraBuildData extraBuildData = ((DungeonTeamData)obj3).ExtraBuildData;
					if (extraBuildData == null)
					{
						teamExtraBuildData = extraBuildData;
						obj6 = obj12;
						num = 2;
					}
					else
					{
						teamExtraBuildData = extraBuildData;
						obj6 = obj12;
						num = 1;
					}
					break;
				}
				case 2:
					obj5 = obj6;
					num2 = null;
					goto IL_0243;
				case 11:
					obj5 = obj4;
					num2 = null;
					goto IL_0243;
				case 7:
					obj14 = ((cfg.Cultivation.TbCultivationRating)(((Tables)(CfgManager.tables)).TbCultivationRating)).GetStyle((_mySlotDetailData.ScriptID), (_mySlotDetailData.Grade));
					goto IL_01cb;
				case 9:
					num = 6;
					break;
				case 8:
					obj19 = null;
					goto IL_01f5;
				case 12:
				{
					object obj20 = obj18;
					cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle2 = cCultivationRatingStyle;
					string text2 = text;
					TraceRt.ViewEnter((517380925));
					((DungeonTeamData)(obj20)).SetDisplayRating((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle2), (string)(text2));
					TraceRt.ViewExit();
					goto case 9;
				}
				case 0:
					obj7 = obj8;
					obj9 = Lang.GetText((valueOrDefault), (((byte)(0))) != 0);
					goto IL_026f;
				case 4:
				{
					object obj15 = obj16;
					text = (string)obj17;
					if (obj15 == null)
					{
						obj18 = obj15;
						num = 9;
					}
					else
					{
						obj18 = obj15;
						num = 12;
					}
					break;
				}
				case 16:
				{
					object obj13 = obj11;
					int? num4 = num3;
					valueOrDefault = num4.GetValueOrDefault();
					if (valueOrDefault <= 0)
					{
						obj8 = obj13;
						num = 10;
					}
					else
					{
						obj8 = obj13;
						num = 0;
					}
					break;
				}
				case 3:
				{
					cCultivationRatingStyle = (cfg.Cultivation.CCultivationRatingStyle)obj10;
					DungeonComponent dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					if (dungeonComponent == null)
					{
						dungeonComponent2 = dungeonComponent;
						num = 8;
					}
					else
					{
						dungeonComponent2 = dungeonComponent;
						num = 13;
					}
					break;
				}
				case 10:
					obj7 = obj8;
					obj9 = null;
					goto IL_026f;
				case 1:
					obj5 = obj6;
					num2 = teamExtraBuildData.rankNameTextID;
					goto IL_0243;
				case 15:
				{
					object obj = obj2;
					if (obj == null)
					{
						obj3 = obj;
						obj4 = obj;
						num = 11;
					}
					else
					{
						obj3 = obj;
						obj4 = obj;
						num = 5;
					}
					break;
				}
				case 6:
					{
						((Item_Battle_Rating)(ratingItem)).SetRating((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle), (string)(text));
						return;
					}
					IL_0243:
					num3 = num2;
					obj11 = obj5;
					num = 16;
					break;
					IL_01cb:
					obj10 = obj14;
					num = 3;
					break;
					IL_01f5:
					obj2 = obj19;
					num = 15;
					break;
					IL_026f:
					obj17 = obj9;
					obj16 = obj7;
					num = 4;
					break;
				}
			}
		}

		private void ApplyEnemyTeamRating(Item_Battle_Rating ratingItem, DungeonComponent dungeon)
		{
			int num = 2;
			DungeonTeamData dungeonTeamData2 = default;
			cfg.Cultivation.CCultivationRatingStyle item = default;
			string item2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					DungeonTeamData dungeonTeamData = dungeonTeamData2;
					cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = item;
					string text = item2;
					TraceRt.ViewEnter((68583274));
					((DungeonTeamData)(dungeonTeamData)).SetDisplayRating((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle), (string)(text));
					TraceRt.ViewExit();
					goto case 0;
				}
				case 0:
					num = 1;
					continue;
				case 1:
					((Item_Battle_Rating)(ratingItem)).SetRating((cfg.Cultivation.CCultivationRatingStyle)(item), (string)(item2));
					return;
				}
				(cfg.Cultivation.CCultivationRatingStyle, string) tuple = Item_Battle_Rating.GetTeamRating((VGame.Battle.Model.TeamExtraBuildData)(((DungeonComponent)(dungeon)).GetTeamExtraBuildData((((byte)(0))) != 0)));
				item = tuple.Item1;
				item2 = tuple.Item2;
				DungeonTeamData enemyTeamData = dungeon.EnemyTeamData;
				if (enemyTeamData == null)
				{
					dungeonTeamData2 = enemyTeamData;
					num = 0;
				}
				else
				{
					dungeonTeamData2 = enemyTeamData;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshMyTeamSlotDetailAsync>d__113))]
		private unsafe ETTask RefreshMyTeamSlotDetailAsync()
		{
			<RefreshMyTeamSlotDetailAsync>d__113 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetSlotDetailAsync>d__114))]
		private unsafe ETTask<GloryMemorySlotDetailData> GetSlotDetailAsync(int teamId, int slotId)
		{
			<GetSlotDetailAsync>d__114 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PlayRatingShowAnim(params Item_Battle_Rating[] items)
		{
			Item_Battle_Rating item_Battle_Rating = default;
			int num2 = default;
			Item_Battle_Rating[] array = default;
						goto __obf_state_356_default;
			__obf_state_356_5:
				if (!(UnityEngine.Object)(item_Battle_Rating.OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_356_1;
				}
				goto IL_0094;
			__obf_state_356_1:
				if (((GameObject)(item_Battle_Rating.OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_356_3;
				}
				goto IL_0094;
			__obf_state_356_0:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_356_2;
			__obf_state_356_2:
				item_Battle_Rating = array[num2];
				if (item_Battle_Rating != null)
				{
					goto __obf_state_356_5;
				}
				goto IL_0094;
			__obf_state_356_default:
				array = items;
				num2 = 0;
				goto IL_003f;
			__obf_state_356_3:
				((Item_Battle_Rating)(item_Battle_Rating)).PlayShowAnim();
				goto IL_0094;
			__obf_state_356_4:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_356_0;
			IL_0094:
				goto __obf_state_356_4;


		}

		private void ApplyChallengeStep()
		{
			int num = 6;
			int num7 = default;
			string text2 = default;
			object obj = default;
			int num8 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				int num4;
				int num2;
				string text;
				switch (num)
				{
				case 10:
					num6 = num7;
					text2 = (string)obj;
					if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(this)).u_ComTxt_CompleteTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num8 = num6;
						num = 7;
						break;
					}
					goto IL_01c6;
				case 9:
					((ETTask)(((PVETeamEditorPanel)(this)).OpenTeamSelectionForFlowAsync())).Coroutine();
					return;
				case 1:
					if (num5 != 0)
					{
						num = 9;
						break;
					}
					return;
				default:
					if (_isVtuberChallengeMode)
					{
						num = 8;
						break;
					}
					return;
				case 2:
					num4 = num8;
					if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num5 = num4;
						num = 4;
						break;
					}
					goto IL_01e0;
				case 8:
					if ((UnityEngine.Object)(((PVETeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 3:
					num2 = num3;
					text = Lang.GetText((1500089), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01ab;
				case 7:
					num6 = num8;
					((TMP_Text)(((PVETeamEditorPanelBase)(this)).u_ComTxt_CompleteTextMeshProUGUI)).text = (string)(text2);
					goto IL_01c6;
				case 0:
				{
					bool flag = _challengeStep == (EChallengeStep)(0);
					if (!flag)
					{
						num3 = (flag ? 1 : 0);
						num = 3;
					}
					else
					{
						num3 = (flag ? 1 : 0);
						num = 5;
					}
					break;
				}
				case 4:
					num4 = num5;
					((TMP_Text)(((PVETeamEditorPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(text2);
					goto IL_01e0;
				case 5:
					{
						num2 = num3;
						text = Lang.GetText((1500097), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_01ab;
					}
					IL_01ab:
					obj = text;
					num7 = num2;
					num = 10;
					break;
					IL_01c6:
					num8 = num6;
					num = 2;
					break;
					IL_01e0:
					num5 = num4;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenTeamSelectionForFlowAsync>d__117))]
		private unsafe ETTask OpenTeamSelectionForFlowAsync()
		{
			<OpenTeamSelectionForFlowAsync>d__117 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool CanOpenTeamSelectionForFlow()
		{
						goto __obf_state_357_default;
			__obf_state_357_default:
				if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_357_3;
				}
				goto IL_0043;
			__obf_state_357_2:
				return (byte)(0) != 0;
			__obf_state_357_3:
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_357_0;
				}
				goto IL_0043;
			__obf_state_357_0:
				{
					return _challengeStep == (EChallengeStep)ExprUtility.Multiply((-1691519837), (0));
				}
			IL_0043:
				goto __obf_state_357_2;


		}

		private void OpenTeamSelectionForFlow()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_teamSelectionOpening)
					{
						return;
					}
					break;
				case 0:
					_teamSelectionOpening = (byte)(1) != 0;
					((ETTask)(((PVETeamEditorPanel)(this)).OpenTeamSelectionAsync())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OpenTeamSelectionAsync>d__120))]
		private unsafe ETTask OpenTeamSelectionAsync()
		{
			<OpenTeamSelectionAsync>d__120 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool HasAnyTeam()
		{
			int num = 4;
			List<GloryMemoryTeamBriefData> list = default;
			object obj2 = default;
			GloryMemoryComponent gloryMemoryComponent2 = default;
			GloryMemoryTeamBriefData current = default;
			object obj = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 1:
					obj3 = null;
					goto IL_0093;
				case 0:
					list = (List<GloryMemoryTeamBriefData>)obj2;
					num = ((list != null) ? 3 : 5);
					break;
				case 2:
					obj3 = gloryMemoryComponent2.TeamBriefList;
					goto IL_0093;
				default:
				{
					GloryMemoryComponent gloryMemoryComponent = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
					if (gloryMemoryComponent == null)
					{
						gloryMemoryComponent2 = gloryMemoryComponent;
						num = 1;
					}
					else
					{
						gloryMemoryComponent2 = gloryMemoryComponent;
						num = 2;
					}
					break;
				}
				case 3:
					{
						List<GloryMemoryTeamBriefData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_014b:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 1:
										if (current.SlotList.Count > 0)
										{
											num = 3;
											continue;
										}
										break;
									case 4:
										if (obj != null)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										obj = current?.SlotList;
										num = 4;
										continue;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00b1;
									}
									goto IL_014b;
									continue;
									end_IL_00b1:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_0093:
					obj2 = obj3;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnterCoreBoxStepAsync>d__122))]
		private unsafe ETTask EnterCoreBoxStepAsync()
		{
			<EnterCoreBoxStepAsync>d__122 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WatchCoreBoxCloseAsync>d__123))]
		private unsafe ETTask WatchCoreBoxCloseAsync()
		{
			<WatchCoreBoxCloseAsync>d__123 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPanelCloseStart(OnClosePanelStart evt)
		{
						goto __obf_state_358_default;
			__obf_state_358_1:
				if (evt.PanelName != "BoardEditorPanelPanel")
				{
					return;
				}
				goto __obf_state_358_0;
			__obf_state_358_default:
				if (!_awaitingCoreBoxClose)
				{
					return;
				}
				goto __obf_state_358_1;
			__obf_state_358_0:
				((PVETeamEditorPanel)(this)).CompleteCoreBoxStep();
				return;


		}

		private void OnGloryMemoryCoreBoxSaved(Evt_GloryMemorySlotDetailChanged evt)
		{
			int num = 13;
			object obj7 = default;
			object obj2 = default;
			CoachRunningComponent coachRunningComponent = default;
			object obj5 = default;
			GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
			Scene scene = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				object obj8;
				object obj4;
				switch (num)
				{
				case 12:
				{
					object obj6 = obj7;
					if (obj6 == null)
					{
						obj2 = obj6;
						num = 11;
					}
					else
					{
						obj2 = obj6;
						num = 5;
					}
					continue;
				}
				case 11:
					obj = null;
					goto IL_0246;
				case 1:
					obj8 = coachRunningComponent.TeamBriefList;
					goto IL_026d;
				case 2:
					if (obj5 != null)
					{
						num = 17;
						continue;
					}
					goto IL_00a0;
				case 15:
					((PVETeamEditorPanel)(this)).RefreshMyTeamFromGloryMemory();
					return;
				case 17:
					GloryMemoryComponentSystem.ApplySlotBriefFromDetail((List<GloryMemoryTeamBriefData>)(_runningComponent.TeamBriefList), (evt.TeamId), (GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
					goto IL_00a0;
				case 3:
					_myTeamDirty = (byte)(1) != 0;
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					return;
				case 6:
					if (evt.SlotId != _slotID || gloryMemorySlotDetailData == null)
					{
						return;
					}
					num = 3;
					continue;
				case 16:
					obj4 = null;
					goto IL_0220;
				case 14:
				{
					CoachRunningComponent runningComponent = _runningComponent;
					if (runningComponent == null)
					{
						coachRunningComponent = runningComponent;
						num = 4;
					}
					else
					{
						coachRunningComponent = runningComponent;
						num = 1;
					}
					continue;
				}
				case 4:
					obj8 = null;
					goto IL_026d;
				case 0:
					obj4 = ((Entity)(scene)).GloryMemoryComp();
					goto IL_0220;
				case 7:
					gloryMemorySlotDetailData = (GloryMemorySlotDetailData)obj3;
					if (gloryMemorySlotDetailData != null)
					{
						num = 14;
						continue;
					}
					goto IL_00a0;
				case 8:
					if (_isOpened)
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					if (evt.TeamId == _teamID)
					{
						num = 6;
						continue;
					}
					return;
				case 10:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 15;
						continue;
					}
					return;
				case 5:
					{
						obj = ((GloryMemoryComponent)(obj2)).GetSlotDetailDataByTeamIdAndThirdKey((evt.TeamId), (evt.SlotId));
						goto IL_0246;
					}
					IL_0246:
					obj3 = obj;
					num = 7;
					continue;
					IL_00a0:
					num = 8;
					continue;
					IL_0220:
					obj7 = obj4;
					num = 12;
					continue;
					IL_026d:
					obj5 = obj8;
					num = 2;
					continue;
				}
				((PVETeamEditorPanel)(this)).SyncCoachTeamDetailCache((evt.TeamId));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 16;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		private void SyncCoachTeamDetailCache(int teamId)
		{
			int num = 0;
			Scene scene = default;
			CoachRunningComponent coachRunningComponent = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			object obj4 = default;
			object obj5 = default;
			GloryMemoryTeamDetailData value = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 8:
					obj = ((Entity)(scene)).GloryMemoryComp();
					goto IL_016b;
				default:
				{
					CoachRunningComponent runningComponent = _runningComponent;
					if (runningComponent == null)
					{
						coachRunningComponent = runningComponent;
						num = 7;
					}
					else
					{
						coachRunningComponent = runningComponent;
						num = 9;
					}
					break;
				}
				case 7:
					obj3 = null;
					goto IL_0144;
				case 1:
					gloryMemoryComponent = (GloryMemoryComponent)obj4;
					obj5 = gloryMemoryComponent?.TeamDetailDict;
					num = 3;
					break;
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 8;
					}
					break;
				}
				case 11:
					if (!_runningComponent.TeamDetailDict.ContainsKey(teamId))
					{
						return;
					}
					num = 2;
					break;
				case 3:
					if (obj5 != null)
					{
						num = 10;
						break;
					}
					goto IL_00f7;
				case 12:
					_runningComponent.TeamDetailDict[teamId] = value;
					return;
				case 9:
					obj3 = coachRunningComponent.TeamDetailDict;
					goto IL_0144;
				case 10:
					if (gloryMemoryComponent.TeamDetailDict.TryGetValue(teamId, out value) && value != null)
					{
						num = 12;
						break;
					}
					goto IL_00f7;
				case 5:
					if (obj2 == null)
					{
						return;
					}
					num = 11;
					break;
				case 6:
					obj = null;
					goto IL_016b;
				case 4:
					{
						_runningComponent.TeamDetailDict.Remove(teamId);
						return;
					}
					IL_0144:
					obj2 = obj3;
					num = 5;
					break;
					IL_016b:
					obj4 = obj;
					num = 1;
					break;
					IL_00f7:
					num = 4;
					break;
				}
			}
		}

		private void RefreshMyTeamFromGloryMemory()
		{
			int num = 3;
			GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
			CoachRunningComponent coachRunningComponent = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			object obj11 = default;
			Scene scene = default;
			DungeonComponent dungeonComponent2 = default;
			DungeonTeamData dungeonTeamData2 = default;
			DungeonTeamData dungeonTeamData4 = default;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			object obj2 = default;
			DungeonComponent dungeonComponent3 = default;
			object obj8 = default;
			Scene scene2 = default;
			DungeonComponent dungeonComponent5 = default;
			DungeonTeamData dungeonTeamData7 = default;
			DungeonTeamData dungeonTeamData6 = default;
			object obj10 = default;
			TeamSaveData teamSaveData = default;
			object obj9 = default;
			object obj = default;
			while (true)
			{
				object obj7;
				DungeonComponent dungeonComponent;
				DungeonTeamData dungeonTeamData;
				DungeonTeamData dungeonTeamData3;
				object obj6;
				object obj3;
				object obj4;
				object obj5;
				switch (num)
				{
				case 14:
					_mySlotDetailData = gloryMemorySlotDetailData;
					if (!_isVtuberChallengeMode)
					{
						num = 15;
						break;
					}
					goto IL_01f8;
				case 9:
					obj7 = ((CoachRunningComponent)(coachRunningComponent)).GetTeamBriefDataById((_teamID));
					goto IL_0338;
				case 17:
				{
					gloryMemoryComponent = (GloryMemoryComponent)obj11;
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene = clientScene2;
						num = 13;
					}
					else
					{
						scene = clientScene2;
						num = 0;
					}
					break;
				}
				case 12:
					dungeonComponent = dungeonComponent2;
					dungeonTeamData = dungeonTeamData2;
					dungeonTeamData3 = dungeonTeamData4;
					obj6 = gloryMemoryTeamBriefData.BadgeDisplayList;
					goto IL_036a;
				case 2:
					num = ((obj2 == null || dungeonComponent3 == null) ? 7 : 14);
					break;
				case 10:
					obj3 = ((GloryMemoryComponent)(gloryMemoryComponent)).GetSlotDetailDataByTeamIdAndThirdKey((_teamID), (_slotID));
					goto IL_0300;
				case 5:
					dungeonComponent3 = (DungeonComponent)obj8;
					if (gloryMemoryComponent != null)
					{
						num = 10;
						break;
					}
					obj3 = null;
					goto IL_0300;
				case 4:
					obj4 = ((Entity)(scene2)).GloryMemoryComp();
					goto IL_02c8;
				case 11:
				{
					DungeonComponent dungeonComponent6 = dungeonComponent5;
					DungeonTeamData dungeonTeamData8 = dungeonTeamData7;
					DungeonTeamData dungeonTeamData9 = dungeonTeamData6;
					GloryMemoryDungeonData gloryData = ServerDataConverter.GetGloryMemoryDungeonData((IEnumerable<int>)(obj10));
					TraceRt.ViewDirect((169763304));
					dungeonTeamData9.GloryData = gloryData;
					((DungeonComponent)(dungeonComponent6)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData8), (((byte)(1))) != 0);
					((GloryMemoryComponent)(gloryMemoryComponent)).BeginCellBoxEdit((_teamID), (_slotID), (TeamSaveData)(teamSaveData));
					goto IL_01f8;
				}
				case 6:
				{
					gloryMemoryTeamBriefData = (GloryMemoryTeamBriefData)obj9;
					teamSaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(gloryMemorySlotDetailData.CellBox)).Info), (((byte)(1))) != 0, (ESaveDataSource)(ExprUtility.Add((2018297415), (-2018297411))));
					DungeonComponent dungeonComponent4 = dungeonComponent3;
					DungeonTeamData dungeonTeamData5 = new DungeonTeamData
					{
						SaveData = teamSaveData,
						ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(gloryMemorySlotDetailData.CellBox)).TeamExtraBuildData))
					};
					if (gloryMemoryTeamBriefData == null)
					{
						dungeonTeamData4 = dungeonTeamData5;
						dungeonTeamData2 = dungeonTeamData5;
						dungeonComponent2 = dungeonComponent4;
						num = 1;
					}
					else
					{
						dungeonTeamData4 = dungeonTeamData5;
						dungeonTeamData2 = dungeonTeamData5;
						dungeonComponent2 = dungeonComponent4;
						num = 12;
					}
					break;
				}
				case 15:
				{
					CoachRunningComponent runningComponent = _runningComponent;
					if (runningComponent == null)
					{
						coachRunningComponent = runningComponent;
						num = 8;
					}
					else
					{
						coachRunningComponent = runningComponent;
						num = 9;
					}
					break;
				}
				case 8:
					obj7 = null;
					goto IL_0338;
				case 13:
					obj5 = null;
					goto IL_02f2;
				default:
				{
					_myTeamDirty = (byte)(0) != 0;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene2 = clientScene;
						num = 16;
					}
					else
					{
						scene2 = clientScene;
						num = 4;
					}
					break;
				}
				case 7:
					((PVETeamEditorPanel)(this)).RefreshMyTeamAfterCoreBox();
					return;
				case 1:
					dungeonComponent = dungeonComponent2;
					dungeonTeamData = dungeonTeamData2;
					dungeonTeamData3 = dungeonTeamData4;
					obj6 = null;
					goto IL_036a;
				case 0:
					obj5 = ((Entity)(scene)).DungeonComp();
					goto IL_02f2;
				case 16:
					obj4 = null;
					goto IL_02c8;
				case 18:
					gloryMemorySlotDetailData = (GloryMemorySlotDetailData)obj;
					obj2 = gloryMemorySlotDetailData?.CellBox;
					num = 2;
					break;
				case 19:
					{
						((PVETeamEditorPanel)(this)).RefreshMyTeamAfterCoreBox();
						return;
					}
					IL_0300:
					obj = obj3;
					num = 18;
					break;
					IL_02f2:
					obj8 = obj5;
					num = 5;
					break;
					IL_0338:
					obj9 = obj7;
					num = 6;
					break;
					IL_01f8:
					num = 19;
					break;
					IL_036a:
					obj10 = obj6;
					dungeonTeamData6 = dungeonTeamData3;
					dungeonTeamData7 = dungeonTeamData;
					dungeonComponent5 = dungeonComponent;
					num = 11;
					break;
					IL_02c8:
					obj11 = obj4;
					num = 17;
					break;
				}
			}
		}

		private void CompleteCoreBoxStep()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_awaitingCoreBoxClose)
					{
						return;
					}
					break;
				case 1:
					_awaitingCoreBoxClose = (byte)(0) != 0;
					_coreBoxOpening = (byte)(0) != 0;
					_challengeStep = (EChallengeStep)(1);
					((PVETeamEditorPanel)(this)).RefreshMyTeamAfterCoreBox();
					((PVETeamEditorPanel)(this)).ApplyChallengeStep();
					return;
				}
				num = 1;
			}
		}

		private void RefreshMyTeamAfterCoreBox()
		{
			int num = 0;
			DungeonComponent dungeonComponent = default;
			object obj = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_00d7;
				case 7:
				{
					dungeonComponent = (DungeonComponent)obj;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent == null)
					{
						yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
						num = 2;
					}
					else
					{
						yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
						num = 5;
					}
					break;
				}
				case 4:
					obj2 = ((Entity)(scene)).DungeonComp();
					goto IL_00d7;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 4;
					}
					break;
				}
				case 5:
					((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent2)).LoadMyTeamSaveData();
					goto case 2;
				case 1:
					((PVETeamEditorPanel)(this)).RefreshTeamSide((((byte)(1))) != 0, (DungeonComponent)(dungeonComponent));
					return;
				case 2:
					num = 6;
					break;
				case 6:
					{
						((PVETeamEditorPanel)(this)).RefreshFromComponent();
						if (dungeonComponent != null)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_00d7:
					obj = obj2;
					num = 7;
					break;
				}
			}
		}

		private void RegisterCoachCoreBoxEditSession()
		{
			int num = 9;
			TeamSaveData teamSaveData = default;
			object obj3 = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			DungeonComponent dungeonComponent = default;
			Scene scene2 = default;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj;
				switch (num)
				{
				case 1:
					teamSaveData = (TeamSaveData)obj3;
					if (gloryMemoryComponent == null || teamSaveData == null)
					{
						return;
					}
					num = 3;
					break;
				case 7:
					obj4 = null;
					goto IL_0157;
				case 4:
					obj4 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					goto IL_0157;
				case 5:
					obj = null;
					goto IL_0116;
				case 8:
					obj4 = null;
					goto IL_0157;
				case 0:
					if (_teamID == 0)
					{
						return;
					}
					num = 6;
					break;
				case 10:
				{
					DungeonComponent dungeonComponent2 = ((Entity)(scene2)).DungeonComp();
					if (dungeonComponent2 == null)
					{
						dungeonComponent = dungeonComponent2;
						num = 7;
					}
					else
					{
						dungeonComponent = dungeonComponent2;
						num = 4;
					}
					break;
				}
				default:
					if (!_isVtuberChallengeMode)
					{
						num = 0;
						break;
					}
					return;
				case 6:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene = clientScene2;
						num = 5;
					}
					else
					{
						scene = clientScene2;
						num = 2;
					}
					break;
				}
				case 11:
				{
					gloryMemoryComponent = (GloryMemoryComponent)obj2;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene2 = clientScene;
						num = 8;
					}
					else
					{
						scene2 = clientScene;
						num = 10;
					}
					break;
				}
				case 2:
					obj = ((Entity)(scene)).GloryMemoryComp();
					goto IL_0116;
				case 3:
					{
						((GloryMemoryComponent)(gloryMemoryComponent)).BeginCellBoxEdit((_teamID), (_slotID), (TeamSaveData)(teamSaveData));
						return;
					}
					IL_0116:
					obj2 = obj;
					num = 11;
					break;
					IL_0157:
					obj3 = obj4;
					num = 1;
					break;
				}
			}
		}

		private void ResetCoreBoxState()
		{
			_awaitingCoreBoxClose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_coreBoxOpening = (byte)(0) != 0;
			_teamSwitchPending = (byte)(0) != 0;
			_teamSelectionOpening = (byte)(0) != 0;
			_myTeamDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private static void CloseTeamSelectionIfOpen()
		{
			((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<Popup_TeamSelectionPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void RestoreInterruptedRoleShow()
		{
			((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((Item_Role_Big)(((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyBigRole));
			((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((Item_Role_Small)(((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MySmallRole2));
			((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((Item_Role_Small)(((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MySmallRole3));
			((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((Item_Role_Big)(((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyBigRole));
			((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((Item_Role_Small)(((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole2));
			((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((Item_Role_Small)(((CommonTeamEditor)(((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole3));
		}

		private void RestoreRoleShowEnd(Item_Role_Small role)
		{
			if (role != null)
			{
				switch (0)
				{
				}
				((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((GameObject)(role.OwnerGameObject), (UIAnimationAdapter)(((Item_Role_SmallBase)(role)).u_ComUIAnimationAdapter));
			}
		}

		private void RestoreRoleShowEnd(Item_Role_Big role)
		{
			if (role != null)
			{
				switch (0)
				{
				}
				((PVETeamEditorPanel)(this)).RestoreRoleShowEnd((GameObject)(role.OwnerGameObject), (UIAnimationAdapter)(((Item_Role_BigBase)(role)).u_ComUIAnimationAdapter));
			}
		}

		private void RestoreRoleShowEnd(GameObject roleObject, UIAnimationAdapter adapter)
		{
						goto __obf_state_359_default;
			__obf_state_359_1:
				if (((GameObject)(roleObject)).activeInHierarchy && (object)adapter != null)
				{
					goto __obf_state_359_2;
				}
				return;
			__obf_state_359_2:
				((UIAnimationAdapter)(adapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (1908845755));
				return;
			__obf_state_359_default:
				if (!(UnityEngine.Object)(roleObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_359_1;
				}
				return;


		}

		private void InitExplosivePoint()
		{
			int num = 0;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(this)).ViewComponent;
					if (yIUI_BattleTeamEditorComponent == null)
					{
						return;
					}
					break;
				case 1:
					((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).RefreshExplosivePoint();
					((PVETeamEditorPanel)(this)).UpdateExplosivePoint((yIUI_BattleTeamEditorComponent.ExplosiveSfID), (yIUI_BattleTeamEditorComponent.NextRound));
					return;
				}
				num = 1;
			}
		}

		private void UpdateExplosivePoint(int sfID, int nextRound)
		{
			int num = 1;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((TMP_Text)(((PVETeamEditorPanel)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)(1))) != 0);
					((UIStateBinder)(((PVETeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((1));
					return;
				case 5:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((sfID), (ExprUtility.Xor((-2097817526), (-2097817525))));
					num = ((passiveSkill != null) ? 2 : 0);
					break;
				case 4:
					((ETTask)(((Image)(((PVETeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					goto IL_0212;
				case 0:
					((UIStateBinder)(((PVETeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 2:
				{
					((TMP_Text)(((PVETeamEditorPanel)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					bool flag = (string.IsNullOrEmpty(((PassiveSkill)(passiveSkill)).Icon) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((PVETeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 4;
						break;
					}
					goto IL_0212;
				}
				default:
					((TMP_Text)(((PVETeamEditorPanel)(this)).u_ComTxt_Round_NumTextMeshProUGUI)).SetText((string)(nextRound.ToString()), (((byte)(1))) != 0);
					num = ((sfID == 0) ? 3 : 5);
					break;
				case 3:
					{
						((TMP_Text)(((PVETeamEditorPanel)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).SetText((string)(Lang.GetText((302094), (((byte)(0))) != 0)), (((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((PVETeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
						((ETTask)(((Image)(((PVETeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).SetImageSprite((string)("BattleModule/img_round_none.png"), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						((TMP_Text)(((PVETeamEditorPanel)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
						((UIStateBinder)(((PVETeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
						return;
					}
					IL_0212:
					num = 6;
					break;
				}
			}
		}

		private Tips_StrategyDetails GetStrategyDetailsTips(bool isMine)
		{
			return (isMine ? 0 : 1) switch
			{
				0 => ((PVETeamEditorPanel)(this)).MyStrategyDetailsTips, 
				_ => ((PVETeamEditorPanel)(this)).EnemyStrategyDetailsTips, 
			};
		}

		[AsyncStateMachine(typeof(<InitStrategyDetailsTips>d__140))]
		private unsafe ETTask InitStrategyDetailsTips()
		{
			<InitStrategyDetailsTips>d__140 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowStrategyDetailsTips>d__141))]
		private unsafe ETTask ShowStrategyDetailsTips(bool isMine)
		{
			<ShowStrategyDetailsTips>d__141 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isMine = isMine;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetStrategyDetailsMask(bool show)
		{
			int num = 1;
			PVETeamEditorPanel pVETeamEditorPanel2 = default;
			PVETeamEditorPanel pVETeamEditorPanel = default;
			int num2 = default;
			while (true)
			{
				PVETeamEditorPanel pVETeamEditorPanel3;
				int num3;
				switch (num)
				{
				case 2:
					pVETeamEditorPanel3 = pVETeamEditorPanel2;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007a;
				default:
					if (_isChallenge)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					pVETeamEditorPanel3 = pVETeamEditorPanel2;
					num3 = 1;
					goto IL_007a;
				case 4:
					if (!show)
					{
						pVETeamEditorPanel2 = this;
						num = 3;
					}
					else
					{
						pVETeamEditorPanel2 = this;
						num = 2;
					}
					break;
				case 0:
					{
						((PVETeamEditorPanelBase)(pVETeamEditorPanel)).ApplyStateMask((PVETeamEditorPanelBase.EMask)(num2));
						return;
					}
					IL_007a:
					num2 = num3;
					pVETeamEditorPanel = pVETeamEditorPanel3;
					num = 0;
					break;
				}
			}
		}

		private static void ApplyMyStrategyDetailsBlue(Tips_StrategyDetails tips)
		{
			if (tips != null)
			{
				switch (0)
				{
				}
				((Tips_StrategyDetailsBase)(tips)).ApplyStateFlip((Tips_StrategyDetailsBase.EFlip)(0));
			}
		}

		private static void ApplyMyTacticBlue(Item_Tactic item)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				((Item_TacticBase)(item)).ApplyStateFlip((Item_TacticBase.EFlip)(0));
			}
		}

		private unsafe void ApplyOutOfBattleMyTactic(Item_Tactic item)
		{
			int num = 3;
			TacticInfo tacticInfo = default;
			bool flag = default;
			int num2 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					num3 = ((item.tacticData.idx == tacticInfo.idx) ? 1 : 0);
					goto IL_00d5;
				case 4:
					flag = (byte)num2 != 0;
					goto IL_007f;
				case 1:
					yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(this)).ViewComponent;
					flag = (byte)(0) != 0;
					if (yIUI_BattleTeamEditorComponent != null)
					{
						num = 5;
						break;
					}
					goto IL_007f;
				case 5:
					num = ((!((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).TryGetOutOfBattleRecommendedTactic((BattleTeamEditorPageData)(_pageData), out tacticInfo)) ? 6 : 0);
					break;
				case 6:
					num3 = 0;
					goto IL_00d5;
				default:
					PVETeamEditorPanel.ApplyMyTacticBlue((Item_Tactic)(item));
					if (item == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					{
						((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_007f:
					num = 2;
					break;
					IL_00d5:
					num2 = num3;
					num = 4;
					break;
				}
			}
		}

		private void OnOutOfBattleTacticOrderChanged()
		{
			int num = 2;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).CommitMyTeamData())
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((PVETeamEditorPanel)(this)).SaveCoachTeamDataToCoreBox((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent));
					((PVETeamEditorPanel)(this)).RefreshFromComponent();
					return;
				}
				yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(this)).ViewComponent;
				if (yIUI_BattleTeamEditorComponent == null)
				{
					return;
				}
				num = 1;
			}
		}

		private void SaveCoachTeamDataToCoreBox(YIUI_BattleTeamEditorComponent comp)
		{
			int num = 3;
			GloryMemoryComponent gloryMemoryComponent = default;
			Scene scene = default;
			TeamSaveData myTeamSaveData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
					if (((GloryMemoryComponent)(gloryMemoryComponent)).GetEditingCoreBoxTeamId() == _teamID)
					{
						num = 8;
						break;
					}
					return;
				case 4:
					obj = null;
					goto IL_0150;
				case 1:
					obj = ((Entity)(scene)).GloryMemoryComp();
					goto IL_0150;
				default:
					if (_isVtuberChallengeMode)
					{
						return;
					}
					num = 0;
					break;
				case 9:
					myTeamSaveData = comp.MyTeamSaveData;
					if (myTeamSaveData != null)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					if (((GloryMemoryComponent)(gloryMemoryComponent)).GetEditingCoreBoxSlotId() != _slotID)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					if (_teamID == 0)
					{
						return;
					}
					num = 9;
					break;
				case 5:
					if (((YIUI_BattleTeamEditorComponent)(comp)).GetMyTeamId() == 0)
					{
						num = 6;
						break;
					}
					return;
				case 0:
					if (_teamSwitchPending)
					{
						return;
					}
					num = 2;
					break;
				case 11:
					gloryMemoryComponent = (GloryMemoryComponent)obj2;
					if (gloryMemoryComponent != null)
					{
						num = 10;
						break;
					}
					return;
				case 6:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 4;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 7:
					{
						TeamSaveData teamSaveData = myTeamSaveData;
						TraceRt.ViewEnter((ExprUtility.Multiply((945446107), (-1213289437))));
						((TeamSaveData)(teamSaveData)).SaveData();
						TraceRt.ViewExit();
						return;
					}
					IL_0150:
					obj2 = obj;
					num = 11;
					break;
				}
			}
		}

		private void SetStrategyDetailsTipsDragInteractable(Tips_StrategyDetails tips, bool interactable)
		{
			if (tips == null)
			{
				return;
			}
			int num = 6;
			int num3 = default;
			int num7 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			DragItemSlot dragItemSlot = default;
			bool flag = default;
			DragItem dragItem2 = default;
			DragItem dragItem3 = default;
			int num4 = default;
			DragItemSlot[] array = default;
			int num5 = default;
			while (true)
			{
				int num6;
				DragItem dragItem;
				int num2;
				switch (num)
				{
				case 11:
					num6 = ((((num3 < num7) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_029f;
				case 3:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound > 0)
					{
						num = 13;
						continue;
					}
					goto IL_009f;
				case 1:
					if (!((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).IsFromSaveData())
					{
						num = 4;
						continue;
					}
					goto IL_009f;
				case 15:
				{
					dragItemSlot.curItem.bCanDrag = flag;
					dragItemSlot.curItem.bCanPress = (interactable ? 1 : 0) == 0;
					DragItem curItem = dragItemSlot.curItem;
					if (!interactable)
					{
						dragItem2 = curItem;
						num = 8;
					}
					else
					{
						dragItem2 = curItem;
						num = 2;
					}
					continue;
				}
				case 7:
					((Behaviour)(dragItem3)).enabled = (((byte)num4)) != 0;
					goto IL_0196;
				case 4:
					battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
					if (battleWorldSnapshot != null)
					{
						num = 5;
						continue;
					}
					goto IL_009f;
				default:
					array = ((Tips_StrategyDetails)(tips)).GetTacticSlots();
					yIUI_BattleTeamEditorComponent = ((PVETeamEditorPanel)(this)).ViewComponent;
					num7 = 0;
					if (yIUI_BattleTeamEditorComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_009f;
				case 10:
					dragItemSlot = array[num3];
					if (!(UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
					{
						num = ((!interactable) ? 16 : 11);
						continue;
					}
					goto IL_0196;
				case 0:
					num3 = 0;
					goto IL_01eb;
				case 5:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						num = 3;
						continue;
					}
					goto IL_009f;
				case 13:
					num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
					goto IL_009f;
				case 16:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029f;
				case 12:
					flag = (byte)num5 != 0;
					dragItemSlot.bCanReleaseItem = flag;
					if ((UnityEngine.Object)(dragItemSlot.curItem) != (UnityEngine.Object)(null))
					{
						num = 15;
						continue;
					}
					goto IL_0196;
				case 14:
					if (num3 >= array.Length)
					{
						return;
					}
					num = 10;
					continue;
				case 2:
					dragItem = dragItem2;
					num2 = (flag ? 1 : 0);
					break;
				case 9:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01eb;
				case 8:
					{
						dragItem = dragItem2;
						num2 = 1;
						break;
					}
					IL_0196:
					num = 9;
					continue;
					IL_01eb:
					num = 14;
					continue;
					IL_029f:
					num5 = num6;
					num = 12;
					continue;
					IL_009f:
					num = 0;
					continue;
				}
				num4 = num2;
				dragItem3 = dragItem;
				num = 7;
			}
		}
	}
}
