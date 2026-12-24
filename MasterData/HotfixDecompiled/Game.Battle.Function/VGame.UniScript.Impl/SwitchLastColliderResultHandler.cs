namespace VGame.UniScript.Impl
{
	public class SwitchLastColliderResultHandler : AFlowNodeHandler<SwitchLastColliderResult>
	{
		public override void RegisterPorts(SwitchLastColliderResult node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput[] cases = new FlowOutput[2];
				cases[0] = ((FlowNode)(node)).AddFlowOutput((string)("Success"), (string)(""));
				cases[ExprUtility.Xor((-2097817526), (-2097817525))] = ((FlowNode)(node)).AddFlowOutput((string)("Fail"), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_005c;
					IL_005c:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							unit = ((Node)(node)).GraphAgent<Unit>();
							if (unit != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0024;
						case 2:
							if (((ColliderComponent)(((Entity)(unit)).GetComponent<ColliderComponent>())).GetLastCollideHitResult((EColliderCheckType)((int)node.type)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0024;
						case 4:
							((FlowOutput)(cases[0])).Call((f));
							return;
						case 3:
							{
								((FlowOutput)(cases[1])).Call((f));
								return;
							}
							IL_0024:
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((69493245));
					goto IL_005c;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((96814630));
			goto IL_0020;
		}
	}
}
