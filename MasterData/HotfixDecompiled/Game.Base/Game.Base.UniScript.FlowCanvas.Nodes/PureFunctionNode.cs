namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class PureFunctionNode<TResult> : PureFunctionNodeBase
	{
		public abstract TResult Invoke();

		protected sealed override void OnRegisterPorts(FlowNode node)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((831781504), (-737257273))));
			}
			node.AddValueOutput("Value", () => Invoke());
		}
	}
}
