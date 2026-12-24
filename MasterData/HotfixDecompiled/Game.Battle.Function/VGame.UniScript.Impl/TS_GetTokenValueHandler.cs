namespace VGame.UniScript.Impl
{
	public class TS_GetTokenValueHandler : AFlowNodeHandler<TS_GetTokenValue>
	{
		public override void RegisterPorts(TS_GetTokenValue flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("Value"), (ValueHandler<FP>)((ValueHandler<FP>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_0008;
					}
					goto IL_00ae;
					IL_00ae:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					Entity entity = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							return (0);
						case 0:
							entity = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((flowNode.isEnemy ? ((byte)1) : ((byte)0))) != 0);
							num2 = ((entity == null) ? 1 : 2);
							continue;
						case 2:
							return (((BuffViewComponent)(((Entity)(entity)).GetComponent<BuffViewComponent>())).GetTokenNum((ETokenType)((int)flowNode.tokenType), (ETokenPartType)((int)flowNode.tokenPart)));
						}
						break;
					}
					TraceRt.E0((79996867));
					goto IL_00ae;
				})), (string)(""));
				return;
			}
			TraceRt.E0((250085638));
			goto IL_0040;
		}
	}
}
