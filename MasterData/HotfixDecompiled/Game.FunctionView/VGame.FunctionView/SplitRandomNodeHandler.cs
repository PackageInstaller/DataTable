namespace VGame.FunctionView
{
	public class SplitRandomNodeHandler : AExecTriggerNodeHandler<SplitRandomNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public SplitRandomNodeHandler <>4__this;

			public SplitRandomNode flowNode;

			internal FlowOutput <ExecAsync>b__0()
			{
				return ((SplitRandomNodeHandler)(<>4__this)).SelectOutputPort((SplitRandomNode)(flowNode));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SplitRandomNodeHandler <>4__this;

			public SplitRandomNode flowNode;

			private <>c__DisplayClass3_0 <>8__1;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SplitRandomNodeHandler splitRandomNodeHandler = <>4__this;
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
							TraceRt.ViewEnter((524623818));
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
							FlowOutput flowOutput = ((ATriggerNodeHandler)(splitRandomNodeHandler)).ResolveOutputPort((FlowNode)(<>8__1.flowNode), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((SplitRandomNodeHandler)(<>8__1.<>4__this)).SelectOutputPort((SplitRandomNode)(<>8__1.flowNode)))));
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

		protected override void RegisterCustomPorts(SplitRandomNode flowNode)
		{
			int num2 = default;
						goto __obf_state_258_default;
			__obf_state_258_1:
				if (num2 < flowNode.PortCount)
				{
					goto __obf_state_258_0;
				}
				return;
			__obf_state_258_0:
				{
					List<FlowOutput> outSelectionFlows = flowNode.outSelectionFlows;
					string text = ZString.Format((string)("Out{0}"), (num2));
					TraceRt.ViewEnter((5104939));
					FlowOutput item = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					outSelectionFlows.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002d;
				}
			__obf_state_258_default:
				{
					flowNode.outSelectionFlows = new List<FlowOutput>();
					num2 = 0;
					goto IL_002d;
				}
			IL_002d:
				goto __obf_state_258_1;


		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, SplitRandomNode flowNode)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SplitRandomNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private FlowOutput SelectOutputPort(SplitRandomNode flowNode)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = RandomGenerator.RandomNumber((ExprUtility.Multiply((-1691519837), (0))), (flowNode.PortCount));
					goto IL_00ac;
				case 6:
					return flowNode.outSelectionFlows[num2];
				case 3:
					if (num2 < flowNode.outSelectionFlows.Count)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					num2 = ((SplitRandomNodeHandler)(this)).SelectByWeight((SplitRandomNode)(flowNode));
					goto IL_00ac;
				case 1:
					num2 = -1;
					num = ((flowNode.RandomMode != RandomMode.Average) ? 5 : 4);
					continue;
				default:
					if (flowNode.outSelectionFlows != null)
					{
						num = 2;
						continue;
					}
					goto IL_00dc;
				case 5:
					if (flowNode.RandomMode == (RandomMode)(1))
					{
						num = 8;
						continue;
					}
					goto IL_00ac;
				case 2:
					if (flowNode.outSelectionFlows.Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00dc;
				case 7:
					{
						if (num2 >= 0)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00ac:
					num = 7;
					continue;
					IL_00dc:
					return null;
				}
				break;
			}
			return null;
		}

		public override FlowNode GetSimulatedNextNode(SplitRandomNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((SplitRandomNodeHandler)(this)).SelectOutputPort((SplitRandomNode)(flowNode))));
		}

		private int SelectByWeight(SplitRandomNode flowNode)
		{
			int num = 11;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num5 = RandomGenerator.RandomNumber((0), (num3));
					num4 = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b5;
				case 2:
					num3 += flowNode.Weights[num6];
					num6 = ExprUtility.Add((num6), (1));
					goto IL_025d;
				case 1:
					if (flowNode.Weights.Count == 0)
					{
						goto IL_011e;
					}
					num = 13;
					break;
				case 12:
					num = ((num3 <= ExprUtility.Multiply((-1691519837), (0))) ? 4 : 5);
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00b5;
				case 0:
					if (num6 < flowNode.PortCount)
					{
						num = 2;
						break;
					}
					goto IL_00dc;
				default:
					if (flowNode.Weights != null)
					{
						num = 1;
						break;
					}
					goto IL_011e;
				case 13:
					num3 = 0;
					num6 = 0;
					goto IL_025d;
				case 9:
					return RandomGenerator.RandomNumber((0), (flowNode.PortCount));
				case 14:
					if (num6 < flowNode.Weights.Count)
					{
						num = 0;
						break;
					}
					goto IL_00dc;
				case 4:
					return RandomGenerator.RandomNumber((0), (flowNode.PortCount));
				case 10:
					if (num2 < flowNode.PortCount)
					{
						num = 3;
						break;
					}
					goto IL_00c1;
				case 3:
					num4 += flowNode.Weights[num2];
					if (num5 < num4)
					{
						return num2;
					}
					num = 7;
					break;
				case 6:
					if (num2 < flowNode.Weights.Count)
					{
						num = 10;
						break;
					}
					goto IL_00c1;
				case 8:
					{
						return ExprUtility.Subtract((flowNode.PortCount), (1));
					}
					IL_025d:
					num = 14;
					break;
					IL_00c1:
					num = 8;
					break;
					IL_011e:
					num = 9;
					break;
					IL_00b5:
					num = 6;
					break;
					IL_00dc:
					num = 12;
					break;
				}
			}
		}
	}
}
