namespace behaviac;

internal class AndTask : Sequence.SequenceTask
{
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

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		for (int i = 0; i < m_children.Count; i++)
		{
			EBTStatus eBTStatus = m_children.get_Item(i).exec(pAgent);
			if (eBTStatus == EBTStatus.BT_FAILURE)
			{
				return eBTStatus;
			}
		}
		return EBTStatus.BT_SUCCESS;
	}
}
