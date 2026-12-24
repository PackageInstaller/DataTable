namespace VGame.UniScript.Impl
{
	public class GS_OnCharacterOnStageHandler : AFlowNodeHandler<GS_OnCharacterOnStage>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_OnCharacterOnStage self;

			internal Unit <RegisterPorts>b__0()
			{
				return self.currentMain;
			}

			internal int <RegisterPorts>b__1()
			{
				return self.characterId;
			}
		}

		public override void RegisterPorts(GS_OnCharacterOnStage self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_004d;
			IL_004d:
			num = 2;
			goto IL_000b;
			IL_000b:
			GS_OnCharacterOnStage gS_OnCharacterOnStage = default;
			FlowOutput flowOutput = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage3 = default;
			ValueInput<bool> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				GS_OnCharacterOnStage gS_OnCharacterOnStage4;
				FlowOutput flowOutput2;
				GS_OnCharacterOnStage gS_OnCharacterOnStage2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 0:
					gS_OnCharacterOnStage4 = gS_OnCharacterOnStage;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (300983527));
					goto IL_0130;
				case 3:
					gS_OnCharacterOnStage3.ignoreFirstRound = valueInput2;
					gS_OnCharacterOnStage4 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Trigger"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_OnCharacterOnStage = gS_OnCharacterOnStage4;
						num = 0;
						continue;
					}
					goto IL_0130;
				case 4:
					gS_OnCharacterOnStage2 = gS_OnCharacterOnStage3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (515927862));
					goto IL_0114;
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_OnCharacterOnStage2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("IgnoreFirstRound"), (string)("IgnoreFirstRound"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_OnCharacterOnStage3 = gS_OnCharacterOnStage2;
						num = 4;
						continue;
					}
					goto IL_0114;
				case 5:
					{
						gS_OnCharacterOnStage.trigger = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("CurrentMain"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddValueOutput((string)("CharacterId"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_0114:
					valueInput2 = valueInput;
					gS_OnCharacterOnStage3 = gS_OnCharacterOnStage2;
					num = 3;
					continue;
					IL_0130:
					flowOutput = flowOutput2;
					gS_OnCharacterOnStage = gS_OnCharacterOnStage4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((492354106));
			goto IL_004d;
		}

		public override void OnPostGraphStarted(GS_OnCharacterOnStage self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00b5;
			IL_00b5:
			num = 2;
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
				case 0:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)), (((byte)(0))) != 0);
					return;
				case 3:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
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
					goto IL_00d8;
				case 5:
					{
						obj = null;
						goto IL_00d8;
					}
					IL_00d8:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((519093505));
			goto IL_00b5;
		}

		public override void OnGraphStoped(GS_OnCharacterOnStage self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 4;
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
				case 5:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					obj3 = buffGraph.buff.ownerSkill;
					goto IL_00cd;
				case 0:
					obj3 = null;
					goto IL_00cd;
				case 4:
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
						num = 3;
					}
					continue;
				}
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)));
						return;
					}
					IL_00cd:
					obj2 = obj3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((10789407));
			goto IL_0028;
		}
	}
}
