namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ bPerform")]
	public class Check_bTurnStartHandler : AConditionTaskHandler<Check_bTurnStart>
	{
		protected override bool OnCheck(Check_bTurnStart task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0164;
			IL_0164:
			num = 0;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			BattleScriptComponent battleScriptComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = (((TeamEntity)(teamEntity)).bLogicEnd ? 1 : 7);
					continue;
				case 3:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 8;
						continue;
					}
					goto IL_012e;
				case 6:
					return (byte)(0) != 0;
				case 0:
				{
					Entity entity = ((Task)(task)).Agent<Entity>();
					teamEntity = ((Entity)(entity)).GetParent<TeamEntity>();
					BlackboardComponent blackboardComponent = ((Entity)(teamEntity)).GetComponent<BlackboardComponent>();
					battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
					if (blackboardComponent != null && battleScriptComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_012e;
				}
				case 8:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((((BattleScriptComponent)(battleScriptComponent)).GetCurTurn()));
					num = ((battleTurnInfo == null) ? 2 : 5);
					continue;
				case 7:
					return battleTurnInfo.bStart;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_012e:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((37402538));
			goto IL_0164;
		}
	}
}
