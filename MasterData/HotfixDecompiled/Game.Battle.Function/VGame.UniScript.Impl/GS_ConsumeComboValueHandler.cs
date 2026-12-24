namespace VGame.UniScript.Impl
{
	public class GS_ConsumeComboValueHandler : AFlowNodeHandler<GS_ConsumeComboValue>
	{
		public override void RegisterPorts(GS_ConsumeComboValue self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00f2;
			IL_00f2:
			num = 2;
			goto IL_000b;
			IL_000b:
			ValueInput<IUniAgent> valueInput = default;
			GS_ConsumeComboValue gS_ConsumeComboValue2 = default;
			GS_ConsumeComboValue gS_ConsumeComboValue4 = default;
			ValueInput<FP> valueInput3 = default;
			FlowOutput flowOutput = default;
			GS_ConsumeComboValue gS_ConsumeComboValue = default;
			while (true)
			{
				GS_ConsumeComboValue gS_ConsumeComboValue5;
				ValueInput<IUniAgent> valueInput4;
				GS_ConsumeComboValue gS_ConsumeComboValue3;
				ValueInput<FP> valueInput2;
				GS_ConsumeComboValue gS_ConsumeComboValue6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					gS_ConsumeComboValue5 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<IUniAgent>((string)("消耗目标"), (string)("消耗目标"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_ConsumeComboValue2 = gS_ConsumeComboValue5;
						num = 5;
						continue;
					}
					goto IL_0152;
				case 5:
					gS_ConsumeComboValue5 = gS_ConsumeComboValue2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Xor((-204310457), (-283180477))));
					goto IL_0152;
				case 6:
					gS_ConsumeComboValue3 = gS_ConsumeComboValue4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (313475671));
					goto IL_016d;
				case 1:
					gS_ConsumeComboValue4.consumeValue = valueInput3;
					gS_ConsumeComboValue6 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ConsumeComboValue = gS_ConsumeComboValue6;
						num = 0;
						continue;
					}
					goto IL_018a;
				case 0:
					gS_ConsumeComboValue6 = gS_ConsumeComboValue;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (75448792));
					goto IL_018a;
				case 3:
					gS_ConsumeComboValue2.consumeTarget = valueInput;
					gS_ConsumeComboValue3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<FP>((string)("消耗数值"), (string)("消耗数值"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_ConsumeComboValue4 = gS_ConsumeComboValue3;
						num = 6;
						continue;
					}
					goto IL_016d;
				case 7:
					{
						gS_ConsumeComboValue.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0152:
					valueInput = valueInput4;
					gS_ConsumeComboValue2 = gS_ConsumeComboValue5;
					num = 3;
					continue;
					IL_018a:
					flowOutput = flowOutput2;
					gS_ConsumeComboValue = gS_ConsumeComboValue6;
					num = 7;
					continue;
					IL_016d:
					valueInput3 = valueInput2;
					gS_ConsumeComboValue4 = gS_ConsumeComboValue3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((97349165), (221422669))));
			goto IL_00f2;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_00bd;
			IL_00bd:
			num = 5;
			goto IL_000c;
			IL_000c:
			IUniAgent uniAgent = default;
			NumericComponent numericComponent = default;
			GS_ConsumeComboValue gS_ConsumeComboValue = default;
			Entity entity4 = default;
			Entity entity3 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj2;
				switch (num)
				{
				case 4:
					obj3 = uniAgent as Entity;
					goto IL_013d;
				case 6:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(100), (ENumericPart)(1), (((ValueInput<FP>)(gS_ConsumeComboValue.consumeValue)).value), (((Node)(gS_ConsumeComboValue)).rootGraph));
					goto IL_00ee;
				case 2:
					obj2 = ((Entity)(entity4)).GetComponent<NumericComponent>();
					goto IL_0167;
				case 3:
					obj2 = null;
					goto IL_0167;
				case 0:
				{
					Entity entity2 = entity3;
					if (entity2 == null)
					{
						entity4 = entity2;
						num = 3;
					}
					else
					{
						entity4 = entity2;
						num = 2;
					}
					continue;
				}
				case 5:
				{
					gS_ConsumeComboValue = ((Flow*)((nint)(&f)))->node as GS_ConsumeComboValue;
					uniAgent = ((ValueInput<IUniAgent>)(gS_ConsumeComboValue.consumeTarget)).value;
					Entity entity = ((Node)(gS_ConsumeComboValue)).GraphAgent<Entity>();
					if (uniAgent != null)
					{
						num = 4;
						continue;
					}
					obj3 = entity;
					goto IL_013d;
				}
				case 7:
					numericComponent = (NumericComponent)obj;
					if (numericComponent != null)
					{
						num = 6;
						continue;
					}
					goto IL_00ee;
				case 1:
					{
						((FlowOutput)(gS_ConsumeComboValue.output)).Call((f));
						return;
					}
					IL_0167:
					obj = obj2;
					num = 7;
					continue;
					IL_00ee:
					num = 1;
					continue;
					IL_013d:
					entity3 = (Entity)obj3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((446343427));
			goto IL_00bd;
		}
	}
}
