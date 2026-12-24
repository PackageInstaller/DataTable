namespace VGame.UniScript.Impl
{
	public class SwitchStateTagHandler : AFlowNodeHandler<SwitchStateTag>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchStateTag node;

			public FlowOutput[] cases;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 6;
					goto IL_000b;
				}
				goto IL_0098;
				IL_0098:
				num = 1;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((FlowOutput)(cases[num2])).Call((f));
						return;
					case 2:
						num2 += 1;
						goto IL_0122;
					case 0:
						num2 = 0;
						goto IL_0122;
					case 4:
						if (num2 >= node.comparisonOutputs.Count)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						unit = ((Node)(node)).graphAgent as Unit;
						if (unit != null)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						{
							num = ((!((BattleScriptComponent)(((Entity)(unit)).GetBattleScriptComponent())).IsInState((Unit)(unit), (EStateTag)((int)node.comparisonOutputs[num2]))) ? 2 : 3);
							continue;
						}
						IL_0122:
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((494576364));
				goto IL_0098;
			}
		}

		public override void RegisterPorts(SwitchStateTag node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_011b;
			IL_011b:
			num = 2;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = 0;
					goto IL_0110;
				case 4:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0110;
				case 0:
					num = ((num2 >= obj.cases.Length) ? 3 : 4);
					continue;
				case 3:
					{
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0110:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1375457551), (-1323255409))));
			goto IL_011b;
		}
	}
}
