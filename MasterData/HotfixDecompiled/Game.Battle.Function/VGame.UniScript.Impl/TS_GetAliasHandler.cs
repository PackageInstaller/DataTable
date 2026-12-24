namespace VGame.UniScript.Impl
{
	public class TS_GetAliasHandler : AFlowNodeHandler<TS_GetAlias>
	{
		public override void RegisterPorts(TS_GetAlias flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("alias"), (ValueHandler<string>)((ValueHandler<string>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0031;
					IL_0031:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						return ((Unit)(((ATargetScriptBase)(flowNode)).Owner<Unit>())).Identifier;
					}
					TraceRt.E0((68758114));
					goto IL_0031;
				})), (string)(""));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-441564391), (-116934273))));
			goto IL_0041;
		}
	}
}
