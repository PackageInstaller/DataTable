namespace VGame.YIUI.ReflectionCardInherit
{
	[PanelEvent]
	public sealed class ReflectionCardInheritPanel : ReflectionCardInheritPanelBase, IYIUIOpen<CultivationInheritSourceData>, IYIUIOpen, IYIUIOpen<CultivationInheritSourceData, System.Action>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass52_0
		{
			public ReflectionCardInheritPanel <>4__this;

			public ReflectionInheritController controller;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass53_0
		{
			public ReflectionCardInheritPanel <>4__this;

			public ReflectionInheritController controller;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass54_0
		{
			public ReflectionCardInheritPanel <>4__this;

			public ReflectionInheritController controller;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateFirstBagAsync>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			public ReflectionInheritController controller;

			public ReflectionInheritScreenData data;

			private <>c__DisplayClass52_0 <>8__1;

			private CancellationTokenSource <cancellation>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				bool flag;
				try
				{
					if (num == 0)
					{
						goto IL_00fa;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							<>8__1 = new <>c__DisplayClass52_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.controller = controller;
							num2 = ((data.Session.Bags.Count != 0) ? 2 : 0);
							continue;
						case 2:
							<cancellation>5__2 = new CancellationTokenSource();
							reflectionCardInheritPanel._bagMatchCancellation = <cancellation>5__2;
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).DisableBagInputs();
							break;
						case 0:
							Log.Error((string)("[CultivationInherit][Panel] 首屏背包数据为空"));
							flag = (byte)(0) != 0;
							goto end_IL_0034;
						}
						goto IL_00fa;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00fa:
					try
					{
						num2 = ((num == 0) ? 2 : 1);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01a3;
							case 6:
							{
								YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).IsBagCreationCurrent((ReflectionInheritController)(<>8__1.controller), (CancellationTokenSource)(<cancellation>5__2)))
								{
									num2 = ((yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed) ? 4 : 3);
								}
								else
								{
									num2 = 0;
								}
								continue;
							}
							default:
							{
								ReflectionInheritBagData[] array = new ReflectionInheritBagData[1];
								array[0] = data.Session.Bags[0];
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ReflectionInheritBagData>)(array), (PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(reflectionCardInheritPanel._bagItems), (Action<ReflectionInheritBagData, Item_ReflectionCardBlueBagGroup_Inherit, int>)(new Action<ReflectionInheritBagData, Item_ReflectionCardBlueBagGroup_Inherit, int>(BindBag)), (RectTransform)(reflectionCardInheritPanel._bagContent), (<cancellation>5__2.Token)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_01a3;
							}
							case 0:
								flag = (byte)(0) != 0;
								break;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								Log.Error((string)("[CultivationInherit][Panel] 首屏背包匹配未提交"));
								flag = (byte)(0) != 0;
								break;
							case 4:
								{
									reflectionCardInheritPanel._bagIDs.Clear();
									List<ReflectionInheritBagData>.Enumerator enumerator = data.Session.Bags.GetEnumerator();
									try
									{
										while (true)
										{
											IL_030d:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (!enumerator.MoveNext())
													{
														goto end_IL_02fc;
													}
													num2 = 0;
													continue;
												}
												ReflectionInheritBagData current = enumerator.Current;
												reflectionCardInheritPanel._bagIDs.Add(current.BagID);
												goto IL_030d;
												continue;
												end_IL_02fc:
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
											default:
												if (num < 0)
												{
													goto IL_0382;
												}
												break;
											case 1:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_0382:
											num2 = 1;
										}
									}
									switch (0)
									{
									default:
										((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).RestoreBagPosition((-1));
										reflectionCardInheritPanel._readyBagCount = 1;
										((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).Render((ReflectionInheritScreenData)(reflectionCardInheritPanel._screen));
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										break;
									}
									break;
								}
								IL_01a3:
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
						default:
						{
							Exception ex2 = ex;
							Log.Error((string)(ZString.Format((string)("[CultivationInherit][Panel] 首屏背包创建或绑定失败 Exception={0}"), (Exception)(ex2))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
									goto IL_0479;
								}
								break;
							case 0:
								((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).ReleaseBagCancellation((CancellationTokenSource)(<cancellation>5__2));
								break;
							}
							break;
							IL_0479:
							num2 = 0;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<>8__1 = null;
					<cancellation>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<cancellation>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
				void BindBag(ReflectionInheritBagData bag, Item_ReflectionCardBlueBagGroup_Inherit view, int index)
				{
					((ReflectionCardInheritPanel)(((<>c__DisplayClass52_0)(object)this).<>4__this)).BindCreatedBag((Item_ReflectionCardBlueBagGroup_Inherit)(view), (index), (ReflectionInheritController)(((<>c__DisplayClass52_0)(object)this).controller), (ReflectionInheritBagData)(null));
				}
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
		private struct <CreateRemainingBagsAsync>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			public ReflectionInheritController controller;

			private <>c__DisplayClass53_0 <>8__1;

			private CancellationTokenSource <cancellation>5__2;

			private int <index>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				try
				{
					int num2 = 1;
					ETTask eTTask = default;
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					Exception ex2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							<>8__1 = new <>c__DisplayClass53_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.controller = controller;
							if (reflectionCardInheritPanel._bagIDs.Count <= (1))
							{
								goto end_IL_0032;
							}
							num2 = 0;
							continue;
						case 0:
							<cancellation>5__2 = new CancellationTokenSource();
							reflectionCardInheritPanel._bagMatchCancellation = <cancellation>5__2;
							break;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						try
						{
							num2 = num switch
							{
								1 => 20, 
								0 => 16, 
								2 => 21, 
								_ => 5, 
							};
							while (true)
							{
								switch (num2)
								{
								case 15:
									eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_04e4;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 6:
									eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 12;
										continue;
									}
									goto IL_0145;
								case 14:
								{
									ReflectionInheritBagData[] array = new ReflectionInheritBagData[1];
									array[ExprUtility.Multiply((-1691519837), (0))] = reflectionCardInheritPanel._screen.Session.Bags[<index>5__3];
									eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.AppendAsync((IReadOnlyList<ReflectionInheritBagData>)(array), (PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(reflectionCardInheritPanel._bagItems), (Action<ReflectionInheritBagData, Item_ReflectionCardBlueBagGroup_Inherit, int>)(new Action<ReflectionInheritBagData, Item_ReflectionCardBlueBagGroup_Inherit, int>(BindBag)), (RectTransform)(reflectionCardInheritPanel._bagContent), (<cancellation>5__2.Token)))).GetAwaiter();
									if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0157;
								}
								case 2:
									if (((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).IsBagCreationCurrent((ReflectionInheritController)(<>8__1.controller), (CancellationTokenSource)(<cancellation>5__2)))
									{
										num2 = 19;
										continue;
									}
									goto IL_03fe;
								case 7:
									if (!reflectionCardInheritPanel._detailsShowing)
									{
										goto IL_03fe;
									}
									goto IL_04ae;
								case 12:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 11:
								{
									YIUIAsyncMatchResult yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult();
									if (!((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).IsBagCreationCurrent((ReflectionInheritController)(<>8__1.controller), (CancellationTokenSource)(<cancellation>5__2)))
									{
										break;
									}
									if (yIUIAsyncMatchResult != YIUIAsyncMatchResult.Committed)
									{
										num2 = 8;
										continue;
									}
									goto IL_0565;
								}
								case 10:
									if (!DOTween.IsTweening((reflectionCardInheritPanel._bagContent), (((byte)(0))) != 0))
									{
										num2 = 18;
										continue;
									}
									goto IL_04ae;
								case 4:
								{
									((Item_ReflectionCardBlueBagGroup_Inherit)(((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(reflectionCardInheritPanel._bagItems))[(<index>5__3)])).Render((ReflectionInheritBagData)(reflectionCardInheritPanel._screen.Session.Bags[<index>5__3]), (<index>5__3), (ReflectionInheritController)(<>8__1.controller), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).RestoreBagPosition((-1));
									reflectionCardInheritPanel._readyBagCount = ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(reflectionCardInheritPanel._bagItems)).Count;
									int num3 = <index>5__3;
									<index>5__3 = num3 + (1);
									goto IL_04d8;
								}
								default:
									<index>5__3 = 1;
									goto IL_04d8;
								case 19:
									if (((UIBase)(reflectionCardInheritPanel)).ActiveSelf)
									{
										num2 = 10;
										continue;
									}
									goto IL_04ae;
								case 20:
									eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0157;
								case 21:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0145;
								case 18:
									if (!((ReflectionInheritController)(<>8__1.controller)).IsDragging)
									{
										num2 = 7;
										continue;
									}
									goto IL_04ae;
								case 13:
									((ETTask)(eTTask)).GetResult();
									goto IL_0565;
								case 9:
									if (<index>5__3 < reflectionCardInheritPanel._bagIDs.Count)
									{
										num2 = 15;
										continue;
									}
									break;
								case 16:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04e4;
								case 8:
									Log.Error((string)(ZString.Format((string)("[CultivationInherit][Panel] 后台背包匹配未提交 BagID={0}"), (reflectionCardInheritPanel._bagIDs[<index>5__3]))));
									break;
								case 0:
									((ETTask)(eTTask)).GetResult();
									if (!((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).IsBagCreationCurrent((ReflectionInheritController)(<>8__1.controller), (CancellationTokenSource)(<cancellation>5__2)))
									{
										break;
									}
									num2 = 14;
									continue;
								case 17:
									{
										if (((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).IsBagCreationCurrent((ReflectionInheritController)(<>8__1.controller), (CancellationTokenSource)(<cancellation>5__2)))
										{
											num2 = 4;
											continue;
										}
										break;
									}
									IL_03fe:
									num2 = 17;
									continue;
									IL_0157:
									num2 = 11;
									continue;
									IL_04d8:
									num2 = 9;
									continue;
									IL_04e4:
									num2 = 0;
									continue;
									IL_0145:
									num2 = 13;
									continue;
									IL_0565:
									num2 = 2;
									continue;
									IL_04ae:
									num2 = 6;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									Log.Error((string)(ZString.Format((string)("[CultivationInherit][Panel] 后台背包创建失败 Exception={0}"), (Exception)(ex2))));
									break;
								default:
									ex2 = ex;
									if (<>8__1.controller == reflectionCardInheritPanel._controller)
									{
										num2 = 1;
										continue;
									}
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
									((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).ReleaseBagCancellation((CancellationTokenSource)(<cancellation>5__2));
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
						continue;
						end_IL_0032:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<>8__1 = null;
					<cancellation>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<cancellation>5__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				void BindBag(ReflectionInheritBagData bag, Item_ReflectionCardBlueBagGroup_Inherit view, int index)
				{
					((ReflectionCardInheritPanel)(((<>c__DisplayClass53_0)(object)this).<>4__this)).BindCreatedBag((Item_ReflectionCardBlueBagGroup_Inherit)(view), (index), (ReflectionInheritController)(((<>c__DisplayClass53_0)(object)this).controller), (ReflectionInheritBagData)(null));
				}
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
		private struct <OnCloseTween>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 3);
					ETTask eTTask = default;
					ReflectionInheritController reflectionInheritController = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num2 = 2;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ReflectionInheritController)(reflectionInheritController)).CancelDrag();
							goto case 4;
						case 2:
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).StopBagScroll();
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).DisableBagInputs();
							eTTask = ((ETTask)(((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).<>n__1())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ad;
						default:
						{
							reflectionCardInheritPanel._openTweenVersion = ExprUtility.Add((reflectionCardInheritPanel._openTweenVersion), (1));
							ReflectionInheritController controller = reflectionCardInheritPanel._controller;
							if (controller == null)
							{
								reflectionInheritController = controller;
								num2 = 4;
							}
							else
							{
								reflectionInheritController = controller;
								num2 = 5;
							}
							continue;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ad;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ad:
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
		private struct <OnOpen>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			public System.Action action;

			public CultivationInheritSourceData source;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							reflectionCardInheritPanel._tweenAction = action;
							eTTask = ((ETTask<bool>)(((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).OnOpen((CultivationInheritSourceData)(source)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 0:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <OnOpen>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			public CultivationInheritSourceData source;

			private ReflectionInheritController <controller>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				bool flag;
				try
				{
					if (num == 0)
					{
						goto IL_02b1;
					}
					int num2 = 3;
					object obj4 = default;
					int num7 = default;
					int num6 = default;
					object obj6 = default;
					List<CultivationInheritChessData> list = default;
					object obj = default;
					CultivationInheritSourceData cultivationInheritSourceData2 = default;
					object obj3 = default;
					int num4 = default;
					CultivationInheritSourceData cultivationInheritSourceData3 = default;
					object obj7 = default;
					int? num8 = default;
					while (true)
					{
						object obj8;
						int? num9;
						object obj2;
						int num3;
						int num5;
						switch (num2)
						{
						case 4:
						{
							Log.Error((string)(ZString.Format((string)(obj4), (num7), (num6))));
							string text = YIUIL10N.GetText((ExprUtility.Multiply((-1707553549), (-116620144))));
							int num10 = ExprUtility.Multiply((-1691519837), (0));
							int num11 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((490428404));
							UIHelper.ShowTips((string)(text), (TipsMode)(num10), (num11));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0037;
						}
						case 7:
							obj8 = obj6;
							num9 = list.Count;
							goto IL_026a;
						case 9:
							obj8 = obj6;
							num9 = null;
							goto IL_026a;
						case 11:
						{
							object obj5 = obj;
							List<CultivationInheritChessData> chessList = cultivationInheritSourceData2.ChessList;
							if (chessList == null)
							{
								list = chessList;
								obj6 = obj5;
								num2 = 9;
							}
							else
							{
								list = chessList;
								obj6 = obj5;
								num2 = 7;
							}
							continue;
						}
						case 2:
							obj2 = obj3;
							num3 = num4;
							num5 = cultivationInheritSourceData3.CommissionScriptID;
							goto IL_029e;
						case 1:
						{
							object obj9 = obj7;
							int? num12 = num8;
							int valueOrDefault = num12.GetValueOrDefault();
							CultivationInheritSourceData cultivationInheritSourceData4 = source;
							if (cultivationInheritSourceData4 == null)
							{
								cultivationInheritSourceData3 = cultivationInheritSourceData4;
								num4 = valueOrDefault;
								obj3 = obj9;
								num2 = 0;
							}
							else
							{
								cultivationInheritSourceData3 = cultivationInheritSourceData4;
								num4 = valueOrDefault;
								obj3 = obj9;
								num2 = 2;
							}
							continue;
						}
						case 10:
							obj8 = obj;
							num9 = null;
							goto IL_026a;
						default:
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).EndBagSession();
							num2 = ((!((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).HasLiveBagItems) ? 6 : 5);
							continue;
						case 0:
							obj2 = obj3;
							num3 = num4;
							num5 = 0;
							goto IL_029e;
						case 6:
							flag = (byte)(0) != 0;
							goto end_IL_0037;
						case 5:
							if (reflectionCardInheritPanel._serverBags == null)
							{
								num2 = 8;
								continue;
							}
							break;
						case 8:
							{
								CultivationInheritSourceData cultivationInheritSourceData = source;
								if (cultivationInheritSourceData == null)
								{
									cultivationInheritSourceData2 = cultivationInheritSourceData;
									obj = "[CultivationInherit][Panel] 打开失败，服务器背包数据为空 SourceCount={0} CommissionScriptID={1}";
									num2 = 10;
								}
								else
								{
									cultivationInheritSourceData2 = cultivationInheritSourceData;
									obj = "[CultivationInherit][Panel] 打开失败，服务器背包数据为空 SourceCount={0} CommissionScriptID={1}";
									num2 = 11;
								}
								continue;
							}
							IL_029e:
							num6 = num5;
							num7 = num3;
							obj4 = obj2;
							num2 = 4;
							continue;
							IL_026a:
							num8 = num9;
							obj7 = obj8;
							num2 = 1;
							continue;
						}
						goto IL_02b1;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_02b1:
					try
					{
						num2 = ((num != 0) ? 20 : 10);
						object obj23 = default;
						List<CultivationInheritChessData> list2 = default;
						ETTask<bool> eTTask = default;
						object obj24 = default;
						CultivationInheritSourceData cultivationInheritSourceData11 = default;
						List<CultivationInheritChessData> list3 = default;
						object obj20 = default;
						object obj13 = default;
						int num18 = default;
						int num17 = default;
						CultivationInheritSourceData cultivationInheritSourceData6 = default;
						object obj22 = default;
						CultivationInheritSourceData cultivationInheritSourceData9 = default;
						object obj15 = default;
						int num20 = default;
						int num22 = default;
						object obj26 = default;
						int num30 = default;
						int num31 = default;
						int num32 = default;
						object obj18 = default;
						int? num27 = default;
						CultivationInheritSourceData cultivationInheritSourceData7 = default;
						object obj12 = default;
						int? num16 = default;
						object obj10 = default;
						int num13 = default;
						int num14 = default;
						int num15 = default;
						while (true)
						{
							object obj25;
							int? num29;
							object obj19;
							int? num28;
							object obj16;
							int num24;
							int num25;
							int num26;
							object obj14;
							int num19;
							int num21;
							int num23;
							switch (num2)
							{
							case 1:
								obj25 = obj23;
								num29 = list2.Count;
								goto IL_06f2;
							case 10:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_05c5;
							case 3:
							{
								object obj27 = obj24;
								List<CultivationInheritChessData> chessList3 = cultivationInheritSourceData11.ChessList;
								if (chessList3 == null)
								{
									list3 = chessList3;
									obj20 = obj27;
									num2 = 2;
								}
								else
								{
									list3 = chessList3;
									obj20 = obj27;
									num2 = 15;
								}
								continue;
							}
							case 16:
								flag = (byte)(0) != 0;
								break;
							case 13:
								obj19 = obj24;
								num28 = null;
								goto IL_077e;
							case 25:
								obj16 = obj13;
								num24 = num18;
								num25 = num17;
								num26 = cultivationInheritSourceData6.CommissionScriptID;
								goto IL_07b6;
							case 21:
							{
								object obj21 = obj22;
								List<CultivationInheritChessData> chessList2 = cultivationInheritSourceData9.ChessList;
								if (chessList2 == null)
								{
									list2 = chessList2;
									obj23 = obj21;
									num2 = 5;
								}
								else
								{
									list2 = chessList2;
									obj23 = obj21;
									num2 = 1;
								}
								continue;
							}
							case 2:
								obj19 = obj20;
								num28 = null;
								goto IL_077e;
							case 8:
								((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).EndBagSession();
								goto IL_045a;
							case 19:
								num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 24 : 6);
								continue;
							case 7:
							{
								CultivationInheritSourceData cultivationInheritSourceData12 = source;
								if (cultivationInheritSourceData12 == null)
								{
									cultivationInheritSourceData9 = cultivationInheritSourceData12;
									obj22 = "[CultivationInherit][Panel] 打开失败，Controller初始化无效 SourceCount={0} BagCount={1} CommissionScriptID={2}";
									num2 = 14;
								}
								else
								{
									cultivationInheritSourceData9 = cultivationInheritSourceData12;
									obj22 = "[CultivationInherit][Panel] 打开失败，Controller初始化无效 SourceCount={0} BagCount={1} CommissionScriptID={2}";
									num2 = 21;
								}
								continue;
							}
							case 18:
								obj14 = obj15;
								num19 = num20;
								num21 = num22;
								num23 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_072a;
							case 11:
								Log.Error((string)(ZString.Format((string)(obj26), (num30), (num31), (num32))));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							case 5:
								obj25 = obj23;
								num29 = null;
								goto IL_06f2;
							case 14:
								obj25 = obj22;
								num29 = null;
								goto IL_06f2;
							case 6:
							{
								((ETTask)(((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).CreateRemainingBagsAsync((ReflectionInheritController)(<controller>5__2)))).Coroutine();
								CultivationInheritSourceData cultivationInheritSourceData10 = source;
								if (cultivationInheritSourceData10 == null)
								{
									cultivationInheritSourceData11 = cultivationInheritSourceData10;
									obj24 = "[CultivationInherit][Panel] 打开成功 SourceCount={0} BagCount={1} CommissionScriptID={2}";
									num2 = 13;
								}
								else
								{
									cultivationInheritSourceData11 = cultivationInheritSourceData10;
									obj24 = "[CultivationInherit][Panel] 打开成功 SourceCount={0} BagCount={1} CommissionScriptID={2}";
									num2 = 3;
								}
								continue;
							}
							case 12:
								reflectionCardInheritPanel._discardOpen = (byte)(0) != 0;
								<controller>5__2 = reflectionCardInheritPanel._controller;
								((ReflectionInheritController)(reflectionCardInheritPanel._controller)).Refresh();
								eTTask = ((ETTask<bool>)(((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).CreateFirstBagAsync((ReflectionInheritScreenData)(reflectionCardInheritPanel._screen), (ReflectionInheritController)(<controller>5__2)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_05c5;
							case 9:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 24:
								if (<controller>5__2 == reflectionCardInheritPanel._controller)
								{
									num2 = 8;
									continue;
								}
								goto IL_045a;
							case 15:
								obj19 = obj20;
								num28 = list3.Count;
								goto IL_077e;
							default:
								reflectionCardInheritPanel._controller = new ReflectionInheritController(source, reflectionCardInheritPanel._serverBags, reflectionCardInheritPanel);
								num2 = (((ReflectionInheritController)(reflectionCardInheritPanel._controller)).IsValid ? 12 : 7);
								continue;
							case 22:
							{
								object obj17 = obj18;
								int? num12 = num27;
								int valueOrDefault3 = num12.GetValueOrDefault();
								int count2 = reflectionCardInheritPanel._serverBags.Count;
								CultivationInheritSourceData cultivationInheritSourceData8 = source;
								if (cultivationInheritSourceData8 == null)
								{
									cultivationInheritSourceData7 = cultivationInheritSourceData8;
									num22 = count2;
									num20 = valueOrDefault3;
									obj15 = obj17;
									num2 = 18;
								}
								else
								{
									cultivationInheritSourceData7 = cultivationInheritSourceData8;
									num22 = count2;
									num20 = valueOrDefault3;
									obj15 = obj17;
									num2 = 0;
								}
								continue;
							}
							case 4:
								obj16 = obj13;
								num24 = num18;
								num25 = num17;
								num26 = 0;
								goto IL_07b6;
							case 0:
								obj14 = obj15;
								num19 = num20;
								num21 = num22;
								num23 = cultivationInheritSourceData7.CommissionScriptID;
								goto IL_072a;
							case 23:
							{
								object obj11 = obj12;
								int? num12 = num16;
								int valueOrDefault2 = num12.GetValueOrDefault();
								int count = reflectionCardInheritPanel._serverBags.Count;
								CultivationInheritSourceData cultivationInheritSourceData5 = source;
								if (cultivationInheritSourceData5 == null)
								{
									cultivationInheritSourceData6 = cultivationInheritSourceData5;
									num17 = count;
									num18 = valueOrDefault2;
									obj13 = obj11;
									num2 = 4;
								}
								else
								{
									cultivationInheritSourceData6 = cultivationInheritSourceData5;
									num17 = count;
									num18 = valueOrDefault2;
									obj13 = obj11;
									num2 = 25;
								}
								continue;
							}
							case 17:
								{
									Log.Info((string)(ZString.Format((string)(obj10), (num13), (num14), (num15))));
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								}
								IL_045a:
								num2 = 16;
								continue;
								IL_05c5:
								num2 = 19;
								continue;
								IL_07b6:
								num15 = num26;
								num14 = num25;
								num13 = num24;
								obj10 = obj16;
								num2 = 17;
								continue;
								IL_077e:
								num16 = num28;
								obj12 = obj19;
								num2 = 23;
								continue;
								IL_072a:
								num32 = num23;
								num31 = num21;
								num30 = num19;
								obj26 = obj14;
								num2 = 11;
								continue;
								IL_06f2:
								num27 = num29;
								obj18 = obj25;
								num2 = 22;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						num2 = 7;
						object obj32 = default;
						List<CultivationInheritChessData> list4 = default;
						object obj29 = default;
						CultivationInheritSourceData cultivationInheritSourceData14 = default;
						object obj34 = default;
						int num38 = default;
						List<ReflectionBagData> list5 = default;
						object obj36 = default;
						int? num39 = default;
						Exception ex2 = default;
						object obj28 = default;
						int num33 = default;
						int num34 = default;
						while (true)
						{
							object obj33;
							int? num37;
							object obj30;
							int num36;
							int num35;
							switch (num2)
							{
							case 5:
								obj33 = obj32;
								num37 = list4.Count;
								goto IL_092c;
							case 8:
							{
								object obj31 = obj29;
								List<CultivationInheritChessData> chessList4 = cultivationInheritSourceData14.ChessList;
								if (chessList4 == null)
								{
									list4 = chessList4;
									obj32 = obj31;
									num2 = 3;
								}
								else
								{
									list4 = chessList4;
									obj32 = obj31;
									num2 = 5;
								}
								continue;
							}
							case 1:
								obj30 = obj34;
								num36 = num38;
								num35 = list5.Count;
								goto IL_0960;
							case 6:
							{
								object obj35 = obj36;
								int? num12 = num39;
								int valueOrDefault4 = num12.GetValueOrDefault();
								List<ReflectionBagData> serverBags = reflectionCardInheritPanel._serverBags;
								if (serverBags == null)
								{
									list5 = serverBags;
									num38 = valueOrDefault4;
									obj34 = obj35;
									num2 = 4;
								}
								else
								{
									list5 = serverBags;
									num38 = valueOrDefault4;
									obj34 = obj35;
									num2 = 1;
								}
								continue;
							}
							case 3:
								obj33 = obj32;
								num37 = null;
								goto IL_092c;
							case 4:
								obj30 = obj34;
								num36 = num38;
								num35 = 0;
								goto IL_0960;
							case 2:
								obj33 = obj29;
								num37 = null;
								goto IL_092c;
							default:
							{
								ex2 = ex;
								CultivationInheritSourceData cultivationInheritSourceData13 = source;
								if (cultivationInheritSourceData13 == null)
								{
									cultivationInheritSourceData14 = cultivationInheritSourceData13;
									obj29 = "[CultivationInherit][Panel] 打开流程异常 SourceCount={0} BagCount={1} Exception={2}";
									num2 = 2;
								}
								else
								{
									cultivationInheritSourceData14 = cultivationInheritSourceData13;
									obj29 = "[CultivationInherit][Panel] 打开流程异常 SourceCount={0} BagCount={1} Exception={2}";
									num2 = 8;
								}
								continue;
							}
							case 0:
								{
									Log.Error((string)(ZString.Format((string)(obj28), (num33), (num34), (Exception)(ex2))));
									flag = (byte)(0) != 0;
									break;
								}
								IL_0960:
								num34 = num35;
								num33 = num36;
								obj28 = obj30;
								num2 = 0;
								continue;
								IL_092c:
								num39 = num37;
								obj36 = obj33;
								num2 = 6;
								continue;
							}
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <OnOpenTween>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			private int <version>5__2;

			private ReflectionInheritController <controller>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 8);
					System.Action action = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (<controller>5__3 == reflectionCardInheritPanel._controller)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 5:
						{
							System.Action tweenAction = reflectionCardInheritPanel._tweenAction;
							reflectionCardInheritPanel._tweenAction = null;
							if (tweenAction == null)
							{
								action = tweenAction;
								num2 = 7;
							}
							else
							{
								action = tweenAction;
								num2 = 6;
							}
							break;
						}
						case 4:
							if (((ReflectionInheritController)(<controller>5__3)).HasAnyBagFull())
							{
								num2 = 12;
								break;
							}
							goto end_IL_0037;
						case 11:
							if (<controller>5__3 != null)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							if (<version>5__2 == reflectionCardInheritPanel._openTweenVersion)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						case 0:
							if (((UIBase)(reflectionCardInheritPanel)).ActiveSelf)
							{
								num2 = 11;
								break;
							}
							goto end_IL_0037;
						case 2:
							if (<controller>5__3 == reflectionCardInheritPanel._controller)
							{
								num2 = 5;
								break;
							}
							goto end_IL_0037;
						case 1:
							if (!reflectionCardInheritPanel.tweenClosing)
							{
								num2 = 0;
								break;
							}
							goto end_IL_0037;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						case 6:
							action();
							goto case 7;
						case 13:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != reflectionCardInheritPanel._openTweenVersion)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							break;
						case 7:
							num2 = 10;
							break;
						case 12:
							((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartInheritBagFullGuide();
							goto end_IL_0037;
						default:
							{
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30171), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
								<version>5__2 = (reflectionCardInheritPanel._openTweenVersion = ExprUtility.Add((reflectionCardInheritPanel._openTweenVersion), (1)));
								<controller>5__3 = reflectionCardInheritPanel._controller;
								eTTask = ((ETTask)(((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).<>n__0())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 14;
									break;
								}
								goto IL_0161;
							}
							IL_0161:
							num2 = 13;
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
					<controller>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<controller>5__3 = null;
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
		private struct <RebuildBagsAsync>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			public ReflectionInheritController controller;

			private <>c__DisplayClass54_0 <>8__1;

			public int targetBagID;

			private int <version>5__2;

			private CancellationTokenSource <cancellation>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0206;
					}
					int num2 = 5;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (reflectionCardInheritPanel._controller != null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 3:
							if (((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).HasLiveBagItems)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 0:
						{
							reflectionCardInheritPanel._rebuildingBags = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							<version>5__2 = (reflectionCardInheritPanel._bagStructureVersion += 1);
							CancellationTokenSource bagMatchCancellation = reflectionCardInheritPanel._bagMatchCancellation;
							reflectionCardInheritPanel._bagMatchCancellation = null;
							bagMatchCancellation?.Cancel();
							num2 = 7;
							continue;
						}
						case 2:
							if (<>8__1.controller != reflectionCardInheritPanel._controller)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						default:
							<>8__1 = new <>c__DisplayClass54_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.controller = controller;
							if (!reflectionCardInheritPanel._rebuildingBags)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						case 1:
							if (reflectionCardInheritPanel._screen != null)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 6:
							if (reflectionCardInheritPanel._screen.Session != null)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 7:
							((ReflectionInheritController)(reflectionCardInheritPanel._controller)).CancelDrag();
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).HideLongPressDetails((((byte)(0))) != 0);
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).StopBagScroll();
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).DisableBagInputs();
							<cancellation>5__3 = new CancellationTokenSource();
							reflectionCardInheritPanel._bagMatchCancellation = <cancellation>5__3;
							break;
						}
						goto IL_0206;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0206:
					try
					{
						num2 = ((num == 0) ? 1 : 6);
						YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						int pendingUnlockBagID = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								if (!((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).HasLiveBagItems)
								{
									break;
								}
								num2 = 4;
								continue;
							case 4:
								if (!(UnityEngine.Object)(reflectionCardInheritPanel.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								if (<>8__1.controller != reflectionCardInheritPanel._controller)
								{
									break;
								}
								num2 = ((yIUIAsyncMatchResult == YIUIAsyncMatchResult.Committed) ? 7 : 0);
								continue;
							case 8:
								yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (<version>5__2 != reflectionCardInheritPanel._bagStructureVersion)
								{
									break;
								}
								num2 = 5;
								continue;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ReflectionInheritBagData>)(reflectionCardInheritPanel._screen.Session.Bags), (PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(reflectionCardInheritPanel._bagItems), (Action<ReflectionInheritBagData, Item_ReflectionCardBlueBagGroup_Inherit, int>)(new Action<ReflectionInheritBagData, Item_ReflectionCardBlueBagGroup_Inherit, int>(BindBag)), (RectTransform)(reflectionCardInheritPanel._bagContent), (<cancellation>5__3.Token)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_026d;
							case 0:
								Log.Error((string)("[CultivationInherit][Panel] 背包结构重建未提交"));
								break;
							case 1:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_026d;
							case 7:
								{
									reflectionCardInheritPanel._bagIDs.Clear();
									List<ReflectionInheritBagData>.Enumerator enumerator = reflectionCardInheritPanel._screen.Session.Bags.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0455:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (!enumerator.MoveNext())
													{
														goto end_IL_0411;
													}
													num2 = 1;
													continue;
												}
												ReflectionInheritBagData current = enumerator.Current;
												reflectionCardInheritPanel._bagIDs.Add(current.BagID);
												goto IL_0455;
												continue;
												end_IL_0411:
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
											default:
												if (num < 0)
												{
													goto IL_0497;
												}
												break;
											case 1:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_0497:
											num2 = 1;
										}
									}
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 1:
											((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).PlayBagUnlockAnimation((pendingUnlockBagID));
											break;
										default:
											reflectionCardInheritPanel._readyBagCount = ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(reflectionCardInheritPanel._bagItems)).Count;
											reflectionCardInheritPanel._rebuildingBags = (byte)(0) != 0;
											((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).Render((ReflectionInheritScreenData)(reflectionCardInheritPanel._screen));
											((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).RestoreBagPosition((targetBagID));
											pendingUnlockBagID = reflectionCardInheritPanel._pendingUnlockBagID;
											reflectionCardInheritPanel._pendingUnlockBagID = -1;
											if (pendingUnlockBagID >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
									break;
								}
								IL_026d:
								num2 = 8;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						num2 = 1;
						Exception ex2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								ex2 = ex;
								if (<>8__1.controller == reflectionCardInheritPanel._controller)
								{
									goto IL_0578;
								}
								break;
							case 0:
								Log.Error((string)(ZString.Format((string)("[CultivationInherit][Panel] 背包结构重建失败 Exception={0}"), (Exception)(ex2))));
								break;
							}
							break;
							IL_0578:
							num2 = 0;
						}
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (<version>5__2 == reflectionCardInheritPanel._bagStructureVersion)
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_05d0;
							case 0:
								reflectionCardInheritPanel._rebuildingBags = (byte)(0) != 0;
								break;
							case 3:
								((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).ReleaseBagCancellation((CancellationTokenSource)(<cancellation>5__3));
								goto end_IL_05d0;
							}
							num2 = 3;
							continue;
							end_IL_05d0:
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					<cancellation>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<cancellation>5__3 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				void BindBag(ReflectionInheritBagData bag, Item_ReflectionCardBlueBagGroup_Inherit view, int index)
				{
										goto __obf_state_268_default;
					__obf_state_268_default:
						((ReflectionCardInheritPanel)(((<>c__DisplayClass54_0)(object)this).<>4__this)).BindCreatedBag((Item_ReflectionCardBlueBagGroup_Inherit)(view), (index), (ReflectionInheritController)(((<>c__DisplayClass54_0)(object)this).controller), (ReflectionInheritBagData)(bag));
						if (bag == null)
						{
							return;
						}
						goto __obf_state_268_2;
					__obf_state_268_2:
						if (bag.BagID != ((<>c__DisplayClass54_0)(object)this).<>4__this._pendingUnlockBagID)
						{
							return;
						}
						goto __obf_state_268_0;
					__obf_state_268_0:
						((Item_ReflectionCardBlueBagGroup_Inherit)(view)).PrepareBagUnlockAnimation((((byte)(1))) != 0);
						return;


				}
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
		private struct <RefreshDiscardVisibilityAsync>d__101 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).u_ComCloseTrashRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).PlayDiscardAnimation();
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).u_ComNode_DiscardInfoUIAnimationAdapter)).Play((string)("UI_Node_DiscardInfo_FoldUp"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0313;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0313;
						case 2:
							num2 = ((!((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).u_ComBtn_TrashCanYIUIButton)).gameObject)).activeSelf) ? 8 : 6);
							continue;
						case 8:
							((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).ApplyStateShowDiscard((ReflectionCardInheritPanelBase.EShowDiscard)(1));
							((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).u_ComCloseTrashRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (reflectionCardInheritPanel._discardOpen)
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).ApplyStateShowDiscard((ReflectionCardInheritPanelBase.EShowDiscard)(0));
							((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).u_ComBtn_TrashCanYIUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
							((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).u_ComCloseTrashRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							((ReflectionCardInheritPanel)(reflectionCardInheritPanel)).PlayDiscardAnimation();
							((ETTask)(((UIAnimationAdapter)(((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).u_ComNode_DiscardInfoUIAnimationAdapter)).Play((string)("UI_Node_DiscardInfo_Expand"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
							break;
						default:
							num2 = (reflectionCardInheritPanel._discardOpen ? 1 : 2);
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel)).ApplyStateShowDiscard((ReflectionCardInheritPanelBase.EShowDiscard)(1));
								break;
							}
							IL_0313:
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
		private struct <RequestNetworkAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReflectionCardInheritPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReflectionCardInheritPanel reflectionCardInheritPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					object obj3 = default;
					int num6 = default;
					ETTask<List<ReflectionBagData>> eTTask = default;
					List<ReflectionBagData> list = default;
					object obj = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						object obj2;
						int num5;
						int num7;
						switch (num2)
						{
						case 0:
							obj2 = obj3;
							num5 = num6;
							num7 = 0;
							goto IL_019b;
						case 1:
							eTTask = (ETTask<List<ReflectionBagData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						case 3:
						{
							List<ReflectionBagData> serverBags = ((ETTask<List<ReflectionBagData>>)(eTTask)).GetResult();
							reflectionCardInheritPanel._serverBags = serverBags;
							bool flag = reflectionCardInheritPanel._serverBags != null;
							List<ReflectionBagData> serverBags2 = reflectionCardInheritPanel._serverBags;
							if (serverBags2 == null)
							{
								list = serverBags2;
								num6 = (flag ? 1 : 0);
								obj3 = "[CultivationInherit][Panel] 背包数据请求结束 Success={0} BagCount={1}";
								num2 = 0;
							}
							else
							{
								list = serverBags2;
								num6 = (flag ? 1 : 0);
								obj3 = "[CultivationInherit][Panel] 背包数据请求结束 Success={0} BagCount={1}";
								num2 = 6;
							}
							continue;
						}
						case 6:
							obj2 = obj3;
							num5 = num6;
							num7 = list.Count;
							goto IL_019b;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							Log.Info((string)("[CultivationInherit][Panel] 开始请求背包数据"));
							eTTask = ((ETTask<List<ReflectionBagData>>)(ReflectionCardInheritService.LoadBagsAsync())).GetAwaiter();
							if (!((ETTask<List<ReflectionBagData>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_005f;
						case 4:
							{
								Log.Info((string)(ZString.Format((string)(obj), (((byte)num3)) != 0, (num4))));
								break;
							}
							IL_005f:
							num2 = 3;
							continue;
							IL_019b:
							num4 = num7;
							num3 = num5;
							obj = obj2;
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

		private ReflectionInheritController _controller;

		private ReflectionInheritScreenData _screen;

		private List<ReflectionBagData> _serverBags;

		private PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit> _bagItems;

		private ScrollRect _bagScrollRect;

		private RectTransform _bagContent;

		private readonly List<int> _bagIDs = new List<int>();

		private CancellationTokenSource _bagMatchCancellation;

		private int _bagStructureVersion;

		private bool _rebuildingBags;

		private int _pendingUnlockBagID = -1;

		private int _readyBagCount;

		private int _openTweenVersion;

		private YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record> _candidates;

		private YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard> _discard;

		private readonly HashSet<IReflectionInheritCardView> _visibleRecords = new HashSet<IReflectionInheritCardView>();

		private Item_ExpCard_Record _dragCard;

		private string _dragEntryID;

		private bool _discardOpen;

		private bool _rendering;

		private readonly Vector3[] _dragCardCorners = new Vector3[4];

		private bool _detailsShowing;

		private Transform _closeDetailsHomeParent;

		private int _closeDetailsHomeIndex;

		private Transform _closeDetailsHost;

		private const int Play_ui_system_card_record_enter = 30171;

		private const int Play_ui_common_cancel = 30009;

		private const int Play_ui_system_common_confirm = 30008;

		private System.Action _tweenAction;

		private YIUIAsyncObjectPoolManager _bagPoolManager;

		private string InheritDescription = "心得卡继承tip描述";

		private bool HasLiveBagItems
		{
			get
			{
								goto __obf_state_269_default;
				__obf_state_269_1:
					return (((YIUIAsyncObjectPoolManager)(_bagPoolManager)).IsDisposed ? 1 : 0) == 0;
				__obf_state_269_default:
					if (_bagItems != null)
					{
						goto __obf_state_269_2;
					}
					goto IL_002e;
				__obf_state_269_2:
					if (_bagPoolManager != null)
					{
						goto __obf_state_269_1;
					}
					goto IL_002e;
				__obf_state_269_0:
					{
						return (byte)(0) != 0;
					}
				IL_002e:
					goto __obf_state_269_0;


			}
		}

		protected override void Initialize()
		{
			((UIBase)(this)).Initialize();
			_bagPoolManager = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr;
			_bagItems = ((YIUIAsyncObjectPoolManager)(_bagPoolManager)).CreateCollection<Item_ReflectionCardBlueBagGroup_Inherit>((UIBase)(this));
			_bagScrollRect = ((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter)).GetComponent<ScrollRect>();
			_bagContent = ((ScrollRect)(_bagScrollRect)).content;
			_candidates = new YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>(((ReflectionCardInheritPanelBase)(this)).u_ComLoopScrollVerticalGroup, RenderCandidate);
			_discard = new YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>(((ReflectionCardInheritPanelBase)(this)).u_ComSv_DiscardLoopHorizontalScrollRect, RenderDiscard);
			((YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>)(_candidates)).AddItemReleaseListener((YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>.ListItemRelease)(new YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>.ListItemRelease(ReleaseCandidateRecord)));
			((YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>)(_discard)).AddItemReleaseListener((YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>.ListItemRelease)(new YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>.ListItemRelease(ReleaseDiscardRecord)));
			((Btn_Common_Big)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Confirm)).SetBtnAction((UnityAction)(new UnityAction(OnCompleteClicked)));
			((Btn_Common_Big)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Confirm)).SetBtnAudio((ExprUtility.Multiply((-1048512837), (-636274648))));
			((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_GiveUp)).SetBtnAction((UnityAction)(new UnityAction(OnEventClickGiveupBtnAction)));
			((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_GiveUp)).SetBtnAudio((ExprUtility.Xor((-440005752), (-439997305))));
			((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Refresh)).SetBtnAction((UnityAction)(new UnityAction(OnEventClickResetBtnAction)));
			((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Refresh)).SetBtnAudio((ExprUtility.Xor((-380937662), (-380948613))));
			((UnityEngine.Events.UnityEvent)(((Button)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ToggleDiscard)));
			((UnityEngine.Events.UnityEvent)(((Button)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickCloseDetailsBtnAction)));
			((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(WatchCloseDetailsHost)));
			((CScrollViewOneCenter)(((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter)).scrollCallback += (Action<int, RectTransform>)(new Action<int, RectTransform>(OnBagScrolled));
			((UnityEngine.Events.UnityEvent)(((Button)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_HelpUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickDesBtnAction)));
			((CEdgeDetect)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect)).OnEnterArea += (System.Action)(new System.Action(OnEnterPublicArea));
			((CEdgeDetect)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect)).OnExitArea += (System.Action)(new System.Action(OnExitPublicArea));
			((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect)).gameObject)).SetActive((((byte)(0))) != 0);
			((Panel_Back)(((ReflectionCardInheritPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)((System.Action)(() =>
			{
				((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
			})));
			_dragCard = ((ReflectionCardInheritPanelBase)(this)).u_UIItem_ExpCard_Record;
			((UIBase)(_dragCard)).SetActive((((byte)(0))) != 0);
			((ReflectionCardInheritPanel)(this)).InitDragTip();
			((ReflectionCardInheritPanel)(this)).SetStaticTexts();
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExpCard_Record.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExpCard_Record_Slot.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ReflectionCardBlueBagGroup_Inherit.prefab");
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__34))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__35))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__36))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__37))]
		public unsafe ETTask<bool> OnOpen(CultivationInheritSourceData source, System.Action action)
		{
			<OnOpen>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.source = source;
			obj.action = action;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__38))]
		public unsafe ETTask<bool> OnOpen(CultivationInheritSourceData source)
		{
			<OnOpen>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.source = source;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
						goto __obf_state_270_default;
			__obf_state_270_3:
				if (_readyBagCount > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_270_2;
				}
				return;
			__obf_state_270_default:
				if (_controller != null)
				{
					goto __obf_state_270_3;
				}
				return;
			__obf_state_270_2:
				if (_screen != null)
				{
					goto __obf_state_270_1;
				}
				return;
			__obf_state_270_1:
				((ReflectionCardInheritPanel)(this)).RestoreBagPosition((-1));
				((ReflectionCardInheritPanel)(this)).Render((ReflectionInheritScreenData)(_screen));
				((ReflectionCardInheritPanel)(this)).RefreshDiscardVisibility();
				return;


		}

		protected override void OnDisable()
		{
			int num = 3;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((ReflectionInheritController)(reflectionInheritController)).CancelDrag();
					goto case 0;
				case 1:
					_openTweenVersion += 1;
					((ReflectionCardInheritPanel)(this)).StopBagScroll();
					((ReflectionCardInheritPanel)(this)).DisableBagInputs();
					((ReflectionCardInheritPanel)(this)).HideLongPressDetails((((byte)(0))) != 0);
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 0;
				}
				else
				{
					reflectionInheritController = controller;
					num = 2;
				}
			}
		}

		protected override void OnClose()
		{
			((BaseWindow)(this)).OnClose();
			((ReflectionCardInheritPanel)(this)).HideLongPressDetails((((byte)(1))) != 0);
			((ReflectionCardInheritPanel)(this)).EndBagSession();
			_tweenAction = null;
		}

		protected override void OnDestroy()
		{
			int num = 0;
			Btn_Common_Big btn_Common_Big2 = default;
			Btn_Common_Mid btn_Common_Mid3 = default;
			object obj = default;
			object obj4 = default;
			YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard> yIUILoopScroll = default;
			YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record> yIUILoopScroll2 = default;
			Btn_Common_Mid btn_Common_Mid = default;
			while (true)
			{
				switch (num)
				{
				default:
					((ReflectionCardInheritPanel)(this)).EndBagSession();
					if ((UnityEngine.Object)(_closeDetailsHomeParent) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_003e;
				case 1:
					if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_003e;
				case 3:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton)).gameObject));
					goto IL_003e;
				case 2:
					{
						_closeDetailsHomeParent = null;
						_closeDetailsHost = null;
						List<IReflectionInheritCardView>.Enumerator enumerator = new List<IReflectionInheritCardView>(_visibleRecords).GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e0:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c3;
										}
										num = 1;
										continue;
									}
									((IReflectionInheritCardView)(enumerator.Current)).Release();
									goto IL_00e0;
									continue;
									end_IL_00c3:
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
						num = 17;
						while (true)
						{
							object obj2;
							object obj3;
							switch (num)
							{
							case 19:
								((CEdgeDetect)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect)).OnEnterArea -= (System.Action)(new System.Action(OnEnterPublicArea));
								((CEdgeDetect)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect)).OnExitArea -= (System.Action)(new System.Action(OnExitPublicArea));
								goto IL_02f6;
							case 15:
								obj2 = null;
								goto IL_058e;
							case 1:
								obj3 = null;
								goto IL_0567;
							case 14:
								((UnityEngine.Events.UnityEvent)(((Button)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanYIUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(ToggleDiscard)));
								goto IL_04f1;
							case 11:
								((Btn_Common_Big)(btn_Common_Big2)).RemoveBtnAction((UnityAction)(new UnityAction(OnCompleteClicked)));
								goto case 6;
							case 5:
								((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Refresh)).RemoveBtnAction((UnityAction)(new UnityAction(OnEventClickResetBtnAction)));
								goto IL_03ff;
							case 7:
								obj3 = ((Btn_Common_MidBase)(btn_Common_Mid3)).u_ComClickUIButton;
								goto IL_0567;
							case 21:
								if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
								{
									num = 5;
									continue;
								}
								goto IL_03ff;
							case 16:
							{
								Btn_Common_Mid btn_Common_Mid4 = ((ReflectionCardInheritPanelBase)(this)).u_UIBtn_GiveUp;
								if (btn_Common_Mid4 == null)
								{
									btn_Common_Mid3 = btn_Common_Mid4;
									num = 1;
								}
								else
								{
									btn_Common_Mid3 = btn_Common_Mid4;
									num = 7;
								}
								continue;
							}
							case 18:
								if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_HelpUIButton) != (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								goto IL_040a;
							case 24:
								if ((UnityEngine.Object)(obj4) != (UnityEngine.Object)(null))
								{
									num = 10;
									continue;
								}
								goto IL_038b;
							case 26:
							{
								YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard> discard = _discard;
								if (discard == null)
								{
									yIUILoopScroll = discard;
									num = 20;
								}
								else
								{
									yIUILoopScroll = discard;
									num = 25;
								}
								continue;
							}
							case 10:
								((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_GiveUp)).RemoveBtnAction((UnityAction)(new UnityAction(OnEventClickGiveupBtnAction)));
								goto IL_038b;
							case 9:
								((CScrollViewOneCenter)(((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter)).scrollCallback -= (Action<int, RectTransform>)(new Action<int, RectTransform>(OnBagScrolled));
								goto IL_0396;
							case 8:
								num = 26;
								continue;
							case 6:
								num = 16;
								continue;
							case 20:
								num = 18;
								continue;
							case 4:
								if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect) != (UnityEngine.Object)(null))
								{
									num = 19;
									continue;
								}
								goto IL_02f6;
							case 0:
								if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter) != (UnityEngine.Object)(null))
								{
									num = 9;
									continue;
								}
								goto IL_0396;
							case 12:
							{
								Btn_Common_Big btn_Common_Big = ((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Confirm;
								if (btn_Common_Big == null)
								{
									btn_Common_Big2 = btn_Common_Big;
									num = 6;
								}
								else
								{
									btn_Common_Big2 = btn_Common_Big;
									num = 11;
								}
								continue;
							}
							case 27:
								((YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>)(yIUILoopScroll2)).AddItemReleaseListener((YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>.ListItemRelease)(null));
								goto case 8;
							case 23:
								if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanYIUIButton) != (UnityEngine.Object)(null))
								{
									num = 14;
									continue;
								}
								goto IL_04f1;
							case 13:
							{
								Btn_Common_Mid btn_Common_Mid2 = ((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Refresh;
								if (btn_Common_Mid2 == null)
								{
									btn_Common_Mid = btn_Common_Mid2;
									num = 15;
								}
								else
								{
									btn_Common_Mid = btn_Common_Mid2;
									num = 2;
								}
								continue;
							}
							case 25:
								((YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>)(yIUILoopScroll)).AddItemReleaseListener((YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>.ListItemRelease)(null));
								goto case 20;
							case 2:
								obj2 = ((Btn_Common_MidBase)(btn_Common_Mid)).u_ComClickUIButton;
								goto IL_058e;
							case 3:
								((UnityEventBase)(((Button)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_HelpUIButton)).onClick)).RemoveAllListeners();
								goto IL_040a;
							case 22:
								{
									((UIBase)(this)).OnDestroy();
									return;
								}
								IL_02f6:
								num = 22;
								continue;
								IL_03ff:
								num = 23;
								continue;
								IL_0396:
								num = 4;
								continue;
								IL_04f1:
								num = 0;
								continue;
								IL_0567:
								obj4 = obj3;
								num = 24;
								continue;
								IL_038b:
								num = 13;
								continue;
								IL_040a:
								num = 12;
								continue;
								IL_058e:
								obj = obj2;
								num = 21;
								continue;
							}
							((HashSet<IReflectionInheritCardView>)(_visibleRecords)).Clear();
							YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record> candidates = _candidates;
							if (candidates == null)
							{
								yIUILoopScroll2 = candidates;
								num = 8;
							}
							else
							{
								yIUILoopScroll2 = candidates;
								num = 27;
							}
						}
					}
					IL_003e:
					num = 2;
					break;
				}
			}
		}

		private void RestoreBagPosition(int targetBagID = -1)
		{
			int num = 0;
			int num6 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(_bagItems)).Count == 0)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (!((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
					{
						return;
					}
					num = 2;
					break;
				case 1:
				{
					CScrollViewOneCenter cScrollViewOneCenter = ((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter;
					float smoothTime = cScrollViewOneCenter.smoothTime;
					bool rendering = _rendering;
					_rendering = (byte)(1) != 0;
					try
					{
						num = 1;
						while (true)
						{
							int num3;
							switch (num)
							{
							case 4:
							{
								int item = num6;
								num5 = _bagIDs.IndexOf(item);
								if (num5 < 0)
								{
									num = 2;
									continue;
								}
								goto IL_0110;
							}
							case 6:
								num = ((num4 >= num5) ? 0 : 8);
								continue;
							case 2:
								num5 = 0;
								goto IL_0110;
							case 8:
								((CScrollViewOneCenter)(cScrollViewOneCenter)).ScrollToNext();
								num4 = ExprUtility.Add((num4), (1));
								goto IL_0124;
							case 3:
								if (num2 <= num5)
								{
									return;
								}
								num = 5;
								continue;
							case 7:
								num3 = _screen.CurrentBagID;
								break;
							case 0:
								num2 = ((CScrollViewOneCenter)(cScrollViewOneCenter)).CurCenterChildIndex;
								goto IL_00d3;
							case 9:
								num4 = ((CScrollViewOneCenter)(cScrollViewOneCenter)).CurCenterChildIndex;
								goto IL_0124;
							default:
								((ReflectionCardInheritPanel)(this)).StopBagScroll();
								Canvas.ForceUpdateCanvases();
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(_bagContent));
								cScrollViewOneCenter.smoothTime = 1913848805;
								((CScrollViewOneCenter)(cScrollViewOneCenter)).ManualStart();
								if (targetBagID < 0)
								{
									num = 7;
									continue;
								}
								num3 = targetBagID;
								break;
							case 5:
								{
									((CScrollViewOneCenter)(cScrollViewOneCenter)).ScrollToPrev();
									num2 = ExprUtility.Subtract((num2), (1));
									goto IL_00d3;
								}
								IL_00d3:
								num = 3;
								continue;
								IL_0110:
								num = 9;
								continue;
								IL_0124:
								num = 6;
								continue;
							}
							num6 = num3;
							num = 4;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							cScrollViewOneCenter.smoothTime = smoothTime;
							_rendering = rendering;
							break;
						}
					}
				}
				}
			}
		}

		private void StopBagScroll()
		{
						goto __obf_state_271_default;
			__obf_state_271_3:
				if ((UnityEngine.Object)(_bagContent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_271_1;
				}
				return;
			__obf_state_271_1:
				((UnityEngine.Component)(_bagContent)).DOKill((((byte)(0))) != 0);
				return;
			__obf_state_271_0:
				((ScrollRect)(_bagScrollRect)).StopMovement();
				goto IL_003b;
			__obf_state_271_default:
				{
					if ((UnityEngine.Object)(_bagScrollRect) != (UnityEngine.Object)(null))
					{
						goto __obf_state_271_0;
					}
					goto IL_003b;
				}
			IL_003b:
				goto __obf_state_271_3;


		}

		private unsafe void DisableBagInputs()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
					{
						goto IL_0030;
					}
					break;
				case 1:
				{
					using (IEnumerator<Item_ReflectionCardBlueBagGroup_Inherit> enumerator = _bagItems.GetEnumerator())
					{
						while (true)
						{
							IL_008d:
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
									goto end_IL_004c;
								}
								((Item_ReflectionCardBlueBagGroup_Inherit)(enumerator.Current)).SetInputEnabled((((byte)(0))) != 0);
								goto IL_008d;
								continue;
								end_IL_004c:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0030:
				num = 1;
			}
			switch (0)
			{
			default:
			{
				HashSet<IReflectionInheritCardView>.Enumerator enumerator2 = _visibleRecords.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00e3:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (((HashSet<IReflectionInheritCardView>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_00d3;
							}
							((IReflectionInheritCardView)(((HashSet<IReflectionInheritCardView>.Enumerator*)((nint)(&enumerator2)))->Current)).SetInputEnabled((((byte)(0))) != 0);
							goto IL_00e3;
							continue;
							end_IL_00d3:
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
				num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComReflectionCardInheritPanelCanvasGroup) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 0:
						((CanvasGroup)(((ReflectionCardInheritPanelBase)(this)).u_ComReflectionCardInheritPanelCanvasGroup)).interactable = (((byte)(0))) != 0;
						return;
					}
					num = 0;
				}
			}
			}
		}

		private void EndBagSession()
		{
			switch (0)
			{
			default:
			{
				ReflectionInheritController controller = _controller;
				CancellationTokenSource bagMatchCancellation = _bagMatchCancellation;
				_controller = null;
				_bagMatchCancellation = null;
				_readyBagCount = 0;
				_bagStructureVersion = ExprUtility.Add((_bagStructureVersion), (1));
				_rebuildingBags = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_pendingUnlockBagID = -1;
				_openTweenVersion = ExprUtility.Add((_openTweenVersion), (1));
				_screen = null;
				_bagIDs.Clear();
				try
				{
					int num;
					if (controller != null)
					{
						num = 0;
						goto IL_00c8;
					}
					goto IL_00dd;
					IL_00dd:
					num = 1;
					goto IL_00c8;
					IL_00c8:
					switch (num)
					{
					case 1:
						((ReflectionCardInheritPanel)(this)).StopBagScroll();
						((ReflectionCardInheritPanel)(this)).ReleaseBagBindings();
						((ReflectionCardInheritPanel)(this)).DisableBagInputs();
						return;
					}
					((ReflectionInheritController)(controller)).Dispose();
					goto IL_00dd;
				}
				finally
				{
					bagMatchCancellation?.Cancel();
				}
			}
			}
		}

		private void ReleaseBagBindings()
		{
			int num = 0;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
					{
						return;
					}
					break;
				case 1:
				{
					using IEnumerator<Item_ReflectionCardBlueBagGroup_Inherit> enumerator = _bagItems.GetEnumerator();
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								Item_ReflectionCardBlueBagGroup_Inherit current = enumerator.Current;
								if (current == null)
								{
									item_ReflectionCardBlueBagGroup_Inherit = current;
									num = 2;
								}
								else
								{
									item_ReflectionCardBlueBagGroup_Inherit = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit)).OnRelease();
								break;
							case 2:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		public void Render(ReflectionInheritScreenData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (_controller == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					_screen = data;
					bool rendering = _rendering;
					_rendering = (byte)(1) != 0;
					try
					{
						object obj = data?.Session;
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								Log.Error((string)("[CultivationInherit][Render] 渲染数据或会话为空"));
								return;
							default:
								num = ((obj == null) ? 2 : 1);
								break;
							case 1:
								((ReflectionCardInheritPanel)(this)).RenderBackBtn();
								((ReflectionCardInheritPanel)(this)).RenderBags((ReflectionInheritScreenData)(data));
								((ReflectionCardInheritPanel)(this)).RenderLists((ReflectionInheritScreenData)(data));
								((ReflectionCardInheritPanel)(this)).RefreshPager((ReflectionInheritScreenData)(data));
								((ReflectionCardInheritPanel)(this)).RefreshSummaryTexts((ReflectionInheritScreenData)(data));
								((ReflectionCardInheritPanel)(this)).RefreshConfirmState((ReflectionInheritScreenData)(data));
								return;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							_rendering = rendering;
							break;
						}
					}
				}
				}
			}
		}

		private void RenderBackBtn()
		{
			((UIBase)(((ReflectionCardInheritPanelBase)(this)).u_UIPanel_Back)).SetActive(((((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsGuideCompleted((2200001)) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RenderBags(ReflectionInheritScreenData data)
		{
			int num = 8;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit2 = default;
			ReflectionInheritBagData reflectionInheritBagData2 = default;
			int num3 = default;
			ReflectionInheritController reflectionInheritController2 = default;
			int num5 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit4 = default;
			ReflectionInheritBagData reflectionInheritBagData5 = default;
			int num7 = default;
			ReflectionInheritController reflectionInheritController4 = default;
			int num8 = default;
			ReflectionInheritBagData reflectionInheritBagData3 = default;
			while (true)
			{
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit;
				ReflectionInheritBagData reflectionInheritBagData;
				int num2;
				ReflectionInheritController reflectionInheritController;
				int num4;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit3;
				ReflectionInheritBagData reflectionInheritBagData4;
				int num6;
				ReflectionInheritController reflectionInheritController3;
				switch (num)
				{
				case 6:
					if (!((ReflectionCardInheritPanel)(this)).HasSameBagStructure((IReadOnlyList<ReflectionInheritBagData>)(data.Session.Bags)))
					{
						goto IL_0178;
					}
					num = 10;
					continue;
				case 0:
					item_ReflectionCardBlueBagGroup_Inherit = item_ReflectionCardBlueBagGroup_Inherit2;
					reflectionInheritBagData = reflectionInheritBagData2;
					num2 = num3;
					reflectionInheritController = reflectionInheritController2;
					num4 = 0;
					break;
				case 11:
					if (_rebuildingBags)
					{
						return;
					}
					num = 4;
					continue;
				case 10:
					num5 = 0;
					goto IL_00e2;
				case 7:
					item_ReflectionCardBlueBagGroup_Inherit3 = item_ReflectionCardBlueBagGroup_Inherit2;
					reflectionInheritBagData4 = reflectionInheritBagData2;
					num6 = num3;
					reflectionInheritController3 = reflectionInheritController2;
					if (((UIBase)(this)).ActiveSelf)
					{
						reflectionInheritController2 = reflectionInheritController3;
						num3 = num6;
						reflectionInheritBagData2 = reflectionInheritBagData4;
						item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit3;
						num = 12;
						continue;
					}
					goto IL_0241;
				case 1:
					((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit4)).Render((ReflectionInheritBagData)(reflectionInheritBagData5), (num7), (ReflectionInheritController)(reflectionInheritController4), (((byte)num8)) != 0);
					num5 += 1;
					goto IL_00e2;
				case 2:
					reflectionInheritBagData3 = data.Session.Bags[num5];
					item_ReflectionCardBlueBagGroup_Inherit3 = ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(_bagItems))[(num5)];
					reflectionInheritBagData4 = reflectionInheritBagData3;
					num6 = num5;
					reflectionInheritController3 = _controller;
					if (num5 < _readyBagCount)
					{
						reflectionInheritController2 = reflectionInheritController3;
						num3 = num6;
						reflectionInheritBagData2 = reflectionInheritBagData4;
						item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit3;
						num = 7;
						continue;
					}
					goto IL_0241;
				case 12:
					item_ReflectionCardBlueBagGroup_Inherit3 = item_ReflectionCardBlueBagGroup_Inherit2;
					reflectionInheritBagData4 = reflectionInheritBagData2;
					num6 = num3;
					reflectionInheritController3 = reflectionInheritController2;
					if (!data.Busy)
					{
						reflectionInheritController2 = reflectionInheritController3;
						num3 = num6;
						reflectionInheritBagData2 = reflectionInheritBagData4;
						item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit3;
						num = 9;
						continue;
					}
					goto IL_0241;
				case 4:
					if (((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(_bagItems)).Count <= data.Session.Bags.Count)
					{
						num = 6;
						continue;
					}
					goto IL_0178;
				case 5:
					((ETTask)(((ReflectionCardInheritPanel)(this)).RebuildBagsAsync((ReflectionInheritController)(_controller), (data.CurrentBagID)))).Coroutine();
					return;
				default:
					if (_readyBagCount == 0)
					{
						return;
					}
					num = 11;
					continue;
				case 3:
					if (num5 < ((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(_bagItems)).Count)
					{
						num = 2;
						continue;
					}
					return;
				case 9:
					{
						item_ReflectionCardBlueBagGroup_Inherit = item_ReflectionCardBlueBagGroup_Inherit2;
						reflectionInheritBagData = reflectionInheritBagData2;
						num2 = num3;
						reflectionInheritController = reflectionInheritController2;
						num4 = ((reflectionInheritBagData3.BagID == data.CurrentBagID) ? 1 : 0);
						break;
					}
					IL_00e2:
					num = 3;
					continue;
					IL_0178:
					num = 5;
					continue;
					IL_0241:
					reflectionInheritController2 = reflectionInheritController3;
					num3 = num6;
					reflectionInheritBagData2 = reflectionInheritBagData4;
					item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit3;
					num = 0;
					continue;
				}
				num8 = num4;
				reflectionInheritController4 = reflectionInheritController;
				num7 = num2;
				reflectionInheritBagData5 = reflectionInheritBagData;
				item_ReflectionCardBlueBagGroup_Inherit4 = item_ReflectionCardBlueBagGroup_Inherit;
				num = 1;
			}
		}

		private bool HasSameBagStructure(IReadOnlyList<ReflectionInheritBagData> bags)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_bagIDs.Count == bags.Count) ? 5 : 0);
					break;
				case 5:
					num2 = 0;
					goto IL_007c;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((_bagIDs[num2] != bags[num2].BagID) ? 2 : 4);
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007c;
				case 7:
					num = ((num2 >= bags.Count) ? 3 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_007c:
					num = 7;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CreateFirstBagAsync>d__52))]
		private unsafe ETTask<bool> CreateFirstBagAsync(ReflectionInheritScreenData data, ReflectionInheritController controller)
		{
			<CreateFirstBagAsync>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.controller = controller;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CreateRemainingBagsAsync>d__53))]
		private unsafe ETTask CreateRemainingBagsAsync(ReflectionInheritController controller)
		{
			<CreateRemainingBagsAsync>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.controller = controller;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RebuildBagsAsync>d__54))]
		private unsafe ETTask RebuildBagsAsync(ReflectionInheritController controller, int targetBagID)
		{
			<RebuildBagsAsync>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.controller = controller;
			obj.targetBagID = targetBagID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BindCreatedBag(Item_ReflectionCardBlueBagGroup_Inherit view, int index, ReflectionInheritController controller, ReflectionInheritBagData bag = null)
		{
			int num = 2;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			object obj = default;
			Vector3 vector3 = default;
			RectTransform rectTransform3 = default;
			RectTransform rectTransform = default;
			Vector3 vector = default;
			float num2 = default;
			ReflectionInheritBagData reflectionInheritBagData2 = default;
			while (true)
			{
				ReflectionInheritBagData reflectionInheritBagData3;
				GameObject gameObject2;
				string text;
				RectTransform rectTransform2;
				Vector3 vector2;
				float num3;
				switch (num)
				{
				case 6:
					reflectionInheritBagData3 = _screen.Session.Bags[index];
					goto IL_016e;
				default:
				{
					GameObject ownerGameObject = view.OwnerGameObject;
					if (index != 0)
					{
						gameObject3 = ownerGameObject;
						num = 3;
					}
					else
					{
						gameObject3 = ownerGameObject;
						num = 7;
					}
					break;
				}
				case 7:
					gameObject2 = gameObject3;
					text = "Item_ReflectionCardBlueBagGroup_Inherit";
					goto IL_0131;
				case 5:
				{
					((UnityEngine.Object)(gameObject)).name = (string)(obj);
					((Transform)(view.OwnerRectTransform)).SetSiblingIndex((index));
					RectTransform ownerRectTransform = view.OwnerRectTransform;
					Vector3 vector4 = Vector3.one;
					if (index != 0)
					{
						vector3 = vector4;
						rectTransform3 = ownerRectTransform;
						num = 0;
					}
					else
					{
						vector3 = vector4;
						rectTransform3 = ownerRectTransform;
						num = 4;
					}
					break;
				}
				case 0:
					rectTransform2 = rectTransform3;
					vector2 = vector3;
					num3 = ((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter.otherScale;
					goto IL_015d;
				case 4:
					rectTransform2 = rectTransform3;
					vector2 = vector3;
					num3 = 1908845755;
					goto IL_015d;
				case 3:
					gameObject2 = gameObject3;
					text = ZString.Format((string)("Item_ReflectionCardBlueBagGroup_Inherit_{0}"), (index));
					goto IL_0131;
				case 8:
					((Transform)(rectTransform)).localScale = ((vector) * (num2));
					if (bag == null)
					{
						num = 6;
						break;
					}
					reflectionInheritBagData3 = bag;
					goto IL_016e;
				case 1:
					{
						ReflectionInheritBagData reflectionInheritBagData = reflectionInheritBagData2;
						((Item_ReflectionCardBlueBagGroup_Inherit)(view)).Render((ReflectionInheritBagData)(reflectionInheritBagData), (index), (ReflectionInheritController)(controller), (((byte)(0))) != 0);
						return;
					}
					IL_0131:
					obj = text;
					gameObject = gameObject2;
					num = 5;
					break;
					IL_015d:
					num2 = num3;
					vector = vector2;
					rectTransform = rectTransform2;
					num = 8;
					break;
					IL_016e:
					reflectionInheritBagData2 = reflectionInheritBagData3;
					num = 1;
					break;
				}
			}
		}

		private bool IsBagCreationCurrent(ReflectionInheritController controller, CancellationTokenSource cancellation)
		{
						goto __obf_state_272_default;
			__obf_state_272_0:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_272_5;
				}
				goto IL_0086;
			__obf_state_272_2:
				if (!cancellation.IsCancellationRequested)
				{
					goto __obf_state_272_4;
				}
				goto IL_0086;
			__obf_state_272_5:
				return (UnityEngine.Object)(_bagContent) != (UnityEngine.Object)(null);
			__obf_state_272_default:
				if (((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
				{
					goto __obf_state_272_2;
				}
				goto IL_0086;
			__obf_state_272_4:
				if (controller == _controller)
				{
					goto __obf_state_272_0;
				}
				goto IL_0086;
			__obf_state_272_3:
				{
					return (byte)(0) != 0;
				}
			IL_0086:
				goto __obf_state_272_3;


		}

		private void ReleaseBagCancellation(CancellationTokenSource cancellation)
		{
						goto __obf_state_273_default;
			__obf_state_273_0:
				_bagMatchCancellation = null;
				goto IL_002a;
			__obf_state_273_default:
				if (cancellation == _bagMatchCancellation)
				{
					goto __obf_state_273_0;
				}
				goto IL_002a;
			__obf_state_273_2:
				{
					cancellation.Dispose();
					return;
				}
			IL_002a:
				goto __obf_state_273_2;


		}

		internal void PrepareBagUnlockAnimation(int bagID)
		{
			int num = 3;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit2)).PrepareBagUnlockAnimation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
				{
					Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = ((ReflectionCardInheritPanel)(this)).FindBagView((bagID));
					if (item_ReflectionCardBlueBagGroup_Inherit == null)
					{
						item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit;
						num = 2;
					}
					else
					{
						item_ReflectionCardBlueBagGroup_Inherit2 = item_ReflectionCardBlueBagGroup_Inherit;
						num = 0;
					}
					break;
				}
				case 1:
					if (!tweenClosing)
					{
						num = 4;
						break;
					}
					return;
				default:
					_pendingUnlockBagID = bagID;
					if (((UIBase)(this)).ActiveSelf)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					return;
				}
			}
		}

		public void PlayBagUnlockAnimation(int bagID)
		{
			int num = 4;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!tweenClosing)
					{
						num = 6;
						break;
					}
					goto IL_0050;
				case 6:
					if (!((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit)).IsUnlocked)
					{
						goto IL_0050;
					}
					num = 5;
					break;
				default:
					num = (_rebuildingBags ? 0 : 3);
					break;
				case 3:
					_pendingUnlockBagID = -1;
					item_ReflectionCardBlueBagGroup_Inherit = ((ReflectionCardInheritPanel)(this)).FindBagView((bagID));
					if (item_ReflectionCardBlueBagGroup_Inherit != null)
					{
						num = 2;
						break;
					}
					return;
				case 7:
					((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit)).ResetBagUnlockPresentation();
					return;
				case 2:
					if (((UIBase)(this)).ActiveSelf)
					{
						num = 1;
						break;
					}
					goto IL_0050;
				case 0:
					_pendingUnlockBagID = bagID;
					return;
				case 5:
					{
						((ETTask)(((Item_ReflectionCardBlueBagGroup_Inherit)(item_ReflectionCardBlueBagGroup_Inherit)).PlayBagUnlockAnimationAsync((bagID)))).Coroutine();
						return;
					}
					IL_0050:
					num = 7;
					break;
				}
			}
		}

		private Item_ReflectionCardBlueBagGroup_Inherit FindBagView(int bagID)
		{
			int num = 0;
			Item_ReflectionCardBlueBagGroup_Inherit current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
					{
						return null;
					}
					break;
				case 1:
				{
					using (IEnumerator<Item_ReflectionCardBlueBagGroup_Inherit> enumerator = _bagItems.GetEnumerator())
					{
						while (true)
						{
							IL_0088:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_004b;
									}
									num = 2;
									continue;
								case 1:
									return current;
								}
								current = enumerator.Current;
								if (((Item_ReflectionCardBlueBagGroup_Inherit)(current)).BagID == bagID)
								{
									num = 1;
									continue;
								}
								goto IL_0088;
								continue;
								end_IL_004b:
								break;
							}
							break;
						}
					}
					return null;
				}
				}
				num = 1;
			}
		}

		private void RenderLists(ReflectionInheritScreenData data)
		{
			int num = 5;
			ReflectionCardInheritPanel reflectionCardInheritPanel = default;
			ReflectionCardInheritPanel reflectionCardInheritPanel2 = default;
			int num2 = default;
			while (true)
			{
				ReflectionCardInheritPanel reflectionCardInheritPanel3;
				int num3;
				switch (num)
				{
				case 1:
					reflectionCardInheritPanel3 = reflectionCardInheritPanel;
					num3 = 0;
					goto IL_0166;
				case 3:
					reflectionCardInheritPanel3 = reflectionCardInheritPanel;
					num3 = 1;
					goto IL_0166;
				default:
					((YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>)(_candidates)).SetDataRefresh((IList<ReflectionInheritEntryData>)(data.Candidates));
					((YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>)(_discard)).SetDataRefresh((IList<ReflectionInheritEntryData>)(data.Discard));
					((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((data.Candidates.Count == 0) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((ReflectionCardInheritPanelBase)(this)).u_ComTrash_Txt_NumTextMeshProUGUI)).text = (string)(data.Discard.Count.ToString());
					num = ((data.Discard.Count > 0) ? 2 : 4);
					break;
				case 0:
					((ReflectionCardInheritPanelBase)(reflectionCardInheritPanel2)).ApplyStateShowDiscard((ReflectionCardInheritPanelBase.EShowDiscard)(num2));
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanYIUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
					if (!_discardOpen)
					{
						reflectionCardInheritPanel = this;
						num = 3;
					}
					else
					{
						reflectionCardInheritPanel = this;
						num = 1;
					}
					break;
				case 4:
					{
						_discardOpen = (byte)(0) != 0;
						((ReflectionCardInheritPanel)(this)).HideDiscardImmediately();
						return;
					}
					IL_0166:
					num2 = num3;
					reflectionCardInheritPanel2 = reflectionCardInheritPanel3;
					num = 0;
					break;
				}
			}
		}

		private void HideDiscardImmediately()
		{
			((Animator)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanAnimator)).Play((string)("UI_Btn_TrashCan_Switch"), (1), (1913848805));
			((Animator)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanAnimator)).Update((1913848805));
			((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseTrashRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((ReflectionCardInheritPanelBase)(this)).ApplyStateShowDiscard((ReflectionCardInheritPanelBase.EShowDiscard)(1));
			((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanYIUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void RefreshPager(ReflectionInheritScreenData data)
		{
			int num = data.Session.Bags.FindIndex((ReflectionInheritBagData x) => x.BagID == data.CurrentBagID);
			((UIDataValueBase<string>)(((ReflectionCardInheritPanelBase)(this)).u_DataTxt_Num)).SetValue((string)(ZString.Format((string)("{0}/{1}"), (num + (1)), (data.Session.Bags.Count))), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((ReflectionCardInheritPanelBase)(this)).ApplyStateSwitchPageBtnColor((ReflectionCardInheritPanelBase.ESwitchPageBtnColor)(2));
		}

		private void RefreshSummaryTexts(ReflectionInheritScreenData data)
		{
			int num = 3;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 2:
					text2 = ZString.Format((string)("{0}/{1}"), (data.UsedScore), (data.Session.MaxScore));
					goto IL_018c;
				case 0:
					text2 = ZString.Format((string)("<color=red>{0}</color>/{1}"), (data.UsedScore), (data.Session.MaxScore));
					goto IL_018c;
				case 1:
					{
						string text = (string)obj;
						((TMP_Text)(((ReflectionCardInheritPanelBase)(this)).u_ComMemoryScoreLimitDesTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((ExprUtility.Xor((-241666386), (-241376661))))), (string)(text)));
						return;
					}
					IL_018c:
					obj = text2;
					num = 1;
					continue;
				}
				string text3 = YIUIL10N.GetText((data.Session.RatingNameTextID));
				((UIDataValueBase<string>)(((ReflectionCardInheritPanelBase)(this)).u_DataRateText)).SetValue((string)(text3), (((byte)(0))) != 0, (((byte)(1))) != 0);
				((Item_CultivationScore)(((ReflectionCardInheritPanelBase)(this)).u_UIItem_CultivationScore)).SetItemData((data.Session.MaxScore), (string)(text3), (data.Session.RatingLevel), (data.Session.ScriptID));
				((TMP_Text)(((ReflectionCardInheritPanelBase)(this)).u_ComInheritedCntTextTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((300228))), (string)(ZString.Format((string)("{0}/{1}"), (data.UsedCount), (data.Session.MaxCards))), (string)(text3)));
				((TMP_Text)(((ReflectionCardInheritPanelBase)(this)).u_ComInheritedCntTextTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(null), (((byte)(1))) != 0);
				num = ((data.UsedScore > data.Session.MaxScore) ? 0 : 2);
			}
		}

		private void RefreshConfirmState(ReflectionInheritScreenData data)
		{
			int num = 6;
			Btn_Common_Big btn_Common_Big8 = default;
			int num7 = default;
			CanvasGroup canvasGroup3 = default;
			Btn_Common_Big btn_Common_Big5 = default;
			Btn_Common_Big btn_Common_Big = default;
			bool flag = default;
			Btn_Common_Big btn_Common_Big3 = default;
			int num3 = default;
			CanvasGroup canvasGroup = default;
			int num2 = default;
			while (true)
			{
				CanvasGroup canvasGroup2;
				Btn_Common_Big btn_Common_Big4;
				int num4;
				Btn_Common_Big btn_Common_Big2;
				Btn_Common_Big btn_Common_Big6;
				int num6;
				CanvasGroup canvasGroup4;
				int num5;
				switch (num)
				{
				case 4:
					((Btn_Common_Big)(btn_Common_Big8)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num7));
					canvasGroup2 = ((ReflectionCardInheritPanelBase)(this)).u_ComReflectionCardInheritPanelCanvasGroup;
					if (_readyBagCount > 0)
					{
						canvasGroup3 = canvasGroup2;
						num = 10;
						break;
					}
					goto IL_01f4;
				case 9:
					btn_Common_Big4 = btn_Common_Big5;
					num4 = (data.Busy ? 1 : 0);
					goto IL_0189;
				case 0:
					btn_Common_Big2 = btn_Common_Big;
					if (((ReflectionInheritController)(_controller)).IsCommission)
					{
						goto IL_01b1;
					}
					goto IL_01be;
				case 7:
					btn_Common_Big6 = btn_Common_Big;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01cb;
				case 1:
					btn_Common_Big4 = btn_Common_Big5;
					num4 = 1;
					goto IL_0189;
				case 5:
					canvasGroup4 = canvasGroup3;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0201;
				case 3:
					btn_Common_Big2 = btn_Common_Big;
					if (data.UsedCount == 0)
					{
						btn_Common_Big = btn_Common_Big2;
						num = 0;
						break;
					}
					goto IL_01b1;
				default:
				{
					flag = data.UsedScore > data.Session.MaxScore;
					Btn_Common_Big btn_Common_Big7 = ((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Confirm;
					if (_readyBagCount != 0)
					{
						btn_Common_Big5 = btn_Common_Big7;
						num = 9;
					}
					else
					{
						btn_Common_Big5 = btn_Common_Big7;
						num = 1;
					}
					break;
				}
				case 2:
					btn_Common_Big6 = btn_Common_Big;
					num6 = 2;
					goto IL_01cb;
				case 12:
					canvasGroup4 = canvasGroup3;
					num5 = (((data.Busy ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0201;
				case 11:
					btn_Common_Big2 = btn_Common_Big3;
					if (((uint)num3 | (flag ? 1u : 0u)) == 0)
					{
						btn_Common_Big = btn_Common_Big2;
						num = 3;
						break;
					}
					goto IL_01be;
				case 10:
					canvasGroup2 = canvasGroup3;
					if (((UIBase)(this)).ActiveSelf)
					{
						canvasGroup3 = canvasGroup2;
						num = 12;
						break;
					}
					goto IL_01f4;
				case 8:
					{
						((CanvasGroup)(canvasGroup)).interactable = (((byte)num2)) != 0;
						return;
					}
					IL_01be:
					btn_Common_Big = btn_Common_Big2;
					num = 2;
					break;
					IL_0189:
					num3 = num4;
					btn_Common_Big3 = btn_Common_Big4;
					num = 11;
					break;
					IL_01f4:
					canvasGroup3 = canvasGroup2;
					num = 5;
					break;
					IL_0201:
					num2 = num5;
					canvasGroup = canvasGroup4;
					num = 8;
					break;
					IL_01cb:
					num7 = num6;
					btn_Common_Big8 = btn_Common_Big6;
					num = 4;
					break;
					IL_01b1:
					btn_Common_Big = btn_Common_Big2;
					num = 7;
					break;
				}
			}
		}

		private void RenderCandidate(int index, ReflectionInheritEntryData entry, Item_ExpCard_Record view, bool selected)
		{
			int num = 0;
			Item_ExpCard_Record item_ExpCard_Record5 = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			int num4 = default;
			Item_ExpCard_Record item_ExpCard_Record3 = default;
			Item_ExpCard_Record item_ExpCard_Record7 = default;
			ReflectionInheritEntryData reflectionInheritEntryData3 = default;
			Item_ExpCard_Record item_ExpCard_Record = default;
			int num2 = default;
			while (true)
			{
				Item_ExpCard_Record item_ExpCard_Record4;
				Item_ExpCard_Record item_ExpCard_Record6;
				ReflectionInheritEntryData reflectionInheritEntryData2;
				int num5;
				Item_ExpCard_Record item_ExpCard_Record2;
				int num3;
				switch (num)
				{
				case 7:
					((Item_ExpCard_Record)(item_ExpCard_Record5)).Render((ReflectionInheritEntryData)(reflectionInheritEntryData), (ReflectionInheritCardTag)(num4), (ReflectionInheritController)(_controller), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect)(((ReflectionCardInheritPanelBase)(this)).u_ComLoopScrollVerticalGroup));
					item_ExpCard_Record4 = view;
					if (_readyBagCount > 0)
					{
						item_ExpCard_Record3 = item_ExpCard_Record4;
						num = 1;
						continue;
					}
					goto IL_0149;
				case 2:
					item_ExpCard_Record6 = item_ExpCard_Record7;
					reflectionInheritEntryData2 = reflectionInheritEntryData3;
					num5 = 0;
					goto IL_011f;
				case 3:
					item_ExpCard_Record6 = item_ExpCard_Record7;
					reflectionInheritEntryData2 = reflectionInheritEntryData3;
					num5 = 1;
					goto IL_011f;
				case 1:
					item_ExpCard_Record4 = item_ExpCard_Record3;
					if (((UIBase)(this)).ActiveSelf)
					{
						item_ExpCard_Record3 = item_ExpCard_Record4;
						num = 5;
						continue;
					}
					goto IL_0149;
				case 4:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					num3 = 0;
					goto IL_0156;
				case 5:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					num3 = (((_screen.Busy ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0156;
				case 6:
					{
						((Item_ExpCard_Record)(item_ExpCard_Record)).SetInputEnabled((((byte)num2)) != 0);
						return;
					}
					IL_0156:
					num2 = num3;
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 6;
					continue;
					IL_011f:
					num4 = num5;
					reflectionInheritEntryData = reflectionInheritEntryData2;
					item_ExpCard_Record5 = item_ExpCard_Record6;
					num = 7;
					continue;
					IL_0149:
					item_ExpCard_Record3 = item_ExpCard_Record4;
					num = 4;
					continue;
				}
				((HashSet<IReflectionInheritCardView>)(_visibleRecords)).Add((IReflectionInheritCardView)(view));
				if (!((HashSet<string>)(_screen.UpgradeEntries)).Contains((string)(entry.EntryID)))
				{
					reflectionInheritEntryData3 = entry;
					item_ExpCard_Record7 = view;
					num = 2;
				}
				else
				{
					reflectionInheritEntryData3 = entry;
					item_ExpCard_Record7 = view;
					num = 3;
				}
			}
		}

		private void RenderDiscard(int index, ReflectionInheritEntryData entry, Item_Expcard_InheritDiscard view, bool selected)
		{
			int num = 1;
			Item_Expcard_InheritDiscard item_Expcard_InheritDiscard3 = default;
			Item_Expcard_InheritDiscard item_Expcard_InheritDiscard = default;
			int num2 = default;
			while (true)
			{
				Item_Expcard_InheritDiscard item_Expcard_InheritDiscard2;
				int num3;
				Item_Expcard_InheritDiscard item_Expcard_InheritDiscard4;
				switch (num)
				{
				case 2:
					item_Expcard_InheritDiscard2 = item_Expcard_InheritDiscard3;
					num3 = 0;
					goto IL_00f5;
				case 0:
					item_Expcard_InheritDiscard4 = item_Expcard_InheritDiscard3;
					if (((UIBase)(this)).ActiveSelf)
					{
						item_Expcard_InheritDiscard3 = item_Expcard_InheritDiscard4;
						num = 4;
						break;
					}
					goto IL_00e9;
				default:
					((HashSet<IReflectionInheritCardView>)(_visibleRecords)).Add((IReflectionInheritCardView)(view));
					((Item_Expcard_InheritDiscard)(view)).Render((ReflectionInheritEntryData)(entry), (ReflectionInheritCardTag)(0), (ReflectionInheritController)(_controller), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect)(((ReflectionCardInheritPanelBase)(this)).u_ComSv_DiscardLoopHorizontalScrollRect));
					item_Expcard_InheritDiscard4 = view;
					if (_readyBagCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						item_Expcard_InheritDiscard3 = item_Expcard_InheritDiscard4;
						num = 0;
						break;
					}
					goto IL_00e9;
				case 4:
					item_Expcard_InheritDiscard2 = item_Expcard_InheritDiscard3;
					num3 = (((_screen.Busy ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00f5;
				case 3:
					{
						((Item_Expcard_InheritDiscard)(item_Expcard_InheritDiscard)).SetInputEnabled((((byte)num2)) != 0);
						return;
					}
					IL_00f5:
					num2 = num3;
					item_Expcard_InheritDiscard = item_Expcard_InheritDiscard2;
					num = 3;
					break;
					IL_00e9:
					item_Expcard_InheritDiscard3 = item_Expcard_InheritDiscard4;
					num = 2;
					break;
				}
			}
		}

		private void ReleaseCandidateRecord(int index, Item_ExpCard_Record view)
		{
			((ReflectionCardInheritPanel)(this)).ReleaseRecord((IReflectionInheritCardView)(view));
		}

		private void ReleaseDiscardRecord(int index, Item_Expcard_InheritDiscard view)
		{
			((ReflectionCardInheritPanel)(this)).ReleaseRecord((IReflectionInheritCardView)(view));
		}

		private void ReleaseRecord(IReflectionInheritCardView view)
		{
			((HashSet<IReflectionInheritCardView>)(_visibleRecords)).Remove((IReflectionInheritCardView)(view));
			((IReflectionInheritCardView)(view)).Release();
		}

		public void ShowDrag(ReflectionInheritEntryData source, Vector2 position, Camera camera)
		{
			int num = 0;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
			while (true)
			{
				switch (num)
				{
				default:
					_dragEntryID = source.EntryID;
					((Item_ExpCard_Record)(_dragCard)).Render((ReflectionInheritEntryData)(source), (ReflectionInheritCardTag)((int)ReflectionCardInheritPanel.Tag((ReflectionInheritEntryData)(source))));
					((UIBase)(_dragCard)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Transform)(_dragCard.OwnerRectTransform)).SetAsLastSibling();
					((GameObject)(((UnityEngine.Component)(((Item_ExpCard_RecordBase)(_dragCard)).u_ComCEdgeDetectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((ReflectionCardInheritPanel)(this)).SetSourceDragging((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>)(_candidates)).PauseScroll = (((byte)(1))) != 0;
					((YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>)(_discard)).PauseScroll = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect)).gameObject)).SetActive((((byte)(1))) != 0);
					item_ReflectionCardBlueBagGroup_Inherit = ((ReflectionCardInheritPanel)(this)).FindBagView((((ReflectionInheritController)(_controller)).CurrentBagID));
					if (item_ReflectionCardBlueBagGroup_Inherit != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
				{
					List<Item_ExpCard_Record_Slot>.Enumerator enumerator = ((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit)).Item_ExpCard_Record_SlotList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01c9:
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
									goto end_IL_018a;
								}
								((Item_ExpCard_Record_Slot)(enumerator.Current)).SetLockedDropDetection((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								goto IL_01c9;
								continue;
								end_IL_018a:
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
				IL_0016:
				num = 1;
			}
			switch (0)
			{
			}
			((ReflectionCardInheritPanel)(this)).MoveDrag((position), (Camera)(camera));
		}

		public void ResolveDropTarget(int bagID, GameObject hitObject, out int slotIndex, out bool publicList)
		{
			int num = 0;
			Transform transform = default;
			List<Item_ExpCard_Record_Slot> list = default;
			int num2 = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((Transform)(transform)).IsChildOf((Transform)(list[num2].OwnerRectTransform)) ? 7 : 3);
					continue;
				case 8:
					item_ReflectionCardBlueBagGroup_Inherit = ((ReflectionCardInheritPanel)(this)).FindBagView((bagID));
					if (item_ReflectionCardBlueBagGroup_Inherit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					slotIndex = num2;
					return;
				case 1:
					list = ((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit)).Item_ExpCard_Record_SlotList;
					num2 = 0;
					goto IL_0037;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0037;
				case 6:
					transform = ((GameObject)(hitObject)).transform;
					num = ((!((Transform)(transform)).IsChildOf((Transform)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectRectTransform))) ? 8 : 2);
					continue;
				case 2:
					publicList = (byte)(1) != 0;
					return;
				case 5:
					{
						if (num2 < list.Count)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0037:
					num = 5;
					continue;
				}
				slotIndex = -1;
				publicList = (byte)(0) != 0;
				if (!(UnityEngine.Object)(hitObject) == (UnityEngine.Object)(null))
				{
					num = 6;
					continue;
				}
				return;
			}
		}

		public unsafe void MoveDrag(Vector2 position, Camera camera)
		{
			Vector3 vector = default;
						goto __obf_state_274_default;
			__obf_state_274_default:
				if (_dragCard != null)
				{
					goto __obf_state_274_3;
				}
				return;
			__obf_state_274_2:
				((Transform)(_dragCard.OwnerRectTransform)).position = (vector);
				((ReflectionCardInheritPanel)(this)).ClampDragCardToScreen((position), (Camera)(camera));
				goto IL_001e;
			__obf_state_274_3:
				if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)(((ReflectionCardInheritPanelBase)(this)).u_ComDragItemParentRectTransform), (position), (Camera)(camera), out vector))
				{
					goto __obf_state_274_2;
				}
				goto IL_001e;
			__obf_state_274_1:
				{
					((ReflectionInheritController)(_controller)).ShowDetails((string)(_dragEntryID), (RectTransform)(_dragCard.OwnerRectTransform), (((byte)(1))) != 0);
					return;
				}
			IL_001e:
				goto __obf_state_274_1;


		}

		private unsafe void ClampDragCardToScreen(Vector2 pointerPosition, Camera camera)
		{
			int num = 1;
			RectTransform ownerRectTransform = default;
			Vector3 vector4 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			Vector2 vector3 = default;
			Rect rect3 = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 0:
					((Transform)(ownerRectTransform)).position = (vector4);
					return;
				case 2:
					if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)(((ReflectionCardInheritPanelBase)(this)).u_ComDragItemParentRectTransform), ((pointerPosition) + (vector)), (Camera)(camera), out vector4))
					{
						num = 0;
						continue;
					}
					return;
				default:
					ownerRectTransform = _dragCard.OwnerRectTransform;
					((RectTransform)(ownerRectTransform)).GetWorldCorners((_dragCardCorners));
					vector2 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (_dragCardCorners[0]));
					vector3 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (_dragCardCorners[2]));
					num = ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null) ? 3 : 5);
					continue;
				case 4:
				{
					Rect rect2 = rect3;
					vector = new Vector2(((ReflectionCardInheritPanel)(this)).GetClampOffset((vector2.x), (vector3.x), (((Rect*)((nint)(&rect2)))->xMin), (((Rect*)((nint)(&rect2)))->xMax)), ((ReflectionCardInheritPanel)(this)).GetClampOffset((vector2.y), (vector3.y), (((Rect*)((nint)(&rect2)))->yMin), (((Rect*)((nint)(&rect2)))->yMax)));
					if ((vector) == (Vector2.zero))
					{
						return;
					}
					num = 2;
					continue;
				}
				case 3:
					rect = ((Camera)(camera)).pixelRect;
					break;
				case 5:
					rect = new Rect(1913848805, 1913848805, Screen.width, Screen.height);
					break;
				}
				rect3 = rect;
				num = 4;
			}
		}

		private float GetClampOffset(float cardMin, float cardMax, float screenMin, float screenMax)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (cardMax > screenMax)
					{
						num = 1;
						break;
					}
					return 1913848805;
				case 1:
					return ExprUtility.Subtract((screenMax), (cardMax));
				default:
					num = ((!(cardMin < screenMin)) ? 2 : 0);
					break;
				case 0:
					return ExprUtility.Subtract((screenMin), (cardMin));
				}
			}
		}

		public void HideDrag()
		{
			int num = 4;
			Item_ExpCard_Record item_ExpCard_Record = default;
			Tips_Feature tips_Feature = default;
			while (true)
			{
				switch (num)
				{
				case 13:
				{
					Item_ExpCard_Record dragCard = _dragCard;
					if (dragCard == null)
					{
						item_ExpCard_Record = dragCard;
						num = 1;
					}
					else
					{
						item_ExpCard_Record = dragCard;
						num = 7;
					}
					break;
				}
				case 14:
					if (!((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
					{
						return;
					}
					num = 5;
					break;
				case 11:
					((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_01b4;
				case 2:
					if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01b4;
				case 1:
					num = 9;
					break;
				default:
					if (!_detailsShowing)
					{
						num = 12;
						break;
					}
					goto case 6;
				case 6:
					num = 13;
					break;
				case 12:
				{
					Tips_Feature tips_Feature2 = ((ReflectionCardInheritPanelBase)(this)).u_UITips_Feature;
					if (tips_Feature2 == null)
					{
						tips_Feature = tips_Feature2;
						num = 6;
					}
					else
					{
						tips_Feature = tips_Feature2;
						num = 8;
					}
					break;
				}
				case 9:
					((ReflectionCardInheritPanel)(this)).SetSourceDragging((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					_dragEntryID = null;
					if (_candidates != null)
					{
						num = 10;
						break;
					}
					goto IL_014b;
				case 7:
					((UIBase)(item_ExpCard_Record)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 1;
				case 8:
					((UIBase)(tips_Feature)).SetActive((((byte)(0))) != 0);
					goto case 6;
				case 10:
					((YIUILoopScroll<ReflectionInheritEntryData, Item_ExpCard_Record>)(_candidates)).PauseScroll = (((byte)(0))) != 0;
					goto IL_014b;
				case 0:
					((YIUILoopScroll<ReflectionInheritEntryData, Item_Expcard_InheritDiscard>)(_discard)).PauseScroll = (((byte)(0))) != 0;
					goto IL_0211;
				case 3:
					if (_discard != null)
					{
						num = 0;
						break;
					}
					goto IL_0211;
				case 5:
					{
						using IEnumerator<Item_ReflectionCardBlueBagGroup_Inherit> enumerator = _bagItems.GetEnumerator();
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							switch (0)
							{
							}
							List<Item_ExpCard_Record_Slot>.Enumerator enumerator2 = ((Item_ReflectionCardBlueBagGroup_InheritBase)(enumerator.Current)).Item_ExpCard_Record_SlotList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02df:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0299;
											}
											num = 1;
											continue;
										}
										Item_ExpCard_Record_Slot current = enumerator2.Current;
										((Item_ExpCard_Record_Slot)(current)).SetLockedDropDetection((((byte)(0))) != 0);
										((Item_ExpCard_Record_Slot)(current)).SetDropVisual((Item_ExpCard_Record_Slot.EDropVisual)(0));
										goto IL_02df;
										continue;
										end_IL_0299:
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
						}
					}
					IL_0211:
					num = 2;
					break;
					IL_014b:
					num = 3;
					break;
					IL_01b4:
					num = 14;
					break;
				}
			}
		}

		private unsafe void SetSourceDragging(bool dragging)
		{
			switch (0)
			{
			default:
			{
				HashSet<IReflectionInheritCardView>.Enumerator enumerator = _visibleRecords.GetEnumerator();
				int num;
				try
				{
					IReflectionInheritCardView reflectionInheritCardView = default;
					while (true)
					{
						IL_0047:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((HashSet<IReflectionInheritCardView>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0032;
							case 2:
								((IReflectionInheritCardView)(reflectionInheritCardView)).SetDragPresentation(((dragging ? ((byte)1) : ((byte)0))) != 0);
								return;
							}
							reflectionInheritCardView = ((HashSet<IReflectionInheritCardView>.Enumerator*)((nint)(&enumerator)))->Current;
							if (((IReflectionInheritCardView)(reflectionInheritCardView)).EntryID == _dragEntryID)
							{
								num = 2;
								continue;
							}
							goto IL_0047;
							continue;
							end_IL_0032:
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
				num = 8;
				int num3 = default;
				int num2 = default;
				Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						num3 = 0;
						goto IL_0223;
					case 10:
						num3 += 1;
						goto IL_0223;
					case 7:
						num = ((num3 >= _screen.Session.Bags[num2].Slots.Count) ? 6 : 1);
						break;
					case 2:
						item_ReflectionCardBlueBagGroup_Inherit = ((ReflectionCardInheritPanel)(this)).FindBagView((_screen.Session.Bags[num2].BagID));
						if (item_ReflectionCardBlueBagGroup_Inherit != null)
						{
							num = 0;
							break;
						}
						return;
					default:
						if (_screen == null)
						{
							return;
						}
						num = 4;
						break;
					case 0:
						if (num3 < ((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit)).Item_ExpCard_Record_SlotList.Count)
						{
							num = 3;
							break;
						}
						return;
					case 5:
						if (num2 >= _screen.Session.Bags.Count)
						{
							return;
						}
						num = 9;
						break;
					case 1:
						num = ((_screen.Session.Bags[num2].Slots[num3].EntryID == _dragEntryID) ? 2 : 10);
						break;
					case 3:
						((Item_ExpCard_Record_Slot)(((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit)).Item_ExpCard_Record_SlotList[num3])).SetDragPresentation(((dragging ? ((byte)1) : ((byte)0))) != 0);
						return;
					case 6:
						num2 += 1;
						goto IL_020b;
					case 4:
						{
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_020b;
						}
						IL_020b:
						num = 5;
						break;
						IL_0223:
						num = 7;
						break;
					}
				}
			}
			}
		}

		public void ShowDropPreview(IReadOnlyList<Item_ExpCard_Record_Slot.EDropVisual> visuals)
		{
			int num = 4;
			List<Item_ExpCard_Record_Slot> list = default;
			Item_ReflectionCardBlueBagGroup_Inherit item_ReflectionCardBlueBagGroup_Inherit = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					list = ((Item_ReflectionCardBlueBagGroup_InheritBase)(item_ReflectionCardBlueBagGroup_Inherit)).Item_ExpCard_Record_SlotList;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cc;
				case 8:
					if (num3 >= list.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					num4 = (int)visuals[num3];
					break;
				case 3:
					num = ((num3 >= visuals.Count) ? 1 : 0);
					continue;
				case 2:
					item_ReflectionCardBlueBagGroup_Inherit = ((ReflectionCardInheritPanel)(this)).FindBagView((_screen.CurrentBagID));
					if (item_ReflectionCardBlueBagGroup_Inherit != null)
					{
						num = 5;
						continue;
					}
					return;
				default:
					if (_readyBagCount != 0)
					{
						num = 7;
						continue;
					}
					return;
				case 1:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 7:
					if (_screen != null)
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					{
						Item_ExpCard_Record_Slot.EDropVisual eDropVisual = (Item_ExpCard_Record_Slot.EDropVisual)num2;
						((Item_ExpCard_Record_Slot)(list[num3])).SetDropVisual((Item_ExpCard_Record_Slot.EDropVisual)((int)eDropVisual));
						num3 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00cc;
					}
					IL_00cc:
					num = 8;
					continue;
				}
				num2 = num4;
				num = 6;
			}
		}

		public void ShowError(ReflectionInheritError error)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					string text6 = YIUIL10N.GetText((132518326 ^ 0x7E286DB));
					int num12 = ExprUtility.Multiply((-1691519837), (0));
					int num13 = 0;
					TraceRt.ViewEnter((ExprUtility.Xor((616796862), (869305739))));
					UIHelper.ShowTips((string)(text6), (TipsMode)(num12), (num13));
					TraceRt.ViewExit();
					return;
				}
				case 3:
				{
					string text5 = YIUIL10N.GetText((300907));
					int num10 = ExprUtility.Multiply((-1691519837), (0));
					int num11 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Add((55478775), (219231261))));
					UIHelper.ShowTips((string)(text5), (TipsMode)(num10), (num11));
					TraceRt.ViewExit();
					return;
				}
				case 7:
				{
					string text4 = ZString.Format((string)(YIUIL10N.GetText((ExprUtility.Xor((-1463085275), (-1462795369))))), (string)(YIUIL10N.GetText((_screen.Session.RatingNameTextID))), (_screen.Session.MaxCards));
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					int num9 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((430725888));
					UIHelper.ShowTips((string)(text4), (TipsMode)(num8), (num9));
					TraceRt.ViewExit();
					return;
				}
				case 5:
				{
					string text3 = YIUIL10N.GetText((300213));
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					int num7 = 0;
					TraceRt.ViewEnter((341697951));
					UIHelper.ShowTips((string)(text3), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 0:
				{
					string text2 = YIUIL10N.GetText((300908));
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((289938726));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 1:
				{
					string text = YIUIL10N.GetText((300727));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Xor((-1224641270), (-1441861173))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					Log.Info((string)(ZString.Format((string)("[CultivationInherit][Panel] 失败原因 ReflectionInheritError={0}"), (ReflectionInheritError)((int)error))));
					return;
				}
				switch (ExprUtility.Subtract(((int)error), (5)))
				{
				default:
					num = 4;
					break;
				case 1:
				case 6:
					num = 1;
					break;
				case 0:
					num = 7;
					break;
				case 10:
					num = 6;
					break;
				case 5:
					num = 3;
					break;
				case 9:
					num = 0;
					break;
				case 2:
					num = 5;
					break;
				}
			}
		}

		public void ShowDetails(ReflectionInheritCardData card, RectTransform anchor, bool dragging)
		{
			int num = ((!dragging) ? 7 : 5);
			bool flag = default;
			Tips_Feature tips_Feature = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					flag = (((GameObject)(tips_Feature.OwnerGameObject)).activeSelf ? 1 : 0) == 0;
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_0186;
				default:
					((ReflectionCardInheritPanel)(this)).ShowLongPressDetails((ReflectionInheritCardData)(card), (RectTransform)(anchor));
					return;
				case 4:
					UITipsHelper.ShowLeftOrRight((RectTransform)(anchor), (RectTransform)(tips_Feature.OwnerRectTransform), (1913848805), (1913848805), (default));
					if (flag)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					tips_Feature = ((ReflectionCardInheritPanelBase)(this)).u_UITips_Feature;
					if (tips_Feature == null)
					{
						return;
					}
					num = 2;
					break;
				case 6:
					((UIBase)(tips_Feature)).SetActive((((byte)(1))) != 0);
					num = ((!((ReflectionCardInheritPanel)(this)).RefreshDragTip((ReflectionInheritCardData)(card))) ? 3 : 0);
					break;
				case 3:
					((UIBase)(tips_Feature)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(tips_Feature.OwnerRectTransform));
					goto IL_0186;
				case 1:
					{
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
						{
							Key = "GuideCompleteKey_InheritCardDrag"
						}));
						return;
					}
					IL_0186:
					num = 4;
					break;
				}
			}
		}

		private bool RefreshDragTip(ReflectionInheritCardData card)
		{
			cfg.Board.CChess cChess = default;
						goto __obf_state_275_default;
			__obf_state_275_default:
				cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((card.ChessID));
				if (cChess != null)
				{
					goto __obf_state_275_1;
				}
				goto IL_0057;
			__obf_state_275_0:
				if (((cfg.Board.CChess)(cChess)).LevelList.Count != 0)
				{
					goto __obf_state_275_3;
				}
				goto IL_0057;
			__obf_state_275_1:
				if (((cfg.Board.CChess)(cChess)).LevelList != null)
				{
					goto __obf_state_275_0;
				}
				goto IL_0057;
			__obf_state_275_2:
				Log.Error((string)(ZString.Format((string)("[CultivationInherit][Panel] 拖拽详情配置缺失 ChessID={0} Level={1}"), (card.ChessID), (card.Level))));
				return (byte)(0) != 0;
			__obf_state_275_3:
				{
					int num2 = Math.Clamp(card.Level, 1, ((cfg.Board.CChess)(cChess)).LevelList.Count);
					Tips_Feature tips_Feature = ((ReflectionCardInheritPanelBase)(this)).u_UITips_Feature;
					((Tips_Feature)(tips_Feature)).SetData((new ChessSaveInfo
					{
						id = card.ChessID,
						level = card.Level
					}), (((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[ExprUtility.Subtract((num2), (1))])).Star), (null), (null), (null));
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(tips_Feature)).u_ComStarsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0057:
				goto __obf_state_275_2;


		}

		private void ShowLongPressDetails(ReflectionInheritCardData card, RectTransform anchor)
		{
			int num = 2;
			Tips_Feature tips_Feature = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_detailsShowing)
					{
						return;
					}
					num = 0;
					break;
				default:
					tips_Feature = ((ReflectionCardInheritPanelBase)(this)).u_UITips_Feature;
					if (tips_Feature != null)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					((UIBase)(tips_Feature)).SetActive((((byte)(1))) != 0);
					num = (((ReflectionCardInheritPanel)(this)).RefreshDragTip((ReflectionInheritCardData)(card)) ? 1 : 3);
					break;
				case 3:
					((UIBase)(tips_Feature)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(tips_Feature.OwnerRectTransform));
					UITipsHelper.ShowLeftOrRight((RectTransform)(anchor), (RectTransform)(tips_Feature.OwnerRectTransform), (1913848805), (1913848805), (default));
					_detailsShowing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ReflectionCardInheritPanel)(this)).ReturnCloseDetails();
					((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
					((ReflectionCardInheritPanel)(this)).LendCloseDetailsToGuide();
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GuideCompleteKey_InheritCardLongPress"
					}));
					return;
				}
			}
		}

		private void HideLongPressDetails(bool returnCloseNode)
		{
			int num = 2;
			Tips_Feature tips_Feature = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Tips_Feature tips_Feature2 = ((ReflectionCardInheritPanelBase)(this)).u_UITips_Feature;
					if (tips_Feature2 == null)
					{
						tips_Feature = tips_Feature2;
						num = 6;
					}
					else
					{
						tips_Feature = tips_Feature2;
						num = 3;
					}
					break;
				}
				case 4:
					if ((UnityEngine.Object)(_closeDetailsHomeParent) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto IL_004b;
				case 0:
					((GameObject)(((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00b9;
				case 5:
					((ReflectionCardInheritPanel)(this)).ReturnCloseDetails();
					goto IL_00ae;
				default:
					if (!_detailsShowing)
					{
						num = 4;
						break;
					}
					goto IL_004b;
				case 7:
					if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00b9;
				case 8:
					_detailsShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (returnCloseNode)
					{
						num = 5;
						break;
					}
					goto IL_00ae;
				case 6:
					return;
				case 3:
					{
						((UIBase)(tips_Feature)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_004b:
					num = 8;
					break;
					IL_00ae:
					num = 7;
					break;
					IL_00b9:
					num = 1;
					break;
				}
			}
		}

		private void LendCloseDetailsToGuide()
		{
			int num = 0;
			NewbieGuideStylePanel newbieGuideStylePanel2 = default;
			PanelMgr panelMgr = default;
			RectTransform rectTransform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = newbieGuideStylePanel2.OwnerRectTransform;
					goto IL_00cb;
				case 3:
					obj2 = null;
					goto IL_00cb;
				case 4:
					if (((PanelMgr)(panelMgr)).HasOpened<NewbieGuideStylePanel>((((byte)(1))) != 0))
					{
						num = 1;
						break;
					}
					return;
				default:
					panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr != null)
					{
						num = 4;
						break;
					}
					return;
				case 1:
				{
					NewbieGuideStylePanel newbieGuideStylePanel = ((PanelMgr)(panelMgr)).GetPanel<NewbieGuideStylePanel>();
					if (newbieGuideStylePanel == null)
					{
						newbieGuideStylePanel2 = newbieGuideStylePanel;
						num = 3;
					}
					else
					{
						newbieGuideStylePanel2 = newbieGuideStylePanel;
						num = 2;
					}
					break;
				}
				case 5:
					rectTransform = (RectTransform)obj;
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 6:
					{
						Transform transform = ((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton)).transform;
						_closeDetailsHomeParent = ((Transform)(transform)).parent;
						_closeDetailsHomeIndex = ((Transform)(transform)).GetSiblingIndex();
						_closeDetailsHost = rectTransform;
						((Transform)(transform)).SetParent((Transform)(rectTransform), (((byte)(0))) != 0);
						((Transform)(transform)).SetAsLastSibling();
						return;
					}
					IL_00cb:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		private void ReturnCloseDetails()
		{
						goto __obf_state_276_default;
			__obf_state_276_default:
				if ((UnityEngine.Object)(_closeDetailsHomeParent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_276_2;
			__obf_state_276_2:
				if ((UnityEngine.Object)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_276_1;
				}
				goto IL_00a0;
			__obf_state_276_1:
				{
					Transform transform = ((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton)).transform;
					((Transform)(transform)).SetParent((Transform)(_closeDetailsHomeParent), (((byte)(0))) != 0);
					((Transform)(transform)).SetSiblingIndex((_closeDetailsHomeIndex));
					goto IL_00a0;
				}
			__obf_state_276_3:
				{
					_closeDetailsHomeParent = null;
					_closeDetailsHost = null;
					return;
				}
			IL_00a0:
				goto __obf_state_276_3;


		}

		private void WatchCloseDetailsHost()
		{
						goto __obf_state_277_default;
			__obf_state_277_0:
				if (_detailsShowing)
				{
					goto __obf_state_277_1;
				}
				goto IL_0067;
			__obf_state_277_1:
				if (!(UnityEngine.Object)(_closeDetailsHost) == (UnityEngine.Object)(null))
				{
					goto __obf_state_277_3;
				}
				goto IL_0067;
			__obf_state_277_4:
				((ReflectionCardInheritPanel)(this)).ReturnCloseDetails();
				return;
			__obf_state_277_3:
				if (!((GameObject)(((UnityEngine.Component)(_closeDetailsHost)).gameObject)).activeInHierarchy)
				{
					goto IL_0067;
				}
				return;
			__obf_state_277_default:
				{
					if ((UnityEngine.Object)(_closeDetailsHomeParent) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_277_0;
				}
			IL_0067:
				goto __obf_state_277_4;


		}

		private void InitDragTip()
		{
			CanvasGroup canvasGroup = default;
			Tips_Feature tips_Feature = default;
						goto __obf_state_278_default;
			__obf_state_278_0:
				canvasGroup = ((GameObject)(tips_Feature.OwnerGameObject)).GetComponent<CanvasGroup>();
				if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_278_1;
				}
				goto IL_0064;
			__obf_state_278_1:
				canvasGroup = ((GameObject)(tips_Feature.OwnerGameObject)).AddComponent<CanvasGroup>();
				goto IL_0064;
			__obf_state_278_default:
				tips_Feature = ((ReflectionCardInheritPanelBase)(this)).u_UITips_Feature;
				if (tips_Feature == null)
				{
					return;
				}
				goto __obf_state_278_0;
			__obf_state_278_2:
				{
					((CanvasGroup)(canvasGroup)).interactable = (((byte)(0))) != 0;
					((CanvasGroup)(canvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
					RectTransform ownerRectTransform = tips_Feature.OwnerRectTransform;
					((RectTransform)(ownerRectTransform)).anchorMin = (Vector2.zero);
					((RectTransform)(ownerRectTransform)).anchorMax = (Vector2.zero);
					((RectTransform)(ownerRectTransform)).pivot = (new Vector2(1671585825, 1671585825));
					((UIBase)(tips_Feature)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0064:
				goto __obf_state_278_2;


		}

		private static ReflectionInheritCardTag Tag(ReflectionInheritEntryData entry)
		{
			object obj = entry?.Card;
			int num = 1;
			ReflectionInheritCardData reflectionInheritCardData = default;
			while (true)
			{
				switch (num)
				{
				default:
					reflectionInheritCardData = (ReflectionInheritCardData)obj;
					num = ((reflectionInheritCardData != null) ? 8 : 2);
					break;
				case 5:
					return (ReflectionInheritCardTag)ExprUtility.Multiply((-1691519837), (0));
				case 8:
					num = ((entry.Area != ReflectionInheritArea.Candidate) ? 3 : 5);
					break;
				case 2:
					return (ReflectionInheritCardTag)(0);
				case 7:
					num = ((!reflectionInheritCardData.IsOriginal) ? 0 : 4);
					break;
				case 6:
					return (ReflectionInheritCardTag)(4);
				case 4:
					return (ReflectionInheritCardTag)(0);
				case 3:
					num = ((!reflectionInheritCardData.UpgradeClientInstanceID.HasValue) ? 7 : 6);
					break;
				case 0:
					if (!reflectionInheritCardData.ReplacedOriginal)
					{
						return (ReflectionInheritCardTag)2;
					}
					return (ReflectionInheritCardTag)3;
				}
			}
		}

		private void OnEnterPublicArea()
		{
			int num = 0;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ReflectionInheritController)(reflectionInheritController)).SetHoverPublicList();
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 1;
				}
				else
				{
					reflectionInheritController = controller;
					num = 2;
				}
			}
		}

		private void OnExitPublicArea()
		{
			int num = 0;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ReflectionInheritController)(reflectionInheritController)).ClearHoverPublicList();
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 1;
				}
				else
				{
					reflectionInheritController = controller;
					num = 2;
				}
			}
		}

		private void OnBagScrolled(int index, RectTransform rect)
		{
			int num = 2;
			ReflectionInheritController reflectionInheritController = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					ReflectionInheritController controller = _controller;
					if (controller == null)
					{
						reflectionInheritController = controller;
						num = 4;
					}
					else
					{
						reflectionInheritController = controller;
						num = 0;
					}
					break;
				}
				case 6:
					if (index >= _readyBagCount)
					{
						return;
					}
					num = 8;
					break;
				case 3:
					if (_readyBagCount == 0)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (_rendering)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					return;
				case 5:
					if (index >= 0)
					{
						num = 6;
						break;
					}
					return;
				case 8:
					num2 = _bagIDs[index];
					if (num2 != _screen.CurrentBagID)
					{
						num = 7;
						break;
					}
					return;
				case 1:
					if (_screen != null)
					{
						num = 5;
						break;
					}
					return;
				case 0:
					((ReflectionInheritController)(reflectionInheritController)).SelectBag((num2));
					return;
				}
			}
		}

		private void OnEventClickCloseDetailsBtnAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool detailsShowing = _detailsShowing;
					((ReflectionCardInheritPanel)(this)).HideLongPressDetails((((byte)(1))) != 0);
					if (!detailsShowing)
					{
						return;
					}
					break;
				}
				case 1:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GuideCompleteKey_InheritCardEndLongPress"
					}));
					return;
				}
				num = 1;
			}
		}

		protected override void OnEventClickBtn_RightAction()
		{
			((ReflectionCardInheritPanel)(this)).TrySwitchBag((((byte)(1))) != 0);
		}

		protected override void OnEventClickBtn_LeftAction()
		{
			((ReflectionCardInheritPanel)(this)).TrySwitchBag((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void TrySwitchBag(bool next)
		{
			int num = 4;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 10:
					if (!((ReflectionInheritController)(_controller)).IsBusy)
					{
						num = 1;
						break;
					}
					return;
				case 11:
					num2 = num4;
					if (num2 < _readyBagCount)
					{
						num = 6;
						break;
					}
					return;
				case 9:
					num5 = ExprUtility.Rem((num3 + (1)), (_bagIDs.Count));
					goto IL_01de;
				case 1:
					if (_bagIDs.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					if (_controller != null)
					{
						num = 10;
						break;
					}
					return;
				case 8:
					((ReflectionInheritController)(_controller)).CancelDrag();
					num = (next ? 7 : 3);
					break;
				case 5:
					num5 = ExprUtility.Rem((ExprUtility.Add((num3), (_bagIDs.Count)) - (1)), (_bagIDs.Count));
					goto IL_01de;
				case 7:
					((CScrollViewOneCenter)(((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter)).ScrollToNext();
					return;
				default:
					if (_readyBagCount == 0)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					num3 = _bagIDs.IndexOf(((ReflectionInheritController)(_controller)).CurrentBagID);
					if (num3 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = ((!next) ? 5 : 9);
					break;
				case 6:
					if (num2 != num3)
					{
						num = 8;
						break;
					}
					return;
				case 3:
					{
						((CScrollViewOneCenter)(((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter)).ScrollToPrev();
						return;
					}
					IL_01de:
					num4 = num5;
					num = 11;
					break;
				}
			}
		}

		protected override void OnEventClickResetBtnAction()
		{
			int num = 1;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((ReflectionInheritController)(reflectionInheritController)).ResetAll();
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 0;
				}
				else
				{
					reflectionInheritController = controller;
					num = 2;
				}
			}
		}

		protected override void OnEventClickGiveupBtnAction()
		{
			int num = 0;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ReflectionInheritController)(reflectionInheritController)).GiveUp();
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 1;
				}
				else
				{
					reflectionInheritController = controller;
					num = 2;
				}
			}
		}

		private void OnCompleteClicked()
		{
			int num = 0;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ReflectionInheritController)(reflectionInheritController)).Complete();
					return;
				}
				ReflectionInheritController controller = _controller;
				if (controller == null)
				{
					reflectionInheritController = controller;
					num = 1;
				}
				else
				{
					reflectionInheritController = controller;
					num = 2;
				}
			}
		}

		private void ToggleDiscard()
		{
						goto __obf_state_279_default;
			__obf_state_279_1:
				if (!((ReflectionCardInheritPanel)(this)).HasLiveBagItems)
				{
					return;
				}
				goto __obf_state_279_5;
			__obf_state_279_4:
				if (((ReflectionInheritController)(_controller)).IsBusy)
				{
					return;
				}
				goto __obf_state_279_2;
			__obf_state_279_default:
				if (_readyBagCount == 0)
				{
					return;
				}
				goto __obf_state_279_1;
			__obf_state_279_3:
				if (_controller == null)
				{
					return;
				}
				goto __obf_state_279_4;
			__obf_state_279_5:
				if (((PooledUIElementCollection<Item_ReflectionCardBlueBagGroup_Inherit>)(_bagItems)).Count == 0)
				{
					return;
				}
				goto __obf_state_279_3;
			__obf_state_279_2:
				((ReflectionInheritController)(_controller)).CancelDrag();
				_discardOpen = (_discardOpen ? 1 : 0) == 0;
				((ReflectionCardInheritPanel)(this)).RefreshDiscardVisibility();
				return;


		}

		private void RefreshDiscardVisibility()
		{
			((ETTask)(((ReflectionCardInheritPanel)(this)).RefreshDiscardVisibilityAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshDiscardVisibilityAsync>d__101))]
		private unsafe ETTask RefreshDiscardVisibilityAsync()
		{
			<RefreshDiscardVisibilityAsync>d__101 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayDiscardAnimation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_discardOpen) ? 1 : 2);
					break;
				case 2:
					((Animator)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanAnimator)).Play((string)("UI_Btn_TrashCan_Switch"), (1), (1913848805));
					return;
				case 1:
					((Animator)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanAnimator)).Play((string)("UI_Btn_TrashCan_SwitchBack"), (1));
					return;
				}
			}
		}

		protected override void OnEventClickDesBtnAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				title = Lang.GetText((300732), (((byte)(0))) != 0),
				target = ((UnityEngine.Component)(((ReflectionCardInheritPanelBase)(this)).u_ComBtn_HelpUIButton)).GetComponent<RectTransform>(),
				desc = InheritDescription,
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)(4)
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventCloseTrashAction()
		{
			((ReflectionCardInheritPanel)(this)).ToggleDiscard();
		}

		private void SetStaticTexts()
		{
			((UIBase)(((ReflectionCardInheritPanelBase)(this)).u_UIPanel_Back)).SetActive((((byte)(1))) != 0);
			((TMP_Text)(((ReflectionCardInheritPanelBase)(this)).u_ComCultivationTitleTextTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300225)));
			InheritDescription = YIUIL10N.GetText((300223)).Replace("\\n", "\n");
			((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_GiveUp)).SetBtnName((string)(YIUIL10N.GetText((300226))));
			((Btn_Common_Mid)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Refresh)).SetBtnName((string)(YIUIL10N.GetText((300227))));
			((Btn_Common_Big)(((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Confirm)).SetBtnName((string)(YIUIL10N.GetText((ExprUtility.Multiply((-1721705863), (-1663653514))))));
			((Item_InheritRating)(((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating)).SetData((((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).GoldCardInheritRequiredValue), (3));
			((Item_InheritRating)(((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_1)).SetData((((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).PurpleCardInheritRequiredValue), (2));
			((Item_InheritRating)(((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_2)).SetData((((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).BlueCardInheritRequiredValue), (1));
			((Item_InheritRating)(((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_3)).SetData((((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).GreenCardInheritRequiredValue), (0));
		}
	}
}
