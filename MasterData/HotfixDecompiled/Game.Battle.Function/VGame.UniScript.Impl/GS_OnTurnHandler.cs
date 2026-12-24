namespace VGame.UniScript.Impl
{
	public class GS_OnTurnHandler : AFlowNodeHandler<GS_OnTurn>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_OnTurn self;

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
					return GS_OnTurnHandler.GetOwner((GS_OnTurn)(self));
				}
				TraceRt.E0((335125973));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_OnTurn self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_OnTurn gS_OnTurn2 = default;
			ValueInput<bool> valueInput = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<bool> valueInput2 = default;
			GS_OnTurn gS_OnTurn4 = default;
			GS_OnTurn gS_OnTurn = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_OnTurn gS_OnTurn6;
				ValueInput<bool> valueInput4;
				GS_OnTurn gS_OnTurn5;
				ValueInput<bool> valueInput3;
				GS_OnTurn gS_OnTurn3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					gS_OnTurn6 = gS_OnTurn2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (226384157));
					goto IL_017a;
				case 1:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_OnTurn5 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("后排可触发"), (string)("后排可触发"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput3;
						gS_OnTurn4 = gS_OnTurn5;
						num = 6;
						continue;
					}
					goto IL_015e;
				case 6:
					gS_OnTurn5 = gS_OnTurn4;
					valueInput3 = valueInput2;
					TraceRt.WO((valueInput3), (492851826));
					goto IL_015e;
				case 5:
					gS_OnTurn3 = gS_OnTurn;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (103001312));
					goto IL_0198;
				case 3:
					gS_OnTurn4.backTrigger = valueInput2;
					gS_OnTurn6 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("监听队友事件"), (string)("监听队友事件"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_OnTurn2 = gS_OnTurn6;
						num = 2;
						continue;
					}
					goto IL_017a;
				case 4:
					gS_OnTurn2.listenFriend = valueInput;
					gS_OnTurn3 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_OnTurn = gS_OnTurn3;
						num = 5;
						continue;
					}
					goto IL_0198;
				case 7:
					{
						gS_OnTurn.exec = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Owner"), (ValueHandler<Entity>)(new ValueHandler<Entity>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_015e:
					valueInput2 = valueInput3;
					gS_OnTurn4 = gS_OnTurn5;
					num = 3;
					continue;
					IL_0198:
					flowOutput = flowOutput2;
					gS_OnTurn = gS_OnTurn3;
					num = 7;
					continue;
					IL_017a:
					valueInput = valueInput4;
					gS_OnTurn2 = gS_OnTurn6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((224818648));
			goto IL_0033;
		}

		private static Entity GetOwner(GS_OnTurn self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0095;
			IL_0095:
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
					{
						goto IL_002b;
					}
					num = 2;
					continue;
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_002b;
				case 3:
					return ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((battleTurnInfo.AttackerTeamID)))).GetCurMainMember();
				case 2:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					num = ((!((BattleTurnInfo)(battleTurnInfo)).bPerform) ? 3 : 1);
					continue;
				case 1:
					{
						return battleTurnInfo.PerformAtker;
					}
					IL_002b:
					return null;
				}
				break;
			}
			TraceRt.E0((386593941));
			goto IL_0095;
		}

		public override void OnPostGraphStarted(GS_OnTurn self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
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
				case 4:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00db;
				case 3:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)), (((byte)(0))) != 0);
					return;
				case 5:
					{
						obj = null;
						goto IL_00db;
					}
					IL_00db:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((1810553));
			goto IL_0028;
		}

		public override void OnGraphStoped(GS_OnTurn self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 4;
					}
					else
					{
						buffGraph = obj3;
						num = 3;
					}
					continue;
				}
				case 3:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00c7;
				case 4:
					obj = null;
					goto IL_00c7;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)));
						return;
					}
					IL_00c7:
					obj2 = obj;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((406815221));
			goto IL_0028;
		}
	}
}
