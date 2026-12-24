namespace VGame.Battle.Function
{
	[VKeyProcess(102)]
	public class ChangeTeamUnitHandler : IVKeyHandler
	{
		public unsafe void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_0203;
			IL_0203:
			num = 3;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			Unit unit2 = default;
			int num2 = default;
			BattlePlayerComponent battlePlayerComp = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					num4 = cmd.args[3];
					goto IL_0262;
				case 2:
					unit = ((TeamEntity)(team)).GetCurMainMember();
					((TeamEntity)(team)).ChangeUnitToIdx((cmd.args[0]), (cmd.args[ExprUtility.Xor((-2097817526), (-2097817525))]), (cmd.args[2]));
					unit2 = ((TeamEntity)(team)).GetCurMainMember();
					if (unit != null)
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					if (unit != unit2)
					{
						num = 8;
						continue;
					}
					return;
				case 1:
					if (num2 != ((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex)
					{
						num = 4;
						continue;
					}
					goto IL_0125;
				case 0:
					CommandHelper.NotifyLocalTacticRejected((VKeyProcessorContext)(ctx), (SyncCmd)(cmd), (2));
					return;
				case 3:
					battlePlayerComp = ctx.battlePlayerComp;
					if (cmd.args.Length > 3)
					{
						num = 5;
						continue;
					}
					num4 = -1;
					goto IL_0262;
				case 7:
					if (!CommandHelper.EnsureDecisionPhase((VKeyProcessorContext)(ctx), (string)("PVP_CHANGE_TEAM_UNIT"), (((byte)(1))) != 0))
					{
						num = 0;
						continue;
					}
					if (team == null)
					{
						return;
					}
					num = 2;
					continue;
				case 9:
					num2 = num3;
					if (num2 != -1)
					{
						num = 1;
						continue;
					}
					goto IL_0125;
				case 4:
					Log.Info((string)(ZString.Format((string)("PVP_CHANGE_TEAM_UNIT: TacticChangeIndex不匹配, request={0}, current={1}"), (num2), (((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex))));
					CommandHelper.NotifyLocalTacticRejected((VKeyProcessorContext)(ctx), (SyncCmd)(cmd), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 8:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = ((Entity)(team)).DomainScene();
						Evt_ClearUnitFx evt_ClearUnitFx = new Evt_ClearUnitFx
						{
							UnitId = ((Unit)(unit)).LogicId
						};
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ClearUnitFx*)((UIntPtr)(&evt_ClearUnitFx)));
						return;
					}
					IL_0262:
					num3 = num4;
					num = 9;
					continue;
					IL_0125:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((296395007));
			goto IL_0203;
		}
	}
}
