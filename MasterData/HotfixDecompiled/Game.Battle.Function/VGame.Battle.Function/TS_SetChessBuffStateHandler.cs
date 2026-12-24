namespace VGame.Battle.Function
{
	public class TS_SetChessBuffStateHandler : AFlowNodeHandler<TS_SetChessBuffState>
	{
		public override void RegisterPorts(TS_SetChessBuffState flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0042;
			IL_0042:
			num = 0;
			goto IL_000b;
			IL_000b:
			TS_SetChessBuffState tS_SetChessBuffState2 = default;
			ValueInput<bool> valueInput = default;
			TS_SetChessBuffState tS_SetChessBuffState = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_SetChessBuffState tS_SetChessBuffState4;
				ValueInput<bool> valueInput2;
				TS_SetChessBuffState tS_SetChessBuffState3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 4:
					tS_SetChessBuffState4 = tS_SetChessBuffState2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (47371339));
					goto IL_00e9;
				case 2:
					tS_SetChessBuffState3 = tS_SetChessBuffState;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (58794110));
					goto IL_0104;
				case 0:
					tS_SetChessBuffState4 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("是否强化"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_SetChessBuffState2 = tS_SetChessBuffState4;
						num = 4;
						continue;
					}
					goto IL_00e9;
				case 5:
					tS_SetChessBuffState2.bBuff = valueInput;
					tS_SetChessBuffState3 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SetChessBuffState = tS_SetChessBuffState3;
						num = 2;
						continue;
					}
					goto IL_0104;
				case 3:
					{
						tS_SetChessBuffState.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00e9:
					valueInput = valueInput2;
					tS_SetChessBuffState2 = tS_SetChessBuffState4;
					num = 5;
					continue;
					IL_0104:
					flowOutput = flowOutput2;
					tS_SetChessBuffState = tS_SetChessBuffState3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((2030169144 ^ 0x7D913C27));
			goto IL_0042;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				TS_SetChessBuffState obj = ((Flow*)((nint)(&flow)))->node as TS_SetChessBuffState;
				((ATargetScriptBase)(obj)).Owner<DetailChess>();
				((FlowOutput)(obj.output)).Call((flow));
				return;
			}
			}
			TraceRt.E0((85676478));
			goto IL_0029;
		}
	}
}
