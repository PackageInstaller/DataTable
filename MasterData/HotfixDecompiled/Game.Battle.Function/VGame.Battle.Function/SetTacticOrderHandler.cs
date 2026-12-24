namespace VGame.Battle.Function
{
	[VKeyProcess(107)]
	public class SetTacticOrderHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000c;
			}
			goto IL_0536;
			IL_0536:
			num = 32;
			goto IL_000c;
			IL_000c:
			Span<TacticInfo> span = default;
			int num9 = default;
			List<TacticInfo> list3 = default;
			int num8 = default;
			int num7 = default;
			List<TacticInfo> list = default;
			int num2 = default;
			TacticInfo tacticInfo = default;
			int num4 = default;
			List<TacticInfo> list5 = default;
			int num10 = default;
			TacticInfo tacticInfo4 = default;
			List<TacticInfo> list4 = default;
			int num5 = default;
			int num6 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				List<TacticInfo> list6;
				int num11;
				TacticInfo tacticInfo5;
				List<TacticInfo> list2;
				int num3;
				TacticInfo tacticInfo2;
				switch (num)
				{
				case 32:
					if (team != null)
					{
						num = 23;
						continue;
					}
					return;
				case 19:
					span[num9] = list3[num9];
					num9 = ExprUtility.Add((num9), (1));
					goto IL_00b5;
				case 27:
					num = ((num8 < num7) ? 9 : 14);
					continue;
				case 17:
					list[num2] = tacticInfo;
					num8 += 1;
					goto IL_038c;
				case 15:
					num4 += 1;
					goto IL_063d;
				case 16:
					list6 = list5;
					num11 = num10;
					tacticInfo5 = tacticInfo4;
					TraceRt.WS((ExprUtility.Add((24983984), (40536103))));
					goto IL_06ff;
				case 14:
					if (list4.Count > 0)
					{
						num = 28;
						continue;
					}
					goto IL_0123;
				case 23:
					if (cmd.args == null)
					{
						return;
					}
					num = 12;
					continue;
				case 1:
					num = ((!CommandHelper.EnsureDecisionPhase((VKeyProcessorContext)(ctx), (string)("PVP_SET_TACTIC_ORDER"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 10 : 5);
					continue;
				case 34:
					Log.Info((string)(ZString.Format((string)("PVP_SET_TACTIC_ORDER: TacticChangeIndex不匹配, request={0}, current={1}"), (cmd.args[0]), (((BattlePlayerComponent)(ctx.battlePlayerComp)).TacticChangeIndex))));
					CommandHelper.NotifyLocalTacticRejected((VKeyProcessorContext)(ctx), (SyncCmd)(cmd), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 10:
					CommandHelper.NotifyLocalTacticRejected((VKeyProcessorContext)(ctx), (SyncCmd)(cmd), (2));
					return;
				case 9:
					list2 = list3;
					num3 = num8;
					tacticInfo2 = span[num8];
					if (TraceRt.On)
					{
						tacticInfo = tacticInfo2;
						num2 = num3;
						list = list2;
						num = 11;
						continue;
					}
					goto IL_06db;
				case 13:
				{
					int num12 = num5;
					num5 = num12 + (1);
					span[num12] = list4[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_0649;
				}
				case 28:
					list6 = list4;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					tacticInfo5 = span[num7];
					if (TraceRt.On)
					{
						tacticInfo4 = tacticInfo5;
						num10 = num11;
						list5 = list6;
						num = 16;
						continue;
					}
					goto IL_06ff;
				case 7:
					num = ((num6 >= num7) ? 24 : 0);
					continue;
				case 33:
					if (num4 != num6)
					{
						num = 35;
						continue;
					}
					goto IL_024b;
				case 0:
					num4 = num6;
					goto IL_063d;
				case 21:
					return;
				case 35:
					if (num6 < ((BattleScriptComponent)(ctx.battleScriptComp)).CurRound)
					{
						return;
					}
					goto IL_024b;
				case 11:
					list2 = list;
					num3 = num2;
					tacticInfo2 = tacticInfo;
					TraceRt.WS((91035380));
					goto IL_06db;
				case 4:
					Log.Warning((string)(ZString.Format((string)("PVP_SET_TACTIC_ORDER: 参数长度不匹配, request={0}, expect={1}"), (cmd.args.Length), (num7 + (1)))));
					return;
				case 24:
					num8 = 0;
					goto IL_038c;
				case 22:
					num = ((num9 >= num7) ? 30 : 19);
					continue;
				case 3:
					list5[num10] = tacticInfo4;
					goto IL_0123;
				case 25:
					if (span[num4].idx == cmd.args[num6 + (1)])
					{
						goto IL_00cd;
					}
					num = 15;
					continue;
				case 31:
					if (num4 != num5)
					{
						num = 33;
						continue;
					}
					return;
				case 29:
					num = ((cmd.args[ExprUtility.Multiply((-1691519837), (0))] == ((BattlePlayerComponent)(ctx.battlePlayerComp)).TacticChangeIndex) ? 1 : 34);
					continue;
				case 26:
				{
					TacticInfo tacticInfo3 = span[num4];
					span[num4] = span[num6];
					span[num6] = tacticInfo3;
					num6 += 1;
					goto IL_0333;
				}
				case 30:
					if (list4.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 13;
						continue;
					}
					goto IL_0649;
				case 5:
					span = stackalloc TacticInfo[ExprUtility.Add((2018297415), (-2018297411))];
					num5 = num7;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b5;
				case 12:
					list3 = ((TeamEntity)(team)).TacticList;
					list4 = ((TeamEntity)(team)).BackUpTacticList;
					num7 = Math.Min(3, list3.Count);
					num = ((cmd.args.Length != ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))))) ? 4 : 29);
					continue;
				case 20:
					num6 = 0;
					goto IL_0333;
				case 8:
					if (num4 < num5)
					{
						num = 25;
						continue;
					}
					goto IL_00cd;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((BattleScriptComponent)(ctx.battleScriptComp)).GetBattleDispatcher();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 21;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					continue;
				}
				case 2:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_FreashTactic
						{
							team = team,
							TeamId = ((TeamEntity)(team)).TeamId
						}));
						return;
					}
					IL_06db:
					tacticInfo = tacticInfo2;
					num2 = num3;
					list = list2;
					num = 17;
					continue;
					IL_00b5:
					num = 22;
					continue;
					IL_0333:
					num = 7;
					continue;
					IL_00cd:
					num = 31;
					continue;
					IL_0123:
					num = 6;
					continue;
					IL_06ff:
					tacticInfo4 = tacticInfo5;
					num10 = num11;
					list5 = list6;
					num = 3;
					continue;
					IL_024b:
					num = 26;
					continue;
					IL_063d:
					num = 8;
					continue;
					IL_0649:
					num = 20;
					continue;
					IL_038c:
					num = 27;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((990926387), (-605811011))));
			goto IL_0536;
		}
	}
}
