namespace VGame.UniScript.Impl
{
	public class GS_SendRoundScoreEventHandler : AFlowNodeHandler<GS_SendRoundScoreEvent>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SendRoundScoreEvent self;

			internal unsafe void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 7;
					goto IL_000c;
				}
				goto IL_01ba;
				IL_01ba:
				num = 5;
				goto IL_000c;
				IL_000c:
				BattleScriptComponent battleScriptComponent = default;
				ValueInput<Entity> valueInput = default;
				TeamEntity teamEntity = default;
				object obj2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 5:
						battleScriptComponent = ((Entity)(((Node)(self)).GraphAgent<Entity>())).GetBattleScriptComponent();
						num = ((!((BattleScriptComponent)(battleScriptComponent)).BInit) ? 8 : 0);
						continue;
					case 9:
						obj = ((Entity)(((ValueInput<Entity>)(valueInput)).value)).GetRelativeEntity((((byte)(1))) != 0, ((((ValueInput<bool>)(self.IsEnemy)).value ? ((byte)1) : ((byte)0))) != 0);
						goto IL_022a;
					case 6:
						teamEntity = obj2 as TeamEntity;
						if (teamEntity != null)
						{
							num = 1;
							continue;
						}
						goto IL_0040;
					case 4:
						((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireLogicAndViewEvent((new Evt_RoundScoreEvent
						{
							team = teamEntity,
							TeamId = ((TeamEntity)(teamEntity)).TeamId,
							isWinner = ((ValueInput<bool>)(self.IsWinner)).value,
							roundScoreChangeType = ((BattleScriptComponent)(battleScriptComponent)).curRoundFeatureType
						}));
						goto IL_0040;
					case 1:
					{
						PassiveSkillInstance ownerSkill = (((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph).buff.ownerSkill;
						if (((BattleScriptComponent)(battleScriptComponent)).IsCurRoundSceneFeature((PassiveSkillInstance)(ownerSkill)))
						{
							num = 4;
							continue;
						}
						goto IL_0040;
					}
					case 3:
						obj = null;
						goto IL_022a;
					case 0:
					{
						ValueInput<Entity> target = self.Target;
						if (target == null)
						{
							valueInput = target;
							num = 3;
						}
						else
						{
							valueInput = target;
							num = 9;
						}
						continue;
					}
					case 8:
						((FlowOutput)(self.Output)).Call((flow));
						return;
					case 2:
						{
							((FlowOutput)(self.Output)).Call((flow));
							return;
						}
						IL_0040:
						num = 2;
						continue;
						IL_022a:
						obj2 = obj;
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((411129764));
				goto IL_01ba;
			}
		}

		public override void RegisterPorts(GS_SendRoundScoreEvent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0109;
			IL_0109:
			num = 0;
			goto IL_000b;
			IL_000b:
			GS_SendRoundScoreEvent gS_SendRoundScoreEvent7 = default;
			ValueInput<bool> valueInput5 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			GS_SendRoundScoreEvent gS_SendRoundScoreEvent = default;
			GS_SendRoundScoreEvent gS_SendRoundScoreEvent3 = default;
			ValueInput<bool> valueInput2 = default;
			ValueInput<Entity> valueInput3 = default;
			GS_SendRoundScoreEvent gS_SendRoundScoreEvent4 = default;
			while (true)
			{
				GS_SendRoundScoreEvent gS_SendRoundScoreEvent5;
				FlowOutput flowOutput2;
				GS_SendRoundScoreEvent gS_SendRoundScoreEvent8;
				ValueInput<bool> valueInput6;
				GS_SendRoundScoreEvent gS_SendRoundScoreEvent6;
				ValueInput<Entity> valueInput4;
				GS_SendRoundScoreEvent gS_SendRoundScoreEvent2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 5:
					gS_SendRoundScoreEvent7.IsWinner = valueInput5;
					gS_SendRoundScoreEvent5 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SendRoundScoreEvent = gS_SendRoundScoreEvent5;
						num = 8;
						continue;
					}
					goto IL_021b;
				case 8:
					gS_SendRoundScoreEvent5 = gS_SendRoundScoreEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (0x2DC52103 ^ 811881827));
					goto IL_021b;
				case 1:
					gS_SendRoundScoreEvent8 = gS_SendRoundScoreEvent7;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (ExprUtility.Add((-185025050), (667725143))));
					goto IL_01fd;
				case 4:
					gS_SendRoundScoreEvent3.IsEnemy = valueInput2;
					gS_SendRoundScoreEvent8 = obj.self;
					valueInput6 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("IsWinner"), (string)(""));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						gS_SendRoundScoreEvent7 = gS_SendRoundScoreEvent8;
						num = 1;
						continue;
					}
					goto IL_01fd;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_SendRoundScoreEvent6 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<Entity>((string)("Target"), (string)(""));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_SendRoundScoreEvent4 = gS_SendRoundScoreEvent6;
						num = 7;
						continue;
					}
					goto IL_01c3;
				case 7:
					gS_SendRoundScoreEvent6 = gS_SendRoundScoreEvent4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (389528552));
					goto IL_01c3;
				case 3:
					gS_SendRoundScoreEvent4.Target = valueInput3;
					gS_SendRoundScoreEvent2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("IsEnemy"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SendRoundScoreEvent3 = gS_SendRoundScoreEvent2;
						num = 6;
						continue;
					}
					goto IL_01df;
				case 6:
					gS_SendRoundScoreEvent2 = gS_SendRoundScoreEvent3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (267329840));
					goto IL_01df;
				case 9:
					{
						gS_SendRoundScoreEvent.Output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_01df:
					valueInput2 = valueInput;
					gS_SendRoundScoreEvent3 = gS_SendRoundScoreEvent2;
					num = 4;
					continue;
					IL_01c3:
					valueInput3 = valueInput4;
					gS_SendRoundScoreEvent4 = gS_SendRoundScoreEvent6;
					num = 3;
					continue;
					IL_021b:
					flowOutput = flowOutput2;
					gS_SendRoundScoreEvent = gS_SendRoundScoreEvent5;
					num = 9;
					continue;
					IL_01fd:
					valueInput5 = valueInput6;
					gS_SendRoundScoreEvent7 = gS_SendRoundScoreEvent8;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((300531626));
			goto IL_0109;
		}
	}
}
