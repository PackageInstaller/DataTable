namespace VGame.UniScript.Impl
{
	public class CT_CheckRangeHandler : AConditionTaskHandler<CT_CheckRange>
	{
		protected override bool OnCheck(CT_CheckRange task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_005b;
			IL_005b:
			num = 5;
			goto IL_000c;
			IL_000c:
			bool result = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (!(fP) > (task.Max))
					{
						goto IL_014e;
					}
					goto IL_0168;
				case 4:
					if (!(fP) < (task.Min))
					{
						goto IL_0052;
					}
					goto IL_0168;
				case 9:
					if ((task.Max) > ((0)))
					{
						num = 7;
						continue;
					}
					goto IL_014e;
				case 3:
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_014e;
				case 0:
					return (byte)(0) != 0;
				case 5:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit == null) ? 2 : 1);
					continue;
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent != null) ? 8 : 0);
					continue;
				case 8:
					fP = (0);
					fP = ((BattleScriptComponent)(battleScriptComponent)).GetAttackDistance();
					result = (byte)(1) != 0;
					if ((task.Min) > ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 4;
						continue;
					}
					goto IL_0052;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_014e:
					return result;
					IL_0052:
					num = 9;
					continue;
					IL_0168:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x5DE3688B ^ 1541086499));
			goto IL_005b;
		}
	}
}
