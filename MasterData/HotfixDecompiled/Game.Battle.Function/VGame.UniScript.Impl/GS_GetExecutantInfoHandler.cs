namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(BattleScriptComponent))]
	public class GS_GetExecutantInfoHandler : AFlowNodeHandler<GS_GetExecutantInfo>
	{
		public override void RegisterPorts(GS_GetExecutantInfo flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("攻击队伍"), (ValueHandler<TeamEntity>)((ValueHandler<TeamEntity>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_009c;
					IL_009c:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					BattleScriptComponent battleScriptComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
							if (((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo() != null)
							{
								goto IL_00a7;
							}
							return (TeamEntity)null;
						case 2:
							return ((BattleScriptComponent)(battleScriptComponent)).GetTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID));
						}
						break;
						IL_00a7:
						num2 = 2;
					}
					TraceRt.E0((501472821));
					goto IL_009c;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("攻击角色"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_000b;
					}
					goto IL_003e;
					IL_003e:
					num2 = 1;
					goto IL_000b;
					IL_000b:
					BattleScriptComponent battleScriptComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID)))).GetCurMainMember();
						case 1:
							battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
							if (((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo() != null)
							{
								goto IL_0036;
							}
							return (Unit)null;
						}
						break;
						IL_0036:
						num2 = 2;
					}
					TraceRt.E0((0x7C019B95 ^ 1971514391));
					goto IL_003e;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("防御队伍"), (ValueHandler<TeamEntity>)((ValueHandler<TeamEntity>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000b;
					}
					goto IL_00a1;
					IL_00a1:
					num2 = 2;
					goto IL_000b;
					IL_000b:
					BattleScriptComponent battleScriptComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID));
						case 2:
							battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
							if (((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo() != null)
							{
								goto IL_001f;
							}
							return (TeamEntity)null;
						}
						break;
						IL_001f:
						num2 = 0;
					}
					TraceRt.E0((895075343 ^ 0x3133E083));
					goto IL_00a1;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("防御角色"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_000b;
					}
					goto IL_0027;
					IL_0027:
					num2 = 1;
					goto IL_000b;
					IL_000b:
					BattleScriptComponent battleScriptComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
							if (((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo() != null)
							{
								goto IL_001f;
							}
							return (Unit)null;
						case 2:
							return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID)))).GetCurMainMember();
						}
						break;
						IL_001f:
						num2 = 2;
					}
					TraceRt.E0((255403805));
					goto IL_0027;
				})), (string)(""));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((19619069), (992643186))));
			goto IL_0049;
		}
	}
}
