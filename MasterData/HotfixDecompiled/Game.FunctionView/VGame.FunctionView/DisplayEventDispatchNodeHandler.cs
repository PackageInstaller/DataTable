namespace VGame.FunctionView
{
	public class DisplayEventDispatchNodeHandler : AExecTriggerNodeHandler<DisplayEventDispatchNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplayEventDispatchNode node;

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
					int num2 = ((num == 0) ? 5 : 8);
					int[] array = default;
					int num3 = default;
					ETTask eTTask = default;
					FlowOutput flowOutput = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							array = ((ValueInput<int[]>)(node.slotIndicesInput)).value;
							num3 = 0;
							goto IL_00bc;
						case 12:
							if (node.slotIndicesInput == null)
							{
								break;
							}
							num2 = 0;
							continue;
						default:
							node.cachedFlow = this.flow;
							if (node.eventOutputs == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 7:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0116;
						case 11:
							if (array[num3] >= 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_024a;
						case 13:
							if (array[num3] < node.eventOutputs.Length)
							{
								num2 = 6;
								continue;
							}
							goto IL_024a;
						case 1:
							num2 = ((num3 >= array.Length) ? 7 : 11);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							num3 += 1;
							goto IL_00bc;
						case 9:
						{
							FlowOutput flowOutput2 = flowOutput;
							Flow flow = this.flow;
							TraceRt.ViewEnter((127708509));
							((FlowOutput)(flowOutput2)).Call((flow));
							TraceRt.ViewExit();
							goto IL_024a;
						}
						case 6:
							flowOutput = node.eventOutputs[array[num3]];
							if (flowOutput != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_024a;
						case 2:
							if (node.eventOutputs.Length == 0)
							{
								break;
							}
							num2 = 12;
							continue;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00bc:
							num2 = 1;
							continue;
							IL_0116:
							num2 = 10;
							continue;
							IL_024a:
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

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(DisplayEventDispatchNode flowNode)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= flowNode.outputCount)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					FlowOutput[] eventOutputs = flowNode.eventOutputs;
					int num3 = num2;
					string text = ZString.Format((string)("Out{0}"), (num2));
					TraceRt.ViewEnter((163671667));
					FlowOutput flowOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					eventOutputs[num3] = flowOutput;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
				{
					TraceRt.ViewEnter((ExprUtility.Xor((146630664), (213602951))));
					ValueInput<int[]> slotIndicesInput = ((FlowNode)(flowNode)).AddValueInput<int[]>((string)("SlotIndices"), (string)(""));
					TraceRt.ViewExit();
					flowNode.slotIndicesInput = slotIndicesInput;
					flowNode.eventOutputs = new FlowOutput[flowNode.outputCount];
					num2 = 0;
					break;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, DisplayEventDispatchNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayEventDispatchNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
