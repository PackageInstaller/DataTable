namespace VGame.UniScript.Impl
{
	public class GS_StatAPConsumedHandler : AFlowNodeHandler<GS_StatAPConsumed>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_StatAPConsumed self;

			internal FP <RegisterPorts>b__0()
			{
				return self.tempAp;
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 0;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				GS_StatAPConsumed gS_StatAPConsumed = default;
				while (true)
				{
					GS_StatAPConsumed gS_StatAPConsumed2;
					FP fP2;
					switch (num)
					{
					case 0:
						gS_StatAPConsumed2 = self;
						fP2 = FP.Zero;
						if (TraceRt.On)
						{
							fP = fP2;
							gS_StatAPConsumed = gS_StatAPConsumed2;
							num = 3;
							continue;
						}
						goto IL_0088;
					case 3:
						gS_StatAPConsumed2 = gS_StatAPConsumed;
						fP2 = __TraceHelpers.W_FP((fP), (343916953));
						goto IL_0088;
					case 1:
						{
							gS_StatAPConsumed.tempAp = fP;
							return;
						}
						IL_0088:
						fP = fP2;
						gS_StatAPConsumed = gS_StatAPConsumed2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((171686374));
				goto IL_0040;
			}

			internal void <RegisterPorts>b__2(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_004e;
				IL_004e:
				num = 3;
				goto IL_0008;
				IL_0008:
				GS_StatAPConsumed gS_StatAPConsumed = default;
				FP fP = default;
				while (true)
				{
					GS_StatAPConsumed gS_StatAPConsumed2;
					FP fP2;
					switch (num)
					{
					case 2:
						gS_StatAPConsumed2 = gS_StatAPConsumed;
						fP2 = __TraceHelpers.W_FP((fP), (45286672));
						goto IL_0082;
					case 3:
						gS_StatAPConsumed2 = self;
						fP2 = FP.Zero;
						if (TraceRt.On)
						{
							fP = fP2;
							gS_StatAPConsumed = gS_StatAPConsumed2;
							num = 2;
							continue;
						}
						goto IL_0082;
					case 1:
						{
							gS_StatAPConsumed.tempAp = fP;
							return;
						}
						IL_0082:
						fP = fP2;
						gS_StatAPConsumed = gS_StatAPConsumed2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((121037857));
				goto IL_004e;
			}
		}

		public override void RegisterPorts(GS_StatAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0116;
			IL_0116:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_StatAPConsumed gS_StatAPConsumed = default;
			FlowOutput flowOutput = default;
			GS_StatAPConsumed gS_StatAPConsumed6 = default;
			ValueInput<bool> valueInput4 = default;
			<>c__DisplayClass0_0 obj = default;
			GS_StatAPConsumed gS_StatAPConsumed3 = default;
			ValueInput<bool> valueInput2 = default;
			while (true)
			{
				GS_StatAPConsumed gS_StatAPConsumed4;
				FlowOutput flowOutput2;
				GS_StatAPConsumed gS_StatAPConsumed5;
				ValueInput<bool> valueInput3;
				GS_StatAPConsumed gS_StatAPConsumed2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 6:
					gS_StatAPConsumed4 = gS_StatAPConsumed;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (413892696));
					goto IL_01a4;
				case 1:
					gS_StatAPConsumed6.listenEnemy = valueInput4;
					gS_StatAPConsumed4 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_StatAPConsumed = gS_StatAPConsumed4;
						num = 6;
						continue;
					}
					goto IL_01a4;
				case 0:
					gS_StatAPConsumed5 = gS_StatAPConsumed6;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (186604260));
					goto IL_0186;
				case 5:
					gS_StatAPConsumed3.backTrigger = valueInput2;
					gS_StatAPConsumed5 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("监听对方消耗"), (string)("监听对方消耗"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_StatAPConsumed6 = gS_StatAPConsumed5;
						num = 0;
						continue;
					}
					goto IL_0186;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_StatAPConsumed2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("后排可触发"), (string)("后排可触发"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_StatAPConsumed3 = gS_StatAPConsumed2;
						num = 2;
						continue;
					}
					goto IL_016a;
				case 2:
					gS_StatAPConsumed2 = gS_StatAPConsumed3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (166590583));
					goto IL_016a;
				case 3:
					{
						gS_StatAPConsumed.exec = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Ap消耗值"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("ReStart"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Stop"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_01a4:
					flowOutput = flowOutput2;
					gS_StatAPConsumed = gS_StatAPConsumed4;
					num = 3;
					continue;
					IL_016a:
					valueInput2 = valueInput;
					gS_StatAPConsumed3 = gS_StatAPConsumed2;
					num = 5;
					continue;
					IL_0186:
					valueInput4 = valueInput3;
					gS_StatAPConsumed6 = gS_StatAPConsumed5;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((96857422));
			goto IL_0116;
		}

		public override void OnPostGraphStarted(GS_StatAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00f1;
			IL_00f1:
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
				case 3:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)), (((byte)(0))) != 0);
					return;
				case 4:
					obj = null;
					goto IL_011f;
				case 1:
				{
					VGame.Battle.Model.BuffGraph obj2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj2 == null)
					{
						buffGraph = obj2;
						num = 4;
					}
					else
					{
						buffGraph = obj2;
						num = 5;
					}
					continue;
				}
				case 5:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_011f;
					}
					IL_011f:
					obj3 = obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((120158373));
			goto IL_00f1;
		}

		public override void OnGraphStoped(GS_StatAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0081;
			IL_0081:
			num = 1;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)));
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)));
					return;
				case 4:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					obj3 = null;
					goto IL_00ee;
				case 5:
					obj3 = buffGraph.buff.ownerSkill;
					goto IL_00ee;
				case 1:
					{
						VGame.Battle.Model.BuffGraph obj = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
						if (obj == null)
						{
							buffGraph = obj;
							num = 3;
						}
						else
						{
							buffGraph = obj;
							num = 5;
						}
						continue;
					}
					IL_00ee:
					obj2 = obj3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((226355863));
			goto IL_0081;
		}
	}
}
