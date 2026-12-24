namespace VGame.UniScript.Impl
{
	public class GS_SkillEffectListenHandler : AFlowNodeHandler<GS_SkillEffectListen>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillEffectListenHandler <>4__this;

			public GS_SkillEffectListen self;

			internal void <RegisterPorts>b__0(Flow f)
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
					((GS_SkillEffectListenHandler)(<>4__this)).OnStart((GS_SkillEffectListen)(self), (f));
					return;
				}
				TraceRt.E0((474246762));
				goto IL_0029;
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((GS_SkillEffectListenHandler)(<>4__this)).OnStop((GS_SkillEffectListen)(self), (f));
					return;
				}
				TraceRt.E0((180601991));
				goto IL_002f;
			}
		}

		public override void RegisterPorts(GS_SkillEffectListen self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00e6;
			IL_00e6:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_SkillEffectListen gS_SkillEffectListen = default;
			FlowOutput flowOutput = default;
			GS_SkillEffectListen gS_SkillEffectListen2 = default;
			ValueInput<BattleSkillType> valueInput = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				GS_SkillEffectListen gS_SkillEffectListen3;
				FlowOutput flowOutput2;
				GS_SkillEffectListen gS_SkillEffectListen4;
				ValueInput<BattleSkillType> valueInput2;
				switch (num)
				{
				case 3:
					gS_SkillEffectListen3 = gS_SkillEffectListen;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (187693561));
					goto IL_012b;
				case 2:
					gS_SkillEffectListen4 = gS_SkillEffectListen2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (1258346));
					goto IL_010f;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_SkillEffectListen4 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<BattleSkillType>((string)("Type"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_SkillEffectListen2 = gS_SkillEffectListen4;
						num = 2;
						continue;
					}
					goto IL_010f;
				case 5:
					gS_SkillEffectListen2.skillType = valueInput;
					gS_SkillEffectListen3 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillEffectListen = gS_SkillEffectListen3;
						num = 3;
						continue;
					}
					goto IL_012b;
				case 0:
					{
						gS_SkillEffectListen.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("Start"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Stop"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_012b:
					flowOutput = flowOutput2;
					gS_SkillEffectListen = gS_SkillEffectListen3;
					num = 0;
					continue;
					IL_010f:
					valueInput = valueInput2;
					gS_SkillEffectListen2 = gS_SkillEffectListen4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((487539702));
			goto IL_00e6;
		}

		private void OnStart(GS_SkillEffectListen self, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0091;
			IL_0091:
			num = 4;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00b4;
				case 0:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (passiveSkillInstance == null)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
				{
					VGame.Battle.Model.BuffGraph obj2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj2 == null)
					{
						buffGraph = obj2;
						num = 5;
					}
					else
					{
						buffGraph = obj2;
						num = 3;
					}
					continue;
				}
				case 5:
					obj = null;
					goto IL_00b4;
				case 2:
					{
						EventDispatcherComponent eventDispatcherComponent = ((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>();
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSkillEffect)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSkillChangeState)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSkillTrigge)), (((byte)(0))) != 0);
						((FlowOutput)(self.output)).Call((f));
						return;
					}
					IL_00b4:
					obj3 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-60272857), (-161848125))));
			goto IL_0091;
		}

		private void OnStop(GS_SkillEffectListen self, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 4;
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
				case 4:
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
						num = 3;
					}
					continue;
				}
				case 0:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance == null)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					obj = null;
					goto IL_00ab;
				case 3:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00ab;
				case 2:
					{
						EventDispatcherComponent eventDispatcherComponent = ((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>();
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSkillEffect)));
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSkillChangeState)));
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSkillTrigge)));
						return;
					}
					IL_00ab:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((491925768));
			goto IL_0080;
		}

		public override void OnGraphStoped(GS_SkillEffectListen self)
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
				((GS_SkillEffectListenHandler)(this)).OnStop((GS_SkillEffectListen)(self), (default));
				return;
			}
			TraceRt.E0((535471001));
			goto IL_0040;
		}
	}
}
