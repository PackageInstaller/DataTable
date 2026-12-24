namespace VGame.UniScript.Impl
{
	public class CT_CompareNumericHandler : AConditionTaskHandler<CT_CompareNumeric>
	{
		protected override bool OnCheck([NotNull] CT_CompareNumeric task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return BattleUtil.NumericCheck((NumericComponent)(((Entity)(((Entity)(unit)).GetRelativeEntity(((task.IsTeam ? ((byte)1) : ((byte)0))) != 0, ((task.IsEnemy ? ((byte)1) : ((byte)0))) != 0))).GetComponent<NumericComponent>()), (ENumericId)((int)task.Nid), (task.Value), (ENumericCmpType)((int)task.CmpType));
				case 4:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit == null) ? 2 : 3);
					continue;
				case 5:
					throw new System.ArgumentNullException("task");
				case 1:
					num = ((task == null) ? 5 : 4);
					continue;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1552461983), (1727632685))));
			goto IL_002b;
		}
	}
}
