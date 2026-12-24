namespace VGame.FunctionView
{
	public class SelectPortByParamNodeHandler : AExecTriggerNodeHandler<SelectPortByParamNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Flow flow;

			public SelectPortByParamNode flowNode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							((ETTask)(eTTask)).GetResult();
							num3 = ((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this.flow)))->ReadParameter<int>((string)("SelectPortParam"));
							if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 2;
								continue;
							}
							goto IL_0095;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018b;
						case 2:
							if (num3 < flowNode.MaxCount)
							{
								num2 = 4;
								continue;
							}
							goto IL_0095;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_018b;
						case 3:
						{
							FlowOutput output = flowNode.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((369249162));
							((FlowOutput)(output)).Call((flow2));
							TraceRt.ViewExit();
							break;
						}
						case 4:
							{
								FlowOutput flowOutput = flowNode.outSelectionFlows[num3];
								Flow flow = this.flow;
								TraceRt.ViewEnter((ExprUtility.Xor((-1551095596), (-1491151729))));
								((FlowOutput)(flowOutput)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_0095:
							num2 = 3;
							continue;
							IL_018b:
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

		public const string SelectPortParam = "SelectPortParam";

		protected override void RegisterCustomPorts(SelectPortByParamNode flowNode)
		{
			int num2 = default;
						goto __obf_state_257_default;
			__obf_state_257_0:
				{
					List<FlowOutput> outSelectionFlows = flowNode.outSelectionFlows;
					string text = num2.ToString();
					TraceRt.ViewEnter((ExprUtility.Multiply((1449742627), (-599721837))));
					FlowOutput item = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					outSelectionFlows.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0025;
				}
			__obf_state_257_2:
				if (num2 < flowNode.MaxCount)
				{
					goto __obf_state_257_0;
				}
				return;
			__obf_state_257_default:
				{
					flowNode.outSelectionFlows = new List<FlowOutput>();
					num2 = 0;
					goto IL_0025;
				}
			IL_0025:
				goto __obf_state_257_2;


		}

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		protected unsafe override ETTask ExecAsync(Flow flow, SelectPortByParamNode flowNode)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SelectPortByParamNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
