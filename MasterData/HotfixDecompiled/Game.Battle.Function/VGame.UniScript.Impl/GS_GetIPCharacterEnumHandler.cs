namespace VGame.UniScript.Impl
{
	public class GS_GetIPCharacterEnumHandler : AFlowNodeHandler<GS_GetIPCharacterEnum>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_GetIPCharacterEnum self;

			internal IPCharacterEnum <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((ValueInput<IPCharacterEnum>)(self.ipCharacterEnumInput)).value;
				}
				TraceRt.E0((209265497));
				goto IL_0020;
			}
		}

		public override void RegisterPorts(GS_GetIPCharacterEnum self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0093;
			IL_0093:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<IPCharacterEnum> valueInput = default;
			GS_GetIPCharacterEnum gS_GetIPCharacterEnum = default;
			while (true)
			{
				GS_GetIPCharacterEnum gS_GetIPCharacterEnum2;
				ValueInput<IPCharacterEnum> valueInput2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_GetIPCharacterEnum2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<IPCharacterEnum>((string)("IPCharacterEnum Input"), (string)("IPCharacterEnum Input"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_GetIPCharacterEnum = gS_GetIPCharacterEnum2;
						num = 3;
						continue;
					}
					goto IL_00ab;
				case 3:
					gS_GetIPCharacterEnum2 = gS_GetIPCharacterEnum;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (439666630 ^ 0x5E065DB));
					goto IL_00ab;
				case 2:
					{
						gS_GetIPCharacterEnum.ipCharacterEnumInput = valueInput;
						((FlowNode)(obj.self)).AddValueOutput((string)("IPCharacterEnum Output"), (ValueHandler<IPCharacterEnum>)(new ValueHandler<IPCharacterEnum>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00ab:
					valueInput = valueInput2;
					gS_GetIPCharacterEnum = gS_GetIPCharacterEnum2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((331881322));
			goto IL_0093;
		}
	}
}
