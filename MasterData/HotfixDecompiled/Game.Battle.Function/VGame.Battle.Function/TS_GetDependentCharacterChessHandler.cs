namespace VGame.Battle.Function
{
	public class TS_GetDependentCharacterChessHandler : AFlowNodeHandler<TS_GetDependentCharacterChess>
	{
		public override void RegisterPorts(TS_GetDependentCharacterChess flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("Chess"), (ValueHandler<DetailChess>)((ValueHandler<DetailChess>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0020;
					IL_0020:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						((ATargetScriptBase)(flowNode)).Owner<DetailChess>();
						return (DetailChess)null;
					}
					TraceRt.E0((268900409));
					goto IL_0020;
				})), (string)(""));
				return;
			}
			TraceRt.E0((458263967));
			goto IL_0029;
		}
	}
}
