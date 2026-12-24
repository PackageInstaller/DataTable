namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class AFlowNodeHandler<T> : AFlowNodeHandler where T : class
	{
		public virtual bool ignoreSelfInstancePortAssignment => (byte)(0) != 0;

		public abstract void RegisterPorts(T flowNode);

		public override void RegisterPorts(FlowNode flowNodeBase)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((377508552));
			}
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

		public virtual void OnGraphPrepareStart(T flowNode)
		{
		}

		public override void OnGraphPrepareStart(Node nodeBase)
		{
			OnGraphPrepareStart(nodeBase as T);
		}

		public virtual void OnGraphPrepareFinish(T flowNode)
		{
		}

		public override void OnGraphPrepareFinish(Node nodeBase)
		{
			OnGraphPrepareFinish(nodeBase as T);
		}

		public T1 GetInputNode<T1>(FlowInput input) where T1 : FlowNode
		{
			if (TraceRt.On)
			{
				TraceRt.E0((502298127));
			}
			BinderConnection binderConnection = ((Port)(input)).GetFirstInputConnection();
			if (binderConnection == null)
			{
				return null;
			}
			return ((Connection)(binderConnection)).sourceNode as T1;
		}

		public T1 GetOutputNode<T1>(FlowOutput output) where T1 : FlowNode
		{
			if (TraceRt.On)
			{
				TraceRt.E0((356116919));
			}
			BinderConnection binderConnection = ((Port)(output)).GetFirstOutputConnection();
			if (binderConnection == null)
			{
				return null;
			}
			return ((Connection)(binderConnection)).targetNode as T1;
		}
	}
}
