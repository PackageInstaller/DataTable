namespace VGame.UniScript.Impl
{
	public class GS_AddMaxPPHandler : AFlowNodeHandler<GS_AddMaxPP>
	{
		public override void RegisterPorts(GS_AddMaxPP self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_003c;
			IL_003c:
			num = 2;
			goto IL_000b;
			IL_000b:
			GS_AddMaxPP gS_AddMaxPP = default;
			FlowOutput flowOutput = default;
			GS_AddMaxPP gS_AddMaxPP3 = default;
			ValueInput<FP> valueInput2 = default;
			while (true)
			{
				GS_AddMaxPP gS_AddMaxPP4;
				FlowOutput flowOutput2;
				GS_AddMaxPP gS_AddMaxPP2;
				ValueInput<FP> valueInput;
				switch (num)
				{
				case 4:
					gS_AddMaxPP4 = gS_AddMaxPP;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((1594634002), (1105340283))));
					goto IL_0104;
				case 0:
					gS_AddMaxPP2 = gS_AddMaxPP3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (237586699));
					goto IL_00e9;
				case 3:
					gS_AddMaxPP3.percentAdd = valueInput2;
					gS_AddMaxPP4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddMaxPP = gS_AddMaxPP4;
						num = 4;
						continue;
					}
					goto IL_0104;
				case 2:
					gS_AddMaxPP2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<FP>((string)("PercentAdd"), (string)("PercentAdd"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_AddMaxPP3 = gS_AddMaxPP2;
						num = 0;
						continue;
					}
					goto IL_00e9;
				case 5:
					{
						gS_AddMaxPP.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0104:
					flowOutput = flowOutput2;
					gS_AddMaxPP = gS_AddMaxPP4;
					num = 5;
					continue;
					IL_00e9:
					valueInput2 = valueInput;
					gS_AddMaxPP3 = gS_AddMaxPP2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((395716502));
			goto IL_003c;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0009;
			}
			goto IL_004f;
			IL_004f:
			num = 0;
			goto IL_0009;
			IL_0009:
			GS_AddMaxPP gS_AddMaxPP = default;
			FP fP2 = default;
			Entity entity2 = default;
			TeamEntity teamEntity = default;
			NumericComponent numericComponent = default;
			object obj5 = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj3;
				switch (num)
				{
				case 0:
				{
					gS_AddMaxPP = ((Flow*)((nint)(&f)))->node as GS_AddMaxPP;
					fP2 = ((ValueInput<FP>)(gS_AddMaxPP.percentAdd)).value;
					Entity entity = ((Node)(gS_AddMaxPP)).GraphAgent<Entity>();
					if (entity == null)
					{
						entity2 = entity;
						num = 3;
					}
					else
					{
						entity2 = entity;
						num = 5;
					}
					continue;
				}
				case 1:
					obj4 = null;
					goto IL_017a;
				case 5:
					obj3 = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_0150;
				case 3:
					obj3 = null;
					goto IL_0150;
				case 7:
					obj4 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_017a;
				case 6:
					numericComponent = (NumericComponent)obj5;
					num = ((numericComponent == null) ? 8 : 4);
					continue;
				case 8:
					((FlowOutput)(gS_AddMaxPP.output)).Call((f));
					return;
				case 2:
				{
					TeamEntity obj = obj2 as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 1;
					}
					else
					{
						teamEntity = obj;
						num = 7;
					}
					continue;
				}
				case 4:
					{
						FP fP = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(80))) * (fP2);
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(80), (ENumericPart)(7), (fP), (((Node)(gS_AddMaxPP)).rootGraph));
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(80), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (fP), (((Node)(gS_AddMaxPP)).rootGraph));
						((FlowOutput)(gS_AddMaxPP.output)).Call((f));
						return;
					}
					IL_0150:
					obj2 = obj3;
					num = 2;
					continue;
					IL_017a:
					obj5 = obj4;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((300118789));
			goto IL_004f;
		}
	}
}
