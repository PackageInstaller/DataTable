namespace VGame.FunctionView
{
	public class DisplayEventTriggerNodeHandler : AExecTriggerNodeHandler<DisplayEventTriggerNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public DisplayEventTriggerNode flowNode;

			internal int[] <RegisterCustomPorts>b__0()
			{
				return flowNode.displayEvent.SlotIndices.ToArray();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplayEventTriggerNode node;

			public Flow flow;

			public DisplayEventTriggerNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DisplayEventTriggerNodeHandler displayEventTriggerNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								node.cachedFlow = flow;
								((DisplayEventTriggerNodeHandler)(displayEventTriggerNodeHandler)).RegisterEvents((DisplayEventTriggerNode)(node));
								break;
							}
							IL_0050:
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

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(DisplayEventTriggerNode flowNode)
		{
			int num = 4;
			int num2 = default;
			<>c__DisplayClass2_0 obj = default;
			DisplayEventType item = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += 1;
					break;
				default:
				{
					obj = new <>c__DisplayClass2_0();
					obj.flowNode = flowNode;
					DisplayEventTriggerNode displayEventTriggerNode = obj.flowNode;
					DisplayEventTriggerNode displayEventTriggerNode2 = obj.flowNode;
					ValueHandler<int[]> valueHandler = obj.<RegisterCustomPorts>b__0;
					TraceRt.ViewEnter((203025443));
					ValueOutput<int[]> slotIndicesOutput = ((FlowNode)(displayEventTriggerNode2)).AddValueOutput((string)("SlotIndices"), (ValueHandler<int[]>)(valueHandler), (string)(""));
					TraceRt.ViewExit();
					displayEventTriggerNode.slotIndicesOutput = slotIndicesOutput;
					int num3 = ExprUtility.Add((-201418147), (201418157));
					obj.flowNode.eventOutputs = new FlowOutput[num3];
					if (obj.flowNode.listenEvents == null)
					{
						return;
					}
					num = 1;
					continue;
				}
				case 5:
					if (num2 >= ExprUtility.Add((-201418147), (201418157)))
					{
						return;
					}
					num = 0;
					continue;
				case 3:
				{
					FlowOutput[] eventOutputs = obj.flowNode.eventOutputs;
					int num4 = num2;
					DisplayEventTriggerNode displayEventTriggerNode3 = obj.flowNode;
					string text = item.ToString();
					TraceRt.ViewEnter((485151138));
					FlowOutput flowOutput = ((FlowNode)(displayEventTriggerNode3)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					eventOutputs[num4] = flowOutput;
					goto IL_00e1;
				}
				case 1:
					if (obj.flowNode.listenEvents.Count == 0)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					item = (DisplayEventType)num2;
					if (obj.flowNode.listenEvents.Contains(item))
					{
						num = 3;
						continue;
					}
					goto IL_00e1;
				case 2:
					{
						num2 = 0;
						break;
					}
					IL_00e1:
					num = 6;
					continue;
				}
				num = 5;
			}
		}

		private void RegisterEvents(DisplayEventTriggerNode node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (node.eventDispatcherComp != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(node.eventDispatcherComp)).RegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnEvent)), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void UnRegisterEvents(DisplayEventTriggerNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (node.eventDispatcherComp != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnEvent)));
					return;
				}
				num = 1;
			}
		}

		public override void OnGraphStarted(DisplayEventTriggerNode node)
		{
			node.eventDispatcherComp = ((Entity)(((Node)(node)).ClientScene())).GetComponent<EventDispatcherComponent>();
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__6))]
		protected unsafe override ETTask ExecAsync(Flow flow, DisplayEventTriggerNode node)
		{
			<ExecAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayEventTriggerNodeHandler.<ExecAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(DisplayEventTriggerNode node)
		{
			((DisplayEventTriggerNodeHandler)(this)).OnNodeFinish((DisplayEventTriggerNode)(node));
		}

		private void OnNodeFinish(DisplayEventTriggerNode node)
		{
			((DisplayEventTriggerNodeHandler)(this)).UnRegisterEvents((DisplayEventTriggerNode)(node));
		}

		public void OnEvent(DisplayEventTriggerNode node, DisplayEvent displayEvent)
		{
			if (node == null)
			{
				return;
			}
			int num = 0;
			int eventType = default;
			FlowOutput flowOutput = default;
			Flow cachedFlow = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					eventType = (int)displayEvent.EventType;
					if (eventType >= 0)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
				{
					FlowOutput flowOutput2 = flowOutput;
					Flow flow = cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Multiply((493939773), (-829804097))));
					((FlowOutput)(flowOutput2)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					flowOutput = node.eventOutputs[eventType];
					if (flowOutput != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (eventType >= node.eventOutputs.Length)
					{
						return;
					}
					num = 1;
					continue;
				}
				cachedFlow = node.cachedFlow;
				node.displayEvent = displayEvent;
				if (node.eventOutputs != null)
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
