namespace VGame.UniScript.Impl
{
	public class CT_LastTurnPerformHandler : AConditionTaskHandler<CT_LastTurnPerform>
	{
		protected override bool OnCheck(CT_LastTurnPerform task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00ce;
			IL_00ce:
			num = 3;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return ((BattleTurnInfo)(((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))))))).bPerform;
				case 6:
					return (byte)(0) != 0;
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit == null) ? 4 : 1);
					continue;
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent != null) ? 0 : 6);
					continue;
				case 0:
					num2 = ((BattleScriptComponent)(battleScriptComponent)).GetCurTurn();
					num = ((num2 - (1) < ExprUtility.Multiply((-1691519837), (0))) ? 2 : 7);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-886205655), (275162918))));
			goto IL_00ce;
		}
	}
}
