namespace VGame.UniScript.Impl
{
	public class GS_ChargeSkillHandler : AFlowNodeHandler<GS_ChargeSkill>
	{
		public override void RegisterPorts(GS_ChargeSkill flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00cb;
			IL_00cb:
			num = 2;
			goto IL_000b;
			IL_000b:
			GS_ChargeSkill gS_ChargeSkill2 = default;
			ValueInput<int> valueInput = default;
			GS_ChargeSkill gS_ChargeSkill4 = default;
			ValueInput<bool> valueInput3 = default;
			FlowOutput flowOutput = default;
			GS_ChargeSkill gS_ChargeSkill = default;
			while (true)
			{
				GS_ChargeSkill gS_ChargeSkill6;
				ValueInput<int> valueInput4;
				GS_ChargeSkill gS_ChargeSkill5;
				FlowOutput flowOutput2;
				GS_ChargeSkill gS_ChargeSkill3;
				ValueInput<bool> valueInput2;
				switch (num)
				{
				case 4:
					gS_ChargeSkill6 = gS_ChargeSkill2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (258917728));
					goto IL_0162;
				case 5:
					gS_ChargeSkill4.IsOverride = valueInput3;
					gS_ChargeSkill5 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ChargeSkill = gS_ChargeSkill5;
						num = 1;
						continue;
					}
					goto IL_019a;
				case 2:
					((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
					gS_ChargeSkill6 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("充能值"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_ChargeSkill2 = gS_ChargeSkill6;
						num = 4;
						continue;
					}
					goto IL_0162;
				case 0:
					gS_ChargeSkill3 = gS_ChargeSkill4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (152780724));
					goto IL_017d;
				case 1:
					gS_ChargeSkill5 = gS_ChargeSkill;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (274706515));
					goto IL_019a;
				case 6:
					gS_ChargeSkill2.Value = valueInput;
					gS_ChargeSkill3 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("直接设为该值"), (string)("isOverride"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_ChargeSkill4 = gS_ChargeSkill3;
						num = 0;
						continue;
					}
					goto IL_017d;
				case 3:
					{
						gS_ChargeSkill.output = flowOutput;
						return;
					}
					IL_019a:
					flowOutput = flowOutput2;
					gS_ChargeSkill = gS_ChargeSkill5;
					num = 3;
					continue;
					IL_017d:
					valueInput3 = valueInput2;
					gS_ChargeSkill4 = gS_ChargeSkill3;
					num = 5;
					continue;
					IL_0162:
					valueInput = valueInput4;
					gS_ChargeSkill2 = gS_ChargeSkill6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((464319426));
			goto IL_00cb;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00b0;
			IL_00b0:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_ChargeSkill gS_ChargeSkill = default;
			PassiveSkillInstance ownerSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					gS_ChargeSkill = ((Flow*)((nint)(&flow)))->node as GS_ChargeSkill;
					ownerSkill = (((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph).buff.ownerSkill;
					if (ownerSkill != null)
					{
						num = 3;
						continue;
					}
					goto IL_0128;
				case 0:
					((PassiveSkillInstance)(ownerSkill)).AddCharge(((((ValueInput<int>)(gS_ChargeSkill.Value)).value)));
					goto IL_0128;
				case 3:
					num = (((ValueInput<bool>)(gS_ChargeSkill.IsOverride)).value ? 5 : 0);
					continue;
				case 5:
					((PassiveSkillInstance)(ownerSkill)).SetCharge(((((ValueInput<int>)(gS_ChargeSkill.Value)).value)));
					goto IL_0128;
				case 4:
					{
						((FlowOutput)(gS_ChargeSkill.output)).Call((flow));
						return;
					}
					IL_0128:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1240514900), (-1276263617))));
			goto IL_00b0;
		}
	}
}
