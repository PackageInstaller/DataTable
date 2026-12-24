namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class ExtractorNode<TInstance, T1, T2, T3, T4> : ExtractorNode
	{
		private T1 a;

		private T2 b;

		private T3 c;

		private T4 d;

		public abstract void Invoke(TInstance instance, out T1 a, out T2 b, out T3 c, out T4 d);

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((325068456), (483135879))));
			}
			ValueInput<TInstance> i = node.AddValueInput<TInstance>(((Type)(typeof(TInstance))).FriendlyName((((byte)(0))) != 0));
			node.AddValueOutput(((SimplexNode)(this)).parameters[1].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((385416929));
				}
				Invoke(i.value, out a, out b, out c, out d);
				return a;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[2].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((0x51B68C93 ^ 1179350979));
				}
				Invoke(i.value, out a, out b, out c, out d);
				return b;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[3].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((467538239));
				}
				Invoke(i.value, out a, out b, out c, out d);
				return c;
			});
			node.AddValueOutput(((SimplexNode)(this)).parameters[4].Name, () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((430746350));
				}
				Invoke(i.value, out a, out b, out c, out d);
				return d;
			});
		}
	}
}
