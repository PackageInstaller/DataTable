namespace VGame.FunctionView
{
	public class CheckScheduleIDNodeHandler : AExecTriggerNodeHandler<CheckScheduleIDNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public CheckScheduleIDNodeHandler <>4__this;

			public CheckScheduleIDNode flowNode;

			internal FlowOutput <ExecAsync>b__0()
			{
				return ((CheckScheduleIDNodeHandler)(<>4__this)).SelectOutputPort((CheckScheduleIDNode)(flowNode));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CheckScheduleIDNodeHandler <>4__this;

			public CheckScheduleIDNode flowNode;

			private <>c__DisplayClass3_0 <>8__1;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CheckScheduleIDNodeHandler checkScheduleIDNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					FlowOutput flowOutput2 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							break;
						default:
							<>8__1 = new <>c__DisplayClass3_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.flowNode = flowNode;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005d;
						case 5:
						{
							FlowOutput flowOutput3 = flowOutput2;
							Flow flow = this.flow;
							TraceRt.ViewEnter((523962903));
							((FlowOutput)(flowOutput3)).Call((flow));
							TraceRt.ViewExit();
							break;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							FlowOutput flowOutput = ((ATriggerNodeHandler)(checkScheduleIDNodeHandler)).ResolveOutputPort((FlowNode)(<>8__1.flowNode), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((CheckScheduleIDNodeHandler)(<>8__1.<>4__this)).SelectOutputPort((CheckScheduleIDNode)(<>8__1.flowNode)))));
							if (flowOutput == null)
							{
								flowOutput2 = flowOutput;
								num2 = 3;
							}
							else
							{
								flowOutput2 = flowOutput;
								num2 = 5;
							}
							continue;
						}
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_005d;
							}
							IL_005d:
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

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(CheckScheduleIDNode flowNode)
		{
			TraceRt.ViewEnter((158999773));
			FlowOutput trueOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("true"), (string)(""));
			TraceRt.ViewExit();
			flowNode.TrueOutput = trueOutput;
			TraceRt.ViewEnter((347338984));
			FlowOutput falseOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("false"), (string)(""));
			TraceRt.ViewExit();
			flowNode.FalseOutput = falseOutput;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, CheckScheduleIDNode flowNode)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CheckScheduleIDNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private FlowOutput SelectOutputPort(CheckScheduleIDNode flowNode)
		{
			int num = 1;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return flowNode.FalseOutput;
				case 0:
					return flowNode.FalseOutput;
				case 2:
				{
					int item = ((IStoryDataProvider)(storyDataProvider)).GetScheduleID();
					num = (flowNode.ScheduleIDs.Contains(item) ? 4 : 3);
					break;
				}
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 2 : 0);
					break;
				case 4:
					return flowNode.TrueOutput;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(CheckScheduleIDNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((CheckScheduleIDNodeHandler)(this)).SelectOutputPort((CheckScheduleIDNode)(flowNode))));
		}
	}
}
