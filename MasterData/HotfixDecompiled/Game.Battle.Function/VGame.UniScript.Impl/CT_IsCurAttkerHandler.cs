namespace VGame.UniScript.Impl
{
	public class CT_IsCurAttkerHandler : AConditionTaskHandler<CT_IsCurAttker>
	{
		protected override bool OnCheck(CT_IsCurAttker task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0178;
			IL_0178:
			num = 7;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			Unit unit = default;
			BattleTurnInfo battleTurnInfo = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					teamEntity = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					if (!task.isEnemy)
					{
						num = 1;
						continue;
					}
					if (teamEntity != null && battleTurnInfo != null)
					{
						num = 2;
						continue;
					}
					goto IL_0097;
				case 7:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 8;
						continue;
					}
					goto IL_0097;
				case 4:
					return ((TeamEntity)(teamEntity)).GetCurMainMember() == unit;
				case 8:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).InBattle())
					{
						num = 6;
						continue;
					}
					goto IL_0097;
				case 0:
					return battleTurnInfo.PerformAtker == unit;
				case 1:
					num = ((battleTurnInfo.TurnType != ETurnType.Normal) ? 0 : 4);
					continue;
				case 2:
					return ((battleTurnInfo.AttackerTeamID == ((TeamEntity)(teamEntity)).TeamId) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0097:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x66F934B ^ 74648099));
			goto IL_0178;
		}
	}
}
