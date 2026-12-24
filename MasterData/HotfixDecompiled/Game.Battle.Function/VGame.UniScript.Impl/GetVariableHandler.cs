namespace VGame.UniScript.Impl
{
	public class GetVariableHandler<T> : AFlowNodeHandler<GetVariable<T>>
	{
		public override void RegisterPorts(GetVariable<T> flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((440302960));
			}
			flowNode.AddValueOutput("Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Add((-312948744), (327705319))));
				}
				return flowNode.value.value;
			});
		}
	}
}
