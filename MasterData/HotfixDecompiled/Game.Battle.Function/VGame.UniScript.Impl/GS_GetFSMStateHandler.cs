namespace VGame.UniScript.Impl
{
	public class GS_GetFSMStateHandler : AFlowNodeHandler<GS_GetFSMState>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_GetFSMState self;

			internal string <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((FSMComponent)(((Entity)(((ValueInput<Unit>)(self.Target)).GetValue())).GetComponent<FSMComponent>())).CurrentStateName();
				}
				TraceRt.E0((273078440));
				goto IL_0031;
			}

			internal cfg.action.EActionType <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((FSMComponent)(((Entity)(((ValueInput<Unit>)(self.Target)).GetValue())).GetComponent<FSMComponent>())).CurrentRootStateTag();
				}
				TraceRt.E0((ExprUtility.Add((180452841), (263730413))));
				goto IL_0040;
			}
		}

		public override void RegisterPorts(GS_GetFSMState self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 2;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<Unit> valueInput = default;
			GS_GetFSMState gS_GetFSMState = default;
			while (true)
			{
				GS_GetFSMState gS_GetFSMState2;
				ValueInput<Unit> valueInput2;
				switch (num)
				{
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_GetFSMState2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<Unit>((string)("目标"), (string)("target"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_GetFSMState = gS_GetFSMState2;
						num = 0;
						continue;
					}
					goto IL_00b7;
				case 0:
					gS_GetFSMState2 = gS_GetFSMState;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (361755010));
					goto IL_00b7;
				case 1:
					{
						gS_GetFSMState.Target = valueInput;
						((FlowNode)(obj.self)).AddValueOutput((string)("FSM状态"), (ValueHandler<string>)(new ValueHandler<string>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddValueOutput((string)("FSM状态Tag"), (ValueHandler<cfg.action.EActionType>)(new ValueHandler<cfg.action.EActionType>(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_00b7:
					valueInput = valueInput2;
					gS_GetFSMState = gS_GetFSMState2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1252176919), (-1230179521))));
			goto IL_0051;
		}
	}
}
