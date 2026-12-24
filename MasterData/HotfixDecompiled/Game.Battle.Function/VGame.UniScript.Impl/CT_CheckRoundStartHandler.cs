namespace VGame.UniScript.Impl
{
	public class CT_CheckRoundStartHandler : AConditionTaskHandler<CT_CheckRoundStart>
	{
		protected override bool OnCheck(CT_CheckRoundStart task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00a7;
			IL_00a7:
			num = 7;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleScriptComponent)(battleScriptComponent)).RoundFirstTurnIdx == -1)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				case 1:
					if (((BattleScriptComponent)(battleScriptComponent)).IsRoundStart())
					{
						num = 0;
						continue;
					}
					goto IL_0044;
				case 7:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 6;
						continue;
					}
					goto IL_0044;
				case 2:
					return ((BattleScriptComponent)(battleScriptComponent)).CurRound == task.RoundNum;
				case 6:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_0044;
				case 4:
					if (((BattleScriptComponent)(battleScriptComponent)).InBattle())
					{
						num = 1;
						continue;
					}
					goto IL_0044;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0044:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((486089062));
			goto IL_00a7;
		}
	}
}
