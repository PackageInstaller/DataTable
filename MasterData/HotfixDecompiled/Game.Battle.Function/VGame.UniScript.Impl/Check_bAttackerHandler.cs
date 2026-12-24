namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ bPerform")]
	public class Check_bAttackerHandler : AConditionTaskHandler<Check_bAttacker>
	{
		protected override bool OnCheck(Check_bAttacker task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0122;
			IL_0122:
			num = 4;
			goto IL_000c;
			IL_000c:
			BattleTurnInfo battleTurnInfo = default;
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					num = ((battleTurnInfo == null) ? 2 : 6);
					continue;
				case 1:
					if (!((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						goto IL_0080;
					}
					num = 3;
					continue;
				case 0:
					return (task.value ? 1 : 0) == 0;
				case 4:
				{
					Entity entity = ((Task)(task)).Agent<Entity>();
					teamEntity = ((Entity)(entity)).GetParent<TeamEntity>();
					BlackboardComponent blackboardComponent = ((Entity)(teamEntity)).GetComponent<BlackboardComponent>();
					battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
					if (blackboardComponent != null && battleScriptComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0080;
				}
				case 2:
					return (byte)(0) != 0;
				case 6:
					{
						return battleTurnInfo.AttackerTeamID == ((TeamEntity)(teamEntity)).TeamId == task.value;
					}
					IL_0080:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((201720702));
			goto IL_0122;
		}
	}
}
