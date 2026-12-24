namespace VGame.UniScript.Impl
{
	public class GS_ComboCountHandler : AFlowNodeHandler<GS_ComboCount>
	{
		public override void RegisterPorts(GS_ComboCount self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00a1;
			IL_00a1:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_ComboCount gS_ComboCount7 = default;
			ValueInput<bool> valueInput5 = default;
			GS_ComboCount gS_ComboCount5 = default;
			ValueInput<int> valueInput3 = default;
			GS_ComboCount gS_ComboCount3 = default;
			ValueInput<ETriggerTarget> valueInput2 = default;
			FlowOutput flowOutput = default;
			GS_ComboCount gS_ComboCount = default;
			while (true)
			{
				GS_ComboCount gS_ComboCount6;
				ValueInput<bool> valueInput4;
				GS_ComboCount gS_ComboCount8;
				ValueInput<int> valueInput6;
				GS_ComboCount gS_ComboCount2;
				ValueInput<ETriggerTarget> valueInput;
				GS_ComboCount gS_ComboCount4;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 6:
					gS_ComboCount6 = gS_ComboCount7;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (478609652));
					goto IL_01d9;
				case 3:
					gS_ComboCount8 = gS_ComboCount5;
					valueInput6 = valueInput3;
					TraceRt.WO((valueInput6), (113572007));
					goto IL_01bc;
				case 9:
					gS_ComboCount3.eventTarget = valueInput2;
					gS_ComboCount8 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<int>((string)("TriggerTime"), (string)("TriggerTime"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput6;
						gS_ComboCount5 = gS_ComboCount8;
						num = 3;
						continue;
					}
					goto IL_01bc;
				case 8:
					gS_ComboCount2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<ETriggerTarget>((string)("事件对象"), (string)("事件对象"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_ComboCount3 = gS_ComboCount2;
						num = 0;
						continue;
					}
					goto IL_01a1;
				case 5:
					gS_ComboCount7.backTrigger = valueInput5;
					gS_ComboCount4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Trigger"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ComboCount = gS_ComboCount4;
						num = 4;
						continue;
					}
					goto IL_01f7;
				case 1:
					gS_ComboCount5.triggerTime = valueInput3;
					gS_ComboCount6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<bool>((string)("后排可触发"), (string)("后排可触发"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						gS_ComboCount7 = gS_ComboCount6;
						num = 6;
						continue;
					}
					goto IL_01d9;
				case 4:
					gS_ComboCount4 = gS_ComboCount;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (158368509));
					goto IL_01f7;
				case 0:
					gS_ComboCount2 = gS_ComboCount3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (254131994));
					goto IL_01a1;
				case 2:
					{
						gS_ComboCount.trigger = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(ResetExec)), (string)(""));
						return;
					}
					IL_01bc:
					valueInput3 = valueInput6;
					gS_ComboCount5 = gS_ComboCount8;
					num = 1;
					continue;
					IL_01f7:
					flowOutput = flowOutput2;
					gS_ComboCount = gS_ComboCount4;
					num = 2;
					continue;
					IL_01a1:
					valueInput2 = valueInput;
					gS_ComboCount3 = gS_ComboCount2;
					num = 9;
					continue;
					IL_01d9:
					valueInput5 = valueInput4;
					gS_ComboCount7 = gS_ComboCount6;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((341561870));
			goto IL_00a1;
		}

		private unsafe void ResetExec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			GS_ComboCount gS_ComboCount = default;
			while (true)
			{
				object obj;
				int num3;
				switch (num)
				{
				case 1:
					obj = ((Flow*)((nint)(&f)))->node as GS_ComboCount;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						gS_ComboCount = (GS_ComboCount)obj;
						num = 2;
						continue;
					}
					goto IL_009f;
				case 2:
					obj = gS_ComboCount;
					num3 = TraceRt.WI((num2), (501455678));
					goto IL_009f;
				case 3:
					{
						gS_ComboCount.execCount = num2;
						return;
					}
					IL_009f:
					num2 = num3;
					gS_ComboCount = (GS_ComboCount)obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((29257128));
			goto IL_0023;
		}

		public override void OnPostGraphStarted(GS_ComboCount self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00a4;
			IL_00a4:
			num = 7;
			goto IL_000b;
			IL_000b:
			GS_ComboCount gS_ComboCount2 = default;
			int num3 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				GS_ComboCount gS_ComboCount;
				int num2;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_014c;
				case 0:
				{
					gS_ComboCount2.turnCnt = num3;
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 1;
					}
					else
					{
						buffGraph = obj3;
						num = 5;
					}
					continue;
				}
				case 3:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 4;
						continue;
					}
					goto IL_0073;
				case 7:
					gS_ComboCount = self;
					num2 = 9999999;
					if (TraceRt.On)
					{
						num3 = num2;
						gS_ComboCount2 = gS_ComboCount;
						num = 8;
						continue;
					}
					goto IL_0125;
				case 5:
					obj = buffGraph.buff.ownerSkill;
					goto IL_014c;
				case 8:
					gS_ComboCount = gS_ComboCount2;
					num2 = TraceRt.WI((num3), (280291421));
					goto IL_0125;
				case 4:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)), (((byte)(0))) != 0);
					goto IL_0073;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(((Node)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnTurnCDEvent)), (((byte)(0))) != 0);
						return;
					}
					IL_0125:
					num3 = num2;
					gS_ComboCount2 = gS_ComboCount;
					num = 0;
					continue;
					IL_014c:
					obj2 = obj;
					num = 3;
					continue;
					IL_0073:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((482295793));
			goto IL_00a4;
		}

		public override void OnGraphStoped(GS_ComboCount self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 3;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 4:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					goto IL_0033;
				case 1:
					obj3 = buffGraph.buff.ownerSkill;
					goto IL_00d6;
				case 0:
					obj3 = null;
					goto IL_00d6;
				case 3:
				{
					VGame.Battle.Model.BuffGraph obj = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj == null)
					{
						buffGraph = obj;
						num = 0;
					}
					else
					{
						buffGraph = obj;
						num = 1;
					}
					continue;
				}
				case 2:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)));
					goto IL_0033;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(((Node)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnTurnCDEvent)));
						return;
					}
					IL_0033:
					num = 5;
					continue;
					IL_00d6:
					obj2 = obj3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((63463427));
			goto IL_0053;
		}
	}
}
