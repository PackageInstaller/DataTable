namespace VGame.YIUI.PVPTreasureChest
{
	[PanelEvent]
	public sealed class PVPTreasureChestPanel : PVPTreasureChestPanelBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<BoxTierData> <>9__101_0;

			internal int <BuildBoxTiers>b__101_0(BoxTierData a, BoxTierData b)
			{
				return a.NeedWinCount.CompareTo(b.NeedWinCount);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterMainEntranceAsync>d__112 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0041;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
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
		private struct <LeaveNoRewardAsync>d__93 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 10 : 1);
					PVPArenaComponent pVPArenaComponent = default;
					object obj2 = default;
					ETTask eTTask = default;
					Scene scene = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 7:
							pVPArenaComponent = (PVPArenaComponent)obj2;
							if (pVPArenaComponent != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0070;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_0070;
						case 6:
							obj = null;
							goto IL_0281;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							obj = ((Entity)(scene)).PVPArenaComp();
							goto IL_0281;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 8 : 2);
							continue;
						case 8:
						{
							Log.LogInfo((string)("[PVP][Chest] 无门票模式，直接返回天平赛主界面"));
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 6;
							}
							else
							{
								scene = clientScene;
								num2 = 3;
							}
							continue;
						}
						case 12:
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0108;
						case 11:
							eTTask = ((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).PVPArenaSettleReq())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00b2;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0108;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b2:
							num2 = 0;
							continue;
							IL_0108:
							num2 = 9;
							continue;
							IL_0281:
							obj2 = obj;
							num2 = 7;
							continue;
							IL_0070:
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
		private struct <LeaveNoRewardByGiveUpAsync>d__94 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			public PVPArenaComponent arena;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 3);
							continue;
						case 3:
							if (pVPTreasureChestPanel._leavingNoReward)
							{
								break;
							}
							num2 = 8;
							continue;
						case 8:
							pVPTreasureChestPanel._leavingNoReward = (byte)(1) != 0;
							eTTask = ((ETTask)(((PVPArenaComponent)(arena)).OnGiveUp())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01a9;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_015f;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a9;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015f;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015f:
							num2 = 2;
							continue;
							IL_01a9:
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
		private struct <OnBackAsync>d__105 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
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
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_00d7;
						default:
							num2 = ((num == (1)) ? 5 : 9);
							continue;
						case 9:
							if (((YIUI_PVPTreasureChestComponent)(pVPTreasureChestPanel._comp)).IsMatchingUi())
							{
								num2 = 8;
								continue;
							}
							goto IL_00d7;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0196;
						case 8:
							eTTask = ((ETTask)(((YIUI_PVPTreasureChestComponent)(pVPTreasureChestPanel._comp)).TryCancelMatch())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_015c;
						case 1:
							eTTask = ((ETTask)(((PVPTreasureChestPanel)(pVPTreasureChestPanel)).EnterMainEntranceAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0196;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015c;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d7:
							num2 = 1;
							continue;
							IL_015c:
							num2 = 3;
							continue;
							IL_0196:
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
		private struct <OnConfirmAsync>d__111 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0156;
					}
					int num2 = 6;
					PVPArenaComponent pVPArenaComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).TryLeaveNoRewardIfFinished();
							goto end_IL_0037;
						case 2:
							pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							if (pVPArenaComponent != null)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						default:
							if (pVPTreasureChestPanel._comp.Busy)
							{
								goto end_IL_0037;
							}
							num2 = 2;
							continue;
						case 7:
							if (((PVPTreasureChestPanel)(pVPTreasureChestPanel)).CanClaimReward())
							{
								num2 = 3;
								continue;
							}
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 3:
									if (!((YIUI_PVPTreasureChestComponent)(pVPTreasureChestPanel._comp)).IsStartCountdownUi())
									{
										num2 = 1;
										continue;
									}
									goto IL_02aa;
								case 1:
									((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
									goto IL_02aa;
								default:
									if (!((YIUI_PVPTreasureChestComponent)(pVPTreasureChestPanel._comp)).IsMatchingUi())
									{
										num2 = 3;
										continue;
									}
									goto IL_02aa;
								case 0:
									{
										ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
										Scene clientScene = YIUIComponent.ClientScene;
										PVPShowPeakTeamEditorPanelEvent pVPShowPeakTeamEditorPanelEvent = new PVPShowPeakTeamEditorPanelEvent
										{
											Mode = 2
										};
										TraceRt.ViewEnter((527251076));
										((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (pVPShowPeakTeamEditorPanelEvent));
										TraceRt.ViewExit();
										break;
									}
									IL_02aa:
									num2 = 0;
									continue;
								}
								break;
							}
							goto end_IL_0037;
						case 3:
							if (!pVPTreasureChestPanel._claimOpening)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 4:
							pVPTreasureChestPanel._claimOpening = (byte)(1) != 0;
							break;
						case 0:
							if (((PVPTreasureChestPanel)(pVPTreasureChestPanel)).IsNoRewardMode())
							{
								num2 = 5;
								continue;
							}
							goto IL_0060;
						case 5:
							{
								if (((PVPTreasureChestPanel)(pVPTreasureChestPanel)).IsAllBattlesFinished())
								{
									num2 = 1;
									continue;
								}
								goto IL_0060;
							}
							IL_0060:
							num2 = 7;
							continue;
						}
						goto IL_0156;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0156:
					try
					{
						num2 = ((num == 0) ? 0 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0213;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((PVPTreasureChestPanel)(pVPTreasureChestPanel)).PlayClaimAndRewardAsync((PVPArenaComponent)(pVPArenaComponent)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0213;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0213:
								num2 = 3;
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
									goto IL_025f;
								}
								break;
							case 0:
								pVPTreasureChestPanel._claimOpening = (byte)(0) != 0;
								break;
							}
							break;
							IL_025f:
							num2 = 0;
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
		private struct <OnCoreBoxAction>d__106 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(PVPTreasureChestPanel.OpenPvpShopAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0054;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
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
		private struct <OnOpen>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							pVPTreasureChestPanel._opened = (byte)(1) != 0;
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).RefreshTicketState();
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).OnBattleInfoListChange((List<ZoneArenaBattleInfo>)(((BindableProperty<List<ZoneArenaBattleInfo>>)(pVPTreasureChestPanel._comp.BattleInfoList)).Value));
							((ETTask)(((PVPTreasureChestPanel)(pVPTreasureChestPanel)).PlayListShowAfterLayout())).Coroutine();
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).TryLeaveNoRewardIfFinished();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d9;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d9;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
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
		private struct <OnOpenTween>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PVPTreasureChestPanel)(pVPTreasureChestPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f2;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((PVPTreasureChestPanel)(pVPTreasureChestPanel)).ResumeLoop((0));
								break;
							}
							IL_00f2:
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
		private struct <OpenHubAsync>d__107 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 3);
					PVPTreasureChestPanel pVPTreasureChestPanel = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).RefreshMatchUi();
							break;
						case 5:
							break;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							PVPTreasureChestPanel pVPTreasureChestPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PVPTreasureChestPanel>();
							if (pVPTreasureChestPanel2 == null)
							{
								pVPTreasureChestPanel = pVPTreasureChestPanel2;
								num2 = 5;
							}
							else
							{
								pVPTreasureChestPanel = pVPTreasureChestPanel2;
								num2 = 0;
							}
							continue;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							{
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PVPTreasureChestPanel>((EWindowOpenOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_00fc;
							}
							IL_00fc:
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
		private struct <OpenPvpShopAsync>d__108 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private PVPArenaComponent <arena>5__2;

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
						0 => 16, 
						1 => 14, 
						2 => 1, 
						_ => 12, 
					};
					ETTask<bool> eTTask2 = default;
					ReflectionCardShopComponent reflectionCardShopComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num2 = ((!PVPTreasureChestPanel.HasPvpBoard((PVPArenaComponent)(<arena>5__2))) ? 2 : 0);
							continue;
						case 3:
							eTTask2 = ((ETTask<bool>)(((ReflectionCardShopComponent)(reflectionCardShopComponent)).RequestReflectionCardShopInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0324;
						case 15:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							<arena>5__2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							if (<arena>5__2 == null)
							{
								break;
							}
							num2 = 10;
							continue;
						case 5:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_0318;
						case 2:
							Log.Warning((string)("[PVPTreasureChest] OpenPvpShop skip: no board data"));
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01cf;
						case 6:
							eTTask2 = ((ETTask<bool>)(((PVPArenaComponent)(<arena>5__2)).PVPArenaMainInfoReq((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01c3;
						case 10:
							if (!PVPTreasureChestPanel.HasPvpBoard((PVPArenaComponent)(<arena>5__2)))
							{
								num2 = 6;
								continue;
							}
							goto IL_0318;
						case 8:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<BoardEditorPanelPanel, TeamSaveData, int, VGame.Battle.Model.TeamExtraBuildData, eBoardEditorOpenMode, string>((TeamSaveData)(((PVPArenaComponent)(<arena>5__2)).TeamSaveData), (0), (VGame.Battle.Model.TeamExtraBuildData)(((PVPArenaComponent)(<arena>5__2)).TeamExtraBuildData), (eBoardEditorOpenMode)(2), (string)("PVPTreasureChestPanel"), (EWindowOpenOption)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_01cf;
						case 0:
							reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
							if (reflectionCardShopComponent != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_017d;
						case 16:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c3;
						case 14:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0324;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_017d;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0324:
							num2 = 9;
							continue;
							IL_017d:
							num2 = 8;
							continue;
							IL_01c3:
							num2 = 5;
							continue;
							IL_01cf:
							num2 = 7;
							continue;
							IL_0318:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayClaimAndRewardAsync>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			public PVPArenaComponent arena;

			private ETTask <openTask>5__2;

			private ETTask<bool> <tipsTask>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 12, 
						3 => 8, 
						0 => 19, 
						5 => 20, 
						1 => 0, 
						4 => 9, 
						_ => 15, 
					};
					ETTask eTTask = default;
					ETTask<PVPFinalSettlementEvent> eTTask3 = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask)(PVPSettlePresentation.LeaveToEntranceAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_03dd;
						case 10:
							((ETTask)(eTTask)).GetResult();
							eTTask3 = ((ETTask<PVPFinalSettlementEvent>)(PVPSettlePresentation.WaitSettledAsync())).GetAwaiter();
							if (!((ETTask<PVPFinalSettlementEvent>)(eTTask3)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01aa;
						case 14:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 17;
								continue;
							}
							goto IL_00a0;
						case 18:
							((ETTask)(eTTask)).GetResult();
							goto IL_00a0;
						case 1:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask3 = (ETTask<PVPFinalSettlementEvent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01aa;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03dd;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 8:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0327;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							eTTask = ((ETTask)(PVPSettlePresentation.WaitRewardTipsClosedAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0137;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f7;
						case 5:
						{
							PVPFinalSettlementEvent pVPFinalSettlementEvent = ((ETTask<PVPFinalSettlementEvent>)(eTTask3)).GetResult();
							<tipsTask>5__3 = PVPSettlePresentation.OpenRewardTipsAsync((pVPFinalSettlementEvent));
							eTTask = ((ETTask)(<openTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0327;
						}
						default:
						{
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).PlayRingOpenFromCurrentSpin();
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).ApplyChestGrade((((byte)(1))) != 0);
							pVPTreasureChestPanel._claimReadyVersion = ExprUtility.Add((pVPTreasureChestPanel._claimReadyVersion), (1));
							((PVPTreasureChestPanel)(pVPTreasureChestPanel)).StopClaimReadyClips();
							PVPSettlePresentation.ClearSettled();
							((ETTask)(((PVPArenaComponent)(arena)).SwitchPhase((EPVPArenaPhase)(10)))).Coroutine();
							<openTask>5__2 = ((UIBase)(pVPTreasureChestPanel)).PlayByCustomAnimEvent((string)("Open"));
							int num3 = 2233;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((num3), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_02f7;
						}
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask2 = ((ETTask<bool>)(<tipsTask>5__3)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0143;
						case 11:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03dd:
							num2 = 11;
							continue;
							IL_02f7:
							num2 = 10;
							continue;
							IL_01aa:
							num2 = 5;
							continue;
							IL_0327:
							num2 = 7;
							continue;
							IL_0143:
							num2 = 2;
							continue;
							IL_0137:
							num2 = 18;
							continue;
							IL_00a0:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<openTask>5__2 = null;
					<tipsTask>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<openTask>5__2 = null;
				<tipsTask>5__3 = null;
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
		private struct <PlayClaimReadyAsync>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask eTTask = default;
					UnityEngine.Animation animation = default;
					UnityEngine.AnimationState animationState = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							animation = ((GameObject)(pVPTreasureChestPanel.OwnerGameObject)).GetComponent<UnityEngine.Animation>();
							if (!(UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
							{
								obj2 = null;
								goto IL_0259;
							}
							num2 = 4;
							continue;
						case 6:
							animationState = (UnityEngine.AnimationState)obj;
							if ((TrackedReference)(animationState) != (TrackedReference)(null))
							{
								num2 = 9;
								continue;
							}
							goto IL_0227;
						case 7:
							if ((UnityEngine.Object)(pVPTreasureChestPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						default:
							eTTask = ((ETTask)(((UIBase)(pVPTreasureChestPanel)).PlayByCustomAnimEvent((string)("ClaimReady")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_021b;
						case 4:
							obj2 = ((UnityEngine.Animation)(animation))[(string)("PVPTreasureChestPanel_ClaimReadyLoop")];
							goto IL_0259;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021b;
						case 8:
							((ETTask)(eTTask)).GetResult();
							if (version != pVPTreasureChestPanel._claimReadyVersion)
							{
								break;
							}
							num2 = 7;
							continue;
						case 9:
							((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(2);
							goto IL_0227;
						case 1:
							if (!((PVPTreasureChestPanel)(pVPTreasureChestPanel)).CanClaimReward())
							{
								break;
							}
							num2 = 11;
							continue;
						case 0:
							if (((GameObject)(pVPTreasureChestPanel.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							{
								((ETTask)(((UIBase)(pVPTreasureChestPanel)).PlayByCustomAnimEvent((string)("ClaimReadyLoop")))).Coroutine();
								break;
							}
							IL_0259:
							obj = obj2;
							num2 = 6;
							continue;
							IL_0227:
							num2 = 3;
							continue;
							IL_021b:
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
		private struct <PlayListShowAfterLayout>d__74 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							((YIUILoopScroll<PVPTreasureChestBattleData, Item_BoxProgress>)(pVPTreasureChestPanel._loop)).SetDataRefresh((IList<PVPTreasureChestBattleData>)(pVPTreasureChestPanel._battleDatas));
							eTTask = ((ETTask)(((YIUILoopScroll<PVPTreasureChestBattleData, Item_BoxProgress>)(pVPTreasureChestPanel._loop)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_012a;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if (!((GameObject)(pVPTreasureChestPanel.OwnerGameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 9;
							continue;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 2);
							continue;
						case 9:
							if (pVPTreasureChestPanel._loop != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(pVPTreasureChestPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012a;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0258;
						case 10:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0258;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0258:
							num2 = 1;
							continue;
							IL_012a:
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
		private struct <ShowRewardPopupAsync>d__99 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPTreasureChestPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPTreasureChestPanel pVPTreasureChestPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 6);
					ETTask<IList<ZoneArenaRoundRewardInfo>> eTTask2 = default;
					PVPArenaComponent pVPArenaComponent = default;
					ETTask<RewardPopupIView> eTTask = default;
					IList<ZoneArenaRoundRewardInfo> list = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask2 = ((ETTask<IList<ZoneArenaRoundRewardInfo>>)(((PVPArenaComponent)(pVPArenaComponent)).PVPArenaRoundRewardReq())).GetAwaiter();
							if (!((ETTask<IList<ZoneArenaRoundRewardInfo>>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00bd;
						case 2:
							pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							if (pVPArenaComponent == null)
							{
								break;
							}
							num2 = 9;
							continue;
						case 0:
							eTTask = (ETTask<RewardPopupIView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if (list.Count <= 0)
							{
								goto IL_00a8;
							}
							num2 = 3;
							continue;
						case 4:
							list = ((ETTask<IList<ZoneArenaRoundRewardInfo>>)(eTTask2)).GetResult();
							if (list != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a8;
						case 3:
							eTTask = ((ETTask<RewardPopupIView>)(((BasePanel)(pVPTreasureChestPanel)).OpenViewAsync<RewardPopupIView, List<BoxTierData>>((List<BoxTierData>)(PVPTreasureChestPanel.BuildBoxTiers((IList<ZoneArenaRoundRewardInfo>)(list), (((PVPTreasureChestPanel)(pVPTreasureChestPanel)).GetCurrentWinCount())))))).GetAwaiter();
							if (!((ETTask<RewardPopupIView>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00f0;
						case 5:
							Log.LogWarning((string)("[PVP] 宝箱奖励预览为空，跳过弹窗"));
							break;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 0 : 2);
							continue;
						case 6:
							eTTask2 = (ETTask<IList<ZoneArenaRoundRewardInfo>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						case 8:
							{
								((ETTask<RewardPopupIView>)(eTTask)).GetResult();
								break;
							}
							IL_00f0:
							num2 = 8;
							continue;
							IL_00bd:
							num2 = 4;
							continue;
							IL_00a8:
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

		private const int HelpRuleTitleTextId = 302054;

		private const int HelpRuleContentTextId = 302085;

		private const int TextIdMatchStart = 302070;

		private const int TextIdMatching = 302071;

		private const int TextIdMatchSuccess = 302074;

		private const int TextIdClaimBox = 302104;

		private const int TextIdGiveUp = 302105;

		private const int TextIdGiveUpConfirm = 302106;

		private const int SoundPreview = 30059;

		private const int SoundClick = 30052;

		private const int SoundGiveUp = 30062;

		private YIUI_PVPTreasureChestComponent _comp;

		private YIUILoopScroll<PVPTreasureChestBattleData, Item_BoxProgress> _loop;

		private readonly List<PVPTreasureChestBattleData> _battleDatas = new List<PVPTreasureChestBattleData>();

		private const string AnimClaimReady = "ClaimReady";

		private const string AnimClaimReadyLoop = "ClaimReadyLoop";

		private const string AnimOpen = "Open";

		private const string ClipClaimReady = "PVPTreasureChestPanel_ClaimReady";

		private const string ClipClaimReadyLoop = "PVPTreasureChestPanel_ClaimReadyLoop";

		private const string ClipLoop = "PVPTreasureChestPanel_Loop";

		private const string RingLoopClip = "PVPTreasureChestPanel_RingModel_Loop";

		private const string RingOpenClip = "PVPTreasureChestPanel_RingModel_Open";

		private GameObject _btnGiveUp;

		private System.Action _onUpdate;

		private bool _claimReadyAnimPlayed;

		private bool _claimOpening;

		private bool _leavingNoReward;

		private bool _opened;

		private int _claimReadyVersion;

		private PVPTreasureChestGradeVisuals _gradeVisuals;

		private readonly RawImage[] _ringImages = new RawImage[6];

		private MeshRenderer[] _ringMeshes;

		private bool[] _ringIsWave;

		private Material _waveLight;

		private Material _rearDetail;

		private Material _frontDetail;

		private RenderTexture _waveRT;

		private RenderTexture _rearRT;

		private RenderTexture _frontRT;

		private RenderTexture _rearEdgeRT;

		private RenderTexture _frontEdgeRT;

		private CommandBuffer _ringCommands;

		private int _lastRingFrame = -1;

		private AnimationClip _ringLoopClip;

		private AnimationClip _ringOpenClip;

		private float _ringLoopTime;

		private float _ringOpenTime;

		private float _loopTime;

		private float _loopResumeAt = 943836882;

		private bool _hasLoopTime;

		private bool _ringSamplingOpen;

		protected override void Initialize()
		{
			int num = 6;
			PVPTreasureChestPanel pVPTreasureChestPanel2 = default;
			PVPTreasureChestGradeVisuals pVPTreasureChestGradeVisuals = default;
			Transform transform = default;
			PVPTreasureChestPanel pVPTreasureChestPanel = default;
			object btnGiveUp = default;
			while (true)
			{
				PVPTreasureChestPanel pVPTreasureChestPanel3;
				object obj;
				switch (num)
				{
				case 2:
					pVPTreasureChestPanel3 = pVPTreasureChestPanel2;
					obj = null;
					goto IL_0204;
				case 4:
					((PVPTreasureChestGradeVisuals)(pVPTreasureChestGradeVisuals)).CacheTargets();
					goto case 3;
				case 0:
					pVPTreasureChestPanel3 = pVPTreasureChestPanel2;
					obj = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0204;
				case 1:
					((PVPTreasureChestPanel)(this)).BindNewRing();
					Application.quitting -= (System.Action)(new System.Action(OnApplicationQuitting));
					Application.quitting += (System.Action)(new System.Action(OnApplicationQuitting));
					transform = ((Transform)(OwnerRectTransform)).Find((string)("UI_SettlementProcess/Pnl_Top/Btn_GiveUp"));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						pVPTreasureChestPanel2 = this;
						num = 2;
					}
					else
					{
						pVPTreasureChestPanel2 = this;
						num = 0;
					}
					continue;
				case 3:
					num = 1;
					continue;
				case 5:
					{
						pVPTreasureChestPanel._btnGiveUp = (GameObject)btnGiveUp;
						((TMP_Text)(((PVPTreasureChestPanelBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).SetText((string)(Lang.GetText((302105), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((BindableProperty<List<ZoneArenaBattleInfo>>)(_comp.BattleInfoList)).RegisterWithInitValue((Action<List<ZoneArenaBattleInfo>>)(new Action<List<ZoneArenaBattleInfo>>(OnBattleInfoListChange)));
						return;
					}
					IL_0204:
					btnGiveUp = obj;
					pVPTreasureChestPanel = pVPTreasureChestPanel3;
					num = 5;
					continue;
				}
				YIUIComponent instance = YIUIComponent.Instance;
				TraceRt.ViewEnter((320301762));
				YIUI_PVPTreasureChestComponent comp = ((Entity)(instance)).GetOrAddComponent<YIUI_PVPTreasureChestComponent>();
				TraceRt.ViewExit();
				_comp = comp;
				_loop = new YIUILoopScroll<PVPTreasureChestBattleData, Item_BoxProgress>(((PVPTreasureChestPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, ItemRenderer);
				((Btn_Battle_Back)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Battle_Back)).SetBtnState((Btn_Battle_BackBase.Etype)(0));
				((Btn_Battle_Back)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Battle_Back)).SetClickBack((System.Action)(new System.Action(OnBackAction)));
				((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Core)).SetOnClickAsync((Func<ETTask>)(new Func<ETTask>(OnCoreBoxAction)));
				((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).SetOnClick((System.Action)(new System.Action(OnConfirm)));
				_onUpdate = OnPanelUpdate;
				_gradeVisuals = ((GameObject)(OwnerGameObject)).GetComponent<PVPTreasureChestGradeVisuals>();
				PVPTreasureChestGradeVisuals gradeVisuals = _gradeVisuals;
				if ((object)gradeVisuals == null)
				{
					pVPTreasureChestGradeVisuals = gradeVisuals;
					num = 3;
				}
				else
				{
					pVPTreasureChestGradeVisuals = gradeVisuals;
					num = 4;
				}
			}
		}

		protected override void OnEnable()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_310_default;
			__obf_state_310_1:
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PVPMatchResult>)(new Action<Evt_PVPMatchResult>(OnPvpMatchResult)), (((byte)(0))) != 0);
				goto IL_0046;
			__obf_state_310_default:
				((PVPTreasureChestPanel)(this)).PlayRingLoop();
				Canvas.preWillRenderCanvases -= (Canvas.WillRenderCanvases)(new Canvas.WillRenderCanvases(RenderNewRing));
				Canvas.preWillRenderCanvases += (Canvas.WillRenderCanvases)(new Canvas.WillRenderCanvases(RenderNewRing));
				((PVPTreasureChestPanel)(this)).SetRenderTextureCameras((((byte)(1))) != 0, (((byte)(0))) != 0);
				eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_310_1;
				}
				goto IL_0046;
			__obf_state_310_0:
				{
					YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(_onUpdate));
					return;
				}
			IL_0046:
				goto __obf_state_310_0;


		}

		protected override void OnDisable()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_311_default;
			__obf_state_311_default:
				eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_311_2;
				}
				goto IL_0022;
			__obf_state_311_2:
				((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PVPMatchResult>)(new Action<Evt_PVPMatchResult>(OnPvpMatchResult)));
				goto IL_0022;
			__obf_state_311_0:
				{
					YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(_onUpdate));
					_claimReadyAnimPlayed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_claimReadyVersion += 1;
					_leavingNoReward = (byte)(0) != 0;
					_opened = (byte)(0) != 0;
					_ringSamplingOpen = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Canvas.preWillRenderCanvases -= (Canvas.WillRenderCanvases)(new Canvas.WillRenderCanvases(RenderNewRing));
					((PVPTreasureChestPanel)(this)).SetRenderTextureCameras((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0022:
				goto __obf_state_311_0;


		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					Application.quitting -= (System.Action)(new System.Action(OnApplicationQuitting));
					((PVPTreasureChestPanel)(this)).ReleaseNewRing();
					((PVPTreasureChestPanel)(this)).SetRenderTextureCameras((((byte)(0))) != 0, (((byte)(1))) != 0);
					if (_comp != null)
					{
						break;
					}
					return;
				case 1:
					((BindableProperty<List<ZoneArenaBattleInfo>>)(_comp.BattleInfoList)).UnRegister((Action<List<ZoneArenaBattleInfo>>)(new Action<List<ZoneArenaBattleInfo>>(OnBattleInfoListChange)));
					return;
				}
				num = 1;
			}
		}

		private void OnApplicationQuitting()
		{
			((PVPTreasureChestPanel)(this)).ReleaseNewRing();
			((PVPTreasureChestPanel)(this)).SetRenderTextureCameras((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private RenderTexture CreateRingTarget(int width, int height, string label, int depthBits = 0)
		{
			RenderTexture renderTexture = new RenderTexture(width, height, depthBits, (RenderTextureFormat)(0), (RenderTextureReadWrite)(1));
			((UnityEngine.Object)(renderTexture)).name = (string)(label);
			((UnityEngine.Texture)(renderTexture)).filterMode = (FilterMode)(0);
			((UnityEngine.Texture)(renderTexture)).wrapMode = (TextureWrapMode)(1);
			((RenderTexture)(renderTexture)).Create();
			return renderTexture;
		}

		private unsafe void BindNewRing()
		{
			int num = 8;
			int num3 = default;
			RenderTexture[] array2 = default;
			Transform transform2 = default;
			Transform transform3 = default;
			Transform[] array5 = default;
			int num4 = default;
			string[] array3 = default;
			int num2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					_waveLight = PVPTreasureChestPanel.InstanceRingMaterial((RawImage)(_ringImages[1]));
					_rearDetail = PVPTreasureChestPanel.InstanceRingMaterial((RawImage)(_ringImages[3]));
					_frontDetail = PVPTreasureChestPanel.InstanceRingMaterial((RawImage)(_ringImages[5]));
					((Material)(_rearDetail)).SetTexture((string)("_MaskTex"), (UnityEngine.Texture)(_rearEdgeRT));
					((Material)(_frontDetail)).SetTexture((string)("_MaskTex"), (UnityEngine.Texture)(_frontEdgeRT));
					((Behaviour)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingRawImage)).enabled = (((byte)(0))) != 0;
					((Behaviour)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingFrontImage)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					CommandBuffer commandBuffer = new CommandBuffer();
					((CommandBuffer)(commandBuffer)).name = (string)("PVP Chest Ring");
					_ringCommands = commandBuffer;
					((Behaviour)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					_ringLoopClip = ((UnityEngine.Animation)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).GetClip((string)("PVPTreasureChestPanel_RingModel_Loop"));
					_ringOpenClip = ((UnityEngine.Animation)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).GetClip((string)("PVPTreasureChestPanel_RingModel_Open"));
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 14;
						break;
					}
					return;
				}
				case 6:
					if (!(UnityEngine.Object)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RenderSpaceTransform) == (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					return;
				case 7:
					if ((UnityEngine.Object)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 18;
					break;
				case 19:
					if ((UnityEngine.Object)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingRawImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				default:
					if (!(UnityEngine.Object)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 9:
					num = ((num3 < _ringImages.Length) ? 11 : 2);
					break;
				case 10:
				{
					((Behaviour)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((Camera)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).targetTexture = (RenderTexture)(null);
					((Camera)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).orthographic = (((byte)(0))) != 0;
					((Camera)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).fieldOfView = (-979004840);
					((Camera)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).aspect = (57882019);
					((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).transform)).localPosition = (new Vector3(1913848805, 1913848805, 803112586));
					((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).transform)).localScale = (Vector3.one);
					_waveRT = ((PVPTreasureChestPanel)(this)).CreateRingTarget((390), (180), (string)("Ring Ripple"), (0));
					_rearRT = ((PVPTreasureChestPanel)(this)).CreateRingTarget((390), (180), (string)("Ring Rear"), (ExprUtility.Xor((-1461353317), (-1461353341))));
					_frontRT = ((PVPTreasureChestPanel)(this)).CreateRingTarget((390), (ExprUtility.Multiply((1183583639), (-1468365972))), (string)("Ring Front"), (0));
					_rearEdgeRT = ((PVPTreasureChestPanel)(this)).CreateRingTarget((195), (90), (string)("Ring Rear Edge"), (0));
					_frontEdgeRT = ((PVPTreasureChestPanel)(this)).CreateRingTarget((195), (90), (string)("Ring Front Edge"), (0));
					RenderTexture[] array = new RenderTexture[6];
					array[ExprUtility.Multiply((-1691519837), (0))] = _waveRT;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = _waveRT;
					array[2] = _rearEdgeRT;
					array[3] = _rearRT;
					array[4] = _frontEdgeRT;
					array[5] = _frontRT;
					array2 = array;
					num3 = 0;
					goto IL_07f6;
				}
				case 12:
					if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 4:
					transform3 = ((Transform)(array5[num4])).Find((string)(array3[num4]));
					if (!(UnityEngine.Object)(transform3) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 11:
					((RawImage)(_ringImages[num3])).texture = (UnityEngine.Texture)(array2[num3]);
					((GameObject)(((UnityEngine.Component)(_ringImages[num3])).gameObject)).SetActive((((byte)(1))) != 0);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_07f6;
				case 13:
					_ringIsWave[num2] = ((GameObject)(((UnityEngine.Component)(_ringMeshes[num2])).gameObject)).layer == 9;
					((GameObject)(((UnityEngine.Component)(_ringMeshes[num2])).gameObject)).layer = (26);
					num2 += 1;
					goto IL_05cd;
				case 5:
					if (((UnityEngine.Component)(transform3)).TryGetComponent(out _ringImages[num4]))
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					Transform[] array4 = new Transform[6];
					array4[0] = transform;
					array4[1] = transform;
					array4[2] = transform;
					array4[3] = transform;
					array4[ExprUtility.Add((2018297415), (-2018297411))] = transform2;
					array4[5] = transform2;
					array5 = array4;
					string[] array6 = new string[6];
					array6[ExprUtility.Multiply((-1691519837), (0))] = "VX_RippleCoverage";
					array6[1] = "VX_RippleLight";
					array6[2] = "VX_OuterEdge";
					array6[3] = "VX_RingDetail";
					array6[ExprUtility.Add((2018297415), (-2018297411))] = "VX_OuterEdge";
					array6[5] = "VX_RingDetail";
					array3 = array6;
					num4 = 0;
					goto IL_0075;
				}
				case 14:
					((PVPTreasureChestPanel)(this)).PlayRingLoop();
					return;
				case 3:
					if ((UnityEngine.Object)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingFrontImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 18:
					transform = ((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).transform)).Find((string)("VX_DisplayRear"));
					transform2 = ((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).transform)).Find((string)("VX_DisplayFront"));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return;
				case 17:
					num = ((num4 < array3.Length) ? 4 : 15);
					break;
				case 1:
					num4 += 1;
					goto IL_0075;
				case 15:
					((GameObject)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RenderSpaceTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).transform)).SetParent((Transform)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RenderSpaceTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).transform)).localPosition = (Vector3.zero);
					((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).transform)).localScale = (Vector3.one);
					((Transform)(transform)).SetParent((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingRawImage)).transform), (((byte)(0))) != 0);
					((Transform)(transform2)).SetParent((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingFrontImage)).transform), (((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).gameObject)).SetActive((((byte)(1))) != 0);
					_ringMeshes = ((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).GetComponentsInChildren<MeshRenderer>((((byte)(1))) != 0);
					_ringIsWave = new bool[_ringMeshes.Length];
					num2 = 0;
					goto IL_05cd;
				case 16:
					{
						num = ((num2 < _ringMeshes.Length) ? 13 : 10);
						break;
					}
					IL_07f6:
					num = 9;
					break;
					IL_0075:
					num = 17;
					break;
					IL_05cd:
					num = 16;
					break;
				}
			}
		}

		private static Material InstanceRingMaterial(RawImage image)
		{
			Material material = new Material(((Graphic)(image)).material);
			((Graphic)(image)).material = (Material)(material);
			return material;
		}

		private void DrawRingPass(RenderTexture target, Matrix4x4 view, float near, float far, bool wave)
		{
			int num = ((!wave) ? 5 : 3);
			MeshRenderer meshRenderer = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((CommandBuffer)(_ringCommands)).SetRenderTarget(((RenderTargetIdentifier)(((RenderTexture)(target)).colorBuffer)), ((RenderTargetIdentifier)(((RenderTexture)(_rearRT)).depthBuffer)));
					goto IL_00e7;
				case 1:
					((CommandBuffer)(_ringCommands)).DrawRenderer((Renderer)(meshRenderer), (Material)(((Renderer)(meshRenderer)).sharedMaterial), (0), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0135;
				case 7:
					if (((GameObject)(((UnityEngine.Component)(meshRenderer)).gameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					goto IL_0135;
				default:
					((CommandBuffer)(_ringCommands)).SetRenderTarget(((RenderTargetIdentifier)(UnityEngine.Texture)(target)));
					goto IL_00e7;
				case 8:
					num2 += 1;
					goto IL_00fd;
				case 2:
					((CommandBuffer)(_ringCommands)).ClearRenderTarget(((((wave ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Color.clear));
					((CommandBuffer)(_ringCommands)).SetViewport((new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(target)).width, ((UnityEngine.Texture)(target)).height)));
					((CommandBuffer)(_ringCommands)).SetViewProjectionMatrices((view), (Matrix4x4.Perspective((-979004840), (57882019), (near), (far))));
					num2 = 0;
					goto IL_00fd;
				case 4:
					meshRenderer = _ringMeshes[num2];
					if (_ringIsWave[num2] == wave)
					{
						num = 6;
						break;
					}
					goto IL_0135;
				case 0:
					if (num2 < _ringMeshes.Length)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					{
						if (((Renderer)(meshRenderer)).enabled)
						{
							num = 7;
							break;
						}
						goto IL_0135;
					}
					IL_0135:
					num = 8;
					break;
					IL_00fd:
					num = 0;
					break;
					IL_00e7:
					num = 2;
					break;
				}
			}
		}

		private void RenderNewRing()
		{
			int num = 0;
			float a = default;
			float a3 = default;
			int num2 = default;
			ref Color reference = default;
			ref Color reference3 = default;
			float a2 = default;
			Color color = default;
			while (true)
			{
				ref Color reference2;
				float num3;
				switch (num)
				{
				case 1:
					if (_lastRingFrame == Time.frameCount)
					{
						return;
					}
					num = 3;
					break;
				case 5:
				{
					_lastRingFrame = Time.frameCount;
					Matrix4x4 matrix4x = (Matrix4x4.Scale((new Vector3(1908845755, 1908845755, 943836882)))) * (((Transform)(((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera)).transform)).worldToLocalMatrix);
					((CommandBuffer)(_ringCommands)).Clear();
					((PVPTreasureChestPanel)(this)).DrawRingPass((RenderTexture)(_waveRT), (matrix4x), (-1465728403), (-772046276), (((byte)(1))) != 0);
					((PVPTreasureChestPanel)(this)).DrawRingPass((RenderTexture)(_rearRT), (matrix4x), (1140469112), (-772046276), (((byte)(0))) != 0);
					((PVPTreasureChestPanel)(this)).DrawRingPass((RenderTexture)(_frontRT), (matrix4x), (-1465728403), (1140469112), (((byte)(0))) != 0);
					((CommandBuffer)(_ringCommands)).Blit((UnityEngine.Texture)(_rearRT), ((RenderTargetIdentifier)(UnityEngine.Texture)(_rearEdgeRT)));
					((CommandBuffer)(_ringCommands)).Blit((UnityEngine.Texture)(_frontRT), ((RenderTargetIdentifier)(UnityEngine.Texture)(_frontEdgeRT)));
					Graphics.ExecuteCommandBuffer((CommandBuffer)(_ringCommands));
					a = ((Graphic)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingRawImage)).color.a;
					a3 = ((Graphic)(((PVPTreasureChestPanelBase)(this)).u_ComVX_RingFrontImage)).color.a;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0295;
				}
				default:
					if (_ringCommands != null)
					{
						num = 1;
						break;
					}
					return;
				case 7:
					reference2 = ref reference;
					num3 = a;
					goto IL_0302;
				case 3:
					if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 8:
					reference3.a = a2;
					((Graphic)(_ringImages[num2])).color = (color);
					num2 += 1;
					goto IL_0295;
				case 4:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					reference2 = ref reference;
					num3 = a3;
					goto IL_0302;
				case 2:
					num = ((num2 >= _ringImages.Length) ? 10 : 9);
					break;
				case 9:
					color = ((Graphic)(_ringImages[num2])).color;
					if (num2 >= 4)
					{
						reference = ref color;
						num = 6;
					}
					else
					{
						reference = ref color;
						num = 7;
					}
					break;
				case 10:
					{
						((Material)(_waveLight)).SetFloat((string)("_AlphaCtrl"), (a));
						return;
					}
					IL_0302:
					a2 = num3;
					reference3 = ref reference2;
					num = 8;
					break;
					IL_0295:
					num = 2;
					break;
				}
			}
		}

		private void ReleaseNewRing()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_frontDetail));
					goto IL_00b7;
				case 7:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_rearDetail));
					goto IL_00e2;
				default:
					Canvas.preWillRenderCanvases -= (Canvas.WillRenderCanvases)(new Canvas.WillRenderCanvases(RenderNewRing));
					if (_ringCommands == null)
					{
						return;
					}
					num = 5;
					break;
				case 6:
					((RawImage)(_ringImages[num2])).texture = (UnityEngine.Texture)(null);
					goto IL_005a;
				case 5:
					((CommandBuffer)(_ringCommands)).Release();
					_ringCommands = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0052;
				case 10:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_waveLight));
					goto IL_00d7;
				case 8:
					if ((UnityEngine.Object)(_rearDetail) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00e2;
				case 9:
					if ((UnityEngine.Object)(_ringImages[num2]) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_005a;
				case 12:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0052;
				case 1:
					PVPTreasureChestPanel.ReleaseRingTarget((RenderTexture)(_waveRT));
					PVPTreasureChestPanel.ReleaseRingTarget((RenderTexture)(_rearRT));
					PVPTreasureChestPanel.ReleaseRingTarget((RenderTexture)(_frontRT));
					PVPTreasureChestPanel.ReleaseRingTarget((RenderTexture)(_rearEdgeRT));
					PVPTreasureChestPanel.ReleaseRingTarget((RenderTexture)(_frontEdgeRT));
					_waveRT = null;
					_rearRT = null;
					_frontRT = null;
					_rearEdgeRT = null;
					_frontEdgeRT = null;
					if ((UnityEngine.Object)(_waveLight) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00d7;
				case 11:
					num = ((num2 < _ringImages.Length) ? 9 : 1);
					break;
				case 0:
					if ((UnityEngine.Object)(_frontDetail) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00b7;
				case 4:
					{
						_waveLight = null;
						_rearDetail = null;
						_frontDetail = null;
						return;
					}
					IL_005a:
					num = 12;
					break;
					IL_00b7:
					num = 4;
					break;
					IL_00e2:
					num = 0;
					break;
					IL_00d7:
					num = 8;
					break;
					IL_0052:
					num = 11;
					break;
				}
			}
		}

		private static void ReleaseRingTarget(RenderTexture target)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((RenderTexture)(target)).Release();
					UnityEngine.Object.Destroy((UnityEngine.Object)(target));
					return;
				}
				num = 0;
			}
		}

		private void PlayRingLoop()
		{
						goto __obf_state_312_default;
			__obf_state_312_default:
				if (!_claimOpening)
				{
					goto __obf_state_312_2;
				}
				return;
			__obf_state_312_2:
				if (!_ringSamplingOpen)
				{
					goto __obf_state_312_1;
				}
				return;
			__obf_state_312_1:
				_ringSamplingOpen = (byte)(0) != 0;
				return;


		}

		private void PlayRingOpenFromCurrentSpin()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_ringOpenClip) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					_ringOpenTime = 1913848805;
					_ringSamplingOpen = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		private void TickRingPose()
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (!(UnityEngine.Object)(_ringLoopClip) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 2:
					_ringLoopTime %= ((AnimationClip)(_ringLoopClip)).length;
					goto IL_0087;
				case 5:
					((AnimationClip)(_ringOpenClip)).SampleAnimation((GameObject)(gameObject), (_ringOpenTime));
					return;
				case 0:
					_ringLoopTime += Time.deltaTime;
					if (_ringLoopTime >= ((AnimationClip)(_ringLoopClip)).length)
					{
						num = 2;
						break;
					}
					goto IL_0087;
				case 3:
					gameObject = ((UnityEngine.Component)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation)).gameObject;
					num = (_ringSamplingOpen ? 9 : 7);
					break;
				case 4:
					_ringOpenTime = ((AnimationClip)(_ringOpenClip)).length;
					goto IL_01f7;
				case 8:
					_ringOpenTime = ExprUtility.Add((_ringOpenTime), (Time.deltaTime));
					if (_ringOpenTime > ((AnimationClip)(_ringOpenClip)).length)
					{
						num = 4;
						break;
					}
					goto IL_01f7;
				default:
					if ((UnityEngine.Object)(((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 9:
					if (!(UnityEngine.Object)(_ringOpenClip) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 6:
					if (!(((AnimationClip)(_ringLoopClip)).length <= 1913848805))
					{
						num = 0;
						break;
					}
					return;
				case 10:
					{
						((AnimationClip)(_ringLoopClip)).SampleAnimation((GameObject)(gameObject), (_ringLoopTime));
						return;
					}
					IL_0087:
					num = 10;
					break;
					IL_01f7:
					num = 5;
					break;
				}
			}
		}

		private void SetRenderTextureCameras(bool enabled, bool clearTarget)
		{
			Camera[] array = default;
			int num2 = default;
						goto __obf_state_313_default;
			__obf_state_313_default:
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_313_4;
			__obf_state_313_3:
				if ((UnityEngine.Object)(((Camera)(array[num2])).targetTexture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_313_2;
				}
				goto IL_00de;
			__obf_state_313_6:
				if ((UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_313_3;
				}
				goto IL_00de;
			__obf_state_313_4:
				array = ((GameObject)(OwnerGameObject)).GetComponentsInChildren<Camera>((((byte)(1))) != 0);
				num2 = 0;
				goto IL_002e;
			__obf_state_313_5:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_002e;
			__obf_state_313_7:
				((Camera)(array[num2])).targetTexture = (RenderTexture)(null);
				goto IL_00de;
			__obf_state_313_2:
				((Behaviour)(array[num2])).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
				if (clearTarget)
				{
					goto __obf_state_313_7;
				}
				goto IL_00de;
			__obf_state_313_0:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_313_6;
					}
					return;
				}
			IL_002e:
				goto __obf_state_313_0;
			IL_00de:
				goto __obf_state_313_5;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__67))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((PVPTreasureChestPanel)(this)).ResumeLoop((1));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__69))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnCloseTweenEnd()
		{
			((PVPTreasureChestPanel)(this)).RememberLoopTime();
			((BasePanel)(this)).OnCloseTweenEnd();
		}

		private unsafe void RememberLoopTime()
		{
			int num = 1;
			UnityEngine.AnimationState animationState = default;
			UnityEngine.Animation animation = default;
			while (true)
			{
				switch (num)
				{
				default:
					animationState = ((PVPTreasureChestPanel)(this)).GetLoopState(out animation);
					if ((TrackedReference)(animationState) == (TrackedReference)(null))
					{
						return;
					}
					break;
				case 0:
					_loopTime = ((UnityEngine.AnimationState)(animationState)).time;
					_hasLoopTime = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_loopResumeAt = 943836882;
					return;
				}
				num = 0;
			}
		}

		private unsafe void ResumeLoop(int layer)
		{
			UnityEngine.AnimationState animationState = default;
			UnityEngine.Animation animation = default;
			float num2 = default;
			float num3 = default;
						goto __obf_state_314_default;
			__obf_state_314_0:
				animationState = ((PVPTreasureChestPanel)(this)).GetLoopState(out animation);
				if ((TrackedReference)(animationState) == (TrackedReference)(null))
				{
					return;
				}
				goto __obf_state_314_3;
			__obf_state_314_default:
				if (!_hasLoopTime)
				{
					return;
				}
				goto __obf_state_314_0;
			__obf_state_314_8:
				((UnityEngine.AnimationState)(animationState)).normalizedTime = (num2 / num3);
				goto IL_0034;
			__obf_state_314_2:
				num2 = ExprUtility.Add((_loopTime), (ExprUtility.Subtract((Time.unscaledTime), (_loopResumeAt))));
				num3 = ((UnityEngine.AnimationState)(animationState)).length;
				if (num3 > 1913848805)
				{
					goto __obf_state_314_4;
				}
				goto IL_01c1;
			__obf_state_314_4:
				num2 %= num3;
				goto IL_01c1;
			__obf_state_314_5:
				_loopResumeAt = Time.unscaledTime;
				goto IL_00dd;
			__obf_state_314_3:
				if (_loopResumeAt < 1913848805)
				{
					goto __obf_state_314_5;
				}
				goto IL_00dd;
			__obf_state_314_1:
				((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(2);
				((UnityEngine.AnimationState)(animationState)).layer = (layer);
				((UnityEngine.AnimationState)(animationState)).speed = (1908845755);
				((UnityEngine.AnimationState)(animationState)).weight = (1908845755);
				((UnityEngine.AnimationState)(animationState)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((UnityEngine.Animation)(animation)).Play((string)("PVPTreasureChestPanel_Loop"));
				((UnityEngine.AnimationState)(animationState)).time = (num2);
				if (num3 > 1913848805)
				{
					goto __obf_state_314_8;
				}
				goto IL_0034;
			__obf_state_314_7:
				{
					((UnityEngine.Animation)(animation)).Sample();
					return;
				}
			IL_0034:
				goto __obf_state_314_7;
			IL_00dd:
				goto __obf_state_314_2;
			IL_01c1:
				goto __obf_state_314_1;


		}

		private UnityEngine.AnimationState GetLoopState(out UnityEngine.Animation anim)
		{
						goto __obf_state_315_default;
			__obf_state_315_3:
				if ((UnityEngine.Object)(((UnityEngine.Animation)(anim)).GetClip((string)("PVPTreasureChestPanel_Loop"))) == (UnityEngine.Object)(null))
				{
					goto IL_0028;
				}
				goto __obf_state_315_1;
			__obf_state_315_default:
				anim = null;
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_315_2;
			__obf_state_315_2:
				anim = ((GameObject)(OwnerGameObject)).GetComponent<UnityEngine.Animation>();
				if (!(UnityEngine.Object)(anim) == (UnityEngine.Object)(null))
				{
					goto __obf_state_315_3;
				}
				goto IL_0028;
			__obf_state_315_1:
				{
					return ((UnityEngine.Animation)(anim))[(string)("PVPTreasureChestPanel_Loop")];
				}
			IL_0028:
				return null;


		}

		[AsyncStateMachine(typeof(<PlayListShowAfterLayout>d__74))]
		private unsafe ETTask PlayListShowAfterLayout()
		{
			<PlayListShowAfterLayout>d__74 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RefreshMatchUi()
		{
			PVPArenaComponent pVPArenaComponent = default;
						goto __obf_state_316_default;
			__obf_state_316_3:
				if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)7)
				{
					goto __obf_state_316_2;
				}
				goto IL_0064;
			__obf_state_316_default:
				pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
				if (pVPArenaComponent != null)
				{
					goto __obf_state_316_3;
				}
				goto IL_0064;
			__obf_state_316_2:
				((YIUI_PVPTreasureChestComponent)(_comp)).OnEnterPreBattle();
				goto IL_0064;
			__obf_state_316_0:
				{
					((PVPTreasureChestPanel)(this)).RefreshConfirmButton();
					return;
				}
			IL_0064:
				goto __obf_state_316_0;


		}

		private void OnBattleInfoListChange(List<ZoneArenaBattleInfo> battleList)
		{
			int num = 15;
			UnityEngine.UI.Slider slider3 = default;
			int num2 = default;
			PVPTreasureChestBattleData pVPTreasureChestBattleData = default;
			int num3 = default;
			int num8 = default;
			bool flag = default;
			UnityEngine.UI.Slider slider = default;
			float num5 = default;
			int num11 = default;
			int winBattleCnt = default;
			int num4 = default;
			int num9 = default;
			while (true)
			{
				UnityEngine.UI.Slider slider2;
				float num10;
				int num6;
				int num7;
				switch (num)
				{
				case 16:
					slider2 = slider3;
					num10 = 1913848805;
					goto IL_03f0;
				case 12:
					if (num2 == (1))
					{
						goto IL_0158;
					}
					num = 13;
					break;
				case 14:
					_battleDatas.Add(pVPTreasureChestBattleData);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0256;
				case 10:
					pVPTreasureChestBattleData = new PVPTreasureChestBattleData();
					pVPTreasureChestBattleData.Index = num3;
					num = ((num3 >= num8) ? 3 : 18);
					break;
				case 17:
					pVPTreasureChestBattleData.Slider = (Item_BoxProgressBase.ESlider)2;
					pVPTreasureChestBattleData.Tap = (Item_BoxProgressBase.ETap)2;
					flag = (byte)(1) != 0;
					goto IL_031a;
				case 4:
					((UnityEngine.UI.Slider)(slider)).value = (num5);
					_battleDatas.Clear();
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = 0;
					goto IL_0256;
				case 5:
				{
					num8 = num11;
					winBattleCnt = _comp.WinBattleCnt;
					((UnityEngine.UI.Slider)(((PVPTreasureChestPanelBase)(this)).u_ComSliderSlider)).minValue = (1913848805);
					((UnityEngine.UI.Slider)(((PVPTreasureChestPanelBase)(this)).u_ComSliderSlider)).maxValue = (1908845755);
					UnityEngine.UI.Slider slider4 = ((PVPTreasureChestPanelBase)(this)).u_ComSliderSlider;
					if (num4 <= 0)
					{
						slider3 = slider4;
						num = 16;
					}
					else
					{
						slider3 = slider4;
						num = 9;
					}
					break;
				}
				case 0:
					num4 = ((CCommon)(((TbCommon)(((Tables)(CfgManager.tables)).TbCommon)).DataList[0])).TotalScheduleCount;
					if (battleList != null)
					{
						num6 = battleList.Count;
						goto IL_03c6;
					}
					num = 7;
					break;
				case 9:
					slider2 = slider3;
					num10 = (float)winBattleCnt / (float)num4;
					goto IL_03f0;
				case 3:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0400;
				default:
					if (_claimOpening)
					{
						return;
					}
					num = 0;
					break;
				case 8:
					num2 = num9;
					if (num2 != 3)
					{
						num = 12;
						break;
					}
					goto IL_0158;
				case 6:
					if (num2 == 2)
					{
						goto IL_0385;
					}
					num = ((!flag) ? 17 : 20);
					break;
				case 18:
					num7 = ((ZoneArenaBattleInfo)(battleList[num3])).BattleResult;
					goto IL_0400;
				case 11:
					pVPTreasureChestBattleData.Slider = (Item_BoxProgressBase.ESlider)(0);
					pVPTreasureChestBattleData.Tap = (Item_BoxProgressBase.ETap)(1);
					goto IL_031a;
				case 7:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03c6;
				case 20:
					pVPTreasureChestBattleData.Slider = (Item_BoxProgressBase.ESlider)(1);
					pVPTreasureChestBattleData.Tap = (Item_BoxProgressBase.ETap)2;
					goto IL_031a;
				case 1:
					pVPTreasureChestBattleData.Slider = (Item_BoxProgressBase.ESlider)(0);
					pVPTreasureChestBattleData.Tap = (Item_BoxProgressBase.ETap)(0);
					goto IL_031a;
				case 19:
					num = ((num3 < num4) ? 10 : 2);
					break;
				case 13:
					if (num2 != 4)
					{
						num = 6;
						break;
					}
					goto IL_0385;
				case 2:
					{
						((YIUILoopScroll<PVPTreasureChestBattleData, Item_BoxProgress>)(_loop)).SetDataRefresh((IList<PVPTreasureChestBattleData>)(_battleDatas));
						((PVPTreasureChestPanel)(this)).ApplyChestGrade((((byte)(0))) != 0);
						((PVPTreasureChestPanel)(this)).RefreshTicketState();
						((PVPTreasureChestPanel)(this)).RefreshConfirmButton();
						((PVPTreasureChestPanel)(this)).TryLeaveNoRewardIfFinished();
						return;
					}
					IL_0158:
					num = 1;
					break;
					IL_0385:
					num = 11;
					break;
					IL_031a:
					num = 14;
					break;
					IL_03f0:
					num5 = num10;
					slider = slider2;
					num = 4;
					break;
					IL_0400:
					num9 = num7;
					num = 8;
					break;
					IL_0256:
					num = 19;
					break;
					IL_03c6:
					num11 = num6;
					num = 5;
					break;
				}
			}
		}

		private void RefreshGiveUpButton()
		{
			bool flag = default;
						goto __obf_state_317_default;
			__obf_state_317_2:
				((UIBase)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Core)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_317_1:
				if (((PVPTreasureChestPanelBase)(this)).u_UIBtn_Core != null)
				{
					goto __obf_state_317_2;
				}
				return;
			__obf_state_317_default:
				flag = ((PVPTreasureChestPanel)(this)).CanClaimReward();
				if ((UnityEngine.Object)(_btnGiveUp) != (UnityEngine.Object)(null))
				{
					goto __obf_state_317_0;
				}
				goto IL_001e;
			__obf_state_317_0:
				{
					((GameObject)(_btnGiveUp)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_317_1;


		}

		private void RefreshConfirmButton()
		{
			int num = 3;
			Btn_Battle_CommonBig btn_Battle_CommonBig3 = default;
			Btn_Battle_CommonBig btn_Battle_CommonBig = default;
			int num2 = default;
			while (true)
			{
				Btn_Battle_CommonBig btn_Battle_CommonBig4;
				int num3;
				switch (num)
				{
				case 6:
					btn_Battle_CommonBig4 = btn_Battle_CommonBig3;
					num3 = 302070;
					goto IL_0301;
				case 7:
				{
					int num4 = ((YIUI_PVPTreasureChestComponent)(_comp)).GetStartCountdownSec();
					((Btn_Battle_CommonBigBase)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).ApplyStatePT((Btn_Battle_CommonBigBase.EPT)(0));
					((TMP_Text)(((Btn_Battle_CommonBigBase)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}s"), (num4))), (((byte)(1))) != 0);
					((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).SetGray((((byte)(1))) != 0, (((byte)(1))) != 0);
					((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).SetText((string)(Lang.GetText((ExprUtility.Multiply((1533387949), (1146245410))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					return;
				}
				case 4:
					btn_Battle_CommonBig4 = btn_Battle_CommonBig3;
					num3 = 302071;
					goto IL_0301;
				case 2:
					((PVPTreasureChestPanel)(this)).CancelClaimReadyAnim();
					((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).InitState((0));
					num = ((!((YIUI_PVPTreasureChestComponent)(_comp)).IsStartCountdownUi()) ? 5 : 7);
					break;
				case 1:
					((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).InitState((4));
					((Btn_Battle_CommonBigBase)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).ApplyStatePT((Btn_Battle_CommonBigBase.EPT)(1));
					((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).SetGray((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).SetText((string)(Lang.GetText((302104), (((byte)(0))) != 0)));
					((PVPTreasureChestPanel)(this)).TryPlayClaimReady();
					return;
				default:
					((PVPTreasureChestPanel)(this)).RefreshGiveUpButton();
					num = (((PVPTreasureChestPanel)(this)).CanClaimReward() ? 1 : 2);
					break;
				case 5:
				{
					((Btn_Battle_CommonBigBase)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).ApplyStatePT((Btn_Battle_CommonBigBase.EPT)(1));
					((Btn_Battle_CommonBig)(((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm)).SetGray((((byte)(0))) != 0, (((byte)(1))) != 0);
					Btn_Battle_CommonBig btn_Battle_CommonBig2 = ((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm;
					if (!((YIUI_PVPTreasureChestComponent)(_comp)).IsMatchingUi())
					{
						btn_Battle_CommonBig3 = btn_Battle_CommonBig2;
						num = 6;
					}
					else
					{
						btn_Battle_CommonBig3 = btn_Battle_CommonBig2;
						num = 4;
					}
					break;
				}
				case 0:
					{
						((Btn_Battle_CommonBig)(btn_Battle_CommonBig)).SetText((string)(Lang.GetText((num2), (((byte)(0))) != 0)));
						return;
					}
					IL_0301:
					num2 = num3;
					btn_Battle_CommonBig = btn_Battle_CommonBig4;
					num = 0;
					break;
				}
			}
		}

		private void CancelClaimReadyAnim()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_claimReadyAnimPlayed)
					{
						return;
					}
					break;
				case 0:
					_claimReadyAnimPlayed = (byte)(0) != 0;
					_claimReadyVersion = ExprUtility.Add((_claimReadyVersion), (1));
					((PVPTreasureChestPanel)(this)).StopClaimReadyClips();
					return;
				}
				num = 0;
			}
		}

		private void StopClaimReadyClips()
		{
			int num = 0;
			UnityEngine.Animation animation = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					animation = (UnityEngine.Animation)obj2;
					if ((UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				default:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_0073;
				case 3:
					obj = ((GameObject)(OwnerGameObject)).GetComponent<UnityEngine.Animation>();
					goto IL_0073;
				case 1:
					{
						((UnityEngine.Animation)(animation)).Stop((string)("PVPTreasureChestPanel_ClaimReady"));
						((UnityEngine.Animation)(animation)).Stop((string)("PVPTreasureChestPanel_ClaimReadyLoop"));
						return;
					}
					IL_0073:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		private void TryPlayClaimReady()
		{
						goto __obf_state_318_default;
			__obf_state_318_default:
				if (!_claimReadyAnimPlayed)
				{
					goto __obf_state_318_1;
				}
				return;
			__obf_state_318_1:
				if (!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					goto __obf_state_318_0;
				}
				return;
			__obf_state_318_0:
				_claimReadyAnimPlayed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((ETTask)(((PVPTreasureChestPanel)(this)).PlayClaimReadyAsync((_claimReadyVersion += 1)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<PlayClaimReadyAsync>d__82))]
		private unsafe ETTask PlayClaimReadyAsync(int version)
		{
			<PlayClaimReadyAsync>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayClaimAndRewardAsync>d__83))]
		private unsafe ETTask PlayClaimAndRewardAsync(PVPArenaComponent arena)
		{
			<PlayClaimAndRewardAsync>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.arena = arena;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int ResolveChestGrade()
		{
			return PVPChestGrade.Resolve((((PVPTreasureChestPanel)(this)).GetCurrentWinCount()));
		}

		private void ApplyChestGrade(bool includeOpenFx)
		{
			int num = 1;
			PVPTreasureChestGradeVisuals pVPTreasureChestGradeVisuals = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((PVPTreasureChestGradeVisuals)(pVPTreasureChestGradeVisuals)).ApplyGrade((((PVPTreasureChestPanel)(this)).ResolveChestGrade()), ((includeOpenFx ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				PVPTreasureChestGradeVisuals gradeVisuals = _gradeVisuals;
				if ((object)gradeVisuals == null)
				{
					pVPTreasureChestGradeVisuals = gradeVisuals;
					num = 0;
				}
				else
				{
					pVPTreasureChestGradeVisuals = gradeVisuals;
					num = 2;
				}
			}
		}

		private void OnPvpMatchResult(Evt_PVPMatchResult evt)
		{
			((PVPTreasureChestPanel)(this)).TryShowMatchTimeout((evt));
			((YIUI_PVPTreasureChestComponent)(_comp)).OnMatchResult((EPVPMatchResult)((int)evt.Result));
			((PVPTreasureChestPanel)(this)).RefreshConfirmButton();
		}

		private void TryShowMatchTimeout(Evt_PVPMatchResult evt)
		{
			int num = 3;
			PVPMatchComponent pVPMatchComponent = default;
			object obj2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					pVPMatchComponent = (PVPMatchComponent)obj2;
					if (pVPMatchComponent != null)
					{
						num = 6;
						break;
					}
					return;
				case 7:
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					obj = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhaseComponent<PVPMatchComponent>();
					goto IL_0151;
				case 6:
					if (((PVPMatchComponent)(pVPMatchComponent)).ConsumeTimeoutNotice())
					{
						num = 4;
						break;
					}
					return;
				case 1:
				{
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					if (pVPArenaComponent2 == null)
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 0;
					}
					else
					{
						pVPArenaComponent = pVPArenaComponent2;
						num = 2;
					}
					break;
				}
				default:
					if (evt.Result != (EPVPMatchResult)2)
					{
						return;
					}
					num = 7;
					break;
				case 4:
				{
					string text = Lang.GetText((302112), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((140716591));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					{
						obj = null;
						goto IL_0151;
					}
					IL_0151:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		private void OnPanelUpdate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((PVPTreasureChestPanel)(this)).TickRingPose();
					if (((YIUI_PVPTreasureChestComponent)(_comp)).Tick())
					{
						break;
					}
					return;
				case 0:
					((PVPTreasureChestPanel)(this)).RefreshConfirmButton();
					return;
				}
				num = 0;
			}
		}

		private bool CanClaimReward()
		{
			int num = 0;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = (((PVPTreasureChestPanel)(this)).IsNoRewardMode() ? 4 : 3);
					break;
				case 3:
					num = (((PVPTreasureChestPanel)(this)).IsAllBattlesFinished() ? 1 : 5);
					break;
				case 5:
					pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					num = ((pVPArenaComponent != null) ? 2 : 6);
					break;
				case 2:
					return pVPArenaComponent.HasGiveUp;
				case 6:
					return (byte)(0) != 0;
				}
			}
		}

		private bool IsNoRewardMode()
		{
			int num = 4;
			Scene scene = default;
			PVPArenaComponent pVPArenaComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((Entity)(scene)).PVPArenaComp();
					goto IL_007f;
				case 2:
					obj2 = null;
					goto IL_007f;
				case 0:
					pVPArenaComponent = (PVPArenaComponent)obj;
					num = ((pVPArenaComponent != null) ? 5 : 3);
					continue;
				case 5:
					return ((PVPArenaComponent)(pVPArenaComponent)).IsNoRewardMode();
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_007f:
					obj = obj2;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		private void RefreshTicketState()
		{
			int num = 3;
			PVPTreasureChestPanel pVPTreasureChestPanel3 = default;
			PVPTreasureChestPanel pVPTreasureChestPanel = default;
			int num2 = default;
			while (true)
			{
				PVPTreasureChestPanel pVPTreasureChestPanel2;
				int num3;
				switch (num)
				{
				case 1:
					pVPTreasureChestPanel2 = pVPTreasureChestPanel3;
					num3 = 1;
					goto IL_0064;
				case 2:
					pVPTreasureChestPanel2 = pVPTreasureChestPanel3;
					num3 = 0;
					goto IL_0064;
				case 0:
					{
						((PVPTreasureChestPanelBase)(pVPTreasureChestPanel)).ApplyStateTicketState((PVPTreasureChestPanelBase.ETicketState)(num2));
						return;
					}
					IL_0064:
					num2 = num3;
					pVPTreasureChestPanel = pVPTreasureChestPanel2;
					num = 0;
					continue;
				}
				if (!((PVPTreasureChestPanel)(this)).IsNoRewardMode())
				{
					pVPTreasureChestPanel3 = this;
					num = 2;
				}
				else
				{
					pVPTreasureChestPanel3 = this;
					num = 1;
				}
			}
		}

		private void TryLeaveNoRewardIfFinished()
		{
						goto __obf_state_319_default;
			__obf_state_319_3:
				if (_leavingNoReward)
				{
					return;
				}
				goto __obf_state_319_1;
			__obf_state_319_default:
				if (!_opened)
				{
					return;
				}
				goto __obf_state_319_3;
			__obf_state_319_1:
				if (!((PVPTreasureChestPanel)(this)).IsNoRewardMode())
				{
					return;
				}
				goto __obf_state_319_0;
			__obf_state_319_0:
				if (((PVPTreasureChestPanel)(this)).IsAllBattlesFinished())
				{
					goto __obf_state_319_2;
				}
				return;
			__obf_state_319_2:
				_leavingNoReward = (byte)(1) != 0;
				((ETTask)(((PVPTreasureChestPanel)(this)).LeaveNoRewardAsync())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<LeaveNoRewardAsync>d__93))]
		private unsafe ETTask LeaveNoRewardAsync()
		{
			<LeaveNoRewardAsync>d__93 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LeaveNoRewardByGiveUpAsync>d__94))]
		private unsafe ETTask LeaveNoRewardByGiveUpAsync(PVPArenaComponent arena)
		{
			<LeaveNoRewardByGiveUpAsync>d__94 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.arena = arena;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsAllBattlesFinished()
		{
			int num = 5;
			int num4 = default;
			int num6 = default;
			int num5 = default;
			List<ZoneArenaBattleInfo> list = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					num4 = num6;
					num5 = Mathf.Max((((CCommon)(((TbCommon)(((Tables)(CfgManager.tables)).TbCommon)).DataList[0])).TotalScheduleCount), (num4));
					if (num5 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					goto IL_01a7;
				default:
					list = ((BindableProperty<List<ZoneArenaBattleInfo>>)(_comp.BattleInfoList)).Value;
					if (list == null)
					{
						num = 1;
						break;
					}
					num3 = list.Count;
					goto IL_01d7;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((num2 >= num5) ? 9 : 7);
					break;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d5;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00d5;
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d7;
				case 10:
					if (num4 < num5)
					{
						goto IL_01a7;
					}
					num = 0;
					break;
				case 7:
					num = ((((ZoneArenaBattleInfo)(list[num2])).BattleResult != 0) ? 8 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					{
						return (byte)(1) != 0;
					}
					IL_00d5:
					num = 3;
					break;
					IL_01a7:
					num = 4;
					break;
					IL_01d7:
					num6 = num3;
					num = 6;
					break;
				}
			}
		}

		private void ItemRenderer(int index, PVPTreasureChestBattleData data, Item_BoxProgress item, bool select)
		{
			((Item_BoxProgress)(item)).SetData((index), (Item_BoxProgressBase.ESlider)((int)data.Slider), (Item_BoxProgressBase.ETap)((int)data.Tap));
		}

		protected override void OnEventHelpAction()
		{
			string text = default;
						goto __obf_state_320_default;
			__obf_state_320_default:
				if (!(UnityEngine.Object)(((PVPTreasureChestPanelBase)(this)).u_ComBtn_helpRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_320_1;
				}
				return;
			__obf_state_320_1:
				{
					int num2 = ((CCommon)(((TbCommon)(((Tables)(CfgManager.tables)).TbCommon)).DataList[0])).TotalScheduleCount;
					text = ZString.Format((string)(Lang.GetText((302085), (((byte)(0))) != 0)), (num2));
					if (!string.IsNullOrWhiteSpace(text))
					{
						goto __obf_state_320_2;
					}
					return;
				}
			__obf_state_320_2:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
				{
					target = ((PVPTreasureChestPanelBase)(this)).u_ComBtn_helpRectTransform,
					title = Lang.GetText((302054), (((byte)(0))) != 0),
					desc = text
				}), (EWindowOpenOption)(0)))).Coroutine();
				return;


		}

		protected override void OnEventPreviewAction()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30059), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((PVPTreasureChestPanel)(this)).ShowRewardPopupAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowRewardPopupAsync>d__99))]
		private unsafe ETTask ShowRewardPopupAsync()
		{
			<ShowRewardPopupAsync>d__99 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetCurrentWinCount()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return _comp.WinBattleCnt;
				}
				num = ((_comp == null) ? 2 : 1);
			}
		}

		private static List<BoxTierData> BuildBoxTiers(IList<ZoneArenaRoundRewardInfo> roundRewardList, int currentWinCount)
		{
			int num = 10;
			ZoneArenaRoundRewardInfo zoneArenaRoundRewardInfo2 = default;
			int num2 = default;
			List<BoxTierData> list2 = default;
			Comparison<BoxTierData> comparison = default;
			List<BoxTierData> list = default;
			int num3 = default;
			ZoneArenaRoundRewardInfo zoneArenaRoundRewardInfo = default;
			int num4 = default;
			while (true)
			{
				List<BoxTierData> list3;
				Comparison<BoxTierData> comparison2;
				switch (num)
				{
				case 1:
					if (((ZoneArenaRoundRewardInfo)(zoneArenaRoundRewardInfo2)).WinRound > num2)
					{
						num = 8;
						break;
					}
					goto IL_00c4;
				case 5:
					list3 = list2;
					comparison2 = <>c.<>9__101_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list3;
						num = 15;
						break;
					}
					goto IL_028b;
				case 6:
					num = ((num3 >= roundRewardList.Count) ? 7 : 9);
					break;
				case 11:
					list2.Add(new BoxTierData
					{
						BoxLevel = ((ZoneArenaRoundRewardInfo)(zoneArenaRoundRewardInfo)).WinRound + (1),
						NeedWinCount = ((ZoneArenaRoundRewardInfo)(zoneArenaRoundRewardInfo)).WinRound,
						Rewards = PVPTreasureChestPanel.BuildTierRewards((IList<ZoneArenaRoundRewardItemInfo>)(((ZoneArenaRoundRewardInfo)(zoneArenaRoundRewardInfo)).RewardItem)),
						IsCurrent = (((ZoneArenaRoundRewardInfo)(zoneArenaRoundRewardInfo)).WinRound == num2)
					});
					goto IL_006f;
				case 14:
					if (((ZoneArenaRoundRewardInfo)(zoneArenaRoundRewardInfo2)).WinRound <= currentWinCount)
					{
						num = 1;
						break;
					}
					goto IL_00c4;
				case 4:
					num4 += 1;
					goto IL_01b8;
				case 9:
					zoneArenaRoundRewardInfo2 = roundRewardList[num3];
					if (zoneArenaRoundRewardInfo2 != null)
					{
						num = 14;
						break;
					}
					goto IL_00c4;
				case 3:
					num = ((num4 >= roundRewardList.Count) ? 5 : 12);
					break;
				case 8:
					num2 = ((ZoneArenaRoundRewardInfo)(zoneArenaRoundRewardInfo2)).WinRound;
					goto IL_00c4;
				case 7:
					num4 = 0;
					goto IL_01b8;
				case 15:
					list3 = list;
					comparison2 = (<>c.<>9__101_0 = (BoxTierData a, BoxTierData b) => a.NeedWinCount.CompareTo(b.NeedWinCount));
					goto IL_028b;
				case 0:
					num2 = -2147483648;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0204;
				case 12:
					zoneArenaRoundRewardInfo = roundRewardList[num4];
					if (zoneArenaRoundRewardInfo != null)
					{
						num = 11;
						break;
					}
					goto IL_006f;
				case 2:
					num3 += 1;
					goto IL_0204;
				default:
					list2 = new List<BoxTierData>();
					if (roundRewardList != null)
					{
						num = 0;
						break;
					}
					return list2;
				case 13:
					{
						list.Sort(comparison);
						return list2;
					}
					IL_006f:
					num = 4;
					break;
					IL_0204:
					num = 6;
					break;
					IL_028b:
					comparison = comparison2;
					list = list3;
					num = 13;
					break;
					IL_01b8:
					num = 3;
					break;
					IL_00c4:
					num = 2;
					break;
				}
			}
		}

		private static List<BoxRewardItem> BuildTierRewards(IList<ZoneArenaRoundRewardItemInfo> rewardList)
		{
			int num = 9;
			List<BoxRewardItem> list6 = default;
			ref BoxRewardItem reference3 = default;
			int maxCount = default;
			BoxRewardItem item = default;
			int num3 = default;
			List<BoxRewardItem> list4 = default;
			ZoneArenaRoundRewardItemInfo zoneArenaRoundRewardItemInfo = default;
			List<BoxRewardItem> list2 = default;
			ref BoxRewardItem reference2 = default;
			while (true)
			{
				List<BoxRewardItem> list;
				ref BoxRewardItem reference;
				int num2;
				switch (num)
				{
				case 0:
				{
					List<BoxRewardItem> list5 = list6;
					reference3.MaxCount = maxCount;
					list5.Add(item);
					goto IL_0054;
				}
				case 8:
					num3 = 0;
					goto IL_00e2;
				case 5:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00e2;
				default:
					list4 = new List<BoxRewardItem>();
					if (rewardList != null)
					{
						num = 8;
						break;
					}
					return list4;
				case 4:
					if (num3 < rewardList.Count)
					{
						num = 2;
						break;
					}
					return list4;
				case 2:
					zoneArenaRoundRewardItemInfo = rewardList[num3];
					if (zoneArenaRoundRewardItemInfo != null)
					{
						num = 6;
						break;
					}
					goto IL_0054;
				case 7:
					list = list2;
					reference = ref reference2;
					num2 = ((ZoneArenaRoundRewardItemInfo)(zoneArenaRoundRewardItemInfo)).MinCount;
					goto IL_0196;
				case 6:
					if (((ZoneArenaRoundRewardItemInfo)(zoneArenaRoundRewardItemInfo)).Id > 0)
					{
						num = 3;
						break;
					}
					goto IL_0054;
				case 3:
				{
					List<BoxRewardItem> list3 = list4;
					item = new BoxRewardItem
					{
						ItemId = ((ZoneArenaRoundRewardItemInfo)(zoneArenaRoundRewardItemInfo)).Id,
						MinCount = ((ZoneArenaRoundRewardItemInfo)(zoneArenaRoundRewardItemInfo)).MinCount
					};
					if (((ZoneArenaRoundRewardItemInfo)(zoneArenaRoundRewardItemInfo)).MaxCount <= ((ZoneArenaRoundRewardItemInfo)(zoneArenaRoundRewardItemInfo)).MinCount)
					{
						reference2 = ref item;
						list2 = list3;
						num = 7;
					}
					else
					{
						reference2 = ref item;
						list2 = list3;
						num = 1;
					}
					break;
				}
				case 1:
					{
						list = list2;
						reference = ref reference2;
						num2 = ((ZoneArenaRoundRewardItemInfo)(zoneArenaRoundRewardItemInfo)).MaxCount;
						goto IL_0196;
					}
					IL_0054:
					num = 5;
					break;
					IL_0196:
					maxCount = num2;
					reference3 = ref reference;
					list6 = list;
					num = 0;
					break;
					IL_00e2:
					num = 4;
					break;
				}
			}
		}

		protected override void OnEventGiveUpAction()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30062), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			string text = Lang.GetText((302106), (((byte)(0))) != 0);
			Action<MessageBoxCallbackData> action = (MessageBoxCallbackData data) =>
			{
				int num5 = 1;
				PVPArenaComponent pVPArenaComponent = default;
				while (true)
				{
					switch (num5)
					{
					case 4:
						num5 = (((PVPTreasureChestPanel)(this)).IsNoRewardMode() ? 3 : 2);
						break;
					case 0:
						pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
						if (pVPArenaComponent == null)
						{
							return;
						}
						num5 = 4;
						break;
					case 3:
						((ETTask)(((PVPTreasureChestPanel)(this)).LeaveNoRewardByGiveUpAsync((PVPArenaComponent)(pVPArenaComponent)))).Coroutine();
						return;
					default:
						if (data.style != (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return;
						}
						num5 = 0;
						break;
					case 2:
						((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).OnGiveUp())).Coroutine();
						((PVPTreasureChestPanel)(this)).RefreshConfirmButton();
						return;
					}
				}
			};
			int num = 3;
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			string text2 = Lang.GetText((ExprUtility.Xor((-1970181086), (-1969885125))), (((byte)(0))) != 0);
			int num3 = 1;
			int num4 = 1;
			TraceRt.ViewEnter((479199042));
			UIHelper.ShowMessageBox((string)(text), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num), (MessageBoxType)(num2), (string)(text2), (string)("取 消"), (((byte)num3)) != 0, (BtnColor)(num4), (System.Action)(null));
			TraceRt.ViewExit();
		}

		private void OnBackAction()
		{
			((ETTask)(((PVPTreasureChestPanel)(this)).OnBackAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnBackAsync>d__105))]
		private unsafe ETTask OnBackAsync()
		{
			<OnBackAsync>d__105 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCoreBoxAction>d__106))]
		private unsafe ETTask OnCoreBoxAction()
		{
			<OnCoreBoxAction>d__106 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenHubAsync>d__107))]
		public unsafe static ETTask OpenHubAsync()
		{
			<OpenHubAsync>d__107 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenPvpShopAsync>d__108))]
		public unsafe static ETTask OpenPvpShopAsync()
		{
			<OpenPvpShopAsync>d__108 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool HasPvpBoard(PVPArenaComponent arena)
		{
			int num;
			if (arena != null)
			{
				num = 2;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0098;
			IL_0008:
			TeamSaveData teamSaveData2 = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (teamSaveData2.boardList.Count == 0)
					{
						goto IL_0035;
					}
					num = 4;
					continue;
				case 0:
					if (obj3 != null)
					{
						num = 3;
						continue;
					}
					goto IL_0035;
				case 5:
					teamSaveData2 = (TeamSaveData)obj2;
					obj3 = teamSaveData2?.boardList;
					num = 0;
					continue;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					{
						TeamSaveData teamSaveData = teamSaveData2;
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((PVPArenaComponent)(arena)).TeamExtraBuildData;
						TraceRt.ViewEnter((130441316));
						BoardData boardData = ((TeamSaveData)(teamSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(null));
						TraceRt.ViewExit();
						return boardData != null;
					}
					IL_0035:
					num = 1;
					continue;
				}
				break;
			}
			obj = ((PVPArenaComponent)(arena)).TeamSaveData;
			goto IL_0098;
			IL_0098:
			obj2 = obj;
			num = 5;
			goto IL_0008;
		}

		private void OnConfirm()
		{
			((ETTask)(((PVPTreasureChestPanel)(this)).OnConfirmAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnConfirmAsync>d__111))]
		private unsafe ETTask OnConfirmAsync()
		{
			<OnConfirmAsync>d__111 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterMainEntranceAsync>d__112))]
		private unsafe ETTask EnterMainEntranceAsync()
		{
			<EnterMainEntranceAsync>d__112 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
