namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class ALatentActionNodeHandler<T> : ALatentActionNodeHandler where T : class
	{
		public abstract ETTask Invoke(T flowNode, Flow f);

		public override ETTask Invoke(FlowNode flowNode, Flow f)
		{
			return Invoke(flowNode as T, f);
		}

		public abstract void RegisterPorts(T flowNode);

		public override void RegisterPorts(FlowNode flowNodeBase)
		{
			RegisterPorts(flowNodeBase as T);
		}

		public virtual void OnRegisterExtraPorts(FlowNode node)
		{
		}

		public virtual void OnPostGraphStarted(T flowNode)
		{
		}

		public override void OnPostGraphStarted(Node nodeBase)
		{
			OnPostGraphStarted(nodeBase as T);
		}

		public virtual void OnGraphStarted(T flowNode)
		{
		}

		public override void OnGraphStarted(Node nodeBase)
		{
			OnGraphStarted(nodeBase as T);
		}

		public virtual void OnGraphStoped(T flowNode)
		{
		}

		public override void OnGraphStoped(Node nodeBase)
		{
			OnGraphStoped(nodeBase as T);
		}

		public virtual void Update(T flowNode)
		{
		}

		public void Update(Node nodeBase)
		{
			Update(nodeBase as T);
		}
	}
}
