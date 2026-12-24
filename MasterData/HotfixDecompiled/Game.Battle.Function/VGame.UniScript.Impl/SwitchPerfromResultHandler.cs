namespace VGame.UniScript.Impl
{
	public class SwitchPerfromResultHandler : AFlowNodeHandler<SwitchPerfromResult>
	{
		public override void RegisterPorts(SwitchPerfromResult node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FlowOutput[] cases = new FlowOutput[2];
				cases[0] = ((FlowNode)(node)).AddFlowOutput((string)("Success"), (string)(""));
				cases[1] = ((FlowNode)(node)).AddFlowOutput((string)("Fail"), (string)(""));
				FlowOutput errorCase = ((FlowNode)(node)).AddFlowOutput((string)("Error"), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_006e;
					IL_006e:
					num2 = 2;
					goto IL_0008;
					IL_0008:
					while (true)
					{
						switch (num2)
						{
						case 1:
							((FlowOutput)(cases[0])).Call((f));
							return;
						case 2:
							num2 = ((((Entity)(((Node)(node)).Domain())).GetComponent<BattleScriptComponent>() == null) ? 3 : 1);
							continue;
						case 3:
							((FlowOutput)(errorCase)).Call((f));
							return;
						}
						break;
					}
					TraceRt.E0((135099964));
					goto IL_006e;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((497419594));
			goto IL_0021;
		}
	}
}
