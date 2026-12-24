namespace VGame.UniScript.Impl
{
	public class GS_OnAPConsumedHandler : AFlowNodeHandler<GS_OnAPConsumed>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_OnAPConsumed self;

			internal FP <RegisterPorts>b__0()
			{
				return self.lastApConsumed;
			}
		}

		public override void RegisterPorts(GS_OnAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0133;
			IL_0133:
			num = 6;
			goto IL_0008;
			IL_0008:
			GS_OnAPConsumed gS_OnAPConsumed = default;
			FlowOutput flowOutput = default;
			GS_OnAPConsumed gS_OnAPConsumed5 = default;
			ValueInput<bool> valueInput4 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<bool> valueInput2 = default;
			GS_OnAPConsumed gS_OnAPConsumed3 = default;
			while (true)
			{
				GS_OnAPConsumed gS_OnAPConsumed6;
				FlowOutput flowOutput2;
				GS_OnAPConsumed gS_OnAPConsumed2;
				ValueInput<bool> valueInput;
				GS_OnAPConsumed gS_OnAPConsumed4;
				ValueInput<bool> valueInput3;
				switch (num)
				{
				case 7:
					gS_OnAPConsumed6 = gS_OnAPConsumed;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (105143161));
					goto IL_01a7;
				case 5:
					gS_OnAPConsumed5.backTrigger = valueInput4;
					gS_OnAPConsumed2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("监听对方消耗"), (string)("监听对方消耗"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_OnAPConsumed3 = gS_OnAPConsumed2;
						num = 2;
						continue;
					}
					goto IL_0189;
				case 0:
					gS_OnAPConsumed3.listenEnemy = valueInput2;
					gS_OnAPConsumed6 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_OnAPConsumed = gS_OnAPConsumed6;
						num = 7;
						continue;
					}
					goto IL_01a7;
				case 3:
					gS_OnAPConsumed4 = gS_OnAPConsumed5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (113346376));
					goto IL_016d;
				case 6:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_OnAPConsumed4 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("后排可触发"), (string)("后排可触发"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_OnAPConsumed5 = gS_OnAPConsumed4;
						num = 3;
						continue;
					}
					goto IL_016d;
				case 2:
					gS_OnAPConsumed2 = gS_OnAPConsumed3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (141817379));
					goto IL_0189;
				case 4:
					{
						gS_OnAPConsumed.exec = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Ap消耗值"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0189:
					valueInput2 = valueInput;
					gS_OnAPConsumed3 = gS_OnAPConsumed2;
					num = 0;
					continue;
					IL_016d:
					valueInput4 = valueInput3;
					gS_OnAPConsumed5 = gS_OnAPConsumed4;
					num = 5;
					continue;
					IL_01a7:
					flowOutput = flowOutput2;
					gS_OnAPConsumed = gS_OnAPConsumed6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((0x4A4514A7 ^ 1174284995));
			goto IL_0133;
		}

		public override void OnPostGraphStarted(GS_OnAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00de;
			IL_00de:
			num = 5;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 1;
					}
					else
					{
						buffGraph = obj3;
						num = 0;
					}
					continue;
				}
				case 3:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					obj = null;
					goto IL_0125;
				case 2:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)), (((byte)(0))) != 0);
					return;
				case 0:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_0125;
					}
					IL_0125:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x36F391FA ^ 1054707179));
			goto IL_00de;
		}

		public override void OnGraphStoped(GS_OnAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00a8;
			IL_00a8:
			num = 1;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance passiveSkillInstance = default;
			object obj3 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					obj = null;
					goto IL_0103;
				case 5:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)));
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)));
					return;
				case 4:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (passiveSkillInstance != null)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
				{
					VGame.Battle.Model.BuffGraph obj2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj2 == null)
					{
						buffGraph = obj2;
						num = 2;
					}
					else
					{
						buffGraph = obj2;
						num = 0;
					}
					continue;
				}
				case 0:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_0103;
					}
					IL_0103:
					obj3 = obj;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((307120501));
			goto IL_00a8;
		}
	}
}
