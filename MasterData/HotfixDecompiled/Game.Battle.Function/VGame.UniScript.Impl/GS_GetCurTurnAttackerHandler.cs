namespace VGame.UniScript.Impl
{
	public class GS_GetCurTurnAttackerHandler : AFlowNodeHandler<GS_GetCurTurnAttacker>
	{
		public override void RegisterPorts(GS_GetCurTurnAttacker flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("Attacker"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_000b;
					}
					goto IL_00a2;
					IL_00a2:
					num2 = 0;
					goto IL_000b;
					IL_000b:
					BattleTurnInfo battleTurnInfo = default;
					BattleScriptComponent battleScriptComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
							num2 = (((BattleTurnInfo)(battleTurnInfo)).bPerform ? 2 : 1);
							continue;
						case 1:
							return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((battleTurnInfo.AttackerTeamID)))).GetCurMainMember();
						case 5:
							if (((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
							{
								num2 = 4;
								continue;
							}
							goto IL_0106;
						case 2:
							return battleTurnInfo.PerformAtker;
						case 0:
							{
								battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
								if (battleScriptComponent != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0106;
							}
							IL_0106:
							return (Unit)null;
						}
						break;
					}
					TraceRt.E0((71754662));
					goto IL_00a2;
				})), (string)(""));
				return;
			}
			TraceRt.E0((393176724));
			goto IL_0021;
		}
	}
}
