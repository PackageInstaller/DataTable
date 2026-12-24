namespace VGame.Battle.Function
{
	public class TS_GetTeamIdxHandler : AFlowNodeHandler<TS_GetTeamIdx>
	{
		public override void RegisterPorts(TS_GetTeamIdx flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("team"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000c;
					}
					goto IL_00f5;
					IL_00f5:
					num2 = 2;
					goto IL_000c;
					IL_000c:
					TeamComponent teamComponent = default;
					BattleScriptComponent battleScriptComponent = default;
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							Scene scene = ((Node)(flowNode)).Domain();
							teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
							battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							num2 = ((unit == null) ? 0 : 4);
							continue;
						}
						case 4:
							if (((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
							{
								num2 = 3;
								continue;
							}
							return -1;
						case 3:
							return ((BattleScriptComponent)(battleScriptComponent)).GetTeamIdx((TeamEntity)(((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit))));
						case 0:
						{
							TeamEntity teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							return ((BattleScriptComponent)(battleScriptComponent)).GetTeamIdx((TeamEntity)(teamEntity));
						}
						}
						break;
					}
					TraceRt.E0((228900312));
					goto IL_00f5;
				})), (string)(""));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-602473291), (-1183829969))));
			goto IL_0038;
		}
	}
}
