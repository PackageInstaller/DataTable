namespace behaviac;

internal class TaskTask : Sequence.SequenceTask
{
	public override void copyto(BehaviorTask target)
	{
		base.copyto(target);
	}

	public override void Init(BehaviorNode node)
	{
		if (((Task)node).IsHTN)
		{
			m_bIgnoreChildren = true;
		}
		base.Init(node);
	}

	protected override void addChild(BehaviorTask pBehavior)
	{
		base.addChild(pBehavior);
	}

	protected override bool onenter(Agent pAgent)
	{
		m_activeChildIndex = -1;
		return base.onenter(pAgent);
	}

	protected override void onexit(Agent pAgent, EBTStatus s)
	{
		base.onexit(pAgent, s);
	}

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		EBTStatus result = childStatus;
		if (childStatus == EBTStatus.BT_RUNNING && !((Task)GetNode()).IsHTN)
		{
			result = m_children.get_Item(0).exec(pAgent);
		}
		return result;
	}
}
