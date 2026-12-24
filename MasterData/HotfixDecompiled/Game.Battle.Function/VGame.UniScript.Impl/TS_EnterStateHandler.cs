namespace VGame.UniScript.Impl
{
	public class TS_EnterStateHandler : AFlowNodeHandler<TS_EnterState>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_EnterState flowNode;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_008f;
				IL_008f:
				num = 1;
				goto IL_0008;
				IL_0008:
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).EnterState((cfg.action.EActionType)((int)((ValueInput<cfg.action.EActionType>)(flowNode.stateTag)).value));
						return;
					case 1:
						unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
						if (unit != null)
						{
							goto IL_001c;
						}
						return;
					}
					break;
					IL_001c:
					num = 2;
				}
				TraceRt.E0((481362035));
				goto IL_008f;
			}
		}

		public override void RegisterPorts(TS_EnterState flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00a8;
			IL_00a8:
			num = 2;
			goto IL_0008;
			IL_0008:
			TS_EnterState tS_EnterState = default;
			ValueInput<cfg.action.EActionType> valueInput = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				TS_EnterState tS_EnterState2;
				ValueInput<cfg.action.EActionType> valueInput2;
				switch (num)
				{
				case 3:
					tS_EnterState2 = tS_EnterState;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (534060321));
					goto IL_00c0;
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_EnterState2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<cfg.action.EActionType>((string)("状态"), (string)("stateTag"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_EnterState = tS_EnterState2;
						num = 3;
						continue;
					}
					goto IL_00c0;
				case 0:
					{
						tS_EnterState.stateTag = valueInput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00c0:
					valueInput = valueInput2;
					tS_EnterState = tS_EnterState2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((2076329623), (41178220))));
			goto IL_00a8;
		}
	}
}
