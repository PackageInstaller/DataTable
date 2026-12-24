namespace VGame.UniScript.Impl
{
	public class SwitchMoveTypeHandler : AFlowNodeHandler<SwitchMoveType>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchMoveType node;

			public FlowOutput[] cases;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0009;
				}
				goto IL_00de;
				IL_00de:
				num = 5;
				goto IL_0009;
				IL_0009:
				TeamEntity teamEntity = default;
				Scene scene = default;
				Unit unit = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
						num2 = 0;
						goto IL_00a9;
					case 6:
						num = ((node.comparisonOutputs[num2] == ((TeamEntity)(teamEntity)).GetLastMoveType()) ? 2 : 4);
						continue;
					case 0:
						if (num2 >= node.comparisonOutputs.Count)
						{
							return;
						}
						num = 6;
						continue;
					case 4:
						num2 += 1;
						goto IL_00a9;
					case 5:
						unit = ((Node)(node)).GraphAgent<Unit>();
						scene = ((Node)(node)).Domain();
						if (scene != null)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						{
							((FlowOutput)(cases[num2])).Call((f));
							return;
						}
						IL_00a9:
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((395283763));
				goto IL_00de;
			}
		}

		public override void RegisterPorts(SwitchMoveType node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 1;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fc;
				case 0:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00fc;
				case 4:
					num = ((num2 < obj.cases.Length) ? 0 : 3);
					continue;
				case 3:
					{
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00fc:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((382131610));
			goto IL_0086;
		}
	}
}
