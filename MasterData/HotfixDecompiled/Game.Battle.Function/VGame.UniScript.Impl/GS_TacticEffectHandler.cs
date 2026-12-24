namespace VGame.UniScript.Impl
{
	public class GS_TacticEffectHandler : AFlowNodeHandler<GS_TacticEffect>
	{
		public override void RegisterPorts(GS_TacticEffect self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00b1;
			IL_00b1:
			num = 7;
			goto IL_000b;
			IL_000b:
			GS_TacticEffect gS_TacticEffect3 = default;
			ValueInput<bool> valueInput2 = default;
			GS_TacticEffect gS_TacticEffect4 = default;
			ValueInput<IUniAgent> valueInput3 = default;
			GS_TacticEffect gS_TacticEffect = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_TacticEffect gS_TacticEffect2;
				ValueInput<bool> valueInput;
				GS_TacticEffect gS_TacticEffect5;
				ValueInput<IUniAgent> valueInput4;
				GS_TacticEffect gS_TacticEffect6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 4:
					gS_TacticEffect2 = gS_TacticEffect3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (122829491));
					goto IL_0134;
				case 1:
					gS_TacticEffect5 = gS_TacticEffect4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (501352340));
					goto IL_014f;
				case 5:
					gS_TacticEffect6 = gS_TacticEffect;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (475742553));
					goto IL_016c;
				case 0:
					gS_TacticEffect4.owner = valueInput3;
					gS_TacticEffect6 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)("out"));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_TacticEffect = gS_TacticEffect6;
						num = 5;
						continue;
					}
					goto IL_016c;
				case 2:
					gS_TacticEffect3.success = valueInput2;
					gS_TacticEffect5 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<IUniAgent>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_TacticEffect4 = gS_TacticEffect5;
						num = 1;
						continue;
					}
					goto IL_014f;
				case 7:
					gS_TacticEffect2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<bool>((string)("Success"), (string)("Success"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_TacticEffect3 = gS_TacticEffect2;
						num = 4;
						continue;
					}
					goto IL_0134;
				case 3:
					{
						gS_TacticEffect.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_014f:
					valueInput3 = valueInput4;
					gS_TacticEffect4 = gS_TacticEffect5;
					num = 0;
					continue;
					IL_0134:
					valueInput2 = valueInput;
					gS_TacticEffect3 = gS_TacticEffect2;
					num = 2;
					continue;
					IL_016c:
					flowOutput = flowOutput2;
					gS_TacticEffect = gS_TacticEffect6;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((421434182));
			goto IL_00b1;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 16;
				goto IL_000b;
			}
			goto IL_047e;
			IL_047e:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_TacticEffect gS_TacticEffect19 = default;
			Entity entity = default;
			TeamEntity teamEntity = default;
			GS_TacticEffect gS_TacticEffect22 = default;
			GS_TacticEffect gS_TacticEffect13 = default;
			object obj3 = default;
			GS_TacticEffect gS_TacticEffect17 = default;
			EventSystem eventSystem15 = default;
			Scene scene15 = default;
			ref Evt_MacroShowEffect reference11 = default;
			Unit unit = default;
			GS_TacticEffect gS_TacticEffect15 = default;
			EventSystem eventSystem13 = default;
			Scene scene13 = default;
			ref Evt_MacroShowEffect reference9 = default;
			GS_TacticEffect gS_TacticEffect = default;
			Evt_MacroShowEffect evt_MacroShowEffect = default;
			GS_TacticEffect gS_TacticEffect5 = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_MacroShowEffect reference2 = default;
			int unitId = default;
			ref Evt_MacroShowEffect reference3 = default;
			Scene scene6 = default;
			EventSystem eventSystem6 = default;
			GS_TacticEffect gS_TacticEffect6 = default;
			GS_TacticEffect gS_TacticEffect7 = default;
			EventSystem eventSystem7 = default;
			Scene scene7 = default;
			ref Evt_MacroShowEffect reference4 = default;
			int unitId2 = default;
			Unit unit2 = default;
			GS_TacticEffect gS_TacticEffect12 = default;
			GS_TacticEffect gS_TacticEffect23 = default;
			EventSystem eventSystem18 = default;
			Scene scene18 = default;
			ref Evt_MacroShowEffect reference12 = default;
			int unitId4 = default;
			GS_TacticEffect gS_TacticEffect3 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_MacroShowEffect reference = default;
			GS_TacticEffect gS_TacticEffect11 = default;
			EventSystem eventSystem11 = default;
			Scene scene11 = default;
			ref Evt_MacroShowEffect reference7 = default;
			int unitId3 = default;
			while (true)
			{
				object obj;
				object obj2;
				GS_TacticEffect gS_TacticEffect8;
				EventSystem eventSystem8;
				Scene scene8;
				ref Evt_MacroShowEffect reference5;
				int num2;
				GS_TacticEffect gS_TacticEffect14;
				EventSystem eventSystem12;
				Scene scene12;
				ref Evt_MacroShowEffect reference8;
				int num4;
				GS_TacticEffect gS_TacticEffect10;
				GS_TacticEffect gS_TacticEffect21;
				object obj4;
				GS_TacticEffect gS_TacticEffect16;
				EventSystem eventSystem14;
				Scene scene14;
				ref Evt_MacroShowEffect reference10;
				int num5;
				GS_TacticEffect gS_TacticEffect9;
				EventSystem eventSystem9;
				Scene scene9;
				ref Evt_MacroShowEffect reference6;
				int num3;
				switch (num)
				{
				case 10:
				{
					GS_TacticEffect gS_TacticEffect24 = gS_TacticEffect19;
					TeamEntity obj5 = entity as TeamEntity;
					if (obj5 == null)
					{
						teamEntity = obj5;
						gS_TacticEffect22 = gS_TacticEffect24;
						num = 3;
					}
					else
					{
						teamEntity = obj5;
						gS_TacticEffect22 = gS_TacticEffect24;
						num = 13;
					}
					continue;
				}
				case 11:
					obj = gS_TacticEffect13;
					obj2 = obj3 as Unit;
					goto IL_04c5;
				case 7:
					gS_TacticEffect8 = gS_TacticEffect17;
					eventSystem8 = eventSystem15;
					scene8 = scene15;
					reference5 = ref reference11;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_05a4;
				case 22:
					gS_TacticEffect14 = gS_TacticEffect15;
					eventSystem12 = eventSystem13;
					scene12 = scene13;
					reference8 = ref reference9;
					num4 = 0;
					goto IL_05df;
				case 14:
				{
					GS_TacticEffect gS_TacticEffect20 = gS_TacticEffect;
					EventSystem eventSystem16 = Singleton<EventSystem>.Instance;
					Scene scene16 = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference11 = ref evt_MacroShowEffect;
						scene15 = scene16;
						eventSystem15 = eventSystem16;
						gS_TacticEffect17 = gS_TacticEffect20;
						num = 0;
					}
					else
					{
						reference11 = ref evt_MacroShowEffect;
						scene15 = scene16;
						eventSystem15 = eventSystem16;
						gS_TacticEffect17 = gS_TacticEffect20;
						num = 7;
					}
					continue;
				}
				case 17:
				{
					GS_TacticEffect gS_TacticEffect4 = gS_TacticEffect5;
					EventSystem eventSystem3 = eventSystem4;
					Scene scene3 = scene4;
					reference2.UnitId = unitId;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_success_01.prefab";
					evt_MacroShowEffect.mode = 1;
					evt_MacroShowEffect.pointID = 1;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem3)).PublishPresentation((Scene)(scene3), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference3 = ref evt_MacroShowEffect;
						scene6 = scene5;
						eventSystem6 = eventSystem5;
						gS_TacticEffect6 = gS_TacticEffect4;
						num = 20;
					}
					else
					{
						reference3 = ref evt_MacroShowEffect;
						scene6 = scene5;
						eventSystem6 = eventSystem5;
						gS_TacticEffect6 = gS_TacticEffect4;
						num = 5;
					}
					continue;
				}
				case 15:
				{
					GS_TacticEffect gS_TacticEffect25 = gS_TacticEffect7;
					EventSystem eventSystem19 = eventSystem7;
					Scene scene19 = scene7;
					reference4.UnitId = unitId2;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_fail_02.prefab";
					evt_MacroShowEffect.mode = 1;
					evt_MacroShowEffect.pointID = ExprUtility.Xor((-2097817526), (-2097817525));
					evt_MacroShowEffect.follow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((EventSystem)(eventSystem19)).PublishPresentation((Scene)(scene19), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					EventSystem eventSystem20 = Singleton<EventSystem>.Instance;
					Scene scene20 = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference9 = ref evt_MacroShowEffect;
						scene13 = scene20;
						eventSystem13 = eventSystem20;
						gS_TacticEffect15 = gS_TacticEffect25;
						num = 22;
					}
					else
					{
						reference9 = ref evt_MacroShowEffect;
						scene13 = scene20;
						eventSystem13 = eventSystem20;
						gS_TacticEffect15 = gS_TacticEffect25;
						num = 6;
					}
					continue;
				}
				case 4:
					obj = ((Flow*)((nint)(&f)))->node as GS_TacticEffect;
					entity = ((ValueInput<IUniAgent>)(((GS_TacticEffect)obj).owner)).value as Entity;
					obj2 = entity as Unit;
					if (obj2 == null)
					{
						unit2 = (Unit)obj2;
						gS_TacticEffect19 = (GS_TacticEffect)obj;
						num = 10;
						continue;
					}
					goto IL_04c5;
				case 1:
					gS_TacticEffect10 = gS_TacticEffect12;
					if (entity != null)
					{
						gS_TacticEffect = gS_TacticEffect10;
						num = 14;
						continue;
					}
					goto IL_05f4;
				case 13:
					gS_TacticEffect21 = gS_TacticEffect22;
					obj4 = ((Entity)(teamEntity)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_04b6;
				case 20:
					gS_TacticEffect16 = gS_TacticEffect6;
					eventSystem14 = eventSystem6;
					scene14 = scene6;
					reference10 = ref reference3;
					num5 = 0;
					goto IL_054f;
				case 21:
				{
					gS_TacticEffect10 = gS_TacticEffect23;
					EventSystem eventSystem17 = eventSystem18;
					Scene scene17 = scene18;
					reference12.UnitId = unitId4;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_strategy_success_02.prefab";
					evt_MacroShowEffect.mode = 3;
					evt_MacroShowEffect.pointID = 2;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem17)).PublishPresentation((Scene)(scene17), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					goto IL_05f4;
				}
				case 2:
					gS_TacticEffect9 = gS_TacticEffect3;
					eventSystem9 = eventSystem2;
					scene9 = scene2;
					reference6 = ref reference;
					num3 = 0;
					goto IL_0514;
				case 3:
					gS_TacticEffect21 = gS_TacticEffect22;
					obj4 = null;
					goto IL_04b6;
				case 8:
				{
					GS_TacticEffect gS_TacticEffect18 = gS_TacticEffect19;
					unit = unit2;
					if (((ValueInput<bool>)(gS_TacticEffect18.success)).value)
					{
						gS_TacticEffect12 = gS_TacticEffect18;
						num = 23;
					}
					else
					{
						gS_TacticEffect12 = gS_TacticEffect18;
						num = 1;
					}
					continue;
				}
				case 0:
					gS_TacticEffect8 = gS_TacticEffect17;
					eventSystem8 = eventSystem15;
					scene8 = scene15;
					reference5 = ref reference11;
					num2 = 0;
					goto IL_05a4;
				case 5:
					gS_TacticEffect16 = gS_TacticEffect6;
					eventSystem14 = eventSystem6;
					scene14 = scene6;
					reference10 = ref reference3;
					num5 = ((Unit)(unit)).LogicId;
					goto IL_054f;
				case 6:
					gS_TacticEffect14 = gS_TacticEffect15;
					eventSystem12 = eventSystem13;
					scene12 = scene13;
					reference8 = ref reference9;
					num4 = ((Unit)(unit)).LogicId;
					goto IL_05df;
				case 23:
					gS_TacticEffect10 = gS_TacticEffect12;
					if (entity != null)
					{
						gS_TacticEffect = gS_TacticEffect10;
						num = 12;
						continue;
					}
					goto IL_05f4;
				case 18:
				{
					gS_TacticEffect10 = gS_TacticEffect11;
					EventSystem eventSystem10 = eventSystem11;
					Scene scene10 = scene11;
					reference7.UnitId = unitId3;
					evt_MacroShowEffect.res = "Effects/fx_common_inbattle_buff_fail_02.prefab";
					evt_MacroShowEffect.mode = 3;
					evt_MacroShowEffect.pointID = 2;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem10)).PublishPresentation((Scene)(scene10), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					goto IL_05f4;
				}
				case 19:
					gS_TacticEffect9 = gS_TacticEffect3;
					eventSystem9 = eventSystem2;
					scene9 = scene2;
					reference6 = ref reference;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_0514;
				case 12:
				{
					GS_TacticEffect gS_TacticEffect2 = gS_TacticEffect;
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(entity)).DomainScene();
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference = ref evt_MacroShowEffect;
						scene2 = scene;
						eventSystem2 = eventSystem;
						gS_TacticEffect3 = gS_TacticEffect2;
						num = 2;
					}
					else
					{
						reference = ref evt_MacroShowEffect;
						scene2 = scene;
						eventSystem2 = eventSystem;
						gS_TacticEffect3 = gS_TacticEffect2;
						num = 19;
					}
					continue;
				}
				case 9:
					{
						((FlowOutput)(gS_TacticEffect.output)).Call((f));
						return;
					}
					IL_05a4:
					unitId2 = num2;
					reference4 = ref reference5;
					scene7 = scene8;
					eventSystem7 = eventSystem8;
					gS_TacticEffect7 = gS_TacticEffect8;
					num = 15;
					continue;
					IL_04c5:
					unit2 = (Unit)obj2;
					gS_TacticEffect19 = (GS_TacticEffect)obj;
					num = 8;
					continue;
					IL_0514:
					unitId = num3;
					reference2 = ref reference6;
					scene4 = scene9;
					eventSystem4 = eventSystem9;
					gS_TacticEffect5 = gS_TacticEffect9;
					num = 17;
					continue;
					IL_054f:
					unitId4 = num5;
					reference12 = ref reference10;
					scene18 = scene14;
					eventSystem18 = eventSystem14;
					gS_TacticEffect23 = gS_TacticEffect16;
					num = 21;
					continue;
					IL_04b6:
					obj3 = obj4;
					gS_TacticEffect13 = gS_TacticEffect21;
					num = 11;
					continue;
					IL_05f4:
					gS_TacticEffect = gS_TacticEffect10;
					num = 9;
					continue;
					IL_05df:
					unitId3 = num4;
					reference7 = ref reference8;
					scene11 = scene12;
					eventSystem11 = eventSystem12;
					gS_TacticEffect11 = gS_TacticEffect14;
					num = 18;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1658664675), (1639683455))));
			goto IL_047e;
		}
	}
}
