namespace VGame.YIUI
{
	public static class CultivationViewUtil
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<(int type, int value)> <>9__31_0;

			internal int <GetMemoryCardSumValues>b__31_0((int type, int value) lhs, (int type, int value) rhs)
			{
				return lhs.type.CompareTo(rhs.type);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public Action<bool> onContinue;

			internal void <HandleCultivationScriptCost>b__0()
			{
				int num = 1;
				Action<bool> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						action((byte)(1) != 0);
						return;
					}
					Action<bool> action2 = onContinue;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowEnergyNotEnoughConfirmPopup>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public MessageBoxStyle style;

				public <>c__DisplayClass23_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass23_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 6 : 3);
						ETTask eTTask = default;
						System.Action action = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0159;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0159;
							case 0:
								((ETTask)(eTTask)).GetResult();
								num2 = ((style == (MessageBoxStyle)(1)) ? 9 : 7);
								continue;
							case 8:
							{
								System.Action action2 = obj.onConfirm;
								if (action2 == null)
								{
									action = action2;
									num2 = 1;
								}
								else
								{
									action = action2;
									num2 = 2;
								}
								continue;
							}
							case 9:
								((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<EnergyRecoverPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
								break;
							case 2:
								action();
								break;
							case 7:
								if (style == (MessageBoxStyle)2)
								{
									num2 = 5;
									continue;
								}
								break;
							case 1:
								break;
							case 5:
								if (obj.continueOnCancel)
								{
									num2 = 8;
									continue;
								}
								break;
							case 4:
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_0159:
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

			public bool continueOnCancel;

			public System.Action onConfirm;

			[AsyncStateMachine(typeof(<<ShowEnergyNotEnoughConfirmPopup>b__0>d))]
			internal unsafe ETTask <ShowEnergyNotEnoughConfirmPopup>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<ShowEnergyNotEnoughConfirmPopup>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass59_0
		{
			public CultivationCharacterData character;

			public int liveID;

			public Func<CultivationCharacterData, bool> <>9__0;

			internal bool <GetLiveWatchItems>b__0(CultivationCharacterData x)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2), (liveID));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((x.IP != character.IP) ? 1 : 0);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass60_0
		{
			public CultivationCharacterData character;

			public int trainingID;

			public Func<CultivationCharacterData, bool> <>9__0;

			internal bool <GetTrainingWatchItems>b__0(CultivationCharacterData x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(4), (trainingID));
					case 2:
						return (byte)(0) != 0;
					}
					num = ((x.IP != character.IP) ? 1 : 2);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FillBoardMemoryCardDetails>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<MemoryCardBriefData> cards;

			private MemoryCardComponent <memoryCardComp>5__2;

			private VGame.Core.Pool.PooledObject<List<int>> <__scriptIDs>5__3;

			private List<int>.Enumerator <>7__wrap3;

			private int <scriptID>5__5;

			private VGame.Core.Pool.PooledObject<List<int>> <__ids>5__6;

			private List<int> <ids>5__7;

			private int <i>5__8;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00c6;
					}
					int num2 = 2;
					List<int> list = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<memoryCardComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).MemoryCardComp();
							if (<memoryCardComp>5__2 == null)
							{
								goto end_IL_002d;
							}
							num2 = 1;
							continue;
						case 3:
							if (cards.Count != 0)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_002d;
						default:
							if (cards == null)
							{
								goto end_IL_002d;
							}
							num2 = 3;
							continue;
						case 1:
							<__scriptIDs>5__3 = VGame.Core.Pool.ListPool<int>.Get(out list);
							break;
						}
						goto IL_00c6;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00c6:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							List<MemoryCardBriefData>.Enumerator enumerator = cards.GetEnumerator();
							try
							{
								MemoryCardBriefData current = default;
								while (true)
								{
									IL_012f:
									num2 = 4;
									while (true)
									{
										switch (num2)
										{
										case 3:
											if (((MemoryCardBriefData)(current)).Statuses == null)
											{
												num2 = 2;
												continue;
											}
											break;
										case 2:
											if (((MemoryCardBriefData)(current)).CardID > 0)
											{
												num2 = 1;
												continue;
											}
											break;
										case 0:
											list.Add(((MemoryCardBriefData)(current)).ScriptID);
											break;
										case 1:
											if (!list.Contains(((MemoryCardBriefData)(current)).ScriptID))
											{
												num2 = 0;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num2 = 3;
												continue;
											}
											break;
										case 4:
											if (enumerator.MoveNext())
											{
												num2 = 5;
												continue;
											}
											goto end_IL_0102;
										}
										goto IL_012f;
										continue;
										end_IL_0102:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											goto IL_01e7;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_01e7:
									num2 = 0;
								}
							}
							switch (0)
							{
							}
							<>7__wrap3 = list.GetEnumerator();
						}
						try
						{
							if (num == 0)
							{
								goto IL_02a1;
							}
							goto IL_07d2;
							IL_07d2:
							num2 = 1;
							goto IL_07c1;
							IL_07c1:
							switch (num2)
							{
							case 1:
								goto IL_07f0;
							}
							<__ids>5__6 = default;
							<ids>5__7 = null;
							goto IL_07d2;
							IL_07f0:
							if (<>7__wrap3.MoveNext())
							{
								switch (0)
								{
								}
								<scriptID>5__5 = <>7__wrap3.Current;
								<__ids>5__6 = VGame.Core.Pool.ListPool<int>.Get(out <ids>5__7);
								goto IL_02a1;
							}
							goto end_IL_024e;
							IL_02a1:
							try
							{
								if (num != 0)
								{
									switch (0)
									{
									}
									List<MemoryCardBriefData>.Enumerator enumerator = cards.GetEnumerator();
									try
									{
										MemoryCardBriefData current2 = default;
										while (true)
										{
											IL_0392:
											num2 = 3;
											while (true)
											{
												switch (num2)
												{
												case 5:
													if (((MemoryCardBriefData)(current2)).ScriptID == <scriptID>5__5)
													{
														num2 = 0;
														continue;
													}
													break;
												case 4:
													if (((MemoryCardBriefData)(current2)).CardID > 0)
													{
														num2 = 5;
														continue;
													}
													break;
												case 0:
													<ids>5__7.Add(((MemoryCardBriefData)(current2)).CardID);
													break;
												default:
													current2 = enumerator.Current;
													if (current2 != null)
													{
														num2 = 1;
														continue;
													}
													break;
												case 1:
													if (((MemoryCardBriefData)(current2)).Statuses == null)
													{
														num2 = 4;
														continue;
													}
													break;
												case 3:
													if (!enumerator.MoveNext())
													{
														goto end_IL_02e0;
													}
													num2 = 2;
													continue;
												}
												goto IL_0392;
												continue;
												end_IL_02e0:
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
													goto IL_03dc;
												}
												break;
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_03dc:
											num2 = 0;
										}
									}
									num2 = 4;
								}
								else
								{
									num2 = 3;
								}
								ETTask<List<MemoryCardBriefData>> eTTask = default;
								List<MemoryCardBriefData> list2 = default;
								int num3 = default;
								MemoryCardBriefData current3 = default;
								while (true)
								{
									switch (num2)
									{
									case 3:
										eTTask = (ETTask<List<MemoryCardBriefData>>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0536;
									case 0:
									{
										List<int> range = <ids>5__7.GetRange(<i>5__8, Math.Min(18, <ids>5__7.Count - <i>5__8));
										eTTask = ((ETTask<List<MemoryCardBriefData>>)(((MemoryCardComponent)(<memoryCardComp>5__2)).RequestMemoryCardDetails((<scriptID>5__5), (IEnumerable<int>)(range)))).GetAwaiter();
										if (!((ETTask<List<MemoryCardBriefData>>)(eTTask)).IsCompleted)
										{
											num2 = 2;
											break;
										}
										goto IL_0536;
									}
									case 2:
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 1:
										list2 = ((ETTask<List<MemoryCardBriefData>>)(eTTask)).GetResult();
										if (list2 != null)
										{
											num2 = 5;
											break;
										}
										goto IL_0717;
									default:
										<i>5__8 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0755;
									case 5:
										{
											List<MemoryCardBriefData>.Enumerator enumerator = list2.GetEnumerator();
											try
											{
												while (true)
												{
													IL_05ad:
													num2 = 6;
													while (true)
													{
														switch (num2)
														{
														case 4:
															if (cards[num3] != null)
															{
																num2 = 3;
																continue;
															}
															goto IL_05c8;
														case 1:
															if (num3 < cards.Count)
															{
																num2 = 4;
																continue;
															}
															break;
														case 6:
															if (!enumerator.MoveNext())
															{
																goto end_IL_0581;
															}
															num2 = 7;
															continue;
														case 2:
															num3 = ExprUtility.Multiply((-1691519837), (0));
															goto IL_05f3;
														case 3:
															if (((MemoryCardBriefData)(cards[num3])).CardID == ((MemoryCardBriefData)(current3)).CardID)
															{
																num2 = 5;
																continue;
															}
															goto IL_05c8;
														default:
															current3 = enumerator.Current;
															if (current3 != null)
															{
																num2 = 2;
																continue;
															}
															break;
														case 5:
															cards[num3] = current3;
															goto IL_05c8;
														case 0:
															{
																num3 += 1;
																goto IL_05f3;
															}
															IL_05c8:
															num2 = 0;
															continue;
															IL_05f3:
															num2 = 1;
															continue;
														}
														goto IL_05ad;
														continue;
														end_IL_0581:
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
											goto IL_0717;
										}
										IL_0717:
										num2 = 1;
										goto IL_0706;
										IL_0706:
										switch (num2)
										{
										case 0:
											goto IL_073d;
										}
										<i>5__8 = ExprUtility.Add((<i>5__8), (18));
										goto IL_0755;
										IL_073d:
										if (<i>5__8 < <ids>5__7.Count)
										{
											num2 = 0;
											break;
										}
										goto end_IL_040c;
										IL_0536:
										num2 = 1;
										break;
										IL_0755:
										num2 = 0;
										goto IL_0706;
									}
									continue;
									end_IL_040c:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											goto IL_0784;
										}
										break;
									case 0:
										((IDisposable)<__ids>5__6/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0784:
									num2 = 0;
								}
							}
							num2 = 0;
							goto IL_07c1;
							end_IL_024e:;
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
										goto IL_0835;
									}
									break;
								case 1:
									((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0835:
								num2 = 1;
							}
						}
						switch (0)
						{
						default:
							<>7__wrap3 = default;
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_08c3;
								}
								break;
							case 0:
								((IDisposable)<__scriptIDs>5__3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_08c3:
							num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<memoryCardComp>5__2 = null;
					<__scriptIDs>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<memoryCardComp>5__2 = null;
				<__scriptIDs>5__3 = default;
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
		private struct <GetDisplayTeamCharactersAsync>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<IPCharacterData>> <>t__builder;

			public CultivationComponent cultivation;

			public DungeonFlowContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<IPCharacterData> list;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					cfg.Cultivation.CCultivationScript cCultivationScript2 = default;
					ETTask<bool> eTTask = default;
					ScenarioComponent scenarioComponent = default;
					List<IPCharacterData> list2 = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						default:
						{
							cfg.Cultivation.CCultivationScript cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((cultivation.ScriptID));
							if (cCultivationScript == null)
							{
								cCultivationScript2 = cCultivationScript;
								num2 = 7;
							}
							else
							{
								cCultivationScript2 = cCultivationScript;
								num2 = 3;
							}
							continue;
						}
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0206;
						case 12:
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scenarioComponent != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00df;
						case 9:
							list = list2;
							break;
						case 7:
							num4 = 0;
							goto IL_0279;
						case 8:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(scenarioComponent)).EnsureScriptDataAsync((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0206;
						case 10:
							list2 = DungeonPrepFlow.GetStoryTeam((DungeonFlowContext)(context));
							if (list2 != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_01fa;
						case 6:
							if (list2.Count > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_01fa;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<IPCharacterData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num4 = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript2)).Type == (cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
							goto IL_0279;
						case 11:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_00df;
						case 5:
							if (num3 != 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_01fa;
						case 4:
							{
								list = CultivationViewUtil.GetLiveTeamCharacters((CultivationComponent)(cultivation));
								break;
							}
							IL_00df:
							num2 = 10;
							continue;
							IL_01fa:
							num2 = 4;
							continue;
							IL_0206:
							num2 = 11;
							continue;
							IL_0279:
							num3 = num4;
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
					((ETAsyncTaskMethodBuilder<List<IPCharacterData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<List<IPCharacterData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<IPCharacterData>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<IPCharacterData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class <GetWatchAttributeGradeItems>d__66 : IEnumerable<CultivationWatchAttributeGradeData>, IEnumerable, IEnumerator<CultivationWatchAttributeGradeData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationWatchAttributeGradeData <>2__current;

			private int <>l__initialThreadId;

			private cfg.ip_character.IPCharacterEnum characterIP;

			public cfg.ip_character.IPCharacterEnum <>3__characterIP;

			private Dictionary<int, int> afterAttributes;

			public Dictionary<int, int> <>3__afterAttributes;

			private Dictionary<int, int> beforeAttributes;

			public Dictionary<int, int> <>3__beforeAttributes;

			private CultivationCharacterData <character>5__2;

			private Dictionary<int, int>.Enumerator <>7__wrap2;

			CultivationWatchAttributeGradeData IEnumerator<CultivationWatchAttributeGradeData>.Current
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
			public <GetWatchAttributeGradeItems>d__66(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationViewUtil.<GetWatchAttributeGradeItems>d__66)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private unsafe bool MoveNext()
			{
				try
				{
					int num = 10;
					int num4 = default;
					cfg.Cultivation.EAttributeType eAttributeType = default;
					int num2 = default;
					int value = default;
					cfg.Cultivation.AttributeGrade attributeGrade = default;
					int num3 = default;
					cfg.Cultivation.AttributeGrade attributeGrade2 = default;
					while (true)
					{
						switch (num)
						{
						case 4:
							num = ((num4 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 1);
							break;
						default:
							num4 = <>1__state;
							num = ((num4 == 0) ? 14 : 4);
							break;
						case 1:
							<>1__state = -3;
							goto IL_014c;
						case 14:
						{
							<>1__state = -1;
							CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
							<character>5__2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
							num = ((<character>5__2 == null) ? 5 : 9);
							break;
						}
						case 6:
							eAttributeType = (cfg.Cultivation.EAttributeType)num2;
							if (CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)eAttributeType), (value), out attributeGrade))
							{
								num = 12;
								break;
							}
							goto IL_014c;
						case 8:
							return (byte)(0) != 0;
						case 3:
							(num2, num3) = <>7__wrap2.Current;
							if (beforeAttributes.TryGetValue(num2, out value))
							{
								num = 7;
								break;
							}
							goto IL_014c;
						case 5:
							return (byte)(0) != 0;
						case 11:
							if (((cfg.Cultivation.AttributeGrade)(attributeGrade)).GradeType > ((cfg.Cultivation.AttributeGrade)(attributeGrade2)).GradeType)
							{
								num = 13;
								break;
							}
							goto IL_014c;
						case 7:
							if (num3 - value > 0)
							{
								num = 6;
								break;
							}
							goto IL_014c;
						case 13:
							<>2__current = new CultivationWatchAttributeGradeData
							{
								IP = <character>5__2.IP,
								StoryCharacterID = <character>5__2.StoryCharacterID,
								AttributeType = eAttributeType,
								PrevGradeType = ((cfg.Cultivation.AttributeGrade)(attributeGrade)).GradeType,
								NextGradeType = ((cfg.Cultivation.AttributeGrade)(attributeGrade2)).GradeType
							};
							<>1__state = 1;
							return (byte)(1) != 0;
						case 12:
							if (CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)eAttributeType), (num3), out attributeGrade2))
							{
								num = 11;
								break;
							}
							goto IL_014c;
						case 2:
							num = (<>7__wrap2.MoveNext() ? 3 : 0);
							break;
						case 9:
							<>7__wrap2 = afterAttributes.GetEnumerator();
							<>1__state = -3;
							goto IL_014c;
						case 0:
							{
								((CultivationViewUtil.<GetWatchAttributeGradeItems>d__66)(this)).<>m__Finally1();
								<>7__wrap2 = default;
								return (byte)(0) != 0;
							}
							IL_014c:
							num = 2;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationWatchAttributeGradeData> IEnumerable<CultivationWatchAttributeGradeData>.GetEnumerator()
			{
				<GetWatchAttributeGradeItems>d__66 obj = default;
								goto __obf_state_128_default;
				__obf_state_128_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_128_1;
					}
					goto IL_00a3;
				__obf_state_128_4:
					obj = new <GetWatchAttributeGradeItems>d__66(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0039;
				__obf_state_128_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_128_0;
					}
					goto IL_00a3;
				__obf_state_128_1:
					<>1__state = 0;
					obj = this;
					goto IL_0039;
				__obf_state_128_3:
					{
						obj.characterIP = <>3__characterIP;
						obj.beforeAttributes = <>3__beforeAttributes;
						obj.afterAttributes = <>3__afterAttributes;
						return obj;
					}
				IL_00a3:
					goto __obf_state_128_4;
				IL_0039:
					goto __obf_state_128_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationWatchAttributeGradeData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetWatchAttributeValueItems>d__64 : IEnumerable<CultivationWatchAttributeValueData>, IEnumerable, IEnumerator<CultivationWatchAttributeValueData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationWatchAttributeValueData <>2__current;

			private int <>l__initialThreadId;

			private cfg.ip_character.IPCharacterEnum characterIP;

			public cfg.ip_character.IPCharacterEnum <>3__characterIP;

			private Dictionary<int, int> afterAttributes;

			public Dictionary<int, int> <>3__afterAttributes;

			private Dictionary<int, int> beforeAttributes;

			public Dictionary<int, int> <>3__beforeAttributes;

			private bool isExtra;

			public bool <>3__isExtra;

			private CultivationCharacterData <character>5__2;

			private Dictionary<int, int>.Enumerator <>7__wrap2;

			CultivationWatchAttributeValueData IEnumerator<CultivationWatchAttributeValueData>.Current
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
			public <GetWatchAttributeValueItems>d__64(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationViewUtil.<GetWatchAttributeValueItems>d__64)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private unsafe bool MoveNext()
			{
				try
				{
					int num = 10;
					cfg.Cultivation.EAttributeType eAttributeType = default;
					cfg.Cultivation.AttributeGrade attributeGrade = default;
					int num6 = default;
					cfg.Cultivation.EAttributeGrowthLevelType growthLevelTypeType = default;
					int num5 = default;
					int value = default;
					int num7 = default;
					int num4 = default;
					while (true)
					{
						switch (num)
						{
						case 6:
							if (CultivationUtil.TryGetAttributeGrowthLevelType((cfg.Cultivation.EAttributeType)((int)eAttributeType), (cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(attributeGrade)).GradeType), (num6), out growthLevelTypeType))
							{
								num = 13;
								break;
							}
							goto IL_0167;
						case 3:
							return (byte)(0) != 0;
						case 4:
							num6 = ExprUtility.Subtract((num5), (value));
							if (num6 > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 0;
								break;
							}
							goto IL_0167;
						case 8:
							num = ((num7 == (1)) ? 11 : 5);
							break;
						case 12:
						{
							<>1__state = -1;
							CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
							<character>5__2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
							num = ((<character>5__2 != null) ? 1 : 3);
							break;
						}
						case 5:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 13:
						{
							CultivationWatchAttributeValueData cultivationWatchAttributeValueData = new CultivationWatchAttributeValueData
							{
								StoryCharacterID = <character>5__2.StoryCharacterID,
								IP = <character>5__2.IP,
								AttributeType = eAttributeType,
								GrowthLevelTypeType = growthLevelTypeType,
								AddedAttributeValue = num6
							};
							((CultivationWatchAttributeValueData)(cultivationWatchAttributeValueData)).GreatSuccess = ((isExtra ? ((byte)1) : ((byte)0))) != 0;
							<>2__current = cultivationWatchAttributeValueData;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						}
						default:
							num7 = <>1__state;
							num = ((num7 != 0) ? 8 : 12);
							break;
						case 9:
							num = (<>7__wrap2.MoveNext() ? 2 : 7);
							break;
						case 0:
							eAttributeType = (cfg.Cultivation.EAttributeType)num4;
							if (CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)eAttributeType), (value), out attributeGrade))
							{
								num = 6;
								break;
							}
							goto IL_0167;
						case 1:
							<>7__wrap2 = afterAttributes.GetEnumerator();
							<>1__state = -3;
							goto IL_0167;
						case 2:
							(num4, num5) = <>7__wrap2.Current;
							if (beforeAttributes.TryGetValue(num4, out value))
							{
								num = 4;
								break;
							}
							goto IL_0167;
						case 11:
							<>1__state = -3;
							goto IL_0167;
						case 7:
							{
								((CultivationViewUtil.<GetWatchAttributeValueItems>d__64)(this)).<>m__Finally1();
								<>7__wrap2 = default;
								return (byte)(0) != 0;
							}
							IL_0167:
							num = 9;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationWatchAttributeValueData> IEnumerable<CultivationWatchAttributeValueData>.GetEnumerator()
			{
				<GetWatchAttributeValueItems>d__64 obj = default;
								goto __obf_state_129_default;
				__obf_state_129_4:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_129_2;
					}
					goto IL_0056;
				__obf_state_129_default:
					if (<>1__state == -2)
					{
						goto __obf_state_129_4;
					}
					goto IL_0056;
				__obf_state_129_3:
					obj = new <GetWatchAttributeValueItems>d__64(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0039;
				__obf_state_129_2:
					<>1__state = 0;
					obj = this;
					goto IL_0039;
				__obf_state_129_0:
					{
						obj.characterIP = <>3__characterIP;
						obj.beforeAttributes = <>3__beforeAttributes;
						obj.afterAttributes = <>3__afterAttributes;
						obj.isExtra = <>3__isExtra;
						return obj;
					}
				IL_0039:
					goto __obf_state_129_0;
				IL_0056:
					goto __obf_state_129_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationWatchAttributeValueData>)(this)).GetEnumerator();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenDungeonPrepDisplay>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private CultivationComponent <cultivation>5__2;

			private CultivationDungeonBoardData <board>5__3;

			private DungeonFlowContext <context>5__4;

			private object <>u__1;

			private DungeonPrepData <>7__wrap4;

			private DungeonPrepData <>7__wrap5;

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
						0 => 15, 
						2 => 8, 
						1 => 27, 
						_ => 32, 
					};
					DungeonPrepData dungeonPrepData22 = default;
					object obj11 = default;
					object chessBag = default;
					DungeonPrepData dungeonPrepData24 = default;
					DungeonPrepData dungeonPrepData11 = default;
					CultivationDungeonBoardData cultivationDungeonBoardData10 = default;
					DungeonPrepData dungeonPrepData7 = default;
					object memoryCards = default;
					CultivationDungeonBoardData cultivationDungeonBoardData4 = default;
					DungeonPrepData dungeonPrepData21 = default;
					DungeonPrepData dungeonPrepData2 = default;
					DungeonPrepData dungeonPrepData28 = default;
					ETTask eTTask = default;
					ETTask<List<IPCharacterData>> eTTask2 = default;
					DungeonPrepData dungeonPrepData9 = default;
					DungeonPrepData dungeonPrepData31 = default;
					int difficulty = default;
					CultivationDungeonBoardData cultivationDungeonBoardData5 = default;
					object chessCards = default;
					DungeonPrepData dungeonPrepData13 = default;
					CultivationDungeonBoardData cultivationDungeonBoardData6 = default;
					DungeonPrepData dungeonPrepData17 = default;
					DungeonPrepData dungeonPrepData15 = default;
					object skillAssistCards = default;
					CultivationDungeonBoardData cultivationDungeonBoardData2 = default;
					DungeonPrepData dungeonPrepData27 = default;
					object obj15 = default;
					DungeonPrepData dungeonPrepData25 = default;
					object obj13 = default;
					object assistCards = default;
					DungeonPrepData dungeonPrepData4 = default;
					CultivationDungeonBoardData cultivationDungeonBoardData = default;
					DungeonPrepData dungeonPrepData18 = default;
					object obj9 = default;
					DungeonPrepData dungeonPrepData6 = default;
					object obj4 = default;
					while (true)
					{
						DungeonPrepData dungeonPrepData23;
						object obj12;
						DungeonPrepData dungeonPrepData10;
						object obj6;
						DungeonPrepData dungeonPrepData;
						object obj;
						DungeonPrepData dungeonPrepData26;
						object obj14;
						DungeonPrepData dungeonPrepData5;
						object obj3;
						DungeonPrepData dungeonPrepData8;
						object obj5;
						DungeonPrepData dungeonPrepData12;
						int num3;
						DungeonPrepData dungeonPrepData16;
						object obj8;
						DungeonPrepData dungeonPrepData3;
						object obj2;
						DungeonPrepData dungeonPrepData20;
						object obj10;
						DungeonPrepData dungeonPrepData14;
						object obj7;
						switch (num2)
						{
						case 33:
							dungeonPrepData23 = dungeonPrepData22;
							obj12 = obj11;
							if (obj12 == null)
							{
								chessBag = obj12;
								dungeonPrepData24 = dungeonPrepData23;
								num2 = 23;
								continue;
							}
							goto IL_06b4;
						case 1:
							dungeonPrepData10 = dungeonPrepData11;
							obj6 = cultivationDungeonBoardData10.AssistCards;
							goto IL_0734;
						case 6:
						{
							dungeonPrepData7.MemoryCards = (List<MemoryCardBriefData>)memoryCards;
							DungeonPrepData dungeonPrepData33 = <>7__wrap5;
							CultivationDungeonBoardData cultivationDungeonBoardData11 = <board>5__3;
							if (cultivationDungeonBoardData11 == null)
							{
								cultivationDungeonBoardData4 = cultivationDungeonBoardData11;
								dungeonPrepData21 = dungeonPrepData33;
								num2 = 24;
							}
							else
							{
								cultivationDungeonBoardData4 = cultivationDungeonBoardData11;
								dungeonPrepData21 = dungeonPrepData33;
								num2 = 19;
							}
							continue;
						}
						default:
							<cultivation>5__2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							<board>5__3 = ((CultivationScriptComponent)(((CultivationComponent)(<cultivation>5__2)).ScriptComp())).GetDungeonBoard();
							if (<board>5__3 == null)
							{
								break;
							}
							num2 = 22;
							continue;
						case 21:
							dungeonPrepData = dungeonPrepData2;
							obj = null;
							goto IL_0784;
						case 28:
							dungeonPrepData26 = dungeonPrepData28;
							obj14 = new List<ReflectionBagCardData>();
							goto IL_0704;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05bc;
						case 12:
							dungeonPrepData5 = dungeonPrepData7;
							obj3 = new List<MemoryCardBriefData>();
							goto IL_0664;
						case 20:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							dungeonPrepData8 = dungeonPrepData9;
							obj5 = null;
							goto IL_0644;
						case 34:
						{
							dungeonPrepData31.Difficulty = difficulty;
							<>7__wrap5.TeamID = ((CultivationComponent)(<cultivation>5__2)).GetTeamID();
							DungeonPrepData data = <>7__wrap5;
							<>7__wrap4 = null;
							<>7__wrap5 = null;
							<context>5__4.Data = data;
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<DungeonPrepPanel, DungeonPrepOpenParam>((DungeonPrepOpenParam)(new DungeonPrepOpenParam
							{
								Mode = (DungeonPrepPanelMode)(1),
								Context = <context>5__4
							}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_05bc;
						}
						case 31:
						{
							List<IPCharacterData> characters = ((ETTask<List<IPCharacterData>>)(eTTask2)).GetResult();
							<>7__wrap4.Characters = characters;
							DungeonPrepData dungeonPrepData34 = <>7__wrap5;
							CultivationDungeonBoardData cultivationDungeonBoardData12 = <board>5__3;
							if (cultivationDungeonBoardData12 == null)
							{
								cultivationDungeonBoardData5 = cultivationDungeonBoardData12;
								dungeonPrepData9 = dungeonPrepData34;
								num2 = 10;
							}
							else
							{
								cultivationDungeonBoardData5 = cultivationDungeonBoardData12;
								dungeonPrepData9 = dungeonPrepData34;
								num2 = 36;
							}
							continue;
						}
						case 30:
						{
							dungeonPrepData28.ChessCards = (List<ReflectionBagCardData>)chessCards;
							DungeonPrepData dungeonPrepData32 = <>7__wrap5;
							CultivationDungeonBoardData cultivationDungeonBoardData9 = <board>5__3;
							if (cultivationDungeonBoardData9 == null)
							{
								cultivationDungeonBoardData10 = cultivationDungeonBoardData9;
								dungeonPrepData11 = dungeonPrepData32;
								num2 = 38;
							}
							else
							{
								cultivationDungeonBoardData10 = cultivationDungeonBoardData9;
								dungeonPrepData11 = dungeonPrepData32;
								num2 = 1;
							}
							continue;
						}
						case 0:
							dungeonPrepData12 = dungeonPrepData13;
							num3 = 0;
							goto IL_07d4;
						case 25:
						{
							dungeonPrepData24.ChessBag = (ReflectionBagData)chessBag;
							DungeonPrepData dungeonPrepData30 = <>7__wrap5;
							CultivationDungeonBoardData cultivationDungeonBoardData8 = <board>5__3;
							if (cultivationDungeonBoardData8 == null)
							{
								cultivationDungeonBoardData6 = cultivationDungeonBoardData8;
								dungeonPrepData17 = dungeonPrepData30;
								num2 = 2;
							}
							else
							{
								cultivationDungeonBoardData6 = cultivationDungeonBoardData8;
								dungeonPrepData17 = dungeonPrepData30;
								num2 = 13;
							}
							continue;
						}
						case 11:
						{
							dungeonPrepData15.SkillAssistCards = (List<Item_AssistCardData>)skillAssistCards;
							DungeonPrepData dungeonPrepData29 = <>7__wrap5;
							CultivationDungeonBoardData cultivationDungeonBoardData7 = <board>5__3;
							if (cultivationDungeonBoardData7 == null)
							{
								cultivationDungeonBoardData2 = cultivationDungeonBoardData7;
								dungeonPrepData13 = dungeonPrepData29;
								num2 = 0;
							}
							else
							{
								cultivationDungeonBoardData2 = cultivationDungeonBoardData7;
								dungeonPrepData13 = dungeonPrepData29;
								num2 = 35;
							}
							continue;
						}
						case 13:
							dungeonPrepData16 = dungeonPrepData17;
							obj8 = cultivationDungeonBoardData6.ChessCards;
							goto IL_06e4;
						case 17:
							dungeonPrepData26 = dungeonPrepData27;
							obj14 = obj15;
							if (obj14 == null)
							{
								chessCards = obj14;
								dungeonPrepData28 = dungeonPrepData26;
								num2 = 28;
								continue;
							}
							goto IL_0704;
						case 27:
							eTTask2 = (ETTask<List<IPCharacterData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016f;
						case 3:
							dungeonPrepData3 = dungeonPrepData25;
							obj2 = obj13;
							if (obj2 == null)
							{
								assistCards = obj2;
								dungeonPrepData4 = dungeonPrepData3;
								num2 = 5;
								continue;
							}
							goto IL_0754;
						case 23:
							dungeonPrepData23 = dungeonPrepData24;
							obj12 = new ReflectionBagData();
							goto IL_06b4;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04bf;
						case 9:
							((ETTask)(eTTask)).GetResult();
							<context>5__4 = new DungeonFlowContext
							{
								ScriptID = <cultivation>5__2.ScriptID
							};
							<>7__wrap5 = new DungeonPrepData();
							<>7__wrap4 = <>7__wrap5;
							eTTask2 = ((ETTask<List<IPCharacterData>>)(CultivationViewUtil.GetDisplayTeamCharactersAsync((CultivationComponent)(<cultivation>5__2), (DungeonFlowContext)(<context>5__4)))).GetAwaiter();
							if (!((ETTask<List<IPCharacterData>>)(eTTask2)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_016f;
						case 24:
							dungeonPrepData20 = dungeonPrepData21;
							obj10 = null;
							goto IL_0694;
						case 36:
							dungeonPrepData8 = dungeonPrepData9;
							obj5 = cultivationDungeonBoardData5.MemoryCards;
							goto IL_0644;
						case 19:
							dungeonPrepData20 = dungeonPrepData21;
							obj10 = cultivationDungeonBoardData4.ChessBagData;
							goto IL_0694;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
						{
							dungeonPrepData4.AssistCards = (List<Item_AssistCardData>)assistCards;
							DungeonPrepData dungeonPrepData19 = <>7__wrap5;
							CultivationDungeonBoardData cultivationDungeonBoardData3 = <board>5__3;
							if (cultivationDungeonBoardData3 == null)
							{
								cultivationDungeonBoardData = cultivationDungeonBoardData3;
								dungeonPrepData2 = dungeonPrepData19;
								num2 = 21;
							}
							else
							{
								cultivationDungeonBoardData = cultivationDungeonBoardData3;
								dungeonPrepData2 = dungeonPrepData19;
								num2 = 14;
							}
							continue;
						}
						case 22:
							eTTask = ((ETTask)(CultivationViewUtil.FillBoardMemoryCardDetails((List<MemoryCardBriefData>)(<board>5__3.MemoryCards)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 26;
								continue;
							}
							goto IL_04bf;
						case 26:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 18:
							dungeonPrepData14 = dungeonPrepData18;
							obj7 = obj9;
							if (obj7 == null)
							{
								skillAssistCards = obj7;
								dungeonPrepData15 = dungeonPrepData14;
								num2 = 37;
								continue;
							}
							goto IL_07a4;
						case 2:
							dungeonPrepData16 = dungeonPrepData17;
							obj8 = null;
							goto IL_06e4;
						case 37:
							dungeonPrepData14 = dungeonPrepData15;
							obj7 = new List<Item_AssistCardData>();
							goto IL_07a4;
						case 35:
							dungeonPrepData12 = dungeonPrepData13;
							num3 = cultivationDungeonBoardData2.Difficulty;
							goto IL_07d4;
						case 38:
							dungeonPrepData10 = dungeonPrepData11;
							obj6 = null;
							goto IL_0734;
						case 16:
							dungeonPrepData5 = dungeonPrepData6;
							obj3 = obj4;
							if (obj3 == null)
							{
								memoryCards = obj3;
								dungeonPrepData7 = dungeonPrepData5;
								num2 = 12;
								continue;
							}
							goto IL_0664;
						case 5:
							dungeonPrepData3 = dungeonPrepData4;
							obj2 = new List<Item_AssistCardData>();
							goto IL_0754;
						case 14:
							dungeonPrepData = dungeonPrepData2;
							obj = cultivationDungeonBoardData.SkillAssistCards;
							goto IL_0784;
						case 29:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0644:
							obj4 = obj5;
							dungeonPrepData6 = dungeonPrepData8;
							num2 = 16;
							continue;
							IL_07a4:
							skillAssistCards = obj7;
							dungeonPrepData15 = dungeonPrepData14;
							num2 = 11;
							continue;
							IL_0664:
							memoryCards = obj3;
							dungeonPrepData7 = dungeonPrepData5;
							num2 = 6;
							continue;
							IL_0694:
							obj11 = obj10;
							dungeonPrepData22 = dungeonPrepData20;
							num2 = 33;
							continue;
							IL_04bf:
							num2 = 9;
							continue;
							IL_05bc:
							num2 = 29;
							continue;
							IL_0754:
							assistCards = obj2;
							dungeonPrepData4 = dungeonPrepData3;
							num2 = 4;
							continue;
							IL_016f:
							num2 = 31;
							continue;
							IL_06e4:
							obj15 = obj8;
							dungeonPrepData27 = dungeonPrepData16;
							num2 = 17;
							continue;
							IL_0704:
							chessCards = obj14;
							dungeonPrepData28 = dungeonPrepData26;
							num2 = 30;
							continue;
							IL_0784:
							obj9 = obj;
							dungeonPrepData18 = dungeonPrepData;
							num2 = 18;
							continue;
							IL_07d4:
							difficulty = num3;
							dungeonPrepData31 = dungeonPrepData12;
							num2 = 34;
							continue;
							IL_0734:
							obj13 = obj6;
							dungeonPrepData25 = dungeonPrepData10;
							num2 = 3;
							continue;
							IL_06b4:
							chessBag = obj12;
							dungeonPrepData24 = dungeonPrepData23;
							num2 = 25;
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
					<cultivation>5__2 = null;
					<board>5__3 = null;
					<context>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cultivation>5__2 = null;
				<board>5__3 = null;
				<context>5__4 = null;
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

		private const float TopOptionItemHeight = 120f;

		private const float TopOptionItemSpacing = 20f;

		private const float TopOptionSlotMinHeight = 120f;

		private const float TopOptionGroupTitleHeight = 30f;

		private const float TopOptionGroupInnerSpacing = 20f;

		private const float TopOptionGroupMinHeight = 170f;

		private const float TopOptionContentSpacing = 20f;

		private const float TopOptionContentPaddingVertical = 0f;

		private const int MatchRecordDurabilityNotEnoughTipsID = 300842;

		public static readonly cfg.Cultivation.ESpecialityType[] SpecialityOrder;

		public static readonly cfg.Cultivation.EAttributeType[] AttributeOrder;

		public static int GetConsumePerPlay(int gradeLevel)
		{
			int num = 3;
			cfg.MemoryCard.CMemoryCard cMemoryCard = default;
			int num2 = default;
			List<cfg.MemoryCard.CMemoryCard> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((cfg.MemoryCard.CMemoryCard)(cMemoryCard)).ConsumePerPlay;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006a;
				case 1:
					num = ((num2 < list.Count) ? 2 : 5);
					break;
				default:
					list = ((cfg.MemoryCard.TbMemoryCard)(((Tables)(CfgManager.tables)).TbMemoryCard)).DataList;
					num2 = 0;
					goto IL_006a;
				case 6:
					if (((cfg.MemoryCard.CMemoryCard)(cMemoryCard)).Evaluation == (cfg.Cultivation.EMemoryCardGradeType)gradeLevel)
					{
						num = 0;
						break;
					}
					goto IL_0072;
				case 2:
					cMemoryCard = list[num2];
					if (cMemoryCard != null)
					{
						num = 6;
						break;
					}
					goto IL_0072;
				case 5:
					{
						return 0;
					}
					IL_0072:
					num = 4;
					break;
					IL_006a:
					num = 1;
					break;
				}
			}
		}

		public static bool IsMatchRecordDurabilityEnough(MemoryCardBriefData card)
		{
			int num;
			if (card != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_005e;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 0:
					num = ((obj2 != null) ? 1 : 2);
					continue;
				case 1:
					return ((((MemoryCardBriefData)(card)).Durability < CultivationViewUtil.GetConsumePerPlay((((MemoryCardBriefData)(card)).Rating.Level))) ? 1 : 0) == 0;
				}
				break;
			}
			obj = ((MemoryCardBriefData)(card)).Rating;
			goto IL_005e;
			IL_005e:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static bool CheckMatchRecordDurability(List<MemoryCardBriefData> cards, out int requiredDurability)
		{
			int num = 7;
			int num2 = default;
			MemoryCardBriefData memoryCardBriefData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					num = ((num2 < cards.Count) ? 4 : 5);
					break;
				case 4:
					memoryCardBriefData = cards[num2];
					if (memoryCardBriefData != null)
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_0157;
				case 10:
					requiredDurability = CultivationViewUtil.GetConsumePerPlay((((MemoryCardBriefData)(memoryCardBriefData)).Rating.Level));
					return (byte)(0) != 0;
				case 1:
					obj = ((MemoryCardBriefData)(memoryCardBriefData)).Rating;
					goto IL_0157;
				case 9:
					if (obj2 != null)
					{
						num = 3;
						break;
					}
					goto IL_00a0;
				case 0:
					num2 = 0;
					goto IL_00cf;
				case 3:
					if (!CultivationViewUtil.IsMatchRecordDurabilityEnough((MemoryCardBriefData)(memoryCardBriefData)))
					{
						num = 10;
						break;
					}
					goto IL_00a0;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00cf;
				case 8:
					return (byte)(1) != 0;
				default:
					requiredDurability = 0;
					num = ((cards != null) ? 0 : 8);
					break;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00cf:
					num = 2;
					break;
					IL_0157:
					obj2 = obj;
					num = 9;
					break;
					IL_00a0:
					num = 6;
					break;
				}
			}
		}

		public static void ShowMatchRecordDurabilityNotEnoughTips(int requiredDurability)
		{
			string text = ((string)(YIUIL10N.GetText((300842), (requiredDurability)))).ToStyle((ETextStyle)(2), (((byte)(0))) != 0);
			int num = 0;
			int num2 = 0;
			TraceRt.ViewEnter((448083667));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		public static string GetCharacterMedalName(cfg.Cultivation.ESpecialityType type)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return Lang.GetText((value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				if (CultivationConstants.CharacterMedalName.TryGetValue((int)type, out value))
				{
					num = 0;
					continue;
				}
				return string.Empty;
			}
		}

		public static string GetCharacterMedalDesc(cfg.Cultivation.ESpecialityType type)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return Lang.GetText((value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				if (CultivationConstants.CharacterMedalDesc.TryGetValue((int)type, out value))
				{
					num = 0;
					continue;
				}
				return string.Empty;
			}
		}

		public static string GetCardRarityText(CardRarityEnum rarity)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return "SR";
				case 2:
					return "R";
				case 3:
					return "SSR";
				}
				switch (rarity - 2)
				{
				default:
					return "N";
				case CardRarityEnum.RARITYR:
					num = 3;
					break;
				case CardRarityEnum.RARITYN:
					num = 0;
					break;
				case CardRarityEnum.None:
					num = 2;
					break;
				}
			}
		}

		public static (string TeamName, string TeamIcon) GetTeamDisplayInfo(List<IPCharacterData> characters, string defaultName = "队伍", bool excludeNarrateOnly = false)
		{
			int num;
			if (characters != null)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00c9;
			IL_00c9:
			int num2 = -1;
			goto IL_00f2;
			IL_000b:
			object obj = default;
			int num3 = default;
			string item2 = default;
			object obj3 = default;
			object item = default;
			int num4 = default;
			while (true)
			{
				object obj2;
				string text;
				switch (num)
				{
				case 4:
					break;
				case 0:
					goto IL_005b;
				case 2:
					obj2 = obj;
					text = string.Empty;
					goto IL_011b;
				case 3:
				{
					(string, string) tuple = CultivationUtil.GetTeamNameConfig((num3));
					string item3 = tuple.Item1;
					item2 = tuple.Item2;
					obj3 = (string.IsNullOrEmpty(item3) ? defaultName : item3);
					num = 1;
					continue;
				}
				case 6:
					return (TeamName: defaultName, TeamIcon: string.Empty);
				default:
					goto IL_00d0;
				case 1:
					obj2 = obj3;
					text = item2;
					if (text == null)
					{
						item = text;
						obj = obj2;
						num = 2;
						continue;
					}
					goto IL_011b;
				case 5:
					{
						return (TeamName: (string)obj, TeamIcon: (string)item);
					}
					IL_011b:
					item = text;
					obj = obj2;
					num = 5;
					continue;
				}
				break;
				IL_00d0:
				if (characters.Count > 0)
				{
					num = 4;
					continue;
				}
				goto IL_00c9;
				IL_005b:
				num3 = num4;
				num = ((num3 > 0) ? 3 : 6);
			}
			num2 = CultivationUtil.GetTeamNameID((List<IPCharacterData>)(characters), ((excludeNarrateOnly ? ((byte)1) : ((byte)0))) != 0);
			goto IL_00f2;
			IL_00f2:
			num4 = num2;
			num = 0;
			goto IL_000b;
		}

		public static string GetCharAttributeName(cfg.Cultivation.EAttributeType type)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationConstants.AttributeNames.TryGetValue((int)type, out value))
					{
						break;
					}
					return string.Empty;
				case 0:
					return Lang.GetText((value), (((byte)(0))) != 0);
				}
				num = 0;
			}
		}

		public static string GetCharAttributeDesc(cfg.Cultivation.EAttributeType type)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationConstants.AttributeDescTextIds.TryGetValue((int)type, out value))
					{
						break;
					}
					return string.Empty;
				case 0:
					return Lang.GetText((value), (((byte)(0))) != 0);
				}
				num = 0;
			}
		}

		public static bool CheckCultivationScriptCostItem(int scriptID, bool showTips = true)
		{
			int num = 12;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			ScenarioComponent scenarioComponent = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			long num3 = default;
			BackpackComponent backpackComponent = default;
			long num4 = default;
			while (true)
			{
				long num2;
				switch (num)
				{
				case 7:
					cultivationScriptDetailData = ((ScenarioComponent)(scenarioComponent)).GetScriptDetail((scriptID));
					if (cultivationScriptDetailData != null)
					{
						num = 2;
						break;
					}
					goto IL_0097;
				case 3:
					CultivationViewUtil.ShowCultivationScriptCostNotEnoughTips((cfg.Cultivation.CCultivationScript)(cCultivationScript));
					goto IL_0174;
				case 4:
					return (byte)(1) != 0;
				case 9:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).CostItemID == 1002000001)
					{
						num = 8;
						break;
					}
					goto IL_0097;
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					if (cCultivationScript != null)
					{
						num = 11;
						break;
					}
					goto IL_0174;
				case 5:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).CostItemID != 1002000001)
					{
						num = 1;
						break;
					}
					num2 = EnergyRecoverTimeUtil.GetDisplayEnergy();
					goto IL_020a;
				case 10:
					if (num3 >= ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PowerCost)
					{
						goto IL_0180;
					}
					if (showTips)
					{
						num = 3;
						break;
					}
					goto IL_0174;
				case 11:
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent != null)
					{
						num = 7;
						break;
					}
					goto IL_0097;
				case 6:
					num3 = num4;
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PowerCost != 0)
					{
						num = 10;
						break;
					}
					goto IL_0180;
				case 1:
					num2 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).CostItemID));
					goto IL_020a;
				case 8:
					return (byte)(1) != 0;
				case 2:
					if (((ICultivationScriptDetailData)(cultivationScriptDetailData)).StartCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 9;
						break;
					}
					goto IL_0097;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0180:
					num = 4;
					break;
					IL_0097:
					num = 5;
					break;
					IL_0174:
					num = 0;
					break;
					IL_020a:
					num4 = num2;
					num = 6;
					break;
				}
			}
		}

		public static void HandleCultivationScriptCost(int scriptID, Action<bool> onContinue, string contentText, string cancelLabel = null, bool continueOnCancel = true)
		{
			int num = 3;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			Action<bool> action2 = default;
			<>c__DisplayClass22_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).CostItemID == 1002000001) ? 5 : 1);
					break;
				case 4:
					return;
				case 6:
					action2((byte)(0) != 0);
					return;
				default:
					obj = new <>c__DisplayClass22_0();
					obj.onContinue = onContinue;
					num = ((!CultivationViewUtil.CheckCultivationScriptCostItem((scriptID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)) ? 2 : 7);
					break;
				case 2:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					if (cCultivationScript == null)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					CultivationViewUtil.ShowEnergyNotEnoughConfirmPopup((System.Action)(new System.Action(obj.<HandleCultivationScriptCost>b__0)), (string)(contentText), (string)(cancelLabel), ((continueOnCancel ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 7:
				{
					Action<bool> action = obj.onContinue;
					if (action == null)
					{
						action2 = action;
						num = 4;
					}
					else
					{
						action2 = action;
						num = 6;
					}
					break;
				}
				case 1:
					CultivationViewUtil.ShowCultivationScriptCostNotEnoughTips((cfg.Cultivation.CCultivationScript)(cCultivationScript));
					return;
				}
			}
		}

		public static void ShowEnergyNotEnoughConfirmPopup(System.Action onConfirm, string contentText, string cancelLabel = null, bool continueOnCancel = true)
		{
			int num = 0;
			<>c__DisplayClass23_0 obj2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass23_0();
					obj2.continueOnCancel = continueOnCancel;
					obj2.onConfirm = onConfirm;
					text = (string.IsNullOrEmpty(cancelLabel) ? "仍要继续" : cancelLabel);
					break;
				case 1:
				{
					string cancelLabel2 = (string)obj;
					PopupData popupData = new PopupData
					{
						Title = "提示",
						ContentText = contentText,
						Style = (MessageBoxStyle)7,
						OkLabel = "前往补充电量",
						CancelLabel = cancelLabel2,
						PopupState = (CommonPopupState)(1),
						Callback = obj2.<ShowEnergyNotEnoughConfirmPopup>b__0
					};
					TraceRt.ViewEnter((92823903));
					UIHelper.ShowPopup((PopupData)(popupData));
					TraceRt.ViewExit();
					return;
				}
				}
				obj = text;
				num = 1;
			}
		}

		private static void ShowCultivationScriptCostNotEnoughTips(cfg.Cultivation.CCultivationScript script)
		{
			int num = 2;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string text3 = ZString.Format((string)("{0}不足{1}\n请等待恢复或使用充电胶囊"), (string)(((CItemConf)(cItemConf)).Name), (((cfg.Cultivation.CCultivationScript)(script)).PowerCost));
					int num6 = 2000;
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((1009819087), (-830954741))));
					UIHelper.ShowCommonTips((string)(text3), (num6), (string)(""), (CommonTipsPanelType)(num7));
					TraceRt.ViewExit();
					return;
				}
				case 5:
				{
					string text2 = ZString.Format((string)("{0}不足\n「初见回」测试中可通过成就/邮件获得"), (string)(((CItemConf)(cItemConf)).Name), (((cfg.Cultivation.CCultivationScript)(script)).PowerCost));
					int num4 = ExprUtility.Add((1943620627), (-1943618627));
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((8044364));
					UIHelper.ShowCommonTips((string)(text2), (num4), (string)(""), (CommonTipsPanelType)(num5));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					num = ((((cfg.Cultivation.CCultivationScript)(script)).CostItemID != 1002000001) ? 3 : 0);
					break;
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((cfg.Cultivation.CCultivationScript)(script)).CostItemID));
					if (cItemConf != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					num = ((((cfg.Cultivation.CCultivationScript)(script)).CostItemID != ExprUtility.Xor((2099722909), (1018746839))) ? 1 : 5);
					break;
				case 1:
				{
					string text = ZString.Format((string)("{0}数量不足{1}"), (string)(((CItemConf)(cItemConf)).Name), (((cfg.Cultivation.CCultivationScript)(script)).PowerCost));
					int num2 = ExprUtility.Add((1943620627), (-1943618627));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((191803620));
					UIHelper.ShowCommonTips((string)(text), (num2), (string)(""), (CommonTipsPanelType)(num3));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		public static string GetScheduleLockHint(CultivationCharacterScheduleLockData data, CultivationCharacterData characterData, int scheduleID = 0)
		{
			int num = 1;
			string text3 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					text3 = CultivationViewUtil.GetScheduleLockReason((cfg.Cultivation.ECharacterScheduleLockReason)((int)data.LockReason), (CultivationCharacterData)(characterData), (data.LockReasonID));
					obj = ((data.LockType != (cfg.Cultivation.ECharacterScheduleLockType)ExprUtility.Xor((-2097817526), (-2097817525))) ? "必定参与" : "无法安排");
					num = 2;
					continue;
				case 2:
				{
					string text = (string)obj;
					string text2 = CultivationViewUtil.GetScheduleLockResult((cfg.Cultivation.ECharacterScheduleType)((int)data.ScheduleType), (data.SubScheduleType), (scheduleID));
					return ZString.Format((string)("{0}，{1}{2}"), (string)(text3), (string)(text), (string)(text2));
				}
				}
				if (data.LockType == cfg.Cultivation.ECharacterScheduleLockType.None)
				{
					return string.Empty;
				}
				num = 0;
			}
		}

		private static string GetScheduleLockReason(cfg.Cultivation.ECharacterScheduleLockReason lockReason, CultivationCharacterData characterData, int reasonID)
		{
			int num;
			string text2 = default;
			object obj2 = default;
			object obj6 = default;
			object obj5 = default;
			object obj4 = default;
			object obj7 = default;
			switch (lockReason)
			{
			case cfg.Cultivation.ECharacterScheduleLockReason.AssistCard:
				num = 3;
				goto IL_0008;
			case cfg.Cultivation.ECharacterScheduleLockReason.Form:
				num = 4;
				goto IL_0008;
			case cfg.Cultivation.ECharacterScheduleLockReason.Status:
				num = 6;
				goto IL_0008;
			default:
				{
					return string.Empty;
				}
				IL_0008:
				while (true)
				{
					object obj8;
					object obj9;
					object obj;
					object obj3;
					switch (num)
					{
					case 6:
						text2 = CultivationViewUtil.GetStatusName((reasonID));
						if (characterData == null)
						{
							obj2 = "{0}状态{1}激活时";
							num = 0;
						}
						else
						{
							obj2 = "{0}状态{1}激活时";
							num = 2;
						}
						continue;
					case 7:
						obj8 = obj6;
						obj9 = string.Empty;
						break;
					case 1:
						obj8 = obj5;
						obj9 = obj4;
						if (obj9 == null)
						{
							obj7 = obj9;
							obj6 = obj8;
							num = 7;
							continue;
						}
						break;
					case 3:
					{
						string text3 = CultivationViewUtil.GetAssistCardName((reasonID));
						return ZString.Format((string)("协议{0}激活时"), (string)(text3));
					}
					case 5:
						return ZString.Format((string)(obj6), (string)(obj7), (string)(text2));
					default:
					{
						string text = CultivationViewUtil.GetFormName((cfg.Cultivation.EFormInTeam)(reasonID));
						return ZString.Format((string)("角色{0}时"), (string)(text));
					}
					case 2:
						obj = obj2;
						obj3 = characterData.Name;
						goto IL_0117;
					case 0:
						{
							obj = obj2;
							obj3 = null;
							goto IL_0117;
						}
						IL_0117:
						obj4 = obj3;
						obj5 = obj;
						num = 1;
						continue;
					}
					obj7 = obj9;
					obj6 = obj8;
					num = 5;
				}
			}
		}

		private static string GetScheduleLockResult(cfg.Cultivation.ECharacterScheduleType scheduleType, int subScheduleType, int scheduleID = 0)
		{
			int num = 1;
			CultivationLiveData cultivationLiveData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return CultivationViewUtil.GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType));
				case 12:
					num = ((scheduleType == (cfg.Cultivation.ECharacterScheduleType)8) ? 4 : 10);
					break;
				case 11:
					num = (((int)scheduleType <= 4) ? 3 : 12);
					break;
				case 8:
					if (scheduleType == (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						num = 13;
						break;
					}
					goto IL_0106;
				case 5:
					return CultivationViewUtil.GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)(2));
				case 2:
					return cultivationLiveData.Name;
				case 4:
					return CultivationViewUtil.GetRestName((cfg.Cultivation.ERestType)(subScheduleType));
				case 13:
					return CultivationViewUtil.GetTrainingName((cfg.Cultivation.ETrainingType)(subScheduleType));
				default:
					num = ((subScheduleType != -1) ? 11 : 0);
					break;
				case 7:
					return CultivationViewUtil.GetDateName((cfg.Cultivation.EDateType)(subScheduleType));
				case 3:
					num = ((scheduleType == (cfg.Cultivation.ECharacterScheduleType)2) ? 9 : 8);
					break;
				case 10:
					if (scheduleType != (cfg.Cultivation.ECharacterScheduleType)16)
					{
						goto IL_0106;
					}
					num = 7;
					break;
				case 9:
					cultivationLiveData = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetSchedule<CultivationLiveData>((scheduleID));
					num = ((cultivationLiveData == null) ? 5 : 2);
					break;
				case 6:
					{
						return CultivationViewUtil.GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType));
					}
					IL_0106:
					num = 6;
					break;
				}
			}
		}

		public static string GetScriptUnlockConditionText(int scriptID, int taskID)
		{
			int num = 0;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			cfg.Cultivation.ScriptUnlockTask current = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					if (cCultivationScript == null)
					{
						return string.Empty;
					}
					break;
				case 1:
				{
					List<cfg.Cultivation.ScriptUnlockTask>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptUnlockTaskList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009a:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_006f;
									}
									num = 0;
									continue;
								case 2:
									return YIUIL10N.GetText((((cfg.Cultivation.ScriptUnlockTask)(current)).TextID));
								}
								current = enumerator.Current;
								if (((cfg.Cultivation.ScriptUnlockTask)(current)).TaskID == taskID)
								{
									num = 2;
									continue;
								}
								goto IL_009a;
								continue;
								end_IL_006f:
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
					return string.Empty;
				}
				}
				num = 1;
			}
		}

		public unsafe static string GetMemoryCardStatusDescription(CultivationCharacterStatusData data)
		{
			object obj = data?.EffectList;
			int num = 0;
			List<CultivationEffectData> list2 = default;
			List<int> list = default;
			CultivationEffectData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					list2 = (List<CultivationEffectData>)obj;
					if (list2 == null)
					{
						return string.Empty;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							IEnumerator enumerator = Enum.GetValues(typeof(Cfg.Memorycard.StateEffectType)).GetEnumerator();
							try
							{
								while (true)
								{
									IL_00a7:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0094;
											}
											num = 0;
											continue;
										}
										_ = enumerator.Current;
										list.Add(ExprUtility.Multiply((-1691519837), (0)));
										goto IL_00a7;
										continue;
										end_IL_0094:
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
									if (enumerator is IDisposable disposable)
									{
										disposable.Dispose();
									}
									break;
								}
							}
							switch (0)
							{
							default:
							{
								List<CultivationEffectData>.Enumerator enumerator2 = list2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01be:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 0:
												list[(int)((Cfg.Commoneffect.MemoryCardAura)(((Cfg.Commoneffect.CultivationEffectBase)(current.Effect)).MemoryCardAura)).AttrType] += ((Cfg.Commoneffect.MemoryCardAura)(((Cfg.Commoneffect.CultivationEffectBase)(current.Effect)).MemoryCardAura)).Value;
												break;
											case 2:
												list[(int)((Cfg.Commoneffect.MemoryCardInit)(((Cfg.Commoneffect.CultivationEffectBase)(current.Effect)).MemoryCardInit)).AttrType] += ((Cfg.Commoneffect.MemoryCardInit)(((Cfg.Commoneffect.CultivationEffectBase)(current.Effect)).MemoryCardInit)).Value;
												goto IL_0272;
											default:
												current = enumerator2.Current;
												if (((Cfg.Commoneffect.CultivationEffectBase)(current.Effect)).MemoryCardInit != null)
												{
													num = 2;
													continue;
												}
												goto IL_0272;
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 4;
													continue;
												}
												goto end_IL_014e;
											case 3:
												{
													if (((Cfg.Commoneffect.CultivationEffectBase)(current.Effect)).MemoryCardAura != null)
													{
														num = 0;
														continue;
													}
													break;
												}
												IL_0272:
												num = 3;
												continue;
											}
											goto IL_01be;
											continue;
											end_IL_014e:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								return 0 switch
								{
									_ => CultivationViewUtil.GetMemoryCardEffectDescription((List<int>)(list), (string)("\n"), (((byte)(1))) != 0, (string)("- ")), 
								};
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
				num = 1;
			}
		}

		public static int ToCultivationScriptID(int scriptID)
		{
			int num = 1;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			cfg.Cultivation.CCultivationChapter current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (scriptID <= 0)
					{
						return scriptID;
					}
					num = 2;
					break;
				case 2:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					if (cCultivationScript != null)
					{
						num = 0;
						break;
					}
					goto IL_008d;
				case 0:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == cfg.Cultivation.EScriptType.Cultivation)
					{
						goto IL_008d;
					}
					num = 3;
					break;
				case 3:
					{
						List<cfg.Cultivation.CCultivationChapter>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0139:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00bf;
										}
										num = 3;
										continue;
									case 1:
										Log.Info((string)(ZString.Concat((string)("【回忆卡】剧本ID归一化："), (scriptID), (string)(" -> "), (((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID))));
										return ((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID;
									case 0:
										if (((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (((cfg.Cultivation.CCultivationChapter)(current)).StoryScriptID == scriptID)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_0139;
									continue;
									end_IL_00bf:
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
						switch (0)
						{
						default:
							Log.LogWarning((string)("[Cultivation] 剧本 {0}(Type={1}) 在 TbCultivationChapter 中找不到对应养成本，保持原值"), (scriptID), (cfg.Cultivation.EScriptType)((int)((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type));
							return scriptID;
						}
					}
					IL_008d:
					return scriptID;
				}
			}
		}

		public unsafe static List<(int type, int value)> GetMemoryCardSumValues(IEnumerable<MemoryCardBriefData> memoryCards)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, int> dictionary = default;
				VGame.Core.Pool.PooledObject<Dictionary<int, int>> pooledObject = VGame.Core.Pool.DictionaryPool<int, int>.Get(out dictionary);
				try
				{
					switch (0)
					{
					default:
					{
						IEnumerator enumerator = Enum.GetValues(typeof(Cfg.Memorycard.StateEffectType)).GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ad:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0065;
									}
									object current = enumerator.Current;
									dictionary[(int)current] = 0;
									goto IL_00ad;
									continue;
									end_IL_0065:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						switch (0)
						{
						default:
						{
							int key;
							using (IEnumerator<MemoryCardBriefData> enumerator2 = memoryCards.GetEnumerator())
							{
								MemoryCardBriefData current2 = default;
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator2.MoveNext())
										{
											break;
										}
										int num = 2;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (((MemoryCardBriefData)(current2)).Statuses != null)
												{
													num = 1;
													continue;
												}
												break;
											default:
												current2 = enumerator2.Current;
												if (current2 != null)
												{
													num = 0;
													continue;
												}
												break;
											case 1:
											{
												List<MemoryCardStatusData>.Enumerator enumerator3 = ((MemoryCardBriefData)(current2)).Statuses.GetEnumerator();
												try
												{
													while (true)
													{
														switch (0)
														{
														default:
														{
															if (!enumerator3.MoveNext())
															{
																break;
															}
															switch (0)
															{
															}
															List<MemoryCardStatusEffectData>.Enumerator enumerator4 = ((MemoryCardStatusData)(enumerator3.Current)).EffectList.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_01e0:
																	num = 0;
																	while (true)
																	{
																		switch (num)
																		{
																		case 0:
																			if (enumerator4.MoveNext())
																			{
																				num = 1;
																				continue;
																			}
																			goto end_IL_01cd;
																		}
																		MemoryCardStatusEffectData current3 = enumerator4.Current;
																		Dictionary<int, int> dictionary2 = dictionary;
																		key = (int)((MemoryCardStatusEffectData)(current3)).Type;
																		dictionary2[key] += ((MemoryCardStatusEffectData)(current3)).Value;
																		goto IL_01e0;
																		continue;
																		end_IL_01cd:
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
																	((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															continue;
														}
														}
														break;
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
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
									}
									break;
								}
							}
							switch (0)
							{
							default:
							{
								List<(int, int)> list = new List<(int, int)>();
								Dictionary<int, int>.Enumerator enumerator5 = dictionary.GetEnumerator();
								int num;
								try
								{
									int num2 = default;
									int item = default;
									while (true)
									{
										IL_0376:
										num = 1;
										while (true)
										{
											switch (num)
											{
											default:
											{
												enumerator5.Current.Deconstruct(out key, out var value);
												num2 = key;
												item = value;
												if (num2 != 0)
												{
													num = 0;
													continue;
												}
												break;
											}
											case 0:
												list.Add((num2, item));
												break;
											case 1:
												if (!enumerator5.MoveNext())
												{
													goto end_IL_032e;
												}
												num = 2;
												continue;
											}
											goto IL_0376;
											continue;
											end_IL_032e:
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
										((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								num = 1;
								List<(int, int)> list2 = default;
								Comparison<(int, int)> comparison = default;
								while (true)
								{
									List<(int, int)> list3;
									Comparison<(int type, int value)> comparison2;
									switch (num)
									{
									case 2:
										list3 = list2;
										comparison2 = (<>c.<>9__31_0 = ((int type, int value) lhs, (int type, int value) rhs) => lhs.type.CompareTo(rhs.type));
										goto IL_0425;
									default:
										list3 = list;
										comparison2 = <>c.<>9__31_0;
										if (comparison2 == null)
										{
											comparison = comparison2;
											list2 = list3;
											num = 2;
											break;
										}
										goto IL_0425;
									case 0:
										{
											list2.Sort(comparison);
											return list;
										}
										IL_0425:
										comparison = comparison2;
										list2 = list3;
										num = 0;
										break;
									}
								}
							}
							}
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

		public unsafe static string GetMemoryCardStatusDescription(IEnumerable<MemoryCardBriefData> memoryCards)
		{
			switch (0)
			{
			default:
			{
				List<int> list = default;
				VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
				try
				{
					switch (0)
					{
					default:
					{
						IEnumerator enumerator = Enum.GetValues(typeof(Cfg.Memorycard.StateEffectType)).GetEnumerator();
						try
						{
							while (true)
							{
								IL_0090:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0065;
										}
										num = 1;
										continue;
									}
									_ = enumerator.Current;
									list.Add(0);
									goto IL_0090;
									continue;
									end_IL_0065:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						switch (0)
						{
						default:
						{
							using (IEnumerator<MemoryCardBriefData> enumerator2 = memoryCards.GetEnumerator())
							{
								MemoryCardBriefData current = default;
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator2.MoveNext())
										{
											break;
										}
										int num = 1;
										while (true)
										{
											switch (num)
											{
											default:
												current = enumerator2.Current;
												if (current != null)
												{
													goto IL_0133;
												}
												break;
											case 0:
											{
												List<MemoryCardStatusData>.Enumerator enumerator3 = ((MemoryCardBriefData)(current)).Statuses.GetEnumerator();
												try
												{
													while (true)
													{
														switch (0)
														{
														default:
														{
															if (!enumerator3.MoveNext())
															{
																break;
															}
															switch (0)
															{
															}
															List<MemoryCardStatusEffectData>.Enumerator enumerator4 = ((MemoryCardStatusData)(enumerator3.Current)).EffectList.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_01bc:
																	num = 0;
																	while (true)
																	{
																		switch (num)
																		{
																		case 0:
																			if (enumerator4.MoveNext())
																			{
																				num = 1;
																				continue;
																			}
																			goto end_IL_01a2;
																		}
																		MemoryCardStatusEffectData current2 = enumerator4.Current;
																		list[(int)((MemoryCardStatusEffectData)(current2)).Type] += ((MemoryCardStatusEffectData)(current2)).Value;
																		goto IL_01bc;
																		continue;
																		end_IL_01a2:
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
																	((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															continue;
														}
														}
														break;
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												break;
											}
											}
											break;
											IL_0133:
											num = 0;
										}
										continue;
									}
									}
									break;
								}
							}
							return 0 switch
							{
								_ => CultivationViewUtil.GetMemoryCardEffectDescription((List<int>)(list), (string)("，"), (((byte)(0))) != 0, (string)("")), 
							};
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

		private unsafe static string GetMemoryCardEffectDescription(List<int> effectSumValues, string separator = "，", bool useGrowthText = true, string prefix = "")
		{
			switch (0)
			{
			default:
			{
				Utf8ValueStringBuilder utf8ValueStringBuilder = ZString.CreateUtf8StringBuilder();
				try
				{
					switch (0)
					{
					default:
					{
						List<string> list = default;
						VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out list);
						try
						{
							int num = 1;
							Cfg.Memorycard.StateEffectType stateEffectType = default;
							int num5 = default;
							int num4 = default;
							string text = default;
							int num3 = default;
							int num2 = default;
							bool flag = default;
							while (true)
							{
								switch (num)
								{
								case 15:
									stateEffectType = (Cfg.Memorycard.StateEffectType)num5;
									if (stateEffectType != Cfg.Memorycard.StateEffectType.None)
									{
										num = 3;
										break;
									}
									goto IL_0285;
								case 0:
									num4 = 0;
									goto IL_0164;
								case 7:
									list.Add(text);
									goto IL_0285;
								case 3:
									num3 = effectSumValues[num5];
									if (num3 != 0)
									{
										num = 13;
										break;
									}
									goto IL_0285;
								case 5:
									num = ((num4 < list.Count) ? 2 : 12);
									break;
								case 6:
									text = CultivationViewUtil.GetMemoryCardEffectDescription((Cfg.Memorycard.StateEffectType)((int)stateEffectType), (num3), ((useGrowthText ? ((byte)1) : ((byte)0))) != 0);
									if (!string.IsNullOrEmpty(text))
									{
										num = 7;
										break;
									}
									goto IL_0285;
								case 8:
									((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->Append((string)(separator));
									goto IL_00a9;
								case 16:
									num = ((num5 < effectSumValues.Count) ? 15 : 11);
									break;
								case 10:
									((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->Append((string)(prefix));
									((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->Append((string)(list[num4]));
									num4 += 1;
									goto IL_0164;
								case 9:
									num = ((num2 >= 2) ? 0 : 14);
									break;
								case 14:
									flag = num2 == 0;
									num5 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_01df;
								case 4:
									num5 += 1;
									goto IL_01df;
								case 2:
									if (num4 > 0)
									{
										num = 8;
										break;
									}
									goto IL_00a9;
								case 13:
									if (num3 > ExprUtility.Multiply((-1691519837), (0)) == flag)
									{
										num = 6;
										break;
									}
									goto IL_0285;
								default:
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_011e;
								case 11:
									num2 = ExprUtility.Add((num2), (1));
									goto IL_011e;
								case 12:
									{
										return utf8ValueStringBuilder.ToString();
									}
									IL_011e:
									num = 9;
									break;
									IL_0164:
									num = 5;
									break;
									IL_01df:
									num = 16;
									break;
									IL_0285:
									num = 4;
									break;
									IL_00a9:
									num = 10;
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
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf8ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static string GetMemoryCardEffectDescription(Cfg.Memorycard.StateEffectType effectType, int effectValue, bool useGrowthText = true)
		{
			if (effectValue != 0)
			{
				int num = 1;
				string text2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						text2 = CultivationViewUtil.GetMemoryCardEffectName((Cfg.Memorycard.StateEffectType)((int)effectType));
						if (string.IsNullOrEmpty(text2))
						{
							return string.Empty;
						}
						break;
					case 0:
					{
						string text = CultivationViewUtil.GetMemoryCardEffectSignedValue((Cfg.Memorycard.StateEffectType)((int)effectType), (effectValue), ((useGrowthText ? ((byte)1) : ((byte)0))) != 0);
						return ZString.Format((string)("{0}{1}"), (string)(text2), (string)(text));
					}
					}
					num = 0;
				}
			}
			return string.Empty;
		}

		public static string GetMemoryCardEffectName(Cfg.Memorycard.StateEffectType effectType)
		{
			switch (0)
			{
			default:
			{
				if (CultivationConstants.MemoryCardEffectNames.TryGetValue((int)effectType, out var value))
				{
					return value;
				}
				return string.Empty;
			}
			}
		}

		public static string GetMemoryCardEffectSignedValue(Cfg.Memorycard.StateEffectType effectType, int effectValue, bool useGrowthText = true)
		{
			int num = ((effectValue == 0) ? 5 : 2);
			object obj13 = default;
			object obj7 = default;
			object obj8 = default;
			object obj10 = default;
			object obj9 = default;
			object obj4 = default;
			object obj5 = default;
			object obj2 = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj11;
				string text5;
				object obj6;
				string text4;
				object obj12;
				string text6;
				string text3;
				switch (num)
				{
				case 10:
					obj11 = obj13;
					text5 = "提高";
					goto IL_0152;
				case 2:
					num = ((effectValue < ExprUtility.Multiply((-1691519837), (0))) ? 4 : 1);
					break;
				case 8:
					obj6 = obj7;
					text4 = "-";
					goto IL_017b;
				default:
					if (!useGrowthText)
					{
						obj13 = "{0}0";
						num = 9;
					}
					else
					{
						obj13 = "{0}0";
						num = 10;
					}
					break;
				case 9:
					obj11 = obj13;
					text5 = "+";
					goto IL_0152;
				case 6:
					obj12 = obj8;
					text6 = "提高";
					goto IL_01a4;
				case 0:
					obj12 = obj8;
					text6 = "+";
					goto IL_01a4;
				case 12:
					return ZString.Format((string)(obj10), (string)(obj9));
				case 4:
					if (!useGrowthText)
					{
						obj7 = "<重点色4>{0}";
						num = 8;
					}
					else
					{
						obj7 = "<重点色4>{0}";
						num = 3;
					}
					break;
				case 1:
					if (!useGrowthText)
					{
						obj8 = "<重点色2>{0}";
						num = 0;
					}
					else
					{
						obj8 = "<重点色2>{0}";
						num = 6;
					}
					break;
				case 3:
					obj6 = obj7;
					text4 = "降低";
					goto IL_017b;
				case 11:
					text3 = ZString.Format((string)(obj4), (string)(obj5));
					goto IL_01b3;
				case 13:
					text3 = ZString.Format((string)(obj2), (string)(obj3));
					goto IL_01b3;
				case 7:
					{
						string text = (string)obj;
						string text2 = CultivationViewUtil.GetMemoryCardEffectValue((Cfg.Memorycard.StateEffectType)((int)effectType), (effectValue));
						return ZString.Format((string)("{0}{1}<End>"), (string)(text), (string)(text2));
					}
					IL_01b3:
					obj = text3;
					num = 7;
					break;
					IL_0152:
					obj9 = text5;
					obj10 = obj11;
					num = 12;
					break;
					IL_017b:
					obj3 = text4;
					obj2 = obj6;
					num = 13;
					break;
					IL_01a4:
					obj5 = text6;
					obj4 = obj12;
					num = 11;
					break;
				}
			}
		}

		private static string GetMemoryCardEffectValue(Cfg.Memorycard.StateEffectType effectType, int effectValue)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return effectValue.ToString();
				default:
					if (effectValue < 0)
					{
						num = 2;
						break;
					}
					goto IL_006f;
				case 2:
					effectValue = -effectValue;
					goto IL_006f;
				case 3:
					num = (CultivationUtil.IsMemoryCardInitEffect((Cfg.Memorycard.StateEffectType)((int)effectType)) ? 1 : 0);
					break;
				case 0:
					{
						return ZString.Concat((string)(((float)effectValue / -1148162845).ToString("0.#")), (string)("%"));
					}
					IL_006f:
					num = 3;
					break;
				}
			}
		}

		private static HeaderCultivationViewData ConstructBasicHeaderView()
		{
			int num = 0;
			HeaderCultivationViewData headerCultivationViewData8 = default;
			HeaderCultivationViewData headerCultivationViewData7 = default;
			HeaderCultivationViewData headerCultivationViewData12 = default;
			HeaderCultivationViewData headerCultivationViewData14 = default;
			CultivationCalendarDateData item2 = default;
			HeaderCultivationViewData headerCultivationViewData17 = default;
			HeaderCultivationViewData headerCultivationViewData18 = default;
			object obj3 = default;
			object conditions = default;
			HeaderCultivationViewData headerCultivationViewData3 = default;
			HeaderCultivationViewData headerCultivationViewData2 = default;
			HeaderCultivationViewData headerCultivationViewData5 = default;
			HeaderCultivationViewData headerCultivationViewData6 = default;
			int matchScheduleID = default;
			int item = default;
			while (true)
			{
				HeaderCultivationViewData headerCultivationViewData15;
				HeaderCultivationViewData headerCultivationViewData16;
				object obj2;
				HeaderCultivationViewData headerCultivationViewData11;
				HeaderCultivationViewData headerCultivationViewData13;
				int num2;
				HeaderCultivationViewData headerCultivationViewData10;
				HeaderCultivationViewData headerCultivationViewData9;
				object obj;
				switch (num)
				{
				case 6:
					headerCultivationViewData15 = headerCultivationViewData8;
					headerCultivationViewData16 = headerCultivationViewData7;
					obj2 = null;
					goto IL_018c;
				case 5:
					headerCultivationViewData11 = headerCultivationViewData12;
					headerCultivationViewData13 = headerCultivationViewData14;
					num2 = item2.ScheduleID;
					goto IL_015a;
				case 2:
					headerCultivationViewData10 = headerCultivationViewData17;
					headerCultivationViewData9 = headerCultivationViewData18;
					obj = obj3;
					if (obj == null)
					{
						conditions = obj;
						headerCultivationViewData3 = headerCultivationViewData9;
						headerCultivationViewData2 = headerCultivationViewData10;
						num = 3;
						continue;
					}
					goto IL_01b0;
				case 4:
					headerCultivationViewData11 = headerCultivationViewData12;
					headerCultivationViewData13 = headerCultivationViewData14;
					num2 = 0;
					goto IL_015a;
				case 1:
					headerCultivationViewData15 = headerCultivationViewData8;
					headerCultivationViewData16 = headerCultivationViewData7;
					obj2 = item2.MatchConditions;
					goto IL_018c;
				case 3:
					headerCultivationViewData10 = headerCultivationViewData2;
					headerCultivationViewData9 = headerCultivationViewData3;
					obj = new List<CultivationMatchConditionData>();
					goto IL_01b0;
				case 8:
				{
					HeaderCultivationViewData headerCultivationViewData4 = headerCultivationViewData5;
					headerCultivationViewData6.MatchScheduleID = matchScheduleID;
					headerCultivationViewData4.MatchLeftDay = item;
					if (item2 == null)
					{
						headerCultivationViewData7 = headerCultivationViewData4;
						headerCultivationViewData8 = headerCultivationViewData4;
						num = 6;
					}
					else
					{
						headerCultivationViewData7 = headerCultivationViewData4;
						headerCultivationViewData8 = headerCultivationViewData4;
						num = 1;
					}
					continue;
				}
				case 7:
					{
						HeaderCultivationViewData headerCultivationViewData = headerCultivationViewData2;
						headerCultivationViewData3.Conditions = (List<CultivationMatchConditionData>)conditions;
						headerCultivationViewData.ShowCoreBoxStars = (byte)(1) != 0;
						return headerCultivationViewData;
					}
					IL_01b0:
					conditions = obj;
					headerCultivationViewData3 = headerCultivationViewData9;
					headerCultivationViewData2 = headerCultivationViewData10;
					num = 7;
					continue;
					IL_015a:
					matchScheduleID = num2;
					headerCultivationViewData6 = headerCultivationViewData13;
					headerCultivationViewData5 = headerCultivationViewData11;
					num = 8;
					continue;
					IL_018c:
					obj3 = obj2;
					headerCultivationViewData18 = headerCultivationViewData16;
					headerCultivationViewData17 = headerCultivationViewData15;
					num = 2;
					continue;
				}
				CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
				cfg.Cultivation.EScheduleType eScheduleType = ((CultivationComponent)(cultivationComponent)).GetScheduleType();
				(CultivationCalendarDateData, int) tuple = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetNextMatchCalendarDate();
				item2 = tuple.Item1;
				item = tuple.Item2;
				HeaderCultivationViewData headerCultivationViewData19 = new HeaderCultivationViewData
				{
					Fans = ((CultivationComponent)(cultivationComponent)).GetFans(),
					Points = ((CultivationComponent)(cultivationComponent)).GetPoints(),
					IsMatchDay = CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)eScheduleType)),
					ScheduleID = ((CultivationComponent)(cultivationComponent)).GetScheduleID()
				};
				if (item2 == null)
				{
					headerCultivationViewData14 = headerCultivationViewData19;
					headerCultivationViewData12 = headerCultivationViewData19;
					num = 4;
				}
				else
				{
					headerCultivationViewData14 = headerCultivationViewData19;
					headerCultivationViewData12 = headerCultivationViewData19;
					num = 5;
				}
			}
		}

		public static HeaderCultivationViewData ConstructHeaderViewDataForMainPanel()
		{
			HeaderCultivationViewData headerCultivationViewData = CultivationViewUtil.ConstructBasicHeaderView();
			CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			(int, int) tuple = ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetScheduledTeamRewards();
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			headerCultivationViewData.AddedFans = item;
			headerCultivationViewData.AddedPoints = item2;
			headerCultivationViewData.ShowCoreBoxStars = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
			headerCultivationViewData.MomentType = CultivationUtil.GetScheduleMoment((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
			return headerCultivationViewData;
		}

		public static HeaderCultivationViewData ConstructHeaderViewDataForNightPanel()
		{
			HeaderCultivationViewData headerCultivationViewData = CultivationViewUtil.ConstructBasicHeaderView();
			cfg.Cultivation.EScheduleStageType eScheduleStageType = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScheduleStage();
			headerCultivationViewData.MomentType = CultivationUtil.GetScheduleMoment((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
			return headerCultivationViewData;
		}

		public static string GetScheduleCategoryName(cfg.Cultivation.ECharacterScheduleType type)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationConstants.ScheduleCategoryNames.TryGetValue((int)type, out value))
					{
						break;
					}
					return string.Empty;
				case 0:
					return YIUIL10N.GetText((value));
				}
				num = 0;
			}
		}

		public static string GetTrainingName(cfg.Cultivation.ETrainingType type)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return YIUIL10N.GetText((value));
				}
				if (CultivationConstants.TrainingNames.TryGetValue((int)type, out value))
				{
					num = 0;
					continue;
				}
				return string.Empty;
			}
		}

		public static string GetRestName(cfg.Cultivation.ERestType type)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationConstants.RestNames.TryGetValue((int)type, out value))
					{
						break;
					}
					return string.Empty;
				case 0:
					return YIUIL10N.GetText((value));
				}
				num = 0;
			}
		}

		public static string GetDateName(cfg.Cultivation.EDateType type)
		{
			int num = 0;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationConstants.DateNames.TryGetValue((int)type, out value))
					{
						break;
					}
					return string.Empty;
				case 1:
					return YIUIL10N.GetText((value));
				}
				num = 1;
			}
		}

		public static string GetAttributeName(cfg.Cultivation.EAttributeType type)
		{
			cfg.Cultivation.CCultivationAttributeGrade cCultivationAttributeGrade = default;
			int value = default;
						goto __obf_state_130_default;
			__obf_state_130_2:
				cCultivationAttributeGrade = ((cfg.Cultivation.TbCultivationAttributeGrade)(((Tables)(CfgManager.tables)).TbCultivationAttributeGrade)).GetOrDefault((cfg.Cultivation.EAttributeType)((int)type));
				if (cCultivationAttributeGrade != null)
				{
					goto __obf_state_130_0;
				}
				return string.Empty;
			__obf_state_130_1:
				{
					string text = YIUIL10N.GetText((value));
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
					goto IL_004b;
				}
			__obf_state_130_default:
				if (CultivationConstants.AttributeNames.TryGetValue((int)type, out value))
				{
					goto __obf_state_130_1;
				}
				goto IL_004b;
			__obf_state_130_0:
				{
					return ((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)).Name;
				}
			IL_004b:
				goto __obf_state_130_2;


		}

		public static string GetFormName(cfg.Cultivation.EFormInTeam form)
		{
			switch (0)
			{
			default:
			{
				if (CultivationConstants.FormInTeamNames.TryGetValue((int)form, out var value))
				{
					return value;
				}
				return string.Empty;
			}
			}
		}

		public static string GetStatusName(int statusID)
		{
			int num = 1;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((statusID));
					if (cCultivationStatus == null)
					{
						return string.Empty;
					}
					break;
				case 0:
					return YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID));
				}
				num = 0;
			}
		}

		public static string GetAssistCardName(int cardID)
		{
			int num = 0;
			CAssistConf cAssistConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((cardID));
					if (cAssistConf == null)
					{
						return string.Empty;
					}
					break;
				case 1:
					return ((CAssistConf)(cAssistConf)).Name;
				}
				num = 1;
			}
		}

		public static string GetRelationGradeText(cfg.Cultivation.ERelationGradeType gradeType)
		{
			int num = 0;
			cfg.Cultivation.CCultivationRelationGrade cCultivationRelationGrade = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationRelationGrade = ((cfg.Cultivation.TbCultivationRelationGrade)(((Tables)(CfgManager.tables)).TbCultivationRelationGrade)).GetOrDefault((cfg.Cultivation.ERelationGradeType)((int)gradeType));
					if (cCultivationRelationGrade == null)
					{
						return string.Empty;
					}
					break;
				case 1:
					return YIUIL10N.GetText((((cfg.Cultivation.CCultivationRelationGrade)(cCultivationRelationGrade)).TextID));
				}
				num = 1;
			}
		}

		public static Color GetPressureGradeColor(cfg.Cultivation.EPressureGradeType gradeType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (CultivationConstants.PressureBgGradeColors.TryGetValue((int)gradeType, out var value))
					{
						return value;
					}
					break;
				}
				case 1:
					return CultivationConstants.PressureBgGradeColors[ExprUtility.Multiply((-1691519837), (0))];
				}
				num = 1;
			}
		}

		public static Color GetPressureDayTextColor(cfg.Cultivation.EPressureGradeType gradeType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (CultivationConstants.PressureDayTextGradeColors.TryGetValue((int)gradeType, out var value))
					{
						return value;
					}
					break;
				}
				case 1:
					return CultivationConstants.PressureDayTextGradeColors[0];
				}
				num = 1;
			}
		}

		public static Color GetPressureNightHealingTextColor(cfg.Cultivation.EPressureGradeType gradeType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (CultivationConstants.PressureNightHealingTextGradeColors.TryGetValue((int)gradeType, out var value))
					{
						return value;
					}
					break;
				}
				case 1:
					return CultivationConstants.PressureNightHealingTextGradeColors[0];
				}
				num = 1;
			}
		}

		public static Color GetPressureNightEndTextColor(cfg.Cultivation.EPressureGradeType gradeType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (CultivationConstants.PressureNightEndTextGradeColors.TryGetValue((int)gradeType, out var value))
					{
						return value;
					}
					break;
				}
				case 0:
					return CultivationConstants.PressureNightEndTextGradeColors[0];
				}
				num = 0;
			}
		}

		public static Color GetAttributeGradeTextColor(cfg.Cultivation.EAttributeGradeType gradeType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (CultivationConstants.AttributeGradeTextColors.TryGetValue((int)gradeType, out var value))
					{
						return value;
					}
					break;
				}
				case 0:
					return CultivationConstants.AttributeGradeTextColors[6];
				}
				num = 0;
			}
		}

		public static string GetRewardName(cfg.Cultivation.ERewardType type)
		{
			int num = 0;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationConstants.RewardNames.TryGetValue((int)type, out value))
					{
						break;
					}
					return string.Empty;
				case 1:
					return YIUIL10N.GetText((value));
				}
				num = 1;
			}
		}

		public static string GetLeftTipRewardName(cfg.Cultivation.ERewardType type)
		{
			int num = 0;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return YIUIL10N.GetText((value));
				}
				if (CultivationConstants.LeftRewardNames.TryGetValue((int)type, out value))
				{
					num = 1;
					continue;
				}
				return string.Empty;
			}
		}

		public static List<ICultivationWatchItemData> GetScheduleWatchItems(cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 2:
					return CultivationViewUtil.GetTrainingWatchItems();
				case 5:
					num = ((scheduleType != (cfg.Cultivation.ECharacterScheduleType)2) ? 0 : 1);
					continue;
				default:
					num = (((int)scheduleType > ExprUtility.Add((2018297415), (-2018297411))) ? 3 : 5);
					continue;
				case 0:
					if (scheduleType != (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						break;
					}
					num = 2;
					continue;
				case 4:
					if (scheduleType != (cfg.Cultivation.ECharacterScheduleType)16)
					{
						break;
					}
					num = 6;
					continue;
				case 6:
					return CultivationViewUtil.GetDateWatchItems();
				case 8:
					return CultivationViewUtil.GetRestWatchItems();
				case 3:
					num = ((scheduleType != (cfg.Cultivation.ECharacterScheduleType)8) ? 4 : 8);
					continue;
				case 1:
					return CultivationViewUtil.GetLiveWatchItems();
				}
				break;
			}
			return new List<ICultivationWatchItemData>();
		}

		public static CultivationWatchTitleData GetCultivationWatchTitleData(cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 1;
			string title = default;
			object obj2 = default;
			bool flag = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					title = (string)obj2;
					goto IL_0039;
				case 4:
					title = Lang.GetText((300677), (((byte)(0))) != 0);
					goto IL_0039;
				case 8:
					flag = ((CultivationScheduleComponent)(cultivationScheduleComponent)).IsCharacterScheduleGreatSuccess((cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.Cultivation.ECharacterScheduleType)(4));
					obj2 = (flag ? "训练效果斐然！" : "训练效果普通");
					num = 0;
					break;
				case 9:
					title = Lang.GetText((300676), (((byte)(0))) != 0);
					goto IL_0039;
				case 6:
					title = (string)obj;
					goto IL_0039;
				case 3:
					if (scheduleType == (cfg.Cultivation.ECharacterScheduleType)16)
					{
						num = 9;
						break;
					}
					goto IL_0039;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					((CultivationComponent)(cultivationComponent)).ScriptComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					title = string.Empty;
					flag = (byte)(0) != 0;
					switch (scheduleType - (1))
					{
					case (cfg.Cultivation.ECharacterScheduleType)0:
					case cfg.Cultivation.ECharacterScheduleType.Live:
						break;
					case cfg.Cultivation.ECharacterScheduleType.None:
						num = 7;
						goto end_IL_0007;
					case cfg.Cultivation.ECharacterScheduleType.None | cfg.Cultivation.ECharacterScheduleType.Live:
						num = 8;
						goto end_IL_0007;
					default:
						num = 2;
						goto end_IL_0007;
					}
					goto IL_0039;
				}
				case 7:
					flag = ((CultivationScheduleComponent)(cultivationScheduleComponent)).IsCharacterScheduleGreatSuccess((cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.Cultivation.ECharacterScheduleType)(2));
					obj = (flag ? "直播间火爆！" : "直播完成");
					num = 6;
					break;
				case 2:
					num = ((scheduleType != (cfg.Cultivation.ECharacterScheduleType)8) ? 3 : 4);
					break;
				case 5:
					{
						return new CultivationWatchTitleData
						{
							Title = title,
							GreatSuccess = flag
						};
					}
					IL_0039:
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe static List<ICultivationWatchItemData> GetLiveWatchItems()
		{
			int num = 2;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			CultivationComponent cultivationComponent = default;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData2 = default;
			int num3 = default;
			int num4 = default;
			<>c__DisplayClass59_0 obj = default;
			CultivationScriptComponent cultivationScriptComponent3 = default;
			List<(CultivationScheduleWatchCharacterResultData, int, int)> list = default;
			Func<CultivationCharacterData, bool> func = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData = default;
			int item = default;
			int num2 = default;
			int num9 = default;
			List<ReflectionBriefCardData> newCards = default;
			int num14 = default;
			int num13 = default;
			int num12 = default;
			List<ReflectionBriefCardData> newExtraCards = default;
			int num11 = default;
			int num10 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					(cultivationScheduleWatchCharacterResultData2, num3, num4) = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetPairedScheduleWatchCharacterResults((cfg.ip_character.IPCharacterEnum)((int)obj.character.IP), (cfg.Cultivation.ECharacterScheduleType)(2));
					if (cultivationScheduleWatchCharacterResultData2 != null)
					{
						num = 0;
						break;
					}
					goto IL_0039;
				case 4:
					if (((CultivationCharacterData)(obj.character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						num = 3;
						break;
					}
					goto IL_00fa;
				default:
					obj = new <>c__DisplayClass59_0();
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScriptComponent3 = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					obj.character = ((CultivationScriptComponent)(cultivationScriptComponent3)).GetScheduleWatchingCharacter();
					if (obj.character != null)
					{
						num = 4;
						break;
					}
					goto IL_00fa;
				case 0:
					if (num4 != -1)
					{
						num = 1;
						break;
					}
					goto IL_0039;
				case 1:
					{
						CultivationScheduleWatchTeamResultData cultivationScheduleWatchTeamResultData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleWatchTeamResult();
						obj.liveID = ((CultivationCharacterData)(obj.character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
						VGame.Core.Pool.PooledObject<List<(CultivationScheduleWatchCharacterResultData, int, int)>> pooledObject = VGame.Core.Pool.ListPool<(CultivationScheduleWatchCharacterResultData, int, int)>.Get(out *(List<(CultivationScheduleWatchCharacterResultData, int, int)>*)((UIntPtr)(&list)));
						try
						{
							num = 1;
							while (true)
							{
								CultivationScriptComponent cultivationScriptComponent2;
								Func<CultivationCharacterData, bool> func2;
								switch (num)
								{
								default:
									cultivationScriptComponent2 = cultivationScriptComponent3;
									func2 = obj.<>9__0;
									if (func2 == null)
									{
										func = func2;
										cultivationScriptComponent = cultivationScriptComponent2;
										num = 2;
										break;
									}
									goto IL_01a3;
								case 2:
									cultivationScriptComponent2 = cultivationScriptComponent;
									func2 = (obj.<>9__0 = obj.<GetLiveWatchItems>b__0);
									goto IL_01a3;
								case 0:
									{
										using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(func)).GetEnumerator())
										{
											while (true)
											{
												IL_01fb:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (enumerator.MoveNext())
														{
															num = 3;
															continue;
														}
														goto end_IL_01ce;
													case 2:
														list.Add((cultivationScheduleWatchCharacterResultData, item, num2));
														break;
													case 1:
														if (num2 != -1)
														{
															num = 2;
															continue;
														}
														break;
													default:
													{
														CultivationCharacterData current = enumerator.Current;
														(cultivationScheduleWatchCharacterResultData, item, num2) = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetPairedScheduleWatchCharacterResults((cfg.ip_character.IPCharacterEnum)((int)current.IP), (cfg.Cultivation.ECharacterScheduleType)(2));
														if (cultivationScheduleWatchCharacterResultData != null)
														{
															num = 1;
															continue;
														}
														break;
													}
													}
													goto IL_01fb;
													continue;
													end_IL_01ce:
													break;
												}
												break;
											}
										}
										List<ICultivationWatchItemData> list2;
										switch (0)
										{
										default:
											{
												list2 = new List<ICultivationWatchItemData>();
												list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData2), (num3), (num4), (((byte)(0))) != 0));
												List<(CultivationScheduleWatchCharacterResultData, int, int)>.Enumerator enumerator2 = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0347:
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 1:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_02de;
																}
																num = 0;
																continue;
															}
															var (cultivationScheduleWatchCharacterResultData3, num5, num6) = enumerator2.Current;
															list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData3), (num5), (num6), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
															goto IL_0347;
															continue;
															end_IL_02de:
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
														((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												if (cultivationScheduleWatchTeamResultData != null)
												{
													num = 2;
													goto IL_0395;
												}
												goto IL_0548;
											}
											IL_0548:
											num = 7;
											goto IL_0395;
											IL_0395:
											while (true)
											{
												switch (num)
												{
												case 4:
													num9 = ExprUtility.Subtract((cultivationScheduleWatchTeamResultData.Points), (cultivationScheduleWatchTeamResultData.OriginPoints));
													if (num9 > ExprUtility.Multiply((-1691519837), (0)))
													{
														num = 8;
														continue;
													}
													goto IL_0457;
												case 1:
													newCards = cultivationScheduleWatchTeamResultData.NewCards;
													if (newCards.Count > 0)
													{
														num = 0;
														continue;
													}
													break;
												case 3:
													if (num14 < newCards.Count)
													{
														num = 6;
														continue;
													}
													break;
												case 8:
												{
													CultivationWatchTeamData cultivationWatchTeamData6 = new CultivationWatchTeamData
													{
														Fans = 0,
														Points = num9
													};
													((CultivationWatchTeamData)(cultivationWatchTeamData6)).GreatSuccess = (((byte)(0))) != 0;
													list2.Add(cultivationWatchTeamData6);
													goto IL_0457;
												}
												default:
													num13 = cultivationScheduleWatchTeamResultData.Fans - cultivationScheduleWatchTeamResultData.OriginFans;
													if (num13 > 0)
													{
														num = 5;
														continue;
													}
													goto IL_0554;
												case 0:
													num14 = 0;
													goto IL_03ce;
												case 6:
												{
													CultivationWatchTeamData cultivationWatchTeamData5 = new CultivationWatchTeamData
													{
														ReflectionCard = newCards[num14]
													};
													((CultivationWatchTeamData)(cultivationWatchTeamData5)).GreatSuccess = (((byte)(0))) != 0;
													list2.Add(cultivationWatchTeamData5);
													num14 = ExprUtility.Add((num14), (ExprUtility.Xor((-2097817526), (-2097817525))));
													goto IL_03ce;
												}
												case 5:
												{
													CultivationWatchTeamData cultivationWatchTeamData4 = new CultivationWatchTeamData
													{
														Fans = num13,
														Points = ExprUtility.Multiply((-1691519837), (0))
													};
													((CultivationWatchTeamData)(cultivationWatchTeamData4)).GreatSuccess = (((byte)(0))) != 0;
													list2.Add(cultivationWatchTeamData4);
													goto IL_0554;
												}
												case 7:
													{
														list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData2), (num3), (num4), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0));
														list2.AddRange(CultivationViewUtil.GetWatchAttributeGradeItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData2), (num3), (num4)));
														List<(CultivationScheduleWatchCharacterResultData, int, int)>.Enumerator enumerator2 = list.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0667:
																num = 1;
																while (true)
																{
																	switch (num)
																	{
																	case 1:
																		if (!enumerator2.MoveNext())
																		{
																			goto end_IL_05fd;
																		}
																		num = 0;
																		continue;
																	}
																	var (cultivationScheduleWatchCharacterResultData4, num7, num8) = enumerator2.Current;
																	list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData4), (num7), (num8), (((byte)(1))) != 0));
																	list2.AddRange(CultivationViewUtil.GetWatchAttributeGradeItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData4), (num7), (num8)));
																	goto IL_0667;
																	continue;
																	end_IL_05fd:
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
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														if (cultivationScheduleWatchTeamResultData != null)
														{
															num = 7;
															goto IL_06c5;
														}
														goto IL_077f;
													}
													IL_077f:
													num = 8;
													goto IL_06c5;
													IL_06c5:
													while (true)
													{
														switch (num)
														{
														case 0:
														{
															CultivationWatchTeamData cultivationWatchTeamData3 = new CultivationWatchTeamData
															{
																Fans = num12,
																Points = 0
															};
															((CultivationWatchTeamData)(cultivationWatchTeamData3)).GreatSuccess = (((byte)(1))) != 0;
															list2.Add(cultivationWatchTeamData3);
															goto IL_0850;
														}
														case 4:
															newExtraCards = cultivationScheduleWatchTeamResultData.NewExtraCards;
															if (newExtraCards.Count > 0)
															{
																num = 6;
																continue;
															}
															break;
														default:
															num12 = cultivationScheduleWatchTeamResultData.ExtraFans - cultivationScheduleWatchTeamResultData.Fans;
															if (num12 > ExprUtility.Multiply((-1691519837), (0)))
															{
																num = 0;
																continue;
															}
															goto IL_0850;
														case 1:
														{
															CultivationWatchTeamData cultivationWatchTeamData2 = new CultivationWatchTeamData
															{
																Fans = 0,
																Points = num11
															};
															((CultivationWatchTeamData)(cultivationWatchTeamData2)).GreatSuccess = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
															list2.Add(cultivationWatchTeamData2);
															goto IL_07dd;
														}
														case 3:
															num11 = cultivationScheduleWatchTeamResultData.ExtraPoints - cultivationScheduleWatchTeamResultData.Points;
															if (num11 > 0)
															{
																num = 1;
																continue;
															}
															goto IL_07dd;
														case 6:
															num10 = ExprUtility.Multiply((-1691519837), (0));
															goto IL_0817;
														case 5:
														{
															CultivationWatchTeamData cultivationWatchTeamData = new CultivationWatchTeamData
															{
																ReflectionCard = newExtraCards[num10]
															};
															((CultivationWatchTeamData)(cultivationWatchTeamData)).GreatSuccess = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
															list2.Add(cultivationWatchTeamData);
															num10 += ExprUtility.Xor((-2097817526), (-2097817525));
															goto IL_0817;
														}
														case 2:
															if (num10 < newExtraCards.Count)
															{
																num = 5;
																continue;
															}
															break;
														case 8:
															{
																return list2;
															}
															IL_0817:
															num = 2;
															continue;
															IL_0850:
															num = 3;
															continue;
															IL_07dd:
															num = 4;
															continue;
														}
														break;
													}
													goto IL_077f;
													IL_03ce:
													num = 3;
													continue;
													IL_0457:
													num = 1;
													continue;
													IL_0554:
													num = 4;
													continue;
												}
												break;
											}
											goto IL_0548;
										}
									}
									IL_01a3:
									func = func2;
									cultivationScriptComponent = cultivationScriptComponent2;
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
					IL_0039:
					return new List<ICultivationWatchItemData>();
					IL_00fa:
					return new List<ICultivationWatchItemData>();
				}
			}
		}

		private unsafe static List<ICultivationWatchItemData> GetTrainingWatchItems()
		{
			int num = 3;
			int num4 = default;
			<>c__DisplayClass60_0 obj = default;
			CultivationComponent cultivationComponent = default;
			CultivationScriptComponent cultivationScriptComponent3 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData2 = default;
			int num3 = default;
			List<(CultivationScheduleWatchCharacterResultData, int, int)> list = default;
			Func<CultivationCharacterData, bool> func = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData = default;
			int item = default;
			int num2 = default;
			int num9 = default;
			CultivationScheduleWatchTeamResultData cultivationScheduleWatchTeamResultData = default;
			List<ReflectionBriefCardData> list3 = default;
			object obj3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num4 == -1)
					{
						goto IL_003e;
					}
					num = 2;
					break;
				default:
					obj = new <>c__DisplayClass60_0();
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScriptComponent3 = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					obj.character = ((CultivationScriptComponent)(cultivationScriptComponent3)).GetScheduleWatchingCharacter();
					if (obj.character != null)
					{
						num = 1;
						break;
					}
					goto IL_0024;
				case 1:
					if (((CultivationCharacterData)(obj.character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(4)))
					{
						num = 0;
						break;
					}
					goto IL_0024;
				case 0:
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					(cultivationScheduleWatchCharacterResultData2, num3, num4) = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetPairedScheduleWatchCharacterResults((cfg.ip_character.IPCharacterEnum)((int)obj.character.IP), (cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
					if (cultivationScheduleWatchCharacterResultData2 != null)
					{
						num = 4;
						break;
					}
					goto IL_003e;
				case 2:
					{
						obj.trainingID = ((CultivationCharacterData)(obj.character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(4));
						VGame.Core.Pool.PooledObject<List<(CultivationScheduleWatchCharacterResultData, int, int)>> pooledObject = VGame.Core.Pool.ListPool<(CultivationScheduleWatchCharacterResultData, int, int)>.Get(out *(List<(CultivationScheduleWatchCharacterResultData, int, int)>*)((UIntPtr)(&list)));
						try
						{
							num = 1;
							while (true)
							{
								CultivationScriptComponent cultivationScriptComponent2;
								Func<CultivationCharacterData, bool> func2;
								switch (num)
								{
								default:
									cultivationScriptComponent2 = cultivationScriptComponent3;
									func2 = obj.<>9__0;
									if (func2 == null)
									{
										func = func2;
										cultivationScriptComponent = cultivationScriptComponent2;
										num = 2;
										break;
									}
									goto IL_01b1;
								case 2:
									cultivationScriptComponent2 = cultivationScriptComponent;
									func2 = (obj.<>9__0 = obj.<GetTrainingWatchItems>b__0);
									goto IL_01b1;
								case 0:
									{
										using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(func)).GetEnumerator())
										{
											while (true)
											{
												IL_0291:
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 3:
														list.Add((cultivationScheduleWatchCharacterResultData, item, num2));
														break;
													default:
													{
														CultivationCharacterData current = enumerator.Current;
														(cultivationScheduleWatchCharacterResultData, item, num2) = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetPairedScheduleWatchCharacterResults((cfg.ip_character.IPCharacterEnum)((int)current.IP), (cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
														if (cultivationScheduleWatchCharacterResultData != null)
														{
															num = 1;
															continue;
														}
														break;
													}
													case 1:
														if (num2 != -1)
														{
															num = 3;
															continue;
														}
														break;
													case 2:
														if (enumerator.MoveNext())
														{
															num = 0;
															continue;
														}
														goto end_IL_01dc;
													}
													goto IL_0291;
													continue;
													end_IL_01dc:
													break;
												}
												break;
											}
										}
										switch (0)
										{
										default:
										{
											List<ICultivationWatchItemData> list2 = new List<ICultivationWatchItemData>();
											list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData2), (num3), (num4), (((byte)(0))) != 0));
											List<(CultivationScheduleWatchCharacterResultData, int, int)>.Enumerator enumerator2 = list.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0370:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_0307;
															}
															num = 0;
															continue;
														}
														var (cultivationScheduleWatchCharacterResultData3, num5, num6) = enumerator2.Current;
														list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData3), (num5), (num6), (((byte)(0))) != 0));
														goto IL_0370;
														continue;
														end_IL_0307:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											switch (0)
											{
											default:
												list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData2), (num3), (num4), (((byte)(1))) != 0));
												list2.AddRange(CultivationViewUtil.GetWatchAttributeGradeItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData2), (num3), (num4)));
												enumerator2 = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_049a:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_040e;
																}
																num = 1;
																continue;
															}
															var (cultivationScheduleWatchCharacterResultData4, num7, num8) = enumerator2.Current;
															list2.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData4), (num7), (num8), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0));
															list2.AddRange(CultivationViewUtil.GetWatchAttributeGradeItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData4), (num7), (num8)));
															goto IL_049a;
															continue;
															end_IL_040e:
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
														((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												num = 0;
												while (true)
												{
													object obj2;
													switch (num)
													{
													case 4:
														num9 = 0;
														goto IL_056e;
													case 2:
														obj2 = cultivationScheduleWatchTeamResultData.NewTrainingCards;
														goto IL_05e9;
													case 3:
														list3 = (List<ReflectionBriefCardData>)obj3;
														if (list3 != null)
														{
															num = 4;
															continue;
														}
														goto IL_0506;
													case 7:
														obj2 = null;
														goto IL_05e9;
													case 5:
														if (num9 < list3.Count)
														{
															num = 1;
															continue;
														}
														goto IL_0506;
													case 1:
													{
														CultivationWatchTeamData cultivationWatchTeamData = new CultivationWatchTeamData
														{
															ReflectionCard = list3[num9]
														};
														((CultivationWatchTeamData)(cultivationWatchTeamData)).GreatSuccess = (((byte)(0))) != 0;
														list2.Add(cultivationWatchTeamData);
														num9 += 1;
														goto IL_056e;
													}
													case 6:
														{
															return list2;
														}
														IL_056e:
														num = 5;
														continue;
														IL_0506:
														num = 6;
														continue;
														IL_05e9:
														obj3 = obj2;
														num = 3;
														continue;
													}
													CultivationScheduleWatchTeamResultData cultivationScheduleWatchTeamResultData2 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleWatchTeamResult();
													if (cultivationScheduleWatchTeamResultData2 == null)
													{
														cultivationScheduleWatchTeamResultData = cultivationScheduleWatchTeamResultData2;
														num = 7;
													}
													else
													{
														cultivationScheduleWatchTeamResultData = cultivationScheduleWatchTeamResultData2;
														num = 2;
													}
												}
											}
										}
										}
									}
									IL_01b1:
									func = func2;
									cultivationScriptComponent = cultivationScriptComponent2;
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
					IL_0024:
					return new List<ICultivationWatchItemData>();
					IL_003e:
					return new List<ICultivationWatchItemData>();
				}
			}
		}

		private static List<ICultivationWatchItemData> GetRestWatchItems()
		{
			CultivationCharacterData cultivationCharacterData = default;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData = default;
			int num2 = default;
			int num3 = default;
			CultivationComponent cultivationComponent = default;
			List<ICultivationWatchItemData> list = default;
			CultivationWatchPressureData cultivationWatchPressureData = default;
						goto __obf_state_131_default;
			__obf_state_131_5:
				if (!((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)))
				{
					goto IL_0129;
				}
				goto __obf_state_131_6;
			__obf_state_131_6:
				(cultivationScheduleWatchCharacterResultData, num2, num3) = ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetPairedScheduleWatchCharacterResults((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(8));
				if (cultivationScheduleWatchCharacterResultData != null)
				{
					goto __obf_state_131_0;
				}
				goto IL_00ca;
			__obf_state_131_4:
				list = new List<ICultivationWatchItemData>();
				cultivationWatchPressureData = CultivationViewUtil.GetWatchPressureItem((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData), (num2), (num3));
				if (cultivationWatchPressureData != null)
				{
					goto __obf_state_131_1;
				}
				goto IL_00be;
			__obf_state_131_default:
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetScheduleWatchingCharacter();
				if (cultivationCharacterData != null)
				{
					goto __obf_state_131_5;
				}
				goto IL_0129;
			__obf_state_131_1:
				list.Add(cultivationWatchPressureData);
				goto IL_00be;
			__obf_state_131_0:
				if (num3 != -1)
				{
					goto __obf_state_131_4;
				}
				goto IL_00ca;
			__obf_state_131_3:
				{
					list.AddRange(CultivationViewUtil.GetWatchAttributeValueItems((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData), (num2), (num3), (((byte)(0))) != 0));
					return list;
				}
			IL_0129:
				return new List<ICultivationWatchItemData>();
			IL_00ca:
				return new List<ICultivationWatchItemData>();
			IL_00be:
				goto __obf_state_131_3;


		}

		private static List<ICultivationWatchItemData> GetDateWatchItems()
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData = default;
			int num3 = default;
			int num2 = default;
			CultivationComponent cultivationComponent = default;
			List<ICultivationWatchItemData> list = default;
			CultivationWatchPressureData cultivationWatchPressureData = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16)))
					{
						goto IL_010b;
					}
					num = 1;
					continue;
				case 1:
					(cultivationScheduleWatchCharacterResultData, num3, num2) = ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetPairedScheduleWatchCharacterResults((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(16));
					if (cultivationScheduleWatchCharacterResultData != null)
					{
						num = 3;
						continue;
					}
					goto IL_0105;
				case 0:
					list = new List<ICultivationWatchItemData>();
					cultivationWatchPressureData = CultivationViewUtil.GetWatchPressureItem((CultivationScheduleWatchCharacterResultData)(cultivationScheduleWatchCharacterResultData), (num3), (num2));
					if (cultivationWatchPressureData != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					list.Add(cultivationWatchPressureData);
					break;
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetScheduleWatchingCharacter();
					if (cultivationCharacterData != null)
					{
						num = 4;
						continue;
					}
					goto IL_010b;
				case 3:
					{
						if (num2 != -1)
						{
							num = 0;
							continue;
						}
						goto IL_0105;
					}
					IL_010b:
					return new List<ICultivationWatchItemData>();
					IL_0105:
					return new List<ICultivationWatchItemData>();
				}
				break;
			}
			return list;
		}

		private static IEnumerable<CultivationWatchAttributeValueData> GetWatchAttributeValueItems(CultivationScheduleWatchCharacterResultData result, int prevIndex, int nextIndex, bool isExtra)
		{
			int num = 0;
			Dictionary<int, int> dictionary = default;
			CultivationScheduleWatchCharacterStepResultData cultivationScheduleWatchCharacterStepResultData2 = default;
			Dictionary<int, int> dictionary2 = default;
			CultivationScheduleWatchCharacterStepResultData cultivationScheduleWatchCharacterStepResultData = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					dictionary = cultivationScheduleWatchCharacterStepResultData2.Attributes;
					dictionary2 = cultivationScheduleWatchCharacterStepResultData2.ExtraAttributes;
					goto IL_0096;
				case 2:
					dictionary = result.OriginAttributes;
					dictionary2 = cultivationScheduleWatchCharacterStepResultData2.Attributes;
					goto IL_0096;
				case 1:
					dictionary = cultivationScheduleWatchCharacterStepResultData.ExtraAttributes;
					dictionary2 = cultivationScheduleWatchCharacterStepResultData2.Attributes;
					goto IL_0096;
				case 3:
					{
						return CultivationViewUtil.GetWatchAttributeValueItems((cfg.ip_character.IPCharacterEnum)((int)result.CharacterIP), (Dictionary<int, int>)(dictionary), (Dictionary<int, int>)(dictionary2), ((isExtra ? ((byte)1) : ((byte)0))) != 0);
					}
					IL_0096:
					num = 3;
					continue;
				}
				cultivationScheduleWatchCharacterStepResultData = CultivationViewUtil.GetWatchStepResultByIndex((CultivationScheduleWatchCharacterResultData)(result), (prevIndex));
				cultivationScheduleWatchCharacterStepResultData2 = CultivationViewUtil.GetWatchStepResultByIndex((CultivationScheduleWatchCharacterResultData)(result), (nextIndex));
				if (isExtra)
				{
					num = 4;
				}
				else
				{
					num = ((cultivationScheduleWatchCharacterStepResultData != null) ? 1 : 2);
				}
			}
		}

		[IteratorStateMachine(typeof(<GetWatchAttributeValueItems>d__64))]
		private static IEnumerable<CultivationWatchAttributeValueData> GetWatchAttributeValueItems(cfg.ip_character.IPCharacterEnum characterIP, Dictionary<int, int> beforeAttributes, Dictionary<int, int> afterAttributes, bool isExtra)
		{
			return new <GetWatchAttributeValueItems>d__64(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__characterIP = characterIP,
				<>3__beforeAttributes = beforeAttributes,
				<>3__afterAttributes = afterAttributes,
				<>3__isExtra = isExtra
			};
		}

		private static IEnumerable<CultivationWatchAttributeGradeData> GetWatchAttributeGradeItems(CultivationScheduleWatchCharacterResultData result, int prevIndex, int nextIndex)
		{
			int num = 0;
			Dictionary<int, int> dictionary = default;
			CultivationScheduleWatchCharacterStepResultData cultivationScheduleWatchCharacterStepResultData2 = default;
			Dictionary<int, int> extraAttributes = default;
			CultivationScheduleWatchCharacterStepResultData cultivationScheduleWatchCharacterStepResultData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					dictionary = cultivationScheduleWatchCharacterStepResultData2.ExtraAttributes;
					extraAttributes = cultivationScheduleWatchCharacterStepResultData.ExtraAttributes;
					goto IL_0032;
				default:
					cultivationScheduleWatchCharacterStepResultData2 = CultivationViewUtil.GetWatchStepResultByIndex((CultivationScheduleWatchCharacterResultData)(result), (prevIndex));
					cultivationScheduleWatchCharacterStepResultData = CultivationViewUtil.GetWatchStepResultByIndex((CultivationScheduleWatchCharacterResultData)(result), (nextIndex));
					num = ((cultivationScheduleWatchCharacterStepResultData2 != null) ? 1 : 3);
					break;
				case 3:
					dictionary = result.OriginAttributes;
					extraAttributes = cultivationScheduleWatchCharacterStepResultData.ExtraAttributes;
					goto IL_0032;
				case 2:
					{
						return CultivationViewUtil.GetWatchAttributeGradeItems((cfg.ip_character.IPCharacterEnum)((int)result.CharacterIP), (Dictionary<int, int>)(dictionary), (Dictionary<int, int>)(extraAttributes));
					}
					IL_0032:
					num = 2;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<GetWatchAttributeGradeItems>d__66))]
		private static IEnumerable<CultivationWatchAttributeGradeData> GetWatchAttributeGradeItems(cfg.ip_character.IPCharacterEnum characterIP, Dictionary<int, int> beforeAttributes, Dictionary<int, int> afterAttributes)
		{
			return new <GetWatchAttributeGradeItems>d__66(-2)
			{
				<>3__characterIP = characterIP,
				<>3__beforeAttributes = beforeAttributes,
				<>3__afterAttributes = afterAttributes
			};
		}

		private static CultivationWatchPressureData GetWatchPressureItem(CultivationScheduleWatchCharacterResultData result, int prevIndex, int nextIndex)
		{
			int num = 3;
			CultivationScheduleWatchCharacterStepResultData cultivationScheduleWatchCharacterStepResultData = default;
			CultivationScheduleWatchCharacterStepResultData cultivationScheduleWatchCharacterStepResultData2 = default;
			int pressure = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cultivationScheduleWatchCharacterStepResultData = CultivationViewUtil.GetWatchStepResultByIndex((CultivationScheduleWatchCharacterResultData)(result), (prevIndex));
					cultivationScheduleWatchCharacterStepResultData2 = CultivationViewUtil.GetWatchStepResultByIndex((CultivationScheduleWatchCharacterResultData)(result), (nextIndex));
					num = ((cultivationScheduleWatchCharacterStepResultData == null) ? 4 : 0);
					continue;
				case 0:
					pressure = cultivationScheduleWatchCharacterStepResultData2.Pressure - cultivationScheduleWatchCharacterStepResultData.Pressure;
					goto IL_0077;
				case 4:
					pressure = cultivationScheduleWatchCharacterStepResultData2.Pressure - result.OriginPressure;
					goto IL_0077;
				case 1:
					{
						return new CultivationWatchPressureData
						{
							IP = cultivationCharacterData.IP,
							StoryCharacterID = cultivationCharacterData.StoryCharacterID,
							Pressure = pressure,
							Increase = ((byte)(0) != 0)
						};
					}
					IL_0077:
					num = 1;
					continue;
				}
				cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)result.CharacterIP));
				if (cultivationCharacterData == null)
				{
					return null;
				}
				num = 2;
			}
		}

		private static CultivationScheduleWatchCharacterStepResultData GetWatchStepResultByIndex(CultivationScheduleWatchCharacterResultData result, int index)
		{
			object obj = result?.StepResults;
			int num = 2;
			List<CultivationScheduleWatchCharacterStepResultData> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (index < list.Count)
					{
						num = 3;
						continue;
					}
					goto IL_0030;
				case 1:
					if (index >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_0030;
				case 3:
					{
						return list[index];
					}
					IL_0030:
					return null;
				}
				list = (List<CultivationScheduleWatchCharacterStepResultData>)obj;
				if (list != null)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		[AsyncStateMachine(typeof(<OpenDungeonPrepDisplay>d__69))]
		public unsafe static ETTask OpenDungeonPrepDisplay()
		{
			<OpenDungeonPrepDisplay>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetDisplayTeamCharactersAsync>d__70))]
		private unsafe static ETTask<List<IPCharacterData>> GetDisplayTeamCharactersAsync(CultivationComponent cultivation, DungeonFlowContext context)
		{
			<GetDisplayTeamCharactersAsync>d__70 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<IPCharacterData>>.Create();
			obj.cultivation = cultivation;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<IPCharacterData>>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<List<IPCharacterData>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<FillBoardMemoryCardDetails>d__71))]
		private unsafe static ETTask FillBoardMemoryCardDetails(List<MemoryCardBriefData> cards)
		{
			<FillBoardMemoryCardDetails>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.cards = cards;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static List<IPCharacterData> GetLiveTeamCharacters(CultivationComponent cultivation)
		{
			int num = 0;
			object obj = default;
			CharacterComponent characterComponent = default;
			List<IPCharacterData> list2 = default;
			CultivationCharacterData current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					if (obj != null && characterComponent != null)
					{
						num = 2;
						break;
					}
					return list2;
				default:
					list2 = new List<IPCharacterData>();
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (cultivation != null)
					{
						num = 1;
						break;
					}
					obj2 = null;
					goto IL_0073;
				case 1:
					obj2 = ((CultivationComponent)(cultivation)).ScriptComp();
					goto IL_0073;
				case 2:
					{
						CultivationCharacterData cultivationCharacterData = null;
						List<CultivationCharacterData> list = new List<CultivationCharacterData>();
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(cultivation)).ScriptComp())).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
						{
							while (true)
							{
								IL_00db:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 0:
										list.Add(current);
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00ac;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										cultivationCharacterData = current;
										break;
									case 2:
										num = ((!current.IsLeader || cultivationCharacterData != null) ? 0 : 3);
										continue;
									}
									goto IL_00db;
									continue;
									end_IL_00ac:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
						{
							CultivationViewUtil.TryAddLiveCharacter((List<IPCharacterData>)(list2), (CharacterComponent)(characterComponent), (CultivationCharacterData)(cultivationCharacterData));
							List<CultivationCharacterData>.Enumerator enumerator2 = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator2.MoveNext())
											{
												num = 0;
												continue;
											}
											return list2;
										}
										break;
									}
									CultivationCharacterData current2 = enumerator2.Current;
									CultivationViewUtil.TryAddLiveCharacter((List<IPCharacterData>)(list2), (CharacterComponent)(characterComponent), (CultivationCharacterData)(current2));
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					IL_0073:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private static void TryAddLiveCharacter(List<IPCharacterData> characters, CharacterComponent characterComp, CultivationCharacterData character)
		{
			if (character != null)
			{
				switch (0)
				{
				}
				IPCharacterData iPCharacterData = ((CharacterComponent)(characterComp)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)character.IP));
				characters.Add(CultivationViewUtil.CloneWithCultivationRealtime((IPCharacterData)(iPCharacterData), (CultivationCharacterData)(character)));
			}
		}

		private static IPCharacterData CloneWithCultivationRealtime(IPCharacterData unlocked, CultivationCharacterData cultivation)
		{
			return ((unlocked != null) ? 0 : 1) switch
			{
				0 => new IPCharacterData
				{
					IP = unlocked.IP,
					Unlocked = unlocked.Unlocked,
					Level = unlocked.Level,
					FavorExp = unlocked.FavorExp,
					FavorExpMax = unlocked.FavorExpMax,
					StoryCharacterID = unlocked.StoryCharacterID,
					BattleCharacterID = unlocked.BattleCharacterID,
					PendantUnlocked = unlocked.PendantUnlocked,
					RedPoint = unlocked.RedPoint,
					LeaderStatusID = unlocked.LeaderStatusID,
					StoryCharacters = unlocked.StoryCharacters,
					BattleCharacters = unlocked.BattleCharacters,
					UnlockTime = unlocked.UnlockTime,
					FavorRewardStatuses = unlocked.FavorRewardStatuses,
					PersonalStoryList = unlocked.PersonalStoryList,
					RPUnlocked = unlocked.RPUnlocked,
					FavorLevel = cultivation.FavorLevel,
					Attributes = CultivationViewUtil.CopyIntMap((Dictionary<int, int>)(cultivation.Attributes)),
					Specialities = CultivationViewUtil.CopyIntMap((Dictionary<int, int>)(cultivation.Specialities))
				}, 
				_ => new IPCharacterData
				{
					IP = cultivation.IP,
					StoryCharacterID = cultivation.StoryCharacterID,
					PendantUnlocked = cultivation.PendantUnlocked,
					FavorLevel = cultivation.FavorLevel,
					Attributes = CultivationViewUtil.CopyIntMap((Dictionary<int, int>)(cultivation.Attributes)),
					Specialities = CultivationViewUtil.CopyIntMap((Dictionary<int, int>)(cultivation.Specialities))
				}, 
			};
		}

		private static Dictionary<int, int> CopyIntMap(Dictionary<int, int> source)
		{
			if (source != null)
			{
				return 0 switch
				{
					_ => new Dictionary<int, int>(source), 
				};
			}
			return new Dictionary<int, int>();
		}

		public static string GetMemoryCardLeaderName(MemoryCardBriefData card)
		{
			object obj;
			if (card == null)
			{
				obj = null;
				goto IL_006c;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (obj2 != null)
					{
						num = 0;
						continue;
					}
					goto IL_0028;
				case 0:
					if (((MemoryCardBriefData)(card)).IpIdList.Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0028;
				case 2:
					{
						return ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName((((MemoryCardBriefData)(card)).IpIdList[0]));
					}
					IL_0028:
					return string.Empty;
				}
				break;
			}
			obj = ((MemoryCardBriefData)(card)).IpIdList;
			goto IL_006c;
			IL_006c:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public static string GetScriptName(int scriptID)
		{
			int num = 0;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					if (cCultivationScript == null)
					{
						return string.Empty;
					}
					break;
				case 1:
					return Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				num = 1;
			}
		}

		public static string GetChapterNameByScriptID(int scriptID)
		{
			int num = 1;
			cfg.Cultivation.CCultivationChapter current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (scriptID > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0032;
					}
					break;
				case 0:
				{
					List<cfg.Cultivation.CCultivationChapter>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b7:
							num = 4;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									if (((cfg.Cultivation.CCultivationChapter)(current)).StoryScriptID != scriptID)
									{
										break;
									}
									goto IL_00fd;
								case 1:
									if (((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID != scriptID)
									{
										num = 2;
										continue;
									}
									goto IL_00fd;
								case 3:
									return Lang.GetText((((cfg.Cultivation.CCultivationChapter)(current)).NameTextID), (((byte)(0))) != 0);
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_006e;
									}
									IL_00fd:
									num = 3;
									continue;
								}
								goto IL_00b7;
								continue;
								end_IL_006e:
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
				}
				break;
				IL_0032:
				num = 0;
			}
			return 0 switch
			{
				_ => CultivationViewUtil.GetScriptName((scriptID)), 
			};
		}

		public static int GetTeamTotalPerception()
		{
			int num = 5;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			object obj2 = default;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_00a9;
				case 0:
					teamExtraBuildData = (VGame.Battle.Model.TeamExtraBuildData)obj2;
					num = ((teamExtraBuildData == null) ? 1 : 3);
					break;
				default:
				{
					DungeonComponent dungeonComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
					if (dungeonComponent2 == null)
					{
						dungeonComponent = dungeonComponent2;
						num = 4;
					}
					else
					{
						dungeonComponent = dungeonComponent2;
						num = 2;
					}
					break;
				}
				case 1:
					return 0;
				case 2:
					obj = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
					goto IL_00a9;
				case 3:
					{
						int num2 = 0;
						Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>.KeyCollection.Enumerator enumerator = teamExtraBuildData.data.Keys.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return num2;
									}
									break;
								}
								int current = enumerator.Current;
								num2 += ((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData)).GetCharacterAttr((current), (cfg.Cultivation.EAttributeType)(2));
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
					}
					IL_00a9:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		public static void UpdateCellboxClickTip(GameObject tipGo)
		{
			int num = 15;
			bool flag = default;
			int num3 = default;
			NewbieGuideComponent newbieGuideComponent2 = default;
			int num5 = default;
			int num6 = default;
			int num2 = default;
			while (true)
			{
				int num7;
				int num4;
				switch (num)
				{
				case 6:
					flag = (byte)num3 != 0;
					if (flag != ((GameObject)(tipGo)).activeInHierarchy)
					{
						num = 11;
						break;
					}
					goto IL_0051;
				case 8:
					num7 = (((NewbieGuideComponent)(newbieGuideComponent2)).ShouldForceShowCellboxUnlockTip() ? 1 : 0);
					goto IL_0238;
				case 10:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0245;
				case 5:
				{
					NewbieGuideComponent newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 14;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 8;
					}
					break;
				}
				case 9:
					((GameObject)(tipGo)).SetActive((((byte)(1))) != 0);
					return;
				case 7:
					if (num5 >= num6)
					{
						num = 13;
						break;
					}
					goto IL_0180;
				case 14:
					num7 = 0;
					goto IL_0238;
				case 11:
					Log.LogInfo((string)("[CellboxRedPoint] Perception={0} Cost={1} Show={2}"), (num5), (num6), ((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0051;
				case 12:
					num5 = CultivationViewUtil.GetTeamTotalPerception();
					if (num6 > 0)
					{
						num = 7;
						break;
					}
					goto IL_0180;
				default:
					num6 = CultivationViewUtil.FetchNextCellboxUnlockCost();
					num = ((num6 >= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 1);
					break;
				case 13:
					num4 = ((((num5 < 100) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0245;
				case 1:
					((GameObject)(tipGo)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 3:
					num = ((num2 == 0) ? 12 : 2);
					break;
				case 2:
					if (!((GameObject)(tipGo)).activeInHierarchy)
					{
						num = 0;
						break;
					}
					goto IL_0059;
				case 0:
					Log.LogInfo((string)("[CellboxRedPoint] Force show after cellbox unlock popup 2000021"));
					goto IL_0059;
				case 4:
					{
						((GameObject)(tipGo)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0059:
					num = 9;
					break;
					IL_0051:
					num = 4;
					break;
					IL_0245:
					num3 = num4;
					num = 6;
					break;
					IL_0238:
					num2 = num7;
					num = 3;
					break;
					IL_0180:
					num = 10;
					break;
				}
			}
		}

		public static int FetchNextCellboxUnlockCost()
		{
			int num = 0;
			BoardInfo boardInfo = default;
			TeamSaveData teamSaveData = default;
			List<int> list = default;
			object obj6 = default;
			int count = default;
			BoardData boardData = default;
			DungeonComponent dungeonComponent = default;
			cfg.Board.CBoardUnlock cBoardUnlock = default;
			object obj7 = default;
			object obj5 = default;
			cfg.Board.CBoard cBoard = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj2;
				object obj;
				switch (num)
				{
				case 12:
					boardInfo = ((TeamSaveData)(teamSaveData)).GetCurBoardInfo();
					if (boardInfo != null)
					{
						num = 19;
						break;
					}
					return -1;
				case 14:
					list = (List<int>)obj6;
					count = boardData.ReleaseList.Count;
					if (list != null)
					{
						num = 18;
						break;
					}
					goto IL_014d;
				case 9:
					if (((BoardData)(boardData)).GetRemainingLockedCellCnt() != 0)
					{
						num = 3;
						break;
					}
					return -1;
				default:
				{
					DungeonComponent dungeonComponent2 = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					if (dungeonComponent2 == null)
					{
						dungeonComponent = dungeonComponent2;
						num = 7;
					}
					else
					{
						dungeonComponent = dungeonComponent2;
						num = 8;
					}
					break;
				}
				case 5:
				{
					boardData.ReleaseList.AddRange(boardInfo.ReleaseList);
					BoardData boardData2 = boardData;
					TraceRt.ViewEnter((392792423));
					((BoardData)(boardData2)).FixReleaseList();
					TraceRt.ViewExit();
					goto IL_01dc;
				}
				case 13:
					obj4 = ((cfg.Board.CBoardUnlock)(cBoardUnlock)).NeedPerception;
					goto IL_0372;
				case 10:
					obj4 = null;
					goto IL_0372;
				case 7:
					obj2 = null;
					goto IL_032c;
				case 16:
					if (teamSaveData.selectBoardIdx < teamSaveData.boardList.Count)
					{
						num = 12;
						break;
					}
					goto IL_00d2;
				case 2:
					boardData = (BoardData)obj7;
					if (boardData != null)
					{
						num = 6;
						break;
					}
					return -1;
				case 1:
					if (obj5 != null)
					{
						num = 15;
						break;
					}
					goto IL_00d2;
				case 3:
				{
					cfg.Board.CBoardUnlock cBoardUnlock2 = ((cfg.Board.TbBoardUnlock)(((Tables)(CfgManager.tables)).TbBoardUnlock)).GetOrDefault((((cfg.Board.CBoard)(cBoard)).UnlockID));
					if (cBoardUnlock2 == null)
					{
						cBoardUnlock = cBoardUnlock2;
						num = 10;
					}
					else
					{
						cBoardUnlock = cBoardUnlock2;
						num = 13;
					}
					break;
				}
				case 17:
				{
					string text = ((cfg.Board.CBoard)(cBoard)).FileName;
					TraceRt.ViewEnter((500820823));
					obj = BoardData.LoadData((string)(text));
					TraceRt.ViewExit();
					goto IL_0348;
				}
				case 11:
					teamSaveData = (TeamSaveData)obj3;
					obj5 = teamSaveData?.boardList;
					num = 1;
					break;
				case 15:
					if (teamSaveData.selectBoardIdx >= 0)
					{
						num = 16;
						break;
					}
					goto IL_00d2;
				case 6:
					if (boardInfo.ReleaseList != null)
					{
						num = 5;
						break;
					}
					goto IL_01dc;
				case 8:
					obj2 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					goto IL_032c;
				case 19:
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardInfo.boardID));
					if (cBoard == null)
					{
						obj = null;
						goto IL_0348;
					}
					num = 17;
					break;
				case 18:
					if (count < list.Count)
					{
						num = 4;
						break;
					}
					goto IL_014d;
				case 4:
					{
						return list[count];
					}
					IL_00d2:
					return -1;
					IL_032c:
					obj3 = obj2;
					num = 11;
					break;
					IL_0372:
					obj6 = obj4;
					num = 14;
					break;
					IL_0348:
					obj7 = obj;
					num = 2;
					break;
					IL_01dc:
					num = 9;
					break;
					IL_014d:
					return -1;
				}
			}
		}

		public static (string name, string desc) GetNightScheduleInfo(ENightScheduleType nightScheduleType)
		{
			int value2 = default;
			string item = default;
			string item2 = default;
			int value = default;
						goto __obf_state_132_default;
			__obf_state_132_4:
				if (CultivationConstants.NightScheduleDesc.TryGetValue(nightScheduleType, out value2))
				{
					goto __obf_state_132_0;
				}
				goto IL_0076;
			__obf_state_132_default:
				item = string.Empty;
				item2 = string.Empty;
				if (CultivationConstants.NightScheduleName.TryGetValue(nightScheduleType, out value))
				{
					goto __obf_state_132_1;
				}
				goto IL_0035;
			__obf_state_132_0:
				item2 = Lang.GetText((value2), (((byte)(0))) != 0);
				goto IL_0076;
			__obf_state_132_1:
				item = Lang.GetText((value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0035;
			__obf_state_132_2:
				{
					return (name: item, desc: item2);
				}
			IL_0076:
				goto __obf_state_132_2;
			IL_0035:
				goto __obf_state_132_4;


		}

		public static string GetWinningPointsText()
		{
			int num = 5;
			int num2 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			int num3 = default;
			object obj2 = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					num2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetWinningPoints();
					num3 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetWinningPointsThreshold();
					num = ((num2 < num3) ? 0 : 6);
					continue;
				case 3:
					obj = null;
					goto IL_00c9;
				case 2:
					cultivationScriptComponent = (CultivationScriptComponent)obj2;
					if (cultivationScriptComponent == null)
					{
						return null;
					}
					num = 4;
					continue;
				case 1:
					obj = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					goto IL_00c9;
				case 6:
					return ZString.Format((string)("{0}/{1}"), (num2), (num3));
				case 0:
					{
						return ZString.Format((string)("<color=#FF4141>{0}</color>/{1}"), (num2), (num3));
					}
					IL_00c9:
					obj2 = obj;
					num = 2;
					continue;
				}
				CultivationComponent cultivationComponent2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				if (cultivationComponent2 == null)
				{
					cultivationComponent = cultivationComponent2;
					num = 3;
				}
				else
				{
					cultivationComponent = cultivationComponent2;
					num = 1;
				}
			}
		}

		public static string GetCalenderDes()
		{
			int num = 0;
			cfg.Cultivation.TbCultivationSchedule tbCultivationSchedule3 = default;
			CultivationCalendarDateData item = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			cfg.Cultivation.TbCultivationSchedule tbCultivationSchedule = default;
			int num2 = default;
			while (true)
			{
				cfg.Cultivation.TbCultivationSchedule tbCultivationSchedule2;
				int num3;
				switch (num)
				{
				case 2:
					tbCultivationSchedule2 = tbCultivationSchedule3;
					num3 = item.ScheduleID;
					goto IL_00c2;
				case 3:
					tbCultivationSchedule2 = tbCultivationSchedule3;
					num3 = 0;
					goto IL_00c2;
				case 1:
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(tbCultivationSchedule)).GetOrDefault((num2));
					if (cCultivationSchedule != null)
					{
						num = 4;
						continue;
					}
					return string.Empty;
				case 4:
					{
						return YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Name));
					}
					IL_00c2:
					num2 = num3;
					tbCultivationSchedule = tbCultivationSchedule2;
					num = 1;
					continue;
				}
				item = ((CultivationArchiveComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ArchiveComp())).GetNextMatchCalendarDate().Item1;
				cfg.Cultivation.TbCultivationSchedule tbCultivationSchedule4 = ((Tables)(CfgManager.tables)).TbCultivationSchedule;
				if (item == null)
				{
					tbCultivationSchedule3 = tbCultivationSchedule4;
					num = 3;
				}
				else
				{
					tbCultivationSchedule3 = tbCultivationSchedule4;
					num = 2;
				}
			}
		}

		public static void RefreshMatchCommissionTips(RectTransform tipsRect)
		{
			int num = 6;
			Scene scene = default;
			ScenarioComponent scenarioComponent = default;
			object obj = default;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 3:
					obj2 = ((Entity)(scene)).ScenarioComp();
					goto IL_00b6;
				case 5:
					obj2 = null;
					goto IL_00b6;
				default:
					if ((UnityEngine.Object)(tipsRect) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					scenarioComponent = (ScenarioComponent)obj;
					GameObject gameObject4 = ((UnityEngine.Component)(tipsRect)).gameObject;
					if (scenarioComponent != null)
					{
						gameObject3 = gameObject4;
						num = 0;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 4;
					}
					break;
				}
				case 1:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 5;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 4:
					gameObject2 = gameObject3;
					num3 = 0;
					goto IL_00dc;
				case 0:
					gameObject2 = gameObject3;
					num3 = (((ScenarioComponent)(scenarioComponent)).IsMatchCommission() ? 1 : 0);
					goto IL_00dc;
				case 7:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_00dc:
					num2 = num3;
					gameObject = gameObject2;
					num = 7;
					break;
					IL_00b6:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public static float CalcTopOptionSlotHeight(int itemCount)
		{
			while (true)
			{
				switch (num)
				{
				default:
					if (itemCount <= 0)
					{
						return -688691314;
					}
					break;
				case 0:
					return Mathf.Max((ExprUtility.Add(((float)itemCount * -688691314), ((float)(itemCount - (1)) * -21897952))), (-688691314));
				}
				num = 0;
			}
		}

		public static float CalcTopOptionGroupHeight(int itemCount)
		{
			return Mathf.Max((-1668732347 + CultivationViewUtil.CalcTopOptionSlotHeight((itemCount))), (-954350641));
		}

		public static float CalcTopOptionsContentHeight<T>(List<List<T>> groups)
		{
			float num = 1913848805;
			if (groups == null)
			{
				return num;
			}
			for (int num2 = 0; num2 < groups.Count; num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				if (num2 > 0)
				{
					num += -21897952;
				}
				int num3 = 0;
				if (groups[num2] != null)
				{
					num3 = groups[num2].Count;
				}
				num = ExprUtility.Add((num), (CultivationViewUtil.CalcTopOptionGroupHeight((num3))));
			}
			return num;
		}

		public unsafe static void AdaptTopOptionsContent<T>(List<List<T>> groups, RectTransform topOptions, RectTransform content, ContentSizeFitter contentFitter, float extraHeight = 0f)
		{
			float num = CalcTopOptionsContentHeight(groups) + extraHeight;
			Rect rect = ((RectTransform)(topOptions)).rect;
			float num2 = ((Rect*)((nint)(&rect)))->height;
			((Behaviour)(contentFitter)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			if (num > num2)
			{
				((RectTransform)(content)).sizeDelta = (new Vector2(1913848805, num));
			}
			else
			{
				((RectTransform)(content)).sizeDelta = (new Vector2(1913848805, num2));
			}
		}

		public unsafe static bool IsScheduleFreeTry(CultivationCharacterData character, IScheduleDetailData data)
		{
			int num = ((character != null && data != null) ? 1 : 2);
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
						goto __obf_state_133_1;
			__obf_state_133_3:
				if (cultivationCharacterScheduleLockData.LockType == (cfg.Cultivation.ECharacterScheduleLockType)3)
				{
					goto __obf_state_133_0;
				}
				goto IL_0050;
			__obf_state_133_1:
				if (((CultivationCharacterData)(character)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(data)).ScheduleType), (((IScheduleDetailData)(data)).ScheduleSubType), out cultivationCharacterScheduleLockData))
				{
					goto __obf_state_133_3;
				}
				goto IL_0050;
			__obf_state_133_0:
				return ((CultivationCharacterData)(character)).GetServerScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(data)).ScheduleType)) == ((IScheduleDetailData)(data)).ScheduleID;
			__obf_state_133_default:
				return (byte)(0) != 0;
			__obf_state_133_4:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0050:
				goto __obf_state_133_4;


		}

		public unsafe static void ClampVerticalToScreen(RectTransform target, Camera camera, RectTransform bottomLimit)
		{
			int num = 0;
			float num2 = default;
			float y2 = default;
			float y = default;
			float num3 = default;
			Vector2 vector2 = default;
			Vector2 vector3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Subtract((Screen.height), (y2));
					goto IL_012c;
				case 4:
					if (Mathf.Approximately((num2), (1913848805)))
					{
						return;
					}
					num = 2;
					break;
				case 5:
					if (y < num3)
					{
						num = 3;
						break;
					}
					goto IL_012c;
				default:
				{
					Vector3[] array = new Vector3[4];
					((RectTransform)(target)).GetWorldCorners((array));
					y = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (array[0])).y;
					y2 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (array[1])).y;
					num3 = CultivationViewUtil.GetClampMinBottom((Camera)(camera), (RectTransform)(bottomLimit));
					num2 = 1913848805;
					num = ((y2 > (float)Screen.height) ? 1 : 5);
					break;
				}
				case 3:
					num2 = num3 - y;
					goto IL_012c;
				case 2:
					{
						RectTransform obj = ((Transform)(target)).parent as RectTransform;
						Vector2 vector = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (((Transform)(target)).position));
						RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(obj), (vector), (Camera)(camera), out vector2);
						RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(obj), ((vector) + ((Vector2.up) * (num2))), (Camera)(camera), out vector3);
						Vector2 vector4 = (vector3) - (vector2);
						((RectTransform)(target)).anchoredPosition = ((((RectTransform)(target)).anchoredPosition) + (vector4));
						return;
					}
					IL_012c:
					num = 4;
					break;
				}
			}
		}

		private static float GetClampMinBottom(Camera camera, RectTransform bottomLimit)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(bottomLimit) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 1:
				{
					Vector3[] array = new Vector3[4];
					((RectTransform)(bottomLimit)).GetWorldCorners((array));
					float y = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (array[0])).y;
					return Mathf.Max((1913848805), (y));
				}
				}
				num = 1;
			}
		}

		static CultivationViewUtil()
		{
			cfg.Cultivation.ESpecialityType[] array = new cfg.Cultivation.ESpecialityType[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.BAED642339816AFFB3FE8719792D0E4CE82F12DB72B7373D244EAA65445800FE), 16, 223, -234074671);
			SpecialityOrder = array;
			cfg.Cultivation.EAttributeType[] array2 = new cfg.Cultivation.EAttributeType[3];
			array2[1] = (cfg.Cultivation.EAttributeType)ExprUtility.Xor((-2097817526), (-2097817525));
			array2[2] = (cfg.Cultivation.EAttributeType)2;
			AttributeOrder = array2;
		}
	}
}
