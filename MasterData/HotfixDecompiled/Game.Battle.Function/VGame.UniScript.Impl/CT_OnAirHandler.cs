namespace VGame.UniScript.Impl
{
	public class CT_OnAirHandler : AConditionTaskHandler<CT_OnAir>
	{
		protected override bool OnCheck(CT_OnAir task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 3;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (((Unit)(unit)).Position.y) > ((ExprUtility.Multiply((-1691519837), (0))));
				case 3:
					unit = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(0))) != 0, ((task.BEnemy ? ((byte)1) : ((byte)0))) != 0) as Unit;
					num = ((unit != null) ? 1 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((485407946));
			goto IL_0062;
		}
	}
}
