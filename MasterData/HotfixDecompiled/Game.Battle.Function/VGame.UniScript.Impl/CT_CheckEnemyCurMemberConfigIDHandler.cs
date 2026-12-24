namespace VGame.UniScript.Impl
{
	public class CT_CheckEnemyCurMemberConfigIDHandler : AConditionTaskHandler<CT_CheckEnemyCurMemberConfigID>
	{
		protected override bool OnCheck(CT_CheckEnemyCurMemberConfigID task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00cd;
			IL_00cd:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a1;
				case 3:
					teamEntity = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit));
					if (((TeamEntity)(teamEntity)).GetCurMainMember() != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a1;
				case 4:
					return task.ConfigID.Contains(((Unit)(((TeamEntity)(teamEntity)).GetCurMainMember())).ConfigId);
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00a1:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((154629682));
			goto IL_00cd;
		}
	}
}
