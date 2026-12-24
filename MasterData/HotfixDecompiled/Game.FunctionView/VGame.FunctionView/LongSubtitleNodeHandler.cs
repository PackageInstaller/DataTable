namespace VGame.FunctionView
{
	public class LongSubtitleNodeHandler : AExecTriggerNodeHandler<LongSubtitleNode>, ICloseAbleHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_CloseUIPanelWithOutTween evt_CloseUIPanelWithOutTween = new Evt_CloseUIPanelWithOutTween
							{
								PanelName = "LongSubtitlesPanel"
							};
							TraceRt.ViewEnter((129821912 ^ 0x4761A67));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_CloseUIPanelWithOutTween));
							TraceRt.ViewExit();
							((ETTask)(eTTask3)).Coroutine();
							goto IL_00c6;
						}
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "LongSubtitlesPanel"
							};
							TraceRt.ViewEnter((494201743));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							((ETTask)(eTTask2)).Coroutine();
							goto IL_00c6;
						}
						default:
							num2 = (((param & (1)) != 0) ? 2 : 4);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						case 0:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01ad;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ad:
							num2 = 6;
							continue;
							IL_00c6:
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
		private struct <ClosePreviousNode>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitleNodeHandler <>4__this;

			public LongSubtitleNode _catchNode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitleNodeHandler longSubtitleNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					ICloseAbleHandler closeAbleHandler = default;
					FlowNode flowNode = default;
					AFlowNodeHandler aFlowNodeHandler = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((ICloseAbleHandler)(closeAbleHandler)).Close((AGlobalScriptBase)(_catchNode), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_005b;
						case 4:
						{
							FlowNode flowNode2 = flowNode;
							TraceRt.ViewEnter((226685630));
							((Node)(flowNode2)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler)));
							TraceRt.ViewExit();
							closeAbleHandler = aFlowNodeHandler as ICloseAbleHandler;
							if (closeAbleHandler != null)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						default:
							flowNode = ((ATriggerNodeHandler)(longSubtitleNodeHandler)).GetInputNode<FlowNode>((FlowInput)(_catchNode.input));
							if (flowNode == null)
							{
								break;
							}
							num2 = 4;
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_005b;
							}
							IL_005b:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitleNodeHandler <>4__this;

			public LongSubtitleNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitleNodeHandler longSubtitleNodeHandler = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 0, 
						1 => 2, 
						0 => 6, 
						_ => 3, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0255;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((LongSubtitleNodeHandler)(longSubtitleNodeHandler)).ClosePreviousNode((LongSubtitleNode)(longSubtitleNodeHandler.cachedNode)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00f1;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						default:
							longSubtitleNodeHandler.cachedNode = node;
							longSubtitleNodeHandler.cachedNode.cachedFlow = flow;
							((EventDispatcherComponent)(((Entity)(((Node)(longSubtitleNodeHandler.cachedNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_LongSubtitlesFinish>)(new Action<Evt_LongSubtitlesFinish>(longSubtitleNodeHandler.OnCallBack)), (((byte)(0))) != 0);
							eTTask = ((ETTask)(((LongSubtitleNode)(longSubtitleNodeHandler.cachedNode)).LoadSpriteAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0142;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0142;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<LongSubtitleNode> evt_ShowUIPanel = new Evt_ShowUIPanel<LongSubtitleNode>
							{
								PanelName = "LongSubtitlesPanel",
								p1 = longSubtitleNodeHandler.cachedNode
							};
							TraceRt.ViewEnter((238228379));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((LongSubtitleNodeHandler)(longSubtitleNodeHandler)).OnExec())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0255;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0142:
							num2 = 4;
							continue;
							IL_0255:
							num2 = 5;
							continue;
							IL_00f1:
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
		private struct <OnExec>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitleNodeHandler <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				LongSubtitleNodeHandler longSubtitleNodeHandler = <>4__this;
				try
				{
					switch (0)
					{
					default:
						DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(longSubtitleNodeHandler.cachedNode));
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
		private struct <Prepare>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LongSubtitleNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
						{
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((519421594));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							goto IL_0063;
						}
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0063;
						default:
							num2 = ((!((FlowNode)(node)).isPreparing) ? 6 : 2);
							continue;
						case 6:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 2:
							num2 = ((!((FlowNode)(node)).blockOnPrepare) ? 8 : 5);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0227;
						case 5:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<LongSubtitleNode, bool> evt_ShowUIPanel = new Evt_ShowUIPanel<LongSubtitleNode, bool>
							{
								PanelName = "LongSubtitlesPanel",
								p1 = node,
								p2 = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
							};
							TraceRt.ViewEnter((475044359));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0227;
						}
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0227:
							num2 = 1;
							continue;
							IL_0063:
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

		private LongSubtitleNode cachedNode;

		public override void OnNodePreload(LongSubtitleNode flowNode, List<string> lstRes)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!lstRes.Contains("VGameUI/LongSubtitles/Prefabs/LongSubtitlesPanel.prefab"))
					{
						break;
					}
					return;
				case 0:
					lstRes.Add("VGameUI/LongSubtitles/Prefabs/LongSubtitlesPanel.prefab");
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__2))]
		public unsafe override ETTask<bool> Prepare(Flow flow, LongSubtitleNode node)
		{
			<Prepare>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LongSubtitleNodeHandler.<Prepare>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, LongSubtitleNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LongSubtitleNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(LongSubtitleNode flowNode)
		{
			((ATriggerNodeHandler<LongSubtitleNode>)(this)).OnGraphStoped((LongSubtitleNode)(flowNode));
			((ETTask)(((LongSubtitleNodeHandler)(this)).Close((AGlobalScriptBase)(null), (0)))).Coroutine();
		}

		private void OnCallBack(Evt_LongSubtitlesFinish evt)
		{
			int num = 7;
			StoryComponent storyComponent = default;
			int? num5 = default;
			Action<ICutToNodeBase, AGlobalScriptBase, int> action2 = default;
			LongSubtitleNode longSubtitleNode2 = default;
			Story story2 = default;
			Action<ICutToNodeBase, AGlobalScriptBase, int> action4 = default;
			LongSubtitleNode longSubtitleNode4 = default;
			int num8 = default;
			int? num2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				Action<ICutToNodeBase, AGlobalScriptBase, int> action3;
				LongSubtitleNode longSubtitleNode3;
				int num4;
				int? num3;
				switch (num)
				{
				case 11:
					((StoryComponent)(storyComponent)).SetLastSceneStoryID((num5));
					goto IL_01be;
				case 8:
					action3 = action2;
					longSubtitleNode3 = longSubtitleNode2;
					num4 = 1;
					goto IL_0206;
				case 12:
				{
					Action<ICutToNodeBase, AGlobalScriptBase, int> action = OnCloseCallBack;
					LongSubtitleNode longSubtitleNode = cachedNode;
					if (!evt.closeImedia)
					{
						longSubtitleNode2 = longSubtitleNode;
						action2 = action;
						num = 6;
					}
					else
					{
						longSubtitleNode2 = longSubtitleNode;
						action2 = action;
						num = 8;
					}
					break;
				}
				case 3:
					num3 = ((Story)(story2)).StoryId;
					goto IL_0234;
				case 9:
					storyComponent = ((Entity)(((Node)(cachedNode)).ClientScene())).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 11;
						break;
					}
					goto IL_01be;
				case 1:
					num3 = null;
					goto IL_0234;
				case 10:
				{
					DialogueUtil.SetCutToNodeDelayExecutionCallback((Action<ICutToNodeBase, AGlobalScriptBase, int>)(action4), (ICutToNodeBase)(longSubtitleNode4), (num8));
					Story story = ((Node)(cachedNode)).GraphAgent<Story>();
					if (story == null)
					{
						story2 = story;
						num = 1;
					}
					else
					{
						story2 = story;
						num = 3;
					}
					break;
				}
				case 2:
				{
					num5 = num2;
					int? num6 = num5;
					int num7 = 0;
					if (ExprUtility.And(((num6.GetValueOrDefault() > num7) ? 1 : 0), (num6.HasValue ? 1 : 0)) != 0)
					{
						num = 9;
						break;
					}
					goto IL_01be;
				}
				case 5:
					num = 12;
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_LongSubtitlesFinish>)(new Action<Evt_LongSubtitlesFinish>(OnCallBack)));
					goto case 5;
				case 6:
					action3 = action2;
					longSubtitleNode3 = longSubtitleNode2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0206;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Node)(cachedNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 5;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 0;
					}
					break;
				}
				case 4:
					{
						FlowOutput output = cachedNode.output;
						Flow cachedFlow = cachedNode.cachedFlow;
						TraceRt.ViewEnter((445565289));
						((FlowOutput)(output)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_0234:
					num2 = num3;
					num = 2;
					break;
					IL_01be:
					num = 4;
					break;
					IL_0206:
					num8 = num4;
					longSubtitleNode4 = longSubtitleNode3;
					action4 = action3;
					num = 10;
					break;
				}
			}
		}

		private void OnCloseCallBack(ICutToNodeBase _catchNode, AGlobalScriptBase callNode, int param)
		{
			((ETTask)(((LongSubtitleNodeHandler)(this)).Close((AGlobalScriptBase)(callNode), (param)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ClosePreviousNode>d__7))]
		private unsafe ETTask ClosePreviousNode(LongSubtitleNode _catchNode)
		{
			<ClosePreviousNode>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj._catchNode = _catchNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LongSubtitleNodeHandler.<ClosePreviousNode>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnExec>d__8))]
		public unsafe ETTask OnExec()
		{
			<OnExec>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LongSubtitleNodeHandler.<OnExec>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Close>d__9))]
		public unsafe ETTask Close(AGlobalScriptBase caller, int param = 0)
		{
			<Close>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LongSubtitleNodeHandler.<Close>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
