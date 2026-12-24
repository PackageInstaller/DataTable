namespace VGame.UniScript.Impl
{
	public class CT_CheckIsTeamCurMemberHandler : AConditionTaskHandler<CT_CheckIsTeamCurMember>
	{
		protected override bool OnCheck(CT_CheckIsTeamCurMember task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005f;
			IL_005f:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((task.team != null) ? 2 : 3);
					continue;
				case 2:
				{
					Unit unit = ((Task)(task)).Agent<Unit>();
					return ((TeamEntity)(task.team)).GetCurMainMember() == unit;
				}
				}
				break;
			}
			TraceRt.E0((237721526));
			goto IL_005f;
		}
	}
}
