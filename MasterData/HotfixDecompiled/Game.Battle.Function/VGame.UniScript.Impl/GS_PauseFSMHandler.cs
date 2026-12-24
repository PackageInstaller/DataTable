namespace VGame.UniScript.Impl
{
	public class GS_PauseFSMHandler : AFlowNodeHandler<GS_PauseFSM>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_PauseFSM self;

			public FlowOutput output;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_002e;
				IL_002e:
				num = 3;
				goto IL_000b;
				IL_000b:
				Unit unit = default;
				FSMComponent fSMComponent = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						unit = ((ValueInput<Unit>)(self.target)).value;
						if (unit != null)
						{
							num = 5;
							continue;
						}
						goto IL_0052;
					case 5:
						fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
						num = (((ValueInput<bool>)(self.pause)).value ? 4 : 1);
						continue;
					case 4:
						((FSMComponent)(fSMComponent)).PauseFSM();
						goto IL_0052;
					case 1:
						((FSMComponent)(fSMComponent)).ResumeFSM();
						goto IL_0052;
					case 2:
						{
							((FlowOutput)(output)).Call((f));
							return;
						}
						IL_0052:
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((354258388));
				goto IL_002e;
			}
		}

		public override void RegisterPorts(GS_PauseFSM self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0125;
			IL_0125:
			num = 1;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<Unit> valueInput4 = default;
			GS_PauseFSM gS_PauseFSM4 = default;
			ValueInput<bool> valueInput = default;
			GS_PauseFSM gS_PauseFSM = default;
			while (true)
			{
				GS_PauseFSM gS_PauseFSM3;
				ValueInput<Unit> valueInput3;
				GS_PauseFSM gS_PauseFSM2;
				ValueInput<bool> valueInput2;
				switch (num)
				{
				case 1:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_PauseFSM3 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<Unit>((string)("目标"), (string)("target"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_PauseFSM4 = gS_PauseFSM3;
						num = 3;
						continue;
					}
					goto IL_013d;
				case 0:
					gS_PauseFSM4.target = valueInput4;
					obj.output = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					gS_PauseFSM2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("是否暂停逻辑状态机"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_PauseFSM = gS_PauseFSM2;
						num = 5;
						continue;
					}
					goto IL_0159;
				case 3:
					gS_PauseFSM3 = gS_PauseFSM4;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (ExprUtility.Xor((-678890337), (-641688861))));
					goto IL_013d;
				case 5:
					gS_PauseFSM2 = gS_PauseFSM;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (345910701));
					goto IL_0159;
				case 4:
					{
						gS_PauseFSM.pause = valueInput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_013d:
					valueInput4 = valueInput3;
					gS_PauseFSM4 = gS_PauseFSM3;
					num = 0;
					continue;
					IL_0159:
					valueInput = valueInput2;
					gS_PauseFSM = gS_PauseFSM2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((305133372));
			goto IL_0125;
		}
	}
}
