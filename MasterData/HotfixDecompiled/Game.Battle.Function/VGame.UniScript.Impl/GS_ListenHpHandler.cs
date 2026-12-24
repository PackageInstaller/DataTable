namespace VGame.UniScript.Impl
{
	public class GS_ListenHpHandler : AFlowNodeHandler<GS_ListenHp>
	{
		public override void RegisterPorts(GS_ListenHp self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			GS_ListenHp gS_ListenHp = default;
			while (true)
			{
				GS_ListenHp gS_ListenHp2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					gS_ListenHp2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ListenHp = gS_ListenHp2;
						num = 1;
						continue;
					}
					goto IL_0088;
				case 1:
					gS_ListenHp2 = gS_ListenHp;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (166483622));
					goto IL_0088;
				case 3:
					{
						gS_ListenHp.output = flowOutput;
						return;
					}
					IL_0088:
					flowOutput = flowOutput2;
					gS_ListenHp = gS_ListenHp2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((314937958));
			goto IL_0020;
		}

		public override void OnPostGraphStarted(GS_ListenHp self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00ac;
			IL_00ac:
			num = 3;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00de;
				case 3:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 0;
					}
					else
					{
						buffGraph = obj3;
						num = 2;
					}
					continue;
				}
				case 5:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					{
						obj = null;
						goto IL_00de;
					}
					IL_00de:
					obj2 = obj;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((517917401));
			goto IL_00ac;
		}

		public override void OnGraphStoped(GS_ListenHp self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0090;
			IL_0090:
			num = 3;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = null;
					goto IL_00d3;
				case 2:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00d3;
				case 4:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)));
					return;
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
						num = 2;
					}
					continue;
				}
				case 0:
					{
						passiveSkillInstance = (PassiveSkillInstance)obj;
						if (passiveSkillInstance != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00d3:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((427374683));
			goto IL_0090;
		}
	}
}
