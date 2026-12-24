namespace VGame.Battle.Function
{
	public static class TG_FirstAgainstSystem
	{
		public static void OnFireEvent(this TG_FirstAgainst self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0009;
			}
			goto IL_0126;
			IL_0126:
			num = 3;
			goto IL_0009;
			IL_0009:
			TeamEntity teamEntity = default;
			Entity entity = default;
			Unit unit = default;
			TeamComponent teamComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((FlowOutput)(self.Success)).Call((default));
					return;
				case 1:
					teamEntity = entity as TeamEntity;
					goto IL_01b6;
				case 0:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(teamEntity)).Domain)).GetComponent<BattleScriptComponent>();
					if (((TeamEntity)(teamEntity)).GetTacticByRoundNum((((BattleScriptComponent)(battleScriptComponent)).CurRound)).type == self.tacticType)
					{
						num = 9;
						continue;
					}
					return;
				}
				case 3:
					if (argv.EventID == BPDef.FirstAgainstWin)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					unit = entity as Unit;
					if (((Unit)(unit)).Type != (EEntityType)(4))
					{
						num = 5;
						continue;
					}
					return;
				case 9:
					num = ((argv.Team == teamEntity) ? 2 : 4);
					continue;
				case 7:
					if (self.tacticType != EAgainstTag.Nan)
					{
						num = 8;
						continue;
					}
					return;
				case 4:
					((FlowOutput)(self.Fail)).Call((default));
					return;
				case 5:
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					goto IL_01b6;
				case 8:
					{
						entity = ((Graph)(((Node)(self)).rootGraph)).Agent<Entity>();
						teamEntity = null;
						teamComponent = ((Entity)(((Entity)(entity)).CurrentScene())).GetComponent<TeamComponent>();
						num = ((entity is TeamEntity) ? 1 : 6);
						continue;
					}
					IL_01b6:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((448110196));
			goto IL_0126;
		}
	}
}
