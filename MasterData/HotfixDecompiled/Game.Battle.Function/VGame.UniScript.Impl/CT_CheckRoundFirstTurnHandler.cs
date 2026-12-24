namespace VGame.UniScript.Impl
{
	public class CT_CheckRoundFirstTurnHandler : AConditionTaskHandler<CT_CheckRoundFirstTurn>
	{
		protected override bool OnCheck(CT_CheckRoundFirstTurn task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).GetCurTurn() == ((BattleScriptComponent)(battleScriptComponent)).RoundFirstTurnIdx)
					{
						num = 4;
						continue;
					}
					goto IL_0027;
				}
				case 4:
					return (byte)(1) != 0;
				case 2:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_0027;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0027:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((2004296761), (-1681511347))));
			goto IL_00c7;
		}
	}
}
