namespace VGame.UniScript.Impl
{
	public class GS_RecoverPPHandler : AFlowNodeHandler<GS_RecoverPP>
	{
		public override void RegisterPorts(GS_RecoverPP self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 0;
			goto IL_000b;
			IL_000b:
			GS_RecoverPP gS_RecoverPP4 = default;
			ValueInput<FP> valueInput3 = default;
			GS_RecoverPP gS_RecoverPP = default;
			FlowOutput flowOutput = default;
			GS_RecoverPP gS_RecoverPP3 = default;
			ValueInput<Entity> valueInput2 = default;
			while (true)
			{
				GS_RecoverPP gS_RecoverPP6;
				ValueInput<FP> valueInput4;
				GS_RecoverPP gS_RecoverPP5;
				FlowOutput flowOutput2;
				GS_RecoverPP gS_RecoverPP2;
				ValueInput<Entity> valueInput;
				switch (num)
				{
				case 3:
					gS_RecoverPP6 = gS_RecoverPP4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (502650434));
					goto IL_014f;
				case 4:
					gS_RecoverPP5 = gS_RecoverPP;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (161644977));
					goto IL_016c;
				case 5:
					gS_RecoverPP3.recoverTarget = valueInput2;
					gS_RecoverPP6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<FP>((string)("回复数值"), (string)("回复数值"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_RecoverPP4 = gS_RecoverPP6;
						num = 3;
						continue;
					}
					goto IL_014f;
				case 0:
					gS_RecoverPP2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<Entity>((string)("回复目标"), (string)("回复目标"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_RecoverPP3 = gS_RecoverPP2;
						num = 2;
						continue;
					}
					goto IL_0134;
				case 1:
					gS_RecoverPP4.recoverValue = valueInput3;
					gS_RecoverPP5 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_RecoverPP = gS_RecoverPP5;
						num = 4;
						continue;
					}
					goto IL_016c;
				case 2:
					gS_RecoverPP2 = gS_RecoverPP3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Multiply((-1521018797), (835544723))));
					goto IL_0134;
				case 6:
					{
						gS_RecoverPP.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_016c:
					flowOutput = flowOutput2;
					gS_RecoverPP = gS_RecoverPP5;
					num = 6;
					continue;
					IL_0134:
					valueInput2 = valueInput;
					gS_RecoverPP3 = gS_RecoverPP2;
					num = 5;
					continue;
					IL_014f:
					valueInput3 = valueInput4;
					gS_RecoverPP4 = gS_RecoverPP6;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((248849318));
			goto IL_0033;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0115;
			IL_0115:
			num = 1;
			goto IL_000c;
			IL_000c:
			Entity entity3 = default;
			TeamEntity teamEntity = default;
			GS_RecoverPP gS_RecoverPP = default;
			object obj5 = default;
			FP fP = default;
			NumericComponent numericComponent = default;
			object obj = default;
			Entity entity2 = default;
			while (true)
			{
				object obj3;
				object obj2;
				Entity entity4;
				switch (num)
				{
				case 0:
					obj3 = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_01b9;
				case 11:
					obj2 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_01e3;
				case 7:
					obj2 = null;
					goto IL_01e3;
				case 10:
					entity4 = ((Node)(gS_RecoverPP)).GraphAgent<Entity>();
					goto IL_018f;
				case 6:
				{
					TeamEntity obj4 = obj5 as TeamEntity;
					if (obj4 == null)
					{
						teamEntity = obj4;
						num = 7;
					}
					else
					{
						teamEntity = obj4;
						num = 11;
					}
					continue;
				}
				case 1:
				{
					gS_RecoverPP = ((Flow*)((nint)(&f)))->node as GS_RecoverPP;
					Entity entity5 = ((ValueInput<Entity>)(gS_RecoverPP.recoverTarget)).value;
					fP = ((ValueInput<FP>)(gS_RecoverPP.recoverValue)).value;
					if (entity5 != null)
					{
						entity4 = entity5;
						goto IL_018f;
					}
					num = 10;
					continue;
				}
				case 4:
					obj3 = null;
					goto IL_01b9;
				case 3:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(80), (ENumericPart)(1), (fP), (((Node)(gS_RecoverPP)).rootGraph));
					goto IL_0095;
				case 8:
					numericComponent = (NumericComponent)obj;
					if (numericComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0095;
				case 9:
				{
					Entity entity = entity2;
					if (entity == null)
					{
						entity3 = entity;
						num = 4;
					}
					else
					{
						entity3 = entity;
						num = 0;
					}
					continue;
				}
				case 2:
					{
						((FlowOutput)(gS_RecoverPP.output)).Call((f));
						return;
					}
					IL_018f:
					entity2 = entity4;
					num = 9;
					continue;
					IL_0095:
					num = 2;
					continue;
					IL_01e3:
					obj = obj2;
					num = 8;
					continue;
					IL_01b9:
					obj5 = obj3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((209054750));
			goto IL_0115;
		}
	}
}
