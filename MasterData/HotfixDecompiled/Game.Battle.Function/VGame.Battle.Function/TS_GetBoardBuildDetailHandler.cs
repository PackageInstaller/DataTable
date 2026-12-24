namespace VGame.Battle.Function
{
	public class TS_GetBoardBuildDetailHandler : AFlowNodeHandler<TS_GetBoardBuildDetail>
	{
		public override void RegisterPorts(TS_GetBoardBuildDetail flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("总星数"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0118;
					IL_0118:
					num2 = 6;
					goto IL_0008;
					IL_0008:
					TeamEntity teamEntity = default;
					Scene scene = default;
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							goto IL_0123;
						case 4:
							num2 = ((((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 5 : 2);
							continue;
						case 6:
							scene = ((Node)(flowNode)).Domain();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							if (unit != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0123;
						case 2:
							return 0;
						case 0:
							return ((TeamEntity)(teamEntity)).GetBattleConf().TotalStar;
						case 3:
							{
								return 0;
							}
							IL_0123:
							num2 = ((teamEntity != null) ? 0 : 3);
							continue;
						}
						break;
					}
					TraceRt.E0((69676793));
					goto IL_0118;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Cost"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_000b;
					}
					goto IL_0073;
					IL_0073:
					num2 = 6;
					goto IL_000b;
					IL_000b:
					Scene scene = default;
					Unit unit = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							scene = ((Node)(flowNode)).Domain();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							if (unit != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d9;
						case 4:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							goto IL_00d9;
						case 5:
							return ((TeamEntity)(teamEntity)).GetBattleConf().Cost;
						case 3:
							num2 = ((((Unit)(unit)).Type != (EEntityType)(4)) ? 4 : 0);
							continue;
						case 0:
							return ExprUtility.Multiply((-1691519837), (0));
						case 1:
							{
								return ExprUtility.Multiply((-1691519837), (0));
							}
							IL_00d9:
							num2 = ((teamEntity != null) ? 5 : 1);
							continue;
						}
						break;
					}
					TraceRt.E0((285663903));
					goto IL_0073;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("总Cost"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 6;
						goto IL_000b;
					}
					goto IL_0110;
					IL_0110:
					num2 = 4;
					goto IL_000b;
					IL_000b:
					Scene scene = default;
					Unit unit = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							scene = ((Node)(flowNode)).Domain();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							if (unit != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ab;
						case 2:
							num2 = ((((Unit)(unit)).Type == (EEntityType)(4)) ? 3 : 5);
							continue;
						case 3:
							return ExprUtility.Multiply((-1691519837), (0));
						case 0:
							return ((TeamEntity)(teamEntity)).GetBattleConf().TotalCost;
						case 5:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							goto IL_00ab;
						case 1:
							{
								return 0;
							}
							IL_00ab:
							num2 = ((teamEntity == null) ? 1 : 0);
							continue;
						}
						break;
					}
					TraceRt.E0((149084926));
					goto IL_0110;
				})), (string)(""));
				return;
			}
			TraceRt.E0((46739071));
			goto IL_0020;
		}
	}
}
