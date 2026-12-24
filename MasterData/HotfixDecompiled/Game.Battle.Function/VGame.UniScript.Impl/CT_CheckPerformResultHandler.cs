namespace VGame.UniScript.Impl
{
	public class CT_CheckPerformResultHandler : AConditionTaskHandler<CT_CheckPerformResult>
	{
		protected override bool OnCheck(CT_CheckPerformResult task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0042;
			IL_0042:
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
					num = ((unit == null) ? 3 : 1);
					continue;
				case 1:
					return ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetLastPerformResult() == task.bSucc;
				case 3:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-751269105), (-1240597068))));
			goto IL_0042;
		}
	}
}
