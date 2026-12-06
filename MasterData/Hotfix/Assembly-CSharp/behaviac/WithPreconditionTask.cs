namespace behaviac;

internal class WithPreconditionTask : Sequence.SequenceTask
{
	public BehaviorTask PreconditionNode => m_children.get_Item(0);

	public BehaviorTask ActionNode => m_children.get_Item(1);

	protected override void addChild(BehaviorTask pBehavior)
	{
		base.addChild(pBehavior);
	}

	public override void copyto(BehaviorTask target)
	{
		base.copyto(target);
	}

	public override void save(ISerializableNode node)
	{
		base.save(node);
	}

	public override void load(ISerializableNode node)
	{
		base.load(node);
	}

	protected override bool onenter(Agent pAgent)
	{
		GetParent();
		return true;
	}

	protected override void onexit(Agent pAgent, EBTStatus s)
	{
		GetParent();
	}

	protected override EBTStatus update_current(Agent pAgent, EBTStatus childStatus)
	{
		return update(pAgent, childStatus);
	}

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		GetParent();
		return EBTStatus.BT_RUNNING;
	}
}
