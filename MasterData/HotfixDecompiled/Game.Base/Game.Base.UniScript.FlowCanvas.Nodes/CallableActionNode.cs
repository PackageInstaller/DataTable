namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableActionNode : CallableActionNodeBase
	{
		public abstract void Invoke();

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
				((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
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
						((CallableActionNode)(this)).Invoke();
						((FlowOutput)(o)).Call((f));
						return;
					}
					TraceRt.E0((ExprUtility.Multiply((-533982355), (-974644801))));
					goto IL_0020;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((0xB6AA053 ^ 181885507));
			goto IL_0038;
		}
	}
}
