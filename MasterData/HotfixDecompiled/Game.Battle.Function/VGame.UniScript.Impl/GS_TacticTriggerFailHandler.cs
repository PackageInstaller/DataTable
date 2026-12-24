namespace VGame.UniScript.Impl
{
	public class GS_TacticTriggerFailHandler : AFlowNodeHandler<GS_TacticTriggerFail>
	{
		public override void RegisterPorts(GS_TacticTriggerFail self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_009e;
			IL_009e:
			num = 6;
			goto IL_0008;
			IL_0008:
			GS_TacticTriggerFail gS_TacticTriggerFail6 = default;
			ValueInput<int> valueInput4 = default;
			FlowOutput flowOutput = default;
			GS_TacticTriggerFail gS_TacticTriggerFail = default;
			GS_TacticTriggerFail gS_TacticTriggerFail3 = default;
			ValueInput<int> valueInput2 = default;
			while (true)
			{
				GS_TacticTriggerFail gS_TacticTriggerFail5;
				ValueInput<int> valueInput3;
				GS_TacticTriggerFail gS_TacticTriggerFail4;
				FlowOutput flowOutput2;
				GS_TacticTriggerFail gS_TacticTriggerFail2;
				ValueInput<int> valueInput;
				switch (num)
				{
				case 5:
					gS_TacticTriggerFail5 = gS_TacticTriggerFail6;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (32785872));
					goto IL_0155;
				case 3:
					gS_TacticTriggerFail6.curNum = valueInput4;
					gS_TacticTriggerFail4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)("out"));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_TacticTriggerFail = gS_TacticTriggerFail4;
						num = 1;
						continue;
					}
					goto IL_0172;
				case 7:
					gS_TacticTriggerFail3.maxNum = valueInput2;
					gS_TacticTriggerFail5 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<int>((string)("curNum"), (string)("curNum"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_TacticTriggerFail6 = gS_TacticTriggerFail5;
						num = 5;
						continue;
					}
					goto IL_0155;
				case 2:
					gS_TacticTriggerFail2 = gS_TacticTriggerFail3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (123474456));
					goto IL_013a;
				case 1:
					gS_TacticTriggerFail4 = gS_TacticTriggerFail;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (194804572));
					goto IL_0172;
				case 6:
					gS_TacticTriggerFail2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<int>((string)("maxNum"), (string)("maxNum"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_TacticTriggerFail3 = gS_TacticTriggerFail2;
						num = 2;
						continue;
					}
					goto IL_013a;
				case 4:
					{
						gS_TacticTriggerFail.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0172:
					flowOutput = flowOutput2;
					gS_TacticTriggerFail = gS_TacticTriggerFail4;
					num = 4;
					continue;
					IL_013a:
					valueInput2 = valueInput;
					gS_TacticTriggerFail3 = gS_TacticTriggerFail2;
					num = 7;
					continue;
					IL_0155:
					valueInput4 = valueInput3;
					gS_TacticTriggerFail6 = gS_TacticTriggerFail5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((61747130));
			goto IL_009e;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_00cc;
			IL_00cc:
			num = 0;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			object obj2 = default;
			EventSystem eventSystem6 = default;
			Scene scene6 = default;
			ref Evt_MacroShowEffect reference4 = default;
			Unit unit = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			GS_TacticTriggerFail gS_TacticTriggerFail = default;
			TacticPassiveSkill tacticPassiveSkill = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_MacroShowEffect reference2 = default;
			int maxNum = default;
			int curNum = default;
			EventSystem eventSystem9 = default;
			Scene scene9 = default;
			ref Evt_MacroShowEffect reference6 = default;
			int unitId2 = default;
			Evt_MacroShowEffect evt_MacroShowEffect = default;
			Entity entity = default;
			Unit unit2 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_MacroShowEffect reference = default;
			int unitId = default;
			while (true)
			{
				object obj3;
				object obj4;
				EventSystem eventSystem5;
				Scene scene5;
				ref Evt_MacroShowEffect reference3;
				int num2;
				EventSystem eventSystem7;
				Scene scene7;
				ref Evt_MacroShowEffect reference5;
				int num3;
				switch (num)
				{
				case 7:
					obj3 = ((Entity)(teamEntity)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_048f;
				case 12:
					obj4 = obj2 as Unit;
					goto IL_049d;
				case 3:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference3 = ref reference4;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_0507;
				case 13:
				{
					PassiveSkillInstance ownerSkill = buffGraph.buff.ownerSkill;
					((EventDispatcherComponent)(((Entity)(((Node)(gS_TacticTriggerFail)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PSkillEvent
					{
						slotType = ((PassiveSkillInstance)(ownerSkill)).slotType,
						owner = buffGraph.buff.owner,
						skillID = ((PassiveSkillInstance)(ownerSkill)).skillID,
						level = ((PassiveSkillInstance)(ownerSkill)).level,
						pSkillEvent = (EPSkillEvent)1002
					}));
					goto IL_008c;
				}
				case 1:
					tacticPassiveSkill = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetConf() as TacticPassiveSkill;
					if (tacticPassiveSkill != null)
					{
						num = 2;
						continue;
					}
					goto IL_044b;
				case 16:
					eventSystem7 = eventSystem4;
					scene7 = scene4;
					reference5 = ref reference2;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_04cf;
				case 14:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference3 = ref reference4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0507;
				case 0:
					gS_TacticTriggerFail = ((Flow*)((nint)(&f)))->node as GS_TacticTriggerFail;
					buffGraph = ((Node)(gS_TacticTriggerFail)).rootGraph as VGame.Battle.Model.BuffGraph;
					maxNum = ((ValueInput<int>)(gS_TacticTriggerFail.maxNum)).value;
					curNum = ((ValueInput<int>)(gS_TacticTriggerFail.curNum)).value;
					if (buffGraph != null)
					{
						num = 1;
						continue;
					}
					goto IL_044b;
				case 11:
					obj3 = null;
					goto IL_048f;
				case 5:
				{
					EventSystem eventSystem8 = eventSystem9;
					Scene scene8 = scene9;
					reference6.UnitId = unitId2;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_fail_02.prefab";
					evt_MacroShowEffect.mode = 1;
					evt_MacroShowEffect.pointID = 1;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem8)).PublishPresentation((Scene)(scene8), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					EventSystem eventSystem10 = Singleton<EventSystem>.Instance;
					Scene scene10 = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference4 = ref evt_MacroShowEffect;
						scene6 = scene10;
						eventSystem6 = eventSystem10;
						num = 14;
					}
					else
					{
						reference4 = ref evt_MacroShowEffect;
						scene6 = scene10;
						eventSystem6 = eventSystem10;
						num = 3;
					}
					continue;
				}
				case 4:
					eventSystem7 = eventSystem4;
					scene7 = scene4;
					reference5 = ref reference2;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04cf;
				case 9:
					entity = ((Node)(gS_TacticTriggerFail)).GraphAgent<Entity>();
					obj4 = entity as Unit;
					if (obj4 == null)
					{
						unit2 = (Unit)obj4;
						num = 10;
						continue;
					}
					goto IL_049d;
				case 6:
				{
					unit = unit2;
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					Scene scene3 = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference2 = ref evt_MacroShowEffect;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 4;
					}
					else
					{
						reference2 = ref evt_MacroShowEffect;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 16;
					}
					continue;
				}
				case 2:
				{
					TeamEntity teamEntity2 = ((Entity)(((Node)(gS_TacticTriggerFail)).GraphAgent<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(teamEntity2)).CurrentScene())).GetComponent<BattleScriptComponent>();
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity2)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TacticUIView
					{
						team = teamEntity2,
						TeamId = ((TeamEntity)(teamEntity2)).TeamId,
						teamNum = ((BattleScriptComponent)(battleScriptComponent)).GetTeamIdx((TeamEntity)(teamEntity2)),
						text = ((PassiveSkill)(tacticPassiveSkill)).Name,
						maxNum = maxNum,
						curNum = curNum,
						anim = "FailFlash",
						type = ((TacticPassiveSkill)(tacticPassiveSkill)).TactiUIType
					}));
					goto IL_044b;
				}
				case 10:
				{
					TeamEntity obj = entity as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 11;
					}
					else
					{
						teamEntity = obj;
						num = 7;
					}
					continue;
				}
				case 15:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.UnitId = unitId;
						evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_fail_02.prefab";
						evt_MacroShowEffect.mode = 3;
						evt_MacroShowEffect.pointID = 2;
						evt_MacroShowEffect.follow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
						((FlowOutput)(gS_TacticTriggerFail.output)).Call((f));
						return;
					}
					IL_044b:
					if (buffGraph != null)
					{
						num = 13;
						continue;
					}
					goto IL_008c;
					IL_048f:
					obj2 = obj3;
					num = 12;
					continue;
					IL_008c:
					num = 9;
					continue;
					IL_0507:
					unitId = num2;
					reference = ref reference3;
					scene2 = scene5;
					eventSystem2 = eventSystem5;
					num = 15;
					continue;
					IL_049d:
					unit2 = (Unit)obj4;
					num = 6;
					continue;
					IL_04cf:
					unitId2 = num3;
					reference6 = ref reference5;
					scene9 = scene7;
					eventSystem9 = eventSystem7;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((454705778));
			goto IL_00cc;
		}
	}
}
