namespace behaviac;

public abstract class DecoratorTask : SingeChildTask
{
	protected override EBTStatus _0024BUc(Agent _1, EBTStatus _1)
	{
		return base._0024BUc(_1, _1);
	}

	protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
	{
		DecoratorNode decoratorNode = (DecoratorNode)m_node;
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		if (_1 != EBTStatus.BT_RUNNING)
		{
			eBTStatus = _1;
			if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
			{
				EBTStatus eBTStatus2 = _0024fUc(eBTStatus);
				if (eBTStatus2 != EBTStatus.BT_RUNNING)
				{
					return eBTStatus2;
				}
				return EBTStatus.BT_RUNNING;
			}
		}
		eBTStatus = base._0024cUc(_1, _1);
		if (!decoratorNode.m_bDecorateWhenChildEnds || eBTStatus != EBTStatus.BT_RUNNING)
		{
			return _0024fUc(eBTStatus);
		}
		return EBTStatus.BT_RUNNING;
	}

	protected abstract EBTStatus _0024fUc(EBTStatus _1);
}
