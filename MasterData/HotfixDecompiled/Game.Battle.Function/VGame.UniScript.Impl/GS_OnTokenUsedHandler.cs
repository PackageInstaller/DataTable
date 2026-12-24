namespace VGame.UniScript.Impl
{
	public class GS_OnTokenUsedHandler : AFlowNodeHandler<GS_OnTokenUsed>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_OnTokenUsed self;

			internal Unit <RegisterPorts>b__0()
			{
				return self.lastOwner;
			}

			internal int <RegisterPorts>b__1()
			{
				return self.lastNum;
			}
		}

		public override void RegisterPorts(GS_OnTokenUsed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00c4;
			IL_00c4:
			num = 3;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<ETokenType> valueInput = default;
			GS_OnTokenUsed gS_OnTokenUsed3 = default;
			GS_OnTokenUsed gS_OnTokenUsed5 = default;
			FlowOutput flowOutput4 = default;
			FlowOutput flowOutput = default;
			GS_OnTokenUsed gS_OnTokenUsed = default;
			while (true)
			{
				GS_OnTokenUsed gS_OnTokenUsed6;
				ValueInput<ETokenType> valueInput2;
				GS_OnTokenUsed gS_OnTokenUsed2;
				FlowOutput flowOutput2;
				GS_OnTokenUsed gS_OnTokenUsed4;
				FlowOutput flowOutput3;
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_OnTokenUsed6 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<ETokenType>((string)("Type"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_OnTokenUsed3 = gS_OnTokenUsed6;
						num = 4;
						continue;
					}
					goto IL_016d;
				case 7:
					gS_OnTokenUsed5.enable = flowOutput4;
					gS_OnTokenUsed2 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Disable"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_OnTokenUsed = gS_OnTokenUsed2;
						num = 2;
						continue;
					}
					goto IL_01a7;
				case 5:
					gS_OnTokenUsed4 = gS_OnTokenUsed5;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (414628711));
					goto IL_0189;
				case 4:
					gS_OnTokenUsed6 = gS_OnTokenUsed3;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (510729608));
					goto IL_016d;
				case 1:
					gS_OnTokenUsed3.tokenType = valueInput;
					gS_OnTokenUsed4 = obj.self;
					flowOutput3 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Enable"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						gS_OnTokenUsed5 = gS_OnTokenUsed4;
						num = 5;
						continue;
					}
					goto IL_0189;
				case 2:
					gS_OnTokenUsed2 = gS_OnTokenUsed;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (469576547));
					goto IL_01a7;
				case 0:
					{
						gS_OnTokenUsed.disable = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Owner"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddValueOutput((string)("Num"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_0189:
					flowOutput4 = flowOutput3;
					gS_OnTokenUsed5 = gS_OnTokenUsed4;
					num = 7;
					continue;
					IL_016d:
					valueInput = valueInput2;
					gS_OnTokenUsed3 = gS_OnTokenUsed6;
					num = 1;
					continue;
					IL_01a7:
					flowOutput = flowOutput2;
					gS_OnTokenUsed = gS_OnTokenUsed2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((527751430));
			goto IL_00c4;
		}

		public override void OnPostGraphStarted(GS_OnTokenUsed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 3;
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
				case 5:
					obj = null;
					goto IL_00d8;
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
						num = 0;
					}
					continue;
				}
				case 1:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00d8;
				case 4:
					{
						((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnTokenCommon)), (((byte)(0))) != 0);
						return;
					}
					IL_00d8:
					obj2 = obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((166183227));
			goto IL_0076;
		}

		public override void OnGraphStoped(GS_OnTokenUsed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_009f;
			IL_009f:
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
						num = 0;
					}
					continue;
				}
				case 1:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnTokenCommon)));
					return;
				case 0:
					obj = buffGraph.buff.ownerSkill;
					goto IL_00c7;
				case 3:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					{
						obj = null;
						goto IL_00c7;
					}
					IL_00c7:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((241598961));
			goto IL_009f;
		}
	}
}
