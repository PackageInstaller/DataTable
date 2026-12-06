namespace behaviac;

internal class WaitforSignalTask : SingeChildTask
{
	private bool m_bTriggered;

	public WaitforSignalTask()
	{
		m_bTriggered = false;
	}

	public override void copyto(BehaviorTask target)
	{
		base.copyto(target);
		((WaitforSignalTask)target).m_bTriggered = m_bTriggered;
	}

	public override void save(ISerializableNode node)
	{
		base.save(node);
		CSerializationID attrId = new CSerializationID("triggered");
		node.setAttr(attrId, m_bTriggered);
	}

	protected override bool onenter(Agent pAgent)
	{
		m_bTriggered = false;
		return true;
	}

	protected override void onexit(Agent pAgent, EBTStatus s)
	{
		base.onexit(pAgent, s);
	}

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		if (childStatus != EBTStatus.BT_RUNNING)
		{
			return childStatus;
		}
		if (!m_bTriggered)
		{
			WaitforSignal waitforSignal = m_node as WaitforSignal;
			m_bTriggered = waitforSignal.CheckIfSignaled(pAgent);
		}
		if (m_bTriggered)
		{
			if (m_root == null)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return base.update(pAgent, childStatus);
		}
		return EBTStatus.BT_RUNNING;
	}
}
