namespace VGame.Battle.Function
{
	public class TS_ChessAddCharacterFeatureHandler : AFlowNodeHandler<TS_ChessAddCharacterFeature>
	{
		public override void RegisterPorts(TS_ChessAddCharacterFeature flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0036;
			IL_0036:
			num = 4;
			goto IL_000b;
			IL_000b:
			TS_ChessAddCharacterFeature tS_ChessAddCharacterFeature6 = default;
			ValueInput<int> valueInput4 = default;
			FlowOutput flowOutput = default;
			TS_ChessAddCharacterFeature tS_ChessAddCharacterFeature = default;
			TS_ChessAddCharacterFeature tS_ChessAddCharacterFeature4 = default;
			ValueInput<int> valueInput2 = default;
			while (true)
			{
				TS_ChessAddCharacterFeature tS_ChessAddCharacterFeature5;
				ValueInput<int> valueInput3;
				TS_ChessAddCharacterFeature tS_ChessAddCharacterFeature2;
				FlowOutput flowOutput2;
				TS_ChessAddCharacterFeature tS_ChessAddCharacterFeature3;
				ValueInput<int> valueInput;
				switch (num)
				{
				case 6:
					tS_ChessAddCharacterFeature5 = tS_ChessAddCharacterFeature6;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (397570928));
					goto IL_0167;
				case 2:
					tS_ChessAddCharacterFeature6.level = valueInput4;
					tS_ChessAddCharacterFeature2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_ChessAddCharacterFeature = tS_ChessAddCharacterFeature2;
						num = 0;
						continue;
					}
					goto IL_0184;
				case 1:
					tS_ChessAddCharacterFeature3 = tS_ChessAddCharacterFeature4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (138882525));
					goto IL_014c;
				case 5:
					tS_ChessAddCharacterFeature4.pskillID = valueInput2;
					tS_ChessAddCharacterFeature5 = flowNode;
					valueInput3 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("技能等级"), (string)(""));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						tS_ChessAddCharacterFeature6 = tS_ChessAddCharacterFeature5;
						num = 6;
						continue;
					}
					goto IL_0167;
				case 4:
					tS_ChessAddCharacterFeature3 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("被动技能ID"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_ChessAddCharacterFeature4 = tS_ChessAddCharacterFeature3;
						num = 1;
						continue;
					}
					goto IL_014c;
				case 0:
					tS_ChessAddCharacterFeature2 = tS_ChessAddCharacterFeature;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (98014014));
					goto IL_0184;
				case 3:
					{
						tS_ChessAddCharacterFeature.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0184:
					flowOutput = flowOutput2;
					tS_ChessAddCharacterFeature = tS_ChessAddCharacterFeature2;
					num = 3;
					continue;
					IL_014c:
					valueInput2 = valueInput;
					tS_ChessAddCharacterFeature4 = tS_ChessAddCharacterFeature3;
					num = 5;
					continue;
					IL_0167:
					valueInput4 = valueInput3;
					tS_ChessAddCharacterFeature6 = tS_ChessAddCharacterFeature5;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((342066411));
			goto IL_0036;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 3;
			goto IL_000b;
			IL_000b:
			TS_ChessAddCharacterFeature tS_ChessAddCharacterFeature = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = ((Flow*)((nint)(&flow)))->node as TS_ChessAddCharacterFeature;
					if (((ATargetScriptBase)(obj)).Owner<DetailChess>() == null)
					{
						tS_ChessAddCharacterFeature = (TS_ChessAddCharacterFeature)obj;
						num = 0;
						continue;
					}
					goto IL_009b;
				case 0:
					obj = tS_ChessAddCharacterFeature;
					Log.Warning((string)("Chess Skill Owner is not chess!"));
					goto IL_009b;
				case 1:
					{
						((FlowOutput)(tS_ChessAddCharacterFeature.output)).Call((flow));
						return;
					}
					IL_009b:
					tS_ChessAddCharacterFeature = (TS_ChessAddCharacterFeature)obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1959265555), (2022470595))));
			goto IL_0023;
		}
	}
}
