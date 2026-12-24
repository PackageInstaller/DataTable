namespace VGame.YIUI.CultivationBubble
{
	[PanelEvent]
	public sealed class CultivationBubblePanel : CultivationBubblePanelBase, IYIUIOpen<bool>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchEntryBubblesAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationBubblePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<CultivationBubbleLogicStoryData>> <__storyData>5__2;

			private VGame.Core.Pool.PooledObject<List<CultivationRPBubbleItemData>> <__rpData>5__3;

			private List<CultivationRPBubbleItemData> <rpData>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubblePanel cultivationBubblePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = 2;
					List<CultivationBubbleLogicStoryData> list = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num2 = (cultivationBubblePanel._destroyed ? 0 : 1);
							continue;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							flag = (byte)(0) != 0;
							goto end_IL_0032;
						case 1:
							<__storyData>5__2 = VGame.Core.Pool.ListPool<CultivationBubbleLogicStoryData>.Get(out list);
							break;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									<__rpData>5__3 = VGame.Core.Pool.ListPool<CultivationRPBubbleItemData>.Get(out <rpData>5__4);
									break;
								default:
									if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										goto IL_00d0;
									}
									break;
								}
								break;
								IL_00d0:
								num2 = 1;
							}
							try
							{
								num2 = ((num != 0) ? 4 : 11);
								while (true)
								{
									switch (num2)
									{
									case 8:
										eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CultivationRPBubbleItemData>)(<rpData>5__4), (PooledUIElementCollection<CultivationRPStoryBubbleItem>)(cultivationBubblePanel._rpBubbles), (Action<CultivationRPBubbleItemData, CultivationRPStoryBubbleItem, int>)(new Action<CultivationRPBubbleItemData, CultivationRPStoryBubbleItem, int>(cultivationBubblePanel.SetRPBubbleData)), (RectTransform)(((CultivationBubblePanelBase)(cultivationBubblePanel)).u_ComEntryRootRectTransform), (default)))).GetAwaiter();
										if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
										{
											num2 = 9;
											continue;
										}
										goto IL_02ea;
									case 9:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 11:
										eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_028e;
									case 13:
										if (cultivationBubblePanel._destroyed)
										{
											goto IL_02f6;
										}
										num2 = 8;
										continue;
									case 10:
										eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_02ea;
									default:
										num2 = ((num != (1)) ? 3 : 10);
										continue;
									case 5:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 12:
										flag = (byte)(0) != 0;
										break;
									case 1:
										if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() == YIUIAsyncMatchResult.Committed)
										{
											num2 = 13;
											continue;
										}
										goto IL_02f6;
									case 3:
										((CultivationBubblePanel)(cultivationBubblePanel)).CollectEntryBubbleData((List<CultivationBubbleLogicStoryData>)(list), (List<CultivationRPBubbleItemData>)(<rpData>5__4));
										eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CultivationBubbleLogicStoryData>)(list), (PooledUIElementCollection<CultivationStoryBubbleItem>)(cultivationBubblePanel._storyBubbles), (Action<CultivationBubbleLogicStoryData, CultivationStoryBubbleItem, int>)(new Action<CultivationBubbleLogicStoryData, CultivationStoryBubbleItem, int>(cultivationBubblePanel.SetStoryBubbleData)), (RectTransform)(((CultivationBubblePanelBase)(cultivationBubblePanel)).u_ComEntryRootRectTransform), (default)))).GetAwaiter();
										if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
										{
											num2 = 5;
											continue;
										}
										goto IL_028e;
									case 2:
										if (cultivationBubblePanel._destroyed)
										{
											goto IL_0230;
										}
										num2 = 0;
										continue;
									case 6:
										flag = (byte)(0) != 0;
										break;
									case 7:
										if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() == YIUIAsyncMatchResult.Committed)
										{
											num2 = 2;
											continue;
										}
										goto IL_0230;
									case 0:
										{
											flag = (byte)(1) != 0;
											break;
										}
										IL_02f6:
										num2 = 6;
										continue;
										IL_0230:
										num2 = 12;
										continue;
										IL_02ea:
										num2 = 7;
										continue;
										IL_028e:
										num2 = 1;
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
											goto IL_0426;
										}
										break;
									case 1:
										((IDisposable)<__rpData>5__3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0426:
									num2 = 1;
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
									((IDisposable)<__storyData>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<__storyData>5__2 = default;
					<__rpData>5__3 = default;
					<rpData>5__4 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__storyData>5__2 = default;
				<__rpData>5__3 = default;
				<rpData>5__4 = null;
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
		private struct <OnOpen>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationBubblePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubblePanel cultivationBubblePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((CultivationBubblePanel)(cultivationBubblePanel)).OnOpen((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00bb;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00bb:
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
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationBubblePanel <>4__this;

			public bool showBubble;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubblePanel cultivationBubblePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 0;
								continue;
							}
							goto IL_0155;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((CultivationBubblePanel)(cultivationBubblePanel)).UpdateEntryBubbleRootPosition();
							((CultivationBubblePanel)(cultivationBubblePanel)).SetEntryBubblesVisible((((byte)(0))) != 0);
							goto IL_0155;
						case 2:
							if (showBubble)
							{
								num2 = 5;
								continue;
							}
							goto IL_0161;
						case 5:
							((CultivationBubblePanel)(cultivationBubblePanel)).OnShowEntryBubble((default));
							goto IL_0161;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						default:
							cultivationBubblePanel._showDeferred = (byte)(0) != 0;
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_OnPhoneVisibleChange>)(new Action<Evt_OnPhoneVisibleChange>(cultivationBubblePanel.OnPhoneVisibleChange)), (((byte)(0))) != 0);
							eTTask = ((ETTask<bool>)(((CultivationBubblePanel)(cultivationBubblePanel)).MatchEntryBubblesAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0125;
						case 3:
							{
								((CultivationBubblePanel)(cultivationBubblePanel)).PlayDialogBubble();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0125:
							num2 = 7;
							continue;
							IL_0155:
							num2 = 2;
							continue;
							IL_0161:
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
		private struct <PlayBubbleDialogueAsync>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationBubblePanel <>4__this;

			private StoryComponent <storyComp>5__2;

			private CultivationComponent <cultivationComp>5__3;

			private int <scheduleID>5__4;

			private cfg.Cultivation.EScheduleStageType <scheduleStage>5__5;

			private cfg.Cultivation.EActionStage <scheduleAction>5__6;

			private VGame.Core.Pool.PooledObject<List<CultivationCharacterData>> <__characters>5__7;

			private object <>u__1;

			private List<CultivationCharacterData>.Enumerator <>7__wrap7;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubblePanel cultivationBubblePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					CultivationScriptComponent cultivationScriptComponent = default;
					List<CultivationCharacterData> list = default;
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
							if (num != (1))
							{
								num2 = 5;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0133;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (!cultivationBubblePanel._destroyed)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 2:
							((CultivationBubblePanel)(cultivationBubblePanel)).ReleaseAllDialogItems();
							<storyComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							<cultivationComp>5__3 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							cultivationScriptComponent = ((CultivationComponent)(<cultivationComp>5__3)).ScriptComp();
							<scheduleID>5__4 = ((CultivationComponent)(<cultivationComp>5__3)).GetScheduleID();
							<scheduleStage>5__5 = ((CultivationComponent)(<cultivationComp>5__3)).GetScheduleStage();
							<scheduleAction>5__6 = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)<scheduleStage>5__5));
							<__characters>5__7 = VGame.Core.Pool.ListPool<CultivationCharacterData>.Get(out list);
							break;
						case 3:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0133;
							}
							IL_0133:
							num2 = 1;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num != (1))
									{
										goto IL_025a;
									}
									break;
								case 1:
								{
									IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetVisibleCharacters().GetEnumerator();
									try
									{
										while (true)
										{
											IL_02ab:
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
													goto end_IL_027e;
												}
												CultivationCharacterData current = enumerator.Current;
												list.Add(current);
												goto IL_02ab;
												continue;
												end_IL_027e:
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
									switch (0)
									{
									}
									<>7__wrap7 = list.GetEnumerator();
									break;
								}
								}
								break;
								IL_025a:
								num2 = 1;
							}
							try
							{
								num2 = 3;
								while (true)
								{
									switch (num2)
									{
									case 0:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0392;
									case 2:
										if (!<>7__wrap7.MoveNext())
										{
											goto IL_059a;
										}
										num2 = 5;
										continue;
									default:
										if (num != (1))
										{
											goto IL_039b;
										}
										num2 = 0;
										continue;
									case 4:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 5:
									{
										CultivationCharacterData current2 = <>7__wrap7.Current;
										eTTask = ((ETTask)(((CultivationBubblePanel)(cultivationBubblePanel)).PlayCharacterDialogAsync((StoryComponent)(<storyComp>5__2), (CultivationCharacterData)(current2), (<scheduleID>5__4), (cfg.Cultivation.EActionStage)((int)<scheduleAction>5__6)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 4;
											continue;
										}
										goto IL_0392;
									}
									case 1:
										{
											((ETTask)(eTTask)).GetResult();
											if (cultivationBubblePanel._destroyed)
											{
												break;
											}
											goto IL_039b;
										}
										IL_0392:
										num2 = 1;
										continue;
										IL_039b:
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
										if (num < 0)
										{
											goto IL_0496;
										}
										break;
									case 1:
										((IDisposable)<>7__wrap7/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0496:
									num2 = 1;
								}
							}
							goto end_IL_0226;
							IL_059a:
							num2 = 4;
							while (true)
							{
								switch (num2)
								{
								case 0:
									if (((CultivationComponent)(<cultivationComp>5__3)).GetScheduleID() == <scheduleID>5__4)
									{
										num2 = 5;
										continue;
									}
									goto IL_0514;
								case 5:
									((CultivationStoryComponent)(((CultivationComponent)(<cultivationComp>5__3)).StoryComp())).TriggerSpecialNightInviteBubbles();
									goto IL_0514;
								case 1:
									if (((CultivationComponent)(<cultivationComp>5__3)).GetScheduleStage() == <scheduleStage>5__5)
									{
										num2 = 0;
										continue;
									}
									goto IL_0514;
								case 2:
									if (((GameObject)(cultivationBubblePanel.OwnerGameObject)).activeInHierarchy)
									{
										num2 = 1;
										continue;
									}
									goto IL_0514;
								default:
									<>7__wrap7 = default;
									if (<scheduleStage>5__5 == (cfg.Cultivation.EScheduleStageType)90)
									{
										num2 = 2;
										continue;
									}
									goto IL_0514;
								case 3:
									{
										((StoryComponent)(<storyComp>5__2)).ClearTriggerBubbleDialogue();
										break;
									}
									IL_0514:
									num2 = 3;
									continue;
								}
								break;
							}
							end_IL_0226:;
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<__characters>5__7/*cast due to constrained. prefix*/).Dispose();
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
					<>1__state = -2;
					<storyComp>5__2 = null;
					<cultivationComp>5__3 = null;
					<__characters>5__7 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<storyComp>5__2 = null;
				<cultivationComp>5__3 = null;
				<__characters>5__7 = default;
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
		private struct <PlayCharacterDialogAsync>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCharacterData character;

			public cfg.Cultivation.EActionStage scheduleAction;

			public StoryComponent storyComp;

			public int scheduleID;

			public CultivationBubblePanel <>4__this;

			private List<BubbleDialogue>.Enumerator <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubblePanel cultivationBubblePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00ad;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							List<BubbleDialogue> list = ((StoryComponent)(storyComp)).GetCharacterTriggerBubble((scheduleID), (cfg.Cultivation.EActionStage)((int)scheduleAction), (CultivationCharacterData)(character));
							<>7__wrap1 = list.GetEnumerator();
							break;
						}
						default:
							if (CultivationStoryUtil.CanShowDialogBubble((CultivationCharacterData)(character), (cfg.Cultivation.EActionStage)((int)scheduleAction)))
							{
								goto IL_00a3;
							}
							goto end_IL_0034;
						}
						goto IL_00ad;
						IL_00a3:
						num2 = 1;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_029d:
					switch (0)
					{
					default:
						<>7__wrap1 = default;
						break;
					}
					goto end_IL_002b;
					IL_00ad:
					try
					{
						if (num != 0)
						{
							goto IL_00e0;
						}
						num2 = 0;
						goto IL_00b6;
						IL_00b6:
						ETTask eTTask = default;
						BubbleDialogue current = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = ((ETTask)(((CultivationBubblePanel)(cultivationBubblePanel)).PlayNewDialogItemAsync((character.StoryCharacterID), (BubbleDialogue)(current), (cfg.Cultivation.EActionStage)((int)scheduleAction), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_00f6;
							default:
								current = <>7__wrap1.Current;
								if (current != null)
								{
									num2 = 4;
									continue;
								}
								break;
							case 2:
								((ETTask)(eTTask)).GetResult();
								if (cultivationBubblePanel._destroyed)
								{
									goto end_IL_00b6;
								}
								num2 = 1;
								continue;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								if (!<>7__wrap1.MoveNext())
								{
									goto IL_029d;
								}
								num2 = 3;
								continue;
							case 1:
								if (!cultivationBubblePanel._dialogDetailItems.ContainsKey(character.StoryCharacterID))
								{
									break;
								}
								goto end_IL_00b6;
							case 0:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00f6;
								}
								IL_00f6:
								num2 = 2;
								continue;
							}
							goto IL_00e0;
							continue;
							end_IL_00b6:
							break;
						}
						goto end_IL_00ad;
						IL_00e0:
						num2 = 6;
						goto IL_00b6;
						end_IL_00ad:;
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
									goto IL_0263;
								}
								break;
							case 0:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0263:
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
		private struct <PlayNewDialogItemAsync>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationBubblePanel <>4__this;

			public int characterId;

			public bool refreshIfExists;

			public BubbleDialogue bubble;

			public cfg.Cultivation.EActionStage actionStage;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubblePanel cultivationBubblePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 10);
					CultivationDialogDetailItem cultivationDialogDetailItem = default;
					RectTransform value2 = default;
					YIUIFramework.PooledObject<CultivationDialogDetailItem> value = default;
					ETTask<YIUIFramework.PooledObject<CultivationDialogDetailItem>> eTTask = default;
					YIUIFramework.PooledObject<CultivationDialogDetailItem> value3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							int key = ((CultivationDialogDetailItem)(cultivationDialogDetailItem)).GetPosition();
							num2 = ((!cultivationBubblePanel._dialogItemRootComponents.TryGetValue(key, out value2)) ? 2 : 5);
							continue;
						}
						case 3:
							value = ((ETTask<YIUIFramework.PooledObject<CultivationDialogDetailItem>>)(eTTask)).GetResult();
							cultivationDialogDetailItem = ((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Instance;
							num2 = (cultivationBubblePanel._destroyed ? 1 : 9);
							continue;
						case 9:
							num2 = ((!cultivationBubblePanel._dialogDetailItems.TryGetValue(characterId, out value3)) ? 12 : 0);
							continue;
						case 2:
							((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Release();
							break;
						case 1:
							((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Release();
							break;
						case 12:
							((UIBase)(cultivationDialogDetailItem)).SetActive((((byte)(0))) != 0);
							num2 = (((CultivationDialogDetailItem)(cultivationDialogDetailItem)).InitData((BubbleDialogue)(bubble), (cfg.Cultivation.EActionStage)((int)actionStage)) ? 4 : 8);
							continue;
						case 0:
							((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Release();
							if (!refreshIfExists)
							{
								break;
							}
							num2 = 6;
							continue;
						case 7:
							eTTask = (ETTask<YIUIFramework.PooledObject<CultivationDialogDetailItem>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e4;
						case 6:
							((CultivationDialogDetailItem)(((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value3)))->Instance)).RefreshData((BubbleDialogue)(bubble), (cfg.Cultivation.EActionStage)((int)actionStage));
							break;
						case 8:
							((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Release();
							break;
						default:
							eTTask = ((ETTask<YIUIFramework.PooledObject<CultivationDialogDetailItem>>)(((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).AcquireAsync<CultivationDialogDetailItem>((default)))).GetAwaiter();
							if (!((ETTask<YIUIFramework.PooledObject<CultivationDialogDetailItem>>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_01e4;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								cultivationDialogDetailItem.PlayFinished = cultivationBubblePanel.OnDialogDetailPlayFinished;
								cultivationBubblePanel._dialogDetailItems[characterId] = value;
								((Transform)(cultivationDialogDetailItem.OwnerRectTransform)).SetParent((Transform)(value2), (((byte)(0))) != 0);
								((ETTask)(((CultivationDialogDetailItem)(cultivationDialogDetailItem)).OnPlayAnimator())).Coroutine();
								break;
							}
							IL_01e4:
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
		private struct <RefreshEntryBubblesAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationBubblePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubblePanel cultivationBubblePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							eTTask = ((ETTask<bool>)(((CultivationBubblePanel)(cultivationBubblePanel)).MatchEntryBubblesAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ab;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 2:
							{
								((CultivationBubblePanel)(cultivationBubblePanel)).UpdateEntryBubbleRootPosition();
								((CultivationBubblePanel)(cultivationBubblePanel)).OnShowEntryBubble((default));
								break;
							}
							IL_00ab:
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

		private Dictionary<int, RectTransform> _dialogItemRootComponents = new Dictionary<int, RectTransform>();

		private readonly Dictionary<int, Transform> _dialogItemRoots = new Dictionary<int, Transform>();

		private readonly Dictionary<int, Transform> _storyBubbleRoots = new Dictionary<int, Transform>();

		private PooledUIElementCollection<CultivationStoryBubbleItem> _storyBubbles;

		private PooledUIElementCollection<CultivationRPStoryBubbleItem> _rpBubbles;

		private readonly Dictionary<int, YIUIFramework.PooledObject<CultivationDialogDetailItem>> _dialogDetailItems = new Dictionary<int, YIUIFramework.PooledObject<CultivationDialogDetailItem>>();

		private bool _destroyed;

		private bool _showDeferred;

		protected override void Initialize()
		{
			((CultivationBubblePanel)(this)).InitDialogItemRootComponents();
			_storyBubbles = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<CultivationStoryBubbleItem>((UIBase)(this));
			_rpBubbles = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<CultivationRPStoryBubbleItem>((UIBase)(this));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_CultivationRefreshEntryBubble>)(new Action<Evt_UI_CultivationRefreshEntryBubble>(OnRefreshEntryBubble)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_CultivationShowEntryBubble>)(new Action<Evt_UI_CultivationShowEntryBubble>(OnShowEntryBubble)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_CultivationHideEntryBubble>)(new Action<Evt_UI_CultivationHideEntryBubble>(OnHideEntryBubble)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_CultivationShow0Finished>)(new Action<Evt_UI_CultivationShow0Finished>(OnShow0Finished)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_BubbleDialogueRefresh>)(new Action<Evt_BubbleDialogueRefresh>(OnBubbleDialogueRefresh)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_CultivationBubbleStoryChanged>)(new Action<Evt_CultivationBubbleStoryChanged>(OnBubbleStoryChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_CultivationInteract_StopCutscene>)(new Action<Evt_CultivationInteract_StopCutscene>(OnCultivationInteract)), (((byte)(0))) != 0);
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(MonoUpdate)));
		}

		protected override void OnDisable()
		{
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(MonoUpdate)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_CultivationRefreshEntryBubble>)(new Action<Evt_UI_CultivationRefreshEntryBubble>(OnRefreshEntryBubble)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_CultivationShowEntryBubble>)(new Action<Evt_UI_CultivationShowEntryBubble>(OnShowEntryBubble)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_CultivationHideEntryBubble>)(new Action<Evt_UI_CultivationHideEntryBubble>(OnHideEntryBubble)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_CultivationShow0Finished>)(new Action<Evt_UI_CultivationShow0Finished>(OnShow0Finished)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_BubbleDialogueRefresh>)(new Action<Evt_BubbleDialogueRefresh>(OnBubbleDialogueRefresh)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_CultivationBubbleStoryChanged>)(new Action<Evt_CultivationBubbleStoryChanged>(OnBubbleStoryChanged)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_CultivationInteract_StopCutscene>)(new Action<Evt_CultivationInteract_StopCutscene>(OnCultivationInteract)));
		}

		protected override void OnDestroy()
		{
			_destroyed = (byte)(1) != 0;
			((CultivationBubblePanel)(this)).ReleaseAllDialogItems();
			_storyBubbleRoots.Clear();
			_dialogItemRoots.Clear();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__4))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		public unsafe ETTask<bool> OnOpen(bool showBubble)
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.showBubble = showBubble;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_OnPhoneVisibleChange>)(new Action<Evt_OnPhoneVisibleChange>(OnPhoneVisibleChange)));
		}

		private void InitDialogItemRootComponents()
		{
			_dialogItemRootComponents = new Dictionary<int, RectTransform>
			{
				{
					0,
					((CultivationBubblePanelBase)(this)).u_ComItemRoot_0RectTransform
				},
				{
					1,
					((CultivationBubblePanelBase)(this)).u_ComItemRoot_1RectTransform
				},
				{
					2,
					((CultivationBubblePanelBase)(this)).u_ComItemRoot_2RectTransform
				},
				{
					3,
					((CultivationBubblePanelBase)(this)).u_ComItemRoot_3RectTransform
				}
			};
			((CultivationBubblePanel)(this)).SetDialogItemRootComponentActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void SetDialogItemRootComponentActive(bool active)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, RectTransform>.Enumerator enumerator = _dialogItemRootComponents.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						var (num3, _) = enumerator.Current;
						((CultivationBubblePanel)(this)).SetDialogItemRootComponentActive((num3), ((active ? ((byte)1) : ((byte)0))) != 0);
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
			}
		}

		private void SetDialogItemRootComponentActive(int position, bool active)
		{
			int num = 0;
			RectTransform value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_dialogItemRootComponents.TryGetValue(position, out value))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(value)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void OnRefreshEntryBubble(Evt_UI_CultivationRefreshEntryBubble evt)
		{
			_storyBubbleRoots.Clear();
			((ETTask)(((CultivationBubblePanel)(this)).RefreshEntryBubblesAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshEntryBubblesAsync>d__19))]
		private unsafe ETTask RefreshEntryBubblesAsync()
		{
			<RefreshEntryBubblesAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<MatchEntryBubblesAsync>d__20))]
		private unsafe ETTask<bool> MatchEntryBubblesAsync()
		{
			<MatchEntryBubblesAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CollectEntryBubbleData(List<CultivationBubbleLogicStoryData> storyData, List<CultivationRPBubbleItemData> rpData)
		{
			switch (0)
			{
			default:
			{
				CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(cultivationComponent)).StoryComp();
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetInteractableCharacters().GetEnumerator();
				CultivationCharacterData current = default;
				CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData = default;
				CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData2 = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							cultivationBubbleLogicStoryData = ((CultivationStoryComponent)(cultivationStoryComponent)).GetBubbleLogicStory((cfg.ip_character.IPCharacterEnum)((int)current.IP), (Func<CultivationBubbleLogicStoryData, bool>)(new Func<CultivationBubbleLogicStoryData, bool>(CultivationStoryUtil.IsPendingNormalBubble)));
							if (cultivationBubbleLogicStoryData != null)
							{
								num = 3;
								continue;
							}
							goto IL_0175;
						case 4:
						{
							CultivationRPBubbleItemData cultivationRPBubbleItemData = new CultivationRPBubbleItemData
							{
								TextID = cultivationBubbleLogicStoryData2.TextID,
								BubbleType = ((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData2)).BubbleType
							};
							((CultivationRPBubbleItemData)(cultivationRPBubbleItemData)).LogicID = (((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData2)).LogicID);
							((CultivationRPBubbleItemData)(cultivationRPBubbleItemData)).Owner = (cfg.ip_character.IPCharacterEnum)((int)((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData2)).Owner);
							rpData.Add(cultivationRPBubbleItemData);
							break;
						}
						case 2:
							cultivationBubbleLogicStoryData2 = ((CultivationStoryComponent)(cultivationStoryComponent)).GetBubbleLogicStory((cfg.ip_character.IPCharacterEnum)((int)current.IP), (Func<CultivationBubbleLogicStoryData, bool>)(new Func<CultivationBubbleLogicStoryData, bool>(CultivationStoryUtil.IsPendingRPBubble)));
							if (cultivationBubbleLogicStoryData2 != null)
							{
								num = 4;
								continue;
							}
							break;
						case 3:
							storyData.Add(cultivationBubbleLogicStoryData);
							goto IL_0175;
						case 0:
							{
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							IL_0175:
							num = 2;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		private void SetStoryBubbleData(CultivationBubbleLogicStoryData data, CultivationStoryBubbleItem item, int index)
		{
			((CultivationStoryBubbleItem)(item)).Data = (ICultivationBubbleTag)(data);
			((CultivationStoryBubbleItem)(item)).Update();
		}

		private void SetRPBubbleData(CultivationRPBubbleItemData data, CultivationRPStoryBubbleItem item, int index)
		{
			((CultivationRPStoryBubbleItem)(item)).Data = (ICultivationBubbleTag)(data);
			((CultivationRPStoryBubbleItem)(item)).Update();
		}

		private void SetEntryBubblesVisible(bool active)
		{
			CultivationBubblePanel.SetEntryBubblesVisible((IReadOnlyList<ICultivationBubbleItem>)(_storyBubbles), ((active ? ((byte)1) : ((byte)0))) != 0);
			CultivationBubblePanel.SetEntryBubblesVisible((IReadOnlyList<ICultivationBubbleItem>)(_rpBubbles), ((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private static void SetEntryBubblesVisible(IReadOnlyList<ICultivationBubbleItem> items, bool active)
		{
			int num2 = default;
						goto __obf_state_800_default;
			__obf_state_800_default:
				num2 = 0;
				goto IL_001a;
			__obf_state_800_1:
				if (num2 < items.Count)
				{
					goto __obf_state_800_0;
				}
				return;
			__obf_state_800_0:
				{
					((GameObject)(((ICultivationBubbleItem)(items[num2])).Owner)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_800_1;


		}

		private int GetPosition(ICultivationBubbleTag data)
		{
			int num = 8;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationRPBubbleItemData cultivationRPBubbleItemData = default;
			CultivationCharacterData cultivationCharacterData3 = default;
			CultivationDialogDetailItemData cultivationDialogDetailItemData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CultivationCharacterData cultivationCharacterData2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).Owner));
					if (cultivationCharacterData2 == null)
					{
						cultivationCharacterData = cultivationCharacterData2;
						num = 7;
					}
					else
					{
						cultivationCharacterData = cultivationCharacterData2;
						num = 4;
					}
					break;
				}
				case 7:
					return -1;
				case 9:
				{
					CultivationCharacterData cultivationCharacterData4 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((CultivationRPBubbleItemData)(cultivationRPBubbleItemData)).Owner));
					if (cultivationCharacterData4 == null)
					{
						cultivationCharacterData3 = cultivationCharacterData4;
						num = 2;
					}
					else
					{
						cultivationCharacterData3 = cultivationCharacterData4;
						num = 0;
					}
					break;
				}
				case 0:
					return cultivationCharacterData3.Position;
				case 2:
					return -1;
				case 3:
					cultivationRPBubbleItemData = data as CultivationRPBubbleItemData;
					if (cultivationRPBubbleItemData != null)
					{
						num = 9;
						break;
					}
					return -1;
				case 6:
					cultivationDialogDetailItemData = data as CultivationDialogDetailItemData;
					num = ((cultivationDialogDetailItemData != null) ? 5 : 3);
					break;
				default:
					cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
					cultivationBubbleLogicStoryData = data as CultivationBubbleLogicStoryData;
					num = ((cultivationBubbleLogicStoryData == null) ? 6 : 1);
					break;
				case 4:
					return cultivationCharacterData.Position;
				case 5:
					return cultivationDialogDetailItemData.Position - (1);
				}
			}
		}

		private void OnShowEntryBubble(Evt_UI_CultivationShowEntryBubble evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					_showDeferred = (byte)(1) != 0;
					((CultivationBubblePanel)(this)).SetEntryBubblesVisible((((byte)(0))) != 0);
					return;
				default:
					num = (CultivationShow0Tracker.HasPending ? 2 : 1);
					break;
				case 1:
				{
					_showDeferred = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
					int num2 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetEditingCharacterPosition();
					bool flag = ((CultivationScheduleComponent)(cultivationScheduleComponent)).IsEditingCharacter();
					((CultivationBubblePanel)(this)).ShowEntryBubbles((IReadOnlyList<ICultivationBubbleItem>)(_storyBubbles), (num2), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((CultivationBubblePanel)(this)).ShowEntryBubbles((IReadOnlyList<ICultivationBubbleItem>)(_rpBubbles), (num2), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
			}
		}

		private void ShowEntryBubbles(IReadOnlyList<ICultivationBubbleItem> items, int editingPosition, bool isFocusing)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<ICultivationBubbleItem> enumerator = items.GetEnumerator();
				ICultivationBubbleItem current = default;
				while (true)
				{
					int num = 4;
					while (true)
					{
						switch (num)
						{
						case 4:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						case 2:
							((ETTask)(((ICultivationBubbleItem)(current)).PlayShowAnimation())).Coroutine();
							break;
						default:
							current = enumerator.Current;
							if (isFocusing)
							{
								num = 0;
								continue;
							}
							goto IL_0080;
						case 3:
							((ETTask)(((ICultivationBubbleItem)(current)).PlayHideAnimation())).Coroutine();
							break;
						case 0:
							{
								if (((CultivationBubblePanel)(this)).GetPosition((ICultivationBubbleTag)(((ICultivationBubbleItem)(current)).Data)) == editingPosition)
								{
									goto IL_0080;
								}
								num = 3;
								continue;
							}
							IL_0080:
							num = 2;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		private void OnHideEntryBubble(Evt_UI_CultivationHideEntryBubble evt)
		{
			_showDeferred = (byte)(0) != 0;
			CultivationBubblePanel.HideEntryBubbles((IReadOnlyList<ICultivationBubbleItem>)(_storyBubbles));
			CultivationBubblePanel.HideEntryBubbles((IReadOnlyList<ICultivationBubbleItem>)(_rpBubbles));
		}

		private void OnShow0Finished(Evt_UI_CultivationShow0Finished evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_showDeferred)
					{
						return;
					}
					break;
				case 1:
					((CultivationBubblePanel)(this)).OnShowEntryBubble((default));
					return;
				}
				num = 1;
			}
		}

		private static void HideEntryBubbles(IReadOnlyList<ICultivationBubbleItem> items)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((ICultivationBubbleItem)(items[num2])).PlayHideAnimation())).Coroutine();
					num2 += 1;
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					if (num2 >= items.Count)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		private void OnCharacterPositionChanged(Evt_CultivationCharacterPositionChanged evt)
		{
			_storyBubbleRoots.Clear();
			((ETTask)(((CultivationBubblePanel)(this)).RefreshEntryBubblesAsync())).Coroutine();
			((CultivationBubblePanel)(this)).UpdateEntryBubbleRootPosition();
		}

		private void OnCharacterFormChanged(Evt_CultivationCharacterFormChanged evt)
		{
			_storyBubbleRoots.Clear();
			((ETTask)(((CultivationBubblePanel)(this)).RefreshEntryBubblesAsync())).Coroutine();
			((CultivationBubblePanel)(this)).UpdateEntryBubbleRootPosition();
		}

		private void OnBubbleStoryChanged(Evt_CultivationBubbleStoryChanged evt)
		{
			((ETTask)(((CultivationBubblePanel)(this)).RefreshEntryBubblesAsync())).Coroutine();
		}

		private void OnCultivationInteract(Evt_CultivationInteract_StopCutscene obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj.CharacterPosition == -1)
					{
						return;
					}
					break;
				case 1:
					((CultivationBubblePanel)(this)).ReleaseAllDialogItems();
					return;
				}
				num = 1;
			}
		}

		private unsafe void OnDialogDetailPlayFinished(CultivationDialogDetailItem item)
		{
			if (item == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				Dictionary<int, YIUIFramework.PooledObject<CultivationDialogDetailItem>>.Enumerator enumerator = _dialogDetailItems.GetEnumerator();
				try
				{
					KeyValuePair<int, YIUIFramework.PooledObject<CultivationDialogDetailItem>> current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 2:
							{
								YIUIFramework.PooledObject<CultivationDialogDetailItem> value = current.Value;
								_dialogDetailItems.Remove(current.Key);
								((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Release();
								return;
							}
							}
							current = enumerator.Current;
							YIUIFramework.PooledObject<CultivationDialogDetailItem> value2 = current.Value;
							if (((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value2)))->Instance != item)
							{
								break;
							}
							num = 2;
						}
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
			}
		}

		private unsafe void ReleaseAllDialogItems()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_dialogDetailItems.Count == 0)
					{
						return;
					}
					break;
				case 0:
				{
					Dictionary<int, YIUIFramework.PooledObject<CultivationDialogDetailItem>>.Enumerator enumerator = _dialogDetailItems.GetEnumerator();
					try
					{
						while (true)
						{
							IL_006f:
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
									goto end_IL_004a;
								}
								YIUIFramework.PooledObject<CultivationDialogDetailItem> value = enumerator.Current.Value;
								((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Release();
								goto IL_006f;
								continue;
								end_IL_004a:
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
					}
					_dialogDetailItems.Clear();
					return;
				}
				}
				num = 0;
			}
		}

		private void OnPhoneVisibleChange(Evt_OnPhoneVisibleChange evt)
		{
			((GameObject)(OwnerGameObject)).SetActive(((((evt.IsVisible ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void PlayDialogBubble()
		{
			((ETTask)(((CultivationBubblePanel)(this)).PlayBubbleDialogueAsync())).Coroutine();
		}

		private unsafe void OnBubbleDialogueRefresh(Evt_BubbleDialogueRefresh obj)
		{
			int num = 2;
			int num2 = default;
			YIUIFramework.PooledObject<CultivationDialogDetailItem> value = default;
			BubbleDialogue bubbleDialogue = default;
			cfg.Cultivation.EActionStage eActionStage = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationCharacterData cultivationCharacterData2 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((!_dialogDetailItems.TryGetValue(num2, out value)) ? 5 : 8);
					break;
				case 10:
					if (((BubbleDialogue)(bubbleDialogue)).Stage == eActionStage)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					if (!CultivationStoryUtil.CanShowDialogBubble((CultivationCharacterData)(cultivationCharacterData), (cfg.Cultivation.EActionStage)((int)eActionStage)))
					{
						return;
					}
					num = 9;
					break;
				default:
					bubbleDialogue = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList.Find((BubbleDialogue x) => ((BubbleDialogue)(x)).ID == obj.BubbleId);
					if (bubbleDialogue == null)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					num2 = 0;
					num = ((((BubbleDialogue)(bubbleDialogue)).Position != (Position)(4)) ? 7 : 11);
					break;
				case 8:
					((CultivationDialogDetailItem)(((YIUIFramework.PooledObject<CultivationDialogDetailItem>*)((nint)(&value)))->Instance)).RefreshData((BubbleDialogue)(bubbleDialogue), (cfg.Cultivation.EActionStage)((int)eActionStage));
					return;
				case 6:
					num2 = cultivationCharacterData2.StoryCharacterID;
					goto IL_0083;
				case 7:
					cultivationCharacterData2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByPosition(((int)((BubbleDialogue)(bubbleDialogue)).Position));
					if (cultivationCharacterData2 != null)
					{
						num = 6;
						break;
					}
					goto IL_0083;
				case 3:
					cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByStoryID((num2));
					if (cultivationCharacterData == null)
					{
						return;
					}
					num = 0;
					break;
				case 11:
					num2 = ((BubbleDialogue)(bubbleDialogue)).Charater;
					goto IL_0083;
				case 4:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					int num3 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
					cfg.Cultivation.EScheduleStageType eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					eActionStage = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					if (((BubbleDialogue)(bubbleDialogue)).ScheduleID != num3)
					{
						return;
					}
					num = 10;
					break;
				}
				case 5:
					{
						((ETTask)(((CultivationBubblePanel)(this)).PlayNewDialogItemAsync((num2), (BubbleDialogue)(bubbleDialogue), (cfg.Cultivation.EActionStage)((int)eActionStage), (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_0083:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayNewDialogItemAsync>d__41))]
		private unsafe ETTask PlayNewDialogItemAsync(int characterId, BubbleDialogue bubble, cfg.Cultivation.EActionStage actionStage, bool refreshIfExists)
		{
			<PlayNewDialogItemAsync>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.characterId = characterId;
			obj.bubble = bubble;
			obj.actionStage = actionStage;
			obj.refreshIfExists = refreshIfExists;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayBubbleDialogueAsync>d__42))]
		private unsafe ETTask PlayBubbleDialogueAsync()
		{
			<PlayBubbleDialogueAsync>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCharacterDialogAsync>d__43))]
		private unsafe ETTask PlayCharacterDialogAsync(StoryComponent storyComp, CultivationCharacterData character, int scheduleID, cfg.Cultivation.EActionStage scheduleAction)
		{
			<PlayCharacterDialogAsync>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.storyComp = storyComp;
			obj.character = character;
			obj.scheduleID = scheduleID;
			obj.scheduleAction = scheduleAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void MonoUpdate()
		{
			((CultivationBubblePanel)(this)).UpdateEntryBubbleRootPosition();
			((CultivationBubblePanel)(this)).UpdateDialogItemRootPosition();
		}

		private void UpdateEntryBubbleRootPosition()
		{
			bool flag = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).IsEditingCharacter();
			int num = ((CultivationBubblePanel)(this)).UpdateEntryBubblePositions((IReadOnlyList<ICultivationBubbleItem>)(_rpBubbles), (EHeadHudSlot)(1), ((flag ? ((byte)1) : ((byte)0))) != 0, (0));
			((CultivationBubblePanel)(this)).UpdateEntryBubblePositions((IReadOnlyList<ICultivationBubbleItem>)(_storyBubbles), (EHeadHudSlot)(0), ((flag ? ((byte)1) : ((byte)0))) != 0, (num));
		}

		private int UpdateEntryBubblePositions(IReadOnlyList<ICultivationBubbleItem> items, EHeadHudSlot slot, bool isFocusing, int visibleRPPositions = 0)
		{
			ICultivationBubbleItem cultivationBubbleItem = default;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			Transform value = default;
						goto __obf_state_801_default;
			__obf_state_801_3:
				if (((GameObject)(((ICultivationBubbleItem)(cultivationBubbleItem)).Owner)).activeInHierarchy)
				{
					goto __obf_state_801_8;
				}
				goto IL_0227;
			__obf_state_801_1:
				if (num2 < 4)
				{
					goto __obf_state_801_0;
				}
				goto IL_0227;
			__obf_state_801_default:
				num4 = ExprUtility.Multiply((-1691519837), (0));
				num3 = 0;
				goto IL_01f8;
			__obf_state_801_7:
				{
					num5 = (1) << (num2 & (31));
					bool flag = (uint)(visibleRPPositions & num5) > (uint)ExprUtility.Multiply((-1691519837), (0));
					((ICultivationBubbleItem)(cultivationBubbleItem)).SetAnchoredPosition((CultivationHeadHudLayout.GetSlotAnchoredPosition((num2), (EHeadHudSlot)((int)slot), (Transform)(value), ((isFocusing ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0)));
					if (slot == (EHeadHudSlot)(1))
					{
						goto __obf_state_801_3;
					}
					goto IL_0227;
				}
			__obf_state_801_8:
				num4 |= num5;
				goto IL_0227;
			__obf_state_801_6:
				if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(null))
				{
					goto __obf_state_801_7;
				}
				goto IL_0227;
			__obf_state_801_2:
				value = ((CultivationBubblePanel)(this)).GetStoryBubbleRoot((num2));
				_storyBubbleRoots[num2] = value;
				goto IL_005f;
			__obf_state_801_5:
				cultivationBubbleItem = items[num3];
				num2 = ((CultivationBubblePanel)(this)).GetPosition((ICultivationBubbleTag)(((ICultivationBubbleItem)(cultivationBubbleItem)).Data));
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_801_1;
				}
				goto IL_0227;
			__obf_state_801_11:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_01f8;
			__obf_state_801_10:
				if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(null))
				{
					goto IL_005f;
				}
				goto IL_0126;
			__obf_state_801_9:
				if (num3 < items.Count)
				{
					goto __obf_state_801_5;
				}
				return num4;
			__obf_state_801_0:
				{
					if (_storyBubbleRoots.TryGetValue(num2, out value))
					{
						goto __obf_state_801_10;
					}
					goto IL_0126;
				}
			IL_01f8:
				goto __obf_state_801_9;
			IL_0126:
				goto __obf_state_801_2;
			IL_005f:
				goto __obf_state_801_6;
			IL_0227:
				goto __obf_state_801_11;


		}

		private void UpdateDialogItemRootPosition()
		{
			int num = 0;
			Vector2 vector2 = default;
			Vector2 vector3 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			int position = default;
			RectTransform value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					vector2 = vector3;
					goto IL_009b;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					bool flag = ((CultivationScheduleComponent)(cultivationScheduleComponent)).IsEditingCharacter();
					if (CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage())) != (cfg.Cultivation.EActionStage)(1))
					{
						vector2 = CultivationConstants.DialogItemShiftOverview;
						goto IL_009b;
					}
					vector3 = ((!flag) ? CultivationConstants.DialogItemShiftOverview : CultivationConstants.DialogItemShiftFocus);
					num = 2;
					break;
				}
				case 1:
					{
						using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator();
						while (true)
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								default:
									position = enumerator.Current.Position;
									if (_dialogItemRootComponents.TryGetValue(position, out value))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									_dialogItemRoots.TryAdd(position, null);
									if ((UnityEngine.Object)(_dialogItemRoots[position]) == (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									goto IL_0173;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								case 3:
									if (!(UnityEngine.Object)(_dialogItemRoots[position]) == (UnityEngine.Object)(null))
									{
										num = 5;
										continue;
									}
									break;
								case 5:
								{
									Vector2 vector = ((UICameraMgr)(UICameraMgr.Instance)).WorldToLocalPoint((((Transform)(_dialogItemRoots[position])).position));
									vector = (vector) - (vector2);
									((RectTransform)(value)).anchoredPosition = (vector);
									break;
								}
								case 2:
									{
										_dialogItemRoots[position] = ((CultivationBubblePanel)(this)).GetDialogItemRoot((position));
										goto IL_0173;
									}
									IL_0173:
									num = 3;
									continue;
								}
								break;
							}
						}
					}
					IL_009b:
					num = 1;
					break;
				}
			}
		}

		private Transform GetStoryBubbleRoot(int position)
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = ((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).GetCharacterModelByPosition((position));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head"));
				}
				num = 0;
			}
		}

		private Transform GetDialogItemRoot(int position)
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = ((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).GetCharacterModelByPosition((position));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head"));
				}
				num = 0;
			}
		}
	}
}
