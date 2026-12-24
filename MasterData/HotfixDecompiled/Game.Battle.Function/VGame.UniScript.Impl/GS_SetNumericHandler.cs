namespace VGame.UniScript.Impl
{
	public class GS_SetNumericHandler : AFlowNodeHandler<GS_SetNumeric>
	{
		public override void RegisterPorts(GS_SetNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_0098;
			IL_0098:
			num = 5;
			goto IL_0008;
			IL_0008:
			GS_SetNumeric gS_SetNumeric7 = default;
			ValueInput<ENumericId> valueInput5 = default;
			GS_SetNumeric gS_SetNumeric5 = default;
			ValueInput<FP> valueInput4 = default;
			GS_SetNumeric gS_SetNumeric3 = default;
			ValueInput<Unit> valueInput2 = default;
			GS_SetNumeric gS_SetNumeric = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_SetNumeric gS_SetNumeric8;
				ValueInput<ENumericId> valueInput6;
				GS_SetNumeric gS_SetNumeric4;
				ValueInput<FP> valueInput3;
				GS_SetNumeric gS_SetNumeric2;
				ValueInput<Unit> valueInput;
				GS_SetNumeric gS_SetNumeric6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 8:
					gS_SetNumeric8 = gS_SetNumeric7;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (165661557));
					goto IL_01aa;
				case 0:
					gS_SetNumeric4 = gS_SetNumeric5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (384976061));
					goto IL_01c7;
				case 4:
					gS_SetNumeric2 = gS_SetNumeric3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (126375158));
					goto IL_018f;
				case 2:
					gS_SetNumeric3.target = valueInput2;
					gS_SetNumeric8 = flowNode;
					valueInput6 = ((FlowNode)(flowNode)).AddValueInput<ENumericId>((string)("numeric"), (string)("numeric"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						gS_SetNumeric7 = gS_SetNumeric8;
						num = 8;
						continue;
					}
					goto IL_01aa;
				case 1:
					gS_SetNumeric7.numeric = valueInput5;
					gS_SetNumeric4 = flowNode;
					valueInput3 = ((FlowNode)(flowNode)).AddValueInput<FP>((string)("量"), (string)("amount"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_SetNumeric5 = gS_SetNumeric4;
						num = 0;
						continue;
					}
					goto IL_01c7;
				case 3:
					gS_SetNumeric6 = gS_SetNumeric;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (192771099));
					goto IL_01e5;
				case 7:
					gS_SetNumeric5.amount = valueInput4;
					gS_SetNumeric6 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SetNumeric = gS_SetNumeric6;
						num = 3;
						continue;
					}
					goto IL_01e5;
				case 5:
					gS_SetNumeric2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<Unit>((string)("目标"), (string)("target"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SetNumeric3 = gS_SetNumeric2;
						num = 4;
						continue;
					}
					goto IL_018f;
				case 6:
					{
						gS_SetNumeric.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01c7:
					valueInput4 = valueInput3;
					gS_SetNumeric5 = gS_SetNumeric4;
					num = 7;
					continue;
					IL_01e5:
					flowOutput = flowOutput2;
					gS_SetNumeric = gS_SetNumeric6;
					num = 6;
					continue;
					IL_01aa:
					valueInput5 = valueInput6;
					gS_SetNumeric7 = gS_SetNumeric8;
					num = 1;
					continue;
					IL_018f:
					valueInput2 = valueInput;
					gS_SetNumeric3 = gS_SetNumeric2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((42242806));
			goto IL_0098;
		}

		private unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				GS_SetNumeric gS_SetNumeric = ((Flow*)((nint)(&flow)))->node as GS_SetNumeric;
				NumericComponent numericComponent = ((Entity)(((ValueInput<Unit>)(gS_SetNumeric.target)).value)).GetComponent<NumericComponent>();
				ENumericId eNumericId = ((ValueInput<ENumericId>)(gS_SetNumeric.numeric)).value;
				((NumericComponent)(numericComponent)).Set((ENumericId)((int)eNumericId), (((ValueInput<FP>)(gS_SetNumeric.amount)).value));
				((FlowOutput)(gS_SetNumeric.output)).Call((flow));
				return;
			}
			}
			TraceRt.E0((431797325));
			goto IL_0040;
		}
	}
}
