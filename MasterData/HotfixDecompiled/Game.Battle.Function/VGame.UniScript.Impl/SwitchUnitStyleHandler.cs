namespace VGame.UniScript.Impl
{
	public class SwitchUnitStyleHandler : AFlowNodeHandler<SwitchUnitStyle>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchUnitStyle node;

			public FlowOutput defaultCase;

			public FlowOutput[] cases;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 7;
					goto IL_0008;
				}
				goto IL_0077;
				IL_0077:
				num = 5;
				goto IL_0008;
				IL_0008:
				int num3 = default;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						num3 = ((Unit)(unit)).Style;
						num2 = 0;
						goto IL_004e;
					case 3:
						num = ((node.comparisonOutputs[num2] != num3) ? 6 : 2);
						continue;
					case 6:
						num2 += 1;
						goto IL_004e;
					case 2:
						((FlowOutput)(cases[num2])).Call((f));
						return;
					case 1:
						num = ((num2 < node.comparisonOutputs.Count) ? 3 : 4);
						continue;
					case 8:
						((FlowOutput)(defaultCase)).Call((f));
						return;
					case 5:
						unit = ((Node)(node)).GraphAgent<Unit>();
						num = ((unit != null) ? 0 : 8);
						continue;
					case 4:
						{
							((FlowOutput)(defaultCase)).Call((f));
							return;
						}
						IL_004e:
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((155295360));
				goto IL_0077;
			}
		}

		public override void RegisterPorts(SwitchUnitStyle node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0110;
			IL_0110:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 < obj.cases.Length) ? 4 : 3);
					continue;
				case 4:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0105;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0105;
				case 3:
					{
						obj.defaultCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0105:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((67754100));
			goto IL_0110;
		}
	}
}
