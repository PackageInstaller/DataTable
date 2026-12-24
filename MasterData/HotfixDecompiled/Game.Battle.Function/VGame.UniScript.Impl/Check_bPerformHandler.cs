namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ bPerform")]
	public class Check_bPerformHandler : AConditionTaskHandler<Check_bPerform>
	{
		protected override bool OnCheck(Check_bPerform task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00a6;
			IL_00a6:
			num = 0;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 0:
				{
					Entity entity = ((Task)(task)).Agent<Entity>();
					BlackboardComponent blackboardComponent = ((Entity)(((Entity)(entity)).GetParent<TeamEntity>())).GetComponent<BlackboardComponent>();
					battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
					if (blackboardComponent != null && battleScriptComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_002f;
				}
				case 3:
					return (task.value ? 1 : 0) == 0;
				case 4:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					num = ((battleTurnInfo != null) ? 2 : 6);
					continue;
				case 5:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 4;
						continue;
					}
					goto IL_002f;
				case 2:
					{
						return ((BattleTurnInfo)(battleTurnInfo)).bPerform == task.value;
					}
					IL_002f:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((223156946));
			goto IL_00a6;
		}
	}
}
