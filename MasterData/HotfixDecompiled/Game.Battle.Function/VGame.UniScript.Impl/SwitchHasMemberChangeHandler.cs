namespace VGame.UniScript.Impl
{
	public class SwitchHasMemberChangeHandler : AFlowNodeHandler<SwitchHasMemberChange>
	{
		public override void RegisterPorts(SwitchHasMemberChange node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FlowOutput[] cases = new FlowOutput[2];
				cases[ExprUtility.Multiply((-1691519837), (0))] = ((FlowNode)(node)).AddFlowOutput((string)("Success"), (string)(""));
				cases[1] = ((FlowNode)(node)).AddFlowOutput((string)("Fail"), (string)(""));
				FlowOutput errorCase = ((FlowNode)(node)).AddFlowOutput((string)("Error"), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_00b4;
					IL_00b4:
					num2 = 4;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					Scene scene = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((FlowOutput)(cases[1])).Call((f));
							goto IL_006a;
						case 4:
							unit = ((Node)(node)).GraphAgent<Unit>();
							scene = ((Node)(node)).Domain();
							if (scene != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_006a;
						case 0:
							if (((TeamEntity)(teamEntity)).GetActiveTeamMemberCount() > (1))
							{
								num2 = 3;
								continue;
							}
							goto IL_005a;
						case 2:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							if (teamEntity != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_005a;
						case 3:
							((FlowOutput)(cases[0])).Call((f));
							return;
						case 6:
							{
								((FlowOutput)(errorCase)).Call((f));
								return;
							}
							IL_006a:
							num2 = 6;
							continue;
							IL_005a:
							num2 = 5;
							continue;
						}
						break;
					}
					TraceRt.E0((227540770));
					goto IL_00b4;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((200673122));
			goto IL_0040;
		}
	}
}
