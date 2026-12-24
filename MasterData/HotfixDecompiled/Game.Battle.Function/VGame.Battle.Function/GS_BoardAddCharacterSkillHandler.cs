namespace VGame.Battle.Function
{
	public class GS_BoardAddCharacterSkillHandler : AFlowNodeHandler<GS_BoardAddCharacterSkill>
	{
		public override void RegisterPorts(GS_BoardAddCharacterSkill flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_017b;
			IL_017b:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill7 = default;
			ValueInput<DetailChess> valueInput5 = default;
			ValueInput<int> valueInput = default;
			GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill3 = default;
			GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill5 = default;
			ValueInput<int> valueInput3 = default;
			FlowOutput flowOutput = default;
			GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill = default;
			while (true)
			{
				GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill6;
				ValueInput<int> valueInput4;
				GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill4;
				ValueInput<int> valueInput2;
				GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill8;
				ValueInput<DetailChess> valueInput6;
				GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_BoardAddCharacterSkill7.characterChess = valueInput5;
					gS_BoardAddCharacterSkill6 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("被动技能ID"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_BoardAddCharacterSkill3 = gS_BoardAddCharacterSkill6;
						num = 9;
						continue;
					}
					goto IL_01c5;
				case 4:
					gS_BoardAddCharacterSkill4 = gS_BoardAddCharacterSkill5;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (1672033680 ^ 0x6C100727));
					goto IL_01e2;
				case 1:
					gS_BoardAddCharacterSkill8 = flowNode;
					valueInput6 = ((FlowNode)(flowNode)).AddValueInput<DetailChess>((string)("角色棋子"), (string)(""));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						gS_BoardAddCharacterSkill7 = gS_BoardAddCharacterSkill8;
						num = 2;
						continue;
					}
					goto IL_01aa;
				case 2:
					gS_BoardAddCharacterSkill8 = gS_BoardAddCharacterSkill7;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (70790466));
					goto IL_01aa;
				case 5:
					gS_BoardAddCharacterSkill5.level = valueInput3;
					gS_BoardAddCharacterSkill2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_BoardAddCharacterSkill = gS_BoardAddCharacterSkill2;
						num = 7;
						continue;
					}
					goto IL_0200;
				case 9:
					gS_BoardAddCharacterSkill6 = gS_BoardAddCharacterSkill3;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Xor((-106307203), (-4226729))));
					goto IL_01c5;
				case 8:
					gS_BoardAddCharacterSkill3.pskillID = valueInput;
					gS_BoardAddCharacterSkill4 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("技能等级"), (string)(""));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_BoardAddCharacterSkill5 = gS_BoardAddCharacterSkill4;
						num = 4;
						continue;
					}
					goto IL_01e2;
				case 7:
					gS_BoardAddCharacterSkill2 = gS_BoardAddCharacterSkill;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (431381485));
					goto IL_0200;
				case 6:
					{
						gS_BoardAddCharacterSkill.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01e2:
					valueInput3 = valueInput2;
					gS_BoardAddCharacterSkill5 = gS_BoardAddCharacterSkill4;
					num = 5;
					continue;
					IL_0200:
					flowOutput = flowOutput2;
					gS_BoardAddCharacterSkill = gS_BoardAddCharacterSkill2;
					num = 6;
					continue;
					IL_01c5:
					valueInput = valueInput4;
					gS_BoardAddCharacterSkill3 = gS_BoardAddCharacterSkill6;
					num = 8;
					continue;
					IL_01aa:
					valueInput5 = valueInput6;
					gS_BoardAddCharacterSkill7 = gS_BoardAddCharacterSkill8;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((264459423));
			goto IL_017b;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_007a;
			IL_007a:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_BoardAddCharacterSkill gS_BoardAddCharacterSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ValueInput<DetailChess>)(gS_BoardAddCharacterSkill.characterChess)).value == null)
					{
						goto IL_003b;
					}
					goto IL_0043;
				case 1:
					gS_BoardAddCharacterSkill = ((Flow*)((nint)(&flow)))->node as GS_BoardAddCharacterSkill;
					if (((Node)(gS_BoardAddCharacterSkill)).graphAgent is DetailBoard)
					{
						num = 2;
						continue;
					}
					goto IL_003b;
				case 4:
					Log.Error((string)("Board Skill Owner is not Board!"));
					goto IL_0043;
				case 3:
					{
						((FlowOutput)(gS_BoardAddCharacterSkill.output)).Call((flow));
						return;
					}
					IL_0043:
					num = 3;
					continue;
					IL_003b:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((111033402));
			goto IL_007a;
		}
	}
}
