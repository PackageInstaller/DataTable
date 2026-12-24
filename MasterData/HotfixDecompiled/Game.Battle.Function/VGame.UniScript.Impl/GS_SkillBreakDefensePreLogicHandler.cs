namespace VGame.UniScript.Impl
{
	public class GS_SkillBreakDefensePreLogicHandler : AFlowNodeHandler<GS_SkillBreakDefensePreLogic>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillBreakDefensePreLogic flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 15;
					goto IL_000c;
				}
				goto IL_01d4;
				IL_01d4:
				num = 3;
				goto IL_000c;
				IL_000c:
				bool flag = default;
				TeamEntity teamEntity3 = default;
				object obj14 = default;
				object obj15 = default;
				Unit unit = default;
				TeamEntity teamEntity2 = default;
				object obj4 = default;
				int num3 = default;
				int num5 = default;
				VGame.Battle.Model.BuffGraph buffGraph = default;
				BattleScriptComponent battleScriptComponent = default;
				TeamEntity teamEntity = default;
				object obj = default;
				object obj7 = default;
				object obj9 = default;
				int num9 = default;
				int num8 = default;
				object obj8 = default;
				Scene scene = default;
				while (true)
				{
					object obj3;
					int num2;
					int num4;
					object obj5;
					object obj2;
					object obj11;
					switch (num)
					{
					case 12:
						flag = (byte)(1) != 0;
						goto IL_006e;
					case 5:
						if (((TeamEntity)(teamEntity3)).GetActiveTeamMemberCount() > (1))
						{
							num = 12;
							continue;
						}
						goto IL_006e;
					case 14:
					{
						object obj13 = obj14;
						if (obj13 == null)
						{
							obj15 = obj13;
							num = 4;
						}
						else
						{
							obj15 = obj13;
							num = 8;
						}
						continue;
					}
					case 11:
					{
						TeamEntity obj10 = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as TeamEntity;
						if (obj10 == null)
						{
							teamEntity2 = obj10;
							num = 7;
						}
						else
						{
							teamEntity2 = obj10;
							num = 13;
						}
						continue;
					}
					case 9:
						obj3 = obj4;
						num2 = num3;
						num4 = num5;
						obj5 = buffGraph.buff.ownerSkill;
						goto IL_03a3;
					case 8:
						obj2 = ((Entity)(obj15)).GetComponent<BuffViewComponent>();
						goto IL_0355;
					case 16:
						GS_SkillBreakDefensePreLogicHandler.FirePointEvent((GS_SkillBreakDefensePreLogic)(flowNode), (Unit)(unit), (19));
						GS_SkillBreakDefensePreLogicHandler.ShowBreakingDefenseUI((Unit)(unit));
						GS_SkillBreakDefensePreLogicHandler.FirePointEvent((GS_SkillBreakDefensePreLogic)(flowNode), (Unit)(unit), (1025));
						((FlowOutput)(flowNode.outStartCombo)).Call((f));
						return;
					case 7:
						obj11 = null;
						goto IL_032b;
					case 18:
						teamEntity3 = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(teamEntity));
						if (teamEntity3 != null)
						{
							num = 5;
							continue;
						}
						goto IL_006e;
					case 17:
					{
						object obj12 = obj;
						if (obj12 == null)
						{
							obj7 = obj12;
							num = 6;
						}
						else
						{
							obj7 = obj12;
							num = 0;
						}
						continue;
					}
					case 10:
						((BuffViewComponent)(obj9)).UseToken((ETokenType)(num9), (num8), (PassiveSkillInstance)(obj8));
						goto case 6;
					case 13:
						obj11 = ((TeamEntity)(teamEntity2)).GetCurMainMember();
						goto IL_032b;
					case 6:
						num = 16;
						continue;
					case 3:
						unit = ((Node)(flowNode)).GraphAgent<Unit>();
						scene = ((Node)(flowNode)).Domain();
						flag = (byte)(0) != 0;
						if (scene != null)
						{
							num = 1;
							continue;
						}
						goto IL_006e;
					case 0:
					{
						object obj6 = obj7;
						int num6 = ExprUtility.Add((2018297415), (-2018297411));
						int num7 = ExprUtility.Xor((-2097817526), (-2097817525));
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						if (buffGraph == null)
						{
							num5 = num7;
							num3 = num6;
							obj4 = obj6;
							num = 19;
						}
						else
						{
							num5 = num7;
							num3 = num6;
							obj4 = obj6;
							num = 9;
						}
						continue;
					}
					case 19:
						obj3 = obj4;
						num2 = num3;
						num4 = num5;
						obj5 = null;
						goto IL_03a3;
					case 4:
						obj2 = null;
						goto IL_0355;
					case 1:
						teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
						battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
						if (battleScriptComponent != null && teamEntity != null)
						{
							num = 18;
							continue;
						}
						goto IL_006e;
					case 2:
						{
							GS_SkillBreakDefensePreLogicHandler.FirePointEvent((GS_SkillBreakDefensePreLogic)(flowNode), (Unit)(unit), (19));
							GS_SkillBreakDefensePreLogicHandler.ShowBreakingDefenseUI((Unit)(unit));
							GS_SkillBreakDefensePreLogicHandler.FirePointEvent((GS_SkillBreakDefensePreLogic)(flowNode), (Unit)(unit), (1025));
							((FlowOutput)(flowNode.outStartCombo)).Call((f));
							return;
						}
						IL_0355:
						obj = obj2;
						num = 17;
						continue;
						IL_03a3:
						obj8 = obj5;
						num8 = num4;
						num9 = num2;
						obj9 = obj3;
						num = 10;
						continue;
						IL_006e:
						num = ((!flag) ? 2 : 11);
						continue;
						IL_032b:
						obj14 = obj11;
						num = 14;
						continue;
					}
					break;
				}
				TraceRt.E0((264525245));
				goto IL_01d4;
			}
		}

		public override void RegisterPorts(GS_SkillBreakDefensePreLogic flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0064;
			IL_0064:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_SkillBreakDefensePreLogic gS_SkillBreakDefensePreLogic4 = default;
			FlowOutput flowOutput4 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			GS_SkillBreakDefensePreLogic gS_SkillBreakDefensePreLogic = default;
			while (true)
			{
				GS_SkillBreakDefensePreLogic gS_SkillBreakDefensePreLogic2;
				FlowOutput flowOutput2;
				GS_SkillBreakDefensePreLogic gS_SkillBreakDefensePreLogic3;
				FlowOutput flowOutput3;
				switch (num)
				{
				case 3:
					gS_SkillBreakDefensePreLogic4.outStartCombo = flowOutput4;
					gS_SkillBreakDefensePreLogic2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("被切人防御"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillBreakDefensePreLogic = gS_SkillBreakDefensePreLogic2;
						num = 2;
						continue;
					}
					goto IL_0133;
				case 5:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_SkillBreakDefensePreLogic3 = obj.flowNode;
					flowOutput3 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("开始连招"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						gS_SkillBreakDefensePreLogic4 = gS_SkillBreakDefensePreLogic3;
						num = 0;
						continue;
					}
					goto IL_0117;
				case 0:
					gS_SkillBreakDefensePreLogic3 = gS_SkillBreakDefensePreLogic4;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (113619071));
					goto IL_0117;
				case 2:
					gS_SkillBreakDefensePreLogic2 = gS_SkillBreakDefensePreLogic;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (379479304));
					goto IL_0133;
				case 4:
					{
						gS_SkillBreakDefensePreLogic.outCutDefense = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0133:
					flowOutput = flowOutput2;
					gS_SkillBreakDefensePreLogic = gS_SkillBreakDefensePreLogic2;
					num = 4;
					continue;
					IL_0117:
					flowOutput4 = flowOutput3;
					gS_SkillBreakDefensePreLogic4 = gS_SkillBreakDefensePreLogic3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((113655278));
			goto IL_0064;
		}

		private static void FirePointEvent(GS_SkillBreakDefensePreLogic flowNode, Unit unit, int eid)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_018e;
			IL_018e:
			num = 3;
			goto IL_0008;
			IL_0008:
			EventSystem eventSystem5 = default;
			Scene scene5 = default;
			ref Evt_PointEvent reference5 = default;
			int teamId2 = default;
			Evt_PointEvent evt_PointEvent = default;
			Entity entity3 = default;
			TeamEntity teamEntity = default;
			ref Evt_PointEvent reference6 = default;
			Entity entity6 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_PointEvent reference3 = default;
			Entity entity2 = default;
			ref Evt_PointEvent reference = default;
			int teamId = default;
			while (true)
			{
				Entity entity4;
				ref Evt_PointEvent reference4;
				int num3;
				EventSystem eventSystem;
				Scene scene;
				ref Evt_PointEvent reference2;
				int num2;
				switch (num)
				{
				case 1:
				{
					EventSystem eventSystem4 = eventSystem5;
					Scene scene4 = scene5;
					reference5.TeamId = teamId2;
					evt_PointEvent.EventID = eid;
					evt_PointEvent.IsTeam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((EventSystem)(eventSystem4)).Publish((Scene)(scene4), (evt_PointEvent));
					Entity entity5 = entity3;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = (entity3 as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity3)).LogicIdOrZero()
					};
					if (teamEntity == null)
					{
						reference6 = ref evt_PointEvent;
						entity6 = entity5;
						num = 7;
					}
					else
					{
						reference6 = ref evt_PointEvent;
						entity6 = entity5;
						num = 5;
					}
					continue;
				}
				case 5:
					entity4 = entity6;
					reference4 = ref reference6;
					num3 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_01ff;
				case 6:
					eventSystem = eventSystem2;
					scene = scene2;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_01ce;
				case 7:
					entity4 = entity6;
					reference4 = ref reference6;
					num3 = 0;
					goto IL_01ff;
				case 3:
				{
					entity3 = ((Node)(flowNode)).GraphAgent<Entity>();
					teamEntity = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					Scene scene3 = ((Entity)(entity3)).DomainScene();
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = (entity3 as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity3)).LogicIdOrZero()
					};
					if (teamEntity == null)
					{
						reference3 = ref evt_PointEvent;
						scene2 = scene3;
						eventSystem2 = eventSystem3;
						num = 6;
					}
					else
					{
						reference3 = ref evt_PointEvent;
						scene2 = scene3;
						eventSystem2 = eventSystem3;
						num = 4;
					}
					continue;
				}
				case 4:
					eventSystem = eventSystem2;
					scene = scene2;
					reference2 = ref reference3;
					num2 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_01ce;
				case 0:
					{
						Entity entity = entity2;
						reference.TeamId = teamId;
						evt_PointEvent.EventID = eid;
						evt_PointEvent.IsTeam = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((Entity)(entity)).FireBattlePoint((evt_PointEvent));
						return;
					}
					IL_01ff:
					teamId = num3;
					reference = ref reference4;
					entity2 = entity4;
					num = 0;
					continue;
					IL_01ce:
					teamId2 = num2;
					reference5 = ref reference2;
					scene5 = scene;
					eventSystem5 = eventSystem;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((363198207), (eid));
			goto IL_018e;
		}

		private unsafe static void ShowBreakingDefenseUI(Unit unit)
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
			{
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(unit)).DomainScene();
				Evt_MacroShowBreakingDefense evt_MacroShowBreakingDefense = new Evt_MacroShowBreakingDefense
				{
					unit = unit,
					UnitId = ((Unit)(unit)).LogicId,
					breakingDefenseType = (1),
					maxDuration = FP.Half
				};
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_MacroShowBreakingDefense*)((UIntPtr)(&evt_MacroShowBreakingDefense)));
				return;
			}
			}
			TraceRt.E0((371301641));
			goto IL_0029;
		}
	}
}
