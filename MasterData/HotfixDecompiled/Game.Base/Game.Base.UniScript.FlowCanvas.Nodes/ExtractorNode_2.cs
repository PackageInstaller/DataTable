namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class ExtractorNode<TInstance, T1, T2> : ExtractorNode
	{
		private T1 a;

		private T2 b;

		public abstract void Invoke(TInstance instance, out T1 a, out T2 b);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((-139866489), (-502948229))));
			}
			ValueInput<TInstance> i = node.AddValueInput<TInstance>(((Type)(typeof(TInstance))).FriendlyName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			node.AddValueOutput(((SimplexNode)(this)).parameters[1].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((115637524));
				}
				Invoke(i.value, out a, out b);
				return a;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[2].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((430906947));
				}
				Invoke(i.value, out a, out b);
				return b;
			});
		}
	}
}
