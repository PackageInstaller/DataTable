namespace VGame.Battle.Function
{
	public class TS_AddSkillHandler : AFlowNodeHandler<TS_AddSkill>
	{
		public override void RegisterPorts(TS_AddSkill flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00c9;
			IL_00c9:
			num = 6;
			goto IL_000b;
			IL_000b:
			TS_AddSkill tS_AddSkill5 = default;
			ValueInput<int> valueInput4 = default;
			ValueInput<int> valueInput2 = default;
			TS_AddSkill tS_AddSkill3 = default;
			FlowOutput flowOutput = default;
			TS_AddSkill tS_AddSkill = default;
			while (true)
			{
				TS_AddSkill tS_AddSkill4;
				ValueInput<int> valueInput3;
				TS_AddSkill tS_AddSkill2;
				ValueInput<int> valueInput;
				TS_AddSkill tS_AddSkill6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 5:
					tS_AddSkill4 = tS_AddSkill5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (ExprUtility.Add((-393558442), (852674487))));
					goto IL_0152;
				case 7:
					tS_AddSkill5.pskillID = valueInput4;
					tS_AddSkill2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("技能等级"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_AddSkill3 = tS_AddSkill2;
						num = 1;
						continue;
					}
					goto IL_016d;
				case 4:
					tS_AddSkill3.level = valueInput2;
					tS_AddSkill6 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_AddSkill = tS_AddSkill6;
						num = 2;
						continue;
					}
					goto IL_018a;
				case 2:
					tS_AddSkill6 = tS_AddSkill;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (6918722));
					goto IL_018a;
				case 6:
					tS_AddSkill4 = flowNode;
					valueInput3 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("被动技能ID"), (string)(""));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						tS_AddSkill5 = tS_AddSkill4;
						num = 5;
						continue;
					}
					goto IL_0152;
				case 1:
					tS_AddSkill2 = tS_AddSkill3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (462820840));
					goto IL_016d;
				case 3:
					{
						tS_AddSkill.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_016d:
					valueInput2 = valueInput;
					tS_AddSkill3 = tS_AddSkill2;
					num = 4;
					continue;
					IL_018a:
					flowOutput = flowOutput2;
					tS_AddSkill = tS_AddSkill6;
					num = 3;
					continue;
					IL_0152:
					valueInput4 = valueInput3;
					tS_AddSkill5 = tS_AddSkill4;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((26870159));
			goto IL_00c9;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0174;
			IL_0174:
			num = 4;
			goto IL_000b;
			IL_000b:
			DetailBoard detailBoard = default;
			TS_AddSkill tS_AddSkill = default;
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((DetailBoard)(detailBoard)).AddSkill((((ValueInput<int>)(tS_AddSkill.pskillID)).value), (((ValueInput<int>)(tS_AddSkill.level)).value), (IBlackboard)(((Graph)(((Node)(tS_AddSkill)).graph)).blackboard), (EAgainstTag)(0), (EPSkillSourceType)(5), (0));
					goto IL_0087;
				case 4:
					tS_AddSkill = ((Flow*)((nint)(&flow)))->node as TS_AddSkill;
					detailChess = ((ATargetScriptBase)(tS_AddSkill)).Owner<DetailChess>();
					detailBoard = ((ATargetScriptBase)(tS_AddSkill)).Owner<DetailBoard>();
					if (detailChess == null)
					{
						if (detailBoard != null)
						{
							num = 0;
							continue;
						}
						goto IL_0087;
					}
					num = 1;
					continue;
				case 1:
					((DetailChess)(detailChess)).AddSkill((((ValueInput<int>)(tS_AddSkill.pskillID)).value), (((ValueInput<int>)(tS_AddSkill.level)).value), (IBlackboard)(((Graph)(((Node)(tS_AddSkill)).graph)).blackboard), (EAgainstTag)(0), (EPSkillSourceType)(ExprUtility.Xor((-2097817526), (-2097817525))), (0));
					goto IL_0087;
				case 2:
					{
						((FlowOutput)(tS_AddSkill.output)).Call((flow));
						return;
					}
					IL_0087:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((288129456));
			goto IL_0174;
		}
	}
}
