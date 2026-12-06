namespace behaviac;

public abstract class DecoratorTask : SingeChildTask
{
	protected override EBTStatus update_current(Agent pAgent, EBTStatus childStatus)
	{
		return base.update_current(pAgent, childStatus);
	}

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		DecoratorNode decoratorNode = (DecoratorNode)m_node;
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		if (childStatus != EBTStatus.BT_RUNNING)
		{
			eBTStatus = childStatus;
			if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
			{
				EBTStatus eBTStatus2 = decorate(eBTStatus);
				if (eBTStatus2 != EBTStatus.BT_RUNNING)
				{
					return eBTStatus2;
				}
				return EBTStatus.BT_RUNNING;
			}
		}
		eBTStatus = base.update(pAgent, childStatus);
		if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
		{
			return decorate(eBTStatus);
		}
		return EBTStatus.BT_RUNNING;
	}

	protected abstract EBTStatus decorate(EBTStatus status);
}
