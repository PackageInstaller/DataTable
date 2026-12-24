namespace VGame.FunctionView.NewbieGuide
{
	public class GuideEventSwitchNodeHandler : AGuideFlowNodeHandler<GuideEventSwitchNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AdvanceAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideEventSwitchNode node;

			public FlowOutput port;

			public GuideEventSwitchNodeHandler <>4__this;

			private Flow <flow>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideEventSwitchNodeHandler guideEventSwitchNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 14 : 15);
					ETTask<bool> eTTask2 = default;
					GuideGraph guideGraph = default;
					ETTask eTTask = default;
					FlowOutput flowOutput2 = default;
					BinderConnection binderConnection = default;
					Node node = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 20:
							eTTask2 = ((ETTask<bool>)(GuideTriggerScheduler.SaveFirstLockStoryModeFlag((guideGraph.GuideId), (this.node.CheckpointStepId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0372;
						case 1:
							eTTask = ((ETTask)(GuideEventSwitchNodeHandler.CloseGuidePanelAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01c1;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 12:
						{
							FlowOutput flowOutput3 = flowOutput2;
							TraceRt.ViewEnter((30588045));
							BinderConnection binderConnection2 = ((Port)(flowOutput3)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							if (binderConnection2 == null)
							{
								binderConnection = binderConnection2;
								num2 = 13;
							}
							else
							{
								binderConnection = binderConnection2;
								num2 = 19;
							}
							continue;
						}
						case 16:
							obj = null;
							goto IL_03f8;
						case 13:
							obj = null;
							goto IL_03f8;
						case 4:
							node = (Node)obj2;
							if (!(node is GuideCompositeNode))
							{
								num2 = 17;
								continue;
							}
							goto IL_02d6;
						case 18:
							if (guideGraph.GuideId > 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_0319;
						case 6:
							if (!GuideTriggerService.IsPreviewRunning)
							{
								num2 = 20;
								continue;
							}
							goto IL_0319;
						default:
							num2 = ((num != (1)) ? 7 : 5);
							continue;
						case 17:
							if (!(node is GuideEventSwitchNode))
							{
								num2 = 1;
								continue;
							}
							goto IL_02d6;
						case 7:
						{
							<flow>5__2 = this.node.cachedFlow;
							this.node.cachedFlow = default;
							FlowOutput flowOutput = port;
							if (flowOutput == null)
							{
								flowOutput2 = flowOutput;
								num2 = 16;
							}
							else
							{
								flowOutput2 = flowOutput;
								num2 = 12;
							}
							continue;
						}
						case 11:
							if (this.node.IsCheckpoint)
							{
								num2 = 9;
								continue;
							}
							goto IL_0319;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_02d6;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c1;
						case 19:
							obj = ((Connection)(binderConnection)).targetNode;
							goto IL_03f8;
						case 9:
							guideGraph = ((Node)(this.node)).graph as GuideGraph;
							if (guideGraph != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_0319;
						case 5:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0372;
						case 2:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_0319;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							{
								((AGuideFlowNodeHandler<GuideEventSwitchNode>)(guideEventSwitchNodeHandler)).CallPort((<flow>5__2), (GuideEventSwitchNode)(this.node), (FlowOutput)(port));
								break;
							}
							IL_02d6:
							num2 = 11;
							continue;
							IL_03f8:
							obj2 = obj;
							num2 = 4;
							continue;
							IL_01c1:
							num2 = 0;
							continue;
							IL_0319:
							num2 = 8;
							continue;
							IL_0372:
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
					<flow>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<flow>5__2 = default;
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
		private struct <CloseGuidePanelAsync>d__10 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((30836715));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_010c;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010c;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_010c:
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
		private struct <ExecAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideEventSwitchNodeHandler <>4__this;

			public GuideEventSwitchNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideEventSwitchNodeHandler guideEventSwitchNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						default:
							num2 = ((num == (1)) ? 0 : 3);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 4:
						{
							GuideEventSwitchNode guideEventSwitchNode = node;
							TraceRt.ViewEnter((496870123));
							string text = ((Node)(guideEventSwitchNode)).name;
							TraceRt.ViewExit();
							Log.Error((string)(ZString.Format((string)("[新手引导] 事件分发节点未配置分支事件Key，结束图 节点:{0}"), (string)(text))));
							eTTask = ((ETTask)(GuideEventSwitchNodeHandler.CloseGuidePanelAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_006c;
						}
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							((AGuideFlowNodeHandler<GuideEventSwitchNode>)(guideEventSwitchNodeHandler)).CallPort((flow), (GuideEventSwitchNode)(node), (FlowOutput)(null));
							break;
						case 6:
							node.cachedFlow = flow;
							node.IsWaiting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							guideEventSwitchNodeHandler._waitingNode = node;
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideWaitEventNotify>)(new Action<Evt_NewbieGuideWaitEventNotify>(node.OnWaitEventNotify)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0075;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							if (node.caseOutputs.Count != 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_01b9;
						case 3:
							((GuideEventSwitchNodeHandler)(guideEventSwitchNodeHandler)).StopWaiting();
							if (node.caseOutputs != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_01b9;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006c:
							num2 = 7;
							continue;
							IL_01b9:
							num2 = 4;
							continue;
							IL_0075:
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

		private const string CasePortIdPrefix = "Case";

		private GuideEventSwitchNode _waitingNode;

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override bool RegisterFailureOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(GuideEventSwitchNode node)
		{
			int num = 3;
			int num4 = default;
			List<string> caseEventKeys = default;
			int num2 = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 5:
					num4 = ((caseEventKeys.Count < 8) ? caseEventKeys.Count : 8);
					num = 1;
					continue;
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					text = caseEventKeys[num2];
					break;
				case 4:
				{
					string text2 = (string)obj;
					List<FlowOutput> caseOutputs = node.caseOutputs;
					string text3 = ZString.Concat((string)("Case"), (num2));
					TraceRt.ViewEnter((ExprUtility.Add((209774325), (-70592787))));
					FlowOutput item = ((FlowNode)(node)).AddFlowOutput((string)(text2), (string)(text3));
					TraceRt.ViewExit();
					caseOutputs.Add(item);
					num2 += 1;
					goto IL_00f1;
				}
				case 0:
					if (!string.IsNullOrEmpty(caseEventKeys[num2]))
					{
						num = 6;
						continue;
					}
					text = "(空)";
					break;
				case 1:
					num3 = num4;
					num2 = 0;
					goto IL_00f1;
				default:
					{
						node.caseOutputs = new List<FlowOutput>();
						caseEventKeys = node.CaseEventKeys;
						if (caseEventKeys == null)
						{
							return;
						}
						num = 5;
						continue;
					}
					IL_00f1:
					num = 2;
					continue;
				}
				obj = text;
				num = 4;
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__7))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideEventSwitchNode node)
		{
			<ExecAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideEventSwitchNodeHandler.<ExecAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal void OnWaitEvent(GuideEventSwitchNode node, string key)
		{
			int num2 = default;
						goto __obf_state_399_default;
			__obf_state_399_1:
				if (!node.IsWaiting)
				{
					return;
				}
				goto __obf_state_399_3;
			__obf_state_399_default:
				if (node == _waitingNode)
				{
					goto __obf_state_399_1;
				}
				return;
			__obf_state_399_3:
				num2 = GuideEventSwitchNodeHandler.FindCaseIndex((GuideEventSwitchNode)(node), (string)(key));
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_399_2;
			__obf_state_399_2:
				{
					((GuideEventSwitchNodeHandler)(this)).StopWaiting();
					FlowOutput flowOutput = node.caseOutputs[num2];
					((ETTask)(((GuideEventSwitchNodeHandler)(this)).AdvanceAsync((GuideEventSwitchNode)(node), (FlowOutput)(flowOutput)))).Coroutine();
					return;
				}


		}

		[AsyncStateMachine(typeof(<AdvanceAsync>d__9))]
		private unsafe ETTask AdvanceAsync(GuideEventSwitchNode node, FlowOutput port)
		{
			<AdvanceAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.port = port;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideEventSwitchNodeHandler.<AdvanceAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseGuidePanelAsync>d__10))]
		private unsafe static ETTask CloseGuidePanelAsync()
		{
			<CloseGuidePanelAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideEventSwitchNodeHandler.<CloseGuidePanelAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static int FindCaseIndex(GuideEventSwitchNode node, string key)
		{
			int num = 6;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int count;
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(key))
					{
						num = 8;
						break;
					}
					goto IL_0091;
				case 3:
					count = node.CaseEventKeys.Count;
					goto IL_013e;
				case 1:
					if (num4 < num3)
					{
						num = 2;
						break;
					}
					return -1;
				case 7:
					num = ((node.CaseEventKeys.Count >= node.caseOutputs.Count) ? 4 : 3);
					break;
				case 0:
					if (node.caseOutputs != null)
					{
						num = 7;
						break;
					}
					goto IL_0091;
				case 2:
					if (node.CaseEventKeys[num4] == key)
					{
						return num4;
					}
					num = 5;
					break;
				case 5:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00a3;
				case 9:
					num3 = num2;
					num4 = 0;
					goto IL_00a3;
				case 8:
					if (node.CaseEventKeys != null)
					{
						num = 0;
						break;
					}
					goto IL_0091;
				case 4:
					{
						count = node.caseOutputs.Count;
						goto IL_013e;
					}
					IL_013e:
					num2 = count;
					num = 9;
					break;
					IL_00a3:
					num = 1;
					break;
					IL_0091:
					return -1;
				}
			}
		}

		private void StopWaiting()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_waitingNode == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideWaitEventNotify>)(new Action<Evt_NewbieGuideWaitEventNotify>(_waitingNode.OnWaitEventNotify)));
					_waitingNode.IsWaiting = (byte)(0) != 0;
					_waitingNode = null;
					return;
				}
				num = 0;
			}
		}

		public override void OnGraphStoped(GuideEventSwitchNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					node.cachedFlow = default;
					num = ((node == _waitingNode) ? 2 : 1);
					break;
				case 1:
					node.IsWaiting = (byte)(0) != 0;
					return;
				case 2:
				{
					((GuideEventSwitchNodeHandler)(this)).StopWaiting();
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((478334189));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
