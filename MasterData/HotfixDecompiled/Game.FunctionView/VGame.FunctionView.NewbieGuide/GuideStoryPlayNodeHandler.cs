namespace VGame.FunctionView.NewbieGuide
{
	public class GuideStoryPlayNodeHandler : AGuideFlowNodeHandler<GuideStoryPlayNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public bool finishedNaturally;

			public bool reloadStandby;

			public bool waitStoryFinish;

			public Scene scene;

			public int logicId;

			internal void <ExecAsync>b__0(LogicFinishInfo _)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (!waitStoryFinish)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						((ETTask)(GuideStoryPlayNodeHandler.FinishCultivationStoryAfterCleanupAndUnfreezeAsync((Scene)(scene), (logicId)))).Coroutine();
						return;
					}
					finishedNaturally = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (reloadStandby)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideStoryPlayNode node;

			public Flow flow;

			public GuideStoryPlayNodeHandler <>4__this;

			private <>c__DisplayClass1_0 <>8__1;

			private bool <unfreezeInFinally>5__2;

			private object <>7__wrap2;

			private int <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideStoryPlayNodeHandler guideStoryPlayNodeHandler = <>4__this;
				try
				{
					List<PlayStoryData> list = default;
					Action<LogicFinishInfo> action = default;
					ETTask eTTask = default;
					object obj12 = default;
					int num2;
					switch (num)
					{
					default:
					{
						num2 = 0;
						StoryComponent storyComponent = default;
						object obj2 = default;
						Scene scene = default;
						CStoryLogicParam current = default;
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 4:
								storyComponent = (StoryComponent)obj2;
								list = new List<PlayStoryData>();
								if (storyComponent != null)
								{
									num2 = 3;
									continue;
								}
								break;
							default:
							{
								<>8__1 = new <>c__DisplayClass1_0();
								node.cachedFlow = flow;
								<>8__1.scene = YIUIComponent.ClientScene;
								Scene scene2 = <>8__1.scene;
								if (scene2 == null)
								{
									scene = scene2;
									num2 = 1;
								}
								else
								{
									scene = scene2;
									num2 = 2;
								}
								continue;
							}
							case 2:
								obj = ((Entity)(scene)).GetComponent<StoryComponent>();
								goto IL_00f8;
							case 1:
								obj = null;
								goto IL_00f8;
							case 3:
								{
									List<CStoryLogicParam>.Enumerator enumerator = ((StoryComponent)(storyComponent)).GetStoryListFormLogicId((node.LogicID)).GetEnumerator();
									try
									{
										while (true)
										{
											IL_01cd:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (((CStoryLogicParam)(current)).StoryID > 0)
													{
														num2 = 2;
														continue;
													}
													break;
												case 0:
													if (!enumerator.MoveNext())
													{
														goto end_IL_012c;
													}
													num2 = 3;
													continue;
												case 2:
													list.Add(new PlayStoryData
													{
														StoryID = ((CStoryLogicParam)(current)).StoryID,
														LogicID = node.LogicID
													});
													break;
												default:
													current = enumerator.Current;
													if (current != null)
													{
														num2 = 1;
														continue;
													}
													break;
												}
												goto IL_01cd;
												continue;
												end_IL_012c:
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
													goto IL_0206;
												}
												break;
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_0206:
											num2 = 0;
										}
									}
									break;
								}
								IL_00f8:
								obj2 = obj;
								num2 = 4;
								continue;
							}
							break;
						}
						num2 = 1;
						<>c__DisplayClass1_0 obj5 = default;
						CultivationComponent cultivationComponent = default;
						<>c__DisplayClass1_0 obj9 = default;
						SystemDomainComponent systemDomainComponent2 = default;
						<>c__DisplayClass1_0 obj6 = default;
						int reloadStandby = default;
						<>c__DisplayClass1_0 obj4 = default;
						int num3 = default;
						while (true)
						{
							<>c__DisplayClass1_0 obj7;
							int num4;
							<>c__DisplayClass1_0 obj3;
							<>c__DisplayClass1_0 obj10;
							int num5;
							switch (num2)
							{
							default:
								num2 = ((list.Count == 0) ? 3 : 7);
								continue;
							case 4:
								obj7 = obj5;
								num4 = (CultivationUtil.IsStandbyStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage())) ? 1 : 0);
								goto IL_04aa;
							case 3:
								Log.Warning((string)(ZString.Format((string)("[新手引导] 播剧情节点：LogicID:{0} 无可播放剧情(表无配置/条件不满足/组件缺失)，按失败推进"), (node.LogicID))));
								((AGuideFlowNodeHandler<GuideStoryPlayNode>)(guideStoryPlayNodeHandler)).CallFailure((flow), (GuideStoryPlayNode)(node));
								goto end_IL_022f;
							case 0:
								obj3 = obj5;
								if (cultivationComponent != null)
								{
									obj5 = obj3;
									num2 = 4;
									continue;
								}
								goto IL_049c;
							case 5:
								obj10 = obj9;
								num5 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0470;
							case 8:
								obj10 = obj9;
								num5 = (((SystemDomainComponent)(systemDomainComponent2)).IsDomainActive((ESystemDomainType)(2)) ? 1 : 0);
								goto IL_0470;
							case 7:
							{
								Log.Info((string)(ZString.Format((string)("[新手引导] 播剧情节点：开始播放 LogicID:{0} 剧情数:{1} 等待播完:{2}"), (node.LogicID), (list.Count), ((node.WaitStoryFinish ? ((byte)1) : ((byte)0))) != 0)));
								<>8__1.waitStoryFinish = node.WaitStoryFinish;
								<>8__1.logicId = node.LogicID;
								cultivationComponent = ((Entity)(<>8__1.scene)).CultivationComp();
								<>c__DisplayClass1_0 obj8 = <>8__1;
								SystemDomainComponent systemDomainComponent = ((Entity)(<>8__1.scene)).SystemDomainComp();
								if (systemDomainComponent == null)
								{
									systemDomainComponent2 = systemDomainComponent;
									obj9 = obj8;
									num2 = 5;
								}
								else
								{
									systemDomainComponent2 = systemDomainComponent;
									obj9 = obj8;
									num2 = 8;
								}
								continue;
							}
							case 9:
								obj7 = obj5;
								num4 = 0;
								goto IL_04aa;
							case 2:
								obj6.reloadStandby = (byte)reloadStandby != 0;
								<>8__1.finishedNaturally = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								action = (LogicFinishInfo _) =>
								{
																		goto __obf_state_400_default;
									__obf_state_400_default:
										<>8__1.finishedNaturally = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										if (!<>8__1.reloadStandby)
										{
											return;
										}
										goto __obf_state_400_0;
									__obf_state_400_0:
										if (<>8__1.waitStoryFinish)
										{
											return;
										}
										goto __obf_state_400_2;
									__obf_state_400_2:
										((ETTask)(GuideStoryPlayNodeHandler.FinishCultivationStoryAfterCleanupAndUnfreezeAsync((Scene)(<>8__1.scene), (<>8__1.logicId)))).Coroutine();
										return;


								};
								<unfreezeInFinally>5__2 = (byte)(0) != 0;
								<>7__wrap2 = null;
								<>7__wrap3 = 0;
								break;
							case 6:
								{
									obj3 = obj4;
									if (num3 != 0)
									{
										obj5 = obj3;
										num2 = 0;
										continue;
									}
									goto IL_049c;
								}
								IL_04aa:
								reloadStandby = num4;
								obj6 = obj7;
								num2 = 2;
								continue;
								IL_0470:
								num3 = num5;
								obj4 = obj10;
								num2 = 6;
								continue;
								IL_049c:
								obj5 = obj3;
								num2 = 9;
								continue;
							}
							goto case 0;
							continue;
							end_IL_022f:
							break;
						}
						goto end_IL_002b;
					}
					case 0:
						try
						{
							num2 = ((num == 0) ? 7 : 5);
							while (true)
							{
								switch (num2)
								{
								case 2:
									((ETTask)(eTTask)).GetResult();
									if (<>8__1.reloadStandby)
									{
										num2 = 0;
										break;
									}
									goto end_IL_04c4;
								case 6:
									eTTask = ((ETTask)(GuideStoryPlayNodeHandler.PlayStoryList((Scene)(<>8__1.scene), (List<PlayStoryData>)(list), ((<>8__1.waitStoryFinish ? ((byte)1) : ((byte)0))) != 0, (Action<LogicFinishInfo>)(action)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										break;
									}
									goto IL_0655;
								case 4:
									<unfreezeInFinally>5__2 = (byte)(0) != 0;
									goto end_IL_04c4;
								case 0:
									if (!<>8__1.waitStoryFinish)
									{
										num2 = 4;
										break;
									}
									goto end_IL_04c4;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 3:
									Log.LogInfo((string)("[Cultivation][PanelStack] Guide剧情冻结，LogicID={0}"), (<>8__1.logicId));
									((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).FreezePanelStackManagement((((byte)(1))) != 0);
									<unfreezeInFinally>5__2 = (byte)(1) != 0;
									GuideStoryPlayNodeHandler.NotifyCultivationStoryStart((Scene)(<>8__1.scene), (<>8__1.logicId));
									goto IL_04f0;
								default:
									if (<>8__1.reloadStandby)
									{
										num2 = 3;
										break;
									}
									goto IL_04f0;
								case 7:
									{
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0655;
									}
									IL_04f0:
									num2 = 6;
									break;
									IL_0655:
									num2 = 2;
									break;
								}
								continue;
								end_IL_04c4:
								break;
							}
						}
						catch (object obj11)
						{
							obj12 = 0 switch
							{
								_ => <>7__wrap2 = obj11, 
							};
						}
						goto case 1;
					case 1:
						try
						{
							num2 = 3;
							while (true)
							{
								switch (num2)
								{
								case 5:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 0:
									((ETTask)(eTTask)).GetResult();
									break;
								case 2:
									eTTask = ((ETTask)(GuideStoryPlayNodeHandler.FinishCultivationStoryAsync((Scene)(<>8__1.scene), (<>8__1.logicId)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_0797;
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0797;
								default:
									num2 = ((num == (1)) ? 4 : 1);
									continue;
								case 1:
									{
										if (<>8__1.reloadStandby & <>8__1.waitStoryFinish)
										{
											num2 = 2;
											continue;
										}
										break;
									}
									IL_0797:
									num2 = 0;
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
									if (<unfreezeInFinally>5__2)
									{
										num2 = 2;
										continue;
									}
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								case 2:
									Log.LogInfo((string)("[Cultivation][PanelStack] Guide剧情解冻，LogicID={0}"), (<>8__1.logicId));
									((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).UnfreezePanelStackManagement();
									break;
								}
								break;
							}
						}
						num2 = 11;
						break;
					case 2:
						num2 = 13;
						break;
					case 3:
						num2 = 4;
						break;
					}
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<>7__wrap2 = null;
							num2 = ((!<>8__1.waitStoryFinish) ? 7 : 1);
							continue;
						case 6:
							throw obj12;
						case 9:
							Log.Warning((string)(ZString.Format((string)("[新手引导] 播剧情节点：LogicID:{0} 未自然播完(配置缺失或被打断)，按失败推进"), (node.LogicID))));
							((AGuideFlowNodeHandler<GuideStoryPlayNode>)(guideStoryPlayNodeHandler)).CallFailure((flow), (GuideStoryPlayNode)(node));
							break;
						case 2:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_0b2b;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0b1f;
						case 10:
							eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideStoryPlayNode>)(guideStoryPlayNodeHandler)).CompleteAsync((flow), (GuideStoryPlayNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0b1f;
						case 3:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							num2 = (<>8__1.finishedNaturally ? 10 : 9);
							continue;
						case 14:
							((ETTask)(eTTask)).GetResult();
							break;
						case 7:
							eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideStoryPlayNode>)(guideStoryPlayNodeHandler)).CompleteAsync((flow), (GuideStoryPlayNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0a58;
						default:
							obj12 = <>7__wrap2;
							if (obj12 != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0b2b;
						case 5:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
						{
							Exception obj13 = obj12 as Exception;
							if (obj13 == null)
							{
								source = obj13;
								num2 = 6;
							}
							else
							{
								source = obj13;
								num2 = 2;
							}
							continue;
						}
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0a58;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0b1f:
							num2 = 14;
							continue;
							IL_0b2b:
							num2 = 0;
							continue;
							IL_0a58:
							num2 = 8;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <FinishCultivationStoryAfterCleanupAndUnfreezeAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public int logicId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 0 : 1);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(GuideStoryPlayNodeHandler.FinishCultivationStoryAsync((Scene)(scene), (logicId)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_00db;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00db;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_00db:
									num2 = 2;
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
									Log.LogInfo((string)("[Cultivation][PanelStack] Guide剧情解冻，LogicID={0}"), (logicId));
									((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).UnfreezePanelStackManagement();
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
		private struct <FinishCultivationStoryAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public int logicId;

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
						goto IL_0079;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (!((Entity)(this.scene)).IsDisposed)
							{
								break;
							}
							goto end_IL_002d;
						default:
							if (this.scene != null)
							{
								goto IL_003e;
							}
							goto end_IL_002d;
						}
						goto IL_0079;
						IL_003e:
						num2 = 1;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0079:
					try
					{
						num2 = ((num == 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0168;
							default:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = this.scene;
								TraceRt.ViewEnter((308364681));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0168;
							}
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0168:
								num2 = 2;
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
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								if (this.scene != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 2:
								((EventDispatcherComponent)(((Entity)(this.scene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CultivationLogicStoryPlayEnd
								{
									LogicID = logicId,
									IsGuideStory = ((byte)(1) != 0)
								}));
								break;
							case 1:
								if (!((Entity)(this.scene)).IsDisposed)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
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
		private struct <PlayStoryList>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public List<PlayStoryData> storyList;

			public Action<LogicFinishInfo> onLogicFinish;

			public bool waitStoryFinish;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ETTask eTTask = default;
					Evt_PlayStoryList evt_PlayStoryList = default;
					ref Evt_PlayStoryList reference2 = default;
					Scene scene2 = default;
					ET.EventSystem eventSystem2 = default;
					ET.EventSystem eventSystem3 = default;
					Scene scene3 = default;
					ref Evt_PlayStoryList reference3 = default;
					int playMode = default;
					while (true)
					{
						ET.EventSystem eventSystem;
						Scene scene;
						ref Evt_PlayStoryList reference;
						int num3;
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0198;
						default:
						{
							ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene5 = this.scene;
							evt_PlayStoryList = new Evt_PlayStoryList(new LogicStartArgs(storyList[0].LogicID, (ESystemType)(0), 0, 0, null, onLogicFinish, null, null, null, (byte)(0) != 0), storyList, null);
							if (!waitStoryFinish)
							{
								reference2 = ref evt_PlayStoryList;
								scene2 = scene5;
								eventSystem2 = eventSystem5;
								num2 = 4;
							}
							else
							{
								reference2 = ref evt_PlayStoryList;
								scene2 = scene5;
								eventSystem2 = eventSystem5;
								num2 = 1;
							}
							continue;
						}
						case 2:
						{
							ET.EventSystem eventSystem4 = eventSystem3;
							Scene scene4 = scene3;
							reference3.PlayMode = (EStoryPlayMode)playMode;
							evt_PlayStoryList.DisposeMode = (EStoryDisposeMode)2;
							Evt_PlayStoryList evt_PlayStoryList2 = evt_PlayStoryList;
							TraceRt.ViewEnter((226030021));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem4)).PublishAsync((Scene)(scene4), (evt_PlayStoryList2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0198;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							num3 = 0;
							goto IL_0217;
						case 4:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							num3 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0217;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0217:
							playMode = num3;
							reference3 = ref reference;
							scene3 = scene;
							eventSystem3 = eventSystem;
							num2 = 2;
							continue;
							IL_0198:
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

		protected override bool CheckFailure(GuideStoryPlayNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((node.LogicID > 0) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					Log.Warning((string)(ZString.Format((string)("[新手引导] 播剧情节点：LogicID 无效({0})，按失败推进"), (node.LogicID))));
					return (byte)(1) != 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideStoryPlayNode node)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideStoryPlayNodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void NotifyCultivationStoryStart(Scene scene, int logicId)
		{
			((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CultivationLogicStoryPlayStart
			{
				LogicID = logicId,
				IsGuideStory = ((byte)(1) != 0)
			}));
		}

		[AsyncStateMachine(typeof(<FinishCultivationStoryAfterCleanupAndUnfreezeAsync>d__3))]
		private unsafe static ETTask FinishCultivationStoryAfterCleanupAndUnfreezeAsync(Scene scene, int logicId)
		{
			<FinishCultivationStoryAfterCleanupAndUnfreezeAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.logicId = logicId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideStoryPlayNodeHandler.<FinishCultivationStoryAfterCleanupAndUnfreezeAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<FinishCultivationStoryAsync>d__4))]
		private unsafe static ETTask FinishCultivationStoryAsync(Scene scene, int logicId)
		{
			<FinishCultivationStoryAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.logicId = logicId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideStoryPlayNodeHandler.<FinishCultivationStoryAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayStoryList>d__5))]
		private unsafe static ETTask PlayStoryList(Scene scene, List<PlayStoryData> storyList, bool waitStoryFinish, Action<LogicFinishInfo> onLogicFinish)
		{
			<PlayStoryList>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.storyList = storyList;
			obj.waitStoryFinish = waitStoryFinish;
			obj.onLogicFinish = onLogicFinish;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideStoryPlayNodeHandler.<PlayStoryList>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
