namespace VGame.UniScript.Impl
{
	public class TS_GetOwnerTeamHandler : AFlowNodeHandler<TS_GetOwnerTeam>
	{
		public override void RegisterPorts(TS_GetOwnerTeam flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("team"), (ValueHandler<TeamEntity>)((ValueHandler<TeamEntity>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_000b;
					}
					goto IL_0058;
					IL_0058:
					num2 = 0;
					goto IL_000b;
					IL_000b:
					Unit unit = default;
					TeamComponent teamComponent = default;
					BattleScriptComponent battleScriptComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num2 = ((((Unit)(unit)).Type == (EEntityType)(4)) ? 5 : 4);
							continue;
						case 4:
							return ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
						case 5:
							return ((BattleScriptComponent)(battleScriptComponent)).GetDirectorSkillTeam();
						case 0:
						{
							Scene scene = ((Node)(flowNode)).Domain();
							teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
							battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
							unit = ((ValueInput<IUniAgent>)(flowNode.owner)).value as Unit;
							num2 = ((unit == null) ? 1 : 3);
							continue;
						}
						case 1:
							return ((ValueInput<IUniAgent>)(flowNode.owner)).value as TeamEntity;
						}
						break;
					}
					TraceRt.E0((56180598));
					goto IL_0058;
				})), (string)(""));
				return;
			}
			TraceRt.E0((497420406));
			goto IL_0018;
		}
	}
}
