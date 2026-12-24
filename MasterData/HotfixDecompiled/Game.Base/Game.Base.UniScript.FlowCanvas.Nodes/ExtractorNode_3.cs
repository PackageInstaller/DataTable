namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class ExtractorNode<TInstance, T1, T2, T3> : ExtractorNode
	{
		private T1 a;

		private T2 b;

		private T3 c;

		public abstract void Invoke(TInstance instance, out T1 a, out T2 b, out T3 c);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-1729697545), (1907707421))));
			}
			ValueInput<TInstance> i = node.AddValueInput<TInstance>(((Type)(typeof(TInstance))).FriendlyName((((byte)(0))) != 0));
			node.AddValueOutput(((SimplexNode)(this)).parameters[1].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Add((-32234244), (362179399))));
				}
				Invoke(i.value, out a, out b, out c);
				return a;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[2].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((22151506));
				}
				Invoke(i.value, out a, out b, out c);
				return b;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[3].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((358222177));
				}
				Invoke(i.value, out a, out b, out c);
				return c;
			});
		}
	}
}
