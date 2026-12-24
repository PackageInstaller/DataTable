namespace VGame.UniScript.Impl
{
	public class TS_GetExpressionResultHandler : AFlowNodeHandler<TS_GetExpressionResult>
	{
		public override void RegisterPorts(TS_GetExpressionResult flowNode)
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
					goto IL_009a;
					IL_009a:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							return NumericComponentSystem.CalcExpression((EExpression)((int)flowNode.expression), (Unit)(unit));
						case 0:
							unit = ((Node)(flowNode)).graphAgent as Unit;
							num2 = ((unit != null) ? 1 : 2);
							continue;
						case 2:
							((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("flowNode.owner 不是 Unit"));
							return (0);
						}
						break;
					}
					TraceRt.E0((ExprUtility.Xor((607156654), (868686955))));
					goto IL_009a;
				})), (string)(""));
				return;
			}
			TraceRt.E0((255056854));
			goto IL_0040;
		}
	}
}
