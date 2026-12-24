namespace VGame.UniScript.Impl
{
	public class CT_IsCharacterActiveHandler : AConditionTaskHandler<CT_IsCharacterActive>
	{
		protected override bool OnCheck(CT_IsCharacterActive task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0090;
			IL_0090:
			num = 2;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((Unit)(unit)).IsLogicActive((((byte)(1))) != 0);
				case 2:
					unit = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit;
					num = ((unit != null) ? 3 : 0);
					continue;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((15526942));
			goto IL_0090;
		}
	}
}
