namespace VGame.Battle.Function
{
	public class TS_GetCellBuffHandler : AFlowNodeHandler<TS_GetCellBuff>
	{
		public override void RegisterPorts(TS_GetCellBuff flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("BuffList"), (ValueHandler<List<ECellBuff>>)((ValueHandler<List<ECellBuff>>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0050;
					IL_0050:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					DetailChess detailChess = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							detailChess = ((ATargetScriptBase)(flowNode)).Owner<DetailChess>();
							num2 = ((detailChess == null) ? 3 : 2);
							continue;
						case 2:
							((DetailChess)(detailChess)).GetCellBuff((List<ECellBuff>)(flowNode.ret));
							return flowNode.ret;
						case 3:
							Log.Error((string)("Chess Skill Owner is not chess!"));
							return (List<ECellBuff>)null;
						}
						break;
					}
					TraceRt.E0((426190288));
					goto IL_0050;
				})), (string)(""));
				return;
			}
			TraceRt.E0((135971687));
			goto IL_002f;
		}
	}
}
