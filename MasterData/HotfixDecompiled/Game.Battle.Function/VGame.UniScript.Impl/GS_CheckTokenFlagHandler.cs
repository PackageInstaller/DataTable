namespace VGame.UniScript.Impl
{
	public class GS_CheckTokenFlagHandler : AFlowNodeHandler<GS_CheckTokenFlag>
	{
		public override void RegisterPorts(GS_CheckTokenFlag flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 4;
			goto IL_000b;
			IL_000b:
			ValueInput<ETokenType> valueInput4 = default;
			GS_CheckTokenFlag gS_CheckTokenFlag8 = default;
			GS_CheckTokenFlag gS_CheckTokenFlag3 = default;
			ValueInput<ETokenFlag> valueInput2 = default;
			FlowOutput flowOutput3 = default;
			GS_CheckTokenFlag gS_CheckTokenFlag5 = default;
			GS_CheckTokenFlag gS_CheckTokenFlag = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_CheckTokenFlag gS_CheckTokenFlag7;
				ValueInput<ETokenType> valueInput3;
				GS_CheckTokenFlag gS_CheckTokenFlag4;
				FlowOutput flowOutput2;
				GS_CheckTokenFlag gS_CheckTokenFlag6;
				FlowOutput flowOutput4;
				GS_CheckTokenFlag gS_CheckTokenFlag2;
				ValueInput<ETokenFlag> valueInput;
				switch (num)
				{
				case 4:
					gS_CheckTokenFlag7 = flowNode;
					valueInput3 = ((FlowNode)(flowNode)).AddValueInput<ETokenType>((string)("Type"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_CheckTokenFlag8 = gS_CheckTokenFlag7;
						num = 6;
						continue;
					}
					goto IL_019e;
				case 2:
					gS_CheckTokenFlag3.flag = valueInput2;
					gS_CheckTokenFlag4 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_CheckTokenFlag5 = gS_CheckTokenFlag4;
						num = 7;
						continue;
					}
					goto IL_01d6;
				case 8:
					gS_CheckTokenFlag6 = gS_CheckTokenFlag;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (ExprUtility.Add((1089720015), (-777987715))));
					goto IL_01f4;
				case 9:
					gS_CheckTokenFlag8.type = valueInput4;
					gS_CheckTokenFlag2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<ETokenFlag>((string)("Flag"), (string)("Flag"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_CheckTokenFlag3 = gS_CheckTokenFlag2;
						num = 5;
						continue;
					}
					goto IL_01b9;
				case 6:
					gS_CheckTokenFlag7 = gS_CheckTokenFlag8;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (166526690));
					goto IL_019e;
				case 0:
					gS_CheckTokenFlag5.truePort = flowOutput3;
					gS_CheckTokenFlag6 = flowNode;
					flowOutput4 = ((FlowNode)(flowNode)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						gS_CheckTokenFlag = gS_CheckTokenFlag6;
						num = 8;
						continue;
					}
					goto IL_01f4;
				case 7:
					gS_CheckTokenFlag4 = gS_CheckTokenFlag5;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (28319506));
					goto IL_01d6;
				case 5:
					gS_CheckTokenFlag2 = gS_CheckTokenFlag3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (25451257));
					goto IL_01b9;
				case 3:
					{
						gS_CheckTokenFlag.falsePort = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01d6:
					flowOutput3 = flowOutput2;
					gS_CheckTokenFlag5 = gS_CheckTokenFlag4;
					num = 0;
					continue;
					IL_01b9:
					valueInput2 = valueInput;
					gS_CheckTokenFlag3 = gS_CheckTokenFlag2;
					num = 2;
					continue;
					IL_01f4:
					flowOutput = flowOutput4;
					gS_CheckTokenFlag = gS_CheckTokenFlag6;
					num = 3;
					continue;
					IL_019e:
					valueInput4 = valueInput3;
					gS_CheckTokenFlag8 = gS_CheckTokenFlag7;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((48336166));
			goto IL_003e;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			GS_CheckTokenFlag gS_CheckTokenFlag = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					gS_CheckTokenFlag = ((Flow*)((nint)(&flow)))->node as GS_CheckTokenFlag;
					CToken cToken = ((ETokenType)((int)((ValueInput<ETokenType>)(gS_CheckTokenFlag.type)).value)).GetTokenCfg((0));
					num = (((((CToken)(cToken)).TokenFlag & ((ValueInput<ETokenFlag>)(gS_CheckTokenFlag.flag)).value) != ((CToken)(cToken)).TokenFlag) ? 2 : 1);
					continue;
				}
				case 1:
					((FlowOutput)(gS_CheckTokenFlag.truePort)).Call((flow));
					return;
				case 2:
					((FlowOutput)(gS_CheckTokenFlag.falsePort)).Call((flow));
					return;
				}
				break;
			}
			TraceRt.E0((143339673));
			goto IL_0020;
		}
	}
}
