namespace VGame.UniScript.Impl
{
	public class SwitchRandResultHandler : AFlowNodeHandler<SwitchRandResult>
	{
		public override void RegisterPorts(SwitchRandResult node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput[] cases = new FlowOutput[2];
				cases[0] = ((FlowNode)(node)).AddFlowOutput((string)("Success"), (string)(""));
				cases[1] = ((FlowNode)(node)).AddFlowOutput((string)("Fail"), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_000b;
					}
					goto IL_0086;
					IL_0086:
					num2 = 4;
					goto IL_000b;
					IL_000b:
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num2 = (NumericComponentSystem.GetRandResult((EExpression)((int)node.expression), (Unit)(unit), (((byte)(0))) != 0) ? 2 : 1);
							continue;
						case 1:
							((FlowOutput)(cases[1])).Call((f));
							return;
						case 4:
							unit = ((Node)(node)).GraphAgent<Unit>();
							if (unit != null)
							{
								num2 = 3;
								continue;
							}
							return;
						case 2:
							((FlowOutput)(cases[0])).Call((f));
							return;
						}
						break;
					}
					TraceRt.E0((285262299));
					goto IL_0086;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((467023622));
			goto IL_002f;
		}
	}
}
