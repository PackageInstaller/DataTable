namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class ALatentActionNodeHandler : AFlowNodeHandler
	{
		public abstract ETTask Invoke(FlowNode flowNode, Flow f);
	}
}
