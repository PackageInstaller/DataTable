namespace VGame.UniScript.Impl
{
	public class CT_CheckFirstAttackHandler : AConditionTaskHandler<CT_CheckFirstAttack>
	{
		protected override bool OnCheck(CT_CheckFirstAttack task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0076;
			IL_0076:
			num = 8;
			goto IL_000c;
			IL_000c:
			BattleTurnInfo battleTurnInfo2 = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 2:
					if (battleTurnInfo2.AttackerTeamID == ((TeamEntity)(teamEntity)).TeamId)
					{
						goto IL_00c5;
					}
					goto IL_00fd;
				case 8:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c5;
				case 4:
					if (((BattleScriptComponent)(battleScriptComponent)).TurnList[num2].AttackerTeamID == ((TeamEntity)(teamEntity)).TeamId)
					{
						if (battleTurnInfo2 != null)
						{
							num = 6;
							continue;
						}
						goto IL_00fd;
					}
					goto IL_003c;
				case 1:
				{
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					num2 = ((BattleScriptComponent)(battleScriptComponent)).GetCurTurn();
					BattleTurnInfo battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((num2));
					battleTurnInfo2 = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((ExprUtility.Subtract((num2), (1))));
					if (battleTurnInfo != null)
					{
						num = 4;
						continue;
					}
					goto IL_003c;
				}
				case 5:
					return (byte)(0) != 0;
				case 6:
					if (((BattleScriptComponent)(battleScriptComponent)).TurnList[num2 + (1)].TurnType != (ETurnType)2)
					{
						num = 2;
						continue;
					}
					goto IL_00fd;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_003c:
					num = 5;
					continue;
					IL_00fd:
					num = 0;
					continue;
					IL_00c5:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-435793895), (-157908609))));
			goto IL_0076;
		}
	}
}
