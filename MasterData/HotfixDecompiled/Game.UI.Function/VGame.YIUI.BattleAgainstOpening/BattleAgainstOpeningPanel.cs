namespace VGame.YIUI.BattleAgainstOpening
{
	[PanelEvent]
	public sealed class BattleAgainstOpeningPanel : BattleAgainstOpeningPanelBase, IYIUIOpen
	{
		private enum EPhase
		{
			None,
			Stage1,
			Stage2,
			Stage3
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<Item_Against_Buff> <>9__56_1;

			public static Predicate<Item_Against_Buff> <>9__56_2;

			internal bool <PlayFeatureExitAnimationsAndWait>b__56_1(Item_Against_Buff item)
			{
				return ((GameObject)(item.OwnerGameObject)).activeSelf;
			}

			internal bool <PlayFeatureExitAnimationsAndWait>b__56_2(Item_Against_Buff item)
			{
				return ((GameObject)(item.OwnerGameObject)).activeSelf;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <>c__DisplayClass56_0
		{
			public bool againstEndFired;
		}

		[CompilerGenerated]
		private sealed class <IEPlayStage3>d__35 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float duration;

			public BattleAgainstOpeningPanel <>4__this;

			private float <elapsed>5__2;

			private float <validDuration>5__3;

			private float <startMineValue>5__4;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <IEPlayStage3>d__35(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 7;
				int num2 = default;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						battleAgainstOpeningPanel = <>4__this;
						num = ((num2 != 0) ? 3 : 2);
						break;
					case 6:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 3:
						num = ((num2 != (1)) ? 6 : 1);
						break;
					case 2:
						<>1__state = -1;
						<elapsed>5__2 = 1913848805;
						<validDuration>5__3 = Mathf.Max((755033775), (duration));
						<startMineValue>5__4 = Mathf.Clamp01((battleAgainstOpeningPanel.stalemateBarValue));
						((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).SetBarByMineValue((<startMineValue>5__4));
						goto IL_0076;
					case 4:
					{
						<elapsed>5__2 += Time.deltaTime;
						float num3 = Mathf.Clamp01((<elapsed>5__2 / <validDuration>5__3));
						float num4 = Mathf.Lerp((<startMineValue>5__4), (battleAgainstOpeningPanel.targetMineValue), (num3));
						((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).SetBarByMineValue((num4));
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)(1) != 0;
					}
					case 1:
						<>1__state = -1;
						goto IL_0076;
					case 0:
						num = ((<elapsed>5__2 < <validDuration>5__3) ? 4 : 5);
						break;
					case 5:
						{
							((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).SetBarByMineValue((battleAgainstOpeningPanel.targetMineValue));
							battleAgainstOpeningPanel.phaseCoroutineHandle = default;
							((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).OnCompletedCallback();
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0076:
						num = 0;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <IEStalemateLoop>d__33 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public BattleAgainstOpeningPanel <>4__this;

			private float <speed>5__2;

			private float <target>5__3;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <IEStalemateLoop>d__33(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 10;
				float num4 = default;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = default;
				float num6 = default;
				<IEStalemateLoop>d__33 obj2 = default;
				int num5 = default;
				float num2 = default;
				<IEStalemateLoop>d__33 obj3 = default;
				float num7 = default;
				while (true)
				{
					<IEStalemateLoop>d__33 obj;
					float num3;
					switch (num)
					{
					case 8:
						num4 = 1671585825 + battleAgainstOpeningPanel.stalemateOffset;
						num6 = 1671585825 - battleAgainstOpeningPanel.stalemateOffset;
						if (battleAgainstOpeningPanel.stalemateDir <= ExprUtility.Multiply((-1691519837), (0)))
						{
							obj2 = this;
							num = 2;
						}
						else
						{
							obj2 = this;
							num = 1;
						}
						continue;
					case 6:
						if (battleAgainstOpeningPanel.stalemateBarValue > <target>5__3)
						{
							goto IL_00ea;
						}
						goto IL_011e;
					default:
						num5 = <>1__state;
						battleAgainstOpeningPanel = <>4__this;
						num = ((num5 != 0) ? 13 : 5);
						continue;
					case 17:
						<>1__state = -1;
						goto IL_020d;
					case 12:
						if (battleAgainstOpeningPanel.stalemateDir < 0)
						{
							num = 6;
							continue;
						}
						goto IL_011e;
					case 15:
						if (battleAgainstOpeningPanel.stalemateDir > 0)
						{
							num = 11;
							continue;
						}
						goto IL_0201;
					case 2:
						obj = obj2;
						num3 = num6;
						break;
					case 14:
						battleAgainstOpeningPanel.stalemateBarValue = Mathf.Max((<target>5__3), (ExprUtility.Subtract((battleAgainstOpeningPanel.stalemateBarValue), (num2))));
						goto IL_0061;
					case 0:
						return (byte)(0) != 0;
					case 5:
						<>1__state = -1;
						<speed>5__2 = battleAgainstOpeningPanel.stalemateOffset / Mathf.Max((755033775), (battleAgainstOpeningPanel.stalemateHalfDuration));
						goto IL_0279;
					case 11:
						if (battleAgainstOpeningPanel.stalemateBarValue < <target>5__3)
						{
							goto IL_00ea;
						}
						goto IL_0201;
					case 4:
						obj3.<target>5__3 = num7;
						goto IL_020d;
					case 13:
						num = ((num5 == (1)) ? 17 : 0);
						continue;
					case 16:
						num2 = ExprUtility.Multiply((<speed>5__2), (Time.deltaTime));
						num = ((battleAgainstOpeningPanel.stalemateDir <= 0) ? 14 : 3);
						continue;
					case 1:
						obj = obj2;
						num3 = num4;
						break;
					case 3:
						battleAgainstOpeningPanel.stalemateBarValue = Mathf.Min((<target>5__3), (battleAgainstOpeningPanel.stalemateBarValue + num2));
						goto IL_0061;
					case 9:
						((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).SetBarByMineValue((battleAgainstOpeningPanel.stalemateBarValue));
						<>2__current = 338362722;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 7:
						{
							battleAgainstOpeningPanel.stalemateDir = -battleAgainstOpeningPanel.stalemateDir;
							goto IL_0279;
						}
						IL_020d:
						num = 15;
						continue;
						IL_00ea:
						num = 16;
						continue;
						IL_0279:
						num = 8;
						continue;
						IL_0061:
						num = 9;
						continue;
						IL_0201:
						num = 12;
						continue;
						IL_011e:
						num = 7;
						continue;
					}
					num7 = num3;
					obj3 = obj;
					num = 4;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleAgainstOpeningPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = <>4__this;
				bool flag;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 10;
						goto IL_04a1;
					}
					num2 = 5;
					int num5 = default;
					int num4 = default;
					int num7 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					Evt_OnBattleSettlementBrutal evt_OnBattleSettlementBrutal = default;
					List<int> list = default;
					List<int> list2 = default;
					while (true)
					{
						int num6;
						switch (num2)
						{
						case 10:
							if (num5 < ExprUtility.Multiply((-1691519837), (0)))
							{
								goto IL_01f9;
							}
							num2 = 3;
							continue;
						case 7:
							num4 = num7;
							num5 = BattleAgainstOpeningPanel.OtherTeamIndex((BattleWorldSnapshot)(battleWorldSnapshot), (num4));
							if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 10;
								continue;
							}
							goto IL_01f9;
						case 4:
							evt_OnBattleSettlementBrutal = ((BattleViewWorldComponent)(UnitViewRegistry.Current)).OpeningAgainstStage;
							num2 = ((evt_OnBattleSettlementBrutal.Stage != 0) ? 8 : 9);
							continue;
						case 9:
							flag = (byte)(0) != 0;
							goto end_IL_0037;
						default:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((499322876));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0225;
						}
						case 0:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0037;
						case 11:
							num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
							goto IL_0244;
						case 2:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0037;
						case 8:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
							{
								num2 = 11;
								continue;
							}
							num6 = -1;
							goto IL_0244;
						case 6:
							if (!((BattleWorldSnapshot)(battleWorldSnapshot)).BattleEnd)
							{
								num2 = 1;
								continue;
							}
							goto IL_0225;
						case 1:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).LastAgainstWinnerTeamId != -1)
							{
								num2 = 4;
								continue;
							}
							goto IL_0225;
						case 3:
							{
								((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).ResetState();
								int num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
								battleAgainstOpeningPanel.isFirstAgainst = ((BattleWorldSnapshot)(battleWorldSnapshot)).LastAgainstIsFirst;
								((GameObject)(((UnityEngine.Component)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComLoopScroll_BlueRectTransform)).gameObject)).SetActive(((battleAgainstOpeningPanel.isFirstAgainst ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((UnityEngine.Component)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComLoopScroll_RedRectTransform)).gameObject)).SetActive(((battleAgainstOpeningPanel.isFirstAgainst ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIItem_BrustPoint_Tips.OwnerGameObject)).SetActive(((battleAgainstOpeningPanel.isFirstAgainst ? ((byte)1) : ((byte)0))) != 0);
								EAgainstTag eAgainstTag = BattleAgainstOpeningPanel.TacticOfRound((BattleWorldSnapshot)(battleWorldSnapshot), (num4), (num3));
								EAgainstTag eAgainstTag2 = BattleAgainstOpeningPanel.TacticOfRound((BattleWorldSnapshot)(battleWorldSnapshot), (num5), (num3));
								((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIMineCard)).SetAgainstTag((EAgainstTag)((int)eAgainstTag));
								((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIEnemyCard)).SetAgainstTag((EAgainstTag)((int)eAgainstTag2));
								((Item_BrustPoint_Tips)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIItem_BrustPoint_Tips)).ShowAgainstTag((BattleWorldSnapshot)(battleWorldSnapshot));
								VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
								try
								{
									switch (0)
									{
									default:
									{
										VGame.Core.Pool.PooledObject<List<int>> pooledObject2 = VGame.Core.Pool.ListPool<int>.Get(out list2);
										try
										{
											switch (0)
											{
											default:
												BattleAgainstOpeningPanel.FillFeatureIds((BattleWorldSnapshot)(battleWorldSnapshot), (num4), (EAgainstTag)((int)eAgainstTag), (List<int>)(list));
												BattleAgainstOpeningPanel.FillFeatureIds((BattleWorldSnapshot)(battleWorldSnapshot), (num5), (EAgainstTag)((int)eAgainstTag2), (List<int>)(list2));
												((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).RefreshFeatureItems((RectTransform)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComMineFeatureRectTransform), (List<int>)(list), (List<Item_Against_Buff>)(battleAgainstOpeningPanel.mineFeatureItems));
												((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).RefreshFeatureItems((RectTransform)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComEnemyFeatureRectTransform), (List<int>)(list2), (List<Item_Against_Buff>)(battleAgainstOpeningPanel.enemyFeatureItems));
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
												case 1:
													((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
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
												goto IL_0468;
											}
											break;
										case 0:
											((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0468:
										num2 = 0;
									}
								}
								num2 = 5;
								break;
							}
							IL_0225:
							num2 = 0;
							continue;
							IL_01f9:
							num2 = 2;
							continue;
							IL_0244:
							num7 = num6;
							num2 = 7;
							continue;
						}
						goto IL_04a1;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_04a1:
					BattleAgainstOpeningPanel battleAgainstOpeningPanel2 = default;
					float targetMineValue = default;
					int num10 = default;
					int num11 = default;
					ETTask eTTask2 = default;
					BattleAgainstOpeningPanel battleAgainstOpeningPanel4 = default;
					while (true)
					{
						BattleAgainstOpeningPanel battleAgainstOpeningPanel3;
						float num12;
						switch (num2)
						{
						case 4:
						{
							battleAgainstOpeningPanel2.targetMineValue = targetMineValue;
							battleAgainstOpeningPanel.stalemateOffset = Mathf.Clamp((ExprUtility.Divide((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).QTERoleTimeline), (-1148162845))), (1913848805), (1671585825));
							battleAgainstOpeningPanel.stalemateHalfDuration = Mathf.Max((755033775), (((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).QTERoleSpeed));
							battleAgainstOpeningPanel.stalemateBarValue = 1671585825;
							battleAgainstOpeningPanel.stalemateDir = 1;
							((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).SetBarByMineValue((1671585825));
							Log.Info((string)(ZString.Format((string)("BattleAgainstOpeningPanel team1Score:{0} team2Score:{1} selfIsWin:{2} stage:{3} duration:{4}"), (num10), (num11), ((battleAgainstOpeningPanel.selfIsWin ? ((byte)1) : ((byte)0))) != 0, (evt_OnBattleSettlementBrutal.Stage), (evt_OnBattleSettlementBrutal.Duration))));
							battleAgainstOpeningPanel.currentPhase = (EPhase)(1);
							((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).RegisterBattleEvents();
							ETTask eTTask = ((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).PlayOpenAnimations();
							((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).OnOpeningStage((evt_OnBattleSettlementBrutal));
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_073b;
						}
						case 0:
							num10 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore1;
							num11 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore0;
							goto IL_0639;
						case 2:
							((ETTask)(eTTask2)).GetResult();
							num2 = ((battleAgainstOpeningPanel.currentPhase == EPhase.None) ? 6 : 11);
							continue;
						case 10:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_073b;
						case 1:
							battleAgainstOpeningPanel3 = battleAgainstOpeningPanel4;
							num12 = 1908845755;
							goto IL_0825;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
						{
							int num13 = ((BattleWorldSnapshot)(battleWorldSnapshot)).LastAgainstWinnerTeamId;
							battleAgainstOpeningPanel.selfIsWin = num13 == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
							if (!battleAgainstOpeningPanel.selfIsWin)
							{
								battleAgainstOpeningPanel4 = battleAgainstOpeningPanel;
								num2 = 9;
							}
							else
							{
								battleAgainstOpeningPanel4 = battleAgainstOpeningPanel;
								num2 = 1;
							}
							continue;
						}
						case 9:
							battleAgainstOpeningPanel3 = battleAgainstOpeningPanel4;
							num12 = 1913848805;
							goto IL_0825;
						case 7:
							num10 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore0;
							num11 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRoundScore1;
							goto IL_0639;
						default:
						{
							BattleWorldTeam battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num4));
							BattleWorldTeam battleWorldTeam2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num5));
							int num8 = (int)(long)(battleWorldTeam.AgainstNum);
							int num9 = (int)(long)(battleWorldTeam2.AgainstNum);
							((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIItem_Against_Bar)).SetScore((num8), (num9));
							num2 = ((num4 == 0) ? 7 : 0);
							continue;
						}
						case 6:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 11:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_073b:
							num2 = 2;
							continue;
							IL_0639:
							num2 = 3;
							continue;
							IL_0825:
							targetMineValue = num12;
							battleAgainstOpeningPanel2 = battleAgainstOpeningPanel3;
							num2 = 4;
							continue;
						}
						break;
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
		private struct <PlayCloseAnimationAndClose>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstOpeningPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (battleAgainstOpeningPanel.isFirstAgainst)
							{
								num2 = 4;
								continue;
							}
							goto IL_0189;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
							{
								Type = (EGuideTriggerType)(4),
								Args = GuideTriggerArgs.ForGuideNotify((ExprUtility.Add((210785749), (-203785747))), (0))
							};
							TraceRt.ViewEnter((217082103));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
							TraceRt.ViewExit();
							goto IL_0189;
						}
						case 1:
							eTTask = ((ETTask)(((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).PlayCloseAnimations())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00be;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								BattleScriptComponentViewSystem.SwitchBattleHud((Scene)(YIUIComponent.ClientScene), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
								((BasePanel)(battleAgainstOpeningPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
								break;
							}
							IL_00be:
							num2 = 5;
							continue;
							IL_0189:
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
		private struct <PlayCloseAnimations>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstOpeningPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 0);
					ETTask eTTask = default;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((list.ToArray())))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_019c;
						default:
							((Animator)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComBattleAgainstOpeningPanelAnimator)).speed = (1908845755);
							list = new List<ETTask>
							{
								((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIMineCard)).Hide(),
								((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIEnemyCard)).Hide(),
								((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIItem_Against_Bar)).Hide(),
								((Animator)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComBattleAgainstOpeningPanelAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Hide), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0)
							};
							if (battleAgainstOpeningPanel.isFirstAgainst)
							{
								num2 = 3;
								continue;
							}
							goto IL_01c0;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							list.Add(((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).PlayFeatureExitAnimationsAndWait());
							list.Add(((Item_BrustPoint_Tips)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIItem_BrustPoint_Tips)).Hide());
							goto IL_01c0;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019c;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_019c:
							num2 = 4;
							continue;
							IL_01c0:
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
		private struct <PlayFeatureExitAnimationsAndWait>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstOpeningPanel <>4__this;

			private <>c__DisplayClass56_0 <>8__1;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private List<ETTask> <tasks>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = <>4__this;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_009c;
							}
							break;
						case 0:
							((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).SetFeatureLayoutEnabled((((byte)(0))) != 0);
							<>8__1.againstEndFired = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						break;
						IL_009c:
						num2 = 0;
					}
					try
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									goto IL_00be;
								}
								break;
							case 1:
								<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out <tasks>5__3);
								break;
							}
							break;
							IL_00be:
							num2 = 1;
						}
						try
						{
							num2 = ((num != 0) ? 28 : 22);
							ETTask eTTask2 = default;
							List<Item_Against_Buff> list2 = default;
							int num5 = default;
							Predicate<Item_Against_Buff> match = default;
							Predicate<Item_Against_Buff> match2 = default;
							List<Item_Against_Buff> list4 = default;
							ETTask eTTask3 = default;
							ETTask eTTask4 = default;
							bool flag2 = default;
							int num3 = default;
							ETTask eTTask = default;
							int num4 = default;
							Item_Against_Buff item_Against_Buff2 = default;
							int num6 = default;
							Item_Against_Buff item_Against_Buff = default;
							while (true)
							{
								List<Item_Against_Buff> list;
								Predicate<Item_Against_Buff> predicate;
								List<Item_Against_Buff> list3;
								Predicate<Item_Against_Buff> predicate2;
								switch (num2)
								{
								case 13:
									if (battleAgainstOpeningPanel.selfIsWin)
									{
										num2 = 21;
										continue;
									}
									goto IL_0551;
								case 15:
									if (<tasks>5__3.Count > ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 18;
										continue;
									}
									goto end_IL_010e;
								case 11:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 20:
									list = list2;
									predicate = (<>c.<>9__56_1 = (Item_Against_Buff item) => ((GameObject)(item.OwnerGameObject)).activeSelf);
									goto IL_0704;
								case 27:
									num5 = Mathf.Min((ExprUtility.Add((list2.FindLastIndex(match)), (1))), (5));
									list3 = battleAgainstOpeningPanel.enemyFeatureItems;
									predicate2 = <>c.<>9__56_2;
									if (predicate2 == null)
									{
										match2 = predicate2;
										list4 = list3;
										num2 = 17;
										continue;
									}
									break;
								case 12:
									eTTask3 = eTTask4;
									flag2 = (byte)(1) != 0;
									goto IL_0427;
								case 23:
									num3 = 0;
									goto IL_026c;
								default:
									num2 = ((num != (1)) ? 3 : 1);
									continue;
								case 5:
									((ETTask)(eTTask2)).GetResult();
									{
										static void FireAgainstEnd(ref BattleAgainstOpeningPanel.<>c__DisplayClass56_0 reference)
												{
													int num = 1;
													while (true)
													{
														switch (num)
														{
														default:
															if (reference.againstEndFired)
															{
																return;
															}
															break;
														case 0:
															reference.againstEndFired = (byte)(1) != 0;
															((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
															return;
														}
														num = 0;
													}
												}
										FireAgainstEnd(ref <>8__1);
									}
									goto IL_035f;
								case 18:
									eTTask2 = ((ETTask)(ETTaskHelper.WaitAll((<tasks>5__3.ToArray())))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 24;
										continue;
									}
									goto IL_055d;
								case 1:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_055d;
								case 26:
									num3 += 1;
									goto IL_026c;
								case 21:
									eTTask3 = eTTask;
									flag2 = (byte)(1) != 0;
									goto IL_0301;
								case 0:
									num4 += 1;
									goto IL_02e9;
								case 6:
									<tasks>5__3.Add(eTTask4);
									goto IL_0427;
								case 17:
									list3 = list4;
									predicate2 = (<>c.<>9__56_2 = (Item_Against_Buff item) => ((GameObject)(item.OwnerGameObject)).activeSelf);
									break;
								case 2:
									eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 11;
										continue;
									}
									goto IL_041b;
								case 8:
									<tasks>5__3.Add(eTTask);
									goto IL_0301;
								case 19:
									item_Against_Buff2 = battleAgainstOpeningPanel.mineFeatureItems[num4];
									if (((GameObject)(item_Against_Buff2.OwnerGameObject)).activeSelf)
									{
										num2 = 16;
										continue;
									}
									goto IL_0301;
								case 25:
									((ETTask)(eTTask2)).GetResult();
									goto end_IL_010e;
								case 10:
									num6 = Mathf.Min((list4.FindLastIndex(match2) + (1)), (5));
									num4 = 0;
									goto IL_02e9;
								case 14:
									if (num3 < battleAgainstOpeningPanel.enemyFeatureItems.Count)
									{
										num2 = 9;
										continue;
									}
									if (flag2)
									{
										num2 = 2;
										continue;
									}
									goto IL_035f;
								case 4:
									if (!battleAgainstOpeningPanel.selfIsWin)
									{
										num2 = 12;
										continue;
									}
									goto IL_031f;
								case 7:
								{
									bool flag3 = num3 == num6 / 2;
									eTTask4 = ((Item_Against_Buff)(item_Against_Buff)).PlayExitAnimation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((((battleAgainstOpeningPanel.selfIsWin ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? ((byte)1) : ((byte)0))) != 0);
									if (flag3)
									{
										num2 = 4;
										continue;
									}
									goto IL_031f;
								}
								case 24:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 3:
									eTTask3 = null;
									flag2 = (byte)(0) != 0;
									list = battleAgainstOpeningPanel.mineFeatureItems;
									predicate = <>c.<>9__56_1;
									if (predicate == null)
									{
										match = predicate;
										list2 = list;
										num2 = 20;
										continue;
									}
									goto IL_0704;
								case 22:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_041b;
								case 29:
									num2 = ((num4 < battleAgainstOpeningPanel.mineFeatureItems.Count) ? 19 : 23);
									continue;
								case 16:
								{
									bool flag = num4 == ExprUtility.Divide((num5), (2));
									eTTask = ((Item_Against_Buff)(item_Against_Buff2)).PlayExitAnimation((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((battleAgainstOpeningPanel.selfIsWin ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
									if (flag)
									{
										num2 = 13;
										continue;
									}
									goto IL_0551;
								}
								case 9:
									{
										item_Against_Buff = battleAgainstOpeningPanel.enemyFeatureItems[num3];
										if (((GameObject)(item_Against_Buff.OwnerGameObject)).activeSelf)
										{
											num2 = 7;
											continue;
										}
										goto IL_0427;
									}
									IL_035f:
									num2 = 15;
									continue;
									IL_0551:
									num2 = 8;
									continue;
									IL_026c:
									num2 = 14;
									continue;
									IL_031f:
									num2 = 6;
									continue;
									IL_0427:
									num2 = 26;
									continue;
									IL_0704:
									match = predicate;
									list2 = list;
									num2 = 27;
									continue;
									IL_041b:
									num2 = 5;
									continue;
									IL_02e9:
									num2 = 29;
									continue;
									IL_0301:
									num2 = 0;
									continue;
									IL_055d:
									num2 = 25;
									continue;
								}
								match2 = predicate2;
								list4 = list3;
								num2 = 10;
								continue;
								end_IL_010e:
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
										goto IL_074e;
									}
									break;
								case 0:
									((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_074e:
								num2 = 0;
							}
						}
						switch (0)
						{
						default:
							<__tasks>5__2 = default;
							<tasks>5__3 = null;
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
								((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).SetFeatureLayoutEnabled((((byte)(1))) != 0);
								{
									static void FireAgainstEnd(ref BattleAgainstOpeningPanel.<>c__DisplayClass56_0 reference)
											{
												int num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														if (reference.againstEndFired)
														{
															return;
														}
														break;
													case 0:
														reference.againstEndFired = (byte)(1) != 0;
														((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
														return;
													}
													num = 0;
												}
											}
									FireAgainstEnd(ref <>8__1);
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
		private struct <PlayFeatureShowAnimations>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstOpeningPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 9 : 10);
						int num4 = default;
						Item_Against_Buff item_Against_Buff = default;
						int num3 = default;
						Item_Against_Buff item_Against_Buff2 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num4 += 1;
								goto IL_02aa;
							case 2:
								list.Add(((Item_Against_Buff)(item_Against_Buff)).PlayShowAnimation());
								goto IL_00b5;
							case 7:
								num2 = ((num3 < battleAgainstOpeningPanel.mineFeatureItems.Count) ? 0 : 11);
								break;
							case 6:
								item_Against_Buff2 = battleAgainstOpeningPanel.enemyFeatureItems[num4];
								if (((GameObject)(item_Against_Buff2.OwnerGameObject)).activeSelf)
								{
									num2 = 13;
									break;
								}
								goto IL_0223;
							case 8:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_0104;
							case 5:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_006d;
							case 11:
								num4 = 0;
								goto IL_02aa;
							case 12:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((list.ToArray())))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 14;
									break;
								}
								goto IL_00f8;
							default:
								num3 = 0;
								goto IL_0104;
							case 14:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 13:
								list.Add(((Item_Against_Buff)(item_Against_Buff2)).PlayShowAnimation());
								goto IL_0223;
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f8;
							case 1:
								num2 = ((num4 >= battleAgainstOpeningPanel.enemyFeatureItems.Count) ? 4 : 6);
								break;
							case 4:
								if (list.Count > 0)
								{
									num2 = 12;
									break;
								}
								goto end_IL_006d;
							case 0:
								{
									item_Against_Buff = battleAgainstOpeningPanel.mineFeatureItems[num3];
									if (((GameObject)(item_Against_Buff.OwnerGameObject)).activeSelf)
									{
										num2 = 2;
										break;
									}
									goto IL_00b5;
								}
								IL_0223:
								num2 = 3;
								break;
								IL_02aa:
								num2 = 1;
								break;
								IL_00f8:
								num2 = 5;
								break;
								IL_0104:
								num2 = 7;
								break;
								IL_00b5:
								num2 = 8;
								break;
							}
							continue;
							end_IL_006d:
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
									goto IL_033c;
								}
								break;
							case 0:
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_033c:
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
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__tasks>5__2 = default;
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
		private struct <PlayLoserHideAndDeactivate>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstOpeningPanel <>4__this;

			private bool <isBlueLoser>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					object obj = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0065;
						case 2:
							((GameObject)(((UnityEngine.Component)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComPanel_Deco_RedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0034;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<isBlueLoser>5__2 = (battleAgainstOpeningPanel.selfIsWin ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							obj = ((!<isBlueLoser>5__2) ? "Red_Hide" : "Blue_Hide");
							num2 = 0;
							break;
						case 6:
							((GameObject)(((UnityEngine.Component)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComPanel_Deco_BlueRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0034;
						case 1:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!<isBlueLoser>5__2) ? 2 : 6);
							break;
						case 0:
							{
								string text = (string)obj;
								eTTask = ((ETTask)(((Animator)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComBattleAgainstOpeningPanelAnimator)).PlayAndWaitAnimation((string)(text), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									break;
								}
								goto IL_0065;
							}
							IL_0065:
							num2 = 1;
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
		private struct <PlayOpenAnimations>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleAgainstOpeningPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleAgainstOpeningPanel battleAgainstOpeningPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((Animator)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComBattleAgainstOpeningPanelAnimator)).speed = (1908845755);
							((GameObject)(((UnityEngine.Component)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComPanel_Deco_BlueRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							((GameObject)(((UnityEngine.Component)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComPanel_Deco_RedRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							list = new List<ETTask>
							{
								((Animator)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComBattleAgainstOpeningPanelAnimator)).PlayAndWaitAnimation((string)(UIAnimNameDefine.Show), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0),
								((Animator)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_ComBattleAgainstOpeningPanelAnimator)).PlayAndWaitAnimation((string)("RBShow"), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0),
								((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIMineCard)).Show(),
								((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIEnemyCard)).Show(),
								((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIItem_Against_Bar)).Show()
							};
							if (battleAgainstOpeningPanel.isFirstAgainst)
							{
								num2 = 2;
								continue;
							}
							goto IL_0254;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0061;
						case 4:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((list.ToArray())))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0061;
						case 2:
							list.Add(((Item_BrustPoint_Tips)(((BattleAgainstOpeningPanelBase)(battleAgainstOpeningPanel)).u_UIItem_BrustPoint_Tips)).Show());
							list.Add(((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).PlayFeatureShowAnimations());
							goto IL_0254;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0254:
							num2 = 4;
							continue;
							IL_0061:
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

		private const float defaultBarValue = 0.5f;

		private const float minStageDuration = 0.01f;

		private const int maxFeatureDisplayCount = 5;

		private const string animRBShow = "RBShow";

		private const string animBlueHide = "Blue_Hide";

		private const string animRedHide = "Red_Hide";

		private bool selfIsWin;

		private bool isFirstAgainst;

		private float targetMineValue;

		private float stalemateOffset;

		private float stalemateHalfDuration;

		private float stalemateBarValue;

		private int stalemateDir;

		private CoroutineHandle phaseCoroutineHandle;

		private CoroutineHandle stalemateCoroutineHandle;

		private EPhase currentPhase;

		private readonly List<Item_Against_Buff> mineFeatureItems = new List<Item_Against_Buff>();

		private readonly List<Item_Against_Buff> enemyFeatureItems = new List<Item_Against_Buff>();

		private bool isPaused;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnClose()
		{
			((BattleAgainstOpeningPanel)(this)).StopAll();
			((BaseWindow)(this)).OnClose();
		}

		protected override void OnDestroy()
		{
			((BattleAgainstOpeningPanel)(this)).StopAll();
			((BattleAgainstOpeningPanel)(this)).ClearFeatureItems();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__24))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayOpenAnimations>d__25))]
		private unsafe ETTask PlayOpenAnimations()
		{
			<PlayOpenAnimations>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetPaused(bool paused)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					((BattleAgainstOpeningPanel)(this)).PauseAllTimeRelatedOperations();
					return;
				case 1:
					if (currentPhase == EPhase.None)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (isPaused != paused)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					isPaused = paused;
					num = ((!paused) ? 3 : 4);
					break;
				case 3:
					((BattleAgainstOpeningPanel)(this)).ResumeAllTimeRelatedOperations();
					return;
				}
			}
		}

		private void PauseAllTimeRelatedOperations()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					Timing.PauseCoroutines((phaseCoroutineHandle));
					goto IL_0045;
				default:
					num = ((currentPhase == (EPhase)3) ? 2 : 1);
					break;
				case 1:
					if ((stalemateCoroutineHandle) != (default))
					{
						num = 0;
						break;
					}
					goto IL_0045;
				case 0:
					Timing.PauseCoroutines((stalemateCoroutineHandle));
					goto IL_0045;
				case 3:
					{
						((Animator)(((BattleAgainstOpeningPanelBase)(this)).u_ComBattleAgainstOpeningPanelAnimator)).speed = (1913848805);
						((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(this)).u_UIMineCard)).FreezeLoopKeepCurrentFrame();
						((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(this)).u_UIEnemyCard)).FreezeLoopKeepCurrentFrame();
						((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).FreezeLoopKeepCurrentFrame();
						((Item_BrustPoint_Tips)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_BrustPoint_Tips)).FreezeLoopKeepCurrentFrame();
						return;
					}
					IL_0045:
					num = 3;
					break;
				}
			}
		}

		private void ResumeAllTimeRelatedOperations()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					Timing.ResumeCoroutines((stalemateCoroutineHandle));
					goto IL_0047;
				case 0:
					Timing.ResumeCoroutines((phaseCoroutineHandle));
					return;
				default:
					((Animator)(((BattleAgainstOpeningPanelBase)(this)).u_ComBattleAgainstOpeningPanelAnimator)).speed = (1908845755);
					num = ((currentPhase == (EPhase)3) ? 0 : 2);
					break;
				case 2:
					((Animator)(((Item_Against_CardBase)(((BattleAgainstOpeningPanelBase)(this)).u_UIMineCard)).u_ComItem_Against_CardAnimator)).speed = (1908845755);
					((Animator)(((Item_Against_CardBase)(((BattleAgainstOpeningPanelBase)(this)).u_UIEnemyCard)).u_ComItem_Against_CardAnimator)).speed = (1908845755);
					((Animator)(((Item_Against_BarBase)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).u_ComItem_Against_BarAnimator)).speed = (1908845755);
					((Animator)(((Item_IndicatorBase)(((Item_Against_BarBase)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).u_UISlot_Item_Indicator)).u_ComItem_IndicatorAnimator)).speed = (1908845755);
					((Animator)(((Item_BrustPoint_TipsBase)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_BrustPoint_Tips)).u_ComItem_BrustPoint_TipsAnimator)).speed = (1908845755);
					if ((stalemateCoroutineHandle) != (default))
					{
						num = 3;
						break;
					}
					goto IL_0047;
				case 1:
					{
						((BattleAgainstOpeningPanel)(this)).OnOpeningStage((((BattleViewWorldComponent)(UnitViewRegistry.Current)).OpeningAgainstStage));
						return;
					}
					IL_0047:
					num = 1;
					break;
				}
			}
		}

		private void OnOpeningStage(Evt_OnBattleSettlementBrutal stage)
		{
			int num = 2;
			EPhase stage2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleAgainstOpeningPanel)(this)).StartStage2();
					return;
				case 6:
					if (stage.Stage <= (int)currentPhase)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					if (isPaused)
					{
						return;
					}
					num = 6;
					break;
				case 4:
					stage2 = (EPhase)stage.Stage;
					num = ((stage2 == (EPhase)2) ? 1 : 3);
					break;
				case 3:
					if (stage2 != (EPhase)3)
					{
						return;
					}
					num = 5;
					break;
				default:
					if (!stage.IsOpening)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					((BattleAgainstOpeningPanel)(this)).StartStage3((stage.Duration));
					return;
				}
			}
		}

		private void StartStage2()
		{
			int num = 2;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
				{
					EGuideType eGuideType = (EGuideType)num3;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
					{
						Type = (EGuideTriggerType)(4),
						Args = GuideTriggerArgs.ForGuideNotify(((int)eGuideType), (0))
					};
					TraceRt.ViewEnter((ExprUtility.Xor((-621576178), (-559722453))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
					TraceRt.ViewExit();
					goto IL_00cc;
				}
				case 4:
					if (selfIsWin)
					{
						num = 1;
						break;
					}
					num2 = 7000001;
					goto IL_0101;
				default:
					currentPhase = (EPhase)2;
					if (isFirstAgainst)
					{
						num = 4;
						break;
					}
					goto IL_00cc;
				case 1:
					num2 = 7000007;
					goto IL_0101;
				case 0:
					{
						((BattleAgainstOpeningPanel)(this)).StartAllLoop();
						((BattleAgainstOpeningPanel)(this)).StartStalemateLoop();
						return;
					}
					IL_00cc:
					num = 0;
					break;
					IL_0101:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}

		private void StartStalemateLoop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (stalemateOffset <= 1913848805)
					{
						return;
					}
					break;
				case 0:
					stalemateCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((BattleAgainstOpeningPanel)(this)).IEStalemateLoop()));
					return;
				}
				num = 0;
			}
		}

		private void StopStalemateLoop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((stalemateCoroutineHandle) != (default))
					{
						break;
					}
					return;
				case 0:
					Timing.KillCoroutines((stalemateCoroutineHandle));
					stalemateCoroutineHandle = default;
					return;
				}
				num = 0;
			}
		}

		[IteratorStateMachine(typeof(<IEStalemateLoop>d__33))]
		private IEnumerator<float> IEStalemateLoop()
		{
			return new <IEStalemateLoop>d__33(0)
			{
				<>4__this = this
			};
		}

		private void StartStage3(float duration)
		{
			currentPhase = (EPhase)3;
			((BattleAgainstOpeningPanel)(this)).StopStalemateLoop();
			((BattleAgainstOpeningPanel)(this)).ShowStage3ResultDeco();
			((BattleAgainstOpeningPanel)(this)).FreezeAllLoopKeepCurrentFrame();
			phaseCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((BattleAgainstOpeningPanel)(this)).IEPlayStage3((duration))));
		}

		[IteratorStateMachine(typeof(<IEPlayStage3>d__35))]
		private IEnumerator<float> IEPlayStage3(float duration)
		{
			return new <IEPlayStage3>d__35(0)
			{
				<>4__this = this,
				duration = duration
			};
		}

		private void RefreshScoreState(int mineScore, int enemyScore)
		{
			int num = 3;
			BattleAgainstOpeningPanel battleAgainstOpeningPanel3 = default;
			BattleAgainstOpeningPanel battleAgainstOpeningPanel = default;
			float num2 = default;
			while (true)
			{
				BattleAgainstOpeningPanel battleAgainstOpeningPanel2;
				float num3;
				switch (num)
				{
				case 0:
					battleAgainstOpeningPanel2 = battleAgainstOpeningPanel3;
					num3 = 1908845755;
					goto IL_0074;
				case 1:
					battleAgainstOpeningPanel2 = battleAgainstOpeningPanel3;
					num3 = 1913848805;
					goto IL_0074;
				case 2:
					{
						battleAgainstOpeningPanel.targetMineValue = num2;
						return;
					}
					IL_0074:
					num2 = num3;
					battleAgainstOpeningPanel = battleAgainstOpeningPanel2;
					num = 2;
					continue;
				}
				((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).SetScore((mineScore), (enemyScore));
				selfIsWin = mineScore > enemyScore;
				if (!selfIsWin)
				{
					battleAgainstOpeningPanel3 = this;
					num = 1;
				}
				else
				{
					battleAgainstOpeningPanel3 = this;
					num = 0;
				}
			}
		}

		private void SetBarByMineValue(float mineValue)
		{
			float num = Mathf.Clamp01((mineValue));
			((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).SetBarValue((num), (1908845755 - num));
		}

		private void StartAllLoop()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Animator)(((BattleAgainstOpeningPanelBase)(this)).u_ComBattleAgainstOpeningPanelAnimator)).speed = (1908845755);
					((Animator)(((BattleAgainstOpeningPanelBase)(this)).u_ComBattleAgainstOpeningPanelAnimator)).Play((string)(UIAnimNameDefine.Loop));
					((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(this)).u_UIMineCard)).StartLoop();
					((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(this)).u_UIEnemyCard)).StartLoop();
					((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).StartLoop();
					if (isFirstAgainst)
					{
						break;
					}
					return;
				case 1:
					((Item_BrustPoint_Tips)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_BrustPoint_Tips)).StartLoop();
					return;
				}
				num = 1;
			}
		}

		private void FreezeAllLoopKeepCurrentFrame()
		{
			((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(this)).u_UIMineCard)).FreezeLoopKeepCurrentFrame();
			((Item_Against_Card)(((BattleAgainstOpeningPanelBase)(this)).u_UIEnemyCard)).FreezeLoopKeepCurrentFrame();
			((Item_Against_Bar)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).FreezeLoopKeepCurrentFrame();
			((Item_BrustPoint_Tips)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_BrustPoint_Tips)).FreezeLoopKeepCurrentFrame();
		}

		private void ShowStage3ResultDeco()
		{
			((ETTask)(((BattleAgainstOpeningPanel)(this)).PlayLoserHideAndDeactivate())).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayLoserHideAndDeactivate>d__41))]
		private unsafe ETTask PlayLoserHideAndDeactivate()
		{
			<PlayLoserHideAndDeactivate>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StopPhaseCoroutine()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((phaseCoroutineHandle) != (default))
					{
						break;
					}
					return;
				case 1:
					Timing.KillCoroutines((phaseCoroutineHandle));
					phaseCoroutineHandle = default;
					return;
				}
				num = 1;
			}
		}

		private void ResetState()
		{
			((BattleAgainstOpeningPanel)(this)).StopAll();
			isPaused = (byte)(0) != 0;
			stalemateBarValue = 1671585825;
			stalemateDir = 1;
			((BattleAgainstOpeningPanel)(this)).SetFeatureLayoutEnabled((((byte)(1))) != 0);
			((BattleAgainstOpeningPanel)(this)).SetBarByMineValue((1671585825));
		}

		private void StopAll()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (currentPhase == EPhase.None)
					{
						return;
					}
					break;
				case 1:
					((BattleAgainstOpeningPanel)(this)).UnregisterBattleEvents();
					((BattleAgainstOpeningPanel)(this)).StopPhaseCoroutine();
					((BattleAgainstOpeningPanel)(this)).StopStalemateLoop();
					currentPhase = (EPhase)(0);
					return;
				}
				num = 1;
			}
		}

		private void RegisterBattleEvents()
		{
			int num = 2;
			object obj3 = default;
			Scene scene = default;
			object obj9 = default;
			object obj = default;
			object obj7 = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				object obj5;
				switch (num)
				{
				case 6:
					obj2 = obj3;
					goto IL_0123;
				default:
				{
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(OnOpeningStage)), (((byte)(0))) != 0);
					Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 7;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				case 7:
					obj5 = null;
					goto IL_00fb;
				case 5:
				{
					object obj8 = obj9;
					if (obj8 == null)
					{
						obj = obj8;
						num = 4;
					}
					else
					{
						obj = obj8;
						num = 3;
					}
					break;
				}
				case 1:
				{
					object obj6 = obj7;
					if (obj6 == null)
					{
						obj4 = obj6;
						obj3 = obj6;
						num = 6;
					}
					else
					{
						obj4 = obj6;
						obj3 = obj6;
						num = 8;
					}
					break;
				}
				case 0:
					obj5 = ((Entity)(scene)).RootDispatcher();
					goto IL_00fb;
				case 8:
					obj2 = obj3;
					((EventDispatcherComponent)(obj4)).RegisterEvent((Action<Evt_PauseBattleView>)(new Action<Evt_PauseBattleView>(OnPauseBattleView)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0123;
				case 4:
					return;
				case 3:
					{
						((EventDispatcherComponent)(obj)).RegisterEvent((Action<Evt_ResumeBattleView>)(new Action<Evt_ResumeBattleView>(OnResumeBattleView)), (((byte)(0))) != 0);
						return;
					}
					IL_00fb:
					obj7 = obj5;
					num = 1;
					break;
					IL_0123:
					obj9 = obj2;
					num = 5;
					break;
				}
			}
		}

		private void UnregisterBattleEvents()
		{
			int num = 8;
			Scene scene = default;
			object obj6 = default;
			object obj = default;
			object obj8 = default;
			object obj4 = default;
			object obj3 = default;
			while (true)
			{
				object obj5;
				object obj2;
				switch (num)
				{
				default:
				{
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(OnOpeningStage)));
					Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 5;
					}
					else
					{
						scene = scene2;
						num = 2;
					}
					break;
				}
				case 4:
				{
					object obj9 = obj6;
					if (obj9 == null)
					{
						obj = obj9;
						num = 6;
					}
					else
					{
						obj = obj9;
						num = 3;
					}
					break;
				}
				case 5:
					obj5 = null;
					goto IL_00d6;
				case 1:
				{
					object obj7 = obj8;
					if (obj7 == null)
					{
						obj4 = obj7;
						obj3 = obj7;
						num = 7;
					}
					else
					{
						obj4 = obj7;
						obj3 = obj7;
						num = 0;
					}
					break;
				}
				case 6:
					return;
				case 7:
					obj2 = obj3;
					goto IL_00fe;
				case 2:
					obj5 = ((Entity)(scene)).RootDispatcher();
					goto IL_00d6;
				case 0:
					obj2 = obj3;
					((EventDispatcherComponent)(obj4)).UnRegisterEvent((Action<Evt_PauseBattleView>)(new Action<Evt_PauseBattleView>(OnPauseBattleView)));
					goto IL_00fe;
				case 3:
					{
						((EventDispatcherComponent)(obj)).UnRegisterEvent((Action<Evt_ResumeBattleView>)(new Action<Evt_ResumeBattleView>(OnResumeBattleView)));
						return;
					}
					IL_00fe:
					obj6 = obj2;
					num = 4;
					break;
					IL_00d6:
					obj8 = obj5;
					num = 1;
					break;
				}
			}
		}

		private void OnPauseBattleView(Evt_PauseBattleView _)
		{
			((BattleAgainstOpeningPanel)(this)).SetPaused((((byte)(1))) != 0);
		}

		private void OnResumeBattleView(Evt_ResumeBattleView _)
		{
			((BattleAgainstOpeningPanel)(this)).SetPaused((((byte)(0))) != 0);
		}

		public void CloseImmediately()
		{
			((BattleAgainstOpeningPanel)(this)).StopAll();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
			BattleScriptComponentViewSystem.SwitchBattleHud((Scene)(YIUIComponent.ClientScene), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((BasePanel)(this)).Close((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(16));
		}

		private void OnCompletedCallback()
		{
			((BattleAgainstOpeningPanel)(this)).StopAll();
			((ETTask)(((BattleAgainstOpeningPanel)(this)).PlayCloseAnimationAndClose())).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayCloseAnimationAndClose>d__51))]
		private unsafe ETTask PlayCloseAnimationAndClose()
		{
			<PlayCloseAnimationAndClose>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCloseAnimations>d__52))]
		private unsafe ETTask PlayCloseAnimations()
		{
			<PlayCloseAnimations>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static void FillFeatureIds(BattleWorldSnapshot snapshot, int teamIndex, EAgainstTag againstTag, List<int> result)
		{
			int num2 = default;
			int num3 = default;
			int num4 = default;
			BattleWorldTeam battleWorldTeam = default;
						goto __obf_state_1044_default;
			__obf_state_1044_5:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00dc;
			__obf_state_1044_4:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1044_6;
			__obf_state_1044_6:
				num4 = ((BattleWorldSnapshot)(snapshot)).TacticFeatureAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (EAgainstTag)((int)againstTag), (num2));
				if (((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((num4)) != null)
				{
					goto __obf_state_1044_2;
				}
				goto IL_0057;
			__obf_state_1044_2:
				result.Add(num4);
				goto IL_0057;
			__obf_state_1044_1:
				if (teamIndex >= 0)
				{
					goto __obf_state_1044_0;
				}
				return;
			__obf_state_1044_0:
				battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
				num3 = ((BattleWorldSnapshot)(snapshot)).TacticFeatureCountOf(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (EAgainstTag)((int)againstTag));
				num2 = 0;
				goto IL_00dc;
			__obf_state_1044_default:
				{
					result.Clear();
					if (snapshot != null)
					{
						goto __obf_state_1044_1;
					}
					return;
				}
			IL_00dc:
				goto __obf_state_1044_4;
			IL_0057:
				goto __obf_state_1044_5;


		}

		private void RefreshFeatureItems(RectTransform root, List<int> featureIds, List<Item_Against_Buff> cache)
		{
			int num = 11;
			int num5 = default;
			int num2 = default;
			Item_Against_Buff item_Against_Buff = default;
			int num7 = default;
			int num3 = default;
			int num8 = default;
			int num9 = default;
			while (true)
			{
				int num4;
				int num6;
				switch (num)
				{
				case 5:
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 13:
					num2 = 0;
					goto IL_00f8;
				case 4:
				{
					item_Against_Buff = cache[num2];
					bool flag = num2 < num7;
					((GameObject)(item_Against_Buff.OwnerGameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 3;
						continue;
					}
					goto IL_01a4;
				}
				case 10:
					((Item_Against_Buff)(item_Against_Buff)).SetData((0), (((byte)(1))) != 0);
					goto IL_01a4;
				case 7:
					num4 = num5;
					num6 = 1;
					break;
				case 9:
					num = ((cache.Count < num7) ? 6 : 13);
					continue;
				case 0:
					num2 += 1;
					goto IL_00f8;
				case 2:
				{
					num3 = Mathf.Min((featureIds.Count), (5));
					bool flag2 = featureIds.Count > 5;
					int num10 = num3;
					if (!flag2)
					{
						num5 = num10;
						num = 5;
					}
					else
					{
						num5 = num10;
						num = 7;
					}
					continue;
				}
				case 8:
					((Item_Against_Buff)(item_Against_Buff)).SetData((featureIds[num2]), (((byte)(0))) != 0);
					goto IL_01a4;
				default:
					if (!(UnityEngine.Object)(root) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (num2 < cache.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 12:
					num7 = num8 + num9;
					goto IL_00cc;
				case 6:
				{
					Item_Against_Buff item = YIUIFactory.Instantiate<Item_Against_Buff>((RectTransform)(root));
					cache.Add(item);
					goto IL_00cc;
				}
				case 3:
					{
						num = ((num2 >= num3) ? 10 : 8);
						continue;
					}
					IL_00f8:
					num = 1;
					continue;
					IL_00cc:
					num = 9;
					continue;
					IL_01a4:
					num = 0;
					continue;
				}
				num9 = num6;
				num8 = num4;
				num = 12;
			}
		}

		[AsyncStateMachine(typeof(<PlayFeatureShowAnimations>d__55))]
		private unsafe ETTask PlayFeatureShowAnimations()
		{
			<PlayFeatureShowAnimations>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayFeatureExitAnimationsAndWait>d__56))]
		private unsafe ETTask PlayFeatureExitAnimationsAndWait()
		{
			<PlayFeatureExitAnimationsAndWait>d__56 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetFeatureLayoutEnabled(bool enabled)
		{
			((Behaviour)(((BattleAgainstOpeningPanelBase)(this)).u_ComMineFeatureContentSizeFitter)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
			((Behaviour)(((BattleAgainstOpeningPanelBase)(this)).u_ComEnemyFeatureContentSizeFitter)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
			((Behaviour)(((BattleAgainstOpeningPanelBase)(this)).u_ComMineFeatureHorizontalLayoutGroup)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
			((Behaviour)(((BattleAgainstOpeningPanelBase)(this)).u_ComEnemyFeatureHorizontalLayoutGroup)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
		}

		private void ClearFeatureItems()
		{
			((BattleAgainstOpeningPanel)(this)).ClearFeatureItems((List<Item_Against_Buff>)(mineFeatureItems));
			((BattleAgainstOpeningPanel)(this)).ClearFeatureItems((List<Item_Against_Buff>)(enemyFeatureItems));
		}

		private static int OtherTeamIndex(BattleWorldSnapshot snapshot, int myIndex)
		{
			if (snapshot != null)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != myIndex)
						{
							num = 3;
							continue;
						}
						goto IL_0039;
					case 4:
						if (num2 < ((BattleWorldSnapshot)(snapshot)).TeamCount)
						{
							num = 0;
							continue;
						}
						return -1;
					case 3:
						if (((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).TeamId != 0)
						{
							return num2;
						}
						goto IL_0039;
					case 5:
						num2 = 0;
						goto IL_0051;
					case 2:
						{
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0051;
						}
						IL_0051:
						num = 4;
						continue;
						IL_0039:
						num = 2;
						continue;
					}
					if (myIndex < 0)
					{
						break;
					}
					num = 5;
				}
			}
			return -1;
		}

		private static EAgainstTag TacticOfRound(BattleWorldSnapshot snapshot, int teamIndex, int round)
		{
			int num;
			if (snapshot != null)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_009e;
			IL_009e:
			num = 2;
			goto IL_000b;
			IL_000b:
			ref BattleWorldTeam reference = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (teamIndex >= 0)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
					num = ((round <= reference.TacticCount) ? 0 : 4);
					continue;
				case 4:
					return (EAgainstTag)(0);
				case 2:
					return (EAgainstTag)(0);
				case 5:
					if (round > 0)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					return (EAgainstTag)((BattleWorldSnapshot)(snapshot)).TacticAt((reference.TacticStart + round - (1)));
				}
				break;
			}
			goto IL_009e;
		}

		private void ClearFeatureItems(List<Item_Against_Buff> items)
		{
			int num = 5;
			Item_Against_Buff item_Against_Buff = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(item_Against_Buff.OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0077;
				case 1:
					item_Against_Buff = items[num2];
					if (item_Against_Buff != null)
					{
						num = 3;
						break;
					}
					goto IL_0077;
				case 2:
					num = ((num2 >= items.Count) ? 6 : 1);
					break;
				case 4:
					UnityEngine.Object.Destroy((UnityEngine.Object)(item_Against_Buff.OwnerGameObject));
					goto IL_0077;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b9;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b9;
				case 6:
					{
						items.Clear();
						return;
					}
					IL_00b9:
					num = 2;
					break;
					IL_0077:
					num = 0;
					break;
				}
			}
		}
	}
}
