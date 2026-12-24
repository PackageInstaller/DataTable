namespace VGame.Battle.Function
{
	public class TS_GetCharacterBoardCoreHandler : AFlowNodeHandler<TS_GetCharacterBoardCore>
	{
		public override void RegisterPorts(TS_GetCharacterBoardCore flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("Chess"), (ValueHandler<DetailChess>)((ValueHandler<DetailChess>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_001c;
					IL_001c:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (((ATargetScriptBase)(flowNode)).Owner<DetailBoard>() == null)
							{
								goto IL_0072;
							}
							goto IL_007a;
						case 0:
							{
								Log.Error((string)("Board Skill Owner is not Board!"));
								goto IL_007a;
							}
							IL_007a:
							return (DetailChess)null;
						}
						break;
						IL_0072:
						num2 = 0;
					}
					TraceRt.E0((147803838));
					goto IL_001c;
				})), (string)(""));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-1824366248), (-2015250585))));
			goto IL_0021;
		}
	}
}
