namespace VGame.UniScript.Impl
{
	public class CT_CompareTeamMemberNumHandler : AConditionTaskHandler<CT_CompareTeamMemberNum>
	{
		protected override bool OnCheck(CT_CompareTeamMemberNum task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_009d;
			IL_009d:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit == null) ? 1 : 3);
					continue;
				case 3:
					return BattleUtil.ValueCheck((((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).GetActiveTeamMemberCount()), (task.Value), (ENumericCmpType)((int)task.CmpType));
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((98748882));
			goto IL_009d;
		}
	}
}
