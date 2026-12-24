namespace VGame.UniScript.Impl
{
	public class CT_ChangeOldActionHandler : AConditionTaskHandler<CT_ChangeOldAction>
	{
		protected override bool OnCheck(CT_ChangeOldAction task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0052;
			IL_0052:
			num = 3;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				{
					Unit unit = ((Task)(task)).Agent<Unit>();
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					num = ((((TeamEntity)(teamEntity)).changeSkill != null) ? 1 : 0);
					continue;
				}
				case 1:
					return ((CChangeSkill)(((TeamEntity)(teamEntity)).changeSkill)).BOldAction;
				}
				break;
			}
			TraceRt.E0((1268047963 ^ 0x5C0D1683));
			goto IL_0052;
		}
	}
}
