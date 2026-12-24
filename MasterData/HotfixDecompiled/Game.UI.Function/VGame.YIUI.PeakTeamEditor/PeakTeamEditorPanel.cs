namespace VGame.YIUI.PeakTeamEditor
{
	[PanelEvent]
	public sealed class PeakTeamEditorPanel : PeakTeamEditorPanelBase, IYIUIOpen<PeakType>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HandleConfirmTeam>d__94 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			public Evt_CoachConfirmChallengeTeam evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005c;
						default:
							eTTask = ((ETTask)(((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).OnConfirmTeam((evt.TeamId), (evt.SlotId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
								break;
							}
							IL_005c:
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
		private struct <InitStrategyDetailsTips>d__153 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 6);
					ETTask eTTask = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask)(((Tips_StrategyDetails)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).MyStrategyDetailsTips)).Init((BoardData)(yIUI_BattleTeamEditorComponent.MyBoardData), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.MyBattleConf), (TeamSaveData)(null), (0), (Action<Item_Tactic>)(new Action<Item_Tactic>(peakTeamEditorPanel.ApplyOutOfBattleMyTactic))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0137;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 4:
							if (peakTeamEditorPanel._onTacticOrderChanged == null)
							{
								num2 = 8;
								continue;
							}
							goto IL_01ab;
						default:
							yIUI_BattleTeamEditorComponent = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).ViewComponent;
							if (yIUI_BattleTeamEditorComponent == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if (yIUI_BattleTeamEditorComponent.MyBattleConf == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 8:
							peakTeamEditorPanel._onTacticOrderChanged = peakTeamEditorPanel.OnOutOfBattleTacticOrderChanged;
							goto IL_01ab;
						case 0:
							if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).MyStrategyDetailsTips != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Tips_StrategyDetails)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).MyStrategyDetailsTips)).FreshDate();
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).MyStrategyDetailsTips.OnTacticOrderChanged = peakTeamEditorPanel._onTacticOrderChanged;
								break;
							}
							IL_01ab:
							num2 = 7;
							continue;
							IL_0137:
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
		private struct <KickOpponentAsync>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0132;
					}
					int num2 = 3;
					PVPInviteComponent pVPInviteComponent = default;
					object obj2 = default;
					PVPArenaComponent pVPArenaComponent = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 2:
							pVPInviteComponent = (PVPInviteComponent)obj2;
							if (pVPInviteComponent != null)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 6:
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy = (byte)(1) != 0;
							break;
						case 4:
							if (!((PeakTeamEditorPanel)(peakTeamEditorPanel)).CanKickOpponent())
							{
								goto end_IL_0037;
							}
							num2 = 5;
							continue;
						case 5:
						{
							PVPArenaComponent pVPArenaComponent2 = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
							if (pVPArenaComponent2 == null)
							{
								pVPArenaComponent = pVPArenaComponent2;
								num2 = 0;
							}
							else
							{
								pVPArenaComponent = pVPArenaComponent2;
								num2 = 1;
							}
							continue;
						}
						case 0:
							obj = null;
							goto IL_0123;
						default:
							if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						case 1:
							{
								obj = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
								goto IL_0123;
							}
							IL_0123:
							obj2 = obj;
							num2 = 2;
							continue;
						}
						goto IL_0132;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0132:
					try
					{
						num2 = ((num == 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015c;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((PVPInviteComponent)(pVPInviteComponent)).KickGuest())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_015c;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
									break;
								}
								IL_015c:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_022f;
								}
								break;
							case 1:
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy = (byte)(0) != 0;
								break;
							}
							break;
							IL_022f:
							num2 = 1;
						}
					}
					end_IL_002b:;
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
		private struct <OnClickBackAsync>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private PVPInviteComponent <invite>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					switch (num)
					{
					case 0:
						goto IL_0187;
					case 3:
						goto IL_0436;
					case 2:
						goto IL_04db;
					case 1:
						goto IL_04fc;
					}
					int num2 = 0;
					ref <OnClickBackAsync>d__80 reference2 = default;
					PVPArenaComponent pVPArenaComponent = default;
					object obj2 = default;
					ref <OnClickBackAsync>d__80 reference3 = default;
					while (true)
					{
						ref <OnClickBackAsync>d__80 reference;
						object obj;
						switch (num2)
						{
						case 5:
							if (!((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_002b;
						case 3:
							break;
						case 2:
							reference = ref reference2;
							obj = null;
							goto IL_0176;
						case 4:
							reference = ref reference2;
							obj = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
							goto IL_0176;
						case 6:
							goto IL_00de;
						default:
							goto IL_00f5;
						case 7:
							goto end_IL_0034;
						case 1:
							goto IL_0138;
							IL_0176:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 1;
							continue;
						}
						if (pVPArenaComponent == null)
						{
							reference2 = ref this;
							num2 = 2;
						}
						else
						{
							reference2 = ref this;
							num2 = 4;
						}
						continue;
						IL_0138:
						reference3.<invite>5__2 = (PVPInviteComponent)obj2;
						if (<invite>5__2 != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0621;
						IL_00de:
						if (((PVPInviteComponent)(<invite>5__2)).RoomId != 0L)
						{
							num2 = 7;
							continue;
						}
						goto IL_0621;
						IL_00f5:
						pVPArenaComponent = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
						if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType == PeakType.Room)
						{
							num2 = 5;
							continue;
						}
						goto IL_03f1;
						continue;
						end_IL_0034:
						break;
					}
					((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy = (byte)(1) != 0;
					goto IL_0187;
					IL_04fc:
					num2 = 8;
					goto IL_02dc;
					IL_04db:
					num2 = 9;
					goto IL_02dc;
					IL_0436:
					num2 = 14;
					goto IL_02dc;
					IL_0621:
					num2 = 0;
					goto IL_02dc;
					IL_03f1:
					num2 = 7;
					goto IL_02dc;
					IL_02dc:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_02dc;
						default:
							if (((PVPInviteComponent)(<invite>5__2)).RoomId == 0L)
							{
								break;
							}
							goto end_IL_02dc;
						case 13:
							eTTask = ((ETTask)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).ReturnToPvpEntranceAsync((2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0659;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0659;
						case 16:
							eTTask = ((ETTask)(YIUI_PeakTeamEditorComponentSystem.TryCancelMatch((PVPArenaComponent)(pVPArenaComponent)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0425;
						case 11:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).ReturnToPvpEntranceAsync((ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0508;
						case 5:
							if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).IsMatchingUi())
							{
								num2 = 16;
								continue;
							}
							goto IL_04a7;
						case 6:
							if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)7)
							{
								num2 = 19;
								continue;
							}
							goto end_IL_02dc;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							if (!((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.MatchSuccessUi)
							{
								if (pVPArenaComponent != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_0357;
							}
							goto end_IL_02dc;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_04a7;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0425;
						case 4:
							num2 = ((((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType == (PeakType)(1)) ? 13 : 1);
							continue;
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_02dc;
						case 7:
							if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).IsMatchPlay())
							{
								num2 = 10;
								continue;
							}
							goto IL_04a7;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0508;
						case 19:
							if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)8)
							{
								goto end_IL_02dc;
							}
							goto IL_0357;
						case 1:
							{
								((BasePanel)(peakTeamEditorPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
								goto end_IL_02dc;
							}
							IL_0425:
							num2 = 2;
							continue;
							IL_0357:
							num2 = 5;
							continue;
							IL_04a7:
							num2 = 4;
							continue;
							IL_0659:
							num2 = 15;
							continue;
							IL_0508:
							num2 = 17;
							continue;
						}
						goto IL_0621;
						continue;
						end_IL_02dc:
						break;
					}
					goto end_IL_002b;
					IL_0187:
					try
					{
						num2 = ((num == 0) ? 2 : 0);
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((PVPInviteComponent)(<invite>5__2)).QuitRoom((((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0225;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0225;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0225:
								num2 = 1;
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
									goto IL_028c;
								}
								break;
							case 0:
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							break;
							IL_028c:
							num2 = 0;
						}
					}
					num2 = 18;
					goto IL_02dc;
					end_IL_002b:;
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
		private struct <OnClickBottomButtonAsync>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private PVPArenaComponent <arena>5__2;

			private PVPInviteComponent <invite>5__3;

			private bool <ready>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)5)
							{
								goto IL_004c;
							}
							break;
						case 1:
							<arena>5__2 = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy = (byte)(1) != 0;
							break;
						}
						break;
						IL_004c:
						num2 = 1;
					}
					try
					{
						num2 = num switch
						{
							5 => 44, 
							3 => 4, 
							2 => 40, 
							1 => 9, 
							0 => 24, 
							4 => 12, 
							_ => 52, 
						};
						ETTask<bool> eTTask = default;
						ETTask eTTask2 = default;
						while (true)
						{
							bool flag;
							switch (num2)
							{
							case 44:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_08c1;
							case 19:
								<ready>5__4 = YIUI_PeakTeamEditorComponentSystem.IsRoleReady((RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetSelfRole()));
								if (YIUI_PeakTeamEditorComponentSystem.IsBothReady())
								{
									break;
								}
								num2 = 36;
								continue;
							case 12:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01bd;
							case 15:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 27:
								num = (<>1__state = 5);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 7:
							{
								string text2 = Lang.GetText((302089), (((byte)(0))) != 0);
								int num5 = 0;
								int num6 = 0;
								TraceRt.ViewEnter((427457603));
								UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
								TraceRt.ViewExit();
								break;
							}
							case 5:
								if (((PVPArenaComponent)(<arena>5__2)).TeamSaveData != null)
								{
									goto IL_023e;
								}
								goto IL_0474;
							case 50:
								eTTask = ((ETTask<bool>)(((PVPPeakComponent)(((PVPArenaComponent)(<arena>5__2)).PeakComp())).SetGloryMemory((((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.TeamID), (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.SlotID)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 35;
									continue;
								}
								goto IL_01f7;
							case 28:
								flag = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType == (PeakType)(1);
								if (flag)
								{
									num2 = 50;
									continue;
								}
								goto IL_0469;
							case 40:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01f7;
							case 2:
								if (!((ETTask<bool>)(eTTask)).GetResult())
								{
									break;
								}
								num2 = 0;
								continue;
							case 18:
								if (<arena>5__2.CurrentPhase != (EPVPArenaPhase)7)
								{
									num2 = 19;
									continue;
								}
								break;
							case 51:
								flag = (<ready>5__4 ? 1 : 0) == 0;
								if (flag)
								{
									num2 = 34;
									continue;
								}
								goto IL_09e5;
							case 41:
								if (!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).CanEnterRoomFight())
								{
									num2 = 7;
									continue;
								}
								goto IL_0892;
							case 4:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0886;
							case 3:
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
								eTTask = ((ETTask<bool>)(((PVPArenaComponent)(<arena>5__2)).OnStartMatch())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 48;
									continue;
								}
								goto IL_0886;
							case 11:
								if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType == (PeakType)(1))
								{
									num2 = 47;
									continue;
								}
								goto IL_0dbd;
							case 33:
							{
								string text6 = Lang.GetText((302089), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								int num13 = 0;
								int num14 = 0;
								TraceRt.ViewEnter((166398365));
								UIHelper.ShowTips((string)(text6), (TipsMode)(num13), (num14));
								TraceRt.ViewExit();
								break;
							}
							case 21:
								eTTask = ((ETTask<bool>)(((PVPInviteComponent)(<invite>5__3)).SetReady(((((<ready>5__4 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 27;
									continue;
								}
								goto IL_08c1;
							case 31:
								if (<arena>5__2 != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0474;
							case 36:
								if (!<ready>5__4)
								{
									num2 = 41;
									continue;
								}
								goto IL_0892;
							case 43:
								num = (<>1__state = 4);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 14:
							{
								string text5 = Lang.GetText((302091), (((byte)(0))) != 0);
								int num11 = ExprUtility.Multiply((-1691519837), (0));
								int num12 = 0;
								TraceRt.ViewEnter((ExprUtility.Add((-1782156799), (-2058555859))));
								UIHelper.ShowTips((string)(text5), (TipsMode)(num11), (num12));
								TraceRt.ViewExit();
								break;
							}
							case 9:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03fd;
							case 16:
							{
								string text4 = Lang.GetText((0x26E39E5D ^ 652673623), (((byte)(0))) != 0);
								int num9 = 0;
								int num10 = 0;
								TraceRt.ViewEnter((195517915));
								UIHelper.ShowTips((string)(text4), (TipsMode)(num9), (num10));
								TraceRt.ViewExit();
								break;
							}
							case 17:
								flag = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0) == 0;
								goto IL_0469;
							case 45:
								flag = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType == (PeakType)(1);
								if (flag)
								{
									num2 = 6;
									continue;
								}
								goto IL_09ce;
							default:
								num2 = ((!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).IsMatchPlay()) ? 30 : 32);
								continue;
							case 39:
								if (<arena>5__2.CurrentPhase == (EPVPArenaPhase)7)
								{
									break;
								}
								goto IL_09d9;
							case 20:
							{
								string text3 = Lang.GetText((302091), (((byte)(0))) != 0);
								int num7 = 0;
								int num8 = 0;
								TraceRt.ViewEnter((148746812));
								UIHelper.ShowTips((string)(text3), (TipsMode)(num7), (num8));
								TraceRt.ViewExit();
								break;
							}
							case 35:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 32:
								if (<arena>5__2 != null)
								{
									num2 = 39;
									continue;
								}
								goto IL_09d9;
							case 10:
								<invite>5__3 = ((PVPArenaComponent)(<arena>5__2)).InviteComp();
								if (<invite>5__3 == null)
								{
									break;
								}
								num2 = 18;
								continue;
							case 37:
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
								goto IL_0498;
							case 46:
								if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType == (PeakType)2)
								{
									num2 = 31;
									continue;
								}
								goto IL_023e;
							case 48:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 49:
								if (((ETTask<bool>)(eTTask)).GetResult())
								{
									num2 = 37;
									continue;
								}
								goto IL_0498;
							case 8:
								((ETTask)(eTTask2)).GetResult();
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
								break;
							case 47:
								if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.TeamID <= 0)
								{
									num2 = 33;
									continue;
								}
								goto IL_0dbd;
							case 0:
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
								break;
							case 22:
								flag = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0) == 0;
								goto IL_09ce;
							case 6:
								eTTask = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).SyncCurrentCellBoxToServerAsync())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 15;
									continue;
								}
								goto IL_03fd;
							case 29:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 1:
								if (<arena>5__2 == null)
								{
									break;
								}
								num2 = 45;
								continue;
							case 13:
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30062), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
								eTTask2 = ((ETTask)(YIUI_PeakTeamEditorComponentSystem.TryCancelMatch((PVPArenaComponent)(<arena>5__2)))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 29;
									continue;
								}
								goto IL_0966;
							case 25:
								if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.MatchSuccessUi)
								{
									break;
								}
								num2 = 23;
								continue;
							case 38:
							{
								string text = Lang.GetText((302091), (((byte)(0))) != 0);
								int num3 = 0;
								int num4 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((239291007));
								UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							case 23:
								num2 = ((!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).IsMatchingUi()) ? 11 : 13);
								continue;
							case 24:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0966;
							case 42:
								flag = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0) == 0;
								goto IL_09e5;
							case 30:
								if (<arena>5__2 != null)
								{
									num2 = 10;
									continue;
								}
								break;
							case 34:
								eTTask = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).SyncCurrentCellBoxToServerAsync())).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 43;
									continue;
								}
								goto IL_01bd;
							case 26:
								{
									<invite>5__3 = null;
									break;
								}
								IL_0886:
								num2 = 2;
								continue;
								IL_0474:
								num2 = 16;
								continue;
								IL_0892:
								num2 = 51;
								continue;
								IL_023e:
								num2 = 1;
								continue;
								IL_0966:
								num2 = 8;
								continue;
								IL_09e5:
								num2 = (flag ? 14 : 21);
								continue;
								IL_0498:
								num2 = 26;
								continue;
								IL_09d9:
								num2 = 25;
								continue;
								IL_01bd:
								num2 = 42;
								continue;
								IL_09ce:
								num2 = (flag ? 20 : 28);
								continue;
								IL_0469:
								num2 = ((!flag) ? 3 : 38);
								continue;
								IL_03fd:
								num2 = 22;
								continue;
								IL_08c1:
								num2 = 49;
								continue;
								IL_01f7:
								num2 = 17;
								continue;
								IL_0dbd:
								num2 = 46;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0e20;
								}
								break;
							case 1:
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.Busy = (byte)(0) != 0;
								break;
							}
							break;
							IL_0e20:
							num2 = 1;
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
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__147 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 6);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 1:
							eTTask = ((ETTask)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).<>n__1())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00a3;
						case 8:
							((ETTask)(eTTask)).GetResult();
							break;
						case 5:
						{
							ETTask[] array = new ETTask[2];
							array[ExprUtility.Multiply((-1691519837), (0))] = ((CommonTeamEditor)(((PeakTeamEditorPanelBase)(peakTeamEditorPanel)).u_UICommonTeamEditor)).PlayBattleHideAsync();
							array[1] = ((UIAnimationAdapter)(((PeakTeamEditorPanelBase)(peakTeamEditorPanel)).u_ComPeakTeamEditorPanelUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0));
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ff;
						}
						case 9:
							num2 = ((!peakTeamEditorPanel._closeForBattle) ? 1 : 5);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ff;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a3:
							num2 = 8;
							continue;
							IL_01ff:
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
		private struct <OnOpen>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PeakType peakType;

			public PeakTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						0 => 1, 
						2 => 18, 
						1 => 8, 
						_ => 24, 
					};
					ETTask eTTask2 = default;
					PVPArenaComponent pVPArenaComponent = default;
					ETTask<PeakPrepareStatus> eTTask = default;
					int num4 = default;
					PVPArenaComponent pVPArenaComponent2 = default;
					PVPInviteComponent pVPInviteComponent = default;
					object obj2 = default;
					PVPArenaComponent pVPArenaComponent3 = default;
					while (true)
					{
						int num3;
						object obj;
						switch (num2)
						{
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 25:
							if (peakType == (PeakType)(1))
							{
								num2 = 28;
								continue;
							}
							goto IL_043d;
						case 22:
							num3 = ((((pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)(11)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_06af;
						case 0:
							if (((ETTask<PeakPrepareStatus>)(eTTask)).GetResult() != PeakPrepareStatus.Success)
							{
								num2 = 2;
								continue;
							}
							goto IL_043d;
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03cb;
						case 16:
						{
							bool flag2 = (byte)num4 != 0;
							num2 = ((!(((((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.OpenDataReady ? 1 : 0) == 0) | flag2)) ? 25 : 13);
							continue;
						}
						case 19:
							if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType != peakType)
							{
								num2 = 14;
								continue;
							}
							goto IL_00c3;
						case 11:
							obj = ((PVPArenaComponent)(pVPArenaComponent2)).InviteComp();
							goto IL_06d9;
						case 6:
							pVPInviteComponent = (PVPInviteComponent)obj2;
							if (pVPInviteComponent != null)
							{
								num2 = 21;
								continue;
							}
							goto IL_05b6;
						case 14:
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType = peakType;
							goto IL_00c3;
						case 12:
							obj = null;
							goto IL_06d9;
						case 21:
							eTTask2 = ((ETTask)(((PVPInviteComponent)(pVPInviteComponent)).NormalizeStaleReady())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_04fc;
						case 10:
							if (peakType == PeakType.Room)
							{
								num2 = 15;
								continue;
							}
							goto IL_05b6;
						case 15:
						{
							PVPArenaComponent pVPArenaComponent4 = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
							if (pVPArenaComponent4 == null)
							{
								pVPArenaComponent2 = pVPArenaComponent4;
								num2 = 12;
							}
							else
							{
								pVPArenaComponent2 = pVPArenaComponent4;
								num2 = 11;
							}
							continue;
						}
						case 18:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04fc;
						case 23:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 29:
							eTTask2 = ((ETTask)(((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).EnsureLadderAsync())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_03cb;
						default:
							if (peakType == PeakType.Room)
							{
								num2 = 30;
								continue;
							}
							goto IL_03e8;
						case 7:
							((ETTask)(eTTask2)).GetResult();
							goto IL_02d1;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							goto IL_05b6;
						case 13:
							eTTask = ((ETTask<PeakPrepareStatus>)(((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).PreparePeakTeamEditorAsync((PeakType)((int)peakType)))).GetAwaiter();
							if (!((ETTask<PeakPrepareStatus>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00db;
						case 30:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30157), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							goto IL_03e8;
						case 28:
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.MatchSuccessUi = (byte)(0) != 0;
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.LadderMatchingUi = (byte)(0) != 0;
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.LastCountdownSec = -1;
							goto IL_043d;
						case 8:
							eTTask = (ETTask<PeakPrepareStatus>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00db;
						case 26:
							peakTeamEditorPanel._closeForBattle = (byte)(0) != 0;
							peakTeamEditorPanel._enemyTeamVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PageOpened = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (peakType == (PeakType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 5;
								continue;
							}
							goto IL_02d1;
						case 17:
							if (pVPArenaComponent3.CurrentPhase != (EPVPArenaPhase)ExprUtility.Xor((-2121671537), (-2121671549)))
							{
								num2 = 29;
								continue;
							}
							goto IL_02d1;
						case 5:
							pVPArenaComponent3 = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
							if (pVPArenaComponent3 != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_02d1;
						case 27:
							pVPArenaComponent = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
							num2 = ((peakType == PeakType.Room && pVPArenaComponent != null) ? 22 : 31);
							continue;
						case 2:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 31:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_06af;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							{
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
								flag = (byte)(1) != 0;
								break;
							}
							IL_06d9:
							obj2 = obj;
							num2 = 6;
							continue;
							IL_05b6:
							num2 = 20;
							continue;
							IL_06af:
							num4 = num3;
							num2 = 16;
							continue;
							IL_00c3:
							num2 = 26;
							continue;
							IL_00db:
							num2 = 0;
							continue;
							IL_02d1:
							num2 = 27;
							continue;
							IL_03e8:
							num2 = 19;
							continue;
							IL_03cb:
							num2 = 7;
							continue;
							IL_043d:
							num2 = 10;
							continue;
							IL_04fc:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 9 : 0);
					PVPArenaComponent pVPArenaComponent = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							if (((PVPArenaComponent)(pVPArenaComponent)).GameMode == (EPVPGameMode)3)
							{
								num2 = 1;
								continue;
							}
							goto IL_0176;
						default:
							num2 = ((num == (1)) ? 5 : 4);
							continue;
						case 1:
							eTTask = ((ETTask<bool>)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).OnOpen((PeakType)(1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_022f;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022f;
						case 4:
							pVPArenaComponent = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
							if (pVPArenaComponent != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0176;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0223;
						case 3:
							eTTask = ((ETTask<bool>)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).OnOpen((PeakType)(0)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0223;
						case 6:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0223:
							num2 = 6;
							continue;
							IL_0176:
							num2 = 3;
							continue;
							IL_022f:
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
		private struct <OnOpenTween>d__144 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0056;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0056:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshTeamFromCoreBoxAsync>d__96 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					ETTask<bool> eTTask = default;
					PVPArenaComponent pVPArenaComponent2 = default;
					PVPInviteComponent pVPInviteComponent = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 15:
							if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.TeamID > 0)
							{
								num2 = 3;
								continue;
							}
							break;
						case 11:
							if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp == null)
							{
								break;
							}
							num2 = 15;
							continue;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d7;
						case 0:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_0122;
						default:
							num2 = ((num != (1)) ? 11 : 6);
							continue;
						case 7:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							if (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.PeakType == PeakType.Room)
							{
								num2 = 13;
								continue;
							}
							goto IL_0122;
						case 3:
							eTTask = ((ETTask<bool>)(((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).ApplySelectedTeamToDungeon((((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.TeamID), (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.SlotID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01d7;
						case 9:
							obj = ((PVPArenaComponent)(pVPArenaComponent2)).InviteComp();
							goto IL_0361;
						case 13:
						{
							PVPArenaComponent pVPArenaComponent = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).GetArena();
							if (pVPArenaComponent == null)
							{
								pVPArenaComponent2 = pVPArenaComponent;
								num2 = 14;
							}
							else
							{
								pVPArenaComponent2 = pVPArenaComponent;
								num2 = 9;
							}
							continue;
						}
						case 10:
							pVPInviteComponent = (PVPInviteComponent)obj2;
							if (pVPInviteComponent != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0122;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							eTTask = ((ETTask<bool>)(((PVPInviteComponent)(pVPInviteComponent)).SetRoomGloryMemory((((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.TeamID), (((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp.SlotID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_01cb;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01cb;
						case 16:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							obj = null;
							goto IL_0361;
						case 8:
							{
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
								break;
							}
							IL_01cb:
							num2 = 0;
							continue;
							IL_0361:
							obj2 = obj;
							num2 = 10;
							continue;
							IL_0122:
							num2 = 8;
							continue;
							IL_01d7:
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
		private struct <ReturnToPvpEntranceAsync>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			public int mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00a4;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00db;
						case 0:
							if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("PVPMainEntrancePanel"), (((byte)(0))) != 0))
							{
								num2 = 4;
								continue;
							}
							goto IL_00a4;
						case 5:
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((mode)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00db;
						case 4:
							((BasePanel)(peakTeamEditorPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a4:
							num2 = 5;
							continue;
							IL_00db:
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
		private struct <ShowStrategyDetailsTips>d__154 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PeakTeamEditorPanel <>4__this;

			public bool isMine;

			private Tips_StrategyDetails <tips>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PeakTeamEditorPanel peakTeamEditorPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 17 : 13);
					ETTask eTTask = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					ref <ShowStrategyDetailsTips>d__154 reference3 = default;
					ref <ShowStrategyDetailsTips>d__154 reference = default;
					Tips_StrategyDetails tips_StrategyDetails2 = default;
					Tips_StrategyDetails tips_StrategyDetails5 = default;
					PeakTeamEditorPanel peakTeamEditorPanel4 = default;
					PeakTeamEditorPanel peakTeamEditorPanel2 = default;
					Tips_StrategyDetails tips_StrategyDetails = default;
					int num3 = default;
					while (true)
					{
						ref <ShowStrategyDetailsTips>d__154 reference2;
						Tips_StrategyDetails tips_StrategyDetails3;
						PeakTeamEditorPanel peakTeamEditorPanel3;
						Tips_StrategyDetails tips_StrategyDetails4;
						int num4;
						switch (num2)
						{
						case 16:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 23:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = peakTeamEditorPanel._onTacticOrderChanged;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips(((((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).CanEditStrategy() ? ((byte)1) : ((byte)0))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(1))) != 0);
							goto IL_035d;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0434;
						case 0:
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(null), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.EnemyBattleConf), (TeamSaveData)(null), (0), (Action<Item_Tactic>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0434;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 5:
							reference2 = ref reference3;
							tips_StrategyDetails3 = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).EnemyStrategyDetailsTips;
							goto IL_04d7;
						case 3:
							reference.<tips>5__2 = tips_StrategyDetails2;
							if (yIUI_BattleTeamEditorComponent == null)
							{
								break;
							}
							num2 = 12;
							continue;
						case 22:
							yIUI_BattleTeamEditorComponent = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).ViewComponent;
							if (!isMine)
							{
								reference3 = ref this;
								num2 = 5;
							}
							else
							{
								reference3 = ref this;
								num2 = 11;
							}
							continue;
						case 1:
							if (isMine)
							{
								num2 = 20;
								continue;
							}
							goto IL_040c;
						case 21:
						{
							((Tips_StrategyDetails)(<tips>5__2)).FreshDate();
							Tips_StrategyDetails tips_StrategyDetails6 = <tips>5__2;
							if (isMine)
							{
								tips_StrategyDetails5 = tips_StrategyDetails6;
								peakTeamEditorPanel4 = peakTeamEditorPanel;
								num2 = 4;
							}
							else
							{
								tips_StrategyDetails5 = tips_StrategyDetails6;
								peakTeamEditorPanel4 = peakTeamEditorPanel;
								num2 = 10;
							}
							continue;
						}
						case 4:
							peakTeamEditorPanel3 = peakTeamEditorPanel4;
							tips_StrategyDetails4 = tips_StrategyDetails5;
							num4 = (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(peakTeamEditorPanel)).PeakComp)).CanEditStrategy() ? 1 : 0);
							goto IL_0507;
						case 11:
							reference2 = ref reference3;
							tips_StrategyDetails3 = ((PeakTeamEditorPanel)(peakTeamEditorPanel)).MyStrategyDetailsTips;
							goto IL_04d7;
						case 12:
							if (<tips>5__2 == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 10:
							peakTeamEditorPanel3 = peakTeamEditorPanel4;
							tips_StrategyDetails4 = tips_StrategyDetails5;
							num4 = 0;
							goto IL_0507;
						case 18:
							if (peakTeamEditorPanel._onTacticOrderChanged == null)
							{
								num2 = 19;
								continue;
							}
							goto IL_0393;
						case 19:
							peakTeamEditorPanel._onTacticOrderChanged = peakTeamEditorPanel.OnOutOfBattleTacticOrderChanged;
							goto IL_0393;
						case 14:
							if (isMine)
							{
								break;
							}
							num2 = 15;
							continue;
						case 9:
							eTTask = ((ETTask)(((Tips_StrategyDetails)(<tips>5__2)).Init((BoardData)(yIUI_BattleTeamEditorComponent.MyBoardData), (BattleBuildConf)(yIUI_BattleTeamEditorComponent.MyBattleConf), (TeamSaveData)(null), (0), (Action<Item_Tactic>)(new Action<Item_Tactic>(peakTeamEditorPanel.ApplyOutOfBattleMyTactic))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_00de;
						case 15:
							if (yIUI_BattleTeamEditorComponent.EnemyBattleConf != null)
							{
								num2 = 0;
								continue;
							}
							break;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 22 : 7);
							continue;
						case 20:
							if (yIUI_BattleTeamEditorComponent.MyBattleConf != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_040c;
						case 8:
							((ETTask)(eTTask)).GetResult();
							<tips>5__2.OnTacticOrderChanged = null;
							((Tips_StrategyDetails)(<tips>5__2)).EnableDragTips((((byte)(0))) != 0);
							((Tips_StrategyDetails)(<tips>5__2)).EnableSplitLine((((byte)(0))) != 0);
							goto IL_035d;
						case 2:
							{
								((PeakTeamEditorPanel)(peakTeamEditorPanel2)).SetStrategyDetailsTipsDragInteractable((Tips_StrategyDetails)(tips_StrategyDetails), (((byte)num3)) != 0);
								peakTeamEditorPanel._strategyDetailsVisible = (byte)(1) != 0;
								peakTeamEditorPanel._strategyDetailsIsMine = isMine;
								((CommonTeamEditor)(((PeakTeamEditorPanelBase)(peakTeamEditorPanel)).u_UICommonTeamEditor)).ShowStrategyDetails(((isMine ? ((byte)1) : ((byte)0))) != 0);
								((PeakTeamEditorPanel)(peakTeamEditorPanel)).SetTeamStateTipsMask((((byte)(1))) != 0);
								break;
							}
							IL_035d:
							num2 = 21;
							continue;
							IL_04d7:
							tips_StrategyDetails2 = tips_StrategyDetails3;
							reference = ref reference2;
							num2 = 3;
							continue;
							IL_00de:
							num2 = 23;
							continue;
							IL_0393:
							num2 = 9;
							continue;
							IL_0507:
							num3 = num4;
							tips_StrategyDetails = tips_StrategyDetails4;
							peakTeamEditorPanel2 = peakTeamEditorPanel3;
							num2 = 2;
							continue;
							IL_040c:
							num2 = 14;
							continue;
							IL_0434:
							num2 = 8;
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
				<>1__state = -2;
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

		private const int SoundCancelMatch = 30062;

		private const int SoundStartMatch = 30063;

		private const int TextIdLadderMatchStart = 302070;

		private const int TextIdLadderMatching = 302071;

		private const int TextIdRoomReady = 302072;

		private const int TextIdRoomCancelReady = 302073;

		private const int TextIdRoomMatchStart = 302074;

		private const int TextIdExplosionPrefix = 302075;

		private const int TextIdSelectTeam = 302076;

		private const int TextIdViewTeam = 302077;

		private const int TextIdKick = 302078;

		private const int TextIdNoTeam = 302089;

		private const int TextIdTeamData = 302090;

		private const int TextIdSwitchTeam = 302091;

		private const int TextIdUnrevealed = 302094;

		private const int TextIdWaitingForEntry = 300880;

		private const int TextIdHelp = 300063;

		private const string RandomExplosionIconPath = "BattleModule/img_round_none.png";

		private const string InviteCodeFormat = "D6";

		private PeakTeamEditorDataSource _dataSource;

		private BattleTeamEditorPageData _pageData;

		private UnityAction _onBottomButtonClick;

		private UnityAction _onShareClick;

		private System.Action _onUpdate;

		private bool _explosivePointListVisible;

		private bool _interactionLocked;

		private bool _teamDragBlocked;

		private bool _enemyTeamVisible;

		private bool _closeForBattle;

		private int _shownMatchElapsedSec = -1;

		private TextMeshProUGUI _prepareBannerText;

		private bool _strategyDetailsVisible;

		private bool _strategyDetailsIsMine;

		private System.Action _onTacticOrderChanged;

		private static string TextLadderMatchStart => Lang.GetText((ExprUtility.Multiply((-162866423), (1844140998))), (((byte)(0))) != 0);

		private static string TextLadderMatching => Lang.GetText((302071), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);

		private static string TextRoomReady => Lang.GetText((302072), (((byte)(0))) != 0);

		private static string TextRoomCancelReady => Lang.GetText((302073), (((byte)(0))) != 0);

		private static string TextRoomMatchStart => Lang.GetText((302074), (((byte)(0))) != 0);

		private static string TextSelectTeam => Lang.GetText((302076), (((byte)(0))) != 0);

		private static string TextViewTeam => Lang.GetText((302077), (((byte)(0))) != 0);

		private static string TextKick => Lang.GetText((302078), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);

		private static string TextWaitingForEntry => Lang.GetText((300880), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);

		private Tips_StrategyDetails MyStrategyDetailsTips => ((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).MyStrategyDetailsTips;

		private Tips_StrategyDetails EnemyStrategyDetailsTips => ((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyStrategyDetailsTips;

		private TextMeshProUGUI u_ComTxt_Round_NumTextMeshProUGUI => ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Round_NumTextMeshProUGUI;

		private TextMeshProUGUI u_ComTxt_ExplosivePoint_1TextMeshProUGUI => ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI;

		private Image u_ComImg_Explosive_IconImage => ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComImg_Explosive_IconImage;

		private TextMeshProUGUI u_ComTxt_Explosive_DetailTextMeshProUGUI => ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_Explosive_DetailTextMeshProUGUI;

		private UIStateBinder u_ComTitleUIStateBinder => ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTitleUIStateBinder;

		private RectTransform u_ComW_NotObtainedRectTransform => ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_NotObtainedRectTransform;

		private YIUI_PeakTeamEditorComponent PeakComp => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PeakTeamEditorComponent>();

		private YIUI_BattleTeamEditorComponent ViewComponent => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();

		private PVPArenaComponent GetArena()
		{
			int num = 0;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						return null;
					}
					break;
				case 1:
					return ((Entity)(clientScene)).PVPArenaComp();
				}
				num = 1;
			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((PeakTeamEditorPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("Character");
			lstRes.Add("Skill");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExplosivePoint.prefab");
		}

		protected override void Initialize()
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 1:
				{
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanel)(this)).u_ComW_NotObtainedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UnityEngine.Events.UnityEvent)(((Button)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton)).onClick)).AddListener((UnityAction)(_onBottomButtonClick));
					((UnityEngine.Events.UnityEvent)(((Button)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_ShareUIButton)).onClick)).AddListener((UnityAction)(_onShareClick));
					((Btn_Battle_Back)(((PeakTeamEditorPanelBase)(this)).u_UIBtn_Battle_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
					((Item_TeamState_TipsBase)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1)).ApplyStateTipsColor((Item_TeamState_TipsBase.ETipsColor)(0));
					((Item_TeamState_TipsBase)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2)).ApplyStateTipsColor((Item_TeamState_TipsBase.ETipsColor)(1));
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				default:
					_onBottomButtonClick = OnClickBottomButton;
					_onShareClick = OnClickShare;
					_onUpdate = OnPanelUpdate;
					_dataSource = new PeakTeamEditorDataSource(((PeakTeamEditorPanel)(this)).ViewComponent);
					((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Bind((IBattleTeamEditorDataSource)(_dataSource));
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnCloseRequested = OnClickBack;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnDataChanged = OnTeamDataChanged;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnMyTeamDetailClicked = OnClickMyTeamDetail;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnEnemyTeamDetailClicked = OnClickEnemyAction;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnHelpClicked = OnEventHelpAction;
					((TMP_Text)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxtTextMeshProUGUI)).text = (string)(PeakTeamEditorPanel.TextSelectTeam);
					((TMP_Text)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxtTextMeshProUGUI_1)).text = (string)(PeakTeamEditorPanel.TextViewTeam);
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsRequested = HandleStrategyDetailsRequested;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnStrategyDetailsClosed = HandleStrategyDetailsClosed;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnExplosivePointListVisibleChanged = OnExplosivePointListVisibleChanged;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnTacticalAdjustmentClicked = OnClickBottomButton;
					if ((UnityEngine.Object)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_02fd;
				case 2:
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_02fd;
				case 0:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnGlorySlotDetailChanged)), (((byte)(0))) != 0);
						return;
					}
					IL_02fd:
					num = 1;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_447_default;
			__obf_state_447_2:
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CoachConfirmChallengeTeam>)(new Action<Evt_CoachConfirmChallengeTeam>(OnConfirmTeam)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PVPMatchResult>)(new Action<Evt_PVPMatchResult>(OnPvpMatchResult)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_BattleEntryReady>)(new Action<Evt_BattleEntryReady>(OnBattleEntryReady)), (((byte)(0))) != 0);
				goto IL_001d;
			__obf_state_447_default:
				eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_447_2;
				}
				goto IL_001d;
			__obf_state_447_1:
				{
					YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(_onUpdate));
					return;
				}
			IL_001d:
				goto __obf_state_447_1;


		}

		protected override void OnDisable()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_448_default;
			__obf_state_448_default:
				eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_448_0;
				}
				goto IL_002a;
			__obf_state_448_0:
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(OnTeamSortChange)));
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_FreashTactic>)(new Action<Evt_FreashTactic>(OnFreashTactic)));
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CoachConfirmChallengeTeam>)(new Action<Evt_CoachConfirmChallengeTeam>(OnConfirmTeam)));
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PVPMatchResult>)(new Action<Evt_PVPMatchResult>(OnPvpMatchResult)));
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BattleEntryReady>)(new Action<Evt_BattleEntryReady>(OnBattleEntryReady)));
				goto IL_002a;
			__obf_state_448_1:
				{
					YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(_onUpdate));
					_teamDragBlocked = (byte)(0) != 0;
					return;
				}
			IL_002a:
				goto __obf_state_448_1;


		}

		protected override void OnDestroy()
		{
			int num = 2;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor != null)
					{
						num = 6;
						break;
					}
					goto IL_0039;
				case 4:
				{
					((UnityEngine.Events.UnityEvent)(((Button)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton)).onClick)).RemoveListener((UnityAction)(_onBottomButtonClick));
					((UnityEngine.Events.UnityEvent)(((Button)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_ShareUIButton)).onClick)).RemoveListener((UnityAction)(_onShareClick));
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					break;
				}
				case 3:
					return;
				case 1:
					return;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				case 6:
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnExplosivePointListVisibleChanged = null;
					((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor.OnTacticalAdjustmentClicked = null;
					goto IL_0039;
				case 0:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnGlorySlotDetailChanged)));
						return;
					}
					IL_0039:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__75))]
		public unsafe ETTask<bool> OnOpen(PeakType peakType)
		{
			<OnOpen>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.peakType = peakType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__76))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RefreshAll()
		{
			int num = 4;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				int num4;
				int num2;
				switch (num)
				{
				case 3:
					num4 = num3;
					if (num4 == 7)
					{
						num5 = num4;
						num = 5;
						break;
					}
					goto IL_0148;
				case 2:
					num2 = 0;
					goto IL_0130;
				case 0:
				{
					int num6 = num5;
					((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).ApplyRoomTeamsToDungeon();
					((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).ApplyBalanceTeamToDungeon();
					((PeakTeamEditorPanel)(this)).RefreshTeamEditor();
					((PeakTeamEditorPanel)(this)).ApplyPlayerInfo();
					((PeakTeamEditorPanel)(this)).ApplyTeamTips();
					((PeakTeamEditorPanel)(this)).ApplyBottomButton();
					((PeakTeamEditorPanel)(this)).ApplyInviteCode();
					((PeakTeamEditorPanel)(this)).ApplyMidMask();
					if (num6 != 8)
					{
						num = 1;
						break;
					}
					return;
				}
				case 1:
					((PeakTeamEditorPanel)(this)).ApplyPrepareBanner();
					((PeakTeamEditorPanel)(this)).ApplyExplosivePoint();
					return;
				case 5:
					num4 = num5;
					((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).OnEnterPreBattle();
					goto IL_0148;
				default:
					{
						PVPArenaComponent pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
						if (pVPArenaComponent != null)
						{
							num2 = (int)pVPArenaComponent.CurrentPhase;
							goto IL_0130;
						}
						num = 2;
						break;
					}
					IL_0130:
					num3 = num2;
					num = 3;
					break;
					IL_0148:
					num5 = num4;
					num = 0;
					break;
				}
			}
		}

		protected override void OnEventHelpAction()
		{
			string text = ((cfg.common.Text)(((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((ExprUtility.Multiply((-1021032391), (-734212329)))))).Zh;
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComNode_TipRectTransform), (string)(text), (string)(""), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void OnClickBack()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsSelfLocked())
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PeakTeamEditorPanel)(this)).OnClickBackAsync())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnClickBackAsync>d__80))]
		private unsafe ETTask OnClickBackAsync()
		{
			<OnClickBackAsync>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReturnToPvpEntranceAsync>d__81))]
		private unsafe ETTask ReturnToPvpEntranceAsync(int mode)
		{
			<ReturnToPvpEntranceAsync>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickBottomButton()
		{
			UIButton uIButton = default;
						goto __obf_state_449_default;
			__obf_state_449_3:
				if (!((Selectable)(uIButton)).interactable)
				{
					return;
				}
				goto IL_0026;
			__obf_state_449_default:
				if (((PeakTeamEditorPanel)(this)).PeakComp.Busy)
				{
					return;
				}
				goto __obf_state_449_1;
			__obf_state_449_1:
				uIButton = ((PeakTeamEditorPanel)(this)).CurrentBottomButton();
				if ((UnityEngine.Object)(uIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_449_3;
				}
				goto IL_0026;
			__obf_state_449_0:
				{
					((ETTask)(((PeakTeamEditorPanel)(this)).OnClickBottomButtonAsync())).Coroutine();
					return;
				}
			IL_0026:
				goto __obf_state_449_0;


		}

		[AsyncStateMachine(typeof(<OnClickBottomButtonAsync>d__83))]
		private unsafe ETTask OnClickBottomButtonAsync()
		{
			<OnClickBottomButtonAsync>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickMyTeamDetail()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((PeakTeamEditorPanel)(this)).PeakComp.PeakType == (PeakType)2) ? 3 : 2);
					continue;
				case 3:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((ExprUtility.Multiply((-1691519837), (0))), (0), (EWindowOpenOption)(0)))).Coroutine();
					return;
				case 2:
				{
					YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = ((PeakTeamEditorPanel)(this)).PeakComp;
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_TeamSelectionPanel, int, int>((yIUI_PeakTeamEditorComponent.TeamID), (yIUI_PeakTeamEditorComponent.SlotID), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				}
				if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsSelfLocked())
				{
					return;
				}
				num = 0;
			}
		}

		private void OnClickEnemyAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETTask)(((PeakTeamEditorPanel)(this)).KickOpponentAsync())).Coroutine();
					return;
				default:
					if (!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsSelfLocked())
					{
						num = 0;
						break;
					}
					return;
				case 0:
					num = ((!((PeakTeamEditorPanel)(this)).CanKickOpponent()) ? 4 : 3);
					break;
				case 5:
					if (_pageData.showEnemyTeamDetail)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					if (_pageData != null)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int>((1), (0), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<KickOpponentAsync>d__86))]
		private unsafe ETTask KickOpponentAsync()
		{
			<KickOpponentAsync>d__86 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool CanKickOpponent()
		{
			int num = 12;
			PVPArenaComponent pVPArenaComponent = default;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			PVPInviteComponent pVPInviteComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 13:
					pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
					if (pVPArenaComponent == null)
					{
						obj2 = null;
						goto IL_01cd;
					}
					num = 2;
					break;
				case 1:
					num = ((pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)7) ? 8 : 9);
					break;
				case 4:
					if (((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning)
					{
						num = 3;
						break;
					}
					goto IL_0123;
				case 14:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					pVPBattlePrepareComponent = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					if (pVPBattlePrepareComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_0123;
				case 0:
					return (byte)(0) != 0;
				case 2:
					obj2 = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
					goto IL_01cd;
				default:
					num = ((((PeakTeamEditorPanel)(this)).PeakComp.PeakType == PeakType.Room) ? 13 : 6);
					break;
				case 11:
					if (((PVPInviteComponent)(pVPInviteComponent)).IsOwner)
					{
						num = 1;
						break;
					}
					goto IL_00fc;
				case 10:
					pVPInviteComponent = (PVPInviteComponent)obj;
					if (pVPInviteComponent != null)
					{
						num = 11;
						break;
					}
					goto IL_00fc;
				case 7:
					num = ((!YIUI_PeakTeamEditorComponentSystem.IsBothReady()) ? 5 : 0);
					break;
				case 9:
					return (byte)(0) != 0;
				case 5:
					{
						return YIUI_PeakTeamEditorComponentSystem.IsRolePresent((RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetOtherRole()));
					}
					IL_00fc:
					num = 14;
					break;
					IL_0123:
					num = 7;
					break;
					IL_01cd:
					obj = obj2;
					num = 10;
					break;
				}
			}
		}

		private void OnClickShare()
		{
			int num2 = default;
						goto __obf_state_450_default;
			__obf_state_450_default:
				if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsSelfLocked())
				{
					return;
				}
				goto __obf_state_450_3;
			__obf_state_450_3:
				if (((PeakTeamEditorPanel)(this)).PeakComp.PeakType != PeakType.Room)
				{
					return;
				}
				goto __obf_state_450_1;
			__obf_state_450_1:
				num2 = YIUI_PeakTeamEditorComponentSystem.GetInviteCode();
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_450_0;
			__obf_state_450_0:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<InviteCodeInterfacePanel, int>((num2), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;


		}

		private void HandleStrategyDetailsRequested(bool isMine)
		{
						goto __obf_state_451_default;
			__obf_state_451_1:
				if (!((PeakTeamEditorPanel)(this)).HasSelectedTeam())
				{
					return;
				}
				goto IL_0033;
			__obf_state_451_default:
				if (!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).CanEditStrategy())
				{
					return;
				}
				if (isMine)
				{
					goto __obf_state_451_1;
				}
				goto IL_0033;
			__obf_state_451_0:
				{
					((ETTask)(((PeakTeamEditorPanel)(this)).ShowStrategyDetailsTips(((isMine ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
			IL_0033:
				goto __obf_state_451_0;


		}

		private void OnTeamSortChange(Evt_TeamSortChange evt)
		{
			((PeakTeamEditorPanel)(this)).RefreshAll();
		}

		private void OnFreashTactic(Evt_FreashTactic evt)
		{
			((PeakTeamEditorPanel)(this)).RefreshAll();
		}

		private void OnTeamDataChanged()
		{
			((PeakTeamEditorPanel)(this)).RefreshAll();
		}

		private void OnConfirmTeam(Evt_CoachConfirmChallengeTeam evt)
		{
			((ETTask)(((PeakTeamEditorPanel)(this)).HandleConfirmTeam((evt)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<HandleConfirmTeam>d__94))]
		private unsafe ETTask HandleConfirmTeam(Evt_CoachConfirmChallengeTeam evt)
		{
			<HandleConfirmTeam>d__94 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnGlorySlotDetailChanged(Evt_GloryMemorySlotDetailChanged evt)
		{
						goto __obf_state_452_default;
			__obf_state_452_default:
				if (((PeakTeamEditorPanel)(this)).PeakComp == null)
				{
					return;
				}
				goto __obf_state_452_0;
			__obf_state_452_0:
				if (((PeakTeamEditorPanel)(this)).PeakComp.TeamID > 0)
				{
					goto __obf_state_452_4;
				}
				return;
			__obf_state_452_1:
				if (((PeakTeamEditorPanel)(this)).PeakComp.PeakType != PeakType.Room)
				{
					goto __obf_state_452_2;
				}
				goto IL_005f;
			__obf_state_452_2:
				if (((PeakTeamEditorPanel)(this)).PeakComp.PeakType != (PeakType)(1))
				{
					return;
				}
				goto IL_005f;
			__obf_state_452_4:
				if (((PeakTeamEditorPanel)(this)).PeakComp.TeamID == evt.TeamId)
				{
					goto __obf_state_452_1;
				}
				return;
			__obf_state_452_3:
				{
					((ETTask)(((PeakTeamEditorPanel)(this)).RefreshTeamFromCoreBoxAsync())).Coroutine();
					return;
				}
			IL_005f:
				goto __obf_state_452_3;


		}

		[AsyncStateMachine(typeof(<RefreshTeamFromCoreBoxAsync>d__96))]
		private unsafe ETTask RefreshTeamFromCoreBoxAsync()
		{
			<RefreshTeamFromCoreBoxAsync>d__96 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPvpMatchResult(Evt_PVPMatchResult evt)
		{
			((PeakTeamEditorPanel)(this)).TryShowMatchTimeout((evt));
			((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).OnMatchResult((EPVPMatchResult)((int)evt.Result));
			((PeakTeamEditorPanel)(this)).RefreshAll();
		}

		private void TryShowMatchTimeout(Evt_PVPMatchResult evt)
		{
			int num = 2;
			PVPMatchComponent pVPMatchComponent = default;
			object obj2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
				{
					string text = Lang.GetText((ExprUtility.Add((621537219), (-621235107))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((405926300));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					pVPMatchComponent = (PVPMatchComponent)obj2;
					if (pVPMatchComponent != null)
					{
						num = 6;
						continue;
					}
					return;
				case 3:
				{
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 4;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 0;
					}
					continue;
				}
				case 6:
					if (((PVPMatchComponent)(pVPMatchComponent)).ConsumeTimeoutNotice())
					{
						num = 7;
						continue;
					}
					return;
				default:
					if (evt.Result == (EPVPMatchResult)2)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					obj = null;
					break;
				case 5:
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhaseComponent<PVPMatchComponent>();
					break;
				}
				obj2 = obj;
				num = 1;
			}
		}

		private void OnBattleEntryReady(Evt_BattleEntryReady evt)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					goto case 3;
				case 3:
					num = 2;
					continue;
				case 2:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
					return;
				}
				_closeForBattle = (byte)(1) != 0;
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		private void OnPanelUpdate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchingUi())
					{
						num = 2;
						break;
					}
					return;
				default:
					num = (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).Tick((Time.deltaTime)) ? 3 : 4);
					break;
				case 4:
					if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchPlay())
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((PeakTeamEditorPanel)(this)).RefreshAll();
					return;
				case 2:
					((PeakTeamEditorPanel)(this)).ApplyMatchElapsedText();
					return;
				}
			}
		}

		private void RefreshTeamEditor()
		{
			int num = 6;
			TextMeshProUGUI textMeshProUGUI6 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				TextMeshProUGUI textMeshProUGUI5;
				string text2;
				switch (num)
				{
				case 10:
					textMeshProUGUI4 = textMeshProUGUI6;
					text = PeakTeamEditorPanel.TextKick;
					goto IL_0330;
				default:
					if (((PeakTeamEditorPanel)(this)).ViewComponent != null)
					{
						num = 11;
						break;
					}
					return;
				case 2:
					textMeshProUGUI5 = textMeshProUGUI3;
					text2 = PeakTeamEditorPanel.TextViewTeam;
					goto IL_0309;
				case 16:
					if (_teamDragBlocked)
					{
						num = 14;
						break;
					}
					goto IL_016e;
				case 9:
					textMeshProUGUI5 = textMeshProUGUI3;
					text2 = PeakTeamEditorPanel.TextSelectTeam;
					goto IL_0309;
				case 11:
					_pageData = ((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).BuildPageData();
					num = ((!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsSelfLocked()) ? 8 : 3);
					break;
				case 8:
					if (_teamDragBlocked)
					{
						num = 13;
						break;
					}
					goto IL_0063;
				case 0:
					((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Refresh((BattleTeamEditorPageData)(_pageData));
					goto IL_02d0;
				case 4:
				{
					((TMP_Text)(textMeshProUGUI7)).text = (string)(obj2);
					TextMeshProUGUI textMeshProUGUI8 = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxtTextMeshProUGUI_1;
					if (!((PeakTeamEditorPanel)(this)).CanKickOpponent())
					{
						textMeshProUGUI6 = textMeshProUGUI8;
						num = 7;
					}
					else
					{
						textMeshProUGUI6 = textMeshProUGUI8;
						num = 10;
					}
					break;
				}
				case 1:
					((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).Open((BattleTeamEditorPageData)(_pageData));
					((PeakTeamEditorPanel)(this)).PeakComp.PageOpened = (byte)(1) != 0;
					goto IL_02d0;
				case 5:
					_dataSource.AllowMove = (_teamDragBlocked ? 1 : 0) == 0;
					num = (((PeakTeamEditorPanel)(this)).PeakComp.PageOpened ? 0 : 1);
					break;
				case 13:
					_teamDragBlocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0063;
				case 7:
					textMeshProUGUI4 = textMeshProUGUI6;
					text = PeakTeamEditorPanel.TextViewTeam;
					goto IL_0330;
				case 14:
					((PeakTeamEditorPanel)(this)).ForceTeamDragOff();
					goto IL_016e;
				case 3:
					_teamDragBlocked = (byte)(1) != 0;
					goto IL_0063;
				case 15:
				{
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanel)(this)).u_ComW_NotObtainedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((PeakTeamEditorPanel)(this)).ApplyEnemyTeamVisual();
					((ETTask)(((PeakTeamEditorPanel)(this)).InitStrategyDetailsTips())).Coroutine();
					TextMeshProUGUI textMeshProUGUI2 = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxtTextMeshProUGUI;
					if (((PeakTeamEditorPanel)(this)).PeakComp.PeakType != (PeakType)2)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 9;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 2;
					}
					break;
				}
				case 12:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((PeakTeamEditorPanel)(this)).ApplyMatchLockVisual();
						((PeakTeamEditorPanel)(this)).ApplyMyStrategyLock();
						return;
					}
					IL_0330:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 12;
					break;
					IL_016e:
					num = 15;
					break;
					IL_02d0:
					num = 16;
					break;
					IL_0309:
					obj2 = text2;
					textMeshProUGUI7 = textMeshProUGUI5;
					num = 4;
					break;
					IL_0063:
					num = 5;
					break;
				}
			}
		}

		private void ForceTeamDragOff()
		{
			int num = 3;
			object obj2 = default;
			CommonTeamEditor commonTeamEditor = default;
			Item_Role_Small item_Role_Small2 = default;
			Item_Role_Small item_Role_Small4 = default;
			Item_Role_Big item_Role_Big2 = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj5;
				object obj6;
				switch (num)
				{
				case 5:
					obj3 = null;
					goto IL_012d;
				case 9:
					obj5 = null;
					goto IL_0107;
				case 6:
				{
					PeakTeamEditorPanel.SetRoleDragOff((DragItem)(obj2));
					Item_Role_Small item_Role_Small = ((CommonTeamEditor)(commonTeamEditor)).MySmallRole3;
					if (item_Role_Small == null)
					{
						item_Role_Small2 = item_Role_Small;
						num = 1;
					}
					else
					{
						item_Role_Small2 = item_Role_Small;
						num = 10;
					}
					break;
				}
				case 10:
					obj6 = ((Item_Role_SmallBase)(item_Role_Small2)).u_ComFloatDragItem;
					goto IL_0154;
				default:
					commonTeamEditor = ((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					if (commonTeamEditor != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					obj6 = null;
					goto IL_0154;
				case 4:
					obj3 = ((Item_Role_SmallBase)(item_Role_Small4)).u_ComFloatDragItem;
					goto IL_012d;
				case 8:
					obj5 = ((Item_Role_BigBase)(item_Role_Big2)).u_ComFloatDragItem;
					goto IL_0107;
				case 7:
				{
					PeakTeamEditorPanel.SetRoleDragOff((DragItem)(obj4));
					Item_Role_Small item_Role_Small3 = ((CommonTeamEditor)(commonTeamEditor)).MySmallRole2;
					if (item_Role_Small3 == null)
					{
						item_Role_Small4 = item_Role_Small3;
						num = 5;
					}
					else
					{
						item_Role_Small4 = item_Role_Small3;
						num = 4;
					}
					break;
				}
				case 2:
				{
					Item_Role_Big item_Role_Big = ((CommonTeamEditor)(commonTeamEditor)).MyBigRole;
					if (item_Role_Big == null)
					{
						item_Role_Big2 = item_Role_Big;
						num = 9;
					}
					else
					{
						item_Role_Big2 = item_Role_Big;
						num = 8;
					}
					break;
				}
				case 0:
					{
						PeakTeamEditorPanel.SetRoleDragOff((DragItem)(obj));
						return;
					}
					IL_012d:
					obj2 = obj3;
					num = 6;
					break;
					IL_0107:
					obj4 = obj5;
					num = 7;
					break;
					IL_0154:
					obj = obj6;
					num = 0;
					break;
				}
			}
		}

		private static void SetRoleDragOff(DragItem item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					item.bCanDrag = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}

		private bool HasSelectedTeam()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return ((PeakTeamEditorPanel)(this)).PeakComp.TeamID > 0;
				}
				num = ((((PeakTeamEditorPanel)(this)).PeakComp.PeakType == (PeakType)2) ? 2 : 1);
			}
		}

		private void ApplyMyStrategyLock()
		{
			int num = 3;
			Item_StrategySet item_StrategySet3 = default;
			Item_StrategySet item_StrategySet5 = default;
			CommonTeamEditor commonTeamEditor2 = default;
			Item_StrategySet item_StrategySet = default;
			int num2 = default;
			while (true)
			{
				Item_StrategySet item_StrategySet2;
				int num3;
				switch (num)
				{
				case 0:
					item_StrategySet2 = item_StrategySet3;
					num3 = 1;
					goto IL_00f0;
				case 2:
				{
					Item_StrategySet item_StrategySet4 = item_StrategySet5;
					if (!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsSelfLocked())
					{
						item_StrategySet3 = item_StrategySet4;
						num = 7;
					}
					else
					{
						item_StrategySet3 = item_StrategySet4;
						num = 0;
					}
					break;
				}
				case 1:
					return;
				case 7:
					item_StrategySet2 = item_StrategySet3;
					num3 = (((((PeakTeamEditorPanel)(this)).HasSelectedTeam() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00f0;
				case 4:
				{
					Item_StrategySet item_StrategySet6 = ((CommonTeamEditor)(commonTeamEditor2)).MyStrategy;
					if (item_StrategySet6 == null)
					{
						item_StrategySet5 = item_StrategySet6;
						num = 6;
					}
					else
					{
						item_StrategySet5 = item_StrategySet6;
						num = 2;
					}
					break;
				}
				case 6:
					return;
				default:
				{
					CommonTeamEditor commonTeamEditor = ((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					if (commonTeamEditor == null)
					{
						commonTeamEditor2 = commonTeamEditor;
						num = 1;
					}
					else
					{
						commonTeamEditor2 = commonTeamEditor;
						num = 4;
					}
					break;
				}
				case 5:
					{
						((Item_StrategySet)(item_StrategySet)).SetLocked((((byte)num2)) != 0);
						return;
					}
					IL_00f0:
					num2 = num3;
					item_StrategySet = item_StrategySet2;
					num = 5;
					break;
				}
			}
		}

		private void ApplyMatchLockVisual()
		{
			bool flag = default;
						goto __obf_state_453_default;
			__obf_state_453_4:
				_interactionLocked = flag;
				PeakTeamEditorPanel.SetDetailButtonLocked((RectTransform)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComLeftDetailWidgetRectTransform), ((flag ? ((byte)1) : ((byte)0))) != 0);
				PeakTeamEditorPanel.SetDetailButtonLocked((RectTransform)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComRightDetailWidgetRectTransform), ((flag ? ((byte)1) : ((byte)0))) != 0);
				PeakTeamEditorPanel.SetButtonLocked((Button)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_ShareUIButton), ((flag ? ((byte)1) : ((byte)0))) != 0);
				if (((PeakTeamEditorPanelBase)(this)).u_UIBtn_Battle_Back != null)
				{
					goto __obf_state_453_2;
				}
				goto IL_0036;
			__obf_state_453_default:
				flag = ((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsSelfLocked();
				if (flag == _interactionLocked)
				{
					return;
				}
				if (flag)
				{
					goto __obf_state_453_1;
				}
				goto IL_0026;
			__obf_state_453_2:
				PeakTeamEditorPanel.SetButtonLocked((Button)(((Btn_Battle_BackBase)(((PeakTeamEditorPanelBase)(this)).u_UIBtn_Battle_Back)).u_ComBtn_Battle_BackUIButton), ((flag ? ((byte)1) : ((byte)0))) != 0);
				((Btn_Battle_BackBase)(((PeakTeamEditorPanelBase)(this)).u_UIBtn_Battle_Back)).ApplyStatetype((Btn_Battle_BackBase.Etype)(0));
				goto IL_0036;
			__obf_state_453_1:
				((PeakTeamEditorPanel)(this)).CloseLockedOverlays();
				goto IL_0026;
			__obf_state_453_3:
				{
					PeakTeamEditorPanel.SetButtonLocked((Button)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_HelpUIButton), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((PeakTeamEditorPanel)(this)).SetCommonAuxButtonsLocked(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0036:
				goto __obf_state_453_3;
			IL_0026:
				goto __obf_state_453_4;


		}

		private void SetCommonAuxButtonsLocked(bool locked)
		{
			int num = 8;
			Item_Role_Big item_Role_Big4 = default;
			Item_Role_Small item_Role_Small2 = default;
			object obj7 = default;
			CommonTeamEditor commonTeamEditor = default;
			Item_Role_Small item_Role_Small5 = default;
			Item_StrategySet item_StrategySet2 = default;
			Item_Role_Small item_Role_Small4 = default;
			object obj3 = default;
			object obj11 = default;
			Item_Role_Small item_Role_Small7 = default;
			Item_Role_Big item_Role_Big2 = default;
			Item_StrategySet item_StrategySet4 = default;
			object obj5 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj6;
				object obj4;
				object obj12;
				object obj8;
				object obj9;
				object obj10;
				switch (num)
				{
				case 10:
					obj6 = null;
					goto IL_03a8;
				case 14:
					obj4 = null;
					goto IL_0333;
				case 13:
					obj12 = ((Item_Role_BigBase)(item_Role_Big4)).u_ComBtn_InfoDetailRectTransform;
					goto IL_02e5;
				case 20:
					obj8 = ((Item_Role_SmallBase)(item_Role_Small2)).u_ComBtn_InfoDetailRectTransform;
					goto IL_030c;
				case 7:
				{
					PeakTeamEditorPanel.SetRectButtonLocked((RectTransform)(obj7), ((locked ? ((byte)1) : ((byte)0))) != 0);
					Item_Role_Small item_Role_Small6 = ((CommonTeamEditor)(commonTeamEditor)).EnemySmallRole3;
					if (item_Role_Small6 == null)
					{
						item_Role_Small5 = item_Role_Small6;
						num = 10;
					}
					else
					{
						item_Role_Small5 = item_Role_Small6;
						num = 22;
					}
					break;
				}
				case 19:
					num = 16;
					break;
				case 1:
					((Item_StrategySet)(item_StrategySet2)).SetLocked(((locked ? ((byte)1) : ((byte)0))) != 0);
					goto case 19;
				case 9:
					obj4 = ((Item_Role_SmallBase)(item_Role_Small4)).u_ComBtn_InfoDetailRectTransform;
					goto IL_0333;
				case 4:
				{
					PeakTeamEditorPanel.SetRectButtonLocked((RectTransform)(obj3), ((locked ? ((byte)1) : ((byte)0))) != 0);
					Item_Role_Small item_Role_Small3 = ((CommonTeamEditor)(commonTeamEditor)).MySmallRole3;
					if (item_Role_Small3 == null)
					{
						item_Role_Small4 = item_Role_Small3;
						num = 14;
					}
					else
					{
						item_Role_Small4 = item_Role_Small3;
						num = 9;
					}
					break;
				}
				case 2:
					obj9 = null;
					goto IL_0381;
				case 16:
				{
					PeakTeamEditorPanel.SetRectButtonLocked((RectTransform)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComBtn_StrategyDetailsRectTransform), ((locked ? ((byte)1) : ((byte)0))) != 0);
					Item_Role_Big item_Role_Big3 = ((CommonTeamEditor)(commonTeamEditor)).MyBigRole;
					if (item_Role_Big3 == null)
					{
						item_Role_Big4 = item_Role_Big3;
						num = 15;
					}
					else
					{
						item_Role_Big4 = item_Role_Big3;
						num = 13;
					}
					break;
				}
				case 25:
				{
					PeakTeamEditorPanel.SetRectButtonLocked((RectTransform)(obj11), ((locked ? ((byte)1) : ((byte)0))) != 0);
					Item_Role_Small item_Role_Small8 = ((CommonTeamEditor)(commonTeamEditor)).EnemySmallRole2;
					if (item_Role_Small8 == null)
					{
						item_Role_Small7 = item_Role_Small8;
						num = 2;
					}
					else
					{
						item_Role_Small7 = item_Role_Small8;
						num = 0;
					}
					break;
				}
				case 18:
					num = 23;
					break;
				case 15:
					obj12 = null;
					goto IL_02e5;
				case 21:
					obj10 = null;
					goto IL_035a;
				case 12:
					obj10 = ((Item_Role_BigBase)(item_Role_Big2)).u_ComBtn_InfoDetailRectTransform;
					goto IL_035a;
				case 0:
					obj9 = ((Item_Role_SmallBase)(item_Role_Small7)).u_ComBtn_InfoDetailRectTransform;
					goto IL_0381;
				case 24:
					((Item_StrategySet)(item_StrategySet4)).SetLocked(((locked ? ((byte)1) : ((byte)0))) != 0);
					goto case 18;
				case 11:
					obj8 = null;
					goto IL_030c;
				default:
					commonTeamEditor = ((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					if (commonTeamEditor == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					PeakTeamEditorPanel.SetButtonLocked((Button)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComBtn_HelpUIButton), ((locked ? ((byte)1) : ((byte)0))) != 0);
					PeakTeamEditorPanel.SetButtonLocked((Button)(((CommonTeamEditorBase)(commonTeamEditor)).u_ComBtn_ExpandUIButton), ((locked ? ((byte)1) : ((byte)0))) != 0);
					Item_StrategySet item_StrategySet3 = ((CommonTeamEditor)(commonTeamEditor)).MyStrategy;
					if (item_StrategySet3 == null)
					{
						item_StrategySet4 = item_StrategySet3;
						num = 18;
					}
					else
					{
						item_StrategySet4 = item_StrategySet3;
						num = 24;
					}
					break;
				}
				case 17:
				{
					PeakTeamEditorPanel.SetRectButtonLocked((RectTransform)(obj5), ((locked ? ((byte)1) : ((byte)0))) != 0);
					Item_Role_Big item_Role_Big = ((CommonTeamEditor)(commonTeamEditor)).EnemyBigRole;
					if (item_Role_Big == null)
					{
						item_Role_Big2 = item_Role_Big;
						num = 21;
					}
					else
					{
						item_Role_Big2 = item_Role_Big;
						num = 12;
					}
					break;
				}
				case 22:
					obj6 = ((Item_Role_SmallBase)(item_Role_Small5)).u_ComBtn_InfoDetailRectTransform;
					goto IL_03a8;
				case 23:
				{
					Item_StrategySet item_StrategySet = ((CommonTeamEditor)(commonTeamEditor)).EnemyStrategy;
					if (item_StrategySet == null)
					{
						item_StrategySet2 = item_StrategySet;
						num = 19;
					}
					else
					{
						item_StrategySet2 = item_StrategySet;
						num = 1;
					}
					break;
				}
				case 5:
				{
					PeakTeamEditorPanel.SetRectButtonLocked((RectTransform)(obj2), ((locked ? ((byte)1) : ((byte)0))) != 0);
					Item_Role_Small item_Role_Small = ((CommonTeamEditor)(commonTeamEditor)).MySmallRole2;
					if (item_Role_Small == null)
					{
						item_Role_Small2 = item_Role_Small;
						num = 11;
					}
					else
					{
						item_Role_Small2 = item_Role_Small;
						num = 20;
					}
					break;
				}
				case 6:
					{
						PeakTeamEditorPanel.SetRectButtonLocked((RectTransform)(obj), ((locked ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0333:
					obj5 = obj4;
					num = 17;
					break;
					IL_03a8:
					obj = obj6;
					num = 6;
					break;
					IL_035a:
					obj11 = obj10;
					num = 25;
					break;
					IL_030c:
					obj3 = obj8;
					num = 4;
					break;
					IL_02e5:
					obj2 = obj12;
					num = 5;
					break;
					IL_0381:
					obj7 = obj9;
					num = 7;
					break;
				}
			}
		}

		private void CloseLockedOverlays()
		{
			_strategyDetailsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).HideStrategyDetails();
			PeakTeamEditorPanel.ClosePanelIfOpen<Popup_TeamSelectionPanel>();
			PeakTeamEditorPanel.ClosePanelIfOpen<TeamInfoDetailPanel>();
			PeakTeamEditorPanel.ClosePanelIfOpen<InviteCodeInterfacePanel>();
		}

		private static void ClosePanelIfOpen<T>() where T : BasePanel
		{
			if (YIUIFramework.Singleton<PanelMgr>.Inst != null && YIUIFramework.Singleton<PanelMgr>.Inst.ActiveSelf<T>())
			{
				YIUIFramework.Singleton<PanelMgr>.Inst.ClosePanel<T>((byte)(0) != 0, (byte)(0) != 0, (EWindowCloseOption)(0));
			}
		}

		private static void SetRectButtonLocked(RectTransform rect, bool locked)
		{
			Button button = default;
						goto __obf_state_454_default;
			__obf_state_454_3:
				button = ((UnityEngine.Component)(rect)).GetComponent<Button>();
				if ((UnityEngine.Object)(button) == (UnityEngine.Object)(null))
				{
					goto __obf_state_454_2;
				}
				goto IL_0075;
			__obf_state_454_default:
				if ((UnityEngine.Object)(rect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_454_3;
			__obf_state_454_2:
				button = ((UnityEngine.Component)(rect)).GetComponentInChildren<Button>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0075;
			__obf_state_454_1:
				{
					PeakTeamEditorPanel.SetButtonLocked((Button)(button), ((locked ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0075:
				goto __obf_state_454_1;


		}

		private static void SetButtonLocked(Button btn, bool locked)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(btn) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Selectable)(btn)).interactable = ((((locked ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(btn)).gameObject)).SetGray(((locked ? ((byte)1) : ((byte)0))) != 0, (ETextStyle)(5));
					return;
				}
				num = 1;
			}
		}

		private static void SetDetailButtonLocked(RectTransform widget, bool locked)
		{
			Button button = default;
						goto __obf_state_455_default;
			__obf_state_455_0:
				((GameObject)(((UnityEngine.Component)(widget)).gameObject)).SetGray(((locked ? ((byte)1) : ((byte)0))) != 0, (ETextStyle)(5));
				button = ((UnityEngine.Component)(widget)).GetComponentInChildren<Button>((((byte)(1))) != 0);
				if ((UnityEngine.Object)(button) != (UnityEngine.Object)(null))
				{
					goto __obf_state_455_2;
				}
				return;
			__obf_state_455_2:
				((Selectable)(button)).interactable = ((((locked ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
				return;
			__obf_state_455_default:
				if ((UnityEngine.Object)(widget) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_455_0;


		}

		private void ApplyEnemyTeamVisual()
		{
			int num = 4;
			int num4 = default;
			RectTransform rectTransform2 = default;
			bool flag = default;
			int num6 = default;
			int num8 = default;
			bool flag2 = default;
			int num5 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				int num10;
				int num3;
				int num7;
				int num2;
				switch (num)
				{
				default:
					num = ((_pageData == null) ? 9 : 10);
					break;
				case 0:
					((PeakTeamEditorPanel)(this)).PlayEnemyRolesShow();
					return;
				case 1:
					num10 = num4;
					((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01ca;
				case 6:
					num10 = num6;
					rectTransform2 = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComW_TeamRightRectTransform;
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num4 = num10;
						num = 1;
						break;
					}
					goto IL_01ca;
				case 3:
					flag = (byte)num8 != 0;
					flag2 = ((PeakTeamEditorPanel)(this)).CanKickOpponent();
					num = ((!flag) ? 11 : 2);
					break;
				case 5:
				{
					int num9 = num5;
					_enemyTeamVisible = flag;
					if (num9 != 0)
					{
						num = 0;
						break;
					}
					return;
				}
				case 8:
					num3 = num5;
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((flag | flag2) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01e6;
				case 9:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a0;
				case 10:
					num7 = (_pageData.showEnemyTeamDetail ? 1 : 0);
					goto IL_01a0;
				case 11:
					num2 = 0;
					goto IL_01ae;
				case 7:
					num3 = num4;
					rectTransform = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComRightDetailWidgetRectTransform;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num5 = num3;
						num = 8;
						break;
					}
					goto IL_01e6;
				case 2:
					{
						num2 = (((_enemyTeamVisible ? 1 : 0) == 0) ? 1 : 0);
						goto IL_01ae;
					}
					IL_01ae:
					num6 = num2;
					num = 6;
					break;
					IL_01a0:
					num8 = num7;
					num = 3;
					break;
					IL_01e6:
					num5 = num3;
					num = 5;
					break;
					IL_01ca:
					num4 = num10;
					num = 7;
					break;
				}
			}
		}

		private void PlayEnemyRolesShow()
		{
			int num = 0;
			Item_Role_Big item_Role_Big = default;
			Item_Role_Small item_Role_Small2 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			Item_Role_Small item_Role_Small3 = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			object obj3 = default;
			object obj5 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj6;
				object obj4;
				switch (num)
				{
				case 3:
					obj = ((Item_Role_BigBase)(item_Role_Big)).u_ComUIAnimationAdapter;
					goto IL_0226;
				case 10:
					obj6 = ((Item_Role_SmallBase)(item_Role_Small2)).u_ComUIAnimationAdapter;
					goto IL_024d;
				case 7:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).Coroutine();
					return;
				case 11:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter2)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
					goto IL_0139;
				case 4:
				{
					Item_Role_Small item_Role_Small4 = ((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole3;
					if (item_Role_Small4 == null)
					{
						item_Role_Small3 = item_Role_Small4;
						num = 13;
					}
					else
					{
						item_Role_Small3 = item_Role_Small4;
						num = 8;
					}
					break;
				}
				default:
				{
					Item_Role_Big item_Role_Big2 = ((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemyBigRole;
					if (item_Role_Big2 == null)
					{
						item_Role_Big = item_Role_Big2;
						num = 14;
					}
					else
					{
						item_Role_Big = item_Role_Big2;
						num = 3;
					}
					break;
				}
				case 13:
					obj4 = null;
					goto IL_0274;
				case 9:
					obj6 = null;
					goto IL_024d;
				case 2:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter3)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					goto IL_01e2;
				case 12:
					uIAnimationAdapter2 = (UIAnimationAdapter)obj3;
					if ((UnityEngine.Object)(uIAnimationAdapter2) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0139;
				case 1:
					uIAnimationAdapter3 = (UIAnimationAdapter)obj5;
					if ((UnityEngine.Object)(uIAnimationAdapter3) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01e2;
				case 8:
					obj4 = ((Item_Role_SmallBase)(item_Role_Small3)).u_ComUIAnimationAdapter;
					goto IL_0274;
				case 5:
				{
					Item_Role_Small item_Role_Small = ((CommonTeamEditor)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).EnemySmallRole2;
					if (item_Role_Small == null)
					{
						item_Role_Small2 = item_Role_Small;
						num = 9;
					}
					else
					{
						item_Role_Small2 = item_Role_Small;
						num = 10;
					}
					break;
				}
				case 6:
					uIAnimationAdapter = (UIAnimationAdapter)obj2;
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 14:
					{
						obj = null;
						goto IL_0226;
					}
					IL_0226:
					obj3 = obj;
					num = 12;
					break;
					IL_0139:
					num = 5;
					break;
					IL_01e2:
					num = 4;
					break;
					IL_0274:
					obj2 = obj4;
					num = 6;
					break;
					IL_024d:
					obj5 = obj6;
					num = 1;
					break;
				}
			}
		}

		private void ApplyPlayerInfo()
		{
			int num = 0;
			string text = default;
			PlayerComponent playerComponent = default;
			int num4 = default;
			PVPArenaComponent pVPArenaComponent = default;
			int num2 = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					num3 = (((PeakTeamEditorPanel)(this)).PeakComp.MatchSuccessUi ? 1 : 0);
					goto IL_01fe;
				case 3:
					num3 = 1;
					goto IL_01fe;
				case 12:
					num3 = 0;
					goto IL_01fe;
				case 11:
					text = ((PlayerComponent)(playerComponent)).Name;
					num4 = playerComponent.AccountLevel;
					goto IL_00a3;
				case 2:
					if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)8)
					{
						num = 7;
						break;
					}
					goto IL_018b;
				case 5:
					if (pVPArenaComponent.CurrentPhase != (EPVPArenaPhase)7)
					{
						num = 2;
						break;
					}
					goto IL_018b;
				case 4:
					if (num2 != 0)
					{
						num = 8;
						break;
					}
					goto IL_005c;
				case 1:
					((PeakTeamEditorPanel)(this)).BindRoleInfo((((byte)(1))) != 0, (string)(text), (num4), (RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetSelfRole()));
					roomSvrRoleInfo = null;
					num = ((!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchPlay()) ? 10 : 9);
					break;
				case 8:
					roomSvrRoleInfo = ((PVPArenaComponent)(pVPArenaComponent)).MatchOpponentRole;
					goto IL_005c;
				case 10:
					roomSvrRoleInfo = YIUI_PeakTeamEditorComponentSystem.GetOtherRole();
					goto IL_005c;
				default:
					playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
					text = string.Empty;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (playerComponent != null)
					{
						num = 11;
						break;
					}
					goto IL_00a3;
				case 9:
					pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
					num = ((pVPArenaComponent == null) ? 12 : 5);
					break;
				case 6:
					{
						((PeakTeamEditorPanel)(this)).BindRoleInfo((((byte)(0))) != 0, (string)(null), (0), (RoomSvrRoleInfo)(roomSvrRoleInfo));
						return;
					}
					IL_01fe:
					num2 = num3;
					num = 4;
					break;
					IL_018b:
					num = 3;
					break;
					IL_00a3:
					num = 1;
					break;
					IL_005c:
					num = 6;
					break;
				}
			}
		}

		private void BindRoleInfo(bool isLeft, string fallbackName, int fallbackLevel, RoomSvrRoleInfo role)
		{
			int num = ((!isLeft) ? 17 : 13);
			string text2 = default;
			TextMeshProUGUI textMeshProUGUI10 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			Item_FanBadge item_FanBadge = default;
			TextMeshProUGUI textMeshProUGUI12 = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			Item_FanBadge item_FanBadge2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI11;
				string text3;
				Item_FanBadge item_FanBadge3;
				TextMeshProUGUI textMeshProUGUI8;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				TextMeshProUGUI textMeshProUGUI4;
				switch (num)
				{
				case 2:
					if (!YIUI_PeakTeamEditorComponentSystem.IsRolePresent((RoomSvrRoleInfo)(role)))
					{
						num = 14;
						break;
					}
					goto IL_0238;
				case 21:
					text2 = ((RoomSvrRoleInfo)(role)).Name;
					goto IL_01fe;
				case 19:
					textMeshProUGUI11 = textMeshProUGUI10;
					text3 = text2;
					if (text3 == null)
					{
						obj2 = text3;
						textMeshProUGUI5 = textMeshProUGUI11;
						num = 18;
						break;
					}
					goto IL_02d9;
				case 16:
				{
					((TMP_Text)(textMeshProUGUI5)).text = (string)(obj2);
					TextMeshProUGUI textMeshProUGUI6 = textMeshProUGUI7;
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI3 = textMeshProUGUI6;
						num = 3;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI6;
						num = 7;
					}
					break;
				}
				case 15:
					item_FanBadge3 = ((PeakTeamEditorPanelBase)(this)).u_UIItem_FanBadge_1;
					goto IL_02bb;
				case 18:
					textMeshProUGUI11 = textMeshProUGUI5;
					text3 = string.Empty;
					goto IL_02d9;
				case 12:
					if (((RoomSvrRoleInfo)(role)).HasName)
					{
						num = 21;
						break;
					}
					goto IL_01fe;
				case 9:
					textMeshProUGUI8 = ((PeakTeamEditorPanelBase)(this)).u_ComRight_LVTextMeshProUGUI;
					goto IL_02ad;
				case 14:
					((TMP_Text)(textMeshProUGUI10)).text = (string)("?");
					((TMP_Text)(textMeshProUGUI7)).text = (string)("?");
					((Item_FanBadge)(item_FanBadge)).SetData((RoomSvrRoleInfo)(role), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 5:
					textMeshProUGUI7 = textMeshProUGUI12;
					num = ((!isLeft) ? 0 : 15);
					break;
				case 4:
					num2 = ((RoomSvrRoleInfo)(role)).Level;
					goto IL_01de;
				case 0:
					item_FanBadge3 = ((PeakTeamEditorPanelBase)(this)).u_UIItem_FanBadge_2;
					goto IL_02bb;
				case 7:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = num2.ToString();
					goto IL_0305;
				case 11:
					textMeshProUGUI10 = textMeshProUGUI9;
					num = (isLeft ? 20 : 9);
					break;
				case 8:
					item_FanBadge = item_FanBadge2;
					if (!isLeft)
					{
						num = 2;
						break;
					}
					goto IL_0238;
				default:
					textMeshProUGUI4 = ((PeakTeamEditorPanelBase)(this)).u_ComRight_IDTextMeshProUGUI;
					goto IL_029f;
				case 20:
					textMeshProUGUI8 = ((PeakTeamEditorPanelBase)(this)).u_ComLeft_LvTextMeshProUGUI;
					goto IL_02ad;
				case 10:
					text2 = fallbackName;
					num2 = fallbackLevel;
					if (role != null)
					{
						num = 12;
						break;
					}
					goto IL_01de;
				case 6:
					if (((RoomSvrRoleInfo)(role)).HasLevel)
					{
						num = 4;
						break;
					}
					goto IL_01de;
				case 13:
					textMeshProUGUI4 = ((PeakTeamEditorPanelBase)(this)).u_ComLeft_IDTextMeshProUGUI;
					goto IL_029f;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_0305;
				case 1:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((Item_FanBadge)(item_FanBadge)).SetData((RoomSvrRoleInfo)(role), ((isLeft ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_02bb:
					item_FanBadge2 = item_FanBadge3;
					num = 8;
					break;
					IL_029f:
					textMeshProUGUI9 = textMeshProUGUI4;
					num = 11;
					break;
					IL_01fe:
					num = 6;
					break;
					IL_0305:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					break;
					IL_01de:
					num = 19;
					break;
					IL_0238:
					num = 10;
					break;
					IL_02d9:
					obj2 = text3;
					textMeshProUGUI5 = textMeshProUGUI11;
					num = 16;
					break;
					IL_02ad:
					textMeshProUGUI12 = textMeshProUGUI8;
					num = 5;
					break;
				}
			}
		}

		private void ApplyTeamTips()
		{
			int num = 21;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			bool flag3 = default;
			int num3 = default;
			Item_TeamState_Tips item_TeamState_Tips3 = default;
			int num7 = default;
			int num8 = default;
			Item_TeamState_Tips item_TeamState_Tips2 = default;
			int num6 = default;
			bool flag2 = default;
			int num9 = default;
			int num4 = default;
			while (true)
			{
				int num10;
				int num2;
				Item_TeamState_Tips item_TeamState_Tips4;
				int num12;
				int num13;
				int num11;
				switch (num)
				{
				default:
					num = ((((PeakTeamEditorPanel)(this)).PeakComp.PeakType != (PeakType)2) ? 1 : 23);
					break;
				case 26:
				{
					RoomSvrRoleInfo roomSvrRoleInfo2 = YIUI_PeakTeamEditorComponentSystem.GetSelfRole();
					roomSvrRoleInfo = YIUI_PeakTeamEditorComponentSystem.GetOtherRole();
					if (YIUI_PeakTeamEditorComponentSystem.IsRoleReady((RoomSvrRoleInfo)(roomSvrRoleInfo2)))
					{
						num = 12;
					}
					else
					{
						num = ((!flag3) ? 24 : 5);
					}
					break;
				}
				case 14:
					flag3 = (byte)num3 != 0;
					num = ((_pageData == null) ? 4 : 6);
					break;
				case 7:
					num = ((!YIUI_PeakTeamEditorComponentSystem.IsRolePresent((RoomSvrRoleInfo)(roomSvrRoleInfo))) ? 10 : 11);
					break;
				case 5:
					PeakTeamEditorPanel.HideTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1));
					goto IL_01ec;
				case 2:
					num10 = (((PeakTeamEditorPanel)(this)).PeakComp.MatchSuccessUi ? 1 : 0);
					goto IL_04ea;
				case 15:
					num = ((!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchingUi()) ? 2 : 9);
					break;
				case 18:
					PeakTeamEditorPanel.ApplyOneTip((Item_TeamState_Tips)(item_TeamState_Tips3), (Item_TeamState_TipsBase.ETipsColor)(num7), (Item_TeamState_TipsBase.ETipsContent)(num8), (((byte)(1))) != 0);
					return;
				case 1:
					num2 = ((((PeakTeamEditorPanel)(this)).PeakComp.TeamID > 0) ? 1 : 0);
					goto IL_04ce;
				case 13:
					item_TeamState_Tips4 = item_TeamState_Tips2;
					num12 = num6;
					num13 = 3;
					goto IL_0518;
				case 0:
					item_TeamState_Tips4 = item_TeamState_Tips2;
					num12 = num6;
					num13 = 2;
					goto IL_0518;
				case 3:
					num2 = (_pageData.showMyTeamDetail ? 1 : 0);
					goto IL_04ce;
				case 6:
					num11 = (_pageData.showEnemyTeamDetail ? 1 : 0);
					goto IL_04dc;
				case 4:
					num11 = 0;
					goto IL_04dc;
				case 23:
					num = ((_pageData != null) ? 3 : 19);
					break;
				case 10:
					PeakTeamEditorPanel.ApplyOneTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2), (Item_TeamState_TipsBase.ETipsColor)(ExprUtility.Xor((-2097817526), (-2097817525))), (Item_TeamState_TipsBase.ETipsContent)(2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 12:
					PeakTeamEditorPanel.ApplyOneTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1), (Item_TeamState_TipsBase.ETipsColor)(0), (Item_TeamState_TipsBase.ETipsContent)(0), (((byte)(1))) != 0);
					goto IL_01ec;
				case 9:
					num10 = 1;
					goto IL_04ea;
				case 22:
					flag2 = (byte)num9 != 0;
					if (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchPlay())
					{
						num = (flag3 ? 16 : 27);
					}
					else
					{
						num = 26;
					}
					break;
				case 19:
					num2 = 0;
					goto IL_04ce;
				case 16:
					PeakTeamEditorPanel.HideTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1));
					goto IL_008c;
				case 8:
					PeakTeamEditorPanel.ApplyOneTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2), (Item_TeamState_TipsBase.ETipsColor)(1), (Item_TeamState_TipsBase.ETipsContent)(0), (((byte)(1))) != 0);
					return;
				case 27:
					PeakTeamEditorPanel.ApplyOneTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1), (Item_TeamState_TipsBase.ETipsColor)(0), (Item_TeamState_TipsBase.ETipsContent)(1), (((byte)(1))) != 0);
					goto IL_008c;
				case 17:
				{
					bool flag = (byte)num4 != 0;
					Item_TeamState_Tips item_TeamState_Tips = ((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2;
					int num5 = 1;
					if (!flag)
					{
						num6 = num5;
						item_TeamState_Tips2 = item_TeamState_Tips;
						num = 13;
					}
					else
					{
						num6 = num5;
						item_TeamState_Tips2 = item_TeamState_Tips;
						num = 0;
					}
					break;
				}
				case 20:
					num = ((!YIUI_PeakTeamEditorComponentSystem.IsRoleReady((RoomSvrRoleInfo)(roomSvrRoleInfo))) ? 7 : 8);
					break;
				case 24:
					PeakTeamEditorPanel.ApplyOneTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1), (Item_TeamState_TipsBase.ETipsColor)(0), (Item_TeamState_TipsBase.ETipsContent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0);
					goto IL_01ec;
				case 25:
					PeakTeamEditorPanel.HideTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2));
					return;
				case 11:
					{
						PeakTeamEditorPanel.HideTip((Item_TeamState_Tips)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2));
						return;
					}
					IL_04ce:
					num3 = num2;
					num = 14;
					break;
					IL_008c:
					num = ((!flag2) ? 15 : 25);
					break;
					IL_01ec:
					num = 20;
					break;
					IL_04ea:
					num4 = num10;
					num = 17;
					break;
					IL_04dc:
					num9 = num11;
					num = 22;
					break;
					IL_0518:
					num8 = num13;
					num7 = num12;
					item_TeamState_Tips3 = item_TeamState_Tips4;
					num = 18;
					break;
				}
			}
		}

		private static void ApplyOneTip(Item_TeamState_Tips tip, Item_TeamState_TipsBase.ETipsColor color, Item_TeamState_TipsBase.ETipsContent content, bool show)
		{
			if (tip == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(tip.OwnerGameObject)).SetActive(((show ? ((byte)1) : ((byte)0))) != 0);
					if (!show)
					{
						return;
					}
					break;
				case 1:
					((Item_TeamState_TipsBase)(tip)).ApplyStateTipsColor((Item_TeamState_TipsBase.ETipsColor)((int)color));
					((Item_TeamState_TipsBase)(tip)).ApplyStateTipsContent((Item_TeamState_TipsBase.ETipsContent)((int)content));
					return;
				}
				num = 1;
			}
		}

		private static void HideTip(Item_TeamState_Tips tip)
		{
			if (tip != null)
			{
				switch (0)
				{
				}
				((GameObject)(tip.OwnerGameObject)).SetActive((((byte)(0))) != 0);
			}
		}

		private void ApplyBottomButton()
		{
			int num = 20;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			int num10 = default;
			int num5 = default;
			bool flag = default;
			EPVPArenaPhase ePVPArenaPhase = default;
			object obj2 = default;
			int num13 = default;
			PVPArenaComponent pVPArenaComponent = default;
			int num8 = default;
			int num4 = default;
			while (true)
			{
				int num7;
				int num2;
				int num6;
				int num9;
				int num3;
				object obj;
				switch (num)
				{
				case 23:
					num7 = 0;
					goto IL_049b;
				case 8:
					num2 = (((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning ? 1 : 0);
					goto IL_04b7;
				case 26:
					num2 = 1;
					goto IL_04b7;
				case 18:
					num = ((!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchPlay()) ? 27 : 2);
					break;
				case 6:
					num6 = ((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).GetPreBattleRemainSec();
					goto IL_04e1;
				case 2:
					if (!((PeakTeamEditorPanel)(this)).PeakComp.MatchSuccessUi)
					{
						num = 9;
						break;
					}
					goto IL_046a;
				case 3:
				{
					int num12 = num10;
					((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)(5), (string)(PeakTeamEditorPanel.TextRoomMatchStart), (string)(ZString.Format((string)("{0}s"), (num12))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				case 13:
					((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)(4), (string)(PeakTeamEditorPanel.TextLadderMatching), (((byte)(0))) != 0);
					return;
				case 4:
				{
					int num11 = num5;
					((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)(5), (string)(PeakTeamEditorPanel.TextRoomMatchStart), (string)(ZString.Format((string)("{0}s"), (num11))), (((byte)(1))) != 0);
					return;
				}
				case 25:
					num9 = 0;
					goto IL_04c5;
				case 16:
					num9 = ((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).GetPreBattleRemainSec();
					goto IL_04c5;
				case 27:
					flag = YIUI_PeakTeamEditorComponentSystem.IsRoleReady((RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetSelfRole()));
					if (ePVPArenaPhase == (EPVPArenaPhase)7)
					{
						num = 1;
					}
					else
					{
						num = ((pVPBattlePrepareComponent == null) ? 10 : 5);
					}
					break;
				case 14:
					pVPBattlePrepareComponent = (PVPBattlePrepareComponent)obj2;
					num = ((ePVPArenaPhase != (EPVPArenaPhase)8) ? 18 : 22);
					break;
				case 10:
					num3 = 0;
					goto IL_04d3;
				case 17:
					if (num13 != 0)
					{
						num = ((pVPBattlePrepareComponent == null) ? 25 : 16);
					}
					else
					{
						num = 19;
					}
					break;
				default:
					pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
					if (pVPArenaComponent != null)
					{
						num7 = (int)pVPArenaComponent.CurrentPhase;
						goto IL_049b;
					}
					num = 23;
					break;
				case 11:
					ePVPArenaPhase = (EPVPArenaPhase)num8;
					if (pVPArenaComponent != null)
					{
						num = 21;
						break;
					}
					obj = null;
					goto IL_04a9;
				case 9:
					if (ePVPArenaPhase != (EPVPArenaPhase)7)
					{
						num = ((pVPBattlePrepareComponent == null) ? 12 : 8);
						break;
					}
					goto IL_046a;
				case 15:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04e1;
				case 24:
					if (num4 != 0)
					{
						num = ((pVPBattlePrepareComponent != null) ? 6 : 15);
					}
					else
					{
						num = (flag ? 0 : 28);
					}
					break;
				case 19:
					num = ((!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchingUi()) ? 7 : 13);
					break;
				case 1:
					num3 = 1;
					goto IL_04d3;
				case 21:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					goto IL_04a9;
				case 22:
					((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)(5), (string)(PeakTeamEditorPanel.TextRoomMatchStart), (string)(PeakTeamEditorPanel.TextWaitingForEntry), (((byte)(1))) != 0);
					return;
				case 0:
					((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)(4), (string)(PeakTeamEditorPanel.TextRoomCancelReady), (((byte)(0))) != 0);
					return;
				case 7:
					((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)(2), (string)(PeakTeamEditorPanel.TextLadderMatchStart), (((byte)(0))) != 0);
					return;
				case 5:
					num3 = (((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning ? 1 : 0);
					goto IL_04d3;
				case 12:
					num2 = 0;
					goto IL_04b7;
				case 28:
					{
						((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)(2), (string)(PeakTeamEditorPanel.TextRoomReady), ((((PeakTeamEditorPanel.HasOpponentPlayer() ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_04d3:
					num4 = num3;
					num = 24;
					break;
					IL_04e1:
					num5 = num6;
					num = 4;
					break;
					IL_049b:
					num8 = num7;
					num = 11;
					break;
					IL_04c5:
					num10 = num9;
					num = 3;
					break;
					IL_04a9:
					obj2 = obj;
					num = 14;
					break;
					IL_046a:
					num = 26;
					break;
					IL_04b7:
					num13 = num2;
					num = 17;
					break;
				}
			}
		}

		private static bool HasOpponentPlayer()
		{
			return YIUI_PeakTeamEditorComponentSystem.IsRolePresent((RoomSvrRoleInfo)(YIUI_PeakTeamEditorComponentSystem.GetOtherRole()));
		}

		private void OnExplosivePointListVisibleChanged(bool visible)
		{
			_explosivePointListVisible = visible;
			((PeakTeamEditorPanel)(this)).ApplyMatchButtonVisibility(((((PeakTeamEditorPanel)(this)).UsePanelCancelButton() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplyAdjustButton(EAdjustProgress state, string text, bool gray = false)
		{
			((PeakTeamEditorPanel)(this)).ApplyAdjustButton((PeakTeamEditorPanelBase.EAdjustProgress)((int)state), (string)(text), (string)(null), ((gray ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplyAdjustButton(EAdjustProgress state, string text, string timeText, bool gray)
		{
			int num = 5;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text2;
				switch (num)
				{
				default:
				{
					bool flag = ((PeakTeamEditorPanel)(this)).UsePanelCancelButton();
					((PeakTeamEditorPanel)(this)).ApplyMatchButtonVisibility(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 2 : 1);
					break;
				}
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					text2 = string.Empty;
					goto IL_025e;
				case 9:
					((TMP_Text)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_CompleteTextMeshProUGUI)).text = (string)(text);
					goto IL_0065;
				case 10:
					((TMP_Text)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_CountdownTextMeshProUGUI)).text = (string)(text);
					goto IL_0246;
				case 6:
					textMeshProUGUI = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_TimeTextMeshProUGUI;
					text2 = timeText;
					if (text2 == null)
					{
						obj = text2;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 3;
						break;
					}
					goto IL_025e;
				case 2:
					((PeakTeamEditorPanelBase)(this)).ApplyStateAdjustProgress((PeakTeamEditorPanelBase.EAdjustProgress)((int)state));
					((TMP_Text)(((PeakTeamEditorPanelBase)(this)).u_ComU_CountdownText)).text = (string)(text);
					((TMP_Text)(((PeakTeamEditorPanelBase)(this)).u_ComU_TimeText)).text = (string)(timeText);
					PeakTeamEditorPanel.SetBottomButtonGray((UIButton)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton), ((gray ? ((byte)1) : ((byte)0))) != 0);
					PeakTeamEditorPanel.SetBottomButtonGray((UIButton)(((PeakTeamEditorPanel)(this)).CommonBottomButton()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 0:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					goto IL_00e2;
				case 1:
					((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).ApplyStateAdjustProgress((CommonTeamEditorBase.EAdjustProgress)((int)PeakTeamEditorPanel.ToCommonProgress((PeakTeamEditorPanelBase.EAdjustProgress)((int)state))));
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_CompleteTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0065;
				case 8:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00e2;
				case 4:
					if ((UnityEngine.Object)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_CountdownTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0246;
				case 7:
					{
						PeakTeamEditorPanel.SetBottomButtonGray((UIButton)(((PeakTeamEditorPanel)(this)).CommonBottomButton()), ((gray ? ((byte)1) : ((byte)0))) != 0);
						PeakTeamEditorPanel.SetBottomButtonGray((UIButton)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton), (((byte)(0))) != 0);
						return;
					}
					IL_0065:
					num = 4;
					break;
					IL_025e:
					obj = text2;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 0;
					break;
					IL_00e2:
					num = 7;
					break;
					IL_0246:
					num = 8;
					break;
				}
			}
		}

		private bool UsePanelCancelButton()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchingUi();
				case 0:
					return (byte)(0) != 0;
				}
				num = (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchPlay() ? 2 : 0);
			}
		}

		private void ApplyMatchButtonVisibility(bool usePanel)
		{
			int num = 3;
			object obj4 = default;
			bool flag = default;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				object obj6;
				int num3;
				object obj5;
				switch (num)
				{
				case 2:
					obj6 = obj4;
					num3 = 0;
					goto IL_00e0;
				case 1:
					obj5 = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComBtn_TacticalAdjustmentUIStateBinder;
					goto IL_00bc;
				default:
					flag = (_explosivePointListVisible ? 1 : 0) == 0;
					PeakTeamEditorPanel.SetBottomButtonActive((UIStateBinder)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder), (((byte)ExprUtility.And((flag ? 1 : 0), (usePanel ? 1 : 0)))) != 0);
					if (((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor != null)
					{
						num = 1;
						break;
					}
					obj5 = null;
					goto IL_00bc;
				case 4:
					obj6 = obj4;
					num3 = (((usePanel ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00e0;
				case 5:
				{
					object obj2 = obj3;
					if (flag)
					{
						obj4 = obj2;
						num = 4;
					}
					else
					{
						obj4 = obj2;
						num = 2;
					}
					break;
				}
				case 0:
					{
						PeakTeamEditorPanel.SetBottomButtonActive((UIStateBinder)(obj), (((byte)num2)) != 0);
						return;
					}
					IL_00bc:
					obj3 = obj5;
					num = 5;
					break;
					IL_00e0:
					num2 = num3;
					obj = obj6;
					num = 0;
					break;
				}
			}
		}

		private static void SetBottomButtonActive(UIStateBinder binder, bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(binder) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(binder)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private UIButton CurrentBottomButton()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((PeakTeamEditorPanel)(this)).CommonBottomButton();
				case 1:
					return ((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton;
				}
				num = (((PeakTeamEditorPanel)(this)).UsePanelCancelButton() ? 1 : 0);
			}
		}

		private UIButton CommonBottomButton()
		{
			int num = 1;
			UIStateBinder uIStateBinder = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					uIStateBinder = (UIStateBinder)obj2;
					if ((UnityEngine.Object)(uIStateBinder) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return null;
				case 0:
					obj = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComBtn_TacticalAdjustmentUIStateBinder;
					goto IL_0073;
				default:
					if (((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor == null)
					{
						obj = null;
						goto IL_0073;
					}
					num = 0;
					break;
				case 2:
					{
						return ((UnityEngine.Component)(uIStateBinder)).GetComponent<UIButton>();
					}
					IL_0073:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private static CommonTeamEditorBase.EAdjustProgress ToCommonProgress(EAdjustProgress state)
		{
			int num;
			switch (state)
			{
			case EAdjustProgress.Complete:
				num = 1;
				goto IL_0008;
			case EAdjustProgress.CancelPreparation:
				return (CommonTeamEditorBase.EAdjustProgress)6;
			case EAdjustProgress.PvpBegin:
				return (CommonTeamEditorBase.EAdjustProgress)3;
			case EAdjustProgress.PvpMatching:
				num = 0;
				goto IL_0008;
			case EAdjustProgress.Challenge:
				return (CommonTeamEditorBase.EAdjustProgress)2;
			case EAdjustProgress.PvpSuccess:
				return (CommonTeamEditorBase.EAdjustProgress)5;
			case EAdjustProgress.Countdown:
				num = 2;
				goto IL_0008;
			default:
				{
					return (CommonTeamEditorBase.EAdjustProgress)2;
				}
				IL_0008:
				return num switch
				{
					0 => (CommonTeamEditorBase.EAdjustProgress)(4), 
					2 => (CommonTeamEditorBase.EAdjustProgress)(1), 
					_ => (CommonTeamEditorBase.EAdjustProgress)(0), 
				};
			}
		}

		private static void SetBottomButtonGray(UIButton btn, bool gray)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(btn) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Selectable)(btn)).interactable = ((((gray ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(btn)).gameObject)).SetGray(((gray ? ((byte)1) : ((byte)0))) != 0, (ETextStyle)(5));
					return;
				}
				num = 0;
			}
		}

		public void RefreshInviteCode()
		{
			((PeakTeamEditorPanel)(this)).ApplyInviteCode();
		}

		private void ApplyInviteCode()
		{
			int num = 5;
			PVPArenaComponent pVPArenaComponent = default;
			PVPInviteComponent pVPInviteComponent2 = default;
			bool? flag = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				bool? flag2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 8:
				{
					PVPInviteComponent pVPInviteComponent = ((PVPArenaComponent)(pVPArenaComponent)).InviteComp();
					if (pVPInviteComponent == null)
					{
						pVPInviteComponent2 = pVPInviteComponent;
						num = 9;
					}
					else
					{
						pVPInviteComponent2 = pVPInviteComponent;
						num = 1;
					}
					break;
				}
				case 1:
					flag2 = ((PVPInviteComponent)(pVPInviteComponent2)).IsOwner;
					goto IL_01b2;
				case 7:
					flag2 = null;
					goto IL_01b2;
				case 6:
				{
					PVPArenaComponent pVPArenaComponent2 = ((PeakTeamEditorPanel)(this)).GetArena();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 7;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 8;
					}
					break;
				}
				case 4:
				{
					bool? flag3 = flag;
					bool valueOrDefault = flag3 == true;
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_ShareUIButton)).gameObject)).SetActive(((valueOrDefault ? ((byte)1) : ((byte)0))) != 0);
					num2 = YIUI_PeakTeamEditorComponentSystem.GetInviteCode();
					TextMeshProUGUI textMeshProUGUI4 = ((PeakTeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI;
					if (num2 <= 0)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 3;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 10;
					}
					break;
				}
				case 9:
					flag2 = null;
					goto IL_01b2;
				default:
					num = ((((PeakTeamEditorPanel)(this)).PeakComp.PeakType == PeakType.Room) ? 6 : 2);
					break;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_01d9;
				case 2:
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_ShareUIButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 10:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = num2.ToString("D6");
					goto IL_01d9;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_01d9:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
					IL_01b2:
					flag = flag2;
					num = 4;
					break;
				}
			}
		}

		private void ApplyPrepareBanner()
		{
			int num = 2;
			bool flag2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					flag2 = (byte)num3 != 0;
					if ((UnityEngine.Object)(((PeakTeamEditorPanelBase)(this)).u_ComCountDownRectTransform) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_006e;
				default:
					flag = ((PeakTeamEditorPanel)(this)).PeakComp.PeakType == (PeakType)(0);
					if (!flag)
					{
						num = 8;
						break;
					}
					goto IL_00d9;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a9;
				case 8:
					if (!((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchPlay())
					{
						return;
					}
					goto IL_00d9;
				case 0:
					if ((UnityEngine.Object)(((PeakTeamEditorPanelBase)(this)).u_ComPreparingRectTransform) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_016f;
				case 9:
					((PeakTeamEditorPanel)(this)).ApplyMatchElapsedText();
					return;
				case 5:
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComCountDownRectTransform)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_006e;
				case 1:
					num2 = (((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).IsMatchingUi() ? 1 : 0);
					goto IL_01a9;
				case 7:
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComPreparingRectTransform)).gameObject)).SetActive(((((flag2 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_016f;
				case 3:
					{
						_shownMatchElapsedSec = -1;
						((PeakTeamEditorPanel)(this)).ApplyPrepareBannerText(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_006e:
					num = 0;
					break;
					IL_016f:
					num = ((!flag2) ? 3 : 9);
					break;
					IL_00d9:
					num = (flag ? 6 : 1);
					break;
					IL_01a9:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}

		private void ApplyPrepareBannerText(bool room)
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				TextMeshProUGUI textMeshProUGUI6;
				string text2;
				switch (num)
				{
				case 8:
					textMeshProUGUI4 = textMeshProUGUI5;
					text = "等待对手";
					goto IL_0179;
				case 0:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj2);
					return;
				case 10:
					if ((UnityEngine.Object)(_prepareBannerText) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0125;
				case 6:
					_prepareBannerText = ((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComPreparingRectTransform)).GetComponentInChildren<TextMeshProUGUI>((((byte)(1))) != 0);
					goto IL_0125;
				case 7:
				{
					TextMeshProUGUI prepareBannerText2 = _prepareBannerText;
					if (!((PeakTeamEditorPanel)(this)).IsRoomBothPreparing())
					{
						textMeshProUGUI5 = prepareBannerText2;
						num = 8;
					}
					else
					{
						textMeshProUGUI5 = prepareBannerText2;
						num = 5;
					}
					break;
				}
				case 1:
					if ((UnityEngine.Object)(_prepareBannerText) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = ((!room) ? 2 : 7);
					break;
				case 11:
					textMeshProUGUI6 = textMeshProUGUI2;
					text2 = "等待匹配";
					goto IL_01a0;
				default:
					if ((UnityEngine.Object)(((PeakTeamEditorPanelBase)(this)).u_ComPreparingRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				case 5:
					textMeshProUGUI4 = textMeshProUGUI5;
					text = "双方备战中";
					goto IL_0179;
				case 9:
					textMeshProUGUI6 = textMeshProUGUI2;
					text2 = "双方备战中";
					goto IL_01a0;
				case 2:
				{
					TextMeshProUGUI prepareBannerText = _prepareBannerText;
					if (!((PeakTeamEditorPanel)(this)).IsMatchOpponentReady())
					{
						textMeshProUGUI2 = prepareBannerText;
						num = 11;
					}
					else
					{
						textMeshProUGUI2 = prepareBannerText;
						num = 9;
					}
					break;
				}
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_01a0:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI6;
					num = 3;
					break;
					IL_0179:
					obj2 = text;
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
					break;
					IL_0125:
					num = 1;
					break;
				}
			}
		}

		private bool IsRoomBothPreparing()
		{
			int num = 7;
			EPVPArenaPhase ePVPArenaPhase = default;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			PVPArenaComponent pVPArenaComponent = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj;
				switch (num)
				{
				case 2:
					if (ePVPArenaPhase != (EPVPArenaPhase)7)
					{
						num = ((pVPBattlePrepareComponent != null) ? 5 : 1);
						break;
					}
					goto IL_00ba;
				case 1:
					return (byte)(0) != 0;
				default:
					pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
					if (pVPArenaComponent == null)
					{
						num = 0;
						break;
					}
					num3 = (int)pVPArenaComponent.CurrentPhase;
					goto IL_00e6;
				case 0:
					num3 = 0;
					goto IL_00e6;
				case 3:
					pVPBattlePrepareComponent = (PVPBattlePrepareComponent)obj2;
					if (!YIUI_PeakTeamEditorComponentSystem.IsBothReady())
					{
						num = 2;
						break;
					}
					goto IL_00ba;
				case 4:
					ePVPArenaPhase = (EPVPArenaPhase)num2;
					if (pVPArenaComponent == null)
					{
						obj = null;
						goto IL_00f3;
					}
					num = 8;
					break;
				case 5:
					return ((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning;
				case 8:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					goto IL_00f3;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_00ba:
					num = 6;
					break;
					IL_00f3:
					obj2 = obj;
					num = 3;
					break;
					IL_00e6:
					num2 = num3;
					num = 4;
					break;
				}
			}
		}

		private bool IsMatchOpponentReady()
		{
			int num = 4;
			PVPArenaComponent pVPArenaComponent = default;
			EPVPArenaPhase ePVPArenaPhase = default;
			int num3 = default;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num2;
				switch (num)
				{
				case 3:
					obj2 = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					goto IL_010b;
				default:
					pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
					if (pVPArenaComponent == null)
					{
						num = 1;
						break;
					}
					num2 = (int)pVPArenaComponent.CurrentPhase;
					goto IL_00fe;
				case 6:
					ePVPArenaPhase = (EPVPArenaPhase)num3;
					if (pVPArenaComponent == null)
					{
						obj2 = null;
						goto IL_010b;
					}
					num = 3;
					break;
				case 5:
					pVPBattlePrepareComponent = (PVPBattlePrepareComponent)obj;
					if (!((PeakTeamEditorPanel)(this)).PeakComp.MatchSuccessUi)
					{
						num = 8;
						break;
					}
					goto IL_00f3;
				case 8:
					if (ePVPArenaPhase != (EPVPArenaPhase)7)
					{
						num = ((pVPBattlePrepareComponent == null) ? 0 : 2);
						break;
					}
					goto IL_00f3;
				case 2:
					return ((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fe;
				case 7:
					{
						return (byte)(1) != 0;
					}
					IL_010b:
					obj = obj2;
					num = 5;
					break;
					IL_00fe:
					num3 = num2;
					num = 6;
					break;
					IL_00f3:
					num = 7;
					break;
				}
			}
		}

		private void ApplyMatchElapsedText()
		{
			int num2 = default;
						goto __obf_state_456_default;
			__obf_state_456_default:
				num2 = ((PeakTeamEditorPanel)(this)).GetMatchElapsedSec();
				if (num2 != _shownMatchElapsedSec)
				{
					goto __obf_state_456_1;
				}
				return;
			__obf_state_456_1:
				_shownMatchElapsedSec = num2;
				if ((UnityEngine.Object)(((PeakTeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_456_2;
			__obf_state_456_2:
				((TMP_Text)(((PeakTeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).SetText((string)("{0:00}:{1:00}"), (num2 / 60), (ExprUtility.Rem((num2), (60))));
				return;


		}

		private int GetMatchElapsedSec()
		{
			int num = 3;
			PVPArenaComponent pVPArenaComponent = default;
			PVPMatchComponent pVPMatchComponent = default;
			object obj = default;
			long num2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = null;
					goto IL_0124;
				case 7:
					return 0;
				case 1:
					obj2 = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhaseComponent<PVPMatchComponent>();
					goto IL_0124;
				case 0:
					pVPMatchComponent = (PVPMatchComponent)obj;
					if (pVPMatchComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_007e;
				case 2:
					if (((PVPMatchComponent)(pVPMatchComponent)).MatchStartTime > 0)
					{
						num = 8;
						continue;
					}
					goto IL_007e;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005e;
				case 8:
					num2 = ((TimeInfo)(ET.Singleton<TimeInfo>.Instance)).ClientNow() - ((PVPMatchComponent)(pVPMatchComponent)).MatchStartTime;
					if (num2 < 0)
					{
						num = 6;
						continue;
					}
					goto IL_005e;
				case 5:
					{
						return (int)(num2 / (1000));
					}
					IL_0124:
					obj = obj2;
					num = 0;
					continue;
					IL_005e:
					num = 5;
					continue;
					IL_007e:
					num = 7;
					continue;
				}
				PVPArenaComponent pVPArenaComponent2 = ((PeakTeamEditorPanel)(this)).GetArena();
				if (pVPArenaComponent2 == null)
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 4;
				}
				else
				{
					pVPArenaComponent = pVPArenaComponent2;
					num = 1;
				}
			}
		}

		private void ApplyMidMask()
		{
			int num = 13;
			bool flag = default;
			int num5 = default;
			YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = default;
			int num7 = default;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			EPVPArenaPhase ePVPArenaPhase = default;
			PVPArenaComponent pVPArenaComponent = default;
			object obj2 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				int num2;
				int num4;
				object obj;
				switch (num)
				{
				case 0:
					flag = (byte)num5 != 0;
					goto IL_0180;
				case 12:
					num = (((YIUI_PeakTeamEditorComponent)(yIUI_PeakTeamEditorComponent)).IsMatchingUi() ? 2 : 1);
					break;
				case 7:
					flag = (byte)num7 != 0;
					goto IL_0180;
				case 1:
					num6 = (yIUI_PeakTeamEditorComponent.MatchSuccessUi ? 1 : 0);
					goto IL_0224;
				case 2:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0224;
				case 11:
					num2 = (((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning ? 1 : 0);
					goto IL_0216;
				case 10:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0216;
				case 4:
					if (ePVPArenaPhase != (EPVPArenaPhase)7)
					{
						num = ((pVPBattlePrepareComponent != null) ? 11 : 8);
						break;
					}
					goto IL_0064;
				default:
					yIUI_PeakTeamEditorComponent = ((PeakTeamEditorPanel)(this)).PeakComp;
					num = ((yIUI_PeakTeamEditorComponent.PeakType == PeakType.Room) ? 6 : 12);
					break;
				case 5:
					num4 = 0;
					goto IL_01fa;
				case 14:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					goto IL_0208;
				case 9:
					pVPBattlePrepareComponent = (PVPBattlePrepareComponent)obj2;
					if (!YIUI_PeakTeamEditorComponentSystem.IsBothReady())
					{
						num = 4;
						break;
					}
					goto IL_0064;
				case 6:
					pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
					if (pVPArenaComponent != null)
					{
						num4 = (int)pVPArenaComponent.CurrentPhase;
						goto IL_01fa;
					}
					num = 5;
					break;
				case 3:
					ePVPArenaPhase = (EPVPArenaPhase)num3;
					if (pVPArenaComponent == null)
					{
						obj = null;
						goto IL_0208;
					}
					num = 14;
					break;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0216;
				case 15:
					{
						((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComMidMaskRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0216:
					num5 = num2;
					num = 0;
					break;
					IL_0208:
					obj2 = obj;
					num = 9;
					break;
					IL_01fa:
					num3 = num4;
					num = 3;
					break;
					IL_0224:
					num7 = num6;
					num = 7;
					break;
					IL_0180:
					num = 15;
					break;
					IL_0064:
					num = 10;
					break;
				}
			}
		}

		private void ApplyExplosivePointTitle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor == null)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComTxt_ExplosivePointTextMeshProUGUI)).text = (string)(Lang.GetText((302075), (((byte)(0))) != 0));
					return;
				}
				num = 1;
			}
		}

		private void ApplyExplosivePoint()
		{
			int num = 14;
			int num3 = default;
			PVPArenaComponent pVPArenaComponent = default;
			YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent2 = default;
			YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent3 = default;
			EPVPArenaPhase ePVPArenaPhase = default;
			int num4 = default;
			DungeonComponent dungeonComponent = default;
			PassiveSkill passiveSkill = default;
			object obj = default;
			while (true)
			{
				object obj2;
				YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent;
				int num2;
				switch (num)
				{
				case 11:
					((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).text = (string)(Lang.GetText((302094), (((byte)(0))) != 0));
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(((PeakTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).SetImageSprite((string)("BattleModule/img_round_none.png"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).text = (string)(string.Empty);
					((UIStateBinder)(((PeakTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((1));
					return;
				case 5:
					obj2 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0532;
				default:
				{
					((PeakTeamEditorPanel)(this)).ApplyExplosivePointTitle();
					YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent4 = ((PeakTeamEditorPanel)(this)).PeakComp;
					pVPArenaComponent = ((PeakTeamEditorPanel)(this)).GetArena();
					if (pVPArenaComponent == null)
					{
						yIUI_PeakTeamEditorComponent2 = yIUI_PeakTeamEditorComponent4;
						num = 4;
					}
					else
					{
						yIUI_PeakTeamEditorComponent2 = yIUI_PeakTeamEditorComponent4;
						num = 13;
					}
					break;
				}
				case 16:
					((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_Round_NumTextMeshProUGUI)).text = (string)("1");
					if (num3 != 0)
					{
						if (num3 == 0)
						{
							obj2 = null;
							goto IL_0532;
						}
						num = 5;
						break;
					}
					num = 11;
					break;
				case 6:
					((UIStateBinder)(((PeakTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((0));
					return;
				case 9:
				{
					YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent5 = yIUI_PeakTeamEditorComponent3;
					ePVPArenaPhase = (EPVPArenaPhase)num4;
					if (((YIUI_PeakTeamEditorComponent)(yIUI_PeakTeamEditorComponent5)).IsMatchPlay())
					{
						num = 1;
						break;
					}
					goto IL_0234;
				}
				case 12:
					((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_Round_NumTextMeshProUGUI)).text = (string)("1");
					((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).text = (string)(Lang.GetText((302094), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(((PeakTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).SetImageSprite((string)("BattleModule/img_round_none.png"), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).text = (string)(string.Empty);
					((UIStateBinder)(((PeakTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 15:
					if (((DungeonComponent)(dungeonComponent)).IsRoundFeatureUnlock((ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						num = 10;
						break;
					}
					goto IL_018d;
				case 2:
					((ETTask)(((Image)(((PeakTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					goto IL_0060;
				case 10:
					num3 = ((DungeonComponent)(dungeonComponent)).GetRoundFeature((1));
					goto IL_018d;
				case 0:
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					num3 = 0;
					if (dungeonComponent != null)
					{
						num = 15;
						break;
					}
					goto IL_018d;
				case 8:
					((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).text = (string)(((PassiveSkill)(passiveSkill)).Name);
					((GameObject)(((UnityEngine.Component)(((PeakTeamEditorPanel)(this)).u_ComImg_Explosive_IconImage)).gameObject)).SetActive(((((string.IsNullOrEmpty(((PassiveSkill)(passiveSkill)).Icon) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					if (!string.IsNullOrEmpty(((PassiveSkill)(passiveSkill)).Icon))
					{
						num = 2;
						break;
					}
					goto IL_0060;
				case 4:
					yIUI_PeakTeamEditorComponent = yIUI_PeakTeamEditorComponent2;
					num2 = 0;
					goto IL_0522;
				case 1:
					if (ePVPArenaPhase != (EPVPArenaPhase)7)
					{
						num = 12;
						break;
					}
					goto IL_0234;
				case 3:
					passiveSkill = (PassiveSkill)obj;
					num = ((passiveSkill != null) ? 8 : 6);
					break;
				case 13:
					yIUI_PeakTeamEditorComponent = yIUI_PeakTeamEditorComponent2;
					num2 = (int)pVPArenaComponent.CurrentPhase;
					goto IL_0522;
				case 7:
					{
						((TMP_Text)(((PeakTeamEditorPanel)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)(1))) != 0);
						((UIStateBinder)(((PeakTeamEditorPanel)(this)).u_ComTitleUIStateBinder)).ApplyState((1));
						return;
					}
					IL_0234:
					num = 0;
					break;
					IL_0522:
					num4 = num2;
					yIUI_PeakTeamEditorComponent3 = yIUI_PeakTeamEditorComponent;
					num = 9;
					break;
					IL_0532:
					obj = obj2;
					num = 3;
					break;
					IL_0060:
					num = 7;
					break;
					IL_018d:
					num = 16;
					break;
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(21));
			((PeakTeamEditorPanel)(this)).SetBottomAnimatorsEnabled((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__144))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__144 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
			int num = 2;
			CommonTeamEditor commonTeamEditor = default;
			BattleTeamEditorPanelController battleTeamEditorPanelController2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					BattleTeamEditorPanelController battleTeamEditorPanelController = ((CommonTeamEditor)(commonTeamEditor)).Controller;
					if (battleTeamEditorPanelController == null)
					{
						battleTeamEditorPanelController2 = battleTeamEditorPanelController;
						num = 4;
					}
					else
					{
						battleTeamEditorPanelController2 = battleTeamEditorPanelController;
						num = 3;
					}
					continue;
				}
				case 3:
					((BattleTeamEditorPanelController)(battleTeamEditorPanelController2)).ReplayPendingRoleShow();
					goto case 0;
				case 0:
				case 4:
					num = 1;
					continue;
				case 1:
					((BasePanel)(this)).OnOpenTweenEnd();
					return;
				}
				((PeakTeamEditorPanel)(this)).SetBottomAnimatorsEnabled((((byte)(1))) != 0);
				CommonTeamEditor commonTeamEditor2 = ((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
				if (commonTeamEditor2 == null)
				{
					commonTeamEditor = commonTeamEditor2;
					num = 0;
				}
				else
				{
					commonTeamEditor = commonTeamEditor2;
					num = 5;
				}
			}
		}

		protected override void OnCloseTweenStart()
		{
			int num = 2;
			CommonTeamEditor commonTeamEditor = default;
			CommonTeamEditor commonTeamEditor2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 0;
					continue;
				case 0:
				{
					CommonTeamEditor commonTeamEditor3 = ((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
					if (commonTeamEditor3 == null)
					{
						commonTeamEditor = commonTeamEditor3;
						num = 1;
					}
					else
					{
						commonTeamEditor = commonTeamEditor3;
						num = 5;
					}
					continue;
				}
				case 3:
					((CommonTeamEditor)(commonTeamEditor2)).HideExplosivePointListImmediate();
					goto case 6;
				case 5:
					((CommonTeamEditor)(commonTeamEditor)).HideStrategyDetails();
					goto case 1;
				case 1:
					num = 4;
					continue;
				case 4:
					((PeakTeamEditorPanel)(this)).SetBottomAnimatorsEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				((BasePanel)(this)).OnCloseTweenStart();
				((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(21));
				_strategyDetailsVisible = (byte)(0) != 0;
				CommonTeamEditor commonTeamEditor4 = ((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor;
				if (commonTeamEditor4 == null)
				{
					commonTeamEditor2 = commonTeamEditor4;
					num = 6;
				}
				else
				{
					commonTeamEditor2 = commonTeamEditor4;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__147))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__147 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnCloseTweenEnd()
		{
			((PeakTeamEditorPanel)(this)).SetBottomAnimatorsEnabled((((byte)(1))) != 0);
			((BasePanel)(this)).OnCloseTweenEnd();
		}

		private void SetBottomAnimatorsEnabled(bool enabled)
		{
			int num = 3;
			Animator animator = default;
			Animator animator2 = default;
			object obj2 = default;
			object obj4 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 0:
					CommonTeamEditor.MuteTacticalCountdownLayer((Animator)(animator));
					return;
				case 1:
					((Behaviour)(animator2)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0101;
				case 4:
					obj3 = ((UnityEngine.Component)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton)).GetComponent<Animator>();
					goto IL_0137;
				case 7:
					animator = (Animator)obj2;
					if ((UnityEngine.Object)(animator))
					{
						num = 5;
						break;
					}
					return;
				case 2:
					if (((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor == null)
					{
						obj = null;
						goto IL_0143;
					}
					num = 6;
					break;
				case 8:
					animator2 = (Animator)obj4;
					if ((UnityEngine.Object)(animator2))
					{
						num = 1;
						break;
					}
					goto IL_0101;
				default:
					if ((UnityEngine.Object)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					obj3 = null;
					goto IL_0137;
				case 5:
					((Behaviour)(animator)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
					if (enabled)
					{
						num = 0;
						break;
					}
					return;
				case 6:
					{
						obj = ((CommonTeamEditorBase)(((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor)).u_ComBtn_TacticalAdjustmentAnimator;
						goto IL_0143;
					}
					IL_0137:
					obj4 = obj3;
					num = 8;
					break;
					IL_0143:
					obj2 = obj;
					num = 7;
					break;
					IL_0101:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<InitStrategyDetailsTips>d__153))]
		private unsafe ETTask InitStrategyDetailsTips()
		{
			<InitStrategyDetailsTips>d__153 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowStrategyDetailsTips>d__154))]
		private unsafe ETTask ShowStrategyDetailsTips(bool isMine)
		{
			<ShowStrategyDetailsTips>d__154 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isMine = isMine;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void HandleStrategyDetailsClosed()
		{
			_strategyDetailsVisible = (byte)(0) != 0;
			((PeakTeamEditorPanel)(this)).SetTeamStateTipsMask((((byte)(0))) != 0);
		}

		private void SetTeamStateTipsMask(bool show)
		{
			Item_TeamState_TipsBase.EMask eMask = default;
						goto __obf_state_457_default;
			__obf_state_457_5:
				if (((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1 != null)
				{
					goto __obf_state_457_3;
				}
				goto IL_0026;
			__obf_state_457_1:
				if (((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2 != null)
				{
					goto __obf_state_457_0;
				}
				return;
			__obf_state_457_4:
				eMask = (Item_TeamState_TipsBase.EMask)(0);
				goto IL_004d;
			__obf_state_457_default:
				eMask = (Item_TeamState_TipsBase.EMask)(1);
				if (show)
				{
					goto __obf_state_457_4;
				}
				goto IL_004d;
			__obf_state_457_0:
				((Item_TeamState_TipsBase)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2)).ApplyStateMask((Item_TeamState_TipsBase.EMask)((int)eMask));
				return;
			__obf_state_457_3:
				{
					((Item_TeamState_TipsBase)(((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1)).ApplyStateMask((Item_TeamState_TipsBase.EMask)((int)eMask));
					goto IL_0026;
				}
			IL_004d:
				goto __obf_state_457_5;
			IL_0026:
				goto __obf_state_457_1;


		}

		private void SetStrategyDetailsTipsDragInteractable(Tips_StrategyDetails tips, bool interactable)
		{
			if (tips == null)
			{
				return;
			}
			DragItemSlot dragItemSlot = default;
			DragItemSlot[] array = default;
			int num2 = default;
						goto __obf_state_458_default;
			__obf_state_458_4:
				dragItemSlot.bCanReleaseItem = interactable;
				if ((UnityEngine.Object)(dragItemSlot.curItem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_458_2;
				}
				goto IL_002e;
			__obf_state_458_5:
				dragItemSlot = array[num2];
				if (!(UnityEngine.Object)(dragItemSlot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_458_4;
				}
				goto IL_002e;
			__obf_state_458_2:
				dragItemSlot.curItem.bCanDrag = interactable;
				dragItemSlot.curItem.bCanPress = (byte)(1) != 0;
				((Behaviour)(dragItemSlot.curItem)).enabled = (((byte)(1))) != 0;
				goto IL_002e;
			__obf_state_458_default:
				array = ((Tips_StrategyDetails)(tips)).GetTacticSlots();
				num2 = 0;
				goto IL_0076;
			__obf_state_458_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0076;
			__obf_state_458_3:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_458_5;
					}
					return;
				}
			IL_0076:
				goto __obf_state_458_3;
			IL_002e:
				goto __obf_state_458_0;


		}

		private unsafe void ApplyOutOfBattleMyTactic(Item_Tactic item)
		{
			if (item == null)
			{
				return;
			}
			int num = 3;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			TacticInfo tacticInfo = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					num = ((!((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).TryGetOutOfBattleRecommendedTactic((BattleTeamEditorPageData)(_pageData), out tacticInfo)) ? 5 : 1);
					break;
				default:
					yIUI_BattleTeamEditorComponent = ((PeakTeamEditorPanel)(this)).ViewComponent;
					flag = (byte)(0) != 0;
					if (yIUI_BattleTeamEditorComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_0047;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c3;
				case 0:
					flag = (byte)num3 != 0;
					goto IL_0047;
				case 1:
					num2 = ((item.tacticData.idx == tacticInfo.idx) ? 1 : 0);
					goto IL_00c3;
				case 2:
					{
						((Item_RefCardIcon_3)(((Item_TacticBase)(item)).u_UIIcon)).EnableLabel(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00c3:
					num3 = num2;
					num = 0;
					break;
					IL_0047:
					num = 2;
					break;
				}
			}
		}

		private void OnOutOfBattleTacticOrderChanged()
		{
			int num = 0;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).CommitMyTeamData())
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((YIUI_PeakTeamEditorComponent)(((PeakTeamEditorPanel)(this)).PeakComp)).ApplyMovedBattleOrder();
					((PeakTeamEditorPanel)(this)).RefreshAll();
					return;
				}
				yIUI_BattleTeamEditorComponent = ((PeakTeamEditorPanel)(this)).ViewComponent;
				if (yIUI_BattleTeamEditorComponent == null)
				{
					return;
				}
				num = 2;
			}
		}
	}
}
