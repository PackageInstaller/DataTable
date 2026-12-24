namespace VGame.UniScript.Impl
{
	public class GS_SceneTeamVictoryHandler : AFlowNodeHandler<GS_SceneTeamVictory>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SceneTeamVictoryHandler <>4__this;

			public GS_SceneTeamVictory self;

			internal void <RegisterPorts>b__0(Flow flow)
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
					((GS_SceneTeamVictoryHandler)(<>4__this)).Exec((flow), (GS_SceneTeamVictory)(self));
					return;
				}
				TraceRt.E0((535547010));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_SceneTeamVictory self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0187;
			IL_0187:
			num = 0;
			goto IL_0008;
			IL_0008:
			GS_SceneTeamVictory gS_SceneTeamVictory3 = default;
			ValueInput<int> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<int> valueInput4 = default;
			GS_SceneTeamVictory gS_SceneTeamVictory5 = default;
			GS_SceneTeamVictory gS_SceneTeamVictory6 = default;
			ValueInput<IUniAgent> valueInput5 = default;
			FlowOutput flowOutput = default;
			GS_SceneTeamVictory gS_SceneTeamVictory = default;
			while (true)
			{
				GS_SceneTeamVictory gS_SceneTeamVictory4;
				ValueInput<int> valueInput3;
				GS_SceneTeamVictory gS_SceneTeamVictory7;
				ValueInput<IUniAgent> valueInput6;
				GS_SceneTeamVictory gS_SceneTeamVictory8;
				FlowOutput flowOutput2;
				GS_SceneTeamVictory gS_SceneTeamVictory2;
				ValueInput<int> valueInput;
				switch (num)
				{
				case 6:
					gS_SceneTeamVictory3.passiveSkillId = valueInput2;
					gS_SceneTeamVictory4 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<int>((string)("技能等级"), (string)("技能等级"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_SceneTeamVictory5 = gS_SceneTeamVictory4;
						num = 8;
						continue;
					}
					goto IL_021c;
				case 7:
					gS_SceneTeamVictory7 = gS_SceneTeamVictory6;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (ExprUtility.Add((526503159), (-331225571))));
					goto IL_01e2;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_SceneTeamVictory7 = obj.self;
					valueInput6 = ((FlowNode)(obj.self)).AddValueInput<IUniAgent>((string)("Winner"), (string)("Winner"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						gS_SceneTeamVictory6 = gS_SceneTeamVictory7;
						num = 7;
						continue;
					}
					goto IL_01e2;
				case 9:
					gS_SceneTeamVictory5.skillLevel = valueInput4;
					gS_SceneTeamVictory8 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SceneTeamVictory = gS_SceneTeamVictory8;
						num = 2;
						continue;
					}
					goto IL_023a;
				case 2:
					gS_SceneTeamVictory8 = gS_SceneTeamVictory;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (126942980));
					goto IL_023a;
				case 3:
					gS_SceneTeamVictory6.winner = valueInput5;
					gS_SceneTeamVictory2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<int>((string)("被动技能ID"), (string)("被动技能ID"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SceneTeamVictory3 = gS_SceneTeamVictory2;
						num = 1;
						continue;
					}
					goto IL_01fe;
				case 8:
					gS_SceneTeamVictory4 = gS_SceneTeamVictory5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (345894008));
					goto IL_021c;
				case 1:
					gS_SceneTeamVictory2 = gS_SceneTeamVictory3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (498622211));
					goto IL_01fe;
				case 5:
					{
						gS_SceneTeamVictory.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_01e2:
					valueInput5 = valueInput6;
					gS_SceneTeamVictory6 = gS_SceneTeamVictory7;
					num = 3;
					continue;
					IL_01fe:
					valueInput2 = valueInput;
					gS_SceneTeamVictory3 = gS_SceneTeamVictory2;
					num = 6;
					continue;
					IL_023a:
					flowOutput = flowOutput2;
					gS_SceneTeamVictory = gS_SceneTeamVictory8;
					num = 5;
					continue;
					IL_021c:
					valueInput4 = valueInput3;
					gS_SceneTeamVictory5 = gS_SceneTeamVictory4;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((76516254));
			goto IL_0187;
		}

		private void Exec(Flow flow, GS_SceneTeamVictory self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0236;
			IL_0236:
			num = 4;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity2 = default;
			TeamEntity teamEntity = default;
			Entity entity2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			Entity entity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity2)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireLogicAndViewEvent((new Evt_RoundScoreEvent
					{
						team = teamEntity2,
						TeamId = ((TeamEntity)(teamEntity2)).TeamId,
						isWinner = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						roundScoreChangeType = (EScenePassiveUIType)ExprUtility.Multiply((-1691519837), (0))
					}));
					goto IL_01ee;
				case 7:
					if (((ValueInput<int>)(self.passiveSkillId)).value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c6;
				case 1:
					teamEntity = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null && teamEntity != null)
					{
						num = 0;
						continue;
					}
					goto IL_00c6;
				case 3:
					teamEntity2 = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					if (teamEntity2 != null)
					{
						num = 5;
						continue;
					}
					goto IL_01ee;
				case 9:
					entity2 = entity;
					if (((BattleScriptComponent)(((Entity)(((Node)(self)).GraphAgent<Entity>())).GetBattleScriptComponent())).BInit)
					{
						num = 3;
						continue;
					}
					goto IL_01ee;
				case 4:
					obj = ((ValueInput<IUniAgent>)(self.winner)).value as Entity;
					if (obj == null)
					{
						entity = (Entity)obj;
						num = 8;
						continue;
					}
					goto IL_02c4;
				case 8:
					obj = ((Entity)(((Node)(self)).GraphAgent<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_02c4;
				case 0:
					((PassiveSkillMgrComponent)(((Entity)(((Entity)(teamEntity)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).AddPassiveByID((Entity)(teamEntity), (((ValueInput<int>)(self.passiveSkillId)).value), (((ValueInput<int>)(self.skillLevel)).value), (((byte)(0))) != 0, (PassiveSkillInstance)(buffGraph.buff.ownerSkill));
					goto IL_00c6;
				case 6:
					{
						((FlowOutput)(self.output)).Call((flow));
						return;
					}
					IL_02c4:
					entity = (Entity)obj;
					num = 9;
					continue;
					IL_01ee:
					num = 7;
					continue;
					IL_00c6:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((378039620));
			goto IL_0236;
		}
	}
}
