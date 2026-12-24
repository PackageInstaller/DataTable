namespace VGame.UniScript.Impl
{
	public class CT_CheckTeamMemberCntHandler : AConditionTaskHandler<CT_CheckTeamMemberCnt>
	{
		protected override bool OnCheck(CT_CheckTeamMemberCnt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00bb;
			IL_00bb:
			num = 1;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			TeamComponent teamComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((((TeamEntity)(teamEntity)).GetActiveTeamMemberCount() < task.Num) ? 1 : 0) == 0;
				case 6:
					return ((((TeamEntity)(teamEntity)).TeamMember.Count < task.Num) ? 1 : 0) == 0;
				case 0:
					teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(teamEntity));
					goto IL_0067;
				case 2:
					num = (task.BOnlyActive ? 4 : 6);
					continue;
				case 3:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					teamComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>();
					if (battleScriptComponent != null)
					{
						num = 8;
						continue;
					}
					goto IL_0080;
				case 1:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_0080;
				case 8:
					if (((BattleScriptComponent)(battleScriptComponent)).InBattle())
					{
						num = 7;
						continue;
					}
					goto IL_0080;
				case 7:
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					if (task.BEnemy)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				case 9:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0067:
					if (teamEntity != null)
					{
						num = 2;
						continue;
					}
					goto IL_0080;
					IL_0080:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((303291174));
			goto IL_00bb;
		}
	}
}
