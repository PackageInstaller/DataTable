namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableActionNode<T1, T2> : CallableActionNodeBase
	{
		public abstract void Invoke(T1 a, T2 b);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((90246170));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[0].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[ExprUtility.Xor((-2097817526), (-2097817525))].Name);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((28193046));
				}
				Invoke(p1.value, p2.value);
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
