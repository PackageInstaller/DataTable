namespace VGame.Battle.Function
{
	public class TS_GetChessOnBoardHandler : AFlowNodeHandler<TS_GetChessOnBoard>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetChessOnBoard flowNode;

			internal DetailChess <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_006f;
				IL_006f:
				num = 1;
				goto IL_0008;
				IL_0008:
				DetailBoard detailBoard = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						detailBoard = ((ATargetScriptBase)(flowNode)).Owner<DetailBoard>();
						num = ((detailBoard == null) ? 3 : 2);
						continue;
					case 2:
						return ((DetailBoard)(detailBoard)).GetChess((ECellType)((int)((ValueInput<ECellType>)(flowNode.type)).value), (((ValueInput<int>)(flowNode.idx)).value));
					case 3:
						Log.Error((string)("Board Skill Owner is not Board!"));
						return null;
					}
					break;
				}
				TraceRt.E0((72584917));
				goto IL_006f;
			}
		}

		public override void RegisterPorts(TS_GetChessOnBoard flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00ff;
			IL_00ff:
			num = 2;
			goto IL_000b;
			IL_000b:
			TS_GetChessOnBoard tS_GetChessOnBoard4 = default;
			ValueInput<ECellType> valueInput4 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<int> valueInput = default;
			TS_GetChessOnBoard tS_GetChessOnBoard = default;
			while (true)
			{
				TS_GetChessOnBoard tS_GetChessOnBoard2;
				ValueInput<int> valueInput2;
				TS_GetChessOnBoard tS_GetChessOnBoard3;
				ValueInput<ECellType> valueInput3;
				switch (num)
				{
				case 4:
					tS_GetChessOnBoard4.type = valueInput4;
					tS_GetChessOnBoard2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("编号"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_GetChessOnBoard = tS_GetChessOnBoard2;
						num = 1;
						continue;
					}
					goto IL_0133;
				case 3:
					tS_GetChessOnBoard3 = tS_GetChessOnBoard4;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (246090009));
					goto IL_0117;
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_GetChessOnBoard3 = obj.flowNode;
					valueInput3 = ((FlowNode)(obj.flowNode)).AddValueInput<ECellType>((string)("类型"), (string)(""));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						tS_GetChessOnBoard4 = tS_GetChessOnBoard3;
						num = 3;
						continue;
					}
					goto IL_0117;
				case 1:
					tS_GetChessOnBoard2 = tS_GetChessOnBoard;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (ExprUtility.Add((491534066), (2862935))));
					goto IL_0133;
				case 0:
					{
						tS_GetChessOnBoard.idx = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("Chess"), (ValueHandler<DetailChess>)(new ValueHandler<DetailChess>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0133:
					valueInput = valueInput2;
					tS_GetChessOnBoard = tS_GetChessOnBoard2;
					num = 0;
					continue;
					IL_0117:
					valueInput4 = valueInput3;
					tS_GetChessOnBoard4 = tS_GetChessOnBoard3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((58464387));
			goto IL_00ff;
		}
	}
}
