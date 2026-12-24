namespace VGame.UniScript.Impl
{
	public class GS_TacticStopHandler : AFlowNodeHandler<GS_TacticStop>
	{
		public override void RegisterPorts(GS_TacticStop self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_008e;
			IL_008e:
			num = 2;
			goto IL_0008;
			IL_0008:
			ValueInput<bool> valueInput2 = default;
			GS_TacticStop gS_TacticStop3 = default;
			GS_TacticStop gS_TacticStop = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_TacticStop gS_TacticStop2;
				ValueInput<bool> valueInput;
				GS_TacticStop gS_TacticStop4;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					gS_TacticStop2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<bool>((string)("DestroyOnEnd"), (string)("DestroyOnEnd"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_TacticStop3 = gS_TacticStop2;
						num = 1;
						continue;
					}
					goto IL_00e6;
				case 4:
					gS_TacticStop4 = gS_TacticStop;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (387779830));
					goto IL_0101;
				case 0:
					gS_TacticStop3.destroyOnEnd = valueInput2;
					gS_TacticStop4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("End"), (string)("end"));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_TacticStop = gS_TacticStop4;
						num = 4;
						continue;
					}
					goto IL_0101;
				case 1:
					gS_TacticStop2 = gS_TacticStop3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (413365348));
					goto IL_00e6;
				case 3:
					{
						gS_TacticStop.end = flowOutput;
						return;
					}
					IL_00e6:
					valueInput2 = valueInput;
					gS_TacticStop3 = gS_TacticStop2;
					num = 0;
					continue;
					IL_0101:
					flowOutput = flowOutput2;
					gS_TacticStop = gS_TacticStop4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((481088580));
			goto IL_008e;
		}

		public override void OnPostGraphStarted(GS_TacticStop self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00c0;
			IL_00c0:
			num = 1;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			object obj2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 3:
					entity = (Entity)obj2;
					if (entity != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					obj3 = buffGraph.buff.ownerSkill;
					goto IL_0116;
				case 5:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePointEvent)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PSkillUnInitEvent>)(new Action<Evt_PSkillUnInitEvent>(self.OnPSkillUnInit)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
					obj3 = null;
					goto IL_0116;
				case 1:
					{
						VGame.Battle.Model.BuffGraph obj = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
						if (obj == null)
						{
							buffGraph = obj;
							num = 4;
						}
						else
						{
							buffGraph = obj;
							num = 0;
						}
						continue;
					}
					IL_0116:
					obj2 = obj3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((77233565));
			goto IL_00c0;
		}

		public override void OnGraphStoped(GS_TacticStop self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_005f;
			IL_005f:
			num = 2;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			Entity entity = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_010c;
				case 2:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 3;
					}
					else
					{
						buffGraph = obj3;
						num = 1;
					}
					continue;
				}
				case 3:
					obj2 = null;
					goto IL_010c;
				case 4:
					entity = (Entity)obj;
					if (entity != null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePointEvent)));
						((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PSkillUnInitEvent>)(new Action<Evt_PSkillUnInitEvent>(self.OnPSkillUnInit)));
						return;
					}
					IL_010c:
					obj = obj2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1765579570), (-1729920725))));
			goto IL_005f;
		}
	}
}
