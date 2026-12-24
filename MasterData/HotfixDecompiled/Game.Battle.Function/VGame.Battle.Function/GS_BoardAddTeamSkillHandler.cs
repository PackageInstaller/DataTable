namespace VGame.Battle.Function
{
	public class GS_BoardAddTeamSkillHandler : AFlowNodeHandler<GS_BoardAddTeamSkill>
	{
		public override void RegisterPorts(GS_BoardAddTeamSkill flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_011c;
			IL_011c:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_BoardAddTeamSkill gS_BoardAddTeamSkill4 = default;
			ValueInput<int> valueInput3 = default;
			FlowOutput flowOutput = default;
			GS_BoardAddTeamSkill gS_BoardAddTeamSkill = default;
			GS_BoardAddTeamSkill gS_BoardAddTeamSkill3 = default;
			ValueInput<int> valueInput2 = default;
			ValueInput<int> valueInput6 = default;
			GS_BoardAddTeamSkill gS_BoardAddTeamSkill7 = default;
			while (true)
			{
				GS_BoardAddTeamSkill gS_BoardAddTeamSkill5;
				ValueInput<int> valueInput4;
				GS_BoardAddTeamSkill gS_BoardAddTeamSkill8;
				FlowOutput flowOutput2;
				GS_BoardAddTeamSkill gS_BoardAddTeamSkill6;
				ValueInput<int> valueInput5;
				GS_BoardAddTeamSkill gS_BoardAddTeamSkill2;
				ValueInput<int> valueInput;
				switch (num)
				{
				case 5:
					gS_BoardAddTeamSkill5 = gS_BoardAddTeamSkill4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (291041997));
					goto IL_01e5;
				case 7:
					gS_BoardAddTeamSkill4.level = valueInput3;
					gS_BoardAddTeamSkill8 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_BoardAddTeamSkill = gS_BoardAddTeamSkill8;
						num = 8;
						continue;
					}
					goto IL_0203;
				case 6:
					gS_BoardAddTeamSkill3.featureID = valueInput2;
					gS_BoardAddTeamSkill6 = flowNode;
					valueInput5 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("被动技能ID"), (string)(""));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_BoardAddTeamSkill7 = gS_BoardAddTeamSkill6;
						num = 4;
						continue;
					}
					goto IL_01c8;
				case 8:
					gS_BoardAddTeamSkill8 = gS_BoardAddTeamSkill;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Add((1226869950), (-771177353))));
					goto IL_0203;
				case 9:
					gS_BoardAddTeamSkill2 = gS_BoardAddTeamSkill3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Multiply((-1129461655), (1122610918))));
					goto IL_01ad;
				case 0:
					gS_BoardAddTeamSkill7.pskillID = valueInput6;
					gS_BoardAddTeamSkill5 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("技能等级"), (string)(""));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_BoardAddTeamSkill4 = gS_BoardAddTeamSkill5;
						num = 5;
						continue;
					}
					goto IL_01e5;
				case 4:
					gS_BoardAddTeamSkill6 = gS_BoardAddTeamSkill7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (1587135129 ^ 0x583A847F));
					goto IL_01c8;
				case 1:
					gS_BoardAddTeamSkill2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("特性ID"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_BoardAddTeamSkill3 = gS_BoardAddTeamSkill2;
						num = 9;
						continue;
					}
					goto IL_01ad;
				case 3:
					{
						gS_BoardAddTeamSkill.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01e5:
					valueInput3 = valueInput4;
					gS_BoardAddTeamSkill4 = gS_BoardAddTeamSkill5;
					num = 7;
					continue;
					IL_0203:
					flowOutput = flowOutput2;
					gS_BoardAddTeamSkill = gS_BoardAddTeamSkill8;
					num = 3;
					continue;
					IL_01ad:
					valueInput2 = valueInput;
					gS_BoardAddTeamSkill3 = gS_BoardAddTeamSkill2;
					num = 6;
					continue;
					IL_01c8:
					valueInput6 = valueInput5;
					gS_BoardAddTeamSkill7 = gS_BoardAddTeamSkill6;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((517640011));
			goto IL_011c;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			GS_BoardAddTeamSkill gS_BoardAddTeamSkill = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = gS_BoardAddTeamSkill;
					Log.Error((string)("Board Skill Owner is not Board!"));
					goto IL_008e;
				case 3:
					obj = ((Flow*)((nint)(&flow)))->node as GS_BoardAddTeamSkill;
					if (!(((Node)(obj)).graphAgent is DetailBoard))
					{
						gS_BoardAddTeamSkill = (GS_BoardAddTeamSkill)obj;
						num = 1;
						continue;
					}
					goto IL_008e;
				case 2:
					{
						((FlowOutput)(gS_BoardAddTeamSkill.output)).Call((flow));
						return;
					}
					IL_008e:
					gS_BoardAddTeamSkill = (GS_BoardAddTeamSkill)obj;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((79740768));
			goto IL_0020;
		}
	}
}
