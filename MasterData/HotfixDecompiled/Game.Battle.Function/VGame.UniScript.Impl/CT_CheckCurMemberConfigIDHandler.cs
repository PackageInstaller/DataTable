namespace VGame.UniScript.Impl
{
	public class CT_CheckCurMemberConfigIDHandler : AConditionTaskHandler<CT_CheckCurMemberConfigID>
	{
		protected override bool OnCheck(CT_CheckCurMemberConfigID task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_002a;
			IL_002a:
			num = 0;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					if (((TeamEntity)(teamEntity)).GetCurMainMember() != null)
					{
						num = 1;
						continue;
					}
					goto IL_0032;
				case 1:
					return ((Unit)(((TeamEntity)(teamEntity)).GetCurMainMember())).ConfigId == task.ConfigID;
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_0032;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0032:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((125960223), (75681501))));
			goto IL_002a;
		}
	}
}
