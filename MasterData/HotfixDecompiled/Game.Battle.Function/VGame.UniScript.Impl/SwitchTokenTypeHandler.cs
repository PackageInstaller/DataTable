namespace VGame.UniScript.Impl
{
	public class SwitchTokenTypeHandler : AFlowNodeHandler<SwitchTokenType>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchTokenType node;

			public ValueInput<ETokenType> selector;

			public FlowOutput[] cases;

			public FlowOutput DefaultCase;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000b;
				}
				goto IL_00eb;
				IL_00eb:
				num = 7;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((FlowOutput)(DefaultCase)).Call((f));
						return;
					case 7:
						if (((Node)(node)).Domain() != null)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						((FlowOutput)(cases[num2])).Call((f));
						return;
					case 6:
						num2 += 1;
						goto IL_00b5;
					case 2:
						num = ((num2 < node.comparisonOutputs.Count) ? 4 : 0);
						continue;
					case 4:
						num = ((node.comparisonOutputs[num2] == ((ValueInput<ETokenType>)(selector)).value) ? 3 : 6);
						continue;
					case 1:
						{
							num2 = 0;
							goto IL_00b5;
						}
						IL_00b5:
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((351251630));
				goto IL_00eb;
			}
		}

		public override void RegisterPorts(SwitchTokenType node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00f3;
			IL_00f3:
			num = 3;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = 0;
					goto IL_0075;
				case 2:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 += 1;
					goto IL_0075;
				case 1:
					num = ((num2 >= obj.cases.Length) ? 0 : 2);
					continue;
				case 0:
					{
						obj.DefaultCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Default"), (string)(""));
						obj.selector = ((FlowNode)(obj.node)).AddValueInput<ETokenType>((string)("Token"), (string)(""));
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0075:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((417578696));
			goto IL_00f3;
		}
	}
}
