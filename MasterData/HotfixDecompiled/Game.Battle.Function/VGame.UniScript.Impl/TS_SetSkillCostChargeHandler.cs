namespace VGame.UniScript.Impl
{
	public class TS_SetSkillCostChargeHandler : AFlowNodeHandler<TS_SetSkillCostCharge>
	{
		public override void RegisterPorts(TS_SetSkillCostCharge node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00ab;
			IL_00ab:
			num = 9;
			goto IL_000b;
			IL_000b:
			TS_SetSkillCostCharge tS_SetSkillCostCharge5 = default;
			ValueInput<int> valueInput4 = default;
			ValueInput<bool> valueInput5 = default;
			TS_SetSkillCostCharge tS_SetSkillCostCharge7 = default;
			TS_SetSkillCostCharge tS_SetSkillCostCharge = default;
			FlowOutput flowOutput = default;
			ValueInput<int> valueInput2 = default;
			TS_SetSkillCostCharge tS_SetSkillCostCharge3 = default;
			while (true)
			{
				TS_SetSkillCostCharge tS_SetSkillCostCharge8;
				ValueInput<bool> valueInput6;
				TS_SetSkillCostCharge tS_SetSkillCostCharge6;
				FlowOutput flowOutput2;
				TS_SetSkillCostCharge tS_SetSkillCostCharge4;
				ValueInput<int> valueInput3;
				TS_SetSkillCostCharge tS_SetSkillCostCharge2;
				ValueInput<int> valueInput;
				switch (num)
				{
				case 8:
					tS_SetSkillCostCharge5.Value = valueInput4;
					tS_SetSkillCostCharge8 = node;
					valueInput6 = ((FlowNode)(node)).AddValueInput<bool>((string)("直接设为该值"), (string)("isOverride"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						tS_SetSkillCostCharge7 = tS_SetSkillCostCharge8;
						num = 5;
						continue;
					}
					goto IL_01c7;
				case 2:
					tS_SetSkillCostCharge6 = tS_SetSkillCostCharge;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (335203880));
					goto IL_01e5;
				case 7:
					tS_SetSkillCostCharge4 = tS_SetSkillCostCharge5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (238989382));
					goto IL_01aa;
				case 5:
					tS_SetSkillCostCharge8 = tS_SetSkillCostCharge7;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (507125823 ^ 0x93AC223));
					goto IL_01c7;
				case 9:
					tS_SetSkillCostCharge2 = node;
					valueInput = ((FlowNode)(node)).AddValueInput<int>((string)("技能ID"), (string)("skillID"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_SetSkillCostCharge3 = tS_SetSkillCostCharge2;
						num = 4;
						continue;
					}
					goto IL_018f;
				case 6:
					tS_SetSkillCostCharge7.IsOverride = valueInput5;
					tS_SetSkillCostCharge6 = node;
					flowOutput2 = ((FlowNode)(node)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SetSkillCostCharge = tS_SetSkillCostCharge6;
						num = 2;
						continue;
					}
					goto IL_01e5;
				case 0:
					tS_SetSkillCostCharge3.SkillID = valueInput2;
					tS_SetSkillCostCharge4 = node;
					valueInput3 = ((FlowNode)(node)).AddValueInput<int>((string)("使用充能值"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						tS_SetSkillCostCharge5 = tS_SetSkillCostCharge4;
						num = 7;
						continue;
					}
					goto IL_01aa;
				case 4:
					tS_SetSkillCostCharge2 = tS_SetSkillCostCharge3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (42850828));
					goto IL_018f;
				case 3:
					{
						tS_SetSkillCostCharge.output = flowOutput;
						((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Execute)), (string)(""));
						return;
					}
					IL_01e5:
					flowOutput = flowOutput2;
					tS_SetSkillCostCharge = tS_SetSkillCostCharge6;
					num = 3;
					continue;
					IL_01c7:
					valueInput5 = valueInput6;
					tS_SetSkillCostCharge7 = tS_SetSkillCostCharge8;
					num = 6;
					continue;
					IL_018f:
					valueInput2 = valueInput;
					tS_SetSkillCostCharge3 = tS_SetSkillCostCharge2;
					num = 0;
					continue;
					IL_01aa:
					valueInput4 = valueInput3;
					tS_SetSkillCostCharge5 = tS_SetSkillCostCharge4;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((1698282333 ^ 0x717D3C57));
			goto IL_00ab;
		}

		private unsafe static void Execute(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0044;
			IL_0044:
			num = 2;
			goto IL_000c;
			IL_000c:
			TS_SetSkillCostCharge tS_SetSkillCostCharge = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			object obj2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			Entity entity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = null;
					goto IL_01ce;
				case 9:
					num = (((ValueInput<bool>)(tS_SetSkillCostCharge.IsOverride)).value ? 8 : 4);
					continue;
				case 0:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_01ce;
				case 10:
					unit = (Unit)obj2;
					if (unit != null)
					{
						num = 5;
						continue;
					}
					goto IL_004d;
				case 5:
					passiveSkillInstance = ((Entity)(unit)).TryGetFirstPassiveSkill((((ValueInput<int>)(tS_SetSkillCostCharge.SkillID)).value));
					if (passiveSkillInstance != null)
					{
						num = 9;
						continue;
					}
					goto IL_004d;
				case 1:
				{
					TeamEntity obj3 = entity as TeamEntity;
					if (obj3 == null)
					{
						teamEntity = obj3;
						num = 3;
					}
					else
					{
						teamEntity = obj3;
						num = 0;
					}
					continue;
				}
				case 8:
					((PassiveSkillInstance)(passiveSkillInstance)).SetCostCharge(((((ValueInput<int>)(tS_SetSkillCostCharge.Value)).value)));
					goto IL_004d;
				case 2:
					tS_SetSkillCostCharge = ((Flow*)((nint)(&flow)))->node as TS_SetSkillCostCharge;
					entity = ((ATargetScriptBase)(tS_SetSkillCostCharge)).Owner<Entity>();
					obj = entity as Unit;
					if (obj == null)
					{
						obj2 = obj;
						num = 1;
						continue;
					}
					goto IL_01ce;
				case 4:
					((PassiveSkillInstance)(passiveSkillInstance)).AddCostCharge(((((ValueInput<int>)(tS_SetSkillCostCharge.Value)).value)));
					goto IL_004d;
				case 6:
					{
						((FlowOutput)(tS_SetSkillCostCharge.output)).Call((flow));
						return;
					}
					IL_004d:
					num = 6;
					continue;
					IL_01ce:
					obj2 = obj;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((415506827));
			goto IL_0044;
		}
	}
}
