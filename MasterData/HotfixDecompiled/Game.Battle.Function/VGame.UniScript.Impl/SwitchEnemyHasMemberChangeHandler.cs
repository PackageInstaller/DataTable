namespace VGame.UniScript.Impl
{
	public class SwitchEnemyHasMemberChangeHandler : AFlowNodeHandler<SwitchEnemyHasMemberChange>
	{
		public override void RegisterPorts(SwitchEnemyHasMemberChange node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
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
						num2 = 5;
						goto IL_000c;
					}
					goto IL_011c;
					IL_011c:
					num2 = 7;
					goto IL_000c;
					IL_000c:
					Unit unit = default;
					Scene scene = default;
					TeamEntity teamEntity2 = default;
					BattleScriptComponent battleScriptComponent = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							unit = ((Node)(node)).GraphAgent<Unit>();
							scene = ((Node)(node)).Domain();
							if (scene != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0035;
						case 3:
							if (((TeamEntity)(teamEntity2)).GetActiveTeamMemberCount() > (1))
							{
								num2 = 6;
								continue;
							}
							goto IL_0110;
						case 2:
							((FlowOutput)(cases[1])).Call((f));
							goto IL_0035;
						case 6:
							((FlowOutput)(cases[0])).Call((f));
							return;
						case 4:
							teamEntity2 = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(teamEntity));
							if (teamEntity2 != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0110;
						case 1:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
							if (battleScriptComponent != null && teamEntity != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0110;
						case 0:
							{
								((FlowOutput)(errorCase)).Call((f));
								return;
							}
							IL_0035:
							num2 = 0;
							continue;
							IL_0110:
							num2 = 2;
							continue;
						}
						break;
					}
					TraceRt.E0((363337832));
					goto IL_011c;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((340322950));
			goto IL_0029;
		}
	}
}
