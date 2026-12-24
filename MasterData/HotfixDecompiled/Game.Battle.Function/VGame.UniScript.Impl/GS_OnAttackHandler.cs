namespace VGame.UniScript.Impl
{
	public class GS_OnAttackHandler : AFlowNodeHandler<GS_OnAttack>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_OnAttack self;

			internal Entity <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return GS_OnAttackHandler.GetOwner((GS_OnAttack)(self));
				}
				TraceRt.E0((ExprUtility.Xor((607170904), (554415975))));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_OnAttack self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 3;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<bool> valueInput = default;
			GS_OnAttack gS_OnAttack2 = default;
			GS_OnAttack gS_OnAttack4 = default;
			ValueInput<bool> valueInput3 = default;
			GS_OnAttack gS_OnAttack = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_OnAttack gS_OnAttack5;
				ValueInput<bool> valueInput4;
				GS_OnAttack gS_OnAttack3;
				ValueInput<bool> valueInput2;
				GS_OnAttack gS_OnAttack6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_OnAttack5 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("后排可触发"), (string)("后排可触发"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_OnAttack2 = gS_OnAttack5;
						num = 1;
						continue;
					}
					goto IL_0170;
				case 5:
					gS_OnAttack3 = gS_OnAttack4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (428889642));
					goto IL_018c;
				case 2:
					gS_OnAttack6 = gS_OnAttack;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (325435765));
					goto IL_01aa;
				case 7:
					gS_OnAttack4.listenFriend = valueInput3;
					gS_OnAttack6 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_OnAttack = gS_OnAttack6;
						num = 2;
						continue;
					}
					goto IL_01aa;
				case 1:
					gS_OnAttack5 = gS_OnAttack2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Xor((1724304722), (1707807227))));
					goto IL_0170;
				case 6:
					gS_OnAttack2.backTrigger = valueInput;
					gS_OnAttack3 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("监听队友事件"), (string)("监听队友事件"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_OnAttack4 = gS_OnAttack3;
						num = 5;
						continue;
					}
					goto IL_018c;
				case 4:
					{
						gS_OnAttack.exec = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Owner"), (ValueHandler<Entity>)(new ValueHandler<Entity>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0170:
					valueInput = valueInput4;
					gS_OnAttack2 = gS_OnAttack5;
					num = 6;
					continue;
					IL_01aa:
					flowOutput = flowOutput2;
					gS_OnAttack = gS_OnAttack6;
					num = 4;
					continue;
					IL_018c:
					valueInput3 = valueInput2;
					gS_OnAttack4 = gS_OnAttack3;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((433639370));
			goto IL_0081;
		}

		private static Entity GetOwner(GS_OnAttack self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00d7;
			IL_00d7:
			num = 0;
			goto IL_000b;
			IL_000b:
			BattleTurnInfo battleTurnInfo = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return battleTurnInfo.PerformAtker;
				case 4:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					num = ((!((BattleTurnInfo)(battleTurnInfo)).bPerform) ? 1 : 5);
					continue;
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_00c9;
				case 3:
					if (((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
					{
						num = 4;
						continue;
					}
					goto IL_00c9;
				case 1:
					{
						return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((battleTurnInfo.AttackerTeamID)))).GetCurMainMember();
					}
					IL_00c9:
					return null;
				}
				break;
			}
			TraceRt.E0((662794642 ^ 0x2768147B));
			goto IL_00d7;
		}

		public override void OnPostGraphStarted(GS_OnAttack self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 3;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 3:
				{
					VGame.Battle.Model.BuffGraph obj5 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj5 == null)
					{
						buffGraph = obj5;
						num = 5;
					}
					else
					{
						buffGraph = obj5;
						num = 4;
					}
					continue;
				}
				case 4:
					obj4 = buffGraph.buff.ownerSkill;
					goto IL_009f;
				case 2:
					return;
				case 5:
					obj4 = null;
					goto IL_009f;
				case 0:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						num = 2;
					}
					else
					{
						obj = obj2;
						num = 1;
					}
					continue;
				}
				case 1:
					{
						((EventDispatcherComponent)(((Entity)(obj)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_009f:
					obj3 = obj4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((41124109));
			goto IL_0064;
		}

		public override void OnGraphStoped(GS_OnAttack self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0061;
			IL_0061:
			num = 3;
			goto IL_0008;
			IL_0008:
			object obj4 = default;
			object obj = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
				{
					object obj5 = obj4;
					if (obj5 == null)
					{
						obj = obj5;
						num = 6;
					}
					else
					{
						obj = obj5;
						num = 1;
					}
					continue;
				}
				case 4:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_009f;
				case 3:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 5;
					}
					else
					{
						buffGraph = obj3;
						num = 4;
					}
					continue;
				}
				case 5:
					obj2 = null;
					goto IL_009f;
				case 6:
					return;
				case 1:
					{
						((EventDispatcherComponent)(((Entity)(obj)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)));
						return;
					}
					IL_009f:
					obj4 = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((282976067));
			goto IL_0061;
		}
	}
}
