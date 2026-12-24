namespace VGame.UniScript.Impl
{
	public class CT_CompareExpressionHandler : AConditionTaskHandler<CT_CompareExpression>
	{
		protected override bool OnCheck(CT_CompareExpression task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 2;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit != null) ? 1 : 3);
					continue;
				case 1:
				{
					Entity entity = ((Entity)(unit)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					return BattleUtil.ValueCheck((NumericComponentSystem.CalcExpression((EExpression)((int)task.Expression), (Unit)(entity as Unit))), (task.Value), (ENumericCmpType)((int)task.CmpType));
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((405246126));
			goto IL_0064;
		}
	}
}
