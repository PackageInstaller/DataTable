namespace VGame.Battle.Function
{
	[VKeyProcess(100)]
	public class TacticStartHandler : IVKeyHandler
	{
		public unsafe void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_00ff;
			IL_00ff:
			num = 11;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			int num2 = default;
			int num3 = default;
			BattlePlayerComponent battlePlayerComp = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 12:
					if (cmd.args.Length > 3)
					{
						num = 8;
						continue;
					}
					goto IL_015e;
				case 10:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c1;
				case 6:
					CommandHelper.NotifyLocalTacticRejected((VKeyProcessorContext)(ctx), (SyncCmd)(cmd), (1));
					return;
				case 3:
					flag = (byte)num2 != 0;
					num3 = cmd.args[2];
					num = ((num3 != ((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex) ? 7 : 0);
					continue;
				case 5:
					CommandHelper.NotifyLocalTacticRejected((VKeyProcessorContext)(ctx), (SyncCmd)(cmd), (2));
					return;
				case 1:
					TacticStartHandler.ApplyEnemyTeamLineup((BattleScriptComponent)(ctx.battleScriptComp));
					goto IL_0153;
				case 8:
					num4 = ((cmd.args[3] == (1)) ? 1 : 0);
					goto IL_02c1;
				case 7:
					Log.Info((string)(ZString.Format((string)("PVP_CHANGE_TACTIC_START: TacticChangeIndex不匹配, request={0}, current={1}"), (num3), (((BattlePlayerComponent)(battlePlayerComp)).TacticChangeIndex))));
					if (!flag)
					{
						num = 6;
						continue;
					}
					return;
				case 0:
					Log.Info((string)("处理中场调整按键"));
					if (!CommandHelper.EnsureDecisionPhase((VKeyProcessorContext)(ctx), (string)("PVP_CHANGE_TACTIC_START"), (((byte)(0))) != 0))
					{
						if (!flag)
						{
							num = 5;
							continue;
						}
						return;
					}
					if (flag)
					{
						num = 1;
						continue;
					}
					goto IL_0153;
				case 2:
				{
					((BattleScriptComponent)(ctx.battleScriptComp)).StartTeamEdit((cmd.playerId));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(battlePlayerComp)).ClientScene();
					Evt_SetGlobalTacticChangeStatus evt_SetGlobalTacticChangeStatus = new Evt_SetGlobalTacticChangeStatus
					{
						Status = (EGlobalTacticChangeStatus)(1)
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_SetGlobalTacticChangeStatus*)((UIntPtr)(&evt_SetGlobalTacticChangeStatus)));
					EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
					Scene scene2 = ((Entity)(battlePlayerComp)).ClientScene();
					Evt_BattleTeamEditStarted evt_BattleTeamEditStarted = new Evt_BattleTeamEditStarted
					{
						PlayerId = cmd.playerId
					};
					((EventSystem)(eventSystem2)).PublishPresentation((Scene)(scene2), in *(Evt_BattleTeamEditStarted*)((UIntPtr)(&evt_BattleTeamEditStarted)));
					goto IL_00a1;
				}
				case 11:
					battlePlayerComp = ctx.battlePlayerComp;
					if (cmd.args != null)
					{
						num = 12;
						continue;
					}
					goto IL_015e;
				case 4:
					{
						((BattleComponent)(((Entity)(((Entity)(battlePlayerComp)).Domain)).GetComponent<BattleComponent>())).Pause();
						return;
					}
					IL_015e:
					num = 10;
					continue;
					IL_0153:
					if (!flag)
					{
						num = 2;
						continue;
					}
					goto IL_00a1;
					IL_02c1:
					num2 = num4;
					num = 3;
					continue;
					IL_00a1:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((324184444));
			goto IL_00ff;
		}

		public static void ApplyEnemyTeamLineup(BattleScriptComponent battle)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00f9;
			IL_00f9:
			num = 4;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent2 = default;
			int num2 = default;
			TeamEntity teamEntity2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 11:
					if (num3 >= ((BattleScriptComponent)(battle)).BattleTeamList.Count)
					{
						return;
					}
					num = 5;
					continue;
				case 7:
					((EnemyTeamChangeComponent)(enemyTeamChangeComponent2)).Apply((num2));
					goto case 0;
				case 4:
					if (battle != null)
					{
						num = 9;
						continue;
					}
					obj2 = null;
					goto IL_016f;
				case 1:
					num3 += 1;
					goto IL_0149;
				case 10:
				{
					EnemyTeamChangeComponent enemyTeamChangeComponent = ((Entity)(teamEntity2)).GetComponent<EnemyTeamChangeComponent>();
					if (enemyTeamChangeComponent == null)
					{
						enemyTeamChangeComponent2 = enemyTeamChangeComponent;
						num = 0;
					}
					else
					{
						enemyTeamChangeComponent2 = enemyTeamChangeComponent;
						num = 7;
					}
					continue;
				}
				case 9:
					obj2 = ((BattleScriptComponent)(battle)).BattleTeamList;
					goto IL_016f;
				case 5:
				{
					TeamEntity teamEntity = ((BattleScriptComponent)(battle)).BattleTeamList[num3];
					if (teamEntity == null)
					{
						teamEntity2 = teamEntity;
						num = 3;
					}
					else
					{
						teamEntity2 = teamEntity;
						num = 10;
					}
					continue;
				}
				case 8:
					num2 = ExprUtility.Add((((BattleScriptComponent)(battle)).CurRound), (1));
					num3 = 0;
					goto IL_0149;
				case 0:
				case 3:
					num = 1;
					continue;
				case 6:
					{
						if (obj != null)
						{
							num = 8;
							continue;
						}
						return;
					}
					IL_016f:
					obj = obj2;
					num = 6;
					continue;
					IL_0149:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((465183646));
			goto IL_00f9;
		}
	}
}
