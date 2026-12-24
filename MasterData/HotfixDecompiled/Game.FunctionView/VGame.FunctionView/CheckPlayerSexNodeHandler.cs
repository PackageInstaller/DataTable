namespace VGame.FunctionView
{
	public class CheckPlayerSexNodeHandler : AExecTriggerNodeHandler<CheckPlayerSexNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CheckPlayerSexNode flowNode;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 8 : 3);
					EnumGenderType enumGenderType = default;
					ETTask eTTask = default;
					PlayerComponent playerComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							FlowOutput womenOutput = flowNode.womenOutput;
							Flow flow3 = this.flow;
							TraceRt.ViewEnter((429760327));
							((FlowOutput)(womenOutput)).Call((flow3));
							TraceRt.ViewExit();
							break;
						}
						case 0:
							if (enumGenderType != (EnumGenderType)2)
							{
								goto IL_01a7;
							}
							num2 = 2;
							continue;
						case 5:
						{
							FlowOutput manOutput = flowNode.manOutput;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((35721974));
							((FlowOutput)(manOutput)).Call((flow2));
							TraceRt.ViewExit();
							break;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005d;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
							if (playerComponent != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a7;
						case 1:
							enumGenderType = ((PlayerComponent)(playerComponent)).Gender;
							num2 = ((enumGenderType != (EnumGenderType)(1)) ? 0 : 5);
							continue;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_005d;
						case 4:
							{
								FlowOutput unknowOutput = flowNode.unknowOutput;
								Flow flow = this.flow;
								TraceRt.ViewEnter((85325582));
								((FlowOutput)(unknowOutput)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_01a7:
							num2 = 4;
							continue;
							IL_005d:
							num2 = 7;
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

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(CheckPlayerSexNode flowNode)
		{
			TraceRt.ViewEnter((ExprUtility.Add((1946594055), (-1696280131))));
			FlowOutput manOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("man"), (string)(""));
			TraceRt.ViewExit();
			flowNode.manOutput = manOutput;
			TraceRt.ViewEnter((96255051));
			FlowOutput womenOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("women"), (string)(""));
			TraceRt.ViewExit();
			flowNode.womenOutput = womenOutput;
			TraceRt.ViewEnter((276511690));
			FlowOutput unknowOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("unknow"), (string)(""));
			TraceRt.ViewExit();
			flowNode.unknowOutput = unknowOutput;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, CheckPlayerSexNode flowNode)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CheckPlayerSexNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override FlowNode GetSimulatedNextNode(CheckPlayerSexNode flowNode)
		{
			if (flowNode == null)
			{
				return null;
			}
			int num = 5;
			EnumGenderType enumGenderType = default;
			PlayerComponent playerComponent = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					enumGenderType = ((PlayerComponent)(playerComponent)).Gender;
					num = ((enumGenderType == (EnumGenderType)(1)) ? 1 : 3);
					break;
				case 3:
					if (enumGenderType != (EnumGenderType)2)
					{
						goto IL_0088;
					}
					num = 0;
					break;
				case 0:
					flowOutput = flowNode.womenOutput;
					goto IL_0088;
				case 1:
					flowOutput = flowNode.manOutput;
					goto IL_0088;
				default:
					flowOutput = flowNode.unknowOutput;
					playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
					if (playerComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_0088;
				case 4:
					{
						return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(flowOutput));
					}
					IL_0088:
					num = 4;
					break;
				}
			}
		}
	}
}
