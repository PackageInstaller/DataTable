namespace behaviac;

public abstract class DecoratorTask : SingeChildTask
{
	protected override EBTStatus _0024SZc(Agent p1, EBTStatus p2)
	{
		return base._0024SZc(p1, p2);
	}

	protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
	{
		DecoratorNode decoratorNode = (DecoratorNode)m_node;
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		if (p2 != EBTStatus.BT_RUNNING)
		{
			eBTStatus = p2;
			if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
			{
				EBTStatus eBTStatus2 = _0024wZc(eBTStatus);
				if (eBTStatus2 != EBTStatus.BT_RUNNING)
				{
					return eBTStatus2;
				}
				return EBTStatus.BT_RUNNING;
			}
		}
		eBTStatus = base._0024tZc(p1, p2);
		if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
		{
			return _0024wZc(eBTStatus);
		}
		return EBTStatus.BT_RUNNING;
	}

	protected abstract EBTStatus _0024wZc(EBTStatus p1);
}
