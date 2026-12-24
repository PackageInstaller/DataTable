namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class AConditionNodeHandler<T> : AConditionNodeHandler where T : class
	{
		public abstract bool Execute(T conditionNode);

		public override bool Execute(FlowNode conditionNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((56318315));
			}
			((FlowNode)(conditionNode)).GatherPorts();
			return Execute(conditionNode as T);
		}

		public abstract void RegisterPorts(T flowNode);

		public override void RegisterPorts(FlowNode flowNodeBase)
		{
			RegisterPorts(flowNodeBase as T);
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
