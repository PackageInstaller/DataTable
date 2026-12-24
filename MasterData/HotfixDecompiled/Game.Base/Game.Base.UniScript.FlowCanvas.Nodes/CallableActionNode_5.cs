namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class CallableActionNode<T1, T2, T3, T4> : CallableActionNodeBase
	{
		public abstract void Invoke(T1 a, T2 b, T3 c, T4 d);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((88072652));
			}
			FlowOutput o = ((FlowNode)(node)).AddFlowOutput((string)(" "), (string)(""));
			ValueInput<T1> p1 = node.AddValueInput<T1>(((SimplexNode)(this)).parameters[0].Name);
			ValueInput<T2> p2 = node.AddValueInput<T2>(((SimplexNode)(this)).parameters[ExprUtility.Xor((-2097817526), (-2097817525))].Name);
			ValueInput<T3> p3 = node.AddValueInput<T3>(((SimplexNode)(this)).parameters[2].Name);
			ValueInput<T4> p4 = node.AddValueInput<T4>(((SimplexNode)(this)).parameters[3].Name);
			((FlowNode)(node)).AddFlowInput((string)(" "), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Multiply((881882109), (-71238798))));
				}
				Invoke(p1.value, p2.value, p3.value, p4.value);
				((FlowOutput)(o)).Call((f));
			})), (string)(""));
		}
	}
}
