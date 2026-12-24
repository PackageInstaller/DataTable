namespace VGame.YIUI.TeamAdjustment
{
	[PanelEvent]
	public sealed class TeamAdjustmentPanel : TeamAdjustmentPanelBase, IYIUIOpen, IYIUIOpen<System.Action>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <<RequestAndStartBattle>b__86_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 3:
							((TeamAdjustmentPanel)(teamAdjustmentPanel)).OnClickStartBattleBtn();
							goto end_IL_0037;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						default:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						num2 = 4;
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
			public static readonly <>c <>9 = new <>c();

			public static UnityAction<DragItem> <>9__110_3;

			internal void <SetInfo>b__110_3(DragItem DragItem)
			{
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30073), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass110_0
		{
			public (cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays) restriction;

			internal bool <SetInfo>b__0((int ConfigId, int StyleId, int ChessId, int? RestrictedDays) member)
			{
				return ((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((member.ConfigId)))).IpId == restriction.IP;
			}

			internal bool <SetInfo>b__1((int ConfigId, int StyleId) member)
			{
				return ((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((member.ConfigId)))).IpId == restriction.IP;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass110_1
		{
			public int chessID;

			public TeamAdjustmentPanel <>4__this;

			internal void <SetInfo>b__2()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num4 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessID)))).DefaultLevel)).BaseInfo)).CharacterID;
						num = (((VGame.Battle.Model.TeamExtraBuildData)(<>4__this.extraData)).IsCharacterForceOnStage((num4)) ? 0 : 1);
						break;
					}
					case 0:
					{
						int num2 = 0;
						int num3 = ExprUtility.Multiply((-1691519837), (0));
						TraceRt.ViewEnter((168180941));
						UIHelper.ShowTips((string)("当前角色强制上场"), (TipsMode)(num2), (num3));
						TraceRt.ViewExit();
						return;
					}
					case 1:
						((TeamAdjustmentPanel)(<>4__this)).RemoveMemberFromBoard((chessID));
						return;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass110_2
		{
			public DragItemSlot dragItemSlot;

			public <>c__DisplayClass110_1 CS$<>8__locals1;

			internal void <SetInfo>b__4(DragItem Ditem)
			{
				((TeamAdjustmentPanel)(CS$<>8__locals1.<>4__this)).OnTeamMemberMoveInRange((DragItem)(Ditem), (DragItemSlot)(dragItemSlot));
			}

			internal void <SetInfo>b__5(DragItem Ditem)
			{
				((TeamAdjustmentPanel)(CS$<>8__locals1.<>4__this)).OnTeamMemberMoveInRange((DragItem)(Ditem), (DragItemSlot)(dragItemSlot));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass110_3
		{
			public int chessID;

			public TeamAdjustmentPanel <>4__this;

			internal void <SetInfo>b__6()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						int num3 = 0;
						int num4 = 0;
						TraceRt.ViewEnter((103999485));
						UIHelper.ShowTips((string)("当前角色不可上场"), (TipsMode)(num3), (num4));
						TraceRt.ViewExit();
						return;
					}
					default:
					{
						int num2 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessID)))).DefaultLevel)).BaseInfo)).CharacterID;
						num = ((!((VGame.Battle.Model.TeamExtraBuildData)(<>4__this.extraData)).IsCharacterCanOnStage((num2))) ? 0 : 1);
						break;
					}
					case 1:
						((TeamAdjustmentPanel)(<>4__this)).AddMemberToBoard((chessID));
						return;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseTips1>d__102 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							teamAdjustmentPanel.bShowTip1 = (byte)(0) != 0;
							eTTask = ((ETTask)(((Animator)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_TipsRectTransform)).GetComponent<Animator>())).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_TipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0037;
						default:
							if (!teamAdjustmentPanel.bShowTip1)
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!teamAdjustmentPanel.bShowTip1)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0037;
						}
						num2 = 0;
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
		private struct <CloseTips2>d__103 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (!teamAdjustmentPanel.bShowTip2)
							{
								break;
							}
							num2 = 3;
							continue;
						case 2:
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComR2TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						case 3:
							teamAdjustmentPanel.bShowTip2 = (byte)(0) != 0;
							eTTask = ((ETTask)(((Animator)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComR2TipsRectTransform)).GetComponent<Animator>())).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0197;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0197;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								if (!teamAdjustmentPanel.bShowTip2)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_0197:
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
		private struct <CloseTips3>d__104 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							teamAdjustmentPanel.bShowTip3 = (byte)(0) != 0;
							eTTask = ((ETTask)(((Animator)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComR3TipsRectTransform)).GetComponent<Animator>())).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a6;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (!teamAdjustmentPanel.bShowTip3)
							{
								num2 = 3;
								continue;
							}
							break;
						default:
							if (teamAdjustmentPanel.bShowTip3)
							{
								num2 = 5;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a6;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComR3TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_01a6:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmLabelAsync>d__117 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private TeamSaveData <saveData>5__2;

			private int <viewVersion>5__3;

			private string <labelStr>5__4;

			private string[] <labels>5__5;

			private bool <saveLabelOnly>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = 1;
					ETTask<string> eTTask = default;
					ETTask<bool> eTTask2 = default;
					string text = default;
					ref <ConfirmLabelAsync>d__117 reference = default;
					string[] array = default;
					ref <ConfirmLabelAsync>d__117 reference3 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (teamAdjustmentPanel.teamId == 0)
							{
								goto end_IL_0032;
							}
							num2 = 4;
							continue;
						case 2:
							if (<saveData>5__2 != null)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0032;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 4:
							<viewVersion>5__3 = teamAdjustmentPanel.labelViewVersion;
							<labelStr>5__4 = ((TMP_InputField)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComInput_LabelTMP_InputField)).text;
							teamAdjustmentPanel.labelConfirmPending = (byte)(1) != 0;
							break;
						case 0:
							<saveData>5__2 = teamAdjustmentPanel.curSaveData;
							if (teamAdjustmentPanel.labelConfirmPending)
							{
								goto end_IL_0032;
							}
							num2 = 2;
							continue;
						}
						try
						{
							num2 = ((num != 0) ? 7 : 2);
							while (true)
							{
								ref <ConfirmLabelAsync>d__117 reference2;
								string[] array2;
								switch (num2)
								{
								case 15:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 5:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02bd;
								case 13:
									if (text != <labelStr>5__4)
									{
										num2 = 22;
										continue;
									}
									goto IL_0219;
								case 8:
									num2 = (string.IsNullOrEmpty(text) ? 0 : 13);
									continue;
								case 9:
									reference.<labels>5__5 = array;
									<saveLabelOnly>5__6 = <saveData>5__2.dataSource == (ESaveDataSource)2;
									if (<saveLabelOnly>5__6)
									{
										num2 = 21;
										continue;
									}
									goto IL_03ab;
								case 20:
									eTTask = ((ETTask<string>)(TextUtils.SensitiveWordFilter((string)(<labelStr>5__4), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
									if (!((ETTask<string>)(eTTask)).IsCompleted)
									{
										num2 = 15;
										continue;
									}
									goto IL_03b7;
								case 1:
									reference2 = ref reference3;
									array2 = new string[1];
									array2[0] = <labelStr>5__4;
									goto IL_05f3;
								case 19:
									if (((ETTask<bool>)(eTTask2)).GetResult())
									{
										num2 = 14;
										continue;
									}
									break;
								case 10:
									((TeamAdjustmentPanel)(teamAdjustmentPanel)).ApplyWorkingTeam((EBattleTeamApply)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
									goto IL_02c9;
								case 12:
									if (!string.IsNullOrEmpty(<labelStr>5__4))
									{
										reference3 = ref this;
										num2 = 1;
									}
									else
									{
										reference3 = ref this;
										num2 = 4;
									}
									continue;
								case 2:
									eTTask = (ETTask<string>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03b7;
								case 0:
									Log.LogWarning((string)("[TeamAdjustment] 队伍标签敏感词过滤未完成"));
									break;
								case 14:
									if (!((TeamAdjustmentPanel)(teamAdjustmentPanel)).IsLabelEditCurrent((<viewVersion>5__3), (TeamSaveData)(<saveData>5__2)))
									{
										break;
									}
									goto IL_03ab;
								case 6:
									teamAdjustmentPanel.teamTag = <labelStr>5__4;
									<saveData>5__2.labels.Clear();
									<saveData>5__2.labels.AddRange(<labels>5__5);
									num2 = (<saveLabelOnly>5__6 ? 10 : 17);
									continue;
								case 17:
									((TeamAdjustmentPanel)(teamAdjustmentPanel)).SaveWorkingTeam();
									goto IL_02c9;
								case 4:
									reference2 = ref reference3;
									array2 = Array.Empty<string>();
									goto IL_05f3;
								case 21:
									eTTask2 = ((ETTask<bool>)(((TeamPresetComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>())).SendCellBoxTextInfoByNetwork((IReadOnlyCollection<string>)(<labels>5__5)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 16;
										continue;
									}
									goto IL_02bd;
								case 22:
								{
									string text2 = Lang.GetText((900015), (((byte)(0))) != 0);
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((ExprUtility.Xor((1825750137), (1981866687))));
									UIHelper.ShowTips((string)(text2), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									break;
								}
								case 16:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								default:
									num2 = ((num == (1)) ? 5 : 11);
									continue;
								case 3:
									text = ((ETTask<string>)(eTTask)).GetResult();
									if (((TeamAdjustmentPanel)(teamAdjustmentPanel)).IsLabelEditCurrent((<viewVersion>5__3), (TeamSaveData)(<saveData>5__2)))
									{
										num2 = 8;
										continue;
									}
									break;
								case 11:
									((TeamAdjustmentPanel)(teamAdjustmentPanel)).SetLabelInputInteractable((((byte)(0))) != 0);
									if (!string.IsNullOrEmpty(<labelStr>5__4))
									{
										num2 = 20;
										continue;
									}
									goto IL_0219;
								case 18:
									{
										((TeamAdjustmentPanel)(teamAdjustmentPanel)).RefreshTeamTag();
										((TMP_InputField)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComInput_LabelTMP_InputField)).text = (string)("");
										((TeamAdjustmentPanel)(teamAdjustmentPanel)).CloseLabelInputView();
										<labels>5__5 = null;
										break;
									}
									IL_03b7:
									num2 = 3;
									continue;
									IL_0219:
									num2 = 12;
									continue;
									IL_03ab:
									num2 = 6;
									continue;
									IL_02bd:
									num2 = 19;
									continue;
									IL_02c9:
									num2 = 18;
									continue;
									IL_05f3:
									array = array2;
									reference = ref reference2;
									num2 = 9;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((TeamAdjustmentPanel)(teamAdjustmentPanel)).SetLabelInputInteractable((((byte)(1))) != 0);
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									teamAdjustmentPanel.labelConfirmPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									if ((UnityEngine.Object)(teamAdjustmentPanel.OwnerGameObject) != (UnityEngine.Object)(null))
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
						end_IL_0032:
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
					<saveData>5__2 = null;
					<labelStr>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<saveData>5__2 = null;
				<labelStr>5__4 = null;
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
		private struct <HideBackBtn>d__72 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (!teamAdjustmentPanel.bShowBackBtn)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 4:
							((GameObject)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_UIItem_BattleBackBtn.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0037;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						default:
							teamAdjustmentPanel.bShowBackBtn = (byte)(0) != 0;
							eTTask = ((ETTask)(((Btn_Battle_Back)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_UIItem_BattleBackBtn)).PlayHideAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_00b4;
						case 1:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_00b4:
							num2 = 2;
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
		private struct <HideLabelInputViewAsync>d__123 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIAnimationAdapter anim;

			public TeamAdjustmentPanel <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0097;
						case 3:
							if (version != teamAdjustmentPanel.labelViewVersion)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(anim)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0097;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComLabelInputViewRectTransform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							{
								((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComLabelInputViewRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0097:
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
		private struct <HideMid>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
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
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_BtmMidRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0037;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!teamAdjustmentPanel.bShowMid)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						default:
							teamAdjustmentPanel.bShowMid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_BtmMidAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						num2 = 0;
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
		private struct <HideRound>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							teamAdjustmentPanel.bShowRound = (byte)(0) != 0;
							eTTask = ((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_RoundNumAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ea;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_RoundNumRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								if (!teamAdjustmentPanel.bShowRound)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							IL_00ea:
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
		private struct <HidenDetail>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			public UnityAction callBack;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015f;
						default:
							teamAdjustmentPanel.bShowDetail = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_CoreViewAnimator)).gameObject)).activeSelf)
							{
								num2 = 0;
								break;
							}
							goto IL_00c1;
						case 4:
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_CoreViewAnimator)).gameObject)).SetActive((((byte)(0))) != 0);
							if (callBack != null)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						case 2:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_00c1;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							callBack();
							goto end_IL_0037;
						case 0:
							{
								((ETTask)(((TeamAdjustmentPanel)(teamAdjustmentPanel)).HideMid())).Coroutine();
								((ETTask)(((TeamAdjustmentPanel)(teamAdjustmentPanel)).HideBackBtn())).Coroutine();
								((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								eTTask = ((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_CoreViewAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_015f;
							}
							IL_00c1:
							num2 = 4;
							break;
							IL_015f:
							num2 = 2;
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
		private struct <HidenInfo>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			public UnityAction callBack;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_ContentViewAnimator)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (callBack != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013f;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						default:
							teamAdjustmentPanel.bShowInfo = (byte)(0) != 0;
							if (((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_ContentViewAnimator)).gameObject)).activeSelf)
							{
								num2 = 2;
								continue;
							}
							break;
						case 1:
							callBack();
							goto end_IL_0037;
						case 2:
							{
								((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								eTTask = ((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_ContentViewAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("pnl_ContentView_Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_013f;
							}
							IL_013f:
							num2 = 0;
							continue;
						}
						num2 = 4;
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
		private struct <HidenTeamMemberPanel>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			public UnityAction callBack;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num2 = ((num3 >= ((Transform)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComTeamListRectTransform)).childCount) ? 9 : 4);
							break;
						case 2:
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_TeamMemberSelectAnimator)).gameObject)).SetActive((((byte)(0))) != 0);
							if (callBack != null)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						case 4:
							((ETTask)(((Animator)(((UnityEngine.Component)(((Transform)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComTeamListRectTransform)).GetChild((num3)))).GetComponent<Animator>())).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Item_MemberList_Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_00d7;
						case 9:
							eTTask = ((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_TeamMemberSelectAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("pnl_ContentView_Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_023e;
						case 5:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0171;
						case 8:
							callBack();
							goto end_IL_0037;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							teamAdjustmentPanel.bShowTeamMember = (byte)(0) != 0;
							if (((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_TeamMemberSelectAnimator)).gameObject)).activeSelf)
							{
								num2 = 6;
								break;
							}
							goto IL_0171;
						case 6:
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00d7;
						case 3:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_023e;
							}
							IL_0171:
							num2 = 2;
							break;
							IL_023e:
							num2 = 5;
							break;
							IL_00d7:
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
		private struct <OnCloseTween>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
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
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						default:
							if (!teamAdjustmentPanel.bInClose)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0034;
						case 2:
							{
								eTTask = ((ETTask)(((TeamAdjustmentPanel)(teamAdjustmentPanel)).<>n__0())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_00d7;
							}
							IL_00d7:
							num2 = 3;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							teamAdjustmentPanel.saveBound = (byte)(0) != 0;
							((TeamAdjustmentPanel)(teamAdjustmentPanel)).SetInfo();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a8;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a8:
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
		private struct <OnOpen>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			public System.Action p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0104;
						default:
							teamAdjustmentPanel.saveBound = (byte)(0) != 0;
							((TeamAdjustmentPanel)(teamAdjustmentPanel)).SetInfo();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0104;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								teamAdjustmentPanel.closeCallback = p1;
								flag = (byte)(1) != 0;
								break;
							}
							IL_0104:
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
		private struct <PlayCloseTween>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0072;
						default:
							teamAdjustmentPanel.bInClose = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).PlayClosePanelTween((string)("TeamAdjustmentPanel")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0072;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(teamAdjustmentPanel.OwnerGameObject)).SetActive((((byte)(0))) != 0);
								teamAdjustmentPanel.bInClose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0072:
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
		private struct <RequestAndStartBattle>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel CS$<>8__locals2 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 0 : 2);
							continue;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f4;
						case 2:
						{
							PopupData popupData = new PopupData
							{
								Title = Lang.GetText((300896), (((byte)(0))) != 0),
								ContentText = Lang.GetText((300897), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
								Style = (MessageBoxStyle)7,
								OkLabel = Lang.GetText((300898), (((byte)(0))) != 0),
								CancelLabel = Lang.GetText((300899), (((byte)(0))) != 0),
								PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
								Callback = [AsyncStateMachine(typeof(<<RequestAndStartBattle>b__86_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
								{
									<<RequestAndStartBattle>b__86_0>d obj = default;
									obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj.<>4__this = CS$<>8__locals2;
									obj.style = style;
									obj.closeAction = closeAction;
									obj.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
								}
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((421264173), (-1133303902))));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							break;
						}
						default:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).StartPveFightAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f4;
						case 0:
							{
								((TeamAdjustmentPanel)(CS$<>8__locals2)).CloseAndStartBattle();
								break;
							}
							IL_00f4:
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
		private struct <ShowBackBtn>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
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
							goto IL_005c;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							teamAdjustmentPanel.bShowBackBtn = (byte)(1) != 0;
							((GameObject)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_UIItem_BattleBackBtn.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Btn_Battle_Back)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_UIItem_BattleBackBtn)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_005c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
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
		private struct <ShowMid>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						teamAdjustmentPanel.bShowMid = (byte)(1) != 0;
						((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_BtmMidRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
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
		private struct <ShowRound>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0153;
						default:
							teamAdjustmentPanel.bShowRound = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_RoundNumRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_RoundNumAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0153;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0153:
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
		private struct <TriggerPreBattleGuide>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamAdjustmentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamAdjustmentPanel teamAdjustmentPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
							{
								Type = (EGuideTriggerType)(4),
								Args = GuideTriggerArgs.ForGuideNotify((7000008), (0))
							};
							TraceRt.ViewEnter((ExprUtility.Xor((-50668494), (-126079301))));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(teamAdjustmentPanel)).u_ComPnl_ContentViewAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_pnl_ContentView"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007d;
						}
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
							IL_007d:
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

		public EPreBattleState UIState;

		private string teamTag = string.Empty;

		private bool labelConfirmPending;

		private int labelViewVersion;

		private const int TextSensitiveWord = 900015;

		private const int UnknownExplosiveIntelText = 600012;

		private const int TextMatchStartCountdown = 201042;

		private const int TextStartFightFailedTitle = 300896;

		private const int TextStartFightFailedContent = 300897;

		private const int TextStartFightFailedConfirm = 300898;

		private const int TextStartFightFailedCancel = 300899;

		public bool bR3IsShow;

		public bool bShowTeamMember;

		public bool bShowInfo;

		public bool bShowDetail;

		protected TeamSaveData curSaveData;

		protected VGame.Battle.Model.TeamExtraBuildData extraData;

		protected List<ChessBoardData> backUpChessData = new List<ChessBoardData>();

		protected BattleBuildConf backUpBattleConf = new BattleBuildConf();

		protected int boardIdx;

		protected Dictionary<int, int> teamMemberDic = new Dictionary<int, int>();

		protected bool bInClose;

		protected int teamId;

		private bool saveBound;

		private int stageCount;

		protected System.Action closeCallback;

		protected bool bNeedGuide;

		protected int guideStage;

		protected int guideTextIdx;

		protected int[] guideTextIDList1;

		protected int finalGuideTextID;

		protected FP guideVolumeTime;

		private const int Play_ui_battle_move_member_drag = 30073;

		private const int Play_ui_battle_common_twinkle_single = 30070;

		private const int Play_ui_battle_common_twinkle_twice = 30071;

		private const int Play_ui_battle_pre_enter = 30162;

		private const int Play_ui_battle_pre_exit = 30163;

		private const int Play_object_battle_round_appear = 30207;

		private int _pvpCountDownId;

		private bool bShowRound;

		private bool bShowMid;

		private bool bShowBackBtn;

		private bool bShowTip1;

		private bool bShowTip2;

		private bool bShowTip3;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BasePanel)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CoreBox_Features_1.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CoreBox_2.prefab");
		}

		protected override void Initialize()
		{
			int num = 1;
			int num2 = default;
			string text = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			CDungeonConf cDungeonConf = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((TeamAdjustmentPanel)(this)).TeamInputKey((EInputKey)(0x766C37C8 ^ 1986803335));
					((TeamAdjustmentPanel)(this)).PreBattleUIStateChange((EPreBattleState)(3), (((byte)(1))) != 0);
					((Behaviour)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_StartBattleUIButton)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					num2 = ((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).GetMatchLeftDay();
					if (num2 <= 0)
					{
						if (num2 != 0)
						{
							text = string.Empty;
							goto IL_00f9;
						}
						num = 8;
						break;
					}
					num = 4;
					break;
				case 11:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_PreBattleUIStateChange>)(new Action<Evt_PreBattleUIStateChange>(OnPreBattleUIStateChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 7;
				case 2:
					cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((((BattleWorldSnapshot)(battleWorldSnapshot2)).BattleId));
					if (cDungeonConf != null)
					{
						num = 0;
						break;
					}
					goto IL_0722;
				case 12:
				{
					string text2 = text;
					((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).SetText((string)(text2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_040e;
				}
				case 4:
					text = YIUIL10N.GetText((201042), (num2));
					goto IL_00f9;
				case 10:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<Evt_UIEvent>)(new Action<Evt_UIEvent>(OnUIEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnTeamRebuild)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<Evt_PVPCountDownUpdate>)(new Action<Evt_PVPCountDownUpdate>(OnPVPCountDownUpdate)), (((byte)(0))) != 0);
					bNeedGuide = (byte)(0) != 0;
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover0Button)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover1Button)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover2Button)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover3Button)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((33914894));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						num = 2;
						break;
					}
					goto IL_0722;
				}
				case 8:
					text = "0天";
					goto IL_00f9;
				case 3:
					bNeedGuide = (byte)(1) != 0;
					((TeamAdjustmentPanel)(this)).SetGuideStage((1));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover1Button)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickGuideCover1)));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover3Button)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickGuideCover3)));
					goto IL_0722;
				case 9:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_RoundNumRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_BtmMidRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_ConfirmUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLabelConfirm)));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_CancelUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLabelCancel)));
					((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonSmallBase)(((TeamAdjustmentPanelBase)(this)).u_UIBtn_Reset)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickResetTeamBtn)));
					((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonBigBase)(((TeamAdjustmentPanelBase)(this)).u_UIBtn_SaveTeam)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickSaveTeamBtn)));
					((Item_PreBattleTeamTag)(((TeamAdjustmentPanelBase)(this)).u_UIItem_PreBattleTeamTag)).SetClickAction((System.Action)(new System.Action(EditTeamTag)));
					((UnityEvent<string>)(((TMP_InputField)(((TeamAdjustmentPanelBase)(this)).u_ComInput_LabelTMP_InputField)).onValueChanged)).AddListener((UnityAction<string>)(new UnityAction<string>(OnLabelInputChange)));
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_TeamMemberSelectAnimator)).gameObject)).SetActive((((byte)(0))) != 0);
					((Btn_Battle_Function)(((TeamAdjustmentPanelBase)(this)).u_UIBtn_QueueEdit)).SetClickAction((UnityAction)(new UnityAction(OnClickQueueEditBtn)));
					((PreBattleViewComponent)(((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).GetComponent<PreBattleViewComponent>())).InitPos();
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UIButton)(((TeamAdjustmentPanelBase)(this)).u_ComTipCoverButton)).OnClickEvent += (Action<BaseEventData>)(new Action<BaseEventData>(OnClickTipsCover));
					((Item_PreStrategy_2)(((TeamAdjustmentPanelBase)(this)).u_UITactic1)).Init((UnityAction)(new UnityAction(OnClickEnemyInfoBtn)));
					((Item_PreStrategy_2)(((TeamAdjustmentPanelBase)(this)).u_UITactic2)).Init((UnityAction)(new UnityAction(OnClickEnemyInfoBtn)));
					((Item_PreStrategy_2)(((TeamAdjustmentPanelBase)(this)).u_UITactic3)).Init((UnityAction)(new UnityAction(OnClickEnemyInfoBtn)));
					((TeamAdjustmentPanel)(this)).SetInfo();
					if (((GameScene)(((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).Id)))).SceneType != (ESceneType)(4))
					{
						num = 5;
						break;
					}
					goto IL_040e;
				default:
				{
					bR3IsShow = (byte)(0) != 0;
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewAnimator)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewAnimator)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Btn_Battle_Function)(((TeamAdjustmentPanelBase)(this)).u_UIBtn_CoreEdit)).SetClickAction((UnityAction)(new UnityAction(OnClickOpenBoard)));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_1Button)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTeam1)));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_2Button)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTeam2)));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_3Button)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTeam3)));
					((Btn_Battle_Back)(((TeamAdjustmentPanelBase)(this)).u_UIItem_BattleBackBtn)).SetClickBack((System.Action)(new System.Action(OnClickBackBtn)));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_nextUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickComfirmBtn)));
					((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_StartBattleUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickStartBattleBtn)));
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 7;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 11;
					}
					break;
				}
				case 7:
					num = 9;
					break;
				case 0:
					if (((CDungeonConf)(cDungeonConf)).Type == (EDungeonType)(4))
					{
						num = 3;
						break;
					}
					goto IL_0722;
				case 6:
					{
						((Btn_Battle_Function)(((TeamAdjustmentPanelBase)(this)).u_UIBtn_TacticalAdjust)).SetClickAction((UnityAction)(new UnityAction(OnClickEnemyInfoBtn)));
						return;
					}
					IL_00f9:
					num = 12;
					break;
					IL_0722:
					num = 6;
					break;
					IL_040e:
					num = 10;
					break;
				}
			}
		}

		protected override void Start()
		{
			int num = 1;
			Scene scene2 = default;
			object obj3 = default;
			object obj = default;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				default:
				{
					Scene scene = BattleViewActor.Scene;
					if (scene == null)
					{
						scene2 = scene;
						num = 3;
					}
					else
					{
						scene2 = scene;
						num = 7;
					}
					break;
				}
				case 6:
					return;
				case 9:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						num = 8;
					}
					else
					{
						obj = obj2;
						num = 0;
					}
					break;
				}
				case 4:
				{
					GameObject gameObject4 = ((GameObject)(gameObject3)).gameObject;
					if ((object)gameObject4 == null)
					{
						gameObject = gameObject4;
						num = 2;
					}
					else
					{
						gameObject = gameObject4;
						num = 5;
					}
					break;
				}
				case 8:
					return;
				case 7:
					obj4 = ((Entity)(scene2)).GetComponent<TerrainViewComponent>();
					goto IL_00ac;
				case 3:
					obj4 = null;
					goto IL_00ac;
				case 2:
					return;
				case 0:
				{
					GameObject gameObject2 = ((TerrainViewComponent)(obj)).TerrainRoot;
					if ((object)gameObject2 == null)
					{
						gameObject3 = gameObject2;
						num = 6;
					}
					else
					{
						gameObject3 = gameObject2;
						num = 4;
					}
					break;
				}
				case 5:
					{
						((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_00ac:
					obj3 = obj4;
					num = 9;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			bool flag = ((PVPArenaComponent)(((Entity)(YIUIComponent.ClientScene)).PVPArenaComp())).IsPVPBattle();
			((Selectable)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_StartBattleUIButton)).interactable = ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
		}

		protected override void OnDisable()
		{
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_StartBattleUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PreBattleUIStateChange>)(new Action<Evt_PreBattleUIStateChange>(OnPreBattleUIStateChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UIEvent>)(new Action<Evt_UIEvent>(OnUIEvent)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnTeamRebuild)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PVPCountDownUpdate>)(new Action<Evt_PVPCountDownUpdate>(OnPVPCountDownUpdate)));
					((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					if (_pvpCountDownId != -1)
					{
						break;
					}
					return;
				}
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_pvpCountDownId));
					_pvpCountDownId = -1;
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__45))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__46))]
		public unsafe ETTask<bool> OnOpen(System.Action p1)
		{
			<OnOpen>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnClickEnemyInfoBtn()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_OpenBattleTeamEditor evt_OpenBattleTeamEditor = new Evt_OpenBattleTeamEditor
			{
				bInStory = ((byte)(1) != 0)
			};
			TraceRt.ViewEnter((0x6858977C ^ 1999196863));
			((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_OpenBattleTeamEditor));
			TraceRt.ViewExit();
		}

		public unsafe void OnClickGuideCover1()
		{
			bool flag = default;
						goto __obf_state_182_default;
			__obf_state_182_0:
				guideTextIdx += 1;
				return;
			__obf_state_182_2:
				((TeamAdjustmentPanel)(this)).ShowPostProcess();
				goto IL_004b;
			__obf_state_182_default:
				{
					int num2 = guideTextIDList1[guideTextIdx];
					TraceRt.ViewEnter((ExprUtility.Multiply((159987611), (-371332189))));
					UIHelper.ShowGuideLevelMessagePopup((num2), (System.Action)(null));
					TraceRt.ViewExit();
					((IList<bool>)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAR0TeamTipsEffect)).TryGet((guideTextIdx), out flag);
					if (flag)
					{
						goto __obf_state_182_2;
					}
					goto IL_004b;
				}
			__obf_state_182_3:
				{
					if (guideTextIdx + (1) < guideTextIDList1.Length)
					{
						goto __obf_state_182_0;
					}
					return;
				}
			IL_004b:
				goto __obf_state_182_3;


		}

		public void OnClickGuideCover3()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = finalGuideTextID;
					TraceRt.ViewEnter((354966014));
					UIHelper.ShowGuideLevelMessagePopup((num2), (System.Action)(null));
					TraceRt.ViewExit();
					if (((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAR0StartTipsEffect)
					{
						break;
					}
					return;
				}
				case 1:
					((TeamAdjustmentPanel)(this)).ShowPostProcess();
					return;
				}
				num = 1;
			}
		}

		public void ShowPostProcess()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
			{
				Duration = guideVolumeTime,
				PathType = (VolumeAssetPathType)3
			};
			TraceRt.ViewEnter((479138024));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowPostProcess));
			TraceRt.ViewExit();
		}

		public void SetGuideStage(int newStage)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover0Button)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover3Button)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover2Button)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 5:
				{
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover0Button)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover1Button)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover2Button)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover3Button)).gameObject)).SetActive((((byte)(0))) != 0);
					guideStage = newStage;
					int num2 = guideStage;
					switch (ExprUtility.Subtract((num2), (1)))
					{
					case 1:
						num = 2;
						break;
					default:
						return;
					case 3:
						num = 4;
						break;
					case 2:
						num = 0;
						break;
					case 0:
						num = 3;
						break;
					}
					break;
				}
				case 3:
					guideTextIdx = ExprUtility.Multiply((-1691519837), (0));
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComGuideCover1Button)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 6:
					if (newStage > guideStage)
					{
						num = 5;
						break;
					}
					return;
				default:
					if (guideStage != newStage)
					{
						num = 6;
						break;
					}
					return;
				}
			}
		}

		public void OnPreBattleUIStateChange(Evt_PreBattleUIStateChange argv)
		{
			((TeamAdjustmentPanel)(this)).PreBattleUIStateChange((EPreBattleState)((int)argv.state), (((byte)(0))) != 0);
		}

		public void PreBattleUIStateChange(EPreBattleState state, bool bFirstOpen = false)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 9:
					((TeamAdjustmentPanel)(this)).SetState2((EInputKey)(100));
					goto IL_013f;
				case 1:
					if (UIState != (EPreBattleState)(1))
					{
						num = 2;
						break;
					}
					goto IL_016f;
				case 4:
					((TeamAdjustmentPanel)(this)).SetInitState();
					goto IL_013f;
				case 3:
					((TeamAdjustmentPanel)(this)).SetInitState();
					goto IL_013f;
				case 0:
					((TeamAdjustmentPanel)(this)).SetState3((EInputKey)(100));
					goto IL_013f;
				case 11:
					((ETTask)(((TeamAdjustmentPanel)(this)).HideRound())).Coroutine();
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					goto IL_013f;
				case 2:
					if (UIState != EPreBattleState.Init)
					{
						num = 8;
						break;
					}
					goto IL_016f;
				default:
					if (UIState != state)
					{
						switch (state)
						{
						case EPreBattleState.InfoView:
							num = 1;
							goto end_IL_0007;
						case EPreBattleState.DetailView:
							num = (bFirstOpen ? 6 : 0);
							goto end_IL_0007;
						case EPreBattleState.CharacterView:
							num = 10;
							goto end_IL_0007;
						case EPreBattleState.Init:
							num = 3;
							goto end_IL_0007;
						case EPreBattleState.Fight:
							num = 11;
							goto end_IL_0007;
						case EPreBattleState.End:
							num = 4;
							goto end_IL_0007;
						case EPreBattleState.OnlyRound:
							num = 7;
							goto end_IL_0007;
						}
						goto IL_013f;
					}
					return;
				case 7:
					((TeamAdjustmentPanel)(this)).SetInitState();
					goto IL_013f;
				case 8:
					((TeamAdjustmentPanel)(this)).SetState2((EInputKey)(103));
					goto IL_013f;
				case 6:
					((TeamAdjustmentPanel)(this)).SetState3((EInputKey)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_013f;
				case 10:
					((TeamAdjustmentPanel)(this)).PlayCloseTween();
					goto IL_013f;
				case 12:
					{
						UIState = state;
						return;
					}
					IL_016f:
					num = 9;
					break;
					IL_013f:
					num = 12;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayCloseTween>d__54))]
		public unsafe ETTask PlayCloseTween()
		{
			<PlayCloseTween>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__55))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ShowTeamMemberPanel()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (bShowTeamMember)
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_TeamMemberSelectAnimator)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void ShowInfo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewAnimator)).gameObject)).SetActive((((byte)(1))) != 0);
					Log.Info((string)(ZString.Format((string)("[TeamAdjustment] ShowInfo state={0} teamId={1} panelActive={2} infoActive={3}"), (EPreBattleState)((int)UIState), (teamId), ((((GameObject)(OwnerGameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0, ((((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewAnimator)).gameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0)));
					((ETTask)(((TeamAdjustmentPanel)(this)).TriggerPreBattleGuide())).Coroutine();
					return;
				}
				if (bShowInfo)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<TriggerPreBattleGuide>d__58))]
		private unsafe ETTask TriggerPreBattleGuide()
		{
			<TriggerPreBattleGuide>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ShowDetail()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (bShowDetail)
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((TeamAdjustmentPanelBase)(this)).u_UIItem_BattleBackBtn.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((TeamAdjustmentPanel)(this)).ShowMid())).Coroutine();
					((ETTask)(((TeamAdjustmentPanel)(this)).ShowBackBtn())).Coroutine();
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewAnimator)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<HidenTeamMemberPanel>d__60))]
		public unsafe ETTask HidenTeamMemberPanel(UnityAction callBack = null)
		{
			<HidenTeamMemberPanel>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.callBack = callBack;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HidenInfo>d__61))]
		public unsafe ETTask HidenInfo(UnityAction callBack = null)
		{
			<HidenInfo>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.callBack = callBack;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HidenDetail>d__62))]
		public unsafe ETTask HidenDetail(UnityAction callBack = null)
		{
			<HidenDetail>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.callBack = callBack;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetInitState()
		{
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((ETTask)(((TeamAdjustmentPanel)(this)).HideRound())).Coroutine();
			((ETTask)(((TeamAdjustmentPanel)(this)).HidenInfo((UnityAction)(null)))).Coroutine();
			((ETTask)(((TeamAdjustmentPanel)(this)).HidenDetail((UnityAction)(null)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowRound>d__67))]
		public unsafe ETTask ShowRound()
		{
			<ShowRound>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideRound>d__68))]
		public unsafe ETTask HideRound()
		{
			<HideRound>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowMid>d__69))]
		public unsafe ETTask ShowMid()
		{
			<ShowMid>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideMid>d__70))]
		public unsafe ETTask HideMid()
		{
			<HideMid>d__70 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowBackBtn>d__71))]
		public unsafe ETTask ShowBackBtn()
		{
			<ShowBackBtn>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideBackBtn>d__72))]
		public unsafe ETTask HideBackBtn()
		{
			<HideBackBtn>d__72 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetState1()
		{
			((ETTask)(((TeamAdjustmentPanel)(this)).ShowRound())).Coroutine();
			((ETTask)(((TeamAdjustmentPanel)(this)).HidenInfo((UnityAction)(null)))).Coroutine();
			((ETTask)(((TeamAdjustmentPanel)(this)).HidenDetail((UnityAction)(null)))).Coroutine();
		}

		private Scene BattleScene()
		{
			return ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
		}

		private void ApplyWorkingTeam(EBattleTeamApply flags)
		{
						goto __obf_state_183_default;
			__obf_state_183_0:
				if (curSaveData != null)
				{
					goto __obf_state_183_1;
				}
				return;
			__obf_state_183_default:
				if (teamId == 0)
				{
					return;
				}
				goto __obf_state_183_0;
			__obf_state_183_1:
				BattleLineupGate.ApplyTeamData((Scene)(((TeamAdjustmentPanel)(this)).BattleScene()), (teamId), (TeamSaveData)(curSaveData), (EBattleTeamApply)(((byte)flags)));
				return;


		}

		private void SaveWorkingTeam()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (curSaveData == null)
					{
						return;
					}
					break;
				case 1:
				{
					TeamSaveData teamSaveData = curSaveData;
					TraceRt.ViewEnter((460816213));
					((TeamSaveData)(teamSaveData)).SaveData();
					TraceRt.ViewExit();
					((TeamAdjustmentPanel)(this)).ApplyWorkingTeam((EBattleTeamApply)(((byte)(1))));
					return;
				}
				}
				num = 1;
			}
		}

		public void TeamInputKey(EInputKey key)
		{
						goto __obf_state_184_default;
			__obf_state_184_default:
				if (teamId == 0)
				{
					goto __obf_state_184_1;
				}
				goto IL_0050;
			__obf_state_184_2:
				if (teamId != 0)
				{
					goto __obf_state_184_3;
				}
				return;
			__obf_state_184_1:
				((TeamAdjustmentPanel)(this)).TryResolveTeamId((EInputKey)((int)key));
				goto IL_0050;
			__obf_state_184_3:
				{
					Scene scene = ((TeamAdjustmentPanel)(this)).BattleScene();
					int num2 = teamId;
					int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					TraceRt.ViewEnter((ExprUtility.Xor((938587682), (1054371899))));
					BattleAPI.SetInputValue((Scene)(scene), (num2), (EInputKey)((int)key), (((byte)num3)) != 0, (((byte)num4)) != 0);
					TraceRt.ViewExit();
					return;
				}
			IL_0050:
				goto __obf_state_184_2;


		}

		private void TryResolveTeamId(EInputKey key)
		{
			int num = 1;
			object obj2 = default;
			int num4 = default;
			object obj4 = default;
			Scene scene = default;
			object obj6 = default;
			int num7 = default;
			object obj8 = default;
			long? num9 = default;
			int num11 = default;
			object obj10 = default;
			int num13 = default;
			object obj19 = default;
			int num29 = default;
			object obj24 = default;
			int num34 = default;
			long? num36 = default;
			BattleExecutionContext battleExecutionContext = default;
			int num24 = default;
			int num22 = default;
			long? num20 = default;
			int num18 = default;
			object obj14 = default;
			object obj12 = default;
			int num16 = default;
			object obj11 = default;
			object obj25 = default;
			int num40 = default;
			long? num39 = default;
			int num38 = default;
			int num37 = default;
			bool? flag3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num15 = default;
			object obj22 = default;
			int num32 = default;
			object obj21 = default;
			long? num31 = default;
			int num30 = default;
			object obj20 = default;
			object obj16 = default;
			int num26 = default;
			object obj18 = default;
			long? num28 = default;
			while (true)
			{
				object obj;
				int num3;
				object obj3;
				long? num5;
				object obj5;
				int num6;
				object obj7;
				long? num8;
				int num10;
				string text;
				object obj9;
				int num12;
				string text2;
				object obj26;
				int num41;
				long? num42;
				object obj13;
				int num17;
				long? num19;
				int num21;
				int num23;
				bool? flag;
				int num14;
				switch (num)
				{
				case 14:
					obj = obj2;
					num3 = num4;
					obj3 = obj4;
					num5 = ((Entity)(scene)).Id;
					goto IL_03e6;
				case 19:
					obj5 = obj6;
					num6 = num7;
					obj7 = obj8;
					num8 = num9;
					num10 = num11;
					text = "Preview";
					goto IL_0426;
				case 11:
					obj9 = obj10;
					num12 = num13;
					text2 = "LocalTeamNotInSnapshot";
					goto IL_03b0;
				case 6:
					obj26 = obj19;
					num41 = num29;
					num42 = ((Entity)(scene)).Id;
					goto IL_032c;
				case 16:
				{
					object obj23 = obj24;
					int num33 = num34;
					long? num35 = num36;
					EPreBattleState uIState2 = UIState;
					bool flag2 = battleExecutionContext != null;
					if (battleExecutionContext == null)
					{
						num24 = (flag2 ? 1 : 0);
						num22 = (int)uIState2;
						num20 = num35;
						num18 = num33;
						obj14 = obj23;
						num = 18;
					}
					else
					{
						num24 = (flag2 ? 1 : 0);
						num22 = (int)uIState2;
						num20 = num35;
						num18 = num33;
						obj14 = obj23;
						num = 3;
					}
					break;
				}
				case 2:
					battleExecutionContext = BattleAPI.ExecutionContext((Scene)(scene));
					if (scene == null)
					{
						num29 = (int)key;
						obj19 = "[TeamAdjustment] 快照未就绪，按键丢弃 key={0} reason=SnapshotMissing sceneId={1} state={2} hasContext={3} workerActive={4}";
						num = 13;
					}
					else
					{
						num29 = (int)key;
						obj19 = "[TeamAdjustment] 快照未就绪，按键丢弃 key={0} reason=SnapshotMissing sceneId={1} state={2} hasContext={3} workerActive={4}";
						num = 6;
					}
					break;
				case 21:
				{
					object obj27 = obj12;
					int num43 = num16;
					object obj28 = obj11;
					if (scene == null)
					{
						obj4 = obj28;
						num4 = num43;
						obj2 = obj27;
						num = 5;
					}
					else
					{
						obj4 = obj28;
						num4 = num43;
						obj2 = obj27;
						num = 14;
					}
					break;
				}
				case 17:
					Log.Error((string)(ZString.Format((string)(obj25), (num40), (num39), (EPreBattleState)(num38), (((byte)num37)) != 0, (flag3))));
					return;
				default:
				{
					scene = ((TeamAdjustmentPanel)(this)).BattleScene();
					Scene scene2 = scene;
					TraceRt.ViewEnter((8962501));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot == null) ? 2 : 0);
					break;
				}
				case 7:
					num2 = num15;
					num = ((num2 < 0) ? 8 : 15);
					break;
				case 4:
					Log.Error((string)(ZString.Format((string)(obj22), (num32), (string)(obj21), (num31), (EPreBattleState)(num30), (string)(obj20), (((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence), (((BattleWorldSnapshot)(battleWorldSnapshot)).Tick), (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId), (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount))));
					return;
				case 13:
					obj26 = obj19;
					num41 = num29;
					num42 = null;
					goto IL_032c;
				case 18:
					obj13 = obj14;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					flag = null;
					goto IL_036a;
				case 8:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
					{
						num13 = (int)key;
						obj10 = "[TeamAdjustment] 快照未就绪，按键丢弃 key={0} reason={1} sceneId={2} state={3} source={4} sequence={5} tick={6} myTeamId={7} teamCount={8}";
						num = 11;
					}
					else
					{
						num13 = (int)key;
						obj10 = "[TeamAdjustment] 快照未就绪，按键丢弃 key={0} reason={1} sceneId={2} state={3} source={4} sequence={5} tick={6} myTeamId={7} teamCount={8}";
						num = 10;
					}
					break;
				case 20:
				{
					object obj15 = obj16;
					int num25 = num26;
					object obj17 = obj18;
					long? num27 = num28;
					EPreBattleState uIState = UIState;
					if (!BattleAPI.HasBattlePlayer((Scene)(scene)))
					{
						num11 = (int)uIState;
						num9 = num27;
						obj8 = obj17;
						num7 = num25;
						obj6 = obj15;
						num = 19;
					}
					else
					{
						num11 = (int)uIState;
						num9 = num27;
						obj8 = obj17;
						num7 = num25;
						obj6 = obj15;
						num = 12;
					}
					break;
				}
				case 3:
					obj13 = obj14;
					num17 = num18;
					num19 = num20;
					num21 = num22;
					num23 = num24;
					flag = ((BattleExecutionContext)(battleExecutionContext)).WorkerThreadActive;
					goto IL_036a;
				case 0:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
					{
						num14 = -1;
						goto IL_0382;
					}
					num = 9;
					break;
				case 9:
					num14 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					goto IL_0382;
				case 10:
					obj9 = obj10;
					num12 = num13;
					text2 = "LocalTeamMissing";
					goto IL_03b0;
				case 12:
					obj5 = obj6;
					num6 = num7;
					obj7 = obj8;
					num8 = num9;
					num10 = num11;
					text = "Battle";
					goto IL_0426;
				case 5:
					obj = obj2;
					num3 = num4;
					obj3 = obj4;
					num5 = null;
					goto IL_03e6;
				case 15:
					{
						teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).TeamId;
						return;
					}
					IL_0382:
					num15 = num14;
					num = 7;
					break;
					IL_03b0:
					obj11 = text2;
					num16 = num12;
					obj12 = obj9;
					num = 21;
					break;
					IL_0426:
					obj20 = text;
					num30 = num10;
					num31 = num8;
					obj21 = obj7;
					num32 = num6;
					obj22 = obj5;
					num = 4;
					break;
					IL_036a:
					flag3 = flag;
					num37 = num23;
					num38 = num21;
					num39 = num19;
					num40 = num17;
					obj25 = obj13;
					num = 17;
					break;
					IL_03e6:
					num28 = num5;
					obj18 = obj3;
					num26 = num3;
					obj16 = obj;
					num = 20;
					break;
					IL_032c:
					num36 = num42;
					num34 = num41;
					obj24 = obj26;
					num = 16;
					break;
				}
			}
		}

		public void SetState2(EInputKey ChangeKey = EInputKey.Atk1)
		{
			int num = 3;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Scene scene = ((TeamAdjustmentPanel)(this)).BattleScene();
					int num2 = teamId;
					int num3 = -1;
					TraceRt.ViewEnter((422869593));
					BattleAPI.SetViewForce((Scene)(scene), (num2), (num3));
					TraceRt.ViewExit();
					if (ChangeKey != EInputKey.None)
					{
						num = 1;
						break;
					}
					return;
				}
				case 4:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
					{
						stageType = (CommonState)ExprUtility.Add((2018297415), (-2018297411)),
						dungeonID = ((DungeonComponent)(dungeonComponent)).GetDungeonID(),
						signalState = (SignalStateType)ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((362653020));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_BattleAudio));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					((TeamAdjustmentPanel)(this)).ShowInfo();
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
					if (dungeonComponent != null)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					((TeamAdjustmentPanel)(this)).TeamInputKey((EInputKey)((int)ChangeKey));
					((TeamAdjustmentPanel)(this)).HidenDetail((UnityAction)(null));
					return;
				default:
					((ETTask)(((TeamAdjustmentPanel)(this)).HideRound())).Coroutine();
					bShowInfo = (byte)(1) != 0;
					num = ((UIState == (EPreBattleState)3) ? 0 : 2);
					break;
				}
			}
		}

		public void SetState3(EInputKey ChangeKey = EInputKey.Atk1)
		{
			int num = 0;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
					{
						stageType = (CommonState)5,
						dungeonID = ((DungeonComponent)(dungeonComponent)).GetDungeonID(),
						signalState = (SignalStateType)(0)
					};
					TraceRt.ViewEnter((420570253));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_BattleAudio));
					TraceRt.ViewExit();
					goto IL_0170;
				}
				default:
					((ETTask)(((TeamAdjustmentPanel)(this)).ShowRound())).Coroutine();
					bShowDetail = (byte)(1) != 0;
					num = ((UIState != (EPreBattleState)2) ? 1 : 3);
					break;
				case 2:
					((TeamAdjustmentPanel)(this)).TeamInputKey((EInputKey)((int)ChangeKey));
					return;
				case 1:
					((TeamAdjustmentPanel)(this)).ShowDetail();
					goto IL_0170;
				case 4:
				{
					Scene scene = ((TeamAdjustmentPanel)(this)).BattleScene();
					int num2 = teamId;
					int num3 = -1;
					TraceRt.ViewEnter((66803014));
					BattleAPI.SetViewForce((Scene)(scene), (num2), (num3));
					TraceRt.ViewExit();
					if (ChangeKey != EInputKey.None)
					{
						num = 2;
						break;
					}
					return;
				}
				case 3:
					{
						((TeamAdjustmentPanel)(this)).HidenInfo((UnityAction)(null));
						dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
						if (dungeonComponent != null)
						{
							num = 5;
							break;
						}
						goto IL_0170;
					}
					IL_0170:
					num = 4;
					break;
				}
			}
		}

		public void OnClickTeam1()
		{
			bInClose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			Scene scene = ((TeamAdjustmentPanel)(this)).BattleScene();
			int num = teamId;
			int num2 = 0;
			TraceRt.ViewEnter((288930983));
			BattleAPI.SetViewForce((Scene)(scene), (num), (num2));
			TraceRt.ViewExit();
			((TeamAdjustmentPanel)(this)).TeamInputKey((EInputKey)(102));
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
			{
				state = (EPreBattleState)(4)
			};
			TraceRt.ViewEnter((77337048));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_PreBattleUIStateChange));
			TraceRt.ViewExit();
		}

		public void OnClickTeam2()
		{
			bInClose = (byte)(0) != 0;
			Scene scene = ((TeamAdjustmentPanel)(this)).BattleScene();
			int num = teamId;
			int num2 = 1;
			TraceRt.ViewEnter((178028917));
			BattleAPI.SetViewForce((Scene)(scene), (num), (num2));
			TraceRt.ViewExit();
			((TeamAdjustmentPanel)(this)).TeamInputKey((EInputKey)(102));
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
			{
				state = (EPreBattleState)(4)
			};
			TraceRt.ViewEnter((487728046));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_PreBattleUIStateChange));
			TraceRt.ViewExit();
		}

		public void OnClickTeam3()
		{
			bInClose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			Scene scene = ((TeamAdjustmentPanel)(this)).BattleScene();
			int num = teamId;
			int num2 = 2;
			TraceRt.ViewEnter((313740468));
			BattleAPI.SetViewForce((Scene)(scene), (num), (num2));
			TraceRt.ViewExit();
			((TeamAdjustmentPanel)(this)).TeamInputKey((EInputKey)(102));
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
			{
				state = (EPreBattleState)(4)
			};
			TraceRt.ViewEnter((ExprUtility.Xor((2114760874), (2103367883))));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_PreBattleUIStateChange));
			TraceRt.ViewExit();
		}

		public void ShowBattlePreparePanel()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (bInClose ? 0 : 3);
					break;
				case 0:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene3 = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<bool> evt_ShowUIPanel3 = new Evt_ShowUIPanel<bool>
					{
						PanelName = "BattlePreparePanel",
						p1 = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((194105448));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_ShowUIPanel3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = ((((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).GetDungeonType() != (EDungeonType)3) ? 1 : 4);
					break;
				case 4:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<System.Action, bool> evt_ShowUIPanel2 = new Evt_ShowUIPanel<System.Action, bool>
					{
						PanelName = "BattlePreparePanel",
						p1 = null,
						p2 = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((ExprUtility.Add((-2045227208), (-2147386905))));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_ShowUIPanel2));
					TraceRt.ViewExit();
					return;
				}
				case 3:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<System.Action> evt_ShowUIPanel = new Evt_ShowUIPanel<System.Action>
					{
						PanelName = "BattlePreparePanel"
					};
					TraceRt.ViewEnter((480141684));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		public void OnClickStartBattleBtn()
		{
			((ETTask)(((TeamAdjustmentPanel)(this)).RequestAndStartBattle())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RequestAndStartBattle>d__86))]
		private unsafe ETTask RequestAndStartBattle()
		{
			<RequestAndStartBattle>d__86 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnCloseTweenStart()
		{
						goto __obf_state_185_default;
			__obf_state_185_1:
				if (bShowRound)
				{
					goto __obf_state_185_8;
				}
				goto IL_0100;
			__obf_state_185_5:
				if (bShowInfo)
				{
					goto __obf_state_185_0;
				}
				goto IL_0116;
			__obf_state_185_0:
				((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("pnl_ContentView_Hide"))), (1913848805), (1908845755), (0)))).Coroutine();
				goto IL_0116;
			__obf_state_185_3:
				((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).Coroutine();
				goto IL_00ea;
			__obf_state_185_default:
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				if (bShowDetail)
				{
					goto __obf_state_185_3;
				}
				goto IL_00ea;
			__obf_state_185_6:
				((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_BtmMidAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).Coroutine();
				goto IL_01fb;
			__obf_state_185_8:
				((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_RoundNumAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).Coroutine();
				goto IL_0100;
			__obf_state_185_7:
				if (bShowMid)
				{
					goto __obf_state_185_6;
				}
				goto IL_01fb;
			__obf_state_185_2:
				{
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((BasePanel)(this)).OnCloseTweenStart();
					return;
				}
			IL_0116:
				goto __obf_state_185_2;
			IL_01fb:
				goto __obf_state_185_1;
			IL_00ea:
				goto __obf_state_185_7;
			IL_0100:
				goto __obf_state_185_5;


		}

		protected override void OnOpenTweenStart()
		{
						goto __obf_state_186_default;
			__obf_state_186_8:
				if (bShowInfo)
				{
					goto __obf_state_186_1;
				}
				goto IL_0052;
			__obf_state_186_7:
				if (bShowRound)
				{
					goto __obf_state_186_5;
				}
				goto IL_00d2;
			__obf_state_186_0:
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewAnimator)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewAnimator)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_0062;
			__obf_state_186_2:
				if (bShowMid)
				{
					goto __obf_state_186_3;
				}
				goto IL_006a;
			__obf_state_186_5:
				((ETTask)(((Animator)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_RoundNumAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (0)))).Coroutine();
				goto IL_00d2;
			__obf_state_186_default:
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				if (bShowDetail)
				{
					goto __obf_state_186_0;
				}
				goto IL_0062;
			__obf_state_186_1:
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewAnimator)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewAnimator)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0052;
			__obf_state_186_3:
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_BtmMidRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_BtmMidRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_006a;
			__obf_state_186_6:
				{
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComClickCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((BasePanel)(this)).OnOpenTweenStart();
					return;
				}
			IL_00d2:
				goto __obf_state_186_8;
			IL_006a:
				goto __obf_state_186_7;
			IL_0062:
				goto __obf_state_186_2;
			IL_0052:
				goto __obf_state_186_6;


		}

		public void CloseAndStartBattle()
		{
			Scene scene = default;
						goto __obf_state_187_default;
			__obf_state_187_default:
				{
					scene = ((TeamAdjustmentPanel)(this)).BattleScene();
					Scene scene2 = scene;
					TraceRt.ViewEnter((478933217));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_187_0;
					}
					goto IL_002a;
				}
			__obf_state_187_0:
				BattleLineupGate.ExitPreBattle((Scene)(scene));
				goto IL_002a;
			__obf_state_187_2:
				{
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30207), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
			IL_002a:
				goto __obf_state_187_2;


		}

		public void OnClickQueueEditBtn()
		{
			bShowTeamMember = (byte)(1) != 0;
			TeamSaveData teamSaveData = curSaveData;
			int num = boardIdx;
			List<ChessBoardData> list = backUpChessData;
			TraceRt.ViewEnter((ExprUtility.Multiply((1201956539), (-317157405))));
			((TeamSaveData)(teamSaveData)).GetBoarChessdData((num), (List<ChessBoardData>)(list));
			TraceRt.ViewExit();
			TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
			BattleBuildConf battleBuildConf = backUpBattleConf;
			TeamSaveData teamSaveData2 = curSaveData;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraData;
			TraceRt.ViewEnter((318262491));
			BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData2), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
			TraceRt.ViewExit();
			((TeamAdjustmentPanel)(this)).HidenDetail((UnityAction)(new UnityAction(ShowTeamMemberPanel)));
			((ETTask)(((TeamAdjustmentPanel)(this)).HideRound())).Coroutine();
		}

		public void OnClickResetTeamBtn()
		{
			TeamSaveData teamSaveData = curSaveData;
			int num = boardIdx;
			List<ChessBoardData> list = backUpChessData;
			TraceRt.ViewEnter((201050666));
			((TeamSaveData)(teamSaveData)).FreshBoarChessdData((num), (List<ChessBoardData>)(list));
			TraceRt.ViewExit();
			((TeamAdjustmentPanel)(this)).ApplyWorkingTeam((EBattleTeamApply)(((byte)2)));
		}

		public void OnClickSaveTeamBtn()
		{
						goto __obf_state_188_default;
			__obf_state_188_2:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((286559570));
					UIHelper.ShowTips((string)("调整队列后，心得卡的状态发生了变化，请前往芯盒确认"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					goto IL_001a;
				}
			__obf_state_188_default:
				{
					((TeamAdjustmentPanel)(this)).SaveWorkingTeam();
					bShowDetail = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					BattleBuildConf battleBuildConf = new BattleBuildConf();
					TeamSaveData teamSaveData = curSaveData;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraData;
					TraceRt.ViewEnter((ExprUtility.Xor((-587142860), (-819948145))));
					BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
					TraceRt.ViewExit();
					if (!((BattleBuildConf)(battleBuildConf)).IsSameFeatures((BattleBuildConf)(backUpBattleConf)))
					{
						goto __obf_state_188_2;
					}
					goto IL_001a;
				}
			__obf_state_188_0:
				{
					((ETTask)(((TeamAdjustmentPanel)(this)).HidenTeamMemberPanel((UnityAction)(new UnityAction(AfterHidenTeamMemberPanel))))).Coroutine();
					return;
				}
			IL_001a:
				goto __obf_state_188_0;


		}

		public void AfterHidenTeamMemberPanel()
		{
			((ETTask)(((TeamAdjustmentPanel)(this)).ShowRound())).Coroutine();
			((TeamAdjustmentPanel)(this)).ShowDetail();
		}

		public void OnClickComfirmBtn()
		{
						goto __obf_state_189_default;
			__obf_state_189_default:
				Log.Info((string)(ZString.Format((string)("[TeamAdjustment] ConfirmClicked state={0} teamId={1}"), (EPreBattleState)((int)UIState), (teamId))));
				if (bNeedGuide)
				{
					goto __obf_state_189_2;
				}
				goto IL_005b;
			__obf_state_189_2:
				((TeamAdjustmentPanel)(this)).SetGuideStage((2));
				goto IL_005b;
			__obf_state_189_1:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "TeamAdjustment_confirm_click"
					}));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
					{
						state = (EPreBattleState)3
					};
					TraceRt.ViewEnter((311422812));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
					TraceRt.ViewExit();
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30162), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
			IL_005b:
				goto __obf_state_189_1;


		}

		public void OnClickBackBtn()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					closeCallback();
					return;
				default:
					num = ((closeCallback != null) ? 1 : 0);
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
					{
						state = (EPreBattleState)2
					};
					TraceRt.ViewEnter((351430410));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
					TraceRt.ViewExit();
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30163), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
				}
			}
		}

		public void TriggerTips()
		{
			bShowTip1 = (byte)(1) != 0;
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_TipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_TipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComTipCoverButton)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void TriggerR2Tips()
		{
			bShowTip2 = (byte)(1) != 0;
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR2TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR2TipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComTipCoverButton)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		public void TriggerR3Tips()
		{
			bShowTip3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR3TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR3TipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComTipCoverButton)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		[AsyncStateMachine(typeof(<CloseTips1>d__102))]
		public unsafe ETTask CloseTips1()
		{
			<CloseTips1>d__102 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseTips2>d__103))]
		public unsafe ETTask CloseTips2()
		{
			<CloseTips2>d__103 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseTips3>d__104))]
		public unsafe ETTask CloseTips3()
		{
			<CloseTips3>d__104 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnClickTipsCover(BaseEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((TeamAdjustmentPanel)(this)).TrySwitchExplosivePointTips((BaseEventData)(eventData)))
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((TeamAdjustmentPanel)(this)).CloseTips1())).Coroutine();
					((ETTask)(((TeamAdjustmentPanel)(this)).CloseTips2())).Coroutine();
					((ETTask)(((TeamAdjustmentPanel)(this)).CloseTips3())).Coroutine();
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComTipCoverButton)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private unsafe bool TrySwitchExplosivePointTips(BaseEventData eventData)
		{
			int num = 7;
			PointerEventData pointerEventData = default;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			UIButton uIButton2 = default;
			object obj4 = default;
			List<RaycastResult> list = default;
			UIButton uIButton = default;
			object obj = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 8:
					pointerEventData = eventData as PointerEventData;
					if (pointerEventData == null)
					{
						goto IL_006d;
					}
					num = 0;
					break;
				case 9:
					num = (bShowTip2 ? 4 : 5);
					break;
				default:
					num = (bShowTip1 ? 1 : 9);
					break;
				case 10:
					if (!(UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_006d;
				case 3:
					return (byte)(0) != 0;
				case 1:
					obj3 = ((TeamAdjustmentPanelBase)(this)).u_ComItem_RoundButton;
					goto IL_0142;
				case 2:
					uIButton2 = (UIButton)obj4;
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					if (!(UnityEngine.Object)(uIButton2) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_006d;
				case 6:
					obj3 = ((TeamAdjustmentPanelBase)(this)).u_ComItem_Round3Button;
					goto IL_0142;
				case 4:
					obj3 = ((TeamAdjustmentPanelBase)(this)).u_ComItem_Round2Button;
					goto IL_0142;
				case 5:
					if (bShowTip3)
					{
						num = 6;
						break;
					}
					obj3 = null;
					goto IL_0142;
				case 0:
					{
						VGame.Core.Pool.PooledObject<List<RaycastResult>> pooledObject = VGame.Core.Pool.ListPool<RaycastResult>.Get(out list);
						try
						{
							switch (0)
							{
							default:
							{
								((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData), (List<RaycastResult>)(list));
								GameObject gameObject = null;
								List<RaycastResult>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01ae:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													goto IL_01bc;
												}
												break;
											default:
											{
												RaycastResult current = enumerator.Current;
												gameObject = ExecuteEvents.GetEventHandler<IPointerClickHandler>((GameObject)(((RaycastResult*)((nint)(&current)))->gameObject));
												if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComTipCoverButton)).gameObject))
												{
													gameObject = null;
													goto IL_01ae;
												}
												break;
											}
											}
											break;
											IL_01bc:
											num = 1;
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
								num = 5;
								while (true)
								{
									object obj2;
									switch (num)
									{
									default:
										num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComItem_RoundButton)).gameObject) ? 7 : 4);
										break;
									case 8:
										if (!(UnityEngine.Object)(uIButton) == (UnityEngine.Object)(uIButton2))
										{
											num = 9;
											break;
										}
										goto IL_028a;
									case 10:
										if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round3Button)).gameObject))
										{
											num = 3;
											break;
										}
										obj2 = null;
										goto IL_0408;
									case 4:
										num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round2Button)).gameObject)) ? 10 : 6);
										break;
									case 1:
										return (byte)(0) != 0;
									case 3:
										obj2 = ((TeamAdjustmentPanelBase)(this)).u_ComItem_Round3Button;
										goto IL_0408;
									case 7:
										obj2 = ((TeamAdjustmentPanelBase)(this)).u_ComItem_RoundButton;
										goto IL_0408;
									case 9:
										if (((Behaviour)(uIButton)).isActiveAndEnabled)
										{
											num = 11;
											break;
										}
										goto IL_028a;
									case 11:
										if (((Selectable)(uIButton)).IsInteractable())
										{
											num = 2;
											break;
										}
										goto IL_028a;
									case 6:
										obj2 = ((TeamAdjustmentPanelBase)(this)).u_ComItem_Round2Button;
										goto IL_0408;
									case 0:
										uIButton = (UIButton)obj;
										if (!(UnityEngine.Object)(uIButton) == (UnityEngine.Object)(null))
										{
											num = 8;
											break;
										}
										goto IL_028a;
									case 2:
										{
											bShowTip1 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
											bShowTip2 = (byte)(0) != 0;
											bShowTip3 = (byte)(0) != 0;
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR2TipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR3TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
											((UnityEngine.Events.UnityEvent)(((Button)(uIButton)).onClick)).Invoke();
											return (byte)(1) != 0;
										}
										IL_0408:
										obj = obj2;
										num = 0;
										break;
										IL_028a:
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
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_006d:
					num = 3;
					break;
					IL_0142:
					obj4 = obj3;
					num = 2;
					break;
				}
			}
		}

		private void RefreshTeamTag()
		{
			((Item_PreBattleTeamTag)(((TeamAdjustmentPanelBase)(this)).u_UIItem_PreBattleTeamTag)).SetTag((string)(teamTag));
		}

		public string GetNumStr(int num)
		{
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 4:
					num2 = ((num < 1000000) ? 2 : 0);
					break;
				case 2:
					return ((float)num / 474423589).ToString("F1") + "K";
				case 1:
					return num.ToString();
				default:
					num2 = ((num < ExprUtility.Multiply((654786763), (-1431824712))) ? 1 : 4);
					break;
				case 0:
					return ((float)num / 474423589 / 474423589).ToString("F1") + "M";
				}
			}
		}

		private void ShowRestrictedTitle(int standby, int restricted)
		{
			RectTransform rectTransform = ((TeamAdjustmentPanelBase)(this)).u_ComRestrictedTitleRectTransform;
			((Transform)(rectTransform)).SetParent((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Transform)(rectTransform)).SetSiblingIndex((standby));
			((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_RestrictedNumTextMeshProUGUI)).SetText((restricted));
			((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public unsafe void SetInfo()
		{
			switch (0)
			{
			default:
			{
				List<(int, int)> list = default;
				VGame.Core.Pool.PooledObject<List<(int, int)>> pooledObject = VGame.Core.Pool.ListPool<(int, int)>.Get(out *(List<(int, int)>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						List<int> list2 = default;
						VGame.Core.Pool.PooledObject<List<int>> pooledObject2 = VGame.Core.Pool.ListPool<int>.Get(out list2);
						try
						{
							switch (0)
							{
							default:
							{
								List<(int, int, int, int?)> list3 = default;
								VGame.Core.Pool.PooledObject<List<(int, int, int, int?)>> pooledObject3 = VGame.Core.Pool.ListPool<(int, int, int, int?)>.Get(out *(List<(int, int, int, int?)>*)((UIntPtr)(&list3)));
								try
								{
									int num = 50;
									TeamAdjustmentPanel teamAdjustmentPanel3 = default;
									BattleWorldTeam battleWorldTeam = default;
									BattleWorldSnapshot battleWorldSnapshot = default;
									int num73 = default;
									BattleTeamBuild build = default;
									object obj31 = default;
									int num59 = default;
									int num61 = default;
									object obj33 = default;
									object obj35 = default;
									int num50 = default;
									int num20 = default;
									DungeonComponent dungeonComponent2 = default;
									DungeonComponent dungeonComponent = default;
									bool flag2 = default;
									int num21 = default;
									int num52 = default;
									object obj22 = default;
									int num43 = default;
									int num44 = default;
									object obj23 = default;
									object obj24 = default;
									VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = default;
									Button[] array2 = default;
									int num22 = default;
									int num74 = default;
									int num24 = default;
									int num62 = default;
									CultivationComponent cultivationComponent = default;
									DungeonTeamData playerTeamData = default;
									int num41 = default;
									int num39 = default;
									object obj20 = default;
									object obj15 = default;
									int num35 = default;
									int num37 = default;
									object obj17 = default;
									BattleBuildConf battleBuildConf = default;
									Scene scene2 = default;
									int num68 = default;
									int num49 = default;
									EDungeonType eDungeonType = default;
									int num28 = default;
									GameScene gameScene = default;
									int num29 = default;
									int num57 = default;
									CPlayerTeamConf cPlayerTeamConf = default;
									int num75 = default;
									int num53 = default;
									bool flag = default;
									int num54 = default;
									TeamSaveData teamSaveData2 = default;
									string text2 = default;
									int num42 = default;
									BattleStateComponent battleStateComponent = default;
									object obj12 = default;
									int num32 = default;
									int num30 = default;
									object obj10 = default;
									object obj8 = default;
									object obj6 = default;
									int num11 = default;
									object obj37 = default;
									int num65 = default;
									int num67 = default;
									object obj39 = default;
									object obj41 = default;
									object obj27 = default;
									int num46 = default;
									int num48 = default;
									object obj29 = default;
									TeamAdjustmentPanel teamAdjustmentPanel = default;
									object obj25 = default;
									int num26 = default;
									object obj5 = default;
									List<Item_PreStrategy_2> list4 = default;
									int num5 = default;
									int num8 = default;
									RectTransform rectTransform = default;
									int num6 = default;
									FeatureBuildConf featureBuildConf = default;
									List<int> list5 = default;
									int num7 = default;
									int count = default;
									int num4 = default;
									int num3 = default;
									<>c__DisplayClass110_0 obj = default;
									<>c__DisplayClass110_1 obj2 = default;
									int num9 = default;
									int item = default;
									int item2 = default;
									CCharacter cCharacter = default;
									UIStateBinder[] array = default;
									Transform transform3 = default;
									int num16 = default;
									Button button2 = default;
									UIStateBinder uIStateBinder2 = default;
									int num17 = default;
									GameObject gameObject = default;
									int num10 = default;
									DragItem.EDragItemEvent eDragItemEvent2 = default;
									int num15 = default;
									int num18 = default;
									<>c__DisplayClass110_2 obj4 = default;
									DragItem dragItem = default;
									Transform transform2 = default;
									DragItemGroup dragItemGroup = default;
									UnityAction<DragItem> unityAction2 = default;
									UIStateBinder uIStateBinder = default;
									<>c__DisplayClass110_3 obj3 = default;
									int num12 = default;
									int num13 = default;
									int? num14 = default;
									Button button = default;
									while (true)
									{
										TeamAdjustmentPanel teamAdjustmentPanel4;
										object obj13;
										int num33;
										int num31;
										object obj11;
										object obj9;
										object obj7;
										int num25;
										int num63;
										int num72;
										object obj42;
										object obj14;
										int num34;
										int num36;
										object obj16;
										object obj18;
										int num71;
										int num19;
										int num27;
										int num70;
										int num51;
										int num56;
										TeamAdjustmentPanel teamAdjustmentPanel2;
										string text;
										int num55;
										object obj19;
										int num38;
										int num40;
										object obj21;
										switch (num)
										{
										case 56:
											teamAdjustmentPanel4 = teamAdjustmentPanel3;
											if (curSaveData.labels.Count <= 0)
											{
												goto IL_17d9;
											}
											teamAdjustmentPanel3 = teamAdjustmentPanel4;
											num = 57;
											break;
										case 6:
											battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num73));
											teamId = battleWorldTeam.TeamId;
											build = battleWorldTeam.Build;
											if (build != null)
											{
												num = 23;
												break;
											}
											goto IL_0d50;
										case 64:
											obj13 = obj31;
											num33 = num59;
											num31 = num61;
											obj11 = obj33;
											obj9 = obj35;
											obj7 = null;
											goto IL_1a0b;
										case 4:
											num = ((num50 < battleWorldTeam.MemberCount) ? 8 : 19);
											break;
										case 63:
										{
											int num69 = num20;
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComNode_Round_2RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
											((UnityEventBase)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round2Button)).onClick)).RemoveAllListeners();
											if (TeamAdjustmentPanel.ShouldShowRoundExplosion((((byte)num69)) != 0, (DungeonComponent)(dungeonComponent2), (DungeonComponent)(dungeonComponent), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (2), (num21)))
											{
												num52 = num69;
												num = 11;
											}
											else
											{
												num52 = num69;
												num = 78;
											}
											break;
										}
										case 2:
											num25 = 0;
											goto IL_1813;
										case 26:
											obj13 = obj22;
											num33 = num43;
											num31 = num44;
											obj11 = obj23;
											obj9 = obj24;
											obj7 = teamExtraBuildData2.teamIcon;
											goto IL_1a0b;
										case 58:
											if (extraData == null)
											{
												return;
											}
											num = 20;
											break;
										case 42:
											((GameObject)(((UnityEngine.Component)(array2[num22])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											num22 += 1;
											goto IL_0f1a;
										case 84:
											num63 = num74;
											num21 = ((DungeonComponent)(dungeonComponent)).GetRoundFeature((3));
											if (flag2)
											{
												num24 = num63;
												num = 34;
												break;
											}
											goto IL_192b;
										case 65:
											num72 = 0;
											goto IL_1859;
										case 16:
										{
											cfg.Cultivation.EMemoryCardGradeType eMemoryCardGradeType = (cfg.Cultivation.EMemoryCardGradeType)num62;
											((Item_CoreRank)(((TeamAdjustmentPanelBase)(this)).u_UIItem_CoreRank)).SetData((cfg.Cultivation.EMemoryCardGradeType)((int)eMemoryCardGradeType));
											if (cultivationComponent == null)
											{
												obj42 = null;
												goto IL_184b;
											}
											num = 30;
											break;
										}
										case 67:
										{
											playerTeamData = dungeonComponent.PlayerTeamData;
											EDungeonType dungeonType = dungeonComponent.DungeonType;
											int dungeonLevelID = dungeonComponent.DungeonLevelID;
											if (playerTeamData == null)
											{
												num41 = dungeonLevelID;
												num39 = (int)dungeonType;
												obj20 = "[TeamAdjustment] 队伍图标为空，副本类型={0} 关卡={1} 定制队名={2} 定制图标={3} 服务端图标={4}";
												num = 81;
											}
											else
											{
												num41 = dungeonLevelID;
												num39 = (int)dungeonType;
												obj20 = "[TeamAdjustment] 队伍图标为空，副本类型={0} 关卡={1} 定制队名={2} 定制图标={3} 服务端图标={4}";
												num = 68;
											}
											break;
										}
										case 24:
											num22 = list.Count;
											goto IL_0f1a;
										case 39:
											obj14 = obj15;
											num34 = num35;
											num36 = num37;
											obj16 = obj17;
											obj18 = playerTeamData.CustomTeamIcon;
											goto IL_1999;
										case 20:
											boardIdx = ((TeamSaveData)(curSaveData)).GetBoardIdx((battleBuildConf.boardID));
											stageCount = list.Count;
											teamAdjustmentPanel4 = this;
											if (curSaveData.labels != null)
											{
												teamAdjustmentPanel3 = teamAdjustmentPanel4;
												num = 56;
												break;
											}
											goto IL_17d9;
										case 25:
											num71 = (int)((DungeonComponent)(dungeonComponent)).GetDungeonType();
											goto IL_1805;
										case 87:
											extraData = ((BattleTeamBuild)(build)).Extra;
											battleBuildConf = ((BattleTeamBuild)(build)).Conf;
											goto IL_0d50;
										case 21:
											teamId = 0;
											return;
										case 75:
											obj42 = ((Entity)(scene2)).GetComponent<DungeonComponent>();
											goto IL_184b;
										case 85:
											num19 = num68;
											num21 = ((DungeonComponent)(dungeonComponent)).GetRoundFeature((2));
											if (flag2)
											{
												num20 = num19;
												num = 5;
												break;
											}
											goto IL_18d7;
										case 61:
											num50 += 1;
											goto IL_06be;
										case 82:
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR3expandRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR3collapseRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR3TipsTxtTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Add((2018297415), (-2018297411))), (string)(Lang.GetText((600012), (((byte)(0))) != 0)), (((byte)(1))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR3ContentTextMeshProUGUI)).SetText((string)(""), (((byte)(1))) != 0);
											((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round3Button)).onClick)).AddListener((UnityAction)(new UnityAction(TriggerR3Tips)));
											goto IL_0884;
										case 8:
											num49 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num50))));
											if (num49 >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 72;
												break;
											}
											goto IL_0df7;
										case 0:
											num = ((eDungeonType == (EDungeonType)(1)) ? 48 : 18);
											break;
										case 35:
											num27 = num28;
											gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).Id));
											flag2 = ((GameScene)(gameScene)).SceneType == (ESceneType)ExprUtility.Add((2018297415), (-2018297411));
											num21 = ((DungeonComponent)(dungeonComponent)).GetRoundFeature((ExprUtility.Xor((-2097817526), (-2097817525))));
											if (flag2)
											{
												num29 = num27;
												num = 49;
												break;
											}
											goto IL_1883;
										case 38:
										{
											int num23 = num24;
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComNode_Round_3RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
											((UnityEventBase)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round3Button)).onClick)).RemoveAllListeners();
											num = ((!TeamAdjustmentPanel.ShouldShowRoundExplosion((((byte)num23)) != 0, (DungeonComponent)(dungeonComponent2), (DungeonComponent)(dungeonComponent), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (3), (num21))) ? 82 : 76);
											break;
										}
										case 51:
										{
											int num76 = num29;
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComNode_Round_1RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
											((UnityEventBase)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_RoundButton)).onClick)).RemoveAllListeners();
											if (TeamAdjustmentPanel.ShouldShowRoundExplosion((((byte)num76)) != 0, (DungeonComponent)(dungeonComponent2), (DungeonComponent)(dungeonComponent), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (num21)))
											{
												num57 = num76;
												num = 15;
											}
											else
											{
												num57 = num76;
												num = 43;
											}
											break;
										}
										case 12:
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTeamNameTextTextMeshProUGUI)).SetText((string)(((CPresetTeamConf)(cPlayerTeamConf)).TeamName), (((byte)(1))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComFanNumTextTextMeshProUGUI)).SetText((string)(((TeamAdjustmentPanel)(this)).GetNumStr((((CPresetTeamConf)(cPlayerTeamConf)).FanNum))), (((byte)(1))) != 0);
											goto IL_0503;
										case 34:
											num63 = num24;
											if (battleWorldSnapshot != null)
											{
												num24 = num63;
												num = 3;
												break;
											}
											goto IL_192b;
										case 28:
											num = ((num22 >= array2.Length) ? 54 : 42);
											break;
										case 70:
											if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
											{
												num70 = -1;
												goto IL_17bd;
											}
											num = 33;
											break;
										case 47:
											num73 = num75;
											num = ((num73 < 0) ? 21 : 6);
											break;
										case 78:
											num51 = num52;
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR2expandRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR2collapsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR2ContentTextMeshProUGUI)).SetText((string)(""), (((byte)(1))) != 0);
											((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round2Button)).onClick)).AddListener((UnityAction)(new UnityAction(TriggerR2Tips)));
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR2TipsTxtTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(Lang.GetText((ExprUtility.Multiply((2083906383), (-1273669516))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
											goto IL_1901;
										case 55:
											obj13 = obj22;
											num33 = num43;
											num31 = num44;
											obj11 = obj23;
											obj9 = obj24;
											obj7 = null;
											goto IL_1a0b;
										case 76:
										{
											PassiveSkill passiveSkill3 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((num21), (1));
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR3expandRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR3collapseRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
											((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round3Button)).onClick)).AddListener((UnityAction)(new UnityAction(TriggerR3Tips)));
											((Image)(((TeamAdjustmentPanelBase)(this)).u_ComR3IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill3)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR3TipsTxtTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(((PassiveSkill)(passiveSkill3)).Desc), (((byte)(1))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR3ContentTextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill3)).Name), (((byte)(1))) != 0);
											goto IL_0884;
										}
										case 10:
											num27 = num29;
											num21 = ((BattleWorldSnapshot)(battleWorldSnapshot)).SceneRoundFeature((0));
											goto IL_1883;
										case 19:
											num53 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_0912;
										case 88:
											flag = (byte)num54 != 0;
											num = (flag ? 45 : 36);
											break;
										case 73:
										{
											BattleTeamBuild battleTeamBuild = build;
											TraceRt.ViewEnter((300797136));
											TeamSaveData teamSaveData3 = ((BattleTeamBuild)(battleTeamBuild)).CopyDataSource();
											TraceRt.ViewExit();
											teamSaveData2 = teamSaveData3;
											if (teamSaveData2 != null)
											{
												num = 31;
												break;
											}
											goto IL_0948;
										}
										case 83:
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTeamNameTextTextMeshProUGUI)).SetText((string)(((DungeonComponent)(dungeonComponent)).GetTeamName((((byte)(1))) != 0)), (((byte)(1))) != 0);
											text2 = ((DungeonComponent)(dungeonComponent)).GetTeamIcon((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											num = (string.IsNullOrEmpty(text2) ? 67 : 14);
											break;
										case 46:
											obj42 = null;
											goto IL_184b;
										case 52:
											((GameObject)(((UnityEngine.Component)(array2[num42])).gameObject)).SetActive((((byte)(1))) != 0);
											num42 += 1;
											goto IL_16c8;
										case 44:
											if (num42 >= array2.Length)
											{
												goto IL_04a4;
											}
											num = 52;
											break;
										case 54:
											dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
											cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
											battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
											num = ((battleStateComponent == null) ? 25 : 7);
											break;
										case 7:
											num71 = ((BattleStateComponent)(battleStateComponent)).DungeonType;
											goto IL_1805;
										case 30:
										{
											Scene scene3 = ((Entity)(cultivationComponent)).ClientScene();
											if (scene3 == null)
											{
												scene2 = scene3;
												num = 46;
											}
											else
											{
												scene2 = scene3;
												num = 75;
											}
											break;
										}
										case 48:
											num25 = 1;
											goto IL_1813;
										case 43:
											num56 = num57;
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR1expandRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR1collapsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetText((string)(""), (((byte)(1))) != 0);
											((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_RoundButton)).onClick)).AddListener((UnityAction)(new UnityAction(TriggerTips)));
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(Lang.GetText((600012), (((byte)(0))) != 0)), (((byte)(1))) != 0);
											goto IL_18ad;
										case 62:
										{
											BattleWorldBackupConf battleWorldBackupConf = ((BattleWorldSnapshot)(battleWorldSnapshot)).BackupConfAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num53));
											list3.Add((battleWorldBackupConf.ConfigId, battleWorldBackupConf.Style, battleWorldBackupConf.ChessId, null));
											num53 += 1;
											goto IL_0912;
										}
										case 80:
											num72 = ((((DungeonComponent)(dungeonComponent2)).GetDungeonType() == (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
											goto IL_1859;
										case 27:
											teamAdjustmentPanel2 = teamAdjustmentPanel3;
											text = string.Empty;
											goto IL_17f5;
										case 5:
											num19 = num20;
											if (battleWorldSnapshot != null)
											{
												num20 = num19;
												num = 41;
												break;
											}
											goto IL_18d7;
										case 53:
											Log.LogInfo((string)(obj12), (EDungeonType)(num32), (num30), (string)(obj10), (string)(obj8), (string)(obj6));
											goto IL_02fc;
										case 49:
											num27 = num29;
											if (battleWorldSnapshot != null)
											{
												num29 = num27;
												num = 10;
												break;
											}
											goto IL_1883;
										default:
										{
											Scene scene = ((TeamAdjustmentPanel)(this)).BattleScene();
											TraceRt.ViewEnter((200096248));
											BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
											TraceRt.ViewExit();
											battleWorldSnapshot = battleWorldSnapshot2;
											battleBuildConf = null;
											num11 = 0;
											num = ((battleWorldSnapshot == null) ? 71 : 70);
											break;
										}
										case 23:
											if (!saveBound)
											{
												num = 73;
												break;
											}
											goto IL_0948;
										case 14:
											((ETTask)(((Image)(((TeamAdjustmentPanelBase)(this)).u_ComImg_TeamLogoImage)).SetImageSpriteByIconStr((string)(text2), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
											goto IL_02fc;
										case 33:
											num70 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
											goto IL_17bd;
										case 79:
										{
											object obj36 = obj37;
											int num64 = num65;
											int num66 = num67;
											object obj38 = obj39;
											object obj40 = obj41;
											if (playerTeamData == null)
											{
												obj35 = obj40;
												obj33 = obj38;
												num61 = num66;
												num59 = num64;
												obj31 = obj36;
												num = 64;
											}
											else
											{
												obj35 = obj40;
												obj33 = obj38;
												num61 = num66;
												num59 = num64;
												obj31 = obj36;
												num = 37;
											}
											break;
										}
										case 57:
											teamAdjustmentPanel2 = teamAdjustmentPanel3;
											text = curSaveData.labels[0];
											goto IL_17f5;
										case 72:
										{
											BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num49));
											list.Add((battleWorldUnit.ConfigId, battleWorldUnit.Style));
											list2.Add(battleWorldUnit.ChessId);
											goto IL_0df7;
										}
										case 13:
											num11 = battleWorldTeam.BoardSize;
											num50 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_06be;
										case 3:
											num63 = num24;
											num21 = ((BattleWorldSnapshot)(battleWorldSnapshot)).SceneRoundFeature((2));
											goto IL_192b;
										case 36:
											num55 = (int)extraData.rankLevel;
											goto IL_1821;
										case 60:
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTeamNameTextTextMeshProUGUI)).SetText((string)(" --- "), (((byte)(1))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComFanNumTextTextMeshProUGUI)).SetText((string)(" --- "), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											if (gameScene != null)
											{
												num = 66;
												break;
											}
											goto IL_0503;
										case 37:
										{
											object obj30 = obj31;
											int num58 = num59;
											int num60 = num61;
											object obj32 = obj33;
											object obj34 = obj35;
											VGame.Battle.Model.TeamExtraBuildData extraBuildData = playerTeamData.ExtraBuildData;
											if (extraBuildData == null)
											{
												teamExtraBuildData2 = extraBuildData;
												obj24 = obj34;
												obj23 = obj32;
												num44 = num60;
												num43 = num58;
												obj22 = obj30;
												num = 55;
											}
											else
											{
												teamExtraBuildData2 = extraBuildData;
												obj24 = obj34;
												obj23 = obj32;
												num44 = num60;
												num43 = num58;
												obj22 = obj30;
												num = 26;
											}
											break;
										}
										case 71:
											teamId = 0;
											return;
										case 15:
										{
											num56 = num57;
											PassiveSkill passiveSkill2 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((num21), (ExprUtility.Xor((-2097817526), (-2097817525))));
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR1expandRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR1collapsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
											((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_RoundButton)).onClick)).AddListener((UnityAction)(new UnityAction(TriggerTips)));
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill2)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											((Image)(((TeamAdjustmentPanelBase)(this)).u_ComR1IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill2)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(((PassiveSkill)(passiveSkill2)).Desc), (((byte)(1))) != 0);
											goto IL_18ad;
										}
										case 1:
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComFanNumTextTextMeshProUGUI)).SetText((((DungeonComponent)(dungeonComponent)).GetFans((((byte)(1))) != 0)));
											goto IL_0503;
										case 66:
											cPlayerTeamConf = ((TBPlayerTeamConf)(((Tables)(CfgManager.tables)).TBPlayerTeamConf)).GetOrDefault((((GameScene)(gameScene)).PlayerTeamID));
											if (cPlayerTeamConf != null)
											{
												num = 12;
												break;
											}
											goto IL_0503;
										case 17:
											if (((BattleStateComponent)(battleStateComponent)).ExecutionMode != BattleExecutionMode.PVE)
											{
												goto IL_06ca;
											}
											goto IL_0890;
										case 45:
											num55 = ((CultivationComponent)(cultivationComponent)).GetRating().Level;
											goto IL_1821;
										case 9:
											num = ((num53 < battleWorldTeam.BackupConfCount) ? 62 : 86);
											break;
										case 68:
											obj19 = obj20;
											num38 = num39;
											num40 = num41;
											obj21 = playerTeamData.CustomTeamName;
											goto IL_195d;
										case 11:
										{
											num51 = num52;
											PassiveSkill passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((num21), (1));
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR2expandRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComR2collapsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
											((UnityEngine.Events.UnityEvent)(((Button)(((TeamAdjustmentPanelBase)(this)).u_ComItem_Round2Button)).onClick)).AddListener((UnityAction)(new UnityAction(TriggerR2Tips)));
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR2ContentTextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill)).Name), (((byte)(1))) != 0);
											((Image)(((TeamAdjustmentPanelBase)(this)).u_ComR2IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
											((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComR2TipsTxtTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
											goto IL_1901;
										}
										case 77:
										{
											object obj26 = obj27;
											int num45 = num46;
											int num47 = num48;
											object obj28 = obj29;
											if (playerTeamData == null)
											{
												obj17 = obj28;
												num37 = num47;
												num35 = num45;
												obj15 = obj26;
												num = 29;
											}
											else
											{
												obj17 = obj28;
												num37 = num47;
												num35 = num45;
												obj15 = obj26;
												num = 39;
											}
											break;
										}
										case 32:
										{
											teamAdjustmentPanel.teamTag = (string)obj25;
											UIButton[] array3 = new UIButton[3];
											array3[ExprUtility.Multiply((-1691519837), (0))] = ((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_1Button;
											array3[ExprUtility.Xor((-2097817526), (-2097817525))] = ((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_2Button;
											array3[2] = ((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_3Button;
											Button[] array4 = array3;
											array2 = array4;
											num42 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_16c8;
										}
										case 69:
											if (num42 < list.Count)
											{
												num = 44;
												break;
											}
											goto IL_04a4;
										case 59:
											num = ((extraData != null) ? 83 : 60);
											break;
										case 81:
											obj19 = obj20;
											num38 = num39;
											num40 = num41;
											obj21 = null;
											goto IL_195d;
										case 29:
											obj14 = obj15;
											num34 = num35;
											num36 = num37;
											obj16 = obj17;
											obj18 = null;
											goto IL_1999;
										case 31:
											curSaveData = teamSaveData2;
											saveBound = (byte)(1) != 0;
											goto IL_0948;
										case 74:
											eDungeonType = (EDungeonType)num26;
											if (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleMode != ePVEMode.Normal)
											{
												goto IL_06ca;
											}
											if (battleStateComponent != null)
											{
												num = 17;
												break;
											}
											goto IL_0890;
										case 18:
											num25 = ((eDungeonType == (EDungeonType)7) ? 1 : 0);
											goto IL_1813;
										case 86:
											if (curSaveData == null || battleBuildConf == null)
											{
												return;
											}
											num = 58;
											break;
										case 40:
											dungeonComponent2 = (DungeonComponent)obj5;
											num = ((dungeonComponent2 != null) ? 80 : 65);
											break;
										case 41:
											num19 = num20;
											num21 = ((BattleWorldSnapshot)(battleWorldSnapshot)).SceneRoundFeature((ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_18d7;
										case 22:
											{
												int num2 = ExprUtility.Add((((TeamSaveData)(curSaveData)).GetChessCntOnBoard((cfg.Board.ECellType)(ExprUtility.Xor((-2097817526), (-2097817525))))), (((TeamSaveData)(curSaveData)).GetChessCntOnBoard((cfg.Board.ECellType)(6))));
												((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComCharCntTextTextMeshProUGUI)).SetText((num2));
												TeamSaveData teamSaveData = curSaveData;
												VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraData;
												TraceRt.ViewEnter((150108931));
												BoardData boardData = ((TeamSaveData)(teamSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(null));
												TraceRt.ViewExit();
												BoardData boardData2 = boardData;
												((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComFeatureCntTextTextMeshProUGUI)).SetText((((BoardData)(boardData2)).GetUnLockChessSlotCntOnBoard()));
												((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTacticCntTextTextMeshProUGUI)).SetText((ExprUtility.Add((((TeamSaveData)(curSaveData)).GetChessCntOnBoard((cfg.Board.ECellType)(ExprUtility.Multiply((-1691519837), (0))))), (((TeamSaveData)(curSaveData)).GetChessCntOnBoard((cfg.Board.ECellType)(2))))));
												((Item_CoreBox_2)(((TeamAdjustmentPanelBase)(this)).u_UITeamInfoCoreBox)).UpdateData((battleBuildConf.boardID), (battleBuildConf.CharacterConfs.Count), (((byte)(1))) != 0);
												((Item_CoreBox_2)(((TeamAdjustmentPanelBase)(this)).u_UITeamInfoCoreBox)).FreshCharacter((battleBuildConf.CharacterConfs.Count));
												((Item_CoreBox_2)(((TeamAdjustmentPanelBase)(this)).u_UITeamInfoCoreBox)).SetOnlyShow();
												((Item_Corebox_Inbattle_2)(((TeamAdjustmentPanelBase)(this)).u_UIItem_Corebox_Inbattle_2)).SetData((battleBuildConf.boardID), (battleBuildConf.CharacterConfs.Count));
												VGame.Core.Pool.PooledObject<List<Item_PreStrategy_2>> pooledObject4 = VGame.Core.Pool.ListPool<Item_PreStrategy_2>.Get(out list4);
												try
												{
													num = 9;
													while (true)
													{
														switch (num)
														{
														case 14:
															num = ((num5 >= list4.Count) ? 2 : 13);
															continue;
														case 12:
															num8 += ExprUtility.Xor((-2097817526), (-2097817525));
															goto IL_1c35;
														case 13:
															((Item_PreStrategy_2)(list4[num5])).SetData((battleBuildConf.Tactic[num5]), (BattleBuildConf)(battleBuildConf), (num5 + ExprUtility.Xor((-2097817526), (-2097817525))));
															num5 += 1;
															goto IL_1eb4;
														case 8:
															((Item_CoreBox_Features_1)(YIUIFactory.GetOrCreateCommon<Item_CoreBox_Features_1>((GameObject)(((UnityEngine.Component)(((Transform)(rectTransform)).GetChild((num6)))).gameObject)))).SetData((FeatureBuildConf)(featureBuildConf), ((FP)(battleBuildConf.TotalCost)), ((list5.Contains(num7) ? ((byte)1) : ((byte)0))) != 0);
															num6 += 1;
															goto IL_1ce5;
														case 5:
															if (((Transform)(rectTransform)).childCount <= num6)
															{
																num = 3;
																continue;
															}
															goto IL_1dae;
														case 4:
															num7 = battleBuildConf.FeatureList[num8];
															featureBuildConf = battleBuildConf.Features[num7];
															if (featureBuildConf.bSelected)
															{
																num = 5;
																continue;
															}
															goto IL_1ce5;
														case 0:
															num = ((num8 < count) ? 4 : 10);
															continue;
														case 2:
															rectTransform = ((TeamAdjustmentPanelBase)(this)).u_ComFeatureRootRectTransform;
															list5 = ((cfg.Board.CBoard)(((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).Get((battleBuildConf.boardID)))).BoardFeatures;
															count = battleBuildConf.FeatureList.Count;
															num6 = ExprUtility.Multiply((-1691519837), (0));
															num8 = 0;
															goto IL_1c35;
														case 10:
															num4 = num6;
															goto IL_1dc8;
														case 6:
															((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComEmptyFeatureRectTransform)).gameObject)).SetActive((((num6 == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
															((TeamAdjustmentPanel)(this)).RefreshTeamTag();
															if (flag)
															{
																num = 1;
																continue;
															}
															break;
														case 7:
															num = ((num4 >= ((Transform)(rectTransform)).childCount) ? 6 : 11);
															continue;
														default:
															list4.Add(((TeamAdjustmentPanelBase)(this)).u_UITactic1);
															list4.Add(((TeamAdjustmentPanelBase)(this)).u_UITactic2);
															list4.Add(((TeamAdjustmentPanelBase)(this)).u_UITactic3);
															num5 = 0;
															goto IL_1eb4;
														case 3:
															YIUIFactory.Instantiate<Item_CoreBox_Features_1>((RectTransform)(rectTransform));
															goto IL_1dae;
														case 11:
															((GameObject)(((UnityEngine.Component)(((Transform)(rectTransform)).GetChild((num4)))).gameObject)).SetActive((((byte)(0))) != 0);
															num4 += 1;
															goto IL_1dc8;
														case 1:
															{
																using (IEnumerator<(cfg.ip_character.IPCharacterEnum, bool, int?)> enumerator = ((DungeonComponent)(dungeonComponent)).GetStandbyRestrictions().GetEnumerator())
																{
																	while (true)
																	{
																		IL_1fb0:
																		num = 1;
																		while (true)
																		{
																			switch (num)
																			{
																			case 0:
																				num3 = ((DungeonComponent)(dungeonComponent)).GetVtypeByIPCharacterEnum((cfg.ip_character.IPCharacterEnum)((int)obj.restriction.IP));
																				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
																				{
																					num = 3;
																					continue;
																				}
																				break;
																			case 3:
																				list3.Add((num3, 0, ExprUtility.Multiply((-1691519837), (0)), obj.restriction.UncooperativeDays));
																				break;
																			case 1:
																				if (enumerator.MoveNext())
																				{
																					num = 2;
																					continue;
																				}
																				goto end_IL_1f90;
																			default:
																				obj = new <>c__DisplayClass110_0();
																				obj.restriction = enumerator.Current;
																				list3.RemoveAll(obj.<SetInfo>b__0);
																				if (!obj.restriction.LeftTeam)
																				{
																					num = 4;
																					continue;
																				}
																				break;
																			case 4:
																				if (!list.Exists(obj.<SetInfo>b__1))
																				{
																					num = 0;
																					continue;
																				}
																				break;
																			}
																			goto IL_1fb0;
																			continue;
																			end_IL_1f90:
																			break;
																		}
																		break;
																	}
																}
																break;
															}
															IL_1ce5:
															num = 12;
															continue;
															IL_1dc8:
															num = 7;
															continue;
															IL_1eb4:
															num = 14;
															continue;
															IL_1c35:
															num = 0;
															continue;
															IL_1dae:
															num = 8;
															continue;
														}
														break;
													}
													num = 7;
													while (true)
													{
														DragItem.EDragItemEvent eDragItemEvent;
														UnityAction<DragItem> unityAction;
														switch (num)
														{
														case 9:
														{
															obj2 = new <>c__DisplayClass110_1();
															obj2.<>4__this = this;
															(int, int) tuple = list[num9];
															item = tuple.Item1;
															item2 = tuple.Item2;
															cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((item));
															if (num6 >= ((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform)).childCount)
															{
																num = 28;
																break;
															}
															goto IL_2526;
														}
														case 27:
															array = ((UnityEngine.Component)(transform3)).GetComponents<UIStateBinder>();
															num16 = ExprUtility.Multiply((-1691519837), (0));
															goto IL_2be4;
														case 25:
															transform3 = ((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform)).GetChild((num6));
															((GameObject)(((UnityEngine.Component)(transform3)).gameObject)).SetActive((((byte)(1))) != 0);
															((TeamAdjustmentMemberRow)(((UnityEngine.Component)(transform3)).GetComponent<TeamAdjustmentMemberRow>())).BindCharacter((item), (item2));
															button2 = ((UnityEngine.Component)(((Transform)(transform3)).Find((string)("Node_Anim/DragRoot/Normal/Btn_Select")))).GetComponent<Button>();
															uIStateBinder2 = ((GameObject)(((UnityEngine.Component)(button2)).gameObject)).GetComponent<UIStateBinder>();
															if (list.Count != (1))
															{
																num = 30;
																break;
															}
															goto IL_2319;
														case 17:
															((GameObject)(((UnityEngine.Component)(((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform)).GetChild((num17)))).gameObject)).SetActive((((byte)(0))) != 0);
															num17 = ExprUtility.Add((num17), (1));
															goto IL_2532;
														case 3:
															((Transform)(((GameObject)(UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform)))).transform)).SetAsLastSibling();
															goto IL_2c18;
														case 8:
															num10 = 0;
															gameObject = ((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComItem_MemberRectTransform)).gameObject;
															((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
															num17 = list.Count;
															goto IL_2532;
														case 4:
															eDragItemEvent = eDragItemEvent2;
															unityAction = (<>c.<>9__110_3 = (DragItem DragItem) =>
															{
																((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30073), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
															});
															goto IL_2d2f;
														case 10:
														{
															RectTransform rectTransform2 = ((TeamAdjustmentPanelBase)(this)).u_ComRestrictedTitleRectTransform;
															((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).SetActive((((byte)(0))) != 0);
															((Transform)(rectTransform2)).SetParent((Transform)(((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform)).parent), (((byte)(0))) != 0);
															goto IL_2c4c;
														}
														case 31:
															num10 += 1;
															goto IL_2b3b;
														default:
															((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_TeamNumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}/{1}"), (list.Count), (num11))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
															if (((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComRestrictedTitleRectTransform)).gameObject)).activeSelf)
															{
																num = 10;
																break;
															}
															goto IL_2c4c;
														case 24:
															num15 += 1;
															goto IL_23b2;
														case 6:
															((UIStateBinder)(uIStateBinder2)).ApplyState((2));
															goto IL_217a;
														case 26:
															((GameObject)(((UnityEngine.Component)(((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform)).GetChild((num18)))).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
															num18 = ExprUtility.Add((num18), (ExprUtility.Xor((-2097817526), (-2097817525))));
															goto IL_245c;
														case 18:
															num18 = list3.Count;
															goto IL_245c;
														case 0:
															num = ((num16 >= array.Length) ? 12 : 13);
															break;
														case 28:
														{
															obj4 = new <>c__DisplayClass110_2();
															obj4.CS$<>8__locals1 = obj2;
															GameObject gameObject2 = UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform));
															((Transform)(((GameObject)(gameObject2)).transform)).SetAsLastSibling();
															dragItem = ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject2)).transform)).Find((string)("Node_Anim/DragRoot")))).GetOrAddComponent<DragItem>();
															transform2 = ((Transform)(((GameObject)(gameObject2)).transform)).Find((string)("Node_Anim"));
															obj4.dragItemSlot = ((UnityEngine.Component)(((GameObject)(gameObject2)).transform)).GetOrAddComponent<DragItemSlot>();
															dragItem.bCanDrag = (byte)(1) != 0;
															dragItem.MoveX = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
															dragItem.MoveY = (byte)(1) != 0;
															dragItem.curSlot = obj4.dragItemSlot;
															dragItem.Group = dragItemGroup;
															dragItem.DrageArea = ((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform;
															((UnityEventBase)(((DragItem)(dragItem)).OnPointUp)).RemoveAllListeners();
															((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnPointUp)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnTeamMemberPointUp)));
															((UnityEventBase)(((DragItem)(dragItem)).OnStartDrag)).RemoveAllListeners();
															eDragItemEvent = ((DragItem)(dragItem)).OnStartDrag;
															unityAction = <>c.<>9__110_3;
															if (unityAction == null)
															{
																unityAction2 = unityAction;
																eDragItemEvent2 = eDragItemEvent;
																num = 4;
																break;
															}
															goto IL_2d2f;
														}
														case 12:
															obj2.chessID = list2[num9];
															teamMemberDic[((UnityEngine.Object)(((UnityEngine.Component)(transform3)).gameObject)).GetInstanceID()] = obj2.chessID;
															((UnityEventBase)(((Button)(button2)).onClick)).RemoveAllListeners();
															((UnityEngine.Events.UnityEvent)(((Button)(button2)).onClick)).AddListener((UnityAction)(new UnityAction(obj2.<SetInfo>b__2)));
															num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
															num9 += 1;
															goto IL_2740;
														case 21:
															((TeamAdjustmentPanel)(this)).ShowRestrictedTitle((list3.Count - num10), (num10));
															return;
														case 1:
															if (uIStateBinder.savedStates.Count == 3)
															{
																num = 33;
																break;
															}
															goto IL_280b;
														case 15:
															num = ((num18 < ((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform)).childCount) ? 26 : 29);
															break;
														case 16:
															((UIStateBinder)(uIStateBinder2)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
															goto IL_217a;
														case 29:
															num6 = 0;
															num15 = ExprUtility.Multiply((-1691519837), (0));
															goto IL_23b2;
														case 22:
															num = ((num17 >= ((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform)).childCount) ? 35 : 17);
															break;
														case 13:
															uIStateBinder = array[num16];
															if (uIStateBinder.savedStates.Count == 2)
															{
																num = 11;
																break;
															}
															goto IL_2878;
														case 32:
															num = ((num15 >= list3.Count) ? 23 : 2);
															break;
														case 33:
															((UIStateBinder)(uIStateBinder)).ApplyState((num6));
															goto IL_280b;
														case 20:
															num16 += ExprUtility.Xor((-2097817526), (-2097817525));
															goto IL_2be4;
														case 5:
															((UnityEvent<DragItem>)(eDragItemEvent2)).AddListener((UnityAction<DragItem>)(unityAction2));
															obj4.dragItemSlot.curItem = dragItem;
															obj4.dragItemSlot.Group = dragItemGroup;
															obj4.dragItemSlot.SlotArea = ((UnityEngine.Component)(obj4.dragItemSlot)).transform as RectTransform;
															obj4.dragItemSlot.ItemSlot = transform2 as RectTransform;
															obj4.dragItemSlot.ViewPort = ((UnityEngine.Component)(dragItemGroup)).transform as RectTransform;
															((UnityEventBase)(((DragItemSlot)(obj4.dragItemSlot)).OnItemMoveInRange)).RemoveAllListeners();
															((UnityEventBase)(((DragItemSlot)(obj4.dragItemSlot)).OnItemReleaseInRange)).RemoveAllListeners();
															((UnityEvent<DragItem>)(((DragItemSlot)(obj4.dragItemSlot)).OnItemMoveInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj4.<SetInfo>b__4)));
															((UnityEvent<DragItem>)(((DragItemSlot)(obj4.dragItemSlot)).OnItemReleaseInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(obj4.<SetInfo>b__5)));
															goto IL_2526;
														case 34:
															num = ((num9 < list.Count) ? 9 : 18);
															break;
														case 2:
															obj3 = new <>c__DisplayClass110_3();
															obj3.<>4__this = this;
															(num12, num13, obj3.chessID, num14) = list3[num15];
															((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num12));
															if (num6 >= ((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform)).childCount)
															{
																num = 3;
																break;
															}
															goto IL_2c18;
														case 14:
														{
															Transform transform = ((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform)).GetChild((num6));
															((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
															button = ((TeamAdjustmentMemberRow)(((UnityEngine.Component)(transform)).GetComponent<TeamAdjustmentMemberRow>())).BindStandby((num12), (num13), (((((list.Count < num11) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (num14));
															num6 += 1;
															num = ((!num14.HasValue) ? 19 : 31);
															break;
														}
														case 11:
															((UIStateBinder)(uIStateBinder)).ApplyState((0));
															goto IL_2878;
														case 19:
															((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).AddListener((UnityAction)(new UnityAction(obj3.<SetInfo>b__6)));
															goto IL_2b3b;
														case 30:
															if (!((VGame.Battle.Model.TeamExtraBuildData)(extraData)).IsCharacterForceOnStage(((int)((CCharacter)(cCharacter)).IpId)))
															{
																num = 16;
																break;
															}
															goto IL_2319;
														case 23:
															((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI)).SetText((list3.Count - num10));
															if (num10 > ExprUtility.Multiply((-1691519837), (0)))
															{
																num = 21;
																break;
															}
															return;
														case 35:
															{
																dragItemGroup = ((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform)).GetComponent<DragItemGroup>();
																num6 = 0;
																teamMemberDic.Clear();
																num9 = 0;
																goto IL_2740;
															}
															IL_2b3b:
															num = 24;
															break;
															IL_2c4c:
															num = 8;
															break;
															IL_2d2f:
															unityAction2 = unityAction;
															eDragItemEvent2 = eDragItemEvent;
															num = 5;
															break;
															IL_2878:
															num = 1;
															break;
															IL_2c18:
															num = 14;
															break;
															IL_2532:
															num = 22;
															break;
															IL_2526:
															num = 25;
															break;
															IL_280b:
															num = 20;
															break;
															IL_2740:
															num = 34;
															break;
															IL_2319:
															num = 6;
															break;
															IL_2be4:
															num = 0;
															break;
															IL_245c:
															num = 15;
															break;
															IL_217a:
															num = 27;
															break;
															IL_23b2:
															num = 32;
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
											IL_0f1a:
											num = 28;
											break;
											IL_1a0b:
											obj6 = obj7;
											obj8 = obj9;
											obj10 = obj11;
											num30 = num31;
											num32 = num33;
											obj12 = obj13;
											num = 53;
											break;
											IL_1883:
											num29 = num27;
											num = 51;
											break;
											IL_195d:
											obj29 = obj21;
											num48 = num40;
											num46 = num38;
											obj27 = obj19;
											num = 77;
											break;
											IL_1813:
											num54 = num25;
											num = 88;
											break;
											IL_0df7:
											num = 61;
											break;
											IL_0890:
											num = 0;
											break;
											IL_06ca:
											num = 2;
											break;
											IL_0884:
											num = 59;
											break;
											IL_06be:
											num = 4;
											break;
											IL_1821:
											num62 = num55;
											num = 16;
											break;
											IL_18d7:
											num20 = num19;
											num = 63;
											break;
											IL_02fc:
											num = 1;
											break;
											IL_17f5:
											obj25 = text;
											teamAdjustmentPanel = teamAdjustmentPanel2;
											num = 32;
											break;
											IL_18ad:
											num68 = num56;
											num = 85;
											break;
											IL_1805:
											num26 = num71;
											num = 74;
											break;
											IL_04a4:
											num = 24;
											break;
											IL_1999:
											obj41 = obj18;
											obj39 = obj16;
											num67 = num36;
											num65 = num34;
											obj37 = obj14;
											num = 79;
											break;
											IL_16c8:
											num = 69;
											break;
											IL_17d9:
											teamAdjustmentPanel3 = teamAdjustmentPanel4;
											num = 27;
											break;
											IL_0948:
											num = 87;
											break;
											IL_0912:
											num = 9;
											break;
											IL_1901:
											num74 = num51;
											num = 84;
											break;
											IL_0d50:
											num = 13;
											break;
											IL_184b:
											obj5 = obj42;
											num = 40;
											break;
											IL_17bd:
											num75 = num70;
											num = 47;
											break;
											IL_1859:
											num28 = num72;
											num = 35;
											break;
											IL_0503:
											num = 22;
											break;
											IL_192b:
											num24 = num63;
											num = 38;
											break;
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

		private unsafe void OnTeamMemberPointUp(DragItem dragItem)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, int> dictionary = default;
				VGame.Core.Pool.PooledObject<Dictionary<int, int>> pooledObject = VGame.Core.Pool.DictionaryPool<int, int>.Get(out dictionary);
				try
				{
					int num = 1;
					int num3 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							num = ((num3 < stageCount) ? 2 : 3);
							break;
						case 2:
						{
							int key = ((UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform)).GetChild((num3)))).gameObject)).GetInstanceID();
							int key2 = teamMemberDic[key];
							dictionary[key2] = num3 + (1);
							num3 += 1;
							goto IL_00e8;
						}
						default:
							num3 = 0;
							goto IL_00e8;
						case 3:
							{
								TeamSaveData teamSaveData = curSaveData;
								int num2 = boardIdx;
								Dictionary<int, int> dictionary2 = dictionary;
								TraceRt.ViewEnter((ExprUtility.Multiply((1878632343), (-2004864660))));
								((TeamSaveData)(teamSaveData)).FreshTeamIdx((num2), (Dictionary<int, int>)(dictionary2));
								TraceRt.ViewExit();
								((TeamAdjustmentPanel)(this)).ApplyWorkingTeam((EBattleTeamApply)(((byte)2)));
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30071), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
								return;
							}
							IL_00e8:
							num = 0;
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

		private void OnTeamMemberMoveInRange(DragItem item, DragItemSlot slot)
		{
			int num = ((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).GetSiblingIndex();
			int num2 = ((Transform)(((UnityEngine.Component)(slot)).transform)).GetSiblingIndex();
			((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).SetSiblingIndex((num2));
			((Transform)(((UnityEngine.Component)(slot)).transform)).SetSiblingIndex((num));
		}

		private void RemoveMemberFromBoard(int chessID)
		{
			TeamSaveData teamSaveData = curSaveData;
			int num = boardIdx;
			TraceRt.ViewEnter((ExprUtility.Add((1643940029), (-1472784979))));
			((TeamSaveData)(teamSaveData)).RemoveChessFromBoard((num), (chessID));
			TraceRt.ViewExit();
			((TeamAdjustmentPanel)(this)).ApplyWorkingTeam((EBattleTeamApply)(((byte)2)));
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30070), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private void AddMemberToBoard(int chessID)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((430367786));
					UIHelper.ShowTips((string)("芯盒沒有放置空间"), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					goto IL_00c9;
				}
				default:
				{
					TeamSaveData teamSaveData = curSaveData;
					int num2 = boardIdx;
					TraceRt.ViewEnter((ExprUtility.Multiply((-1862379161), (575094844))));
					bool flag = ((TeamSaveData)(teamSaveData)).AddChessOnBoard((num2), (chessID));
					TraceRt.ViewExit();
					num = ((!flag) ? 0 : 1);
					break;
				}
				case 1:
					((TeamAdjustmentPanel)(this)).ApplyWorkingTeam((EBattleTeamApply)(((byte)2)));
					goto IL_00c9;
				case 2:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1641628041), (1701034566))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
						return;
					}
					IL_00c9:
					num = 2;
					break;
				}
			}
		}

		private void SetTacticInfo(GameObject root, EAgainstTag tactic)
		{
			((GameObject)(root)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			Transform transform = ((Transform)(((GameObject)(root)).transform)).Find((string)("Normal"));
			Transform transform2 = ((Transform)(((GameObject)(root)).transform)).Find((string)("Empty"));
			((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			TextMeshProUGUI textMeshProUGUI = ((UnityEngine.Component)(((Transform)(((GameObject)(root)).transform)).Find((string)("Normal/txt_Title")))).GetComponent<TextMeshProUGUI>();
			Image image = ((UnityEngine.Component)(((Transform)(((GameObject)(root)).transform)).Find((string)("Normal/pic_Logo")))).GetComponent<Image>();
			CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)tactic));
			((TMP_Text)(textMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)(1))) != 0);
			((Image)(image)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(root)).transform)).Find((string)("Normal/bg_Cover")))).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void OnClickLabelConfirm()
		{
			((ETTask)(((TeamAdjustmentPanel)(this)).ConfirmLabelAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<ConfirmLabelAsync>d__117))]
		private unsafe ETTask ConfirmLabelAsync()
		{
			<ConfirmLabelAsync>d__117 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsLabelEditCurrent(int version, TeamSaveData saveData)
		{
						goto __obf_state_190_default;
			__obf_state_190_0:
				if (curSaveData == saveData)
				{
					goto __obf_state_190_4;
				}
				goto IL_009b;
			__obf_state_190_2:
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_190_3;
				}
				goto IL_009b;
			__obf_state_190_6:
				if (version == labelViewVersion)
				{
					goto __obf_state_190_0;
				}
				goto IL_009b;
			__obf_state_190_4:
				return (uint)teamId > (uint)(0);
			__obf_state_190_3:
				if (!bInClose)
				{
					goto __obf_state_190_6;
				}
				goto IL_009b;
			__obf_state_190_default:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_190_2;
				}
				goto IL_009b;
			__obf_state_190_1:
				{
					return (byte)(0) != 0;
				}
			IL_009b:
				goto __obf_state_190_1;


		}

		private void SetLabelInputInteractable(bool interactable)
		{
			((Selectable)(((TeamAdjustmentPanelBase)(this)).u_ComInput_LabelTMP_InputField)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
			((Selectable)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_ConfirmUIButton)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
			((Selectable)(((TeamAdjustmentPanelBase)(this)).u_ComBtn_CancelUIButton)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
		}

		private void OnClickLabelCancel()
		{
			((TMP_InputField)(((TeamAdjustmentPanelBase)(this)).u_ComInput_LabelTMP_InputField)).text = (string)("");
			((TeamAdjustmentPanel)(this)).CloseLabelInputView();
		}

		private void EditTeamTag()
		{
			int num = 3;
			UIAnimationAdapter uIAnimationAdapter = default;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					UIAnimationAdapter uIAnimationAdapter2 = ((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform)).GetComponent<UIAnimationAdapter>();
					if ((object)uIAnimationAdapter2 == null)
					{
						uIAnimationAdapter = uIAnimationAdapter2;
						num = 1;
					}
					else
					{
						uIAnimationAdapter = uIAnimationAdapter2;
						num = 2;
					}
					break;
				}
				case 0:
					((CanvasGroup)(canvasGroup)).blocksRaycasts = (((byte)(1))) != 0;
					goto IL_008b;
				case 1:
					return;
				default:
					labelViewVersion += 1;
					((TMP_InputField)(((TeamAdjustmentPanelBase)(this)).u_ComInput_LabelTMP_InputField)).text = (string)(teamTag);
					canvasGroup = ((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_008b;
				case 2:
					{
						((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).Coroutine();
						return;
					}
					IL_008b:
					num = 4;
					break;
				}
			}
		}

		private void CloseLabelInputView()
		{
			int num = 2;
			CanvasGroup canvasGroup = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					((CanvasGroup)(canvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
					goto IL_0088;
				case 3:
					canvasGroup = ((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0088;
				default:
					uIAnimationAdapter = ((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform)).GetComponent<UIAnimationAdapter>();
					num = ((!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				case 4:
					{
						((ETTask)(((TeamAdjustmentPanel)(this)).HideLabelInputViewAsync((UIAnimationAdapter)(uIAnimationAdapter), (labelViewVersion)))).Coroutine();
						return;
					}
					IL_0088:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HideLabelInputViewAsync>d__123))]
		private unsafe ETTask HideLabelInputViewAsync(UIAnimationAdapter anim, int version)
		{
			<HideLabelInputViewAsync>d__123 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.anim = anim;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnLabelInputChange(string text)
		{
						goto __obf_state_191_default;
			__obf_state_191_default:
				if (text.Length > 4)
				{
					goto __obf_state_191_0;
				}
				goto IL_001a;
			__obf_state_191_0:
				((TMP_InputField)(((TeamAdjustmentPanelBase)(this)).u_ComInput_LabelTMP_InputField)).text = (string)(text.Substring(0, ExprUtility.Add((2018297415), (-2018297411))));
				goto IL_001a;
			__obf_state_191_2:
				{
					((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)($"{((TMP_InputField)(((TeamAdjustmentPanelBase)(this)).u_ComInput_LabelTMP_InputField)).text.Length}/4"), (((byte)(1))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_191_2;


		}

		private void OnClickOpenBoard()
		{
						goto __obf_state_192_default;
			__obf_state_192_default:
				if (bNeedGuide)
				{
					goto __obf_state_192_2;
				}
				goto IL_0055;
			__obf_state_192_2:
				((TeamAdjustmentPanel)(this)).SetGuideStage((ExprUtility.Add((2018297415), (-2018297411))));
				goto IL_0055;
			__obf_state_192_0:
				{
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("BoardEditorPanelPanel"), (TeamSaveData)(curSaveData), (teamId), (VGame.Battle.Model.TeamExtraBuildData)(extraData), (eBoardEditorOpenMode)(0), (string)("TeamAdjustmentPanel"), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			IL_0055:
				goto __obf_state_192_0;


		}

		private void OnUIEvent(Evt_UIEvent argv)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TeamAdjustmentPanel)(this)).ShowBattlePreparePanel();
					return;
				case 0:
				{
					((TeamAdjustmentPanel)(this)).SetGuideStage((3));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowScreenSubtitlesText evt_ShowScreenSubtitlesText = new Evt_ShowScreenSubtitlesText
					{
						TextID = 113003,
						Duration = (FP)(10),
						Pos = (SubtitlesPosition)ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((442750179));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowScreenSubtitlesText));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					((TeamAdjustmentPanel)(this)).ShowDetail();
					Log.Info((string)(ZString.Format((string)("[TeamAdjustment] ShowDetailEvent state={0} showDetail={1} panelActive={2} detailActive={3}"), (EPreBattleState)((int)UIState), ((bShowDetail ? ((byte)1) : ((byte)0))) != 0, ((((GameObject)(OwnerGameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0, ((((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewAnimator)).gameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 4:
					if (bNeedGuide)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					((TeamAdjustmentPanel)(this)).ShowInfo();
					return;
				}
				EUIEvent eventName = argv.eventName;
				switch (eventName - (1))
				{
				case EUIEvent.ExitDetail:
					num = 2;
					break;
				default:
					return;
				case EUIEvent.ShowDetail:
					num = 5;
					break;
				case EUIEvent.FocusCellBox:
					num = 1;
					break;
				case EUIEvent.Nan:
					num = 4;
					break;
				}
			}
		}

		private void OnTeamRebuild(Evt_TeamRebuildFinish argv)
		{
			saveBound = (byte)(0) != 0;
			((TeamAdjustmentPanel)(this)).SetInfo();
		}

		private void PVPCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 != 20)
					{
						num = 1;
						break;
					}
					goto IL_0309;
				case 2:
					num = ((elapseTime >= totalTime) ? 9 : 10);
					break;
				case 11:
					((GameObject)(((UnityEngine.Component)(((TeamAdjustmentPanelBase)(this)).u_ComPVPClickCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((TeamAdjustmentPanel)(this)).OnClickComfirmBtn();
					return;
				case 0:
					if (num2 <= 2)
					{
						num = 12;
						break;
					}
					return;
				case 13:
					((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).SetText((string)(ZString.Format((string)("<size=38> {0} </size>秒"), (num2))), (((byte)(1))) != 0);
					goto IL_005f;
				case 6:
					if (num2 >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_005f;
				case 12:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "BattlePreparePanel"
					};
					TraceRt.ViewEnter((0x557985D8 ^ 1267187815));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel2 = new Evt_CloseUIPanel
					{
						PanelName = "BoardEditorPanelPanel"
					};
					TraceRt.ViewEnter((529098191 ^ 0x125E2083));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CloseUIPanel2));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene3 = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel3 = new Evt_CloseUIPanel
					{
						PanelName = "CommonPopupPanel"
					};
					TraceRt.ViewEnter((ExprUtility.Add((-1732469867), (-2130453523))));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_CloseUIPanel3));
					TraceRt.ViewExit();
					if (bShowTeamMember)
					{
						num = 7;
						break;
					}
					goto IL_0097;
				}
				case 9:
					_pvpCountDownId = -1;
					((TeamAdjustmentPanel)(this)).CloseAndStartBattle();
					return;
				case 7:
					((TeamAdjustmentPanel)(this)).SaveWorkingTeam();
					bShowDetail = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ETTask)(((TeamAdjustmentPanel)(this)).HidenTeamMemberPanel((UnityAction)(new UnityAction(AfterHidenTeamMemberPanel))))).Coroutine();
					goto IL_0097;
				case 1:
					if (num2 == 10)
					{
						goto IL_0309;
					}
					num = 6;
					break;
				default:
					if (((Entity)(YIUIComponent.ClientScene)).PVPArenaComp().CurrentPhase != (EPVPArenaPhase)8)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					if (num2 <= 5)
					{
						num = 13;
						break;
					}
					goto IL_005f;
				case 4:
					((TMP_Text)(((TeamAdjustmentPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI)).SetText((string)(ZString.Format((string)("<size=38> {0} </size>秒后开启对战"), (num2))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_005f;
				case 10:
					{
						num2 = Mathf.CeilToInt(((float)residueTime));
						if (num2 != (0x23965891 ^ 597055631))
						{
							num = 5;
							break;
						}
						goto IL_0309;
					}
					IL_005f:
					num = 0;
					break;
					IL_0309:
					num = 4;
					break;
					IL_0097:
					num = 11;
					break;
				}
			}
		}

		private unsafe void OnPVPCountDownUpdate(Evt_PVPCountDownUpdate evt)
		{
			((TeamAdjustmentPanel)(this)).PVPCountDownCallback((((FP*)((nint)(&evt.residueTime)))->AsDouble()), (((FP*)((nint)(&evt.elapseTime)))->AsDouble()), (((FP*)((nint)(&evt.totalTime)))->AsDouble()));
		}

		private static bool ShouldShowRoundExplosion(bool useCultivationIntel, DungeonComponent cultivationDungeon, DungeonComponent dungeonComp, bool bInBattle, int round, int sfID)
		{
			int num;
			if (sfID != 0)
			{
				if (!useCultivationIntel)
				{
					goto IL_005d;
				}
				num = 1;
			}
			else
			{
				num = 3;
			}
			goto IL_000b;
			IL_000b:
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						break;
					}
					goto IL_00ff;
				default:
					return (byte)(0) != 0;
				case 1:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((373919428));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 2;
						continue;
					}
					goto IL_00ff;
				}
				case 4:
					return ((DungeonComponent)(dungeonComp)).IsRoundFeatureUnlock((1)) | bInBattle;
				case 5:
					return ((DungeonComponent)(cultivationDungeon)).IsExplosionPointVisibleByIntel((round));
				case 0:
					num = ((round == (1)) ? 4 : 6);
					continue;
				case 6:
					{
						return ((DungeonComponent)(dungeonComp)).IsRoundFeatureUnlock((round));
					}
					IL_00ff:
					num = 5;
					continue;
				}
				break;
			}
			goto IL_005d;
			IL_005d:
			num = 0;
			goto IL_000b;
		}

		protected override void OnEventClickEditorBtnAction()
		{
		}

		protected override void OnEventClickConfirmBtnAction()
		{
		}

		protected override void OnEventClickDetail1Action()
		{
		}

		public TeamAdjustmentPanel()
		{
			int[] arr = new int[5];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.64D70E51674DAE464E4DDF5A4F58C9AD599482B38C4FDE40D436FB274430DF05), 20, 231, 1113701555);
			guideTextIDList1 = arr;
			finalGuideTextID = 900034;
			guideVolumeTime = (FP)(148753800);
			_pvpCountDownId = -1;
			base..ctor();
		}
	}
}
