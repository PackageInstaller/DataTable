namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	public class TS_GetChessOfTypeHandler : AFlowNodeHandler<TS_GetChessOfType>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetChessOfType flowNode;

			internal List<DetailChess> <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 2;
				goto IL_0008;
				IL_0008:
				DetailBoard detailBoard = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return detailBoard.ChessData;
					case 2:
						detailBoard = ((ATargetScriptBase)(flowNode)).Owner<DetailBoard>();
						num = ((detailBoard == null) ? 0 : 3);
						continue;
					case 0:
						Log.Error((string)("Board Skill Owner is not Board!"));
						return null;
					}
					break;
				}
				TraceRt.E0((379427836));
				goto IL_0038;
			}
		}

		public override void RegisterPorts(TS_GetChessOfType flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0096;
			IL_0096:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<ECellType> valueInput = default;
			TS_GetChessOfType tS_GetChessOfType = default;
			while (true)
			{
				TS_GetChessOfType tS_GetChessOfType2;
				ValueInput<ECellType> valueInput2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_GetChessOfType2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<ECellType>((string)("类型"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_GetChessOfType = tS_GetChessOfType2;
						num = 1;
						continue;
					}
					goto IL_00ae;
				case 1:
					tS_GetChessOfType2 = tS_GetChessOfType;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (28159221));
					goto IL_00ae;
				case 2:
					{
						tS_GetChessOfType.type = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("ChessList"), (ValueHandler<List<DetailChess>>)(new ValueHandler<List<DetailChess>>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00ae:
					valueInput = valueInput2;
					tS_GetChessOfType = tS_GetChessOfType2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((1608168734 ^ 0x48CE5C8B));
			goto IL_0096;
		}
	}
}
