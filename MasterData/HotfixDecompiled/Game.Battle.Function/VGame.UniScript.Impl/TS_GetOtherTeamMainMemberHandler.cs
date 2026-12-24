namespace VGame.UniScript.Impl
{
	public class TS_GetOtherTeamMainMemberHandler : AFlowNodeHandler<TS_GetOtherTeamMainMember>
	{
		public override void RegisterPorts(TS_GetOtherTeamMainMember flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("ret"), (ValueHandler<Entity>)((ValueHandler<Entity>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_000b;
					}
					goto IL_00d0;
					IL_00d0:
					num2 = 1;
					goto IL_000b;
					IL_000b:
					BattleScriptComponent battleScriptComponent = default;
					Unit unit = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							battleScriptComponent = ((Entity)(((Node)(flowNode)).Domain())).GetComponent<BattleScriptComponent>();
							unit = ((Node)(flowNode)).graphAgent as Unit;
							num2 = ((unit != null) ? 6 : 5);
							continue;
						case 5:
							teamEntity = ((Node)(flowNode)).graphAgent as TeamEntity;
							if (teamEntity != null)
							{
								num2 = 4;
								continue;
							}
							return (Entity)null;
						case 0:
							return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(unit)))).GetCurMainMember();
						case 4:
							return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(teamEntity)))).GetCurMainMember();
						case 6:
							num2 = ((((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 0 : 2);
							continue;
						case 2:
							return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetDirectorSkillTeam())))).GetCurMainMember();
						}
						break;
					}
					TraceRt.E0((293607726));
					goto IL_00d0;
				})), (string)(""));
				return;
			}
			TraceRt.E0((22824654));
			goto IL_002f;
		}
	}
}
