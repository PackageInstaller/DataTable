namespace VGame.UniScript.Impl
{
	public class GS_ConsumeManaHandler : AFlowNodeHandler<GS_ConsumeMana>
	{
		public override void RegisterPorts(GS_ConsumeMana self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 6;
			goto IL_0008;
			IL_0008:
			GS_ConsumeMana gS_ConsumeMana4 = default;
			ValueInput<FP> valueInput3 = default;
			FlowOutput flowOutput = default;
			GS_ConsumeMana gS_ConsumeMana = default;
			ValueInput<Entity> valueInput = default;
			GS_ConsumeMana gS_ConsumeMana2 = default;
			while (true)
			{
				GS_ConsumeMana gS_ConsumeMana3;
				ValueInput<FP> valueInput2;
				GS_ConsumeMana gS_ConsumeMana5;
				FlowOutput flowOutput2;
				GS_ConsumeMana gS_ConsumeMana6;
				ValueInput<Entity> valueInput4;
				switch (num)
				{
				case 2:
					gS_ConsumeMana3 = gS_ConsumeMana4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (36169225));
					goto IL_0152;
				case 4:
					gS_ConsumeMana4.consumeValue = valueInput3;
					gS_ConsumeMana5 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ConsumeMana = gS_ConsumeMana5;
						num = 1;
						continue;
					}
					goto IL_016f;
				case 1:
					gS_ConsumeMana5 = gS_ConsumeMana;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (489698100));
					goto IL_016f;
				case 6:
					gS_ConsumeMana6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<Entity>((string)("消耗目标"), (string)("消耗目标"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_ConsumeMana2 = gS_ConsumeMana6;
						num = 5;
						continue;
					}
					goto IL_0137;
				case 5:
					gS_ConsumeMana6 = gS_ConsumeMana2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Add((418430283), (-97018339))));
					goto IL_0137;
				case 7:
					gS_ConsumeMana2.consumeTarget = valueInput;
					gS_ConsumeMana3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<FP>((string)("消耗数值"), (string)("消耗数值"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_ConsumeMana4 = gS_ConsumeMana3;
						num = 2;
						continue;
					}
					goto IL_0152;
				case 3:
					{
						gS_ConsumeMana.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_016f:
					flowOutput = flowOutput2;
					gS_ConsumeMana = gS_ConsumeMana5;
					num = 3;
					continue;
					IL_0137:
					valueInput = valueInput4;
					gS_ConsumeMana2 = gS_ConsumeMana6;
					num = 7;
					continue;
					IL_0152:
					valueInput3 = valueInput2;
					gS_ConsumeMana4 = gS_ConsumeMana3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((409773874));
			goto IL_0030;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00f2;
			IL_00f2:
			num = 0;
			goto IL_000b;
			IL_000b:
			Entity entity3 = default;
			GS_ConsumeMana gS_ConsumeMana = default;
			NumericComponent numericComponent = default;
			object obj2 = default;
			Entity entity2 = default;
			while (true)
			{
				object obj;
				Entity entity4;
				switch (num)
				{
				case 5:
					obj = ((Entity)(entity3)).GetComponent<NumericComponent>();
					goto IL_0168;
				case 8:
					entity4 = ((Node)(gS_ConsumeMana)).GraphAgent<Entity>();
					goto IL_0141;
				case 3:
					obj = null;
					goto IL_0168;
				case 1:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(100), (ENumericPart)(1), (((ValueInput<FP>)(gS_ConsumeMana.consumeValue)).value), (((Node)(gS_ConsumeMana)).rootGraph));
					goto IL_0096;
				case 0:
				{
					gS_ConsumeMana = ((Flow*)((nint)(&f)))->node as GS_ConsumeMana;
					Entity entity5 = ((ValueInput<Entity>)(gS_ConsumeMana.consumeTarget)).value;
					if (entity5 == null)
					{
						num = 8;
						continue;
					}
					entity4 = entity5;
					goto IL_0141;
				}
				case 7:
					numericComponent = (NumericComponent)obj2;
					if (numericComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0096;
				case 6:
				{
					Entity entity = entity2;
					if (entity == null)
					{
						entity3 = entity;
						num = 3;
					}
					else
					{
						entity3 = entity;
						num = 5;
					}
					continue;
				}
				case 4:
					{
						((FlowOutput)(gS_ConsumeMana.output)).Call((f));
						return;
					}
					IL_0141:
					entity2 = entity4;
					num = 6;
					continue;
					IL_0168:
					obj2 = obj;
					num = 7;
					continue;
					IL_0096:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-364228547), (303043007))));
			goto IL_00f2;
		}
	}
}
