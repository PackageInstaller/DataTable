namespace VGame.UniScript.Impl
{
	public class GS_CharacterIdEqualHandler : AFlowNodeHandler<GS_CharacterIdEqual>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_CharacterIdEqual self;

			internal bool <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0039;
				IL_0039:
				num = 0;
				goto IL_0008;
				IL_0008:
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return (byte)(0) != 0;
					case 0:
						unit = ((ValueInput<Unit>)(self.character)).value;
						num = ((unit == null) ? 3 : 2);
						continue;
					case 2:
						return ((Unit)(unit)).ConfigId == ((ValueInput<int>)(self.id)).value;
					}
					break;
				}
				TraceRt.E0((7378478));
				goto IL_0039;
			}
		}

		public override void RegisterPorts(GS_CharacterIdEqual self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0100;
			IL_0100:
			num = 4;
			goto IL_0008;
			IL_0008:
			GS_CharacterIdEqual gS_CharacterIdEqual2 = default;
			ValueInput<int> valueInput = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<Unit> valueInput3 = default;
			GS_CharacterIdEqual gS_CharacterIdEqual6 = default;
			GS_CharacterIdEqual gS_CharacterIdEqual4 = default;
			FlowOutput flowOutput3 = default;
			FlowOutput flowOutput = default;
			GS_CharacterIdEqual gS_CharacterIdEqual = default;
			while (true)
			{
				GS_CharacterIdEqual gS_CharacterIdEqual5;
				ValueInput<int> valueInput2;
				GS_CharacterIdEqual gS_CharacterIdEqual7;
				ValueInput<Unit> valueInput4;
				GS_CharacterIdEqual gS_CharacterIdEqual8;
				FlowOutput flowOutput4;
				GS_CharacterIdEqual gS_CharacterIdEqual3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					gS_CharacterIdEqual5 = gS_CharacterIdEqual2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (ExprUtility.Xor((-1187428781), (-1479233981))));
					goto IL_01e5;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_CharacterIdEqual7 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<Unit>((string)("Character"), (string)("Character"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_CharacterIdEqual6 = gS_CharacterIdEqual7;
						num = 9;
						continue;
					}
					goto IL_01c9;
				case 5:
					gS_CharacterIdEqual4.outTrue = flowOutput3;
					gS_CharacterIdEqual8 = obj.self;
					flowOutput4 = ((FlowNode)(obj.self)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						gS_CharacterIdEqual = gS_CharacterIdEqual8;
						num = 0;
						continue;
					}
					goto IL_0221;
				case 6:
					gS_CharacterIdEqual3 = gS_CharacterIdEqual4;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (259772234));
					goto IL_0203;
				case 0:
					gS_CharacterIdEqual8 = gS_CharacterIdEqual;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (260975028));
					goto IL_0221;
				case 9:
					gS_CharacterIdEqual7 = gS_CharacterIdEqual6;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (236763267));
					goto IL_01c9;
				case 7:
					gS_CharacterIdEqual6.character = valueInput3;
					gS_CharacterIdEqual5 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<int>((string)("Id"), (string)("Id"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_CharacterIdEqual2 = gS_CharacterIdEqual5;
						num = 1;
						continue;
					}
					goto IL_01e5;
				case 8:
					gS_CharacterIdEqual2.id = valueInput;
					gS_CharacterIdEqual3 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_CharacterIdEqual4 = gS_CharacterIdEqual3;
						num = 6;
						continue;
					}
					goto IL_0203;
				case 3:
					{
						gS_CharacterIdEqual.outFalse = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Value"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01e5:
					valueInput = valueInput2;
					gS_CharacterIdEqual2 = gS_CharacterIdEqual5;
					num = 8;
					continue;
					IL_01c9:
					valueInput3 = valueInput4;
					gS_CharacterIdEqual6 = gS_CharacterIdEqual7;
					num = 7;
					continue;
					IL_0203:
					flowOutput3 = flowOutput2;
					gS_CharacterIdEqual4 = gS_CharacterIdEqual3;
					num = 5;
					continue;
					IL_0221:
					flowOutput = flowOutput4;
					gS_CharacterIdEqual = gS_CharacterIdEqual8;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((529124640));
			goto IL_0100;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0081;
			IL_0081:
			num = 0;
			goto IL_000b;
			IL_000b:
			GS_CharacterIdEqual gS_CharacterIdEqual = default;
			Unit unit = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					gS_CharacterIdEqual = ((Flow*)((nint)(&f)))->node as GS_CharacterIdEqual;
					unit = ((ValueInput<Unit>)(gS_CharacterIdEqual.character)).value;
					num = ((unit != null) ? 2 : 6);
					continue;
				case 4:
					num = ((num3 == 0) ? 3 : 5);
					continue;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f7;
				case 2:
					num2 = ((((Unit)(unit)).ConfigId == ((ValueInput<int>)(gS_CharacterIdEqual.id)).value) ? 1 : 0);
					goto IL_00f7;
				case 5:
					((FlowOutput)(gS_CharacterIdEqual.outTrue)).Call((f));
					return;
				case 3:
					{
						((FlowOutput)(gS_CharacterIdEqual.outFalse)).Call((f));
						return;
					}
					IL_00f7:
					num3 = num2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((366491632));
			goto IL_0081;
		}
	}
}
