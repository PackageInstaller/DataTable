namespace VGame.UniScript.Impl
{
	public class GS_ListenIsSupportHandler : AFlowNodeHandler<GS_ListenIsSupport>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_ListenIsSupport self;

			internal bool <RegisterPorts>b__0()
			{
				return self.isSupport;
			}
		}

		public override void RegisterPorts(GS_ListenIsSupport self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_01bd;
			IL_01bd:
			num = 0;
			goto IL_000b;
			IL_000b:
			GS_ListenIsSupport gS_ListenIsSupport4 = default;
			FlowOutput flowOutput3 = default;
			GS_ListenIsSupport gS_ListenIsSupport6 = default;
			FlowOutput flowOutput5 = default;
			GS_ListenIsSupport gS_ListenIsSupport = default;
			FlowOutput flowOutput = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<ETriggerTarget> valueInput = default;
			GS_ListenIsSupport gS_ListenIsSupport2 = default;
			while (true)
			{
				GS_ListenIsSupport gS_ListenIsSupport3;
				FlowOutput flowOutput2;
				GS_ListenIsSupport gS_ListenIsSupport5;
				FlowOutput flowOutput4;
				GS_ListenIsSupport gS_ListenIsSupport8;
				FlowOutput flowOutput6;
				GS_ListenIsSupport gS_ListenIsSupport7;
				ValueInput<ETriggerTarget> valueInput2;
				switch (num)
				{
				case 5:
					gS_ListenIsSupport3 = gS_ListenIsSupport4;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (55650872));
					goto IL_01f1;
				case 7:
					gS_ListenIsSupport5 = gS_ListenIsSupport6;
					flowOutput4 = flowOutput5;
					TraceRt.WO((flowOutput4), (21693580));
					goto IL_020f;
				case 4:
					gS_ListenIsSupport8 = gS_ListenIsSupport;
					flowOutput6 = flowOutput;
					TraceRt.WO((flowOutput6), (1687612591 ^ 0x759A4F83));
					goto IL_022d;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_ListenIsSupport7 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<ETriggerTarget>((string)("事件对象"), (string)("事件对象"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_ListenIsSupport2 = gS_ListenIsSupport7;
						num = 2;
						continue;
					}
					goto IL_01d5;
				case 8:
					gS_ListenIsSupport4.outTrue = flowOutput3;
					gS_ListenIsSupport5 = obj.self;
					flowOutput4 = ((FlowNode)(obj.self)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput5 = flowOutput4;
						gS_ListenIsSupport6 = gS_ListenIsSupport5;
						num = 7;
						continue;
					}
					goto IL_020f;
				case 6:
					gS_ListenIsSupport6.outFalse = flowOutput5;
					gS_ListenIsSupport8 = obj.self;
					flowOutput6 = ((FlowNode)(obj.self)).AddFlowOutput((string)("UpdateValue"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput6;
						gS_ListenIsSupport = gS_ListenIsSupport8;
						num = 4;
						continue;
					}
					goto IL_022d;
				case 2:
					gS_ListenIsSupport7 = gS_ListenIsSupport2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (58674692));
					goto IL_01d5;
				case 9:
					gS_ListenIsSupport2.eventTarget = valueInput;
					gS_ListenIsSupport3 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_ListenIsSupport4 = gS_ListenIsSupport3;
						num = 5;
						continue;
					}
					goto IL_01f1;
				case 3:
					{
						gS_ListenIsSupport.updateValue = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Value"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_020f:
					flowOutput5 = flowOutput4;
					gS_ListenIsSupport6 = gS_ListenIsSupport5;
					num = 6;
					continue;
					IL_01f1:
					flowOutput3 = flowOutput2;
					gS_ListenIsSupport4 = gS_ListenIsSupport3;
					num = 8;
					continue;
					IL_01d5:
					valueInput = valueInput2;
					gS_ListenIsSupport2 = gS_ListenIsSupport7;
					num = 9;
					continue;
					IL_022d:
					flowOutput = flowOutput6;
					gS_ListenIsSupport = gS_ListenIsSupport8;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-830342167), (1110559981))));
			goto IL_01bd;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 3;
			goto IL_0008;
			IL_0008:
			GS_ListenIsSupport gS_ListenIsSupport = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((FlowOutput)(gS_ListenIsSupport.outTrue)).Call((f));
					return;
				case 3:
					gS_ListenIsSupport = ((Flow*)((nint)(&f)))->node as GS_ListenIsSupport;
					num = (gS_ListenIsSupport.isSupport ? 0 : 1);
					continue;
				case 1:
					((FlowOutput)(gS_ListenIsSupport.outFalse)).Call((f));
					return;
				}
				break;
			}
			TraceRt.E0((3675676));
			goto IL_0039;
		}

		public override void OnPostGraphStarted(GS_ListenIsSupport self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_009b;
			IL_009b:
			num = 5;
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
				case 1:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)), (((byte)(0))) != 0);
					return;
				case 0:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (passiveSkillInstance != null)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					obj = null;
					goto IL_00ea;
				case 5:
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
						num = 2;
					}
					continue;
				}
				case 2:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_00ea;
					}
					IL_00ea:
					obj3 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((966988619), (-2142953117))));
			goto IL_009b;
		}

		public override void OnGraphStoped(GS_ListenIsSupport self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 1;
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
				case 5:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)));
					return;
				case 4:
					obj = null;
					goto IL_00c4;
				case 1:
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
						num = 0;
					}
					continue;
				}
				case 2:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_00c4;
					}
					IL_00c4:
					obj2 = obj;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((319795773));
			goto IL_005c;
		}
	}
}
