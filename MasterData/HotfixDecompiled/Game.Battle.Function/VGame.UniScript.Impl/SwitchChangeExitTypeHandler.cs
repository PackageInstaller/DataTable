namespace VGame.UniScript.Impl
{
	public class SwitchChangeExitTypeHandler : AFlowNodeHandler<SwitchChangeExitType>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchChangeExitType node;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				CChangeSkill cChangeSkill = default;
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						int index = (int)((CChangeSkill)(cChangeSkill)).ExitType;
						((FlowOutput)(node.outputs[index])).Call((f));
						return;
					}
					case 2:
						cChangeSkill = ((TeamEntity)(((TeamComponent)(((Entity)(((Node)(node)).Domain())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).changeSkill;
						if (cChangeSkill != null)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						unit = ((Node)(node)).GraphAgent<Unit>();
						if (unit != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
				TraceRt.E0((515373780));
				goto IL_0038;
			}
		}

		public override void RegisterPorts(SwitchChangeExitType node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0176;
			IL_0176:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<FlowOutput> list4 = default;
			<>c__DisplayClass0_0 obj = default;
			EChangeExitType eChangeExitType = default;
			FlowOutput flowOutput = default;
			List<FlowOutput> list = default;
			while (true)
			{
				List<FlowOutput> list3;
				List<FlowOutput> list2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 7:
					list3 = list4;
					TraceRt.WS((ExprUtility.Add((1424207195), (-1419328387))));
					goto IL_018e;
				case 2:
				{
					FlowOutput flowOutput3 = ((FlowNode)(obj.node)).AddFlowOutput((string)(eChangeExitType.ToString()), (string)(""));
					list2 = obj.node.outputs;
					flowOutput2 = flowOutput3;
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_01aa;
				}
				case 8:
					num = (((int)eChangeExitType < (12)) ? 2 : 4);
					continue;
				case 6:
					list4.Clear();
					eChangeExitType = (EChangeExitType)(0);
					goto IL_00ea;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					list3 = obj.node.outputs;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 7;
						continue;
					}
					goto IL_018e;
				case 1:
					list2 = list;
					flowOutput2 = flowOutput;
					TraceRt.WS((ExprUtility.Multiply((1236422161), (2080807614))));
					goto IL_01aa;
				case 3:
					list.Add(flowOutput);
					eChangeExitType += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ea;
				case 4:
					{
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_018e:
					list4 = list3;
					num = 6;
					continue;
					IL_00ea:
					num = 8;
					continue;
					IL_01aa:
					flowOutput = flowOutput2;
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((345518810));
			goto IL_0176;
		}
	}
}
