namespace VGame.YIUI.BattleSettlementOutcome
{
	[PanelEvent]
	public sealed class BattleSettlementOutcomePanel : BattleSettlementOutcomePanelBase, IYIUIOpen<BattleSettlementData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementOutcomePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 0 : 5);
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d9;
						case 2:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((UIBase)(battleSettlementOutcomePanel)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d9;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01b0;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01b0:
							num2 = 2;
							continue;
							IL_00d9:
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
		private struct <OnEventCloseAction>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementOutcomePanel <>4__this;

			private int <version>5__2;

			private BattleSettlementData <data>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 8);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					int num3 = default;
					BasePanel basePanel = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)(num - (1)) > (uint)2)
							{
								num2 = 4;
								continue;
							}
							break;
						case 3:
							num2 = (battleSettlementOutcomePanel._data.IsPreview ? 7 : 2);
							continue;
						case 4:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							if (Time.unscaledTime < battleSettlementOutcomePanel._clickReadyTime)
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						case 2:
							if (battleSettlementOutcomePanel._scoreTransitionPending)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 7:
							eTTask = ((ETTask)(((BasePanel)(battleSettlementOutcomePanel)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_012a;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012a;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								<version>5__2 = battleSettlementOutcomePanel._openVersion;
								<data>5__3 = battleSettlementOutcomePanel._data;
								battleSettlementOutcomePanel._scoreTransitionPending = (byte)(1) != 0;
								break;
							}
							IL_012a:
							num2 = 0;
							continue;
						}
						try
						{
							num2 = 18;
							while (true)
							{
								int num4;
								switch (num2)
								{
								case 12:
									num4 = ExprUtility.Multiply((-1691519837), (0));
									break;
								case 7:
									eTTask = ((ETTask)(((BasePanel)(battleSettlementOutcomePanel)).CloseAsync((((byte)(1))) != 0, (((byte)(1))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 13;
										continue;
									}
									goto IL_0630;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03a6;
								case 6:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 4:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03b2;
								case 1:
									if (num3 != 0)
									{
										num2 = 7;
										continue;
									}
									goto end_IL_025a;
								case 0:
									if (!((ETTask<bool>)(eTTask2)).GetResult())
									{
										goto end_IL_025a;
									}
									num2 = 3;
									continue;
								case 13:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 17:
									eTTask2 = ((ETTask<bool>)(BattleSettleSceneHelper.WaitForScoreScene((<data>5__3)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 9;
										continue;
									}
									goto IL_03b2;
								case 10:
									((ETTask)(eTTask)).GetResult();
									if (<version>5__2 == battleSettlementOutcomePanel._openVersion)
									{
										num2 = 14;
										continue;
									}
									goto end_IL_025a;
								case 16:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_025a;
								case 14:
								{
									BasePanel basePanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel((string)("BattleSettlementScorePanel"));
									if (basePanel2 == null)
									{
										basePanel = basePanel2;
										num2 = 12;
									}
									else
									{
										basePanel = basePanel2;
										num2 = 11;
									}
									continue;
								}
								case 11:
									num4 = (((UIBase)(basePanel)).ActiveSelf ? 1 : 0);
									break;
								case 9:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 5:
								{
									((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30166), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									Evt_BattleSettlementOutcomePanelClose evt_BattleSettlementOutcomePanelClose = new Evt_BattleSettlementOutcomePanelClose
									{
										ViewData = <data>5__3
									};
									TraceRt.ViewEnter((231325974));
									ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_BattleSettlementOutcomePanelClose));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask3)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_03a6;
								}
								case 8:
									if (battleSettlementOutcomePanel.tweenClosing)
									{
										goto end_IL_025a;
									}
									num2 = 5;
									continue;
								case 19:
									if (!((UIBase)(battleSettlementOutcomePanel)).ActiveSelf)
									{
										goto end_IL_025a;
									}
									num2 = 8;
									continue;
								case 3:
									if (<version>5__2 != battleSettlementOutcomePanel._openVersion)
									{
										goto end_IL_025a;
									}
									num2 = 19;
									continue;
								default:
									num2 = (num - (1)) switch
									{
										1 => 2, 
										2 => 15, 
										0 => 4, 
										_ => 17, 
									};
									continue;
								case 15:
									{
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0630;
									}
									IL_0630:
									num2 = 16;
									continue;
									IL_03b2:
									num2 = 0;
									continue;
									IL_03a6:
									num2 = 10;
									continue;
								}
								num3 = num4;
								num2 = 1;
								continue;
								end_IL_025a:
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
										num2 = 2;
										continue;
									}
									break;
								case 0:
									battleSettlementOutcomePanel._scoreTransitionPending = (byte)(0) != 0;
									break;
								case 2:
									if (<version>5__2 == battleSettlementOutcomePanel._openVersion)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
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
					<data>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<data>5__3 = default;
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
		private struct <OnOpen>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSettlementOutcomePanel <>4__this;

			public BattleSettlementData data;

			private ETTask <unlocksTask>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c9;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(<unlocksTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_024f;
						default:
							num2 = ((num != (1)) ? 4 : 3);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024f;
						case 4:
						{
							battleSettlementOutcomePanel._openVersion = ExprUtility.Add((battleSettlementOutcomePanel._openVersion), (1));
							battleSettlementOutcomePanel._scoreTransitionPending = (byte)(0) != 0;
							battleSettlementOutcomePanel._clickReadyTime = Time.unscaledTime + 1671585825;
							battleSettlementOutcomePanel._data = data;
							ETTask eTTask2 = ((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).UpdateRewardsAsync();
							<unlocksTask>5__2 = ((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).UpdateUnlocksAsync();
							((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).Update();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00c9;
						}
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								((DelayedNotificationComponent)(((Entity)(YIUIComponent.ClientScene)).DelayedNotificationComp())).EnterOrResumeScope((ENotificationScopeType)(4));
								flag = (byte)(1) != 0;
								break;
							}
							IL_024f:
							num2 = 6;
							continue;
							IL_00c9:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<unlocksTask>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<unlocksTask>5__2 = null;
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
		private struct <OnOpenTween>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementOutcomePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 1, 
						2 => 7, 
						1 => 10, 
						_ => 5, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							eTTask = ((ETTask)(((UIBase)(battleSettlementOutcomePanel)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d2;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b9;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d2;
						case 14:
							eTTask = ((ETTask)(((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).PlayTitleOnlyIntro())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0368;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0368;
						default:
							battleSettlementOutcomePanel._rewardsShown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							battleSettlementOutcomePanel._unlocksShown = (byte)(0) != 0;
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30168), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							((UIStateBinder)(((BattleSettlementOutcomePanelBase)(battleSettlementOutcomePanel)).u_ComAnimation)).ApplyState(((int)(battleSettlementOutcomePanel._data.SettleData.MatchResult - ExprUtility.Xor((-2097817526), (-2097817525)))));
							num2 = ((!((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).HasSettleContent()) ? 14 : 0);
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						case 8:
							((ETTask)(eTTask)).GetResult();
							((ETTask)(((UIAnimationAdapter)(((BattleSettlementOutcomePanelBase)(battleSettlementOutcomePanel)).u_ComBattleSettlementOutcomePanelUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
							goto IL_02c9;
						case 0:
							num2 = (((BattleSettleData)(battleSettlementOutcomePanel._data.SettleData)).IsWin ? 11 : 9);
							continue;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto IL_02c9;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((BattleSettlementOutcomePanelBase)(battleSettlementOutcomePanel)).u_ComBattleSettlementOutcomePanelUIAnimationAdapter)).PlayByCustomAnimEvent((string)("UI_BattleSettlementOutcomePanel_DEFEAT_Show")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01b9;
						case 6:
							{
								((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).PlayRewardsShow();
								((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).PlayUnlocksShow();
								break;
							}
							IL_01b9:
							num2 = 8;
							continue;
							IL_02c9:
							num2 = 6;
							continue;
							IL_00d2:
							num2 = 12;
							continue;
							IL_0368:
							num2 = 4;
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
		private struct <PlayItemShowSounds>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IReadOnlyList<UIBase> items;

			public ETTask showTask;

			public int version;

			public BattleSettlementOutcomePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<(UnityEngine.Animation Player, UnityEngine.AnimationState Show)>> <_>5__2;

			private List<(UnityEngine.Animation Player, UnityEngine.AnimationState Show)> <pending>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<_>5__2 = VGame.Core.Pool.ListPool<(UnityEngine.Animation, UnityEngine.AnimationState)>.Get(out *(List<(UnityEngine.Animation, UnityEngine.AnimationState)>*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <pending>5__3)));
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							IEnumerator<UIBase> enumerator = items.GetEnumerator();
							try
							{
								UIAnimSetting uIAnimSetting = default;
								UIAnimEventItem value = default;
								UIAnimationAdapter uIAnimationAdapter2 = default;
								GameObject ownerGameObject = default;
								object obj2 = default;
								UnityEngine.Animation animation = default;
								UnityEngine.AnimationState animationState = default;
								while (true)
								{
									IL_0187:
									num2 = 8;
									while (true)
									{
										object obj;
										switch (num2)
										{
										case 1:
											if (uIAnimSetting.animationEventMappings.TryGetValue((UIAnimationAdapter.UIAnimEvent)ExprUtility.Multiply((-1691519837), (0)), out value) && value != null)
											{
												num2 = 2;
												continue;
											}
											break;
										case 6:
											obj = uIAnimationAdapter2.animSetting;
											goto IL_0230;
										case 8:
											if (enumerator.MoveNext())
											{
												num2 = 3;
												continue;
											}
											goto end_IL_00a7;
										default:
											ownerGameObject = enumerator.Current.OwnerGameObject;
											if (!(UnityEngine.Object)(ownerGameObject) == (UnityEngine.Object)(null))
											{
												num2 = 7;
												continue;
											}
											break;
										case 4:
											uIAnimSetting = (UIAnimSetting)obj2;
											if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
											{
												num2 = 5;
												continue;
											}
											break;
										case 9:
											<pending>5__3.Add((animation, animationState));
											break;
										case 5:
											if ((UnityEngine.Object)(uIAnimSetting) != (UnityEngine.Object)(null))
											{
												num2 = 1;
												continue;
											}
											break;
										case 2:
											animationState = ((UnityEngine.Animation)(animation))[(string)(value.ClipName)];
											if ((TrackedReference)(animationState) != (TrackedReference)(null))
											{
												num2 = 9;
												continue;
											}
											break;
										case 7:
										{
											animation = ((GameObject)(ownerGameObject)).GetComponent<UnityEngine.Animation>();
											UIAnimationAdapter uIAnimationAdapter = ((GameObject)(ownerGameObject)).GetComponent<UIAnimationAdapter>();
											if ((object)uIAnimationAdapter == null)
											{
												uIAnimationAdapter2 = uIAnimationAdapter;
												num2 = 0;
											}
											else
											{
												uIAnimationAdapter2 = uIAnimationAdapter;
												num2 = 6;
											}
											continue;
										}
										case 0:
											{
												obj = null;
												goto IL_0230;
											}
											IL_0230:
											obj2 = obj;
											num2 = 4;
											continue;
										}
										goto IL_0187;
										continue;
										end_IL_00a7:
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
									if (num < 0)
									{
										enumerator?.Dispose();
									}
									break;
								}
							}
							goto IL_05a7;
						}
						num2 = 1;
						goto IL_0285;
						IL_05a7:
						num2 = 2;
						goto IL_0285;
						IL_0285:
						UnityEngine.AnimationState animationState2 = default;
						int num3 = default;
						UnityEngine.Animation animation2 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 17:
								if (version == battleSettlementOutcomePanel._openVersion)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_0285;
							case 3:
								if (!(((UnityEngine.AnimationState)(animationState2)).speed <= 1913848805))
								{
									num2 = 9;
									continue;
								}
								goto IL_03f4;
							case 14:
								num3 -= 1;
								goto IL_031a;
							case 18:
								if (battleSettlementOutcomePanel.tweenClosing)
								{
									goto end_IL_0285;
								}
								num2 = 0;
								continue;
							case 10:
								(animation2, animationState2) = <pending>5__3[num3];
								if (!(UnityEngine.Object)(animation2) == (UnityEngine.Object)(null))
								{
									num2 = 8;
									continue;
								}
								goto IL_030e;
							case 11:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_0326;
							case 2:
								if (<pending>5__3.Count > 0)
								{
									num2 = 17;
									continue;
								}
								goto end_IL_0285;
							case 13:
								<pending>5__3.RemoveAt(num3);
								goto IL_03f4;
							default:
								num3 = <pending>5__3.Count - (1);
								goto IL_031a;
							case 12:
								((ETTask)(eTTask)).GetResult();
								break;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0326;
							case 5:
								if (((UIBase)(battleSettlementOutcomePanel)).ActiveSelf)
								{
									num2 = 18;
									continue;
								}
								goto end_IL_0285;
							case 7:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								if (<pending>5__3.Count != 0)
								{
									num2 = 16;
									continue;
								}
								goto end_IL_0285;
							case 16:
								if (!((ETTask)(showTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto end_IL_0285;
							case 9:
								if (((UnityEngine.Animation)(animation2)).IsPlaying((string)(((UnityEngine.AnimationState)(animationState2)).name)))
								{
									num2 = 4;
									continue;
								}
								goto IL_03f4;
							case 15:
								num2 = ((num3 < 0) ? 6 : 10);
								continue;
							case 8:
								if (((Behaviour)(animation2)).isActiveAndEnabled)
								{
									num2 = 3;
									continue;
								}
								goto IL_030e;
							case 4:
								{
									<pending>5__3.RemoveAt(num3);
									((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30164), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
									goto IL_03f4;
								}
								IL_0326:
								num2 = 12;
								continue;
								IL_030e:
								num2 = 13;
								continue;
								IL_03f4:
								num2 = 14;
								continue;
								IL_031a:
								num2 = 15;
								continue;
							}
							goto IL_05a7;
							continue;
							end_IL_0285:
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_062e;
								}
								break;
							case 0:
								((IDisposable)<_>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_062e:
							num2 = 0;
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
					<_>5__2 = default;
					<pending>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_>5__2 = default;
				<pending>5__3 = null;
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
		private struct <PlayItemsShow>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IReadOnlyList<UIBase> items;

			public BattleSettlementOutcomePanel <>4__this;

			public RectTransform parent;

			private ETTask <showTask>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 9);
					ETTask eTTask = default;
					int openVersion = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (!((UIBase)(battleSettlementOutcomePanel)).ActiveSelf)
							{
								break;
							}
							num2 = 5;
							continue;
						case 8:
							eTTask = ((ETTask)(<showTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_016d;
						case 11:
							if (battleSettlementOutcomePanel.tweenClosing)
							{
								break;
							}
							num2 = 6;
							continue;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0095;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_0161;
						case 12:
							eTTask = ((ETTask)(((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).PlayItemShowSounds((IReadOnlyList<UIBase>)(items), (ETTask)(<showTask>5__2), (openVersion)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0095;
						case 10:
							if (items.Count == 0)
							{
								break;
							}
							num2 = 11;
							continue;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 2);
							continue;
						case 5:
							openVersion = battleSettlementOutcomePanel._openVersion;
							<showTask>5__2 = YIUIMatchUIElementHelper.PlayElementsAnimAsync((IReadOnlyList<UIBase>)(items), (RectTransform)(parent), (UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))));
							if (!((ETTask)(<showTask>5__2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0161;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_016d:
							num2 = 1;
							continue;
							IL_0161:
							num2 = 8;
							continue;
							IL_0095:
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
					<showTask>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<showTask>5__2 = null;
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
		private struct <PlayTitleOnlyIntro>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementOutcomePanel <>4__this;

			private UIAnimationAdapter <adapter>5__2;

			private int <version>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 2);
					UIAnimationAdapter uIAnimationAdapter4 = default;
					TimerComponent timerComponent3 = default;
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					object obj = default;
					bool flag = default;
					TimerComponent timerComponent = default;
					int num3 = default;
					while (true)
					{
						UIAnimationAdapter uIAnimationAdapter2;
						string text;
						TimerComponent timerComponent2;
						int num4;
						switch (num2)
						{
						case 9:
							uIAnimationAdapter2 = uIAnimationAdapter4;
							text = "UI_BattleSettlementOutcomePanel_Show";
							goto IL_02dd;
						case 1:
							if (!((UIBase)(battleSettlementOutcomePanel)).ActiveSelf)
							{
								break;
							}
							num2 = 4;
							continue;
						case 13:
							timerComponent2 = timerComponent3;
							num4 = 2000;
							goto IL_0309;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__3 == battleSettlementOutcomePanel._openVersion)
							{
								num2 = 10;
								continue;
							}
							break;
						default:
							<adapter>5__2 = ((BattleSettlementOutcomePanelBase)(battleSettlementOutcomePanel)).u_ComBattleSettlementOutcomePanelUIAnimationAdapter;
							if ((UnityEngine.Object)(<adapter>5__2) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 12;
							continue;
						case 11:
							uIAnimationAdapter2 = uIAnimationAdapter4;
							text = "UI_BattleSettlementOutcomePanel_DEFEAT_Show";
							goto IL_02dd;
						case 6:
							timerComponent2 = timerComponent3;
							num4 = 1750;
							goto IL_0309;
						case 5:
						{
							((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(obj), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							TimerComponent timerComponent4 = ET.Singleton<TimerComponent>.Instance;
							if (!flag)
							{
								timerComponent3 = timerComponent4;
								num2 = 6;
							}
							else
							{
								timerComponent3 = timerComponent4;
								num2 = 13;
							}
							continue;
						}
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0249;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
						{
							<version>5__3 = battleSettlementOutcomePanel._openVersion;
							flag = ((BattleSettleData)(battleSettlementOutcomePanel._data.SettleData)).IsWin;
							UIAnimationAdapter uIAnimationAdapter3 = <adapter>5__2;
							if (!flag)
							{
								uIAnimationAdapter4 = uIAnimationAdapter3;
								num2 = 11;
							}
							else
							{
								uIAnimationAdapter4 = uIAnimationAdapter3;
								num2 = 9;
							}
							continue;
						}
						case 10:
							if (!battleSettlementOutcomePanel.tweenClosing)
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(timerComponent)).WaitAsync((num3), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0249;
						case 4:
							{
								((UIAnimationAdapter)(<adapter>5__2)).StopAll();
								((BattleSettlementOutcomePanel)(battleSettlementOutcomePanel)).ShowClickTip();
								((ETTask)(((UIAnimationAdapter)(<adapter>5__2)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
								break;
							}
							IL_02dd:
							obj = text;
							uIAnimationAdapter = uIAnimationAdapter2;
							num2 = 5;
							continue;
							IL_0249:
							num2 = 0;
							continue;
							IL_0309:
							num3 = num4;
							timerComponent = timerComponent2;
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
					<adapter>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<adapter>5__2 = null;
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
		private struct <UpdateRewardsAsync>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementOutcomePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							battleSettlementOutcomePanel._data.RewardList = new List<BattleSettlementReward>();
							goto IL_016b;
						case 1:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<BattleSettlementReward>)(battleSettlementOutcomePanel._data.RewardList), (PooledUIElementCollection<BattleSettlementOutcomeRewardItem>)(battleSettlementOutcomePanel._rewardItems), (Action<BattleSettlementReward, BattleSettlementOutcomeRewardItem, int>)(new Action<BattleSettlementReward, BattleSettlementOutcomeRewardItem, int>(battleSettlementOutcomePanel.SetData)), (RectTransform)(((BattleSettlementOutcomePanelBase)(battleSettlementOutcomePanel)).u_ComContainer_RewardsYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0131;
						default:
							if (battleSettlementOutcomePanel._data.RewardList == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_016b;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0131;
						case 2:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_016b:
							num2 = 1;
							continue;
							IL_0131:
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
		private struct <UpdateUnlocksAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementOutcomePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettlementOutcomePanel battleSettlementOutcomePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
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
							battleSettlementOutcomePanel._data.UnlockList = new List<BattleSettlementUnlock>();
							goto IL_00d5;
						default:
							if (battleSettlementOutcomePanel._data.UnlockList == null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d5;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 5:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<BattleSettlementUnlock>)(battleSettlementOutcomePanel._data.UnlockList), (PooledUIElementCollection<BattleSettlementOutcomeUnlockItem>)(battleSettlementOutcomePanel._unlockItems), (Action<BattleSettlementUnlock, BattleSettlementOutcomeUnlockItem, int>)(new Action<BattleSettlementUnlock, BattleSettlementOutcomeUnlockItem, int>(battleSettlementOutcomePanel.SetUnlockData)), (RectTransform)(((BattleSettlementOutcomePanelBase)(battleSettlementOutcomePanel)).u_ComContainer_UnlocksYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0103;
						case 4:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_00d5:
							num2 = 5;
							continue;
							IL_0103:
							num2 = 4;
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

		private BattleSettlementData _data;

		private int _openVersion;

		private bool _scoreTransitionPending;

		private const float ClickResponseDelay = 0.5f;

		private float _clickReadyTime;

		private const int Play_ui_battlepost_winlose_transition = 30168;

		private const int Play_ui_battle_common_click = 30052;

		private const int Play_ui_battlepost_score_enter = 30166;

		private const int Play_ui_battlepost_getpt = 30164;

		private const string ShowClipName = "UI_BattleSettlementOutcomePanel_Show";

		private const string DefeatShowClipName = "UI_BattleSettlementOutcomePanel_DEFEAT_Show";

		private const int NoContentShowHoldMs = 2000;

		private const int NoContentDefeatHoldMs = 1750;

		private const string RewardsFrameEventName = "Container_Rewards";

		private const string UnlocksFrameEventName = "Container_Unlocks";

		private PooledUIElementCollection<BattleSettlementOutcomeRewardItem> _rewardItems;

		private PooledUIElementCollection<BattleSettlementOutcomeUnlockItem> _unlockItems;

		private CanvasGroup _clickTipCanvasGroup;

		private UIAnimationAssistant _clickTipAnimAssistant;

		private const string ClickTipPath = "UI_BattleSettlementScore/Square/Img_Text_Tip";

		private bool _rewardsShown;

		private bool _unlocksShown;

		protected override void Initialize()
		{
			_rewardItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<BattleSettlementOutcomeRewardItem>((UIBase)(this));
			_unlockItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<BattleSettlementOutcomeUnlockItem>((UIBase)(this));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		protected override void OnClose()
		{
			_openVersion = ExprUtility.Add((_openVersion), (ExprUtility.Xor((-2097817526), (-2097817525))));
			_scoreTransitionPending = (byte)(0) != 0;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__26))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool HasSettleContent()
		{
			int num = 6;
			List<BattleSettlementReward> list2 = default;
			List<BattleSettlementUnlock> list = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				int num5;
				switch (num)
				{
				case 3:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ee;
				case 7:
					num4 = list2.Count;
					goto IL_00ee;
				case 0:
					num5 = 0;
					goto IL_0112;
				case 4:
				{
					List<BattleSettlementUnlock> unlockList = _data.UnlockList;
					if (unlockList == null)
					{
						list = unlockList;
						num = 0;
					}
					else
					{
						list = unlockList;
						num = 8;
					}
					break;
				}
				default:
				{
					List<BattleSettlementReward> rewardList = _data.RewardList;
					if (rewardList == null)
					{
						list2 = rewardList;
						num = 3;
					}
					else
					{
						list2 = rewardList;
						num = 7;
					}
					break;
				}
				case 8:
					num5 = list.Count;
					goto IL_0112;
				case 5:
					num = ((num3 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 4);
					break;
				case 2:
					return num2 > 0;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00ee:
					num3 = num4;
					num = 5;
					break;
					IL_0112:
					num2 = num5;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayTitleOnlyIntro>d__28))]
		private unsafe ETTask PlayTitleOnlyIntro()
		{
			<PlayTitleOnlyIntro>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowClickTip()
		{
			Transform transform = default;
						goto __obf_state_1001_default;
			__obf_state_1001_4:
				transform = ((Transform)(OwnerRectTransform)).Find((string)("UI_BattleSettlementScore/Square/Img_Text_Tip"));
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1001_3;
			__obf_state_1001_6:
				if ((UnityEngine.Object)(_clickTipAnimAssistant) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1001_5;
				}
				return;
			__obf_state_1001_5:
				_clickTipAnimAssistant.dissolveValue = 1913848805;
				return;
			__obf_state_1001_default:
				if ((UnityEngine.Object)(_clickTipCanvasGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1001_4;
				}
				goto IL_00a9;
			__obf_state_1001_0:
				if ((UnityEngine.Object)(_clickTipCanvasGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1001_1;
				}
				goto IL_0036;
			__obf_state_1001_3:
				_clickTipCanvasGroup = ((UnityEngine.Component)(transform)).GetComponent<CanvasGroup>();
				_clickTipAnimAssistant = ((UnityEngine.Component)(transform)).GetComponent<UIAnimationAssistant>();
				goto IL_00a9;
			__obf_state_1001_1:
				{
					((CanvasGroup)(_clickTipCanvasGroup)).alpha = (1908845755);
					goto IL_0036;
				}
			IL_0036:
				goto __obf_state_1001_6;
			IL_00a9:
				goto __obf_state_1001_0;


		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__30))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__31))]
		public unsafe ETTask<bool> OnOpen(BattleSettlementData data)
		{
			<OnOpen>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__32))]
		protected unsafe override ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = (((BattleSettleData)(_data.SettleData)).IsWin ? 1 : 0) == 0;
					((UIStateBinder)(((BattleSettlementOutcomePanelBase)(this)).u_ComAnimation)).ApplyState((ExprUtility.Subtract(((int)_data.SettleData.MatchResult), (1))));
					((BattleSettlementOutcomePanel)(this)).UpdateExtraTip();
					if (flag)
					{
						break;
					}
					return;
				}
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-1452559363), (1452589485))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
				num = 1;
			}
		}

		private void UpdateExtraTip()
		{
			int num = 4;
			int changePressure = default;
			object obj = default;
			DungeonComponent dungeonComponent = default;
			EDungeonType eDungeonType = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 7:
					if (_data.SettleData.MatchResult != (EBattleResultType)3)
					{
						num = 0;
						break;
					}
					goto IL_01b9;
				case 8:
					text = "+" + changePressure;
					goto IL_0348;
				case 3:
					num = ((changePressure <= ExprUtility.Multiply((-1691519837), (0))) ? 9 : 8);
					break;
				case 1:
				{
					string text2 = (string)obj;
					string text3 = ZString.Format((string)(Lang.GetText((1600008), (((byte)(0))) != 0)), (string)(text2));
					UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(text3, (ELeftTopTips)2, (ELeftTopTipsIcon)(4), null, (ELeftTopTipsStatus)2, 3000, 0, 0, 0, 1000, (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)));
					Log.LogInfo((string)(ZString.Format((string)("[BattleSettlementOutcome] UpdateExtraTip pressure={0} content={1}"), (changePressure), (string)(text3))));
					return;
				}
				case 0:
					if (_data.SettleData.MatchResult == (EBattleResultType)(1))
					{
						goto IL_01b9;
					}
					return;
				case 6:
					Log.LogInfo((string)("[BattleSettlementOutcome] UpdateExtraTip 命中额外提示分支"));
					UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(Lang.GetText((1600007), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)(4), null, (ELeftTopTipsStatus)2, 3000, 0, ExprUtility.Multiply((-1691519837), (0)), 0, 1000, (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
					changePressure = _data.SettleData.ChangePressure;
					if (changePressure != 0)
					{
						num = 3;
						break;
					}
					return;
				default:
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					eDungeonType = ((DungeonComponent)(dungeonComponent)).GetDungeonType();
					if (eDungeonType != (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_01ad;
				case 9:
					text = changePressure.ToString();
					goto IL_0348;
				case 2:
					if (eDungeonType != (EDungeonType)7)
					{
						return;
					}
					goto IL_01ad;
				case 5:
					{
						bool flag = ((DungeonComponent)(dungeonComponent)).IsAllMatchConditionAchieved();
						Log.LogInfo((string)(ZString.Format((string)("[BattleSettlementOutcome] UpdateExtraTip 条件全部达成={0} MatchResult={1} ChangePressure={2}"), ((flag ? ((byte)1) : ((byte)0))) != 0, (EBattleResultType)((int)_data.SettleData.MatchResult), (_data.SettleData.ChangePressure))));
						if (flag)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_01b9:
					num = 6;
					break;
					IL_01ad:
					num = 5;
					break;
					IL_0348:
					obj = text;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<UpdateRewardsAsync>d__35))]
		private unsafe ETTask UpdateRewardsAsync()
		{
			<UpdateRewardsAsync>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetData(BattleSettlementReward data, BattleSettlementOutcomeRewardItem battleSettlementOutcomeRewardItem, int idx)
		{
			((BattleSettlementOutcomeRewardItem)(battleSettlementOutcomeRewardItem)).Update((EBattleSettlementRewardType)((int)data.RewardType), (string)(Lang.GetText((data.RewardNameTextId), (((byte)(0))) != 0)), (data.rewardNum), (string)(data.suffix), (data.proportion), (data.decimalPlaces));
			((BattleSettlementOutcomeRewardItem)(battleSettlementOutcomeRewardItem)).SetUpDownState((BattleSettlementRewardUpdownState)((int)data.UpdownState));
		}

		[AsyncStateMachine(typeof(<UpdateUnlocksAsync>d__37))]
		private unsafe ETTask UpdateUnlocksAsync()
		{
			<UpdateUnlocksAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetUnlockData(BattleSettlementUnlock data, BattleSettlementOutcomeUnlockItem battleSettlementOutcomeUnlockItem, int idx)
		{
			((BattleSettlementOutcomeUnlockItem)(battleSettlementOutcomeUnlockItem)).Update((string)(data.unlockName));
		}

		private void OnUIAnimFrame(Evt_UIAnimFrame evt)
		{
			int num = 2;
			string eventName = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((BattleSettlementOutcomePanel)(this)).PlayRewardsShow();
					return;
				case 0:
					if (!(eventName == "Container_Unlocks"))
					{
						return;
					}
					num = 1;
					break;
				default:
					eventName = evt.EventName;
					num = ((eventName == "Container_Rewards") ? 3 : 0);
					break;
				case 1:
					((BattleSettlementOutcomePanel)(this)).PlayUnlocksShow();
					return;
				}
			}
		}

		private void PlayRewardsShow()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_rewardsShown)
					{
						return;
					}
					break;
				case 1:
					_rewardsShown = (byte)(1) != 0;
					((ETTask)(((BattleSettlementOutcomePanel)(this)).PlayItemsShow((IReadOnlyList<UIBase>)(_rewardItems), (RectTransform)(((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_RewardsYIUIMatchUIElementSlot.rectTransform)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void PlayUnlocksShow()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_unlocksShown)
					{
						return;
					}
					break;
				case 0:
					_unlocksShown = (byte)(1) != 0;
					((ETTask)(((BattleSettlementOutcomePanel)(this)).PlayItemsShow((IReadOnlyList<UIBase>)(_unlockItems), (RectTransform)(((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_UnlocksYIUIMatchUIElementSlot.rectTransform)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayItemsShow>d__42))]
		private unsafe ETTask PlayItemsShow(IReadOnlyList<UIBase> items, RectTransform parent)
		{
			<PlayItemsShow>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.items = items;
			obj.parent = parent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayItemShowSounds>d__43))]
		private unsafe ETTask PlayItemShowSounds(IReadOnlyList<UIBase> items, ETTask showTask, int version)
		{
			<PlayItemShowSounds>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.items = items;
			obj.showTask = showTask;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
