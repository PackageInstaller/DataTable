namespace VGame.UniScript.Impl
{
	public class GS_AddNumericHandler : AFlowNodeHandler<GS_AddNumeric>
	{
		public override void RegisterPorts(GS_AddNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0158;
			IL_0158:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_AddNumeric gS_AddNumeric8 = default;
			ValueInput<Unit> valueInput6 = default;
			ValueInput<ENumericId> valueInput4 = default;
			GS_AddNumeric gS_AddNumeric6 = default;
			ValueInput<FP> valueInput = default;
			GS_AddNumeric gS_AddNumeric2 = default;
			GS_AddNumeric gS_AddNumeric = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_AddNumeric gS_AddNumeric5;
				ValueInput<ENumericId> valueInput3;
				GS_AddNumeric gS_AddNumeric4;
				ValueInput<FP> valueInput2;
				GS_AddNumeric gS_AddNumeric7;
				ValueInput<Unit> valueInput5;
				GS_AddNumeric gS_AddNumeric3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 5:
					gS_AddNumeric8.target = valueInput6;
					gS_AddNumeric5 = flowNode;
					valueInput3 = ((FlowNode)(flowNode)).AddValueInput<ENumericId>((string)("numeric"), (string)("numeric"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_AddNumeric6 = gS_AddNumeric5;
						num = 9;
						continue;
					}
					goto IL_01b3;
				case 7:
					gS_AddNumeric6.numeric = valueInput4;
					gS_AddNumeric4 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<FP>((string)("量"), (string)("amount"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_AddNumeric2 = gS_AddNumeric4;
						num = 6;
						continue;
					}
					goto IL_01d0;
				case 6:
					gS_AddNumeric4 = gS_AddNumeric2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (ExprUtility.Multiply((692374221), (62195074))));
					goto IL_01d0;
				case 8:
					gS_AddNumeric7 = flowNode;
					valueInput5 = ((FlowNode)(flowNode)).AddValueInput<Unit>((string)("目标"), (string)("target"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_AddNumeric8 = gS_AddNumeric7;
						num = 1;
						continue;
					}
					goto IL_0198;
				case 2:
					gS_AddNumeric3 = gS_AddNumeric;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (239610828));
					goto IL_01ee;
				case 1:
					gS_AddNumeric7 = gS_AddNumeric8;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (183626617));
					goto IL_0198;
				case 9:
					gS_AddNumeric5 = gS_AddNumeric6;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (241940048));
					goto IL_01b3;
				case 0:
					gS_AddNumeric2.amount = valueInput;
					gS_AddNumeric3 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddNumeric = gS_AddNumeric3;
						num = 2;
						continue;
					}
					goto IL_01ee;
				case 3:
					{
						gS_AddNumeric.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01d0:
					valueInput = valueInput2;
					gS_AddNumeric2 = gS_AddNumeric4;
					num = 0;
					continue;
					IL_01ee:
					flowOutput = flowOutput2;
					gS_AddNumeric = gS_AddNumeric3;
					num = 3;
					continue;
					IL_0198:
					valueInput6 = valueInput5;
					gS_AddNumeric8 = gS_AddNumeric7;
					num = 5;
					continue;
					IL_01b3:
					valueInput4 = valueInput3;
					gS_AddNumeric6 = gS_AddNumeric5;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((0x281A5AC7 ^ 700966211));
			goto IL_0158;
		}

		private unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_00e2;
			IL_00e2:
			num = 3;
			goto IL_0009;
			IL_0009:
			GS_AddNumeric gS_AddNumeric = default;
			NumericComponent numericComponent = default;
			ENumericId eNumericId = default;
			Numeric numeric = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					gS_AddNumeric = ((Flow*)((nint)(&flow)))->node as GS_AddNumeric;
					numericComponent = ((Entity)(((ValueInput<Unit>)(gS_AddNumeric.target)).value)).GetComponent<NumericComponent>();
					eNumericId = ((ValueInput<ENumericId>)(gS_AddNumeric.numeric)).value;
					numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)((ValueInput<ENumericId>)(gS_AddNumeric.numeric)).value));
					if (numeric != null)
					{
						num = 0;
						continue;
					}
					goto IL_002d;
				case 1:
				{
					FP fP2 = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId))) + (((ValueInput<FP>)(gS_AddNumeric.amount)).value);
					((NumericComponent)(numericComponent)).Set((ENumericId)((int)eNumericId), (fP2));
					goto IL_002d;
				}
				case 0:
					num = ((((Numeric)(numeric)).Type != ENumericType.Dynamic) ? 5 : 1);
					continue;
				case 5:
				{
					FP fP = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId))) + (((ValueInput<FP>)(gS_AddNumeric.amount)).value);
					((NumericComponent)(numericComponent)).Set((ENumericId)((int)((ValueInput<ENumericId>)(gS_AddNumeric.numeric)).value), (fP));
					goto IL_002d;
				}
				case 2:
					{
						((FlowOutput)(gS_AddNumeric.output)).Call((flow));
						return;
					}
					IL_002d:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((373203048));
			goto IL_00e2;
		}
	}
}
