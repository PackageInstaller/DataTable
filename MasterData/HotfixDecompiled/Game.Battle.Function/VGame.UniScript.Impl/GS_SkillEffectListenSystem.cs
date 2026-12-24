namespace VGame.UniScript.Impl
{
	public static class GS_SkillEffectListenSystem
	{
		public unsafe static void OnSkillEffect(this GS_SkillEffectListen self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0155;
			IL_0155:
			num = 6;
			goto IL_000c;
			IL_000c:
			EventSystem eventSystem10 = default;
			object obj9 = default;
			ref Evt_MacroShowEffect reference6 = default;
			int unitId2 = default;
			Evt_MacroShowEffect evt_MacroShowEffect = default;
			string res = default;
			Unit unit = default;
			EventSystem eventSystem13 = default;
			EventSystem eventSystem17 = default;
			object obj14 = default;
			ref Evt_MacroShowEffect reference5 = default;
			object obj6 = default;
			EventSystem eventSystem6 = default;
			EventSystem eventSystem9 = default;
			object obj8 = default;
			ref Evt_MacroShowEffect reference3 = default;
			object obj4 = default;
			EventSystem eventSystem4 = default;
			CBattlePoint cBattlePoint = default;
			object obj10 = default;
			EventSystem eventSystem8 = default;
			EventSystem eventSystem2 = default;
			object obj2 = default;
			ref Evt_MacroShowEffect reference = default;
			int unitId = default;
			while (true)
			{
				EventSystem eventSystem12;
				object obj11;
				EventSystem eventSystem5;
				object obj5;
				ref Evt_MacroShowEffect reference4;
				int num3;
				EventSystem eventSystem3;
				object obj3;
				ref Evt_MacroShowEffect reference2;
				int num2;
				EventSystem eventSystem7;
				object obj7;
				switch (num)
				{
				case 14:
				{
					EventSystem eventSystem14 = eventSystem10;
					object obj12 = obj9;
					reference6.UnitId = unitId2;
					evt_MacroShowEffect.res = res;
					evt_MacroShowEffect.mode = ExprUtility.Xor((-2097817526), (-2097817525));
					evt_MacroShowEffect.pointID = 3;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem14)).PublishPresentation((Scene)(obj12), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					EventSystem eventSystem15 = Singleton<EventSystem>.Instance;
					if (unit == null)
					{
						eventSystem13 = eventSystem15;
						num = 1;
					}
					else
					{
						eventSystem13 = eventSystem15;
						num = 3;
					}
					continue;
				}
				case 1:
					eventSystem12 = eventSystem13;
					obj11 = null;
					goto IL_0337;
				case 11:
				{
					EventSystem eventSystem18 = eventSystem17;
					object obj15 = obj14;
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference5 = ref evt_MacroShowEffect;
						obj6 = obj15;
						eventSystem6 = eventSystem18;
						num = 2;
					}
					else
					{
						reference5 = ref evt_MacroShowEffect;
						obj6 = obj15;
						eventSystem6 = eventSystem18;
						num = 10;
					}
					continue;
				}
				case 15:
				{
					EventSystem eventSystem16 = eventSystem9;
					object obj13 = obj8;
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference3 = ref evt_MacroShowEffect;
						obj4 = obj13;
						eventSystem4 = eventSystem16;
						num = 4;
					}
					else
					{
						reference3 = ref evt_MacroShowEffect;
						obj4 = obj13;
						eventSystem4 = eventSystem16;
						num = 5;
					}
					continue;
				}
				case 3:
					eventSystem12 = eventSystem13;
					obj11 = ((Entity)(unit)).DomainScene();
					goto IL_0337;
				case 10:
					eventSystem5 = eventSystem6;
					obj5 = obj6;
					reference4 = ref reference5;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_036b;
				case 0:
				{
					bool flag = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)30005);
					bool flag2 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)30006);
					if (!flag && !flag2)
					{
						return;
					}
					num = 7;
					continue;
				}
				case 7:
					unit = argv.Unit;
					obj10 = ((((ValueInput<BattleSkillType>)(self.skillType)).value == (BattleSkillType)(4)) ? "Effects/Eff_common_inbattle_glow_01.prefab" : "Effects/Eff_common_inbattle_glow_02.prefab");
					num = 12;
					continue;
				case 12:
				{
					res = (string)obj10;
					EventSystem eventSystem11 = Singleton<EventSystem>.Instance;
					if (unit == null)
					{
						eventSystem8 = eventSystem11;
						num = 9;
					}
					else
					{
						eventSystem8 = eventSystem11;
						num = 16;
					}
					continue;
				}
				case 4:
					eventSystem3 = eventSystem4;
					obj3 = obj4;
					reference2 = ref reference3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0307;
				case 6:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 0;
						continue;
					}
					return;
				case 9:
					eventSystem7 = eventSystem8;
					obj7 = null;
					goto IL_02d3;
				case 16:
					eventSystem7 = eventSystem8;
					obj7 = ((Entity)(unit)).DomainScene();
					goto IL_02d3;
				case 2:
					eventSystem5 = eventSystem6;
					obj5 = obj6;
					reference4 = ref reference5;
					num3 = 0;
					goto IL_036b;
				case 5:
					eventSystem3 = eventSystem4;
					obj3 = obj4;
					reference2 = ref reference3;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_0307;
				case 8:
					{
						EventSystem eventSystem = eventSystem2;
						object obj = obj2;
						reference.UnitId = unitId;
						evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_glow_03.prefab";
						evt_MacroShowEffect.mode = 3;
						evt_MacroShowEffect.pointID = 6;
						evt_MacroShowEffect.follow = (byte)(1) != 0;
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(obj), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
						return;
					}
					IL_02d3:
					obj8 = obj7;
					eventSystem9 = eventSystem7;
					num = 15;
					continue;
					IL_0307:
					unitId2 = num2;
					reference6 = ref reference2;
					obj9 = obj3;
					eventSystem10 = eventSystem3;
					num = 14;
					continue;
					IL_036b:
					unitId = num3;
					reference = ref reference4;
					obj2 = obj5;
					eventSystem2 = eventSystem5;
					num = 8;
					continue;
					IL_0337:
					obj14 = obj11;
					eventSystem17 = eventSystem12;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((417122875));
			goto IL_0155;
		}

		public static void OnSkillChangeState(this GS_SkillEffectListen self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 0;
			goto IL_0008;
			IL_0008:
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(0x4ED622A5 ^ 1322669975));
					return;
				case 0:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						goto IL_0087;
					}
					return;
				}
				break;
				IL_0087:
				num = 2;
			}
			TraceRt.E0((34230719));
			goto IL_0054;
		}

		public static void OnSkillTrigge(this GS_SkillEffectListen self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 1;
			goto IL_0008;
			IL_0008:
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						goto IL_0058;
					}
					return;
				case 2:
					((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)30003);
					return;
				}
				break;
				IL_0058:
				num = 2;
			}
			TraceRt.E0((192015016));
			goto IL_0060;
		}
	}
}
