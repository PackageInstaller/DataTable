namespace VGame.UniScript.Impl
{
	public class GS_SceneVictorySettleHandler : AFlowNodeHandler<GS_SceneVictorySettle>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SceneVictorySettle self;

			public GS_SceneVictorySettleHandler <>4__this;

			internal TeamEntity <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0066;
				IL_0066:
				num = 4;
				goto IL_000b;
				IL_000b:
				NumericComponent numericComponent4 = default;
				FP fP6 = default;
				FP fP4 = default;
				TeamEntity teamEntity = default;
				TeamEntity teamEntity2 = default;
				FP fP3 = default;
				NumericComponent numericComponent2 = default;
				FP fP2 = default;
				while (true)
				{
					FP fP10;
					FP fP7;
					FP fP5;
					switch (num)
					{
					case 6:
						fP10 = ((NumericComponent)(numericComponent4)).GetFinalValue((ENumericId)(36));
						goto IL_0176;
					case 3:
					{
						FP fP8 = fP6;
						FP fP9 = fP4;
						if (!(fP8) > (fP9))
						{
							return teamEntity;
						}
						return teamEntity2;
					}
					case 0:
						fP7 = fP3;
						fP5 = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(36));
						goto IL_01a1;
					case 5:
						fP10 = FP.Zero;
						goto IL_0176;
					case 7:
						fP7 = fP3;
						fP5 = FP.Zero;
						goto IL_01a1;
					case 4:
					{
						List<TeamEntity> list = ((BattleScriptComponent)(((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>())).BattleTeamList;
						teamEntity2 = list[0];
						teamEntity = list[ExprUtility.Xor((-2097817526), (-2097817525))];
						NumericComponent numericComponent3 = ((Entity)(teamEntity2)).GetComponent<NumericComponent>();
						if (numericComponent3 == null)
						{
							numericComponent4 = numericComponent3;
							num = 5;
						}
						else
						{
							numericComponent4 = numericComponent3;
							num = 6;
						}
						continue;
					}
					case 1:
						{
							FP fP = fP2;
							NumericComponent numericComponent = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
							if (numericComponent == null)
							{
								numericComponent2 = numericComponent;
								fP3 = fP;
								num = 7;
							}
							else
							{
								numericComponent2 = numericComponent;
								fP3 = fP;
								num = 0;
							}
							continue;
						}
						IL_01a1:
						fP4 = fP5;
						fP6 = fP7;
						num = 3;
						continue;
						IL_0176:
						fP2 = fP10;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((368151958));
				goto IL_0066;
			}

			internal void <RegisterPorts>b__1(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((GS_SceneVictorySettleHandler)(<>4__this)).Exec((flow), (GS_SceneVictorySettle)(self));
					return;
				}
				TraceRt.E0((285482282));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_SceneVictorySettle self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0092;
			IL_0092:
			num = 8;
			goto IL_0008;
			IL_0008:
			GS_SceneVictorySettle gS_SceneVictorySettle2 = default;
			ValueInput<int> valueInput = default;
			GS_SceneVictorySettle gS_SceneVictorySettle4 = default;
			FlowOutput flowOutput2 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueOutput<TeamEntity> valueOutput = default;
			GS_SceneVictorySettle gS_SceneVictorySettle = default;
			GS_SceneVictorySettle gS_SceneVictorySettle6 = default;
			ValueInput<int> valueInput3 = default;
			while (true)
			{
				GS_SceneVictorySettle gS_SceneVictorySettle8;
				ValueInput<int> valueInput4;
				GS_SceneVictorySettle gS_SceneVictorySettle3;
				FlowOutput flowOutput;
				GS_SceneVictorySettle gS_SceneVictorySettle7;
				ValueOutput<TeamEntity> valueOutput2;
				GS_SceneVictorySettle gS_SceneVictorySettle5;
				ValueInput<int> valueInput2;
				switch (num)
				{
				case 0:
					gS_SceneVictorySettle8 = gS_SceneVictorySettle2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (4949173));
					goto IL_01fe;
				case 9:
					gS_SceneVictorySettle3 = gS_SceneVictorySettle4;
					flowOutput = flowOutput2;
					TraceRt.WO((flowOutput), (103932528));
					goto IL_021c;
				case 6:
					gS_SceneVictorySettle4.outputTrue = flowOutput2;
					gS_SceneVictorySettle7 = obj.self;
					valueOutput2 = ((FlowNode)(obj.self)).AddValueOutput((string)("Winner"), (ValueHandler<TeamEntity>)(new ValueHandler<TeamEntity>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput = valueOutput2;
						gS_SceneVictorySettle = gS_SceneVictorySettle7;
						num = 2;
						continue;
					}
					goto IL_023a;
				case 3:
					gS_SceneVictorySettle5 = gS_SceneVictorySettle6;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (ExprUtility.Multiply((1226307195), (-277794200))));
					goto IL_01e2;
				case 7:
					gS_SceneVictorySettle6.passiveSkillId = valueInput3;
					gS_SceneVictorySettle8 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<int>((string)("技能等级"), (string)("技能等级"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_SceneVictorySettle2 = gS_SceneVictorySettle8;
						num = 0;
						continue;
					}
					goto IL_01fe;
				case 2:
					gS_SceneVictorySettle7 = gS_SceneVictorySettle;
					valueOutput2 = valueOutput;
					TraceRt.WO((valueOutput2), (ExprUtility.Add((-1228892493), (1286783421))));
					goto IL_023a;
				case 8:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					obj.<>4__this = this;
					gS_SceneVictorySettle5 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<int>((string)("被动技能ID"), (string)("被动技能ID"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_SceneVictorySettle6 = gS_SceneVictorySettle5;
						num = 3;
						continue;
					}
					goto IL_01e2;
				case 1:
					gS_SceneVictorySettle2.skillLevel = valueInput;
					gS_SceneVictorySettle3 = obj.self;
					flowOutput = ((FlowNode)(obj.self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						gS_SceneVictorySettle4 = gS_SceneVictorySettle3;
						num = 9;
						continue;
					}
					goto IL_021c;
				case 5:
					{
						gS_SceneVictorySettle.winner = valueOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_021c:
					flowOutput2 = flowOutput;
					gS_SceneVictorySettle4 = gS_SceneVictorySettle3;
					num = 6;
					continue;
					IL_01e2:
					valueInput3 = valueInput2;
					gS_SceneVictorySettle6 = gS_SceneVictorySettle5;
					num = 7;
					continue;
					IL_01fe:
					valueInput = valueInput4;
					gS_SceneVictorySettle2 = gS_SceneVictorySettle8;
					num = 1;
					continue;
					IL_023a:
					valueOutput = valueOutput2;
					gS_SceneVictorySettle = gS_SceneVictorySettle7;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((297190066));
			goto IL_0092;
		}

		private void Exec(Flow flow, GS_SceneVictorySettle self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_0054;
			IL_0054:
			num = 8;
			goto IL_000c;
			IL_000c:
			FP fP3 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			NumericComponent numericComponent3 = default;
			TeamEntity teamEntity2 = default;
			TeamEntity teamEntity4 = default;
			TeamEntity teamEntity = default;
			TeamEntity teamEntity3 = default;
			FP fP8 = default;
			FP fP10 = default;
			NumericComponent numericComponent2 = default;
			FP fP2 = default;
			while (true)
			{
				FP fP5;
				FP fP6;
				FP fP4;
				switch (num)
				{
				case 1:
					fP5 = fP3;
					fP6 = FP.Zero;
					goto IL_035d;
				case 5:
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 6;
						continue;
					}
					goto IL_0287;
				case 14:
					fP4 = ((NumericComponent)(numericComponent3)).GetFinalValue((ENumericId)(36));
					goto IL_032f;
				case 12:
					num = ((((ValueInput<int>)(self.passiveSkillId)).value == 0) ? 7 : 5);
					continue;
				case 6:
				{
					Entity entity = teamEntity2;
					((PassiveSkillMgrComponent)(((Entity)(((Entity)(entity)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).AddPassiveByID((Entity)(entity), (((ValueInput<int>)(self.passiveSkillId)).value), (((ValueInput<int>)(self.skillLevel)).value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (PassiveSkillInstance)(buffGraph.buff.ownerSkill));
					goto IL_0287;
				}
				case 8:
				{
					List<TeamEntity> list = ((BattleScriptComponent)(((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>())).BattleTeamList;
					teamEntity4 = list[0];
					teamEntity = list[1];
					NumericComponent numericComponent4 = ((Entity)(teamEntity4)).GetComponent<NumericComponent>();
					if (numericComponent4 == null)
					{
						numericComponent3 = numericComponent4;
						num = 3;
					}
					else
					{
						numericComponent3 = numericComponent4;
						num = 14;
					}
					continue;
				}
				case 9:
					teamEntity2 = teamEntity3;
					if (((BattleScriptComponent)(((Entity)(((Node)(self)).GraphAgent<Entity>())).GetBattleScriptComponent())).BInit)
					{
						num = 4;
						continue;
					}
					goto IL_00a3;
				case 4:
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity2)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireLogicAndViewEvent((new Evt_RoundScoreEvent
					{
						team = teamEntity2,
						TeamId = ((TeamEntity)(teamEntity2)).TeamId,
						isWinner = ((byte)(1) != 0),
						roundScoreChangeType = (EScenePassiveUIType)(0)
					}));
					goto IL_00a3;
				case 2:
				{
					FP fP7 = fP8;
					FP fP9 = fP10;
					teamEntity3 = ((fP7) > (fP9) ? teamEntity4 : teamEntity);
					num = 9;
					continue;
				}
				case 13:
					((FlowOutput)(self.outputTrue)).Call((flow));
					return;
				case 0:
					fP5 = fP3;
					fP6 = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(36));
					goto IL_035d;
				case 3:
					fP4 = FP.Zero;
					goto IL_032f;
				case 11:
				{
					FP fP = fP2;
					NumericComponent numericComponent = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					if (numericComponent == null)
					{
						numericComponent2 = numericComponent;
						fP3 = fP;
						num = 1;
					}
					else
					{
						numericComponent2 = numericComponent;
						fP3 = fP;
						num = 0;
					}
					continue;
				}
				case 7:
					{
						((FlowOutput)(self.outputTrue)).Call((flow));
						return;
					}
					IL_0287:
					num = 13;
					continue;
					IL_032f:
					fP2 = fP4;
					num = 11;
					continue;
					IL_00a3:
					num = 12;
					continue;
					IL_035d:
					fP10 = fP6;
					fP8 = fP5;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1374287911), (-1098117443))));
			goto IL_0054;
		}
	}
}
