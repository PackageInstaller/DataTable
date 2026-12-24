namespace VGame.UniScript.Impl
{
	public class GS_HitCountHandler : AFlowNodeHandler<GS_HitCount>
	{
		public override void RegisterPorts(GS_HitCount self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00c8;
			IL_00c8:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_HitCount gS_HitCount = default;
			FlowOutput flowOutput = default;
			ValueInput<ETriggerTarget> valueInput5 = default;
			GS_HitCount gS_HitCount7 = default;
			GS_HitCount gS_HitCount4 = default;
			ValueInput<bool> valueInput3 = default;
			ValueInput<int> valueInput = default;
			GS_HitCount gS_HitCount2 = default;
			while (true)
			{
				GS_HitCount gS_HitCount5;
				FlowOutput flowOutput2;
				GS_HitCount gS_HitCount6;
				ValueInput<ETriggerTarget> valueInput4;
				GS_HitCount gS_HitCount3;
				ValueInput<bool> valueInput2;
				GS_HitCount gS_HitCount8;
				ValueInput<int> valueInput6;
				switch (num)
				{
				case 2:
					gS_HitCount5 = gS_HitCount;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (0x49C8CDAF ^ 1258497923));
					goto IL_01ee;
				case 8:
					gS_HitCount6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<ETriggerTarget>((string)("事件对象"), (string)("事件对象"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						gS_HitCount7 = gS_HitCount6;
						num = 4;
						continue;
					}
					goto IL_0198;
				case 0:
					gS_HitCount3 = gS_HitCount4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (456469341));
					goto IL_01d0;
				case 7:
					gS_HitCount7.eventTarget = valueInput5;
					gS_HitCount8 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<int>((string)("TriggerTime"), (string)("TriggerTime"));
					if (TraceRt.On)
					{
						valueInput = valueInput6;
						gS_HitCount2 = gS_HitCount8;
						num = 3;
						continue;
					}
					goto IL_01b3;
				case 3:
					gS_HitCount8 = gS_HitCount2;
					valueInput6 = valueInput;
					TraceRt.WO((valueInput6), (511466134));
					goto IL_01b3;
				case 5:
					gS_HitCount4.backTrigger = valueInput3;
					gS_HitCount5 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Trigger"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_HitCount = gS_HitCount5;
						num = 2;
						continue;
					}
					goto IL_01ee;
				case 4:
					gS_HitCount6 = gS_HitCount7;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (297497487));
					goto IL_0198;
				case 1:
					gS_HitCount2.triggerTime = valueInput;
					gS_HitCount3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<bool>((string)("后排可触发"), (string)("后排可触发"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_HitCount4 = gS_HitCount3;
						num = 0;
						continue;
					}
					goto IL_01d0;
				case 6:
					{
						gS_HitCount.trigger = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(ResetExec)), (string)(""));
						return;
					}
					IL_01ee:
					flowOutput = flowOutput2;
					gS_HitCount = gS_HitCount5;
					num = 6;
					continue;
					IL_0198:
					valueInput5 = valueInput4;
					gS_HitCount7 = gS_HitCount6;
					num = 7;
					continue;
					IL_01b3:
					valueInput = valueInput6;
					gS_HitCount2 = gS_HitCount8;
					num = 1;
					continue;
					IL_01d0:
					valueInput3 = valueInput2;
					gS_HitCount4 = gS_HitCount3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((67493392));
			goto IL_00c8;
		}

		private unsafe void ResetExec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0048;
			IL_0048:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			GS_HitCount gS_HitCount = default;
			while (true)
			{
				object obj;
				int num3;
				switch (num)
				{
				case 2:
					obj = ((Flow*)((nint)(&f)))->node as GS_HitCount;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						gS_HitCount = (GS_HitCount)obj;
						num = 0;
						continue;
					}
					goto IL_0096;
				case 0:
					obj = gS_HitCount;
					num3 = TraceRt.WI((num2), (488344713));
					goto IL_0096;
				case 1:
					{
						gS_HitCount.execCount = num2;
						return;
					}
					IL_0096:
					num2 = num3;
					gS_HitCount = (GS_HitCount)obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((384458303));
			goto IL_0048;
		}

		public override void OnPostGraphStarted(GS_HitCount self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00a0;
			IL_00a0:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			GS_HitCount gS_HitCount = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj = default;
			while (true)
			{
				GS_HitCount gS_HitCount2;
				int num3;
				object obj2;
				switch (num)
				{
				case 3:
					gS_HitCount2 = self;
					num3 = ExprUtility.Add((177502872), (-167502873));
					if (TraceRt.On)
					{
						num2 = num3;
						gS_HitCount = gS_HitCount2;
						num = 4;
						continue;
					}
					goto IL_0149;
				case 6:
				{
					gS_HitCount.turnCnt = num2;
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 2;
					}
					else
					{
						buffGraph = obj3;
						num = 8;
					}
					continue;
				}
				case 2:
					obj2 = null;
					goto IL_0170;
				case 4:
					gS_HitCount2 = gS_HitCount;
					num3 = TraceRt.WI((num2), (536759707));
					goto IL_0149;
				case 8:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_0170;
				case 0:
					passiveSkillInstance = (PassiveSkillInstance)obj;
					if (passiveSkillInstance != null)
					{
						num = 5;
						continue;
					}
					goto IL_00fa;
				case 5:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnHitEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00fa;
				case 1:
					{
						((EventDispatcherComponent)(((Entity)(((Node)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnTurnCDEvent)), (((byte)(0))) != 0);
						return;
					}
					IL_0149:
					num2 = num3;
					gS_HitCount = gS_HitCount2;
					num = 6;
					continue;
					IL_00fa:
					num = 1;
					continue;
					IL_0170:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((518079585));
			goto IL_00a0;
		}

		public override void OnGraphStoped(GS_HitCount self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0036;
			IL_0036:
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
				case 1:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					goto IL_00b4;
				case 2:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnHitEvent)));
					goto IL_00b4;
				case 0:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 6;
					}
					else
					{
						buffGraph = obj3;
						num = 5;
					}
					continue;
				}
				case 5:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00dc;
				case 6:
					obj = null;
					goto IL_00dc;
				case 4:
					{
						((EventDispatcherComponent)(((Entity)(((Node)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnTurnCDEvent)));
						return;
					}
					IL_00dc:
					obj2 = obj;
					num = 1;
					continue;
					IL_00b4:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((301402545));
			goto IL_0036;
		}
	}
}
