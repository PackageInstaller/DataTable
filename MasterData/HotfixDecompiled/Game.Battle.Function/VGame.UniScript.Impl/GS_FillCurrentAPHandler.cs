namespace VGame.UniScript.Impl
{
	public class GS_FillCurrentAPHandler : AFlowNodeHandler<GS_FillCurrentAP>
	{
		public override void RegisterPorts(GS_FillCurrentAP self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0073;
			IL_0073:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_FillCurrentAP gS_FillCurrentAP3 = default;
			ValueInput<Entity> valueInput = default;
			FlowOutput flowOutput = default;
			GS_FillCurrentAP gS_FillCurrentAP = default;
			while (true)
			{
				GS_FillCurrentAP gS_FillCurrentAP4;
				ValueInput<Entity> valueInput2;
				GS_FillCurrentAP gS_FillCurrentAP2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 4:
					gS_FillCurrentAP4 = gS_FillCurrentAP3;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (42903857));
					goto IL_00e3;
				case 3:
					gS_FillCurrentAP4 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<Entity>((string)("回复目标"), (string)("回复目标"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_FillCurrentAP3 = gS_FillCurrentAP4;
						num = 4;
						continue;
					}
					goto IL_00e3;
				case 5:
					gS_FillCurrentAP3.fillTarget = valueInput;
					gS_FillCurrentAP2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_FillCurrentAP = gS_FillCurrentAP2;
						num = 0;
						continue;
					}
					goto IL_00fe;
				case 0:
					gS_FillCurrentAP2 = gS_FillCurrentAP;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (56782741));
					goto IL_00fe;
				case 2:
					{
						gS_FillCurrentAP.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00fe:
					flowOutput = flowOutput2;
					gS_FillCurrentAP = gS_FillCurrentAP2;
					num = 2;
					continue;
					IL_00e3:
					valueInput = valueInput2;
					gS_FillCurrentAP3 = gS_FillCurrentAP4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((471189238));
			goto IL_0073;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0206;
			IL_0206:
			num = 9;
			goto IL_000c;
			IL_000c:
			GS_FillCurrentAP gS_FillCurrentAP = default;
			NumericComponent numericComponent = default;
			FP fP2 = default;
			Entity entity2 = default;
			Entity entity4 = default;
			Entity entity = default;
			while (true)
			{
				Entity entity3;
				switch (num)
				{
				case 5:
					((FlowOutput)(gS_FillCurrentAP.output)).Call((f));
					return;
				case 11:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(80), (ENumericPart)(1), (fP2), (((Node)(gS_FillCurrentAP)).rootGraph));
					goto IL_01fa;
				case 9:
					gS_FillCurrentAP = ((Flow*)((nint)(&f)))->node as GS_FillCurrentAP;
					entity3 = ((ValueInput<Entity>)(gS_FillCurrentAP.fillTarget)).value;
					if (entity3 == null)
					{
						entity2 = entity3;
						num = 8;
						continue;
					}
					goto IL_022c;
				case 3:
					((FlowOutput)(gS_FillCurrentAP.output)).Call((f));
					return;
				case 0:
					entity4 = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					num = ((entity4 == null) ? 5 : 7);
					continue;
				case 7:
					numericComponent = ((Entity)(entity4)).GetComponent<NumericComponent>();
					num = ((numericComponent != null) ? 2 : 3);
					continue;
				case 2:
				{
					FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(80));
					fP2 = ((ExprUtility.Add((-2060908889), (2060908989)))) - (fP);
					if ((fP2) > (FP.Zero))
					{
						num = 11;
						continue;
					}
					goto IL_01fa;
				}
				case 8:
					entity3 = ((Node)(gS_FillCurrentAP)).GraphAgent<Entity>();
					goto IL_022c;
				case 4:
					entity = entity2;
					num = ((entity == null) ? 10 : 0);
					continue;
				case 10:
					((FlowOutput)(gS_FillCurrentAP.output)).Call((f));
					return;
				case 1:
					{
						((FlowOutput)(gS_FillCurrentAP.output)).Call((f));
						return;
					}
					IL_01fa:
					num = 1;
					continue;
					IL_022c:
					entity2 = entity3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((123341393));
			goto IL_0206;
		}
	}
}
