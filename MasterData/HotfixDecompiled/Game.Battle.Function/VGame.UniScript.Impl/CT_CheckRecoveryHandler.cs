namespace VGame.UniScript.Impl
{
	public class CT_CheckRecoveryHandler : AConditionTaskHandler<CT_CheckRecovery>
	{
		protected override bool OnCheck(CT_CheckRecovery task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 2;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((TeamEntity)(teamEntity)).CheckRecovery();
				case 2:
					teamEntity = ((Entity)(((Task)(task)).Agent<Unit>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((task.Target == (ECheckUnitTarget)(1)) ? ((byte)1) : ((byte)0))) != 0) as TeamEntity;
					num = ((teamEntity == null) ? 1 : 0);
					continue;
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((169465934));
			goto IL_0028;
		}
	}
}
