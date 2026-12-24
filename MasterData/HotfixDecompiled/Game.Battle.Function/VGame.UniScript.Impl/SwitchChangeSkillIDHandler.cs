namespace VGame.UniScript.Impl
{
	public class SwitchChangeSkillIDHandler : AFlowNodeHandler<SwitchChangeSkillID>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchChangeSkillID node;

			public FlowOutput NanCase;

			public FlowOutput[] cases;

			public FlowOutput DefaultCase;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_000c;
				}
				goto IL_00a6;
				IL_00a6:
				num = 5;
				goto IL_000c;
				IL_000c:
				CChangeSkill cChangeSkill = default;
				Scene scene = default;
				Unit unit = default;
				int num3 = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						cChangeSkill = ((TeamEntity)(((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).changeSkill;
						num3 = 0;
						num = ((cChangeSkill == null) ? 11 : 0);
						continue;
					case 7:
						num2 += 1;
						goto IL_01cf;
					case 6:
						num = ((node.comparisonOutputs[num2] == num3) ? 1 : 7);
						continue;
					case 2:
						num = ((num2 >= node.comparisonOutputs.Count) ? 9 : 6);
						continue;
					case 8:
						num2 = 0;
						goto IL_01cf;
					case 9:
						((FlowOutput)(DefaultCase)).Call((f));
						return;
					case 0:
						num3 = ((CChangeSkill)(cChangeSkill)).Id;
						goto IL_00cc;
					case 5:
						unit = ((Node)(node)).GraphAgent<Unit>();
						scene = ((Node)(node)).Domain();
						num = ((scene == null) ? 10 : 3);
						continue;
					case 1:
						((FlowOutput)(cases[num2])).Call((f));
						return;
					case 11:
						((FlowOutput)(NanCase)).Call((f));
						goto IL_00cc;
					case 10:
						{
							((FlowOutput)(NanCase)).Call((f));
							return;
						}
						IL_01cf:
						num = 2;
						continue;
						IL_00cc:
						num = 8;
						continue;
					}
					break;
				}
				TraceRt.E0((287339329));
				goto IL_00a6;
			}
		}

		public override void RegisterPorts(SwitchChangeSkillID node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_002a;
			IL_002a:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= obj.cases.Length) ? 1 : 0);
					continue;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.NanCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Nan"), (string)(""));
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0121;
				case 0:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0121;
				case 1:
					{
						obj.DefaultCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0121:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((389002054));
			goto IL_002a;
		}
	}
}
