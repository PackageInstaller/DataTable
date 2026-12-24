namespace VGame.UniScript.Impl
{
	public class SwitchProbabilityCustomHandler : AFlowNodeHandler<SwitchProbabilityCustom>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchProbabilityCustom node;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0102;
				IL_0102:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						((FlowOutput)(node.probabilityOuts[0])).Call((f));
						return;
					case 2:
					{
						FP fP = (1);
						(0);
						TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(node)).graph)).engine)).random;
						TraceRt.Rand((410664853));
						num = ((!(((TSRandom)(tSRandom)).NextFP()) >= ((fP) - (((ValueInput<FP>)(node.probabilityValue)).value))) ? 3 : 1);
						continue;
					}
					case 3:
						((FlowOutput)(node.probabilityOuts[1])).Call((f));
						return;
					}
					break;
				}
				TraceRt.E0((222332432));
				goto IL_0102;
			}
		}

		public override void RegisterPorts(SwitchProbabilityCustom node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00d8;
			IL_00d8:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<FlowOutput> list5 = default;
			FlowOutput flowOutput3 = default;
			List<FlowOutput> list = default;
			FlowOutput flowOutput = default;
			SwitchProbabilityCustom switchProbabilityCustom2 = default;
			List<FlowOutput> list3 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<FP> valueInput2 = default;
			SwitchProbabilityCustom switchProbabilityCustom4 = default;
			while (true)
			{
				List<FlowOutput> list4;
				FlowOutput flowOutput2;
				List<FlowOutput> list6;
				FlowOutput flowOutput4;
				SwitchProbabilityCustom switchProbabilityCustom3;
				ValueInput<FP> valueInput;
				SwitchProbabilityCustom switchProbabilityCustom;
				List<FlowOutput> list2;
				switch (num)
				{
				case 4:
					list4 = list5;
					flowOutput2 = flowOutput3;
					TraceRt.WS((332611297));
					goto IL_0202;
				case 8:
					list6 = list;
					flowOutput4 = flowOutput;
					TraceRt.WS((258079852));
					goto IL_0220;
				case 0:
					switchProbabilityCustom2.probabilityOuts = list3;
					switchProbabilityCustom3 = obj.node;
					valueInput = ((FlowNode)(obj.node)).AddValueInput<FP>((string)("SuccessPr"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						switchProbabilityCustom4 = switchProbabilityCustom3;
						num = 5;
						continue;
					}
					goto IL_01e4;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					switchProbabilityCustom = obj.node;
					list2 = new List<FlowOutput>();
					if (TraceRt.On)
					{
						list3 = list2;
						switchProbabilityCustom2 = switchProbabilityCustom;
						num = 2;
						continue;
					}
					goto IL_01c8;
				case 6:
					list5.Add(flowOutput3);
					list6 = obj.node.probabilityOuts;
					flowOutput4 = ((FlowNode)(obj.node)).AddFlowOutput((string)("Fail"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						list = list6;
						num = 8;
						continue;
					}
					goto IL_0220;
				case 9:
					switchProbabilityCustom4.probabilityValue = valueInput2;
					list4 = obj.node.probabilityOuts;
					flowOutput2 = ((FlowNode)(obj.node)).AddFlowOutput((string)("Success"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						list5 = list4;
						num = 4;
						continue;
					}
					goto IL_0202;
				case 5:
					switchProbabilityCustom3 = switchProbabilityCustom4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (247865783));
					goto IL_01e4;
				case 2:
					switchProbabilityCustom = switchProbabilityCustom2;
					list2 = list3;
					TraceRt.WO((list2), (55708174));
					goto IL_01c8;
				case 1:
					{
						list.Add(flowOutput);
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0220:
					flowOutput = flowOutput4;
					list = list6;
					num = 1;
					continue;
					IL_01c8:
					list3 = list2;
					switchProbabilityCustom2 = switchProbabilityCustom;
					num = 0;
					continue;
					IL_0202:
					flowOutput3 = flowOutput2;
					list5 = list4;
					num = 6;
					continue;
					IL_01e4:
					valueInput2 = valueInput;
					switchProbabilityCustom4 = switchProbabilityCustom3;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1967401687), (-2133857299))));
			goto IL_00d8;
		}
	}
}
