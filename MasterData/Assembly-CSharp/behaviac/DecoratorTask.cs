namespace behaviac;

public abstract class DecoratorTask : SingeChildTask
{
	protected override EBTStatus _0024XYc(Agent _1, EBTStatus _1)
	{
		return base._0024XYc(_1, _1);
	}

	protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
	{
		DecoratorNode decoratorNode = (DecoratorNode)m_node;
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		if (_1 != EBTStatus.BT_RUNNING)
		{
			eBTStatus = _1;
			if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
			{
				EBTStatus eBTStatus2 = _0024bzc(eBTStatus);
				if (eBTStatus2 != EBTStatus.BT_RUNNING)
				{
					return eBTStatus2;
				}
				return EBTStatus.BT_RUNNING;
			}
		}
		eBTStatus = base._0024yYc(_1, _1);
		if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
		{
			return _0024bzc(eBTStatus);
		}
		return EBTStatus.BT_RUNNING;
	}

	protected abstract EBTStatus _0024bzc(EBTStatus _1);
}
