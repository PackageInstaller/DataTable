namespace VGame.UniScript.Impl
{
	public class GS_ChangeEnemyNextAgainstMemberHandler : AFlowNodeHandler<GS_ChangeEnemyNextAgainstMember>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_ChangeEnemyNextAgainstMember flowNode;

			internal Unit <RegisterPorts>b__0()
			{
				return flowNode.newMember;
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 14;
					goto IL_000c;
				}
				goto IL_0147;
				IL_0147:
				num = 18;
				goto IL_000c;
				IL_000c:
				<>c__DisplayClass0_1 CS$<>8__locals36 = default;
				Entity entity = default;
				System.Action action2 = default;
				GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember = default;
				System.Action action = default;
				<>c__DisplayClass0_1 obj9 = default;
				object obj10 = default;
				TeamEntity teamEntity = default;
				BattleTurnInfo battleTurnInfo = default;
				Action<int> action3 = default;
				object obj4 = default;
				GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember3 = default;
				<>c__DisplayClass0_1 obj2 = default;
				BattleScriptComponent battleScriptComponent = default;
				Unit unit = default;
				object obj8 = default;
				object obj7 = default;
				while (true)
				{
					object obj11;
					GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember2;
					System.Action action4;
					object obj5;
					GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember4;
					object obj6;
					<>c__DisplayClass0_1 obj;
					object obj3;
					BattleTurnInfo battleTurnInfo2;
					Action<int> action5;
					switch (num)
					{
					case 18:
						CS$<>8__locals36 = new <>c__DisplayClass0_1();
						CS$<>8__locals36.CS$<>8__locals1 = this;
						CS$<>8__locals36.f = f;
						entity = ((Node)(flowNode)).GraphAgent<Entity>();
						if (entity == null)
						{
							obj11 = null;
							goto IL_0356;
						}
						num = 5;
						continue;
					case 0:
						action2();
						goto case 21;
					case 8:
						gS_ChangeEnemyNextAgainstMember2 = gS_ChangeEnemyNextAgainstMember;
						action4 = action;
						TraceRt.WO((action4), (256381808));
						goto IL_0426;
					case 19:
					{
						obj9.enemyTeam = obj10 as TeamEntity;
						TeamEntity teamEntity2 = CS$<>8__locals36.enemyTeam;
						if (teamEntity2 == null)
						{
							teamEntity = teamEntity2;
							num = 4;
						}
						else
						{
							teamEntity = teamEntity2;
							num = 13;
						}
						continue;
					}
					case 4:
						obj5 = null;
						goto IL_03ac;
					case 1:
						if (CS$<>8__locals36.turn.AfterPerformTurn != null)
						{
							return;
						}
						num = 9;
						continue;
					case 22:
						battleTurnInfo.AfterPerformTurn = action3;
						gS_ChangeEnemyNextAgainstMember2 = flowNode;
						action4 = Cancel;
						if (TraceRt.On)
						{
							action = action4;
							gS_ChangeEnemyNextAgainstMember = gS_ChangeEnemyNextAgainstMember2;
							num = 8;
							continue;
						}
						goto IL_0426;
					case 2:
						gS_ChangeEnemyNextAgainstMember4 = flowNode;
						obj6 = null;
						if (TraceRt.On)
						{
							obj4 = obj6;
							gS_ChangeEnemyNextAgainstMember3 = gS_ChangeEnemyNextAgainstMember4;
							num = 6;
							continue;
						}
						goto IL_03e6;
					case 5:
						obj11 = ((Entity)(entity)).GetBattleScriptComponent();
						goto IL_0356;
					case 12:
						obj = obj2;
						obj3 = null;
						goto IL_0380;
					case 11:
					{
						CS$<>8__locals36.turn = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((((BattleScriptComponent)(battleScriptComponent)).GetCurTurn()));
						<>c__DisplayClass0_1 obj12 = CS$<>8__locals36;
						if (entity == null)
						{
							obj2 = obj12;
							num = 12;
						}
						else
						{
							obj2 = obj12;
							num = 15;
						}
						continue;
					}
					case 10:
						unit = (Unit)obj8;
						if (((BattleTurnInfo)(CS$<>8__locals36.turn)).IsAgainstPerform() && unit != null)
						{
							num = 17;
							continue;
						}
						return;
					case 16:
						battleScriptComponent = (BattleScriptComponent)obj7;
						if (battleScriptComponent != null)
						{
							num = 20;
							continue;
						}
						return;
					case 6:
						gS_ChangeEnemyNextAgainstMember4 = gS_ChangeEnemyNextAgainstMember3;
						obj6 = obj4;
						TraceRt.WO((obj6), (219340115));
						goto IL_03e6;
					case 20:
						if (((BattleScriptComponent)(battleScriptComponent)).IsRoundStart())
						{
							num = 11;
							continue;
						}
						return;
					case 7:
						battleTurnInfo2 = battleTurnInfo;
						action5 = action3;
						TraceRt.WO((action5), (ExprUtility.Add((1083512549), (-917032819))));
						goto IL_0406;
					case 13:
						obj5 = ((TeamEntity)(teamEntity)).GetCurMainMember();
						goto IL_03ac;
					case 21:
						num = 2;
						continue;
					case 17:
						if (CS$<>8__locals36.turn.AttackerTeamID == ((TeamEntity)(CS$<>8__locals36.enemyTeam)).TeamId)
						{
							return;
						}
						num = 1;
						continue;
					case 23:
						gS_ChangeEnemyNextAgainstMember3.newMember = (Unit)obj4;
						battleTurnInfo2 = CS$<>8__locals36.turn;
						action5 = Execute;
						if (TraceRt.On)
						{
							action3 = action5;
							battleTurnInfo = battleTurnInfo2;
							num = 7;
							continue;
						}
						goto IL_0406;
					case 9:
					{
						CS$<>8__locals36.currentId = ((Unit)(unit)).LogicId;
						System.Action cancelPendingChange = flowNode.cancelPendingChange;
						if (cancelPendingChange == null)
						{
							action2 = cancelPendingChange;
							num = 21;
						}
						else
						{
							action2 = cancelPendingChange;
							num = 0;
						}
						continue;
					}
					case 15:
						obj = obj2;
						obj3 = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0);
						goto IL_0380;
					case 3:
						{
							gS_ChangeEnemyNextAgainstMember.cancelPendingChange = action;
							return;
						}
						IL_0406:
						action3 = action5;
						battleTurnInfo = battleTurnInfo2;
						num = 22;
						continue;
						IL_03ac:
						obj8 = obj5;
						num = 10;
						continue;
						IL_0356:
						obj7 = obj11;
						num = 16;
						continue;
						IL_0380:
						obj10 = obj3;
						obj9 = obj;
						num = 19;
						continue;
						IL_0426:
						action = action4;
						gS_ChangeEnemyNextAgainstMember = gS_ChangeEnemyNextAgainstMember2;
						num = 3;
						continue;
						IL_03e6:
						obj4 = obj6;
						gS_ChangeEnemyNextAgainstMember3 = gS_ChangeEnemyNextAgainstMember4;
						num = 23;
						continue;
					}
					break;
				}
				TraceRt.E0((514442851));
				goto IL_0147;
			}

			internal void <RegisterPorts>b__2(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					GS_ChangeEnemyNextAgainstMemberHandler.Clear((GS_ChangeEnemyNextAgainstMember)(flowNode));
					return;
				}
				TraceRt.E0((186473809));
				goto IL_0037;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_1
		{
			public BattleTurnInfo turn;

			public int currentId;

			public TeamEntity enemyTeam;

			public Flow f;

			public <>c__DisplayClass0_0 CS$<>8__locals1;
		}

		public override void RegisterPorts(GS_ChangeEnemyNextAgainstMember flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0066;
			IL_0066:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember = default;
			FlowOutput flowOutput = default;
			GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember3 = default;
			FlowOutput flowOutput3 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember4;
				FlowOutput flowOutput4;
				GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_ChangeEnemyNextAgainstMember4 = gS_ChangeEnemyNextAgainstMember;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (404584663));
					goto IL_0127;
				case 4:
					gS_ChangeEnemyNextAgainstMember2 = gS_ChangeEnemyNextAgainstMember3;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (341902202));
					goto IL_010b;
				case 2:
					gS_ChangeEnemyNextAgainstMember3.outChanged = flowOutput3;
					gS_ChangeEnemyNextAgainstMember4 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("没得换了"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						gS_ChangeEnemyNextAgainstMember = gS_ChangeEnemyNextAgainstMember4;
						num = 0;
						continue;
					}
					goto IL_0127;
				case 5:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_ChangeEnemyNextAgainstMember2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("已换人"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_ChangeEnemyNextAgainstMember3 = gS_ChangeEnemyNextAgainstMember2;
						num = 4;
						continue;
					}
					goto IL_010b;
				case 3:
					{
						gS_ChangeEnemyNextAgainstMember.outNoMore = flowOutput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("新上场角色"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("清空"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0127:
					flowOutput = flowOutput4;
					gS_ChangeEnemyNextAgainstMember = gS_ChangeEnemyNextAgainstMember4;
					num = 3;
					continue;
					IL_010b:
					flowOutput3 = flowOutput2;
					gS_ChangeEnemyNextAgainstMember3 = gS_ChangeEnemyNextAgainstMember2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((491665976));
			goto IL_0066;
		}

		public override void OnPostGraphStarted(GS_ChangeEnemyNextAgainstMember flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				GS_ChangeEnemyNextAgainstMemberHandler.Clear((GS_ChangeEnemyNextAgainstMember)(flowNode));
				return;
			}
			TraceRt.E0((461952769));
			goto IL_003a;
		}

		public override void OnGraphStoped(GS_ChangeEnemyNextAgainstMember flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				GS_ChangeEnemyNextAgainstMemberHandler.Clear((GS_ChangeEnemyNextAgainstMember)(flowNode));
				return;
			}
			TraceRt.E0((431702981));
			goto IL_0040;
		}

		private static void Clear(GS_ChangeEnemyNextAgainstMember flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00fd;
			IL_00fd:
			num = 3;
			goto IL_000b;
			IL_000b:
			System.Action action = default;
			GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember3 = default;
			object obj3 = default;
			List<int> list2 = default;
			object obj = default;
			GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember = default;
			while (true)
			{
				GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember2;
				object obj2;
				GS_ChangeEnemyNextAgainstMember gS_ChangeEnemyNextAgainstMember4;
				object obj4;
				List<int> list;
				switch (num)
				{
				case 3:
				{
					System.Action cancelPendingChange = flowNode.cancelPendingChange;
					if (cancelPendingChange == null)
					{
						action = cancelPendingChange;
						num = 0;
					}
					else
					{
						action = cancelPendingChange;
						num = 10;
					}
					continue;
				}
				case 6:
					gS_ChangeEnemyNextAgainstMember2 = gS_ChangeEnemyNextAgainstMember3;
					obj2 = obj3;
					TraceRt.WO((obj2), (25251389));
					goto IL_0157;
				case 5:
					list2.Clear();
					gS_ChangeEnemyNextAgainstMember4 = flowNode;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						gS_ChangeEnemyNextAgainstMember = gS_ChangeEnemyNextAgainstMember4;
						num = 2;
						continue;
					}
					goto IL_018d;
				case 7:
					list = list2;
					TraceRt.WS((95011905));
					goto IL_0171;
				case 2:
					gS_ChangeEnemyNextAgainstMember4 = gS_ChangeEnemyNextAgainstMember;
					obj4 = obj;
					TraceRt.WO((obj4), (ExprUtility.Multiply((-947217819), (796395530))));
					goto IL_018d;
				case 1:
					gS_ChangeEnemyNextAgainstMember3.cancelPendingChange = (System.Action)obj3;
					list = flowNode.clashedMemberIds;
					if (TraceRt.On)
					{
						list2 = list;
						num = 7;
						continue;
					}
					goto IL_0171;
				case 10:
					action();
					goto case 0;
				case 0:
					num = 8;
					continue;
				case 8:
					gS_ChangeEnemyNextAgainstMember2 = flowNode;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						gS_ChangeEnemyNextAgainstMember3 = gS_ChangeEnemyNextAgainstMember2;
						num = 6;
						continue;
					}
					goto IL_0157;
				case 9:
					{
						gS_ChangeEnemyNextAgainstMember.newMember = (Unit)obj;
						return;
					}
					IL_0157:
					obj3 = obj2;
					gS_ChangeEnemyNextAgainstMember3 = gS_ChangeEnemyNextAgainstMember2;
					num = 1;
					continue;
					IL_0171:
					list2 = list;
					num = 5;
					continue;
					IL_018d:
					obj = obj4;
					gS_ChangeEnemyNextAgainstMember = gS_ChangeEnemyNextAgainstMember4;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((8252254));
			goto IL_00fd;
		}
	}
}
