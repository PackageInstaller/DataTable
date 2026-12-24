namespace VGame.UniScript.Impl
{
	public class SwitchByBuffLevelHandler : AFlowNodeHandler<SwitchByBuffLevel>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchByBuffLevel node;

			public List<FlowOutput> outs;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000b;
				}
				goto IL_011b;
				IL_011b:
				num = 7;
				goto IL_000b;
				IL_000b:
				VGame.Battle.Model.BuffGraph buffGraph = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						buffGraph = ((Node)(node)).rootGraph as VGame.Battle.Model.BuffGraph;
						if (buffGraph == null)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						num2 = 0;
						goto IL_0065;
					case 2:
						num2 = ExprUtility.Subtract((node._portCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0033;
					case 6:
						if (num2 >= node._portCount)
						{
							num = 2;
							continue;
						}
						goto IL_0033;
					case 4:
						num2 = buffGraph.buff.level - (1);
						if (num2 < 0)
						{
							num = 3;
							continue;
						}
						goto IL_0065;
					case 1:
						if (buffGraph.buff == null)
						{
							return;
						}
						num = 4;
						continue;
					case 0:
						{
							((FlowOutput)(outs[num2])).Call((f));
							return;
						}
						IL_0065:
						num = 6;
						continue;
						IL_0033:
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((424342385));
				goto IL_011b;
			}
		}

		public override void RegisterPorts(SwitchByBuffLevel node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			FlowOutput flowOutput2 = default;
			List<FlowOutput> list2 = default;
			while (true)
			{
				List<FlowOutput> list;
				FlowOutput flowOutput;
				switch (num)
				{
				case 1:
					list = obj.outs;
					flowOutput = ((FlowNode)(obj.node)).AddFlowOutput((string)(ExprUtility.Add((num2), (1)).ToString()), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						list2 = list;
						num = 4;
						continue;
					}
					goto IL_0165;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.outs = new List<FlowOutput>(obj.node._portCount);
					num2 = 0;
					goto IL_0043;
				case 2:
					list2.Add(flowOutput2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0043;
				case 3:
					num = ((num2 >= obj.node._portCount) ? 6 : 1);
					continue;
				case 4:
					list = list2;
					flowOutput = flowOutput2;
					TraceRt.WS((510232686));
					goto IL_0165;
				case 6:
					{
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0165:
					flowOutput2 = flowOutput;
					list2 = list;
					num = 2;
					continue;
					IL_0043:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((116240894));
			goto IL_002f;
		}
	}
}
