namespace VGame.UniScript.Impl
{
	public class GS_IsGraphOwnerHandler : AFlowNodeHandler<GS_IsGraphOwner>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_IsGraphOwner self;

			internal bool <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_003f;
				IL_003f:
				num = 0;
				goto IL_0008;
				IL_0008:
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return unit == ((ValueInput<Unit>)(self.owner)).value;
					case 0:
						unit = ((Node)(self)).GraphAgent<Unit>();
						num = ((unit != null) ? 3 : 2);
						continue;
					case 2:
						return (byte)(0) != 0;
					}
					break;
				}
				TraceRt.E0((507617065));
				goto IL_003f;
			}
		}

		public override void RegisterPorts(GS_IsGraphOwner self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_IsGraphOwner gS_IsGraphOwner = default;
			ValueInput<Unit> valueInput = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				GS_IsGraphOwner gS_IsGraphOwner2;
				ValueInput<Unit> valueInput2;
				switch (num)
				{
				case 1:
					gS_IsGraphOwner2 = gS_IsGraphOwner;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (385442633));
					goto IL_00a8;
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_IsGraphOwner2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<Unit>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_IsGraphOwner = gS_IsGraphOwner2;
						num = 1;
						continue;
					}
					goto IL_00a8;
				case 3:
					{
						gS_IsGraphOwner.owner = valueInput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Value"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00a8:
					valueInput = valueInput2;
					gS_IsGraphOwner = gS_IsGraphOwner2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((185560038));
			goto IL_0020;
		}
	}
}
