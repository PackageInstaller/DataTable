namespace VGame.UniScript.Impl
{
	public class GS_TacticTriggerSuccessHandler : AFlowNodeHandler<GS_TacticTriggerSuccess>
	{
		public override void RegisterPorts(GS_TacticTriggerSuccess self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00f1;
			IL_00f1:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_TacticTriggerSuccess gS_TacticTriggerSuccess4 = default;
			ValueInput<int> valueInput2 = default;
			ValueInput<int> valueInput4 = default;
			GS_TacticTriggerSuccess gS_TacticTriggerSuccess6 = default;
			GS_TacticTriggerSuccess gS_TacticTriggerSuccess2 = default;
			ValueInput<bool> valueInput = default;
			GS_TacticTriggerSuccess gS_TacticTriggerSuccess = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_TacticTriggerSuccess gS_TacticTriggerSuccess8;
				ValueInput<int> valueInput6;
				GS_TacticTriggerSuccess gS_TacticTriggerSuccess5;
				ValueInput<int> valueInput3;
				GS_TacticTriggerSuccess gS_TacticTriggerSuccess7;
				ValueInput<bool> valueInput5;
				GS_TacticTriggerSuccess gS_TacticTriggerSuccess3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 4:
					gS_TacticTriggerSuccess4.maxNum = valueInput2;
					gS_TacticTriggerSuccess8 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<int>((string)("curNum"), (string)("curNum"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput6;
						gS_TacticTriggerSuccess6 = gS_TacticTriggerSuccess8;
						num = 2;
						continue;
					}
					goto IL_01b3;
				case 1:
					gS_TacticTriggerSuccess5 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<int>((string)("maxNum"), (string)("maxNum"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput3;
						gS_TacticTriggerSuccess4 = gS_TacticTriggerSuccess5;
						num = 6;
						continue;
					}
					goto IL_0198;
				case 6:
					gS_TacticTriggerSuccess5 = gS_TacticTriggerSuccess4;
					valueInput3 = valueInput2;
					TraceRt.WO((valueInput3), (326252459));
					goto IL_0198;
				case 0:
					gS_TacticTriggerSuccess7 = gS_TacticTriggerSuccess2;
					valueInput5 = valueInput;
					TraceRt.WO((valueInput5), (ExprUtility.Add((733656603), (-655828867))));
					goto IL_01d0;
				case 2:
					gS_TacticTriggerSuccess8 = gS_TacticTriggerSuccess6;
					valueInput6 = valueInput4;
					TraceRt.WO((valueInput6), (435965614));
					goto IL_01b3;
				case 7:
					gS_TacticTriggerSuccess6.curNum = valueInput4;
					gS_TacticTriggerSuccess7 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<bool>((string)("非满触发连锁"), (string)("非满触发连锁"));
					if (TraceRt.On)
					{
						valueInput = valueInput5;
						gS_TacticTriggerSuccess2 = gS_TacticTriggerSuccess7;
						num = 0;
						continue;
					}
					goto IL_01d0;
				case 3:
					gS_TacticTriggerSuccess3 = gS_TacticTriggerSuccess;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (396463663));
					goto IL_01ee;
				case 5:
					gS_TacticTriggerSuccess2.nonFullTriggerChain = valueInput;
					gS_TacticTriggerSuccess3 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)("out"));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_TacticTriggerSuccess = gS_TacticTriggerSuccess3;
						num = 3;
						continue;
					}
					goto IL_01ee;
				case 8:
					{
						gS_TacticTriggerSuccess.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0198:
					valueInput2 = valueInput3;
					gS_TacticTriggerSuccess4 = gS_TacticTriggerSuccess5;
					num = 4;
					continue;
					IL_01ee:
					flowOutput = flowOutput2;
					gS_TacticTriggerSuccess = gS_TacticTriggerSuccess3;
					num = 8;
					continue;
					IL_01d0:
					valueInput = valueInput5;
					gS_TacticTriggerSuccess2 = gS_TacticTriggerSuccess7;
					num = 5;
					continue;
					IL_01b3:
					valueInput4 = valueInput6;
					gS_TacticTriggerSuccess6 = gS_TacticTriggerSuccess8;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((301530438));
			goto IL_00f1;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 26;
				goto IL_000c;
			}
			goto IL_084e;
			IL_084e:
			num = 12;
			goto IL_000c;
			IL_000c:
			EventSystem eventSystem5 = default;
			Scene scene5 = default;
			ref Evt_MacroShowEffect reference4 = default;
			bool flag = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			EventSystem eventSystem10 = default;
			Scene scene10 = default;
			ref Evt_MacroShowEffect reference8 = default;
			int unitId2 = default;
			Evt_MacroShowEffect evt_MacroShowEffect = default;
			EventSystem eventSystem8 = default;
			Scene scene8 = default;
			ref Evt_MacroShowEffect reference6 = default;
			TeamEntity teamEntity3 = default;
			int num3 = default;
			GS_TacticTriggerSuccess gS_TacticTriggerSuccess = default;
			int num4 = default;
			Unit unit4 = default;
			Entity entity = default;
			Unit unit = default;
			Entity entity2 = default;
			EventSystem eventSystem = default;
			Scene scene = default;
			ref Evt_MacroShowEffect reference = default;
			int unitId = default;
			EventSystem eventSystem11 = default;
			Scene scene11 = default;
			ref Evt_MacroShowEffect reference9 = default;
			int unitId3 = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_MacroShowEffect reference3 = default;
			Entity entity3 = default;
			TacticPassiveSkill tacticPassiveSkill = default;
			Unit unit2 = default;
			TacticPassiveSkill tacticPassiveSkill2 = default;
			TeamEntity teamEntity = default;
			int num6 = default;
			object obj6 = default;
			object obj5 = default;
			Unit unit3 = default;
			PassiveSkillInstance ownerSkill = default;
			while (true)
			{
				EventSystem eventSystem2;
				Scene scene2;
				ref Evt_MacroShowEffect reference2;
				int num2;
				EventSystem eventSystem7;
				Scene scene7;
				ref Evt_MacroShowEffect reference5;
				int num7;
				object obj7;
				int num5;
				object obj2;
				EventSystem eventSystem9;
				Scene scene9;
				ref Evt_MacroShowEffect reference7;
				int num8;
				object obj3;
				object obj4;
				switch (num)
				{
				case 34:
					eventSystem2 = eventSystem5;
					scene2 = scene5;
					reference2 = ref reference4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0909;
				case 18:
					flag = (byte)(0) != 0;
					if (buffGraph != null)
					{
						num = 16;
						continue;
					}
					goto IL_0679;
				case 14:
				{
					EventSystem eventSystem15 = eventSystem10;
					Scene scene15 = scene10;
					reference8.UnitId = unitId2;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_success_02.prefab";
					evt_MacroShowEffect.mode = 3;
					evt_MacroShowEffect.pointID = 2;
					evt_MacroShowEffect.follow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((EventSystem)(eventSystem15)).PublishPresentation((Scene)(scene15), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					goto IL_0444;
				}
				case 27:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference5 = ref reference6;
					num7 = 0;
					goto IL_0941;
				case 10:
					obj7 = ((Entity)(teamEntity3)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_097f;
				case 11:
					num5 = ((((num3 < ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0891;
				case 12:
					gS_TacticTriggerSuccess = ((Flow*)((nint)(&f)))->node as GS_TacticTriggerSuccess;
					buffGraph = ((Node)(gS_TacticTriggerSuccess)).rootGraph as VGame.Battle.Model.BuffGraph;
					num3 = ((ValueInput<int>)(gS_TacticTriggerSuccess.maxNum)).value;
					num4 = ((ValueInput<int>)(gS_TacticTriggerSuccess.curNum)).value;
					num = ((num4 >= num3) ? 11 : 32);
					continue;
				case 24:
					eventSystem2 = eventSystem5;
					scene2 = scene5;
					reference2 = ref reference4;
					num2 = ((Unit)(unit4)).LogicId;
					goto IL_0909;
				case 1:
					GS_TacticTriggerSuccessHandler.DispatchPSkillEvent((GS_TacticTriggerSuccess)(gS_TacticTriggerSuccess), (VGame.Battle.Model.BuffGraph)(buffGraph), (EPSkillEvent)(1003));
					entity = ((Node)(gS_TacticTriggerSuccess)).GraphAgent<Entity>();
					obj2 = entity as Unit;
					if (obj2 == null)
					{
						unit = (Unit)obj2;
						num = 3;
						continue;
					}
					goto IL_08d7;
				case 13:
				{
					TeamEntity obj8 = entity2 as TeamEntity;
					if (obj8 == null)
					{
						teamEntity3 = obj8;
						num = 5;
					}
					else
					{
						teamEntity3 = obj8;
						num = 10;
					}
					continue;
				}
				case 5:
					obj7 = null;
					goto IL_097f;
				case 32:
					num5 = 0;
					goto IL_0891;
				case 35:
				{
					EventSystem eventSystem13 = eventSystem;
					Scene scene13 = scene;
					reference.UnitId = unitId;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_success_01.prefab";
					evt_MacroShowEffect.mode = 1;
					evt_MacroShowEffect.pointID = 1;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem13)).PublishPresentation((Scene)(scene13), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					EventSystem eventSystem14 = Singleton<EventSystem>.Instance;
					Scene scene14 = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit4
					};
					if (unit4 == null)
					{
						reference6 = ref evt_MacroShowEffect;
						scene8 = scene14;
						eventSystem8 = eventSystem14;
						num = 27;
					}
					else
					{
						reference6 = ref evt_MacroShowEffect;
						scene8 = scene14;
						eventSystem8 = eventSystem14;
						num = 15;
					}
					continue;
				}
				case 33:
				{
					EventSystem eventSystem12 = eventSystem11;
					Scene scene12 = scene11;
					reference9.UnitId = unitId3;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_trigger_01.prefab";
					evt_MacroShowEffect.mode = 1;
					evt_MacroShowEffect.pointID = ExprUtility.Xor((-2097817526), (-2097817525));
					evt_MacroShowEffect.follow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((EventSystem)(eventSystem12)).PublishPresentation((Scene)(scene12), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					goto IL_0444;
				}
				case 30:
					((FlowOutput)(gS_TacticTriggerSuccess.output)).Call((f));
					return;
				case 15:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference5 = ref reference6;
					num7 = ((Unit)(unit4)).LogicId;
					goto IL_0941;
				case 29:
					eventSystem9 = eventSystem4;
					scene9 = scene4;
					reference7 = ref reference3;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_09bf;
				case 2:
					if (NumericComponentSystem.GetSkillRandResult((buffGraph.buff.buffConfigId), (buffGraph.buff.level), (0), (FP.One), (Entity)(entity3), (string)(BattleTestSession.RandomSite((Node)(gS_TacticTriggerSuccess)))))
					{
						num = 23;
						continue;
					}
					goto IL_0679;
				case 19:
				{
					TeamEntity teamEntity4 = ((Entity)(((Node)(gS_TacticTriggerSuccess)).GraphAgent<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					BattleScriptComponent battleScriptComponent2 = ((Entity)(((Entity)(teamEntity4)).CurrentScene())).GetComponent<BattleScriptComponent>();
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity4)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TacticUIView
					{
						team = teamEntity4,
						TeamId = ((TeamEntity)(teamEntity4)).TeamId,
						teamNum = ((BattleScriptComponent)(battleScriptComponent2)).GetTeamIdx((TeamEntity)(teamEntity4)),
						text = ((PassiveSkill)(tacticPassiveSkill)).Name,
						maxNum = num3,
						curNum = num4,
						anim = "SuccessFlash",
						type = ((TacticPassiveSkill)(tacticPassiveSkill)).TactiUIType
					}));
					goto IL_06ac;
				}
				case 7:
					eventSystem9 = eventSystem4;
					scene9 = scene4;
					reference7 = ref reference3;
					num8 = ((Unit)(unit2)).LogicId;
					goto IL_09bf;
				case 21:
					tacticPassiveSkill2 = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetConf() as TacticPassiveSkill;
					if (tacticPassiveSkill2 != null)
					{
						num = 6;
						continue;
					}
					goto IL_07fe;
				case 31:
					obj3 = ((Entity)(teamEntity)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_08c9;
				case 17:
					if (num6 != 0)
					{
						num = 18;
						continue;
					}
					if (buffGraph != null)
					{
						num = 4;
						continue;
					}
					goto IL_06ac;
				case 0:
					obj4 = obj6 as Unit;
					goto IL_098d;
				case 20:
					obj2 = obj5 as Unit;
					goto IL_08d7;
				case 8:
					GS_TacticTriggerSuccessHandler.DispatchPSkillEvent((GS_TacticTriggerSuccess)(gS_TacticTriggerSuccess), (VGame.Battle.Model.BuffGraph)(buffGraph), (EPSkillEvent)(1001));
					entity2 = ((Node)(gS_TacticTriggerSuccess)).GraphAgent<Entity>();
					obj4 = entity2 as Unit;
					if (obj4 == null)
					{
						unit3 = (Unit)obj4;
						num = 13;
						continue;
					}
					goto IL_098d;
				case 23:
					flag = ((PassiveSkillInstance)(ownerSkill)).TryUseCharge((-1));
					goto IL_0679;
				case 28:
					obj3 = null;
					goto IL_08c9;
				case 16:
					ownerSkill = buffGraph.buff.ownerSkill;
					entity3 = ((PassiveSkillInstance)(ownerSkill)).GetOwner();
					if (ownerSkill != null)
					{
						num = 2;
						continue;
					}
					goto IL_0679;
				case 25:
				{
					unit4 = unit;
					EventSystem eventSystem6 = Singleton<EventSystem>.Instance;
					Scene scene6 = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit4
					};
					if (unit4 == null)
					{
						reference4 = ref evt_MacroShowEffect;
						scene5 = scene6;
						eventSystem5 = eventSystem6;
						num = 34;
					}
					else
					{
						reference4 = ref evt_MacroShowEffect;
						scene5 = scene6;
						eventSystem5 = eventSystem6;
						num = 24;
					}
					continue;
				}
				case 6:
				{
					TeamEntity teamEntity2 = ((Entity)(((Node)(gS_TacticTriggerSuccess)).GraphAgent<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(teamEntity2)).CurrentScene())).GetComponent<BattleScriptComponent>();
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity2)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TacticUIView
					{
						team = teamEntity2,
						TeamId = ((TeamEntity)(teamEntity2)).TeamId,
						teamNum = ((BattleScriptComponent)(battleScriptComponent)).GetTeamIdx((TeamEntity)(teamEntity2)),
						text = ((PassiveSkill)(tacticPassiveSkill2)).Name,
						maxNum = num3,
						curNum = num3,
						anim = "Success",
						type = ((TacticPassiveSkill)(tacticPassiveSkill2)).TactiUIType
					}));
					goto IL_07fe;
				}
				case 9:
				{
					unit2 = unit3;
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					Scene scene3 = ((Entity)(entity2)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit2
					};
					if (unit2 == null)
					{
						reference3 = ref evt_MacroShowEffect;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 29;
					}
					else
					{
						reference3 = ref evt_MacroShowEffect;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 7;
					}
					continue;
				}
				case 4:
					tacticPassiveSkill = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetConf() as TacticPassiveSkill;
					if (tacticPassiveSkill != null)
					{
						num = 19;
						continue;
					}
					goto IL_06ac;
				case 3:
				{
					TeamEntity obj = entity as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 28;
					}
					else
					{
						teamEntity = obj;
						num = 31;
					}
					continue;
				}
				case 22:
					{
						((FlowOutput)(gS_TacticTriggerSuccess.output)).Call((f));
						return;
					}
					IL_0909:
					unitId = num2;
					reference = ref reference2;
					scene = scene2;
					eventSystem = eventSystem2;
					num = 35;
					continue;
					IL_0679:
					if (flag)
					{
						if (buffGraph != null)
						{
							num = 21;
							continue;
						}
						goto IL_07fe;
					}
					num = 30;
					continue;
					IL_08d7:
					unit = (Unit)obj2;
					num = 25;
					continue;
					IL_07fe:
					num = 1;
					continue;
					IL_098d:
					unit3 = (Unit)obj4;
					num = 9;
					continue;
					IL_0891:
					num6 = num5;
					num = 17;
					continue;
					IL_097f:
					obj6 = obj7;
					num = 0;
					continue;
					IL_08c9:
					obj5 = obj3;
					num = 20;
					continue;
					IL_06ac:
					num = 8;
					continue;
					IL_0941:
					unitId2 = num7;
					reference8 = ref reference5;
					scene10 = scene7;
					eventSystem10 = eventSystem7;
					num = 14;
					continue;
					IL_09bf:
					unitId3 = num8;
					reference9 = ref reference7;
					scene11 = scene9;
					eventSystem11 = eventSystem9;
					num = 33;
					continue;
					IL_0444:
					num = 22;
					continue;
				}
				break;
			}
			TraceRt.E0((29275553));
			goto IL_084e;
		}

		private static void DispatchPSkillEvent(GS_TacticTriggerSuccess self, VGame.Battle.Model.BuffGraph buff, EPSkillEvent evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0034:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (buff != null)
					{
						goto IL_0025;
					}
					return;
				case 0:
				{
					PassiveSkillInstance ownerSkill = buff.buff.ownerSkill;
					((EventDispatcherComponent)(((Entity)(((Node)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PSkillEvent
					{
						slotType = ((PassiveSkillInstance)(ownerSkill)).slotType,
						owner = buff.buff.owner,
						skillID = ((PassiveSkillInstance)(ownerSkill)).skillID,
						level = ((PassiveSkillInstance)(ownerSkill)).level,
						pSkillEvent = evt
					}));
					return;
				}
				}
				break;
				IL_0025:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Multiply((1917488749), (-1929662017))));
			goto IL_0034;
		}
	}
}
