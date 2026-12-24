namespace VGame.UniScript.Impl
{
	public class CT_CompareTwoNumericHandler : AConditionTaskHandler<CT_CompareTwoNumeric>
	{
		protected override bool OnCheck(CT_CompareTwoNumeric task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 3;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit != null) ? 0 : 1);
					continue;
				case 0:
				{
					NumericComponent numericComponent = ((Entity)(((Entity)(unit)).GetRelativeEntity(((task.IsTeam1 ? ((byte)1) : ((byte)0))) != 0, ((task.IsEnemy1 ? ((byte)1) : ((byte)0))) != 0))).GetComponent<NumericComponent>();
					NumericComponent numericComponent2 = ((Entity)(((Entity)(unit)).GetRelativeEntity(((task.IsTeam2 ? ((byte)1) : ((byte)0))) != 0, ((task.IsEnemy2 ? ((byte)1) : ((byte)0))) != 0))).GetComponent<NumericComponent>();
					return BattleUtil.NumericCheck((NumericComponent)(numericComponent), (ENumericId)((int)task.Nid1), (NumericComponent)(numericComponent2), (ENumericId)((int)task.Nid2), (ENumericCmpType)((int)task.CmpType));
				}
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((68225014));
			goto IL_002b;
		}
	}
}
