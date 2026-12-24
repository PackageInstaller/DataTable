namespace VGame.FunctionView
{
	public static class NodeHandlerTools
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__7_0;

			public static System.Action <>9__7_1;

			public static System.Action <>9__13_0;

			public static System.Action <>9__13_1;

			public static System.Action <>9__16_0;

			public static System.Action <>9__16_1;

			internal void <OnCutsceneSkipEvent>b__7_0()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}

			internal void <OnCutsceneSkipEvent>b__7_1()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}

			internal void <TryInterceptReviewSkip>b__13_0()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}

			internal void <TryInterceptReviewSkip>b__13_1()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}

			internal void <ShowSummaryPanel>b__16_0()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}

			internal void <ShowSummaryPanel>b__16_1()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public Story story;

			internal ETTask <TryInterceptReviewSkip>b__2(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				return NodeHandlerTools.OnReviewSkipConfirmCallback((Story)(story), (MessageBoxStyle)((int)style), (Func<ETTask>)(closeAction));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowSummaryPanel>b__2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public MessageBoxStyle style;

				public <>c__DisplayClass16_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass16_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 4 : 5);
						CutsceneNodeBase cutsceneNodeBase = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								cutsceneNodeBase = obj.node as CutsceneNodeBase;
								if (cutsceneNodeBase != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0168;
							case 3:
								eTTask = ((ETTask)(NodeHandlerTools.OnCutsceneSkipByTableConfirm((TriggerNode)(obj.node)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_015c;
							case 7:
								((ETTask)(eTTask)).GetResult();
								goto IL_01db;
							case 9:
								_ = obj.node is VideoUINode;
								goto IL_01db;
							case 0:
								if ((UnityEngine.Object)(((CutsceneNodeBase)(cutsceneNodeBase)).cutscene) != (UnityEngine.Object)(null))
								{
									num2 = 2;
									continue;
								}
								goto IL_0168;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015c;
							default:
								num2 = ((style == (MessageBoxStyle)(1)) ? 3 : 6);
								continue;
							case 2:
								((Cutscene)(((CutsceneNodeBase)(cutsceneNodeBase)).cutscene)).Resume();
								goto IL_0168;
							case 8:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
									{
										PanelName = "OutBattlePopupPanel"
									};
									TraceRt.ViewEnter((ExprUtility.Multiply((1820143643), (1146971555))));
									((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
									TraceRt.ViewExit();
									break;
								}
								IL_0168:
								num2 = 9;
								continue;
								IL_015c:
								num2 = 7;
								continue;
								IL_01db:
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

			public TriggerNode node;

			[AsyncStateMachine(typeof(<<ShowSummaryPanel>b__2>d))]
			internal unsafe ETTask <ShowSummaryPanel>b__2(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<ShowSummaryPanel>b__2>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NodeHandlerTools.<>c__DisplayClass16_0.<<ShowSummaryPanel>b__2>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoClosePanel>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string panelName;

			public int awaitTime;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (awaitTime <= 0)
							{
								break;
							}
							num2 = 5;
							continue;
						default:
							if (string.IsNullOrEmpty(panelName))
							{
								break;
							}
							num2 = 4;
							continue;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((awaitTime), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005a;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = panelName
								};
								TraceRt.ViewEnter((353915538));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_005a:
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
		private struct <OnCutsceneSkipByTable>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TriggerNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 6);
					ISkipableNode skipableNode = default;
					CStorySkip cStorySkip = default;
					Story story = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("OutBattlePopupPanel"), (((byte)(1))) != 0))
							{
								num2 = 8;
								continue;
							}
							goto IL_0195;
						case 1:
							if (!((ISkipableNode)(skipableNode)).canSkip)
							{
								break;
							}
							num2 = 10;
							continue;
						case 2:
							cStorySkip = ((TbStorySkip)(((Tables)(CfgManager.tables)).TbStorySkip)).GetOrDefault((((Story)(story)).StoryId));
							num2 = ((cStorySkip == null) ? 3 : 7);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0276;
						case 7:
							if (((CStorySkip)(cStorySkip)).IsShowPopUpPanel)
							{
								num2 = 11;
								continue;
							}
							goto IL_0195;
						case 3:
						{
							TriggerNode triggerNode = node;
							TraceRt.ViewEnter((ExprUtility.Xor((229580202), (59121355))));
							string text = ((Node)(triggerNode)).name;
							TraceRt.ViewExit();
							Log.Error((string)(ZString.Format((string)("不存在合法的跳过引脚，请检查节点:{0}"), (string)(text))));
							break;
						}
						case 9:
							eTTask = ((ETTask)(NodeHandlerTools.OnCutsceneSkipByTableConfirm((TriggerNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0276;
						case 10:
							story = ((Node)(node)).GraphAgent<Story>();
							if (story != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							skipableNode = node as ISkipableNode;
							if (skipableNode == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 8:
							{
								NodeHandlerTools.ShowSummaryPanel((TriggerNode)(node), (((CStorySkip)(cStorySkip)).SkipTextId));
								break;
							}
							IL_0195:
							num2 = 9;
							continue;
							IL_0276:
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
		private struct <OnCutsceneSkipByTableConfirm>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TriggerNode node;

			private ISkipableNode <flowNode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					Story story = default;
					CStorySkip cStorySkip = default;
					ETTask eTTask = default;
					BinderConnection binderConnection2 = default;
					FlowOutput flowOutput2 = default;
					Finish finish = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							((Story)(story)).StoryFinishInfo.EndType = 1;
							goto IL_02cb;
						case 3:
							<flowNode>5__2 = node as ISkipableNode;
							if (<flowNode>5__2 == null)
							{
								goto end_IL_0030;
							}
							num2 = 7;
							continue;
						case 6:
							cStorySkip = ((TbStorySkip)(((Tables)(CfgManager.tables)).TbStorySkip)).GetOrDefault((((Story)(story)).StoryId));
							if (cStorySkip != null)
							{
								if (story != null)
								{
									num2 = 10;
									continue;
								}
								goto IL_02cb;
							}
							num2 = 9;
							continue;
						default:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							num2 = 3;
							break;
						case 9:
						{
							TriggerNode triggerNode2 = node;
							TraceRt.ViewEnter((163348783));
							string text = ((Node)(triggerNode2)).name;
							TraceRt.ViewExit();
							Log.Error((string)(ZString.Format((string)("不存在合法的跳过引脚，请检查节点:{0}"), (string)(text))));
							goto end_IL_0030;
						}
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012e;
						case 1:
							story = ((Node)(node)).GraphAgent<Story>();
							if (story == null)
							{
								goto end_IL_0030;
							}
							num2 = 6;
							continue;
						case 8:
						{
							TriggerNode triggerNode = node;
							TraceRt.ViewEnter((126447098));
							ATriggerNodeHandler aTriggerNodeHandler = ((Node)(triggerNode)).GetHandler<ATriggerNodeHandler>();
							TraceRt.ViewExit();
							((ATriggerNodeHandler)(aTriggerNodeHandler)).OnNodeSkiped((TriggerNode)(node), (TriggerNode)(null));
							eTTask = ((ETTask)(NodeHandlerTools.WaitBeforeSkip((TriggerNode)(node), (List<CStorySkipTransistionBase>)(((CStorySkip)(cStorySkip)).SkipTransition)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_012e;
						}
						case 7:
							if (!((ISkipableNode)(<flowNode>5__2)).canSkip)
							{
								goto end_IL_0030;
							}
							num2 = 1;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								List<Node>.Enumerator enumerator = ((Graph)(((Node)(node)).graph)).allNodes.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0420:
										num2 = 4;
										while (true)
										{
											switch (num2)
											{
											case 1:
											{
												BinderConnection binderConnection3 = binderConnection2;
												TraceRt.ViewEnter((ExprUtility.Multiply((-1728877313), (935499659))));
												Port port = ((BinderConnection)(binderConnection3)).sourcePort;
												TraceRt.ViewExit();
												flowOutput2 = port as FlowOutput;
												if (flowOutput2 != null)
												{
													num2 = 0;
													continue;
												}
												break;
											}
											case 2:
											{
												FlowInput input = finish.input;
												TraceRt.ViewEnter((372801695));
												BinderConnection binderConnection = ((Port)(input)).GetFirstInputConnection();
												TraceRt.ViewExit();
												binderConnection2 = binderConnection;
												if (binderConnection2 != null)
												{
													num2 = 1;
													continue;
												}
												break;
											}
											default:
												finish = enumerator.Current as Finish;
												if (finish != null)
												{
													num2 = 2;
													continue;
												}
												break;
											case 0:
											{
												FlowOutput flowOutput = flowOutput2;
												Flow flow = ((ISkipableNode)(<flowNode>5__2)).cachedFlow;
												TraceRt.ViewEnter((117903730));
												((FlowOutput)(flowOutput)).Call((flow));
												TraceRt.ViewExit();
												goto end_IL_030f;
											}
											case 4:
												if (enumerator.MoveNext())
												{
													num2 = 3;
													continue;
												}
												goto end_IL_031b;
											}
											goto IL_0420;
											continue;
											end_IL_031b:
											break;
										}
										break;
									}
									goto IL_05a1;
									end_IL_030f:;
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
												goto IL_046e;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_046e:
										num2 = 0;
									}
								}
								goto end_IL_0030;
							}
							IL_05a1:
							num2 = 0;
							break;
							IL_012e:
							num2 = 4;
							continue;
							IL_02cb:
							num2 = 8;
							continue;
						}
						while (true)
						{
							switch (num2)
							{
							default:
							{
								((Graph)(((Node)(node)).rootGraph)).SendEvent((GraphEventDef)(1), (FlowNode)(node));
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = ((Node)(node)).ClientScene();
								Evt_DisposeAllLogicStories evt_DisposeAllLogicStories = new Evt_DisposeAllLogicStories
								{
									DisposeMode = (EStoryDisposeMode)2
								};
								TraceRt.ViewEnter((42317204));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_DisposeAllLogicStories));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_04c0;
							}
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04c0;
							case 1:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_04c0:
								num2 = 2;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_0030:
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
					<flowNode>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<flowNode>5__2 = null;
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
		private struct <OnReviewSkipConfirmCallback>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public Story story;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					StoryComponent storyComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num2 = 2;
							continue;
						case 3:
							if (story != null)
							{
								num2 = 1;
								continue;
							}
							goto case 0;
						case 1:
						{
							StoryComponent storyComponent2 = ((Entity)(story)).GetParent<StoryComponent>();
							if (storyComponent2 == null)
							{
								storyComponent = storyComponent2;
								num2 = 0;
							}
							else
							{
								storyComponent = storyComponent2;
								num2 = 5;
							}
							continue;
						}
						case 2:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f6;
						case 5:
							((StoryComponent)(storyComponent)).StopStoryForReviewAbort((Story)(story));
							goto case 0;
						default:
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 3;
								continue;
							}
							goto case 0;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f6:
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
		private struct <PopupDialogCallBack>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						default:
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 0;
								continue;
							}
							goto IL_008f;
						case 3:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0086;
						case 0:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							goto IL_008f;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0086:
							num2 = 5;
							continue;
							IL_008f:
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
		private struct <WaitBeforeSkip>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TriggerNode node;

			public List<CStorySkipTransistionBase> transistions;

			private ISkipableNode <flowNode>5__2;

			private EventDispatcherComponent <eventDispatcher>5__3;

			private List<CStorySkipTransistionBase>.Enumerator <>7__wrap3;

			private CStorySkipTransistionUI <uiTransistion>5__5;

			private string <panelName>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 4;
					bool flag = default;
					int num4 = default;
					CStorySkipTransistionBase current = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (transistions.Count == 0)
							{
								goto end_IL_002b;
							}
							num2 = 2;
							continue;
						case 2:
							<eventDispatcher>5__3 = ((Entity)(((Node)(node)).ClientScene())).GetComponent<EventDispatcherComponent>();
							<>7__wrap3 = transistions.GetEnumerator();
							break;
						default:
							if ((uint)num > (uint)3)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							<flowNode>5__2 = node as ISkipableNode;
							if (<flowNode>5__2 == null)
							{
								goto end_IL_002b;
							}
							num2 = 0;
							continue;
						case 0:
							if (transistions != null)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_002b;
						}
						try
						{
							num2 = 4;
							while (true)
							{
								int num3;
								switch (num2)
								{
								case 9:
									num3 = ((((CStorySkipTransistionUI)(<uiTransistion>5__5)).Params.Count > 0) ? 1 : 0);
									goto IL_0344;
								case 3:
									num3 = 0;
									goto IL_0344;
								case 7:
									if (NodeHandlerTools.IsReviewingStory((TriggerNode)(node)))
									{
										num2 = 8;
										break;
									}
									goto IL_02a3;
								case 2:
									num2 = ((((CStorySkipTransistionUI)(<uiTransistion>5__5)).Params == null) ? 3 : 9);
									break;
								case 10:
									flag = (byte)num4 != 0;
									((ISkipableNode)(<flowNode>5__2)).waitPanelCloseName = (string)(<panelName>5__6);
									((ISkipableNode)(<flowNode>5__2)).waitPanelCloseTcs = (ETTask)(ETTask.Create((((byte)(0))) != 0));
									((EventDispatcherComponent)(<eventDispatcher>5__3)).RegisterEvent((Action<OnClosePanelStart>)(new Action<OnClosePanelStart>(node.OnPanelClose)), (((byte)(0))) != 0);
									goto IL_0353;
								case 5:
									if (((CStorySkipTransistionUI)(<uiTransistion>5__5)).AutoCloseTime >= 0)
									{
										goto IL_02a3;
									}
									goto IL_0a68;
								case 6:
									<panelName>5__6 = ((CStorySkipTransistionUI)(<uiTransistion>5__5)).UIName;
									if (!NodeHandlerTools.IsReviewSkipPanelInReview((TriggerNode)(node), (string)(<panelName>5__6)))
									{
										num2 = 7;
										break;
									}
									goto IL_0a68;
								case 0:
									current = <>7__wrap3.Current;
									if (!(current is CStorySkipTransistionNone))
									{
										num2 = 1;
										break;
									}
									goto IL_0a68;
								default:
									if ((uint)num <= (uint)3)
									{
										goto IL_0353;
									}
									goto IL_0a68;
								case 8:
									if (!NodeHandlerTools.IsTransPanel((string)(<panelName>5__6)))
									{
										num2 = 5;
										break;
									}
									goto IL_0a68;
								case 1:
									{
										<uiTransistion>5__5 = current as CStorySkipTransistionUI;
										if (<uiTransistion>5__5 != null)
										{
											num2 = 6;
											break;
										}
										goto IL_0a56;
									}
									IL_02a3:
									num2 = 2;
									break;
									IL_0353:
									try
									{
										num2 = num switch
										{
											1 => 15, 
											0 => 17, 
											2 => 3, 
											3 => 2, 
											_ => 9, 
										};
										while (true)
										{
											switch (num2)
											{
											case 18:
												num = (<>1__state = 3);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											default:
												if (<panelName>5__6 == "CultivationScheduleWatchPanel")
												{
													num2 = 21;
												}
												else
												{
													num2 = ((!flag) ? 8 : 10);
												}
												break;
											case 14:
											{
												ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
												Scene clientScene = YIUIComponent.ClientScene;
												Evt_CloseTransitionUIPanels evt_CloseTransitionUIPanels = new Evt_CloseTransitionUIPanels
												{
													OpeningPanelName = <panelName>5__6
												};
												TraceRt.ViewEnter((ExprUtility.Add((-216643594), (616846263))));
												ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseTransitionUIPanels));
												TraceRt.ViewExit();
												((ETTask)(eTTask2)).Coroutine();
												((ETTask)(NodeHandlerTools.AutoClosePanel((((CStorySkipTransistionUI)(<uiTransistion>5__5)).AutoCloseTime), (string)(<panelName>5__6)))).Coroutine();
												eTTask = ((ETTask)(((ISkipableNode)(<flowNode>5__2)).waitPanelCloseTcs)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 18;
													break;
												}
												goto IL_0559;
											}
											case 2:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0559;
											case 17:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_03c0;
											case 8:
											{
												ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
												Scene clientScene3 = YIUIComponent.ClientScene;
												Evt_ShowUIPanel evt_ShowUIPanel2 = new Evt_ShowUIPanel
												{
													PanelName = ((CStorySkipTransistionUI)(<uiTransistion>5__5)).UIName
												};
												TraceRt.ViewEnter((401991238));
												ETTask eTTask4 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(clientScene3), (evt_ShowUIPanel2));
												TraceRt.ViewExit();
												eTTask = ((ETTask)(eTTask4)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 0;
													break;
												}
												goto IL_075c;
											}
											case 19:
												if (!NodeHandlerTools.IsTransPanel((string)(<panelName>5__6)))
												{
													num2 = 4;
													break;
												}
												goto IL_03f6;
											case 0:
												num = (<>1__state = 1);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 3:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_04f8;
											case 1:
												num = (<>1__state = 2);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 16:
												((ETTask)(eTTask)).GetResult();
												goto end_IL_035f;
											case 10:
											{
												ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
												Scene clientScene2 = YIUIComponent.ClientScene;
												Evt_ShowUIPanel<List<string>> evt_ShowUIPanel = new Evt_ShowUIPanel<List<string>>
												{
													PanelName = ((CStorySkipTransistionUI)(<uiTransistion>5__5)).UIName,
													p1 = ((CStorySkipTransistionUI)(<uiTransistion>5__5)).Params
												};
												TraceRt.ViewEnter((ExprUtility.Add((-1571085031), (1737858893))));
												ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_ShowUIPanel));
												TraceRt.ViewExit();
												eTTask = ((ETTask)(eTTask3)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 5;
													break;
												}
												goto IL_03c0;
											}
											case 20:
												((ETTask)(((ISkipableNode)(<flowNode>5__2)).waitPanelCloseTcs)).SetResult();
												goto end_IL_010a;
											case 13:
												((ETTask)(eTTask)).GetResult();
												goto IL_0571;
											case 4:
												if (((CStorySkipTransistionUI)(<uiTransistion>5__5)).AutoCloseTime >= 0)
												{
													num2 = 7;
													break;
												}
												goto IL_03f6;
											case 12:
												((ETTask)(eTTask)).GetResult();
												goto IL_0571;
											case 6:
												eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((((CStorySkipTransistionUI)(<uiTransistion>5__5)).AutoCloseTime), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 1;
													break;
												}
												goto IL_04f8;
											case 21:
												((EventDispatcherComponent)(<eventDispatcher>5__3)).FireEvent((default));
												goto IL_0571;
											case 15:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_075c;
											case 11:
												((ETTask)(eTTask)).GetResult();
												((ETTask)(((ISkipableNode)(<flowNode>5__2)).waitPanelCloseTcs)).SetResult();
												goto end_IL_035f;
											case 7:
												num2 = ((<panelName>5__6 == "CultivationScheduleWatchPanel") ? 6 : 14);
												break;
											case 5:
												{
													num = (<>1__state = 0);
													<>u__1 = eTTask;
													((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
													return;
												}
												IL_03c0:
												num2 = 13;
												break;
												IL_0571:
												num2 = 19;
												break;
												IL_04f8:
												num2 = 11;
												break;
												IL_0559:
												num2 = 16;
												break;
												IL_03f6:
												num2 = 20;
												break;
												IL_075c:
												num2 = 12;
												break;
											}
											continue;
											end_IL_035f:
											break;
										}
									}
									catch (Exception ex)
									{
										switch (0)
										{
										default:
											Log.Error((Exception)(ex));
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
													goto IL_09b7;
												}
												break;
											case 1:
												((EventDispatcherComponent)(<eventDispatcher>5__3)).UnRegisterEvent((Action<OnClosePanelStart>)(new Action<OnClosePanelStart>(node.OnPanelClose)));
												((ISkipableNode)(<flowNode>5__2)).waitPanelCloseName = (string)(null);
												((ISkipableNode)(<flowNode>5__2)).waitPanelCloseTcs = (ETTask)(null);
												break;
											}
											break;
											IL_09b7:
											num2 = 1;
										}
									}
									num2 = 2;
									goto IL_0a26;
									IL_0a26:
									switch (num2)
									{
									case 1:
										break;
									default:
										goto IL_0a5f;
									case 0:
										goto IL_0a71;
									}
									if (<>7__wrap3.MoveNext())
									{
										num2 = 0;
										break;
									}
									goto IL_0ade;
									IL_0a71:
									<uiTransistion>5__5 = null;
									goto IL_0a68;
									IL_0a68:
									num2 = 1;
									goto IL_0a26;
									IL_0a5f:
									<panelName>5__6 = null;
									goto IL_0a56;
									IL_0a56:
									num2 = 0;
									goto IL_0a26;
									IL_0344:
									num4 = num3;
									num2 = 10;
									break;
								}
								continue;
								end_IL_010a:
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
									((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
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
						IL_0ade:
						switch (0)
						{
						default:
							<>7__wrap3 = default;
							break;
						}
						break;
						continue;
						end_IL_002b:
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<flowNode>5__2 = null;
					<eventDispatcher>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<flowNode>5__2 = null;
				<eventDispatcher>5__3 = null;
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

		private static Story _pendingSkipStory;

		private static Node _pendingSkipTargetNode;

		public const int SkipCmdNode_TipId = 900107;

		private const int ReviewSkipUnread_ContentTextId = 300642;

		private const int ReviewSkipUnread_OkTextId = 300643;

		private const int ReviewSkipUnread_CancelTextId = 300644;

		public static StoryComponent GetStoryComponent()
		{
			int num = 1;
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
				case 0:
					return ((Entity)(clientScene)).GetComponent<StoryComponent>();
				}
				num = 0;
			}
		}

		public static void InstantiateCutscene(CutsceneNodeBase flowNode, Action<CutsceneNodeBase> afterCutsceneInstantCall = null, string res = null, bool deferCutToClose = false)
		{
			try
			{
				if (flowNode == null)
				{
					return;
				}
								goto __obf_state_232_default;
				__obf_state_232_5:
					if (string.IsNullOrEmpty(res))
					{
						return;
					}
					goto IL_0055;
				__obf_state_232_3:
					NodeHandlerTools.BindCutsceneMusicClipByName((CutsceneNodeBase)(flowNode), (string)(res));
					if (afterCutsceneInstantCall != null)
					{
						goto __obf_state_232_2;
					}
					goto IL_00a9;
				__obf_state_232_1:
					((CutsceneNodeBase)(flowNode)).cutscene = (Cutscene)(DialogueUtil.InstantiateManagedCutscene((CutsceneNodeBase)(flowNode), (string)(res)));
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
					{
						goto __obf_state_232_3;
					}
					return;
				__obf_state_232_2:
					afterCutsceneInstantCall(flowNode);
					goto IL_00a9;
				__obf_state_232_default:
					if (string.IsNullOrEmpty(flowNode.res))
					{
						goto __obf_state_232_5;
					}
					goto IL_0055;
				__obf_state_232_0:
					{
						DialogueUtil.TryCallPreExecution((ICutsceneNode)(flowNode), ((deferCutToClose ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
				IL_00a9:
					goto __obf_state_232_0;
				IL_0055:
					goto __obf_state_232_1;


			}
			finally
			{
			}
		}

		private static void BindCutsceneMusicClipByName(CutsceneNodeBase flowNode, string res = null)
		{
			CCutsceneMusicClip cCutsceneMusicClip = default;
			string fileNameWithoutExtension = default;
			object obj = default;
			string text = default;
						goto __obf_state_233_default;
			__obf_state_233_6:
				cCutsceneMusicClip = ((TbCutsceneMusicClip)(((Tables)(CfgManager.tables)).TbCutsceneMusicClip)).GetOrDefault((string)(fileNameWithoutExtension));
				if (cCutsceneMusicClip != null)
				{
					goto __obf_state_233_5;
				}
				return;
			__obf_state_233_default:
				if (!(UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_233_7;
				}
				return;
			__obf_state_233_7:
				obj = ((!string.IsNullOrEmpty(res)) ? res : flowNode.res);
				goto __obf_state_233_2;
			__obf_state_233_2:
				text = (string)obj;
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				goto __obf_state_233_1;
			__obf_state_233_5:
				if (((CCutsceneMusicClip)(cCutsceneMusicClip)).WwiseClipInfoList == null)
				{
					return;
				}
				goto __obf_state_233_3;
			__obf_state_233_3:
				if (((CCutsceneMusicClip)(cCutsceneMusicClip)).WwiseClipInfoList.Count != 0)
				{
					goto __obf_state_233_0;
				}
				return;
			__obf_state_233_1:
				fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(text);
				if (string.IsNullOrEmpty(fileNameWithoutExtension))
				{
					return;
				}
				goto __obf_state_233_6;
			__obf_state_233_0:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).SetStoryMusicClips((List<WwiseClipInfo>)(((CCutsceneMusicClip)(cCutsceneMusicClip)).WwiseClipInfoList));
				Log.LogInfo((string)("BindCutsceneMusicClipByName cutsceneName={0} clipCount={1}"), (string)(fileNameWithoutExtension), (((CCutsceneMusicClip)(cCutsceneMusicClip)).WwiseClipInfoList.Count));
				return;


		}

		public static void OnNodeExecute_Skip(TriggerNode node, string fromTag)
		{
			int num = 8;
			BinderConnection binderConnection2 = default;
			object obj2 = default;
			ISkipableNode skipableNode = default;
			int num3 = default;
			int num4 = default;
			DialogueNode dialogueNode = default;
			DialogueSummaryNode dialogueSummaryNode = default;
			Story story = default;
			FlowOutput skip = default;
			CommonSkipEvent commonSkipEvent = default;
			int num2 = default;
			SkipPanelStyle skipPanelStyle = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
					binderConnection2 = (BinderConnection)obj2;
					if (binderConnection2 != null)
					{
						num = 6;
						continue;
					}
					goto IL_031f;
				default:
					skipableNode = node as ISkipableNode;
					if (skipableNode == null)
					{
						return;
					}
					if (skipableNode != null)
					{
						num = 5;
						continue;
					}
					goto IL_02fb;
				case 17:
					((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TryCloseSkip((string)(fromTag));
					return;
				case 13:
					num3 = num4;
					goto IL_031f;
				case 7:
					if (dialogueNode.hideSkipBtn)
					{
						goto IL_00ef;
					}
					goto IL_0307;
				case 11:
					((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TryCloseSkip((string)(fromTag));
					return;
				case 16:
					skip = ((ISkipableNode)(skipableNode)).skipOutput;
					if (skip != null)
					{
						num = 14;
						continue;
					}
					obj = null;
					goto IL_0328;
				case 0:
					num3 = 0;
					goto IL_02ef;
				case 12:
					num4 = ((dialogueSummaryNode.textID > ExprUtility.Multiply((-1691519837), (0))) ? dialogueSummaryNode.textID : num3);
					num = 13;
					continue;
				case 19:
					if (((Story)(story)).StoryInfo != null)
					{
						num = 1;
						continue;
					}
					goto IL_02ef;
				case 6:
					if (((Connection)(binderConnection2)).targetNode != null)
					{
						num = 18;
						continue;
					}
					goto IL_031f;
				case 2:
					num = (((Story)(story)).IsCanSkip ? 4 : 11);
					continue;
				case 18:
					dialogueSummaryNode = ((Connection)(binderConnection2)).targetNode as DialogueSummaryNode;
					if (dialogueSummaryNode != null)
					{
						num = 12;
						continue;
					}
					goto IL_031f;
				case 5:
					if (!((ISkipableNode)(skipableNode)).canSkip)
					{
						goto IL_00ef;
					}
					goto IL_02fb;
				case 4:
					skipPanelStyle = (SkipPanelStyle)ExprUtility.Xor((-2097817526), (-2097817525));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (story != null)
					{
						num = 19;
						continue;
					}
					goto IL_02ef;
				case 3:
					story = ((Node)(node)).GraphAgent<Story>();
					if (story == null)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					if (((Story)(story)).StoryInfo.storytype == (EStorytype)2)
					{
						num = 0;
						continue;
					}
					goto IL_02ef;
				case 14:
				{
					FlowOutput flowOutput2 = skip;
					TraceRt.ViewEnter((ExprUtility.Xor((-1344800222), (-1127950277))));
					obj = ((Port)(flowOutput2)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					goto IL_0328;
				}
				case 9:
					dialogueNode = skipableNode as DialogueNode;
					if (dialogueNode != null)
					{
						num = 7;
						continue;
					}
					goto IL_0307;
				case 15:
					{
						List<Node>.Enumerator enumerator = ((Graph)(((Node)(node)).graph)).allNodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0461:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
									{
										skip = commonSkipEvent.skip;
										FlowOutput flowOutput = skip;
										TraceRt.ViewEnter((0x4D8A1519 ^ 1525088639));
										BinderConnection binderConnection = ((Port)(flowOutput)).GetFirstOutputConnection();
										TraceRt.ViewExit();
										binderConnection2 = binderConnection;
										num2 = ((commonSkipEvent.textID <= ExprUtility.Multiply((-1691519837), (0))) ? num3 : commonSkipEvent.textID);
										num = 5;
										continue;
									}
									case 4:
									{
										FlowOutput skip3 = commonSkipEvent.skip;
										TraceRt.ViewEnter((ExprUtility.Xor((-1903301651), (-1968399145))));
										BinderConnection binderConnection4 = ((Port)(skip3)).GetFirstOutputConnection();
										TraceRt.ViewExit();
										if (binderConnection4 != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0369;
									case 5:
										num3 = num2;
										goto end_IL_0369;
									case 0:
									{
										FlowOutput skip2 = commonSkipEvent.skip;
										TraceRt.ViewEnter((52524455));
										BinderConnection binderConnection3 = ((Port)(skip2)).GetFirstOutputConnection();
										TraceRt.ViewExit();
										if (((Connection)(binderConnection3)).targetNode != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									default:
										commonSkipEvent = enumerator.Current as CommonSkipEvent;
										if (commonSkipEvent != null)
										{
											num = 6;
											continue;
										}
										break;
									case 6:
										if (commonSkipEvent.skip != null)
										{
											num = 4;
											continue;
										}
										break;
									}
									goto IL_0461;
									continue;
									end_IL_0369:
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
					IL_031f:
					if (binderConnection2 == null)
					{
						num = 15;
						continue;
					}
					break;
					IL_02fb:
					num = 9;
					continue;
					IL_0328:
					obj2 = obj;
					num = 10;
					continue;
					IL_00ef:
					num = 17;
					continue;
					IL_0307:
					num = 3;
					continue;
					IL_02ef:
					num = 16;
					continue;
				}
				break;
			}
			num = 9;
			CStorySkip cStorySkip = default;
			bool flag = default;
			int num5 = default;
			SkipMgr skipMgr3 = default;
			object obj4 = default;
			int num11 = default;
			int num10 = default;
			Action<SkipOperation, SkipData> action2 = default;
			int num9 = default;
			object pendingSkipTargetNode = default;
			SkipMgr skipMgr = default;
			object fromTag2 = default;
			int skipTextID = default;
			int priority = default;
			Action<SkipOperation, SkipData> onSkip = default;
			int style = default;
			int skipTipTextID = default;
			while (true)
			{
				int num6;
				object obj3;
				SkipMgr skipMgr4;
				object obj5;
				int num12;
				int num13;
				Action<SkipOperation, SkipData> action3;
				int num14;
				int num15;
				switch (num)
				{
				case 8:
					num6 = ((CStorySkip)(cStorySkip)).SkipTextId;
					goto IL_0813;
				case 1:
				{
					int num16 = ((Story)(story)).StoryId;
					cStorySkip = ((TbStorySkip)(((Tables)(CfgManager.tables)).TbStorySkip)).GetOrDefault((num16));
					flag = cStorySkip != null;
					if (cStorySkip != null)
					{
						num = 2;
						break;
					}
					goto IL_05a6;
				}
				case 12:
					obj3 = ((Connection)(binderConnection2)).targetNode;
					goto IL_0821;
				case 16:
					num3 = num5;
					goto IL_05a6;
				case 2:
					if (((CStorySkip)(cStorySkip)).SkipType == (skipType)(1))
					{
						num = 13;
						break;
					}
					goto IL_06db;
				case 6:
					if (!skipPanelStyle.HasFlag((SkipPanelStyle)64))
					{
						num = 5;
						break;
					}
					goto IL_07cf;
				case 15:
					skipMgr4 = skipMgr3;
					obj5 = obj4;
					num12 = num11;
					num13 = num10;
					action3 = action2;
					num14 = num9;
					num15 = ExprUtility.Xor((-2095047196), (-2094161425));
					goto IL_085f;
				case 14:
					skipPanelStyle = (SkipPanelStyle)((int)skipPanelStyle | 32);
					goto IL_06a9;
				case 4:
					skipMgr4 = skipMgr3;
					obj5 = obj4;
					num12 = num11;
					num13 = num10;
					action3 = action2;
					num14 = num9;
					num15 = 0;
					goto IL_085f;
				case 10:
					if (((CStorySkip)(cStorySkip)).SkipTextId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num6 = num3;
						goto IL_0813;
					}
					num = 8;
					break;
				case 5:
					skipPanelStyle = (SkipPanelStyle)((int)skipPanelStyle | 8);
					skipPanelStyle = (SkipPanelStyle)((int)skipPanelStyle | (4));
					skipPanelStyle = (SkipPanelStyle)((int)skipPanelStyle | 16);
					goto IL_07cf;
				case 3:
					if (node is DialogueNode)
					{
						num = 6;
						break;
					}
					goto IL_07cf;
				case 0:
				{
					_pendingSkipTargetNode = (Node)pendingSkipTargetNode;
					SkipMgr skipMgr2 = YIUIFramework.Singleton<SkipMgr>.Inst;
					int num7 = num3;
					int num8 = 0;
					Action<SkipOperation, SkipData> action = OnCutsceneSkipEvent;
					SkipPanelStyle skipPanelStyle2 = skipPanelStyle;
					if (((Node)(node)).CmdNodeCountCache <= 0)
					{
						num9 = (int)skipPanelStyle2;
						action2 = action;
						num10 = num8;
						num11 = num7;
						obj4 = fromTag;
						skipMgr3 = skipMgr2;
						num = 4;
					}
					else
					{
						num9 = (int)skipPanelStyle2;
						action2 = action;
						num10 = num8;
						num11 = num7;
						obj4 = fromTag;
						skipMgr3 = skipMgr2;
						num = 15;
					}
					break;
				}
				case 7:
					_pendingSkipStory = story;
					if (binderConnection2 == null)
					{
						obj3 = null;
						goto IL_0821;
					}
					num = 12;
					break;
				default:
					flag = (byte)(0) != 0;
					if (binderConnection2 == null && story != null)
					{
						num = 1;
						break;
					}
					goto IL_05a6;
				case 13:
					skipPanelStyle = (SkipPanelStyle)(0);
					skipPanelStyle = (SkipPanelStyle)ExprUtility.Or(((int)skipPanelStyle), (64));
					goto IL_06db;
				case 11:
					{
						((ETTask)(((SkipMgr)(skipMgr)).ShowSkip((new SkipData((string)fromTag2, skipTextID, priority, onSkip, (SkipPanelStyle)style, skipTipTextID))))).Coroutine();
						return;
					}
					IL_0813:
					num5 = num6;
					num = 16;
					break;
					IL_05a6:
					num = 3;
					break;
					IL_06a9:
					num = 7;
					break;
					IL_06db:
					num = 10;
					break;
					IL_0821:
					pendingSkipTargetNode = obj3;
					num = 0;
					break;
					IL_085f:
					skipTipTextID = num15;
					style = num14;
					onSkip = action3;
					priority = num13;
					skipTextID = num12;
					fromTag2 = obj5;
					skipMgr = skipMgr4;
					num = 11;
					break;
					IL_07cf:
					if (binderConnection2 == null && !flag)
					{
						num = 14;
						break;
					}
					goto IL_06a9;
				}
			}
		}

		public static void OnCutsceneSkipEvent(SkipOperation operation, SkipData data)
		{
			int num;
			switch (operation)
			{
			case SkipOperation.Skip:
				num = 6;
				break;
			case SkipOperation.Auto:
				num = 3;
				break;
			case SkipOperation.ClickSkip:
				num = 1;
				break;
			default:
				return;
			case SkipOperation.Screen:
				num = 9;
				break;
			case SkipOperation.HideUI:
				num = 8;
				break;
			case SkipOperation.LogReview:
				return;
			}
			ET.EventSystem eventSystem3 = default;
			Scene scene3 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference3 = default;
			OutBattlePopupData outBattlePopupData6 = default;
			OutBattlePopupData outBattlePopupData5 = default;
			ET.EventSystem eventSystem7 = default;
			Scene scene6 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference6 = default;
			OutBattlePopupData outBattlePopupData11 = default;
			OutBattlePopupData outBattlePopupData12 = default;
			System.Action onCloseAction = default;
			Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel = default;
			string text = default;
			System.Action onOpenAction = default;
			ET.EventSystem eventSystem5 = default;
			Scene scene4 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference4 = default;
			OutBattlePopupData outBattlePopupData9 = default;
			OutBattlePopupData outBattlePopupData8 = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference2 = default;
			OutBattlePopupData outBattlePopupData2 = default;
			OutBattlePopupData outBattlePopupData3 = default;
			object contentText = default;
			while (true)
			{
				ET.EventSystem eventSystem;
				Scene scene;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference;
				OutBattlePopupData outBattlePopupData;
				OutBattlePopupData outBattlePopupData4;
				System.Action action;
				ET.EventSystem eventSystem9;
				Scene scene8;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference8;
				OutBattlePopupData outBattlePopupData15;
				OutBattlePopupData outBattlePopupData16;
				System.Action action2;
				ET.EventSystem eventSystem8;
				Scene scene7;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference7;
				OutBattlePopupData outBattlePopupData13;
				OutBattlePopupData outBattlePopupData14;
				string text2;
				switch (num)
				{
				default:
					if (!NodeHandlerTools.TryInterceptReviewSkip((Story)(_pendingSkipStory), (Node)(_pendingSkipTargetNode)))
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					eventSystem = eventSystem3;
					scene = scene3;
					reference = ref reference3;
					outBattlePopupData = outBattlePopupData6;
					outBattlePopupData4 = outBattlePopupData5;
					action = (<>c.<>9__7_0 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					goto IL_0418;
				case 8:
					DialogueUtil.IsShowUI = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((new Evt_UI_HidePanel
					{
						PanelName = "DialoguePanel"
					}));
					return;
				case 5:
				{
					ET.EventSystem eventSystem6 = eventSystem7;
					Scene scene5 = scene6;
					ref Evt_ShowUIPanel<OutBattlePopupData> reference5 = ref reference6;
					OutBattlePopupData outBattlePopupData10 = outBattlePopupData11;
					outBattlePopupData12.OnCloseAction = onCloseAction;
					outBattlePopupData10.Callback = PopupDialogCallBack;
					reference5.p1 = outBattlePopupData10;
					Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel2 = evt_ShowUIPanel;
					TraceRt.ViewEnter((421760067));
					((ET.EventSystem)(eventSystem6)).Publish((Scene)(scene5), (evt_ShowUIPanel2));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				case 0:
					text = Lang.GetText((data.SkipTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((!string.IsNullOrEmpty(text)) ? 2 : 4);
					continue;
				case 12:
					eventSystem9 = eventSystem3;
					scene8 = scene3;
					reference8 = ref reference3;
					outBattlePopupData15 = outBattlePopupData6;
					outBattlePopupData5.OnOpenAction = onOpenAction;
					outBattlePopupData16 = outBattlePopupData15;
					action2 = <>c.<>9__7_1;
					if (action2 == null)
					{
						onCloseAction = action2;
						outBattlePopupData12 = outBattlePopupData16;
						outBattlePopupData11 = outBattlePopupData15;
						reference6 = ref reference8;
						scene6 = scene8;
						eventSystem7 = eventSystem9;
						num = 14;
						continue;
					}
					break;
				case 9:
					DialogueUtil.IsShowUI = (byte)(1) != 0;
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((new Evt_UI_ShowPanel
					{
						PanelName = "DialoguePanel"
					}));
					return;
				case 10:
					eventSystem8 = eventSystem5;
					scene7 = scene4;
					reference7 = ref reference4;
					outBattlePopupData13 = outBattlePopupData9;
					outBattlePopupData14 = outBattlePopupData8;
					text2 = "";
					goto IL_03e8;
				case 14:
					eventSystem9 = eventSystem7;
					scene8 = scene6;
					reference8 = ref reference6;
					outBattlePopupData15 = outBattlePopupData11;
					outBattlePopupData16 = outBattlePopupData12;
					action2 = (<>c.<>9__7_1 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					break;
				case 13:
					eventSystem8 = eventSystem5;
					scene7 = scene4;
					reference7 = ref reference4;
					outBattlePopupData13 = outBattlePopupData9;
					outBattlePopupData14 = outBattlePopupData8;
					text2 = Lang.GetText((data.SkipTipTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_03e8;
				case 2:
				{
					ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					evt_ShowUIPanel = new Evt_ShowUIPanel<OutBattlePopupData>
					{
						PanelName = "OutBattlePopupPanel"
					};
					OutBattlePopupData outBattlePopupData7 = new OutBattlePopupData
					{
						PopupState = (CommonPopupState)(1),
						Title = "剧情概要",
						Style = (MessageBoxStyle)3,
						ContentText = text
					};
					if (data.SkipTipTextID <= 0)
					{
						outBattlePopupData8 = outBattlePopupData7;
						outBattlePopupData9 = outBattlePopupData7;
						reference4 = ref evt_ShowUIPanel;
						scene4 = clientScene;
						eventSystem5 = eventSystem4;
						num = 10;
					}
					else
					{
						outBattlePopupData8 = outBattlePopupData7;
						outBattlePopupData9 = outBattlePopupData7;
						reference4 = ref evt_ShowUIPanel;
						scene4 = clientScene;
						eventSystem5 = eventSystem4;
						num = 13;
					}
					continue;
				}
				case 4:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				case 3:
					DialogueUtil.IsAutoPlay = (DialogueUtil.IsAutoPlay ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((default));
					return;
				case 11:
					{
						eventSystem = eventSystem2;
						scene = scene2;
						reference = ref reference2;
						outBattlePopupData = outBattlePopupData2;
						outBattlePopupData3.ContentText2 = (string)contentText;
						outBattlePopupData4 = outBattlePopupData;
						action = <>c.<>9__7_0;
						if (action == null)
						{
							onOpenAction = action;
							outBattlePopupData5 = outBattlePopupData4;
							outBattlePopupData6 = outBattlePopupData;
							reference3 = ref reference;
							scene3 = scene;
							eventSystem3 = eventSystem;
							num = 7;
							continue;
						}
						goto IL_0418;
					}
					IL_03e8:
					contentText = text2;
					outBattlePopupData3 = outBattlePopupData14;
					outBattlePopupData2 = outBattlePopupData13;
					reference2 = ref reference7;
					scene2 = scene7;
					eventSystem2 = eventSystem8;
					num = 11;
					continue;
					IL_0418:
					onOpenAction = action;
					outBattlePopupData5 = outBattlePopupData4;
					outBattlePopupData6 = outBattlePopupData;
					reference3 = ref reference;
					scene3 = scene;
					eventSystem3 = eventSystem;
					num = 12;
					continue;
				}
				onCloseAction = action2;
				outBattlePopupData12 = outBattlePopupData16;
				outBattlePopupData11 = outBattlePopupData15;
				reference6 = ref reference8;
				scene6 = scene8;
				eventSystem7 = eventSystem9;
				num = 5;
			}
		}

		[AsyncStateMachine(typeof(<PopupDialogCallBack>d__8))]
		public unsafe static ETTask PopupDialogCallBack(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<PopupDialogCallBack>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NodeHandlerTools.<PopupDialogCallBack>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SkipDialog(TriggerNode node, Evt_DialogueSkip param)
		{
			FlowOutput flowOutput = default;
			Graph graph = default;
			Story story = default;
			ISkipableNode skipableNode = default;
			BinderConnection binderConnection3 = default;
			object obj2 = default;
			CommonSkipEvent commonSkipEvent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					FlowOutput flowOutput3 = flowOutput;
					TraceRt.ViewEnter((235078213));
					obj = ((Port)(flowOutput3)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					goto IL_01bd;
				}
				case 7:
					graph = ((Node)(node)).graph;
					if (graph != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					if (((Graph)(graph)).allNodes != null)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					Log.LogInfo((string)("skip dialogue"));
					story = ((Node)(node)).GraphAgent<Story>();
					if (story != null)
					{
						num = 2;
						continue;
					}
					goto IL_0064;
				default:
					skipableNode = node as ISkipableNode;
					if (skipableNode == null)
					{
						return;
					}
					num = 8;
					continue;
				case 2:
					((Story)(story)).OssReportData.IsSkip = ExprUtility.Xor((-2097817526), (-2097817525));
					Log.Info((string)(ZString.Format((string)("[Story][OssReport]埋点数据记录 剧情跳过.剧情ID:{0}"), (((Story)(story)).StoryId))));
					((Story)(story)).SimulateAndRecordSkipPath((TriggerNode)(node));
					goto IL_0064;
				case 6:
					binderConnection3 = (BinderConnection)obj2;
					if (binderConnection3 == null)
					{
						num = 7;
						continue;
					}
					break;
				case 8:
					if (((ISkipableNode)(skipableNode)).canSkip)
					{
						num = 9;
						continue;
					}
					return;
				case 3:
					flowOutput = ((ISkipableNode)(skipableNode)).skipOutput;
					if (flowOutput == null)
					{
						obj = null;
						goto IL_01bd;
					}
					num = 5;
					continue;
				case 0:
					{
						List<Node>.Enumerator enumerator = ((Graph)(graph)).allNodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0271:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (commonSkipEvent.skip != null)
										{
											num = 3;
											continue;
										}
										break;
									default:
										commonSkipEvent = enumerator.Current as CommonSkipEvent;
										if (commonSkipEvent != null)
										{
											num = 2;
											continue;
										}
										break;
									case 5:
									{
										flowOutput = commonSkipEvent.skip;
										FlowOutput flowOutput2 = flowOutput;
										TraceRt.ViewEnter((ExprUtility.Multiply((998131711), (2069249931))));
										BinderConnection binderConnection2 = ((Port)(flowOutput2)).GetFirstOutputConnection();
										TraceRt.ViewExit();
										binderConnection3 = binderConnection2;
										goto end_IL_01ea;
									}
									case 1:
									{
										FlowOutput skip2 = commonSkipEvent.skip;
										TraceRt.ViewEnter((18456872));
										BinderConnection binderConnection4 = ((Port)(skip2)).GetFirstOutputConnection();
										TraceRt.ViewExit();
										if (((Connection)(binderConnection4)).targetNode != null)
										{
											num = 5;
											continue;
										}
										break;
									}
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01ea;
										}
										num = 0;
										continue;
									case 3:
									{
										FlowOutput skip = commonSkipEvent.skip;
										TraceRt.ViewEnter((68789729));
										BinderConnection binderConnection = ((Port)(skip)).GetFirstOutputConnection();
										TraceRt.ViewExit();
										if (binderConnection != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									}
									goto IL_0271;
									continue;
									end_IL_01ea:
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
					IL_01bd:
					obj2 = obj;
					num = 6;
					continue;
					IL_0064:
					num = 3;
					continue;
				}
				break;
			}
			num = ((binderConnection3 == null) ? 4 : 1);
			TriggerNode triggerNode = default;
						goto __obf_state_234_default;
			__obf_state_234_5:
				((Story)(story)).StoryFinishInfo.EndType = 1;
				return;
			__obf_state_234_3:
				{
					TraceRt.ViewEnter((420459624));
					ATriggerNodeHandler aTriggerNodeHandler = ((Node)(node)).GetHandler<ATriggerNodeHandler>();
					TraceRt.ViewExit();
					((ATriggerNodeHandler)(aTriggerNodeHandler)).OnNodeSkiped((TriggerNode)(node), (TriggerNode)(triggerNode));
					FlowOutput flowOutput4 = flowOutput;
					Flow flow = ((ISkipableNode)(skipableNode)).cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Xor((-1002441597), (-716015517))));
					((FlowOutput)(flowOutput4)).Call((flow));
					TraceRt.ViewExit();
					if (story != null)
					{
						goto __obf_state_234_5;
					}
					return;
				}
			__obf_state_234_default:
				triggerNode = null;
				if (((Connection)(binderConnection3)).targetNode is TriggerNode)
				{
					goto __obf_state_234_0;
				}
				goto IL_0392;
			__obf_state_234_4:
				((ETTask)(NodeHandlerTools.OnCutsceneSkipByTable((TriggerNode)(node)))).Coroutine();
				return;
			__obf_state_234_2:
				if (((Connection)(binderConnection3)).targetNode is DialogueNode)
				{
					DialogueUtil.ClearAllObjectState();
				}
				goto __obf_state_234_3;
			__obf_state_234_0:
				{
					triggerNode = ((Connection)(binderConnection3)).targetNode as TriggerNode;
					goto IL_0392;
				}
			IL_0392:
				goto __obf_state_234_2;


		}

		private static bool TryInterceptReviewSkip(Story story, Node targetNode)
		{
			int num = 10;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference2 = default;
			OutBattlePopupData outBattlePopupData2 = default;
			OutBattlePopupData outBattlePopupData3 = default;
			Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel2 = default;
			System.Action onOpenAction = default;
			OutBattlePopupData outBattlePopupData7 = default;
			OutBattlePopupData outBattlePopupData5 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference4 = default;
			Scene scene4 = default;
			ET.EventSystem eventSystem4 = default;
			System.Action onCloseAction = default;
			INodeIndex nodeIndex = default;
			Story story3 = default;
			StoryReviewSession storyReviewSession = default;
			object obj3 = default;
			int num2 = default;
			<>c__DisplayClass13_0 obj = default;
			while (true)
			{
				ET.EventSystem eventSystem5;
				Scene scene5;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference5;
				OutBattlePopupData outBattlePopupData8;
				OutBattlePopupData outBattlePopupData9;
				System.Action action2;
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference3;
				OutBattlePopupData outBattlePopupData4;
				OutBattlePopupData outBattlePopupData6;
				System.Action action;
				int num3;
				object obj2;
				switch (num)
				{
				case 9:
					eventSystem5 = eventSystem2;
					scene5 = scene2;
					reference5 = ref reference2;
					outBattlePopupData8 = outBattlePopupData2;
					outBattlePopupData9 = outBattlePopupData3;
					action2 = (<>c.<>9__13_1 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					goto IL_02fd;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					scene3 = YIUIComponent.ClientScene;
					evt_ShowUIPanel2 = new Evt_ShowUIPanel<OutBattlePopupData>
					{
						PanelName = "OutBattlePopupPanel"
					};
					reference3 = ref evt_ShowUIPanel2;
					outBattlePopupData4 = new OutBattlePopupData
					{
						PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
						Style = (MessageBoxStyle)3,
						ContentText = Lang.GetText((300642), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
						OkLabel = Lang.GetText((ExprUtility.Xor((1735809308), (1735577471))), (((byte)(0))) != 0),
						CancelLabel = Lang.GetText((0xE3E3CA7 ^ 238725827), (((byte)(0))) != 0)
					};
					outBattlePopupData6 = outBattlePopupData4;
					action = <>c.<>9__13_0;
					if (action == null)
					{
						onOpenAction = action;
						outBattlePopupData7 = outBattlePopupData6;
						outBattlePopupData5 = outBattlePopupData4;
						reference4 = ref reference3;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 11;
						break;
					}
					goto IL_02cd;
				case 0:
					eventSystem5 = eventSystem4;
					scene5 = scene4;
					reference5 = ref reference4;
					outBattlePopupData8 = outBattlePopupData5;
					outBattlePopupData7.OnOpenAction = onOpenAction;
					outBattlePopupData9 = outBattlePopupData8;
					action2 = <>c.<>9__13_1;
					if (action2 == null)
					{
						onCloseAction = action2;
						outBattlePopupData3 = outBattlePopupData9;
						outBattlePopupData2 = outBattlePopupData8;
						reference2 = ref reference5;
						scene2 = scene5;
						eventSystem2 = eventSystem5;
						num = 9;
						break;
					}
					goto IL_02fd;
				case 5:
					return (byte)(0) != 0;
				case 13:
					num3 = ((INodeIndex)(nodeIndex)).NodeIndex;
					goto IL_02a7;
				case 6:
					obj2 = ((Story)(story3)).ReviewSession;
					goto IL_0299;
				case 2:
					storyReviewSession = (StoryReviewSession)obj3;
					num = ((storyReviewSession != null) ? 3 : 5);
					break;
				case 7:
				{
					int num4 = num2;
					num = ((!((StoryReviewSession)(storyReviewSession)).IsNodeReadable((num4))) ? 8 : 1);
					break;
				}
				case 3:
					nodeIndex = targetNode as INodeIndex;
					if (nodeIndex != null)
					{
						num = 13;
						break;
					}
					num3 = -1;
					goto IL_02a7;
				case 12:
					obj2 = null;
					goto IL_0299;
				default:
				{
					obj = new <>c__DisplayClass13_0();
					obj.story = story;
					Story story2 = obj.story;
					if (story2 == null)
					{
						story3 = story2;
						num = 12;
					}
					else
					{
						story3 = story2;
						num = 6;
					}
					break;
				}
				case 11:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					outBattlePopupData4 = outBattlePopupData5;
					outBattlePopupData6 = outBattlePopupData7;
					action = (<>c.<>9__13_0 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					goto IL_02cd;
				case 4:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						ref Evt_ShowUIPanel<OutBattlePopupData> reference = ref reference2;
						OutBattlePopupData outBattlePopupData = outBattlePopupData2;
						outBattlePopupData3.OnCloseAction = onCloseAction;
						outBattlePopupData.Callback = obj.<TryInterceptReviewSkip>b__2;
						reference.p1 = outBattlePopupData;
						Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel = evt_ShowUIPanel2;
						TraceRt.ViewEnter((104980378));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return (byte)(1) != 0;
					}
					IL_02a7:
					num2 = num3;
					num = 7;
					break;
					IL_02fd:
					onCloseAction = action2;
					outBattlePopupData3 = outBattlePopupData9;
					outBattlePopupData2 = outBattlePopupData8;
					reference2 = ref reference5;
					scene2 = scene5;
					eventSystem2 = eventSystem5;
					num = 4;
					break;
					IL_02cd:
					onOpenAction = action;
					outBattlePopupData7 = outBattlePopupData6;
					outBattlePopupData5 = outBattlePopupData4;
					reference4 = ref reference3;
					scene4 = scene3;
					eventSystem4 = eventSystem3;
					num = 0;
					break;
					IL_0299:
					obj3 = obj2;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnReviewSkipConfirmCallback>d__14))]
		private unsafe static ETTask OnReviewSkipConfirmCallback(Story story, MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<OnReviewSkipConfirmCallback>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.story = story;
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NodeHandlerTools.<OnReviewSkipConfirmCallback>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCutsceneSkipByTableConfirm>d__15))]
		public unsafe static ETTask OnCutsceneSkipByTableConfirm(TriggerNode node)
		{
			<OnCutsceneSkipByTableConfirm>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NodeHandlerTools.<OnCutsceneSkipByTableConfirm>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ShowSummaryPanel(TriggerNode node, int skipTextId = 0)
		{
			int num = 5;
			ET.EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference4 = default;
			OutBattlePopupData outBattlePopupData7 = default;
			OutBattlePopupData outBattlePopupData6 = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference2 = default;
			OutBattlePopupData outBattlePopupData2 = default;
			OutBattlePopupData outBattlePopupData3 = default;
			string contentText = default;
			cfg.common.Text text = default;
			int num2 = default;
			<>c__DisplayClass16_0 obj = default;
			System.Action onOpenAction = default;
			System.Action onCloseAction = default;
			Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel2 = default;
			MessageBoxStyle style = default;
			while (true)
			{
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference3;
				OutBattlePopupData outBattlePopupData4;
				OutBattlePopupData outBattlePopupData5;
				System.Action action;
				ET.EventSystem eventSystem5;
				Scene scene5;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference5;
				OutBattlePopupData outBattlePopupData8;
				OutBattlePopupData outBattlePopupData9;
				System.Action action2;
				switch (num)
				{
				case 0:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					outBattlePopupData4 = outBattlePopupData7;
					outBattlePopupData5 = outBattlePopupData6;
					action = (<>c.<>9__16_0 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					goto IL_0211;
				case 7:
					eventSystem5 = eventSystem2;
					scene5 = scene2;
					reference5 = ref reference2;
					outBattlePopupData8 = outBattlePopupData2;
					outBattlePopupData9 = outBattlePopupData3;
					action2 = (<>c.<>9__16_1 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					goto IL_0241;
				case 3:
					contentText = ((cfg.common.Text)(text)).Zh;
					goto IL_0134;
				case 6:
					contentText = "";
					text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((num2));
					if (text != null)
					{
						num = 3;
						break;
					}
					goto IL_0134;
				default:
					obj = new <>c__DisplayClass16_0();
					obj.node = node;
					if (!(obj.node is ISkipableNode))
					{
						return;
					}
					num = 8;
					break;
				case 1:
					eventSystem5 = eventSystem4;
					scene5 = scene4;
					reference5 = ref reference4;
					outBattlePopupData8 = outBattlePopupData7;
					outBattlePopupData6.OnOpenAction = onOpenAction;
					outBattlePopupData9 = outBattlePopupData8;
					action2 = <>c.<>9__16_1;
					if (action2 == null)
					{
						onCloseAction = action2;
						outBattlePopupData3 = outBattlePopupData9;
						outBattlePopupData2 = outBattlePopupData8;
						reference2 = ref reference5;
						scene2 = scene5;
						eventSystem2 = eventSystem5;
						num = 7;
						break;
					}
					goto IL_0241;
				case 2:
					eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					scene3 = YIUIComponent.ClientScene;
					evt_ShowUIPanel2 = new Evt_ShowUIPanel<OutBattlePopupData>
					{
						PanelName = "OutBattlePopupPanel"
					};
					reference3 = ref evt_ShowUIPanel2;
					outBattlePopupData4 = new OutBattlePopupData
					{
						PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
						Title = "剧情概要",
						Style = style,
						ContentText = contentText,
						IsNeedEscapeContent = ((byte)(1) != 0)
					};
					outBattlePopupData5 = outBattlePopupData4;
					action = <>c.<>9__16_0;
					if (action == null)
					{
						onOpenAction = action;
						outBattlePopupData6 = outBattlePopupData5;
						outBattlePopupData7 = outBattlePopupData4;
						reference4 = ref reference3;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 0;
						break;
					}
					goto IL_0211;
				case 8:
					style = (MessageBoxStyle)3;
					num2 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DEFAULTSKIPTEXTID;
					if (skipTextId > 0)
					{
						num2 = skipTextId;
					}
					num = 6;
					break;
				case 4:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						ref Evt_ShowUIPanel<OutBattlePopupData> reference = ref reference2;
						OutBattlePopupData outBattlePopupData = outBattlePopupData2;
						outBattlePopupData3.OnCloseAction = onCloseAction;
						outBattlePopupData.Callback = obj.<ShowSummaryPanel>b__2;
						reference.p1 = outBattlePopupData;
						Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel = evt_ShowUIPanel2;
						TraceRt.ViewEnter((50374744));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_0134:
					num = 2;
					break;
					IL_0241:
					onCloseAction = action2;
					outBattlePopupData3 = outBattlePopupData9;
					outBattlePopupData2 = outBattlePopupData8;
					reference2 = ref reference5;
					scene2 = scene5;
					eventSystem2 = eventSystem5;
					num = 4;
					break;
					IL_0211:
					onOpenAction = action;
					outBattlePopupData6 = outBattlePopupData5;
					outBattlePopupData7 = outBattlePopupData4;
					reference4 = ref reference3;
					scene4 = scene3;
					eventSystem4 = eventSystem3;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnCutsceneSkipByTable>d__17))]
		public unsafe static ETTask OnCutsceneSkipByTable(TriggerNode node)
		{
			<OnCutsceneSkipByTable>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NodeHandlerTools.<OnCutsceneSkipByTable>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitBeforeSkip>d__18))]
		private unsafe static ETTask WaitBeforeSkip(TriggerNode node, List<CStorySkipTransistionBase> transistions)
		{
			<WaitBeforeSkip>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.node = node;
			obj.transistions = transistions;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NodeHandlerTools.<WaitBeforeSkip>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsTransPanel(string panelName)
		{
			return ((TbTransitionUI)(((Tables)(CfgManager.tables)).TbTransitionUI)).GetOrDefault((string)(panelName)) != null;
		}

		private static bool IsReviewingStory(TriggerNode node)
		{
			int num = 1;
			Story story = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Story)(story)).IsReviewing;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				story = ((Node)(node)).GraphAgent<Story>();
				num = ((story == null) ? 0 : 2);
			}
		}

		private static bool IsReviewSkipPanelInReview(TriggerNode node, string panelName)
		{
			return StoryReviewSkipPanels.ShouldSkip((Story)(((Node)(node)).GraphAgent<Story>()), (string)(panelName));
		}

		[AsyncStateMachine(typeof(<AutoClosePanel>d__22))]
		private unsafe static ETTask AutoClosePanel(int awaitTime, string panelName)
		{
			<AutoClosePanel>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.awaitTime = awaitTime;
			obj.panelName = panelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NodeHandlerTools.<AutoClosePanel>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnPanelClose(this TriggerNode self, OnClosePanelStart param)
		{
			int num = 0;
			ISkipableNode skipableNode = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (param.PanelName == ((ISkipableNode)(skipableNode)).waitPanelCloseName)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((ETTask)(((ISkipableNode)(skipableNode)).waitPanelCloseTcs)).SetResult();
					return;
				case 2:
					if (((ISkipableNode)(skipableNode)).waitPanelCloseTcs != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				skipableNode = self as ISkipableNode;
				if (skipableNode == null)
				{
					return;
				}
				num = 2;
			}
		}

		public static void OnDialogueSkip(this TriggerNode self, Evt_DialogueSkip param)
		{
			NodeHandlerTools.SkipDialog((TriggerNode)(self), (param));
		}
	}
}
