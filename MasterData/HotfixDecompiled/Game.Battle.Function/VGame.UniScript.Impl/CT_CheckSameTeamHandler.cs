namespace VGame.UniScript.Impl
{
	public class CT_CheckSameTeamHandler : AConditionTaskHandler<CT_CheckSameTeam>
	{
		protected override bool OnCheck(CT_CheckSameTeam task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00a0;
			IL_00a0:
			num = 5;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					return ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) == ((Entity)(task.other)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
				case 1:
					num = ((task.self == null) ? 0 : 2);
					continue;
				case 5:
					num = ((task.other != null) ? 1 : 4);
					continue;
				case 2:
					return ((Entity)(task.other)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) == ((Entity)(task.self)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				break;
			}
			TraceRt.E0((370874344));
			goto IL_00a0;
		}
	}
}
