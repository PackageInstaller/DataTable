namespace VGame.YIUI.DungeonSummary
{
	[PanelEvent]
	public sealed class DungeonSummaryPanel : DungeonSummaryPanelBase, IYIUIOpen<DungeonSummaryOpenParam>, IYIUIOpen, IYIUIBack
	{
		private sealed class ListShowState
		{
			public int Serial;

			public bool Matching;

			public bool ShowPending;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass36_0
		{
			public Dictionary<cfg.Cultivation.ESpecialityType, int> specialityTotal;

			internal void <MatchSpecialitiesAsync>b__0(cfg.Cultivation.ESpecialityType type, Item_OptionCard item, int idx)
			{
				((Item_OptionCard)(item)).Update((cfg.Cultivation.ESpecialityType)((int)type), (specialityTotal[type]));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass54_0
		{
			public ReflectionBagData bag;

			internal bool <CalcSpaceText>b__0(ReflectionBagData x)
			{
				return ((x == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => x.BagID == bag.BagID, 
				};
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CancelCommission>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					ETTask eTTask = default;
					ScenarioComponent scenarioComponent = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(DungeonPrepFlow.ReturnToSelectInstance())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0123;
						case 7:
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scriptID > 0 && scenarioComponent != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a9;
						default:
							num2 = ((num == (1)) ? 2 : 7);
							continue;
						case 3:
							eTTask2 = ((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).RequestCultivateCommissionCancel((scriptID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00a9;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a9:
							num2 = 9;
							continue;
							IL_0123:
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
		private struct <MatchSpecialitiesAsync>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			public List<IPCharacterData> characters;

			private int <serial>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					<>c__DisplayClass36_0 obj = default;
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						obj = new <>c__DisplayClass36_0();
						<serial>5__2 = (dungeonSummaryPanel._specialityShow.Serial += 1);
						dungeonSummaryPanel._specialityShow.Matching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						obj.specialityTotal = new Dictionary<cfg.Cultivation.ESpecialityType, int>();
						List<cfg.Cultivation.ESpecialityType>.Enumerator enumerator = dungeonSummaryPanel._specialityData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e8:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										goto end_IL_00c1;
									}
									cfg.Cultivation.ESpecialityType current = enumerator.Current;
									obj.specialityTotal[current] = 0;
									goto IL_00e8;
									continue;
									end_IL_00c1:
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
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
						num2 = 1;
						object obj2 = default;
						IPCharacterData current2 = default;
						cfg.Cultivation.ESpecialityType key = default;
						KeyValuePair<int, int> current3 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								if (characters != null)
								{
									goto IL_018a;
								}
								break;
							case 0:
							{
								List<IPCharacterData>.Enumerator enumerator2 = characters.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
											if (!enumerator2.MoveNext())
											{
												break;
											}
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 2:
													if (obj2 != null)
													{
														num2 = 0;
														continue;
													}
													break;
												default:
													current2 = enumerator2.Current;
													obj2 = current2?.Specialities;
													num2 = 2;
													continue;
												case 0:
												{
													Dictionary<int, int>.Enumerator enumerator3 = current2.Specialities.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0279:
															num2 = 1;
															while (true)
															{
																switch (num2)
																{
																case 0:
																	obj.specialityTotal[key] += current3.Value;
																	break;
																case 1:
																	if (!enumerator3.MoveNext())
																	{
																		goto end_IL_0228;
																	}
																	num2 = 2;
																	continue;
																default:
																	current3 = enumerator3.Current;
																	key = (cfg.Cultivation.ESpecialityType)current3.Key;
																	if (obj.specialityTotal.ContainsKey(key))
																	{
																		num2 = 0;
																		continue;
																	}
																	break;
																}
																goto IL_0279;
																continue;
																end_IL_0228:
																break;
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
															case 1:
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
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
												break;
											}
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
										case 1:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
							break;
							IL_018a:
							num2 = 0;
						}
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.ESpecialityType>)(dungeonSummaryPanel._specialityData), (PooledUIElementCollection<Item_OptionCard>)(dungeonSummaryPanel._specialityItems), (Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>)(new Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>(obj.<MatchSpecialitiesAsync>b__0)), (RectTransform)(((DungeonSummaryPanelBase)(dungeonSummaryPanel)).u_ComSlot_SpecialityYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_03f7;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03f7;
						case 2:
							{
								YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								DungeonSummaryPanel.OnListMatched((DungeonSummaryPanel.ListShowState)(dungeonSummaryPanel._specialityShow), (<serial>5__2), (YIUIAsyncMatchResult)((int)yIUIAsyncMatchResult), (Action<UIAnimationAdapter.UIAnimEvent>)(new Action<UIAnimationAdapter.UIAnimEvent>(dungeonSummaryPanel.PlaySpecialityAnim)));
								break;
							}
							IL_03f7:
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
		private struct <MatchTeamSlotsAsync>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private int <serial>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<serial>5__2 = (dungeonSummaryPanel._teamSlotShow.Serial += 1);
							dungeonSummaryPanel._teamSlotShow.Matching = (byte)(1) != 0;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<IPCharacterData>)(dungeonSummaryPanel._teamSlotData), (PooledUIElementCollection<Item_Dungeon_TeamSlot>)(dungeonSummaryPanel._teamSlotItems), (Action<IPCharacterData, Item_Dungeon_TeamSlot, int>)(new Action<IPCharacterData, Item_Dungeon_TeamSlot, int>(dungeonSummaryPanel.SetTeamSlotData)), (RectTransform)(((DungeonSummaryPanelBase)(dungeonSummaryPanel)).u_ComSlot_TeamMemberYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_008c;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008c;
						case 2:
							{
								YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								DungeonSummaryPanel.OnListMatched((DungeonSummaryPanel.ListShowState)(dungeonSummaryPanel._teamSlotShow), (<serial>5__2), (YIUIAsyncMatchResult)((int)yIUIAsyncMatchResult), (Action<UIAnimationAdapter.UIAnimEvent>)(new Action<UIAnimationAdapter.UIAnimEvent>(dungeonSummaryPanel.PlayTeamSlotAnim)));
								break;
							}
							IL_008c:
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
		private struct <OnAdjustClick>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						default:
							eTTask = ((ETTask)(((DungeonSummaryPanel)(dungeonSummaryPanel)).OpenPrepTab((Item_PrgTabBase.ETabSeq)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0078;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0078:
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
		private struct <OnAssistTabClick>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (DungeonNewbieGuide.IsFirstEnterRunning)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							if (dungeonSummaryPanel._context != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						case 1:
							DungeonNewbieGuide.FireComplete((string)("DungeonSummary_assistTab_click"));
							eTTask = ((ETTask)(((DungeonSummaryPanel)(dungeonSummaryPanel)).OpenPrepTab((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(3)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008d;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008d:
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
		private struct <OnChallengeTabClick>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							DungeonNewbieGuide.FireComplete((string)("DungeonSummary_challengeTab_click"));
							eTTask = ((ETTask)(((DungeonSummaryPanel)(dungeonSummaryPanel)).OpenPrepTab((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(2)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0061;
						default:
							if (dungeonSummaryPanel._context != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0061;
						case 0:
							if (DungeonNewbieGuide.IsFirstEnterRunning)
							{
								break;
							}
							num2 = 2;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0061:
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
		private struct <OnCloseTween>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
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
							goto IL_004d;
						default:
							dungeonSummaryPanel._teamSlotShow.ShowPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							dungeonSummaryPanel._specialityShow.ShowPending = (byte)(0) != 0;
							((DungeonSummaryPanel)(dungeonSummaryPanel)).PlayTeamSlotAnim((UIAnimationAdapter.UIAnimEvent)(1));
							((DungeonSummaryPanel)(dungeonSummaryPanel)).PlaySpecialityAnim((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))));
							eTTask = ((ETTask)(((DungeonSummaryPanel)(dungeonSummaryPanel)).<>n__1())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_004d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <OnEventClickTeamAction>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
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
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1966246577), (1069259934))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((DungeonSummaryPanel)(dungeonSummaryPanel)).OpenPrepTab((Item_PrgTabBase.ETabSeq)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007f;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007f:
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
		private struct <OnGoClick>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((DungeonSummaryPanel)(dungeonSummaryPanel)).ShowCancelCommissionPopup();
							break;
						case 2:
							DungeonNewbieGuide.FireComplete((string)("DungeonSummary_goBtn_click"));
							eTTask = ((ETTask)(DungeonPrepFlow.DepartAsync((DungeonFlowContext)(dungeonSummaryPanel._context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0071;
						default:
							num2 = (CommissionPrepUtil.IsRunning() ? 0 : 2);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0071;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0071:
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
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (dungeonSummaryPanel._context != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_013c;
						case 4:
							((DungeonSummaryPanel)(dungeonSummaryPanel)).RefreshAll();
							goto IL_013c;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cf;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cf;
						case 5:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_013c:
							num2 = 5;
							continue;
							IL_00cf:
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
		private struct <OnOpen>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonSummaryPanel <>4__this;

			public DungeonSummaryOpenParam param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 9);
					DungeonFlowContext dungeonFlowContext = default;
					DungeonGuideFlow dungeonGuideFlow = default;
					ETTask eTTask = default;
					DungeonSummaryPanel dungeonSummaryPanel4 = default;
					DungeonSummaryOpenParam dungeonSummaryOpenParam2 = default;
					DungeonSummaryPanel dungeonSummaryPanel2 = default;
					object context = default;
					while (true)
					{
						DungeonSummaryPanel dungeonSummaryPanel3;
						object obj;
						switch (num2)
						{
						case 5:
						{
							DungeonGuideFlow guideFlow = dungeonFlowContext.GuideFlow;
							if (guideFlow == null)
							{
								dungeonGuideFlow = guideFlow;
								num2 = 10;
							}
							else
							{
								dungeonGuideFlow = guideFlow;
								num2 = 3;
							}
							continue;
						}
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0128;
						case 2:
							dungeonSummaryPanel3 = dungeonSummaryPanel4;
							obj = dungeonSummaryOpenParam2.Context;
							goto IL_01c9;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							DungeonSummaryOpenParam dungeonSummaryOpenParam = param;
							if (dungeonSummaryOpenParam == null)
							{
								dungeonSummaryOpenParam2 = dungeonSummaryOpenParam;
								dungeonSummaryPanel4 = dungeonSummaryPanel;
								num2 = 8;
							}
							else
							{
								dungeonSummaryOpenParam2 = dungeonSummaryOpenParam;
								dungeonSummaryPanel4 = dungeonSummaryPanel;
								num2 = 2;
							}
							continue;
						}
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0128;
						case 4:
						case 10:
							num2 = 11;
							continue;
						case 8:
							dungeonSummaryPanel3 = dungeonSummaryPanel4;
							obj = null;
							goto IL_01c9;
						case 6:
						{
							dungeonSummaryPanel2._context = (DungeonFlowContext)context;
							DungeonFlowContext context2 = dungeonSummaryPanel._context;
							if (context2 == null)
							{
								dungeonFlowContext = context2;
								num2 = 4;
							}
							else
							{
								dungeonFlowContext = context2;
								num2 = 5;
							}
							continue;
						}
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((DungeonGuideFlow)(dungeonGuideFlow)).OnSummaryOpened();
							goto case 4;
						case 11:
							{
								dungeonSummaryPanel._isStory = ((DungeonSummaryPanel)(dungeonSummaryPanel)).IsStoryScript();
								((DungeonSummaryPanel)(dungeonSummaryPanel)).RefreshAll();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01c9:
							context = obj;
							dungeonSummaryPanel2 = dungeonSummaryPanel3;
							num2 = 6;
							continue;
							IL_0128:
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
		private struct <OnOpenTween>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0094;
						default:
							DungeonSummaryPanel.RequestShow((DungeonSummaryPanel.ListShowState)(dungeonSummaryPanel._teamSlotShow), (Action<UIAnimationAdapter.UIAnimEvent>)(new Action<UIAnimationAdapter.UIAnimEvent>(dungeonSummaryPanel.PlayTeamSlotAnim)));
							DungeonSummaryPanel.RequestShow((DungeonSummaryPanel.ListShowState)(dungeonSummaryPanel._specialityShow), (Action<UIAnimationAdapter.UIAnimEvent>)(new Action<UIAnimationAdapter.UIAnimEvent>(dungeonSummaryPanel.PlaySpecialityAnim)));
							eTTask = ((ETTask)(((DungeonSummaryPanel)(dungeonSummaryPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0094;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0094:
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
		private struct <OpenPrepTab>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			public Item_PrgTabBase.ETabSeq tab;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = ((ETTask)(DungeonPrepFlow.OpenPrep((DungeonFlowContext)(dungeonSummaryPanel._context), (Item_PrgTabBase.ETabSeq)((int)tab), (DungeonPrepNavMode)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e0;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (dungeonSummaryPanel._context == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e0;
						case 1:
							if (DungeonNewbieGuide.IsFirstEnterRunning)
							{
								break;
							}
							num2 = 5;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e0:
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
		private struct <RunCommissionTime>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonSummaryPanel <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonSummaryPanel dungeonSummaryPanel = <>4__this;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 3;
						goto IL_0034;
					}
					goto IL_011a;
					IL_0034:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num2 = (CommissionPrepUtil.IsRunning() ? 0 : 5);
							continue;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (dungeonSummaryPanel.commissionTimeVersion != version)
							{
								goto end_IL_0034;
							}
							num2 = 7;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b8;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((DungeonSummaryPanel)(dungeonSummaryPanel)).RefreshCommissionTimeText();
							break;
						case 5:
							((DungeonSummaryPanel)(dungeonSummaryPanel)).RefreshCommissionTime();
							goto end_IL_0034;
						case 1:
							if (dungeonSummaryPanel.commissionTimeVersion != version)
							{
								goto end_IL_0034;
							}
							num2 = 4;
							continue;
						default:
							{
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01b8;
							}
							IL_01b8:
							num2 = 6;
							continue;
						}
						goto IL_011a;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_011a:
					num2 = 1;
					goto IL_0034;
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

		private const string DefaultBagName = "中继空间";

		private const int TeamSlotCount = 4;

		private DungeonFlowContext _context;

		private bool _isStory;

		private readonly List<cfg.Cultivation.ESpecialityType> _specialityData = new List<cfg.Cultivation.ESpecialityType>(CultivationViewUtil.SpecialityOrder);

		private PooledUIElementCollection<Item_OptionCard> _specialityItems;

		private readonly List<IPCharacterData> _teamSlotData = new List<IPCharacterData>();

		private PooledUIElementCollection<Item_Dungeon_TeamSlot> _teamSlotItems;

		private readonly ListShowState _teamSlotShow = new ListShowState();

		private readonly ListShowState _specialityShow = new ListShowState();

		private bool _backFromPanel;

		private int commissionTimeVersion;

		public void DoBackAdd(PanelInfo info)
		{
			_backFromPanel = (byte)(1) != 0;
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		public void DoBackHome(PanelInfo info)
		{
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((DungeonSummaryPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_OptionCard.prefab");
		}

		protected override void Initialize()
		{
			_teamSlotItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Dungeon_TeamSlot>((UIBase)(this));
			_specialityItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_OptionCard>((UIBase)(this));
			((Panel_Back)(((DungeonSummaryPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnBackClick)));
			((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Adjust)).SetBtnName((string)("修改"));
			((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Adjust)).SetBtnAsyncAction((Func<ETTask>)(new Func<ETTask>(OnAdjustClick)));
			((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Adjust)).SetBtnAudio((30014));
			((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnAsyncAction((Func<ETTask>)(new Func<ETTask>(OnGoClick)));
		}

		protected override void OnEnable()
		{
						goto __obf_state_641_default;
			__obf_state_641_3:
				if (_context != null)
				{
					goto __obf_state_641_1;
				}
				goto IL_0035;
			__obf_state_641_1:
				((DungeonSummaryPanel)(this)).RefreshAll();
				goto IL_0035;
			__obf_state_641_default:
				((DungeonSummaryPanel)(this)).RefreshGoBtn();
				if (_backFromPanel)
				{
					goto __obf_state_641_3;
				}
				goto IL_0035;
			__obf_state_641_0:
				{
					_backFromPanel = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_0035:
				goto __obf_state_641_0;


		}

		protected override void OnDisable()
		{
			commissionTimeVersion = ExprUtility.Add((commissionTimeVersion), (1));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__21))]
		public unsafe ETTask<bool> OnOpen(DungeonSummaryOpenParam param)
		{
			<OnOpen>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			int num = 0;
			DungeonGuideFlow dungeonGuideFlow = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				default:
					((BasePanel)(this)).OnOpenTweenStart();
					if (_context != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					DungeonNewbieGuide.TryTriggerOnSummaryShown((_context.ScriptID), ((_context.IsMatchCommission ? ((byte)1) : ((byte)0))) != 0);
					DungeonGuideFlow guideFlow = _context.GuideFlow;
					if (guideFlow == null)
					{
						dungeonGuideFlow = guideFlow;
						num = 2;
					}
					else
					{
						dungeonGuideFlow = guideFlow;
						num = 3;
					}
					break;
				}
				case 3:
					((DungeonGuideFlow)(dungeonGuideFlow)).OnSummaryShown();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__23))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__24))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void RequestShow(ListShowState state, Action<UIAnimationAdapter.UIAnimEvent> play)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					state.ShowPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				default:
					num = (state.Matching ? 0 : 2);
					break;
				case 2:
					play((UIAnimationAdapter.UIAnimEvent)(0));
					return;
				}
			}
		}

		private static void OnListMatched(ListShowState state, int serial, YIUIAsyncMatchResult result, Action<UIAnimationAdapter.UIAnimEvent> play)
		{
						goto __obf_state_642_default;
			__obf_state_642_default:
				if (serial != state.Serial)
				{
					return;
				}
				goto __obf_state_642_3;
			__obf_state_642_0:
				state.ShowPending = (byte)(0) != 0;
				if (result == YIUIAsyncMatchResult.Committed)
				{
					goto __obf_state_642_2;
				}
				return;
			__obf_state_642_2:
				play((UIAnimationAdapter.UIAnimEvent)(0));
				return;
			__obf_state_642_3:
				state.Matching = (byte)(0) != 0;
				if (!state.ShowPending)
				{
					return;
				}
				goto __obf_state_642_0;


		}

		private void PlayTeamSlotAnim(UIAnimationAdapter.UIAnimEvent animEvent)
		{
			YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_Dungeon_TeamSlot>)(_teamSlotItems), (RectTransform)(((DungeonSummaryPanelBase)(this)).u_ComSlot_TeamMemberYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)((int)animEvent));
		}

		private void PlaySpecialityAnim(UIAnimationAdapter.UIAnimEvent animEvent)
		{
			YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_OptionCard>)(_specialityItems), (RectTransform)(((DungeonSummaryPanelBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)((int)animEvent));
		}

		[AsyncStateMachine(typeof(<OnEventClickTeamAction>d__29))]
		protected unsafe override ETTask OnEventClickTeamAction()
		{
			<OnEventClickTeamAction>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshAll()
		{
			((DungeonSummaryPanel)(this)).RefreshTeamArea();
			((DungeonSummaryPanel)(this)).RefreshTabs();
			((DungeonSummaryPanel)(this)).RefreshGoBtn();
			((DungeonSummaryPanel)(this)).RefreshCommissionTime();
			((DungeonSummaryPanel)(this)).RefreshEnergy();
		}

		private void RefreshEnergy()
		{
			int num = 6;
			ScenarioComponent scenarioComponent2 = default;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			int num3 = default;
			object obj2 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num5;
				object obj;
				int num6;
				switch (num)
				{
				case 4:
					num5 = (((CommissionPrepUtil.IsRunning() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0175;
				case 2:
				{
					ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent == null)
					{
						scenarioComponent2 = scenarioComponent;
						num = 9;
					}
					else
					{
						scenarioComponent2 = scenarioComponent;
						num = 8;
					}
					break;
				}
				case 9:
					obj = null;
					goto IL_019f;
				case 0:
					num6 = ((((((ICultivationScriptDetailData)(cultivationScriptDetailData)).StartCount > 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01ad;
				case 1:
					num6 = 0;
					goto IL_01ad;
				case 8:
					obj = ((ScenarioComponent)(scenarioComponent2)).GetScriptDetail((num3));
					goto IL_019f;
				case 10:
					cultivationScriptDetailData = (ICultivationScriptDetailData)obj2;
					num = ((cultivationScriptDetailData != null) ? 0 : 1);
					break;
				case 7:
					num5 = 0;
					goto IL_0175;
				case 3:
				{
					bool flag2 = (byte)num4 != 0;
					((GameObject)(((UnityEngine.Component)(((DungeonSummaryPanelBase)(this)).u_ComEnergyRectTransform)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if (!flag2)
					{
						return;
					}
					num = 2;
					break;
				}
				default:
					num3 = ((DungeonSummaryPanel)(this)).GetCommissionScriptID();
					num = ((num3 > 0) ? 4 : 7);
					break;
				case 5:
					{
						bool flag = (byte)num2 != 0;
						((Item_Consume)(((DungeonSummaryPanelBase)(this)).u_UIItem_Consume_Main)).SetData((num3), (((byte)(0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((UIBase)(((DungeonSummaryPanelBase)(this)).u_UIItem_RedTips_Small)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_019f:
					obj2 = obj;
					num = 10;
					break;
					IL_0175:
					num4 = num5;
					num = 3;
					break;
					IL_01ad:
					num2 = num6;
					num = 5;
					break;
				}
			}
		}

		private void RefreshTeamArea()
		{
			int num = 1;
			List<IPCharacterData> list = default;
			object obj2 = default;
			DungeonPrepData dungeonPrepData = default;
			DungeonFlowContext dungeonFlowContext = default;
			IPCharacterData current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					list = (List<IPCharacterData>)obj2;
					goto IL_0039;
				case 4:
					obj = dungeonPrepData.Characters;
					goto IL_0108;
				case 5:
					obj = null;
					goto IL_0108;
				case 0:
					obj = null;
					goto IL_0108;
				case 9:
					_teamSlotData.Clear();
					if (list != null)
					{
						num = 8;
						continue;
					}
					break;
				case 6:
					list = DungeonPrepFlow.GetStoryTeam((DungeonFlowContext)(_context));
					goto IL_0039;
				case 2:
				{
					DungeonPrepData data = dungeonFlowContext.Data;
					if (data == null)
					{
						dungeonPrepData = data;
						num = 5;
					}
					else
					{
						dungeonPrepData = data;
						num = 4;
					}
					continue;
				}
				case 7:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 0;
					}
					else
					{
						dungeonFlowContext = context;
						num = 2;
					}
					continue;
				}
				default:
					num = (_isStory ? 6 : 7);
					continue;
				case 8:
					{
						List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0168:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										_teamSlotData.Add(current);
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0124;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0168;
									continue;
									end_IL_0124:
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
						break;
					}
					IL_0039:
					num = 9;
					continue;
					IL_0108:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			while (true)
			{
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((_teamSlotData.Count < 4) ? 1 : 2);
						continue;
					case 2:
						((ETTask)(((DungeonSummaryPanel)(this)).MatchTeamSlotsAsync())).Coroutine();
						((DungeonSummaryPanel)(this)).UpdateTeamInfo((List<IPCharacterData>)(list));
						((DungeonSummaryPanel)(this)).UpdateSpecialities((List<IPCharacterData>)(_teamSlotData));
						return;
					}
					break;
				}
				_teamSlotData.Add(null);
			}
		}

		[AsyncStateMachine(typeof(<MatchTeamSlotsAsync>d__33))]
		private unsafe ETTask MatchTeamSlotsAsync()
		{
			<MatchTeamSlotsAsync>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateTeamInfo(List<IPCharacterData> characters)
		{
			int num = 5;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((DungeonSummaryPanelBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI)).text = (string)(text2);
					goto IL_00f2;
				case 3:
					((GameObject)(((UnityEngine.Component)(((DungeonSummaryPanelBase)(this)).u_ComImg_TeamLogoImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					(text2, text) = CultivationViewUtil.GetTeamDisplayInfo((List<IPCharacterData>)(characters), (string)("队伍"), (((byte)(0))) != 0);
					if ((UnityEngine.Object)(((DungeonSummaryPanelBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00f2;
				case 2:
					if ((UnityEngine.Object)(((DungeonSummaryPanelBase)(this)).u_ComImg_TeamLogoImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 4:
					num = (string.IsNullOrEmpty(text) ? 3 : 0);
					break;
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(((DungeonSummaryPanelBase)(this)).u_ComImg_TeamLogoImage)).gameObject)).SetActive((((byte)(1))) != 0);
						((ETTask)(((Image)(((DungeonSummaryPanelBase)(this)).u_ComImg_TeamLogoImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_00f2:
					num = 2;
					break;
				}
			}
		}

		private void UpdateSpecialities(List<IPCharacterData> characters)
		{
			((ETTask)(((DungeonSummaryPanel)(this)).MatchSpecialitiesAsync((List<IPCharacterData>)(characters)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<MatchSpecialitiesAsync>d__36))]
		private unsafe ETTask MatchSpecialitiesAsync(List<IPCharacterData> characters)
		{
			<MatchSpecialitiesAsync>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.characters = characters;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshTabs()
		{
			int num = 20;
			DungeonFlowContext dungeonFlowContext = default;
			Item_Summary_Tab item_Summary_Tab2 = default;
			DungeonPrepData dungeonPrepData = default;
			string item = default;
			string item2 = default;
			string item3 = default;
			string item4 = default;
			Item_Summary_Tab item_Summary_Tab = default;
			Item_Summary_Tab item_Summary_Tab9 = default;
			object obj5 = default;
			string item5 = default;
			string item6 = default;
			Item_Summary_Tab item_Summary_Tab11 = default;
			object obj2 = default;
			SummaryTabData summaryTabData4 = default;
			SummaryTabData summaryTabData2 = default;
			Item_Summary_Tab item_Summary_Tab4 = default;
			Item_Summary_Tab item_Summary_Tab5 = default;
			SummaryTabData summaryTabData6 = default;
			SummaryTabData summaryTabData5 = default;
			object obj3 = default;
			int num3 = default;
			while (true)
			{
				object obj4;
				Item_Summary_Tab item_Summary_Tab3;
				SummaryTabData summaryTabData;
				SummaryTabData summaryTabData3;
				object obj;
				int num2;
				switch (num)
				{
				case 17:
					obj4 = null;
					goto IL_0430;
				case 2:
					num = 4;
					break;
				case 22:
					((UIBase)(((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_4)).SetActive(((((DungeonSummaryPanel)(this)).IsTabVisible((Item_Summary_TabBase.ETabType)(3)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0217;
				case 10:
					obj4 = dungeonFlowContext.Data;
					goto IL_0430;
				case 14:
					num = 9;
					break;
				case 8:
					((UIBase)(((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_3)).SetActive(((((DungeonSummaryPanel)(this)).IsTabVisible((Item_Summary_TabBase.ETabType)(2)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00b1;
				case 21:
				{
					Item_Summary_Tab item_Summary_Tab10 = ((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_1;
					if (item_Summary_Tab10 == null)
					{
						item_Summary_Tab2 = item_Summary_Tab10;
						num = 2;
					}
					else
					{
						item_Summary_Tab2 = item_Summary_Tab10;
						num = 19;
					}
					break;
				}
				case 0:
				{
					(string, string, string, string) tuple = DungeonSummaryPanel.CalcAssistText((DungeonPrepData)(dungeonPrepData));
					item = tuple.Item1;
					item2 = tuple.Item2;
					item3 = tuple.Item3;
					item4 = tuple.Item4;
					Item_Summary_Tab item_Summary_Tab7 = ((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_4;
					if (item_Summary_Tab7 == null)
					{
						item_Summary_Tab = item_Summary_Tab7;
						num = 18;
					}
					else
					{
						item_Summary_Tab = item_Summary_Tab7;
						num = 11;
					}
					break;
				}
				case 13:
					num = 0;
					break;
				case 6:
					if (((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_4 != null)
					{
						num = 22;
						break;
					}
					goto IL_0217;
				case 18:
					return;
				case 16:
					((UIBase)(((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_2)).SetActive(((((DungeonSummaryPanel)(this)).IsTabVisible((Item_Summary_TabBase.ETabType)(1)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_02d6;
				case 9:
				{
					Item_Summary_Tab item_Summary_Tab13 = ((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_3;
					if (item_Summary_Tab13 == null)
					{
						item_Summary_Tab9 = item_Summary_Tab13;
						num = 13;
					}
					else
					{
						item_Summary_Tab9 = item_Summary_Tab13;
						num = 7;
					}
					break;
				}
				case 3:
					if (((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_3 != null)
					{
						num = 8;
						break;
					}
					goto IL_00b1;
				case 12:
					dungeonPrepData = (DungeonPrepData)obj5;
					if (((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_2 != null)
					{
						num = 16;
						break;
					}
					goto IL_02d6;
				case 4:
				{
					(string, string) tuple2 = ((DungeonSummaryPanel)(this)).CalcSpaceText();
					item5 = tuple2.Item1;
					item6 = tuple2.Item2;
					Item_Summary_Tab item_Summary_Tab12 = ((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_2;
					if (item_Summary_Tab12 == null)
					{
						item_Summary_Tab11 = item_Summary_Tab12;
						num = 14;
					}
					else
					{
						item_Summary_Tab11 = item_Summary_Tab12;
						num = 1;
					}
					break;
				}
				case 1:
					((Item_Summary_Tab)(item_Summary_Tab11)).SetData((SummaryTabData)(new SummaryTabData
					{
						Type = (Item_Summary_TabBase.ETabType)(1),
						IsComplete = ((DungeonSummaryPanel)(this)).IsTabComplete((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(1)))),
						SpaceNumText = item5,
						SpaceNameText = item6,
						OnClick = () => ((DungeonSummaryPanel)(this)).OpenPrepTab((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(1))))
					}));
					goto case 14;
				case 7:
				{
					Item_Summary_Tab item_Summary_Tab8 = item_Summary_Tab9;
					SummaryTabData summaryTabData8 = new SummaryTabData
					{
						Type = (Item_Summary_TabBase.ETabType)2,
						IsComplete = ((DungeonSummaryPanel)(this)).IsTabComplete((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(2))))
					};
					if (dungeonPrepData == null)
					{
						obj2 = "LV{0}";
						summaryTabData4 = summaryTabData8;
						summaryTabData2 = summaryTabData8;
						item_Summary_Tab4 = item_Summary_Tab8;
						num = 15;
					}
					else
					{
						obj2 = "LV{0}";
						summaryTabData4 = summaryTabData8;
						summaryTabData2 = summaryTabData8;
						item_Summary_Tab4 = item_Summary_Tab8;
						num = 23;
					}
					break;
				}
				default:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 17;
					}
					else
					{
						dungeonFlowContext = context;
						num = 10;
					}
					break;
				}
				case 5:
				{
					Item_Summary_Tab item_Summary_Tab6 = item_Summary_Tab5;
					SummaryTabData summaryTabData7 = summaryTabData6;
					summaryTabData5.ChallengeLevelText = ZString.Format((string)(obj3), (num3));
					summaryTabData7.OnClick = OnChallengeTabClick;
					((Item_Summary_Tab)(item_Summary_Tab6)).SetData((SummaryTabData)(summaryTabData7));
					goto case 13;
				}
				case 23:
					item_Summary_Tab3 = item_Summary_Tab4;
					summaryTabData = summaryTabData2;
					summaryTabData3 = summaryTabData4;
					obj = obj2;
					num2 = dungeonPrepData.Difficulty;
					goto IL_04ba;
				case 15:
					item_Summary_Tab3 = item_Summary_Tab4;
					summaryTabData = summaryTabData2;
					summaryTabData3 = summaryTabData4;
					obj = obj2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04ba;
				case 19:
					((Item_Summary_Tab)(item_Summary_Tab2)).SetData((SummaryTabData)(new SummaryTabData
					{
						Type = (Item_Summary_TabBase.ETabType)(0),
						IsComplete = ((DungeonSummaryPanel)(this)).IsTabComplete((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(0)))),
						RecordScoreText = DungeonSummaryPanel.CalcRecordScoreText((DungeonPrepData)(dungeonPrepData)),
						OnClick = () => ((DungeonSummaryPanel)(this)).OpenPrepTab((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(ExprUtility.Multiply((-1691519837), (0))))))
					}));
					goto case 2;
				case 11:
					{
						((Item_Summary_Tab)(item_Summary_Tab)).SetData((SummaryTabData)(new SummaryTabData
						{
							Type = (Item_Summary_TabBase.ETabType)3,
							IsComplete = ((DungeonSummaryPanel)(this)).IsTabComplete((Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)(3)))),
							AssistName1 = item,
							AssistRank1 = item2,
							AssistName2 = item3,
							AssistRank2 = item4,
							OnClick = OnAssistTabClick
						}));
						return;
					}
					IL_04ba:
					num3 = num2;
					obj3 = obj;
					summaryTabData5 = summaryTabData3;
					summaryTabData6 = summaryTabData;
					item_Summary_Tab5 = item_Summary_Tab3;
					num = 5;
					break;
					IL_0217:
					num = 21;
					break;
					IL_0430:
					obj5 = obj4;
					num = 12;
					break;
					IL_00b1:
					num = 6;
					break;
					IL_02d6:
					num = 3;
					break;
				}
			}
		}

		private void RefreshGoBtn()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnName((string)(Lang.GetText((300743), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(1));
					((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnAudio((ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 4:
					if (_context.IsMatchCommission)
					{
						num = 0;
						break;
					}
					goto IL_0031;
				case 0:
					((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnName((string)("委托出发"));
					((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				default:
					num = ((!CommissionPrepUtil.IsRunning()) ? 3 : 2);
					break;
				case 3:
					((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnAudio((30013));
					if (_context != null)
					{
						num = 4;
						break;
					}
					goto IL_0031;
				case 1:
					{
						((Btn_Common_Big)(((DungeonSummaryPanelBase)(this)).u_UIBtn_Go)).SetBtnName((string)("出发"));
						return;
					}
					IL_0031:
					num = 1;
					break;
				}
			}
		}

		private void RefreshCommissionTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = CommissionPrepUtil.IsRunning();
					((GameObject)(((UnityEngine.Component)(((DungeonSummaryPanelBase)(this)).u_ComNode_CommissionTimeRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					commissionTimeVersion += 1;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((DungeonSummaryPanel)(this)).RefreshCommissionTimeText();
					((ETTask)(((DungeonSummaryPanel)(this)).RunCommissionTime((commissionTimeVersion)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void RefreshCommissionTimeText()
		{
			ScenarioComponent scenarioComponent = default;
			int num3 = default;
			long num2 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
						goto __obf_state_643_default;
			__obf_state_643_default:
				scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
				num3 = 0;
				if (scenarioComponent.StartupData != null)
				{
					goto __obf_state_643_3;
				}
				goto IL_00ce;
			__obf_state_643_3:
				num3 = ((CultivationStartupData)(scenarioComponent.StartupData)).ScriptID;
				goto IL_00ce;
			__obf_state_643_4:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				cultivationCycleScriptDetailData = ((ScenarioComponent)(scenarioComponent)).GetCycleScript((num3));
				if (cultivationCycleScriptDetailData != null)
				{
					goto __obf_state_643_2;
				}
				goto IL_0028;
			__obf_state_643_2:
				if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission != null)
				{
					goto __obf_state_643_1;
				}
				goto IL_0028;
			__obf_state_643_1:
				num2 = ((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).FinishTs;
				goto IL_0028;
			__obf_state_643_5:
				{
					((TMP_Text)(((DungeonSummaryPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(CommissionPrepUtil.BuildRemainText((num2)));
					return;
				}
			IL_00ce:
				goto __obf_state_643_4;
			IL_0028:
				goto __obf_state_643_5;


		}

		[AsyncStateMachine(typeof(<RunCommissionTime>d__41))]
		private unsafe ETTask RunCommissionTime(int version)
		{
			<RunCommissionTime>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetCommissionScriptID()
		{
			int num = 5;
			DungeonFlowContext dungeonFlowContext = default;
			int num4 = default;
			CultivationStartupData cultivationStartupData = default;
			ScenarioComponent scenarioComponent2 = default;
			int? num3 = default;
			while (true)
			{
				int? num7;
				int num5;
				switch (num)
				{
				case 2:
					num7 = null;
					goto IL_0137;
				case 4:
					num5 = dungeonFlowContext.ScriptID;
					goto IL_00f6;
				case 8:
				{
					int num6 = num4;
					if (num6 > 0)
					{
						return num6;
					}
					num = 0;
					break;
				}
				default:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 9;
					}
					else
					{
						dungeonFlowContext = context;
						num = 4;
					}
					break;
				}
				case 1:
					num7 = null;
					goto IL_0137;
				case 3:
					num7 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
					goto IL_0137;
				case 9:
					num5 = 0;
					goto IL_00f6;
				case 7:
				{
					CultivationStartupData startupData = scenarioComponent2.StartupData;
					if (startupData == null)
					{
						cultivationStartupData = startupData;
						num = 2;
					}
					else
					{
						cultivationStartupData = startupData;
						num = 3;
					}
					break;
				}
				case 0:
				{
					ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent == null)
					{
						scenarioComponent2 = scenarioComponent;
						num = 1;
					}
					else
					{
						scenarioComponent2 = scenarioComponent;
						num = 7;
					}
					break;
				}
				case 6:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					IL_00f6:
					num4 = num5;
					num = 8;
					break;
					IL_0137:
					num3 = num7;
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnAdjustClick>d__43))]
		private unsafe ETTask OnAdjustClick()
		{
			<OnAdjustClick>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnChallengeTabClick>d__44))]
		private unsafe ETTask OnChallengeTabClick()
		{
			<OnChallengeTabClick>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnAssistTabClick>d__45))]
		private unsafe ETTask OnAssistTabClick()
		{
			<OnAssistTabClick>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnGoClick>d__46))]
		private unsafe ETTask OnGoClick()
		{
			<OnGoClick>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowCancelCommissionPopup()
		{
			int scriptID = ((DungeonSummaryPanel)(this)).GetCommissionScriptID();
			CommissionPrepUtil.ShowCancelPopup((scriptID), (ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp()), (Func<ETTask>)((Func<ETTask>)(() => ((DungeonSummaryPanel)(this)).CancelCommission((scriptID)))));
		}

		[AsyncStateMachine(typeof(<CancelCommission>d__48))]
		private unsafe ETTask CancelCommission(int scriptID)
		{
			<CancelCommission>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnBackClick()
		{
						goto __obf_state_644_default;
			__obf_state_644_default:
				if (_context != null)
				{
					goto __obf_state_644_3;
				}
				goto IL_003f;
			__obf_state_644_3:
				if (_context.ReturnToLobbyOnBack)
				{
					goto __obf_state_644_1;
				}
				goto IL_003f;
			__obf_state_644_1:
				DungeonPrepFlow.ReturnToLobby();
				return;
			__obf_state_644_0:
				{
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
			IL_003f:
				goto __obf_state_644_0;


		}

		[AsyncStateMachine(typeof(<OpenPrepTab>d__50))]
		private unsafe ETTask OpenPrepTab(Item_PrgTabBase.ETabSeq tab)
		{
			<OpenPrepTab>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tab = tab;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsStoryScript()
		{
			int num = 2;
			DungeonFlowContext dungeonFlowContext = default;
			int num4 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 0:
					num2 = dungeonFlowContext.ScriptID;
					goto IL_009d;
				default:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext = context;
						num = 1;
					}
					else
					{
						dungeonFlowContext = context;
						num = 0;
					}
					break;
				}
				case 4:
				{
					int num3 = num4;
					cfg.Cultivation.CCultivationScript cCultivationScript2 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num3));
					if (cCultivationScript2 == null)
					{
						cCultivationScript = cCultivationScript2;
						num = 3;
					}
					else
					{
						cCultivationScript = cCultivationScript2;
						num = 5;
					}
					break;
				}
				case 1:
					num2 = 0;
					goto IL_009d;
				case 5:
					{
						return ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1);
					}
					IL_009d:
					num4 = num2;
					num = 4;
					break;
				}
			}
		}

		private bool IsTabComplete(Item_PrgTabBase.ETabSeq seq)
		{
			int num = 8;
			int num8 = default;
			int num13 = default;
			object obj5 = default;
			int num12 = default;
			ScenarioComponent scenarioComponent2 = default;
			DungeonFlowContext dungeonFlowContext2 = default;
			DungeonFlowContext dungeonFlowContext = default;
			int num9 = default;
			object obj2 = default;
			int num6 = default;
			int num2 = default;
			object obj = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num10;
				object obj3;
				int num14;
				object obj6;
				int num15;
				int num16;
				int num5;
				switch (num)
				{
				case 6:
					num10 = num8;
					obj3 = null;
					goto IL_0118;
				case 7:
					num14 = num13;
					obj6 = obj5;
					num15 = num12;
					num16 = (((ScenarioComponent)(scenarioComponent2)).IsMatchCommission() ? 1 : 0);
					goto IL_014d;
				case 5:
					num10 = num8;
					obj3 = dungeonFlowContext2.Data;
					goto IL_0118;
				default:
				{
					DungeonFlowContext context2 = _context;
					if (context2 == null)
					{
						dungeonFlowContext = context2;
						num = 0;
					}
					else
					{
						dungeonFlowContext = context2;
						num = 2;
					}
					break;
				}
				case 9:
					num14 = num13;
					obj6 = obj5;
					num15 = num12;
					num16 = 0;
					goto IL_014d;
				case 3:
				{
					int num11 = num9;
					object obj4 = obj2;
					ScenarioComponent scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent == null)
					{
						scenarioComponent2 = scenarioComponent;
						num12 = (int)seq;
						obj5 = obj4;
						num13 = num11;
						num = 9;
					}
					else
					{
						scenarioComponent2 = scenarioComponent;
						num12 = (int)seq;
						obj5 = obj4;
						num13 = num11;
						num = 7;
					}
					break;
				}
				case 4:
				{
					int num7 = num6;
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext2 = context;
						num8 = num7;
						num = 6;
					}
					else
					{
						dungeonFlowContext2 = context;
						num8 = num7;
						num = 5;
					}
					break;
				}
				case 2:
					num5 = dungeonFlowContext.ScriptID;
					goto IL_00f0;
				case 0:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f0;
				case 1:
					{
						return DungeonPrepFlow.GetTabState((num2), (DungeonPrepData)(obj), (Item_PrgTabBase.ETabSeq)(num3), (((byte)num4)) != 0) == (Item_PrgTabBase.ETabStates)2;
					}
					IL_00f0:
					num6 = num5;
					num = 4;
					break;
					IL_0118:
					obj2 = obj3;
					num9 = num10;
					num = 3;
					break;
					IL_014d:
					num4 = num16;
					num3 = num15;
					obj = obj6;
					num2 = num14;
					num = 1;
					break;
				}
			}
		}

		private static string CalcRecordScoreText(DungeonPrepData data)
		{
			return DungeonPrepFlow.CalcMemoryCardTotalPoint((DungeonPrepData)(data)).ToString();
		}

		private (string NumText, string NameText) CalcSpaceText()
		{
			int num = 1;
			object obj11 = default;
			object obj5 = default;
			<>c__DisplayClass54_0 obj6 = default;
			int num2 = default;
			int num4 = default;
			<>c__DisplayClass54_0 obj4 = default;
			DungeonFlowContext dungeonFlowContext2 = default;
			<>c__DisplayClass54_0 obj9 = default;
			object bag = default;
			DungeonPrepData dungeonPrepData = default;
			<>c__DisplayClass54_0 obj3 = default;
			DungeonFlowContext dungeonFlowContext = default;
			object obj = default;
			while (true)
			{
				int num3;
				<>c__DisplayClass54_0 obj7;
				object obj8;
				string text;
				object obj12;
				switch (num)
				{
				case 2:
				{
					object obj10 = obj11;
					if (obj10 == null)
					{
						obj5 = obj10;
						num = 13;
					}
					else
					{
						obj5 = obj10;
						num = 4;
					}
					continue;
				}
				case 4:
					num3 = ((List<ReflectionBagData>)obj5).FindIndex((Predicate<ReflectionBagData>)obj6.<CalcSpaceText>b__0);
					goto IL_0246;
				case 9:
					return (NumText: string.Empty, NameText: string.Empty);
				case 7:
					num2 = num4;
					num = ((num2 < 0) ? 3 : 8);
					continue;
				case 10:
					obj7 = obj4;
					obj8 = null;
					goto IL_01f0;
				case 17:
					text = obj6.bag.BagName;
					goto IL_0254;
				case 13:
					num3 = -1;
					goto IL_0246;
				case 16:
					obj12 = null;
					goto IL_021c;
				case 5:
					obj12 = dungeonFlowContext2.BagList;
					goto IL_021c;
				case 12:
				{
					DungeonFlowContext context = _context;
					if (context == null)
					{
						dungeonFlowContext2 = context;
						num = 16;
					}
					else
					{
						dungeonFlowContext2 = context;
						num = 5;
					}
					continue;
				}
				case 6:
					obj9.bag = (ReflectionBagData)bag;
					num = ((obj6.bag != null) ? 12 : 9);
					continue;
				case 8:
					if (string.IsNullOrWhiteSpace(obj6.bag.BagName))
					{
						text = "中继空间";
						goto IL_0254;
					}
					num = 17;
					continue;
				case 3:
					return (NumText: string.Empty, NameText: string.Empty);
				case 15:
					obj7 = obj4;
					obj8 = dungeonPrepData.ChessBag;
					goto IL_01f0;
				case 11:
					obj7 = obj3;
					obj8 = null;
					goto IL_01f0;
				case 14:
				{
					<>c__DisplayClass54_0 obj2 = obj3;
					DungeonPrepData data = dungeonFlowContext.Data;
					if (data == null)
					{
						dungeonPrepData = data;
						obj4 = obj2;
						num = 10;
					}
					else
					{
						dungeonPrepData = data;
						obj4 = obj2;
						num = 15;
					}
					continue;
				}
				case 0:
					{
						string item = (string)obj;
						return (NumText: ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))).ToString("D2"), NameText: item);
					}
					IL_0254:
					obj = text;
					num = 0;
					continue;
					IL_01f0:
					bag = obj8;
					obj9 = obj7;
					num = 6;
					continue;
					IL_0246:
					num4 = num3;
					num = 7;
					continue;
					IL_021c:
					obj11 = obj12;
					num = 2;
					continue;
				}
				obj6 = new <>c__DisplayClass54_0();
				<>c__DisplayClass54_0 obj13 = obj6;
				DungeonFlowContext context2 = _context;
				if (context2 == null)
				{
					dungeonFlowContext = context2;
					obj3 = obj13;
					num = 11;
				}
				else
				{
					dungeonFlowContext = context2;
					obj3 = obj13;
					num = 14;
				}
			}
		}

		private static (string Name1, string Rank1, string Name2, string Rank2) CalcAssistText(DungeonPrepData data)
		{
			string item = default;
			string item2 = default;
			string item3 = default;
			string item4 = default;
			object obj = default;
			List<Item_AssistCardData> list = default;
						goto __obf_state_645_default;
			__obf_state_645_default:
				item = null;
				item2 = null;
				item3 = null;
				item4 = null;
				obj = data?.AssistCards;
				goto __obf_state_645_1;
			__obf_state_645_8:
				if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_645_3;
				}
				goto IL_0184;
			__obf_state_645_1:
				list = (List<Item_AssistCardData>)obj;
				if (list != null)
				{
					goto __obf_state_645_8;
				}
				goto IL_003d;
			__obf_state_645_7:
				if (list.Count > (1))
				{
					goto __obf_state_645_0;
				}
				goto IL_003d;
			__obf_state_645_0:
				if (list[1] != null)
				{
					goto __obf_state_645_6;
				}
				goto IL_003d;
			__obf_state_645_6:
				item3 = DungeonSummaryPanel.GetAssistCardName((Item_AssistCardData)(list[1]));
				item4 = DungeonSummaryPanel.GetAssistCardRank((Item_AssistCardData)(list[1]));
				goto IL_003d;
			__obf_state_645_3:
				if (list[0] != null)
				{
					goto __obf_state_645_4;
				}
				goto IL_0184;
			__obf_state_645_4:
				item = DungeonSummaryPanel.GetAssistCardName((Item_AssistCardData)(list[ExprUtility.Multiply((-1691519837), (0))]));
				item2 = DungeonSummaryPanel.GetAssistCardRank((Item_AssistCardData)(list[0]));
				goto IL_0184;
			__obf_state_645_2:
				{
					return (Name1: item, Rank1: item2, Name2: item3, Rank2: item4);
				}
			IL_003d:
				goto __obf_state_645_2;
			IL_0184:
				goto __obf_state_645_7;


		}

		private static string GetAssistCardName(Item_AssistCardData card)
		{
			int num = 3;
			string text = default;
			object obj2 = default;
			CAssistConf cAssistConf = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_0090;
				case 1:
					text = (string)obj2;
					if (!string.IsNullOrEmpty(text))
					{
						num = 2;
						continue;
					}
					return text;
				case 4:
					obj = ((CAssistConf)(cAssistConf)).Name;
					goto IL_0090;
				case 2:
					{
						return ZString.Format((string)("Lv. {0} {1}"), (DungeonSummaryPanel.GetAssistCardLevel((Item_AssistCardData)(card))), (string)(text));
					}
					IL_0090:
					obj2 = obj;
					num = 1;
					continue;
				}
				CAssistConf cAssistConf2 = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((card.id));
				if (cAssistConf2 == null)
				{
					cAssistConf = cAssistConf2;
					num = 0;
				}
				else
				{
					cAssistConf = cAssistConf2;
					num = 4;
				}
			}
		}

		private static string GetAssistCardRank(Item_AssistCardData card)
		{
			int num = 1;
			CAssistConf cAssistConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((card.id));
					if (cAssistConf == null)
					{
						return string.Empty;
					}
					break;
				case 0:
					return CultivationViewUtil.GetCardRarityText((CardRarityEnum)((int)((CAssistConf)(cAssistConf)).Rarity));
				}
				num = 0;
			}
		}

		private static int GetAssistCardLevel(Item_AssistCardData card)
		{
			return ((card != null) ? 1 : 0) switch
			{
				1 => card.level, 
				_ => 0, 
			};
		}

		private static Item_PrgTabBase.ETabSeq GetPrepSeq(Item_Summary_TabBase.ETabType type)
		{
			return (type switch
			{
				Item_Summary_TabBase.ETabType.Assist => 4, 
				Item_Summary_TabBase.ETabType.Record => 0, 
				Item_Summary_TabBase.ETabType.Challenge => 2, 
				Item_Summary_TabBase.ETabType.Space => 1, 
				_ => 3, 
			}) switch
			{
				2 => (Item_PrgTabBase.ETabSeq)3, 
				1 => (Item_PrgTabBase.ETabSeq)2, 
				4 => (Item_PrgTabBase.ETabSeq)(4), 
				3 => (Item_PrgTabBase.ETabSeq)(0), 
				_ => (Item_PrgTabBase.ETabSeq)(1), 
			};
		}

		private bool IsTabVisible(Item_Summary_TabBase.ETabType type)
		{
			int num = 1;
			DungeonFlowContext dungeonFlowContext3 = default;
			DungeonFlowContext dungeonFlowContext4 = default;
			DungeonFlowContext dungeonFlowContext = default;
			int num2 = default;
			while (true)
			{
				DungeonFlowContext dungeonFlowContext2;
				int num3;
				switch (num)
				{
				case 2:
					dungeonFlowContext2 = dungeonFlowContext3;
					num3 = 0;
					goto IL_0064;
				case 0:
					dungeonFlowContext2 = dungeonFlowContext3;
					num3 = dungeonFlowContext4.ScriptID;
					goto IL_0064;
				case 3:
					{
						return DungeonPrepFlow.IsTabEnterable((DungeonFlowContext)(dungeonFlowContext), (num2), (Item_PrgTabBase.ETabSeq)((int)DungeonSummaryPanel.GetPrepSeq((Item_Summary_TabBase.ETabType)((int)type))));
					}
					IL_0064:
					num2 = num3;
					dungeonFlowContext = dungeonFlowContext2;
					num = 3;
					continue;
				}
				DungeonFlowContext context = _context;
				DungeonFlowContext context2 = _context;
				if (context2 == null)
				{
					dungeonFlowContext4 = context2;
					dungeonFlowContext3 = context;
					num = 2;
				}
				else
				{
					dungeonFlowContext4 = context2;
					dungeonFlowContext3 = context;
					num = 0;
				}
			}
		}

		private void SetTeamSlotData(IPCharacterData data, Item_Dungeon_TeamSlot item, int idx)
		{
			((Item_Dungeon_TeamSlot)(item)).SetData((IPCharacterData)(data), (((idx == 0) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
