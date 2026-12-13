namespace behaviac;

public class SingeChildTask : BranchTask
{
	protected BehaviorTask m_root;

	public override void _0024aUc(bool _1, NodeHandler_t _1, Agent _1, object _1)
	{
		if (_1)
		{
			if (m_root != null)
			{
				m_root._0024aUc(_1, _1, _1, _1);
			}
			_1(this, _1, _1);
		}
		else if (_1(this, _1, _1) && m_root != null)
		{
			m_root._0024aUc(_1, _1, _1, _1);
		}
	}

	protected SingeChildTask()
	{
		m_root = null;
	}

	public override void _0024Wuc(BehaviorNode _1)
	{
		base._0024Wuc(_1);
		if (_1._0024Qd() == 1)
		{
			BehaviorNode behaviorNode = _1._0024rd(0);
			if (behaviorNode != null)
			{
				BehaviorTask behaviorTask = behaviorNode._0024pd();
				_0024EUc(behaviorTask);
			}
		}
	}

	public override void _0024Xuc(BehaviorTask _1)
	{
		base._0024Xuc(_1);
		SingeChildTask singeChildTask = _1 as SingeChildTask;
		if (m_root == null || singeChildTask == null)
		{
			return;
		}
		if (singeChildTask.m_root == null)
		{
			BehaviorNode behaviorNode = m_root._0024rD();
			if (behaviorNode != null)
			{
				singeChildTask.m_root = behaviorNode._0024pd();
			}
		}
		if (singeChildTask.m_root != null)
		{
			m_root._0024Xuc(singeChildTask.m_root);
		}
	}

	public override void _0024yuc(ISerializableNode _1)
	{
		base._0024yuc(_1);
		_ = m_root;
	}

	public override void _0024Yuc(ISerializableNode _1)
	{
		base._0024Yuc(_1);
	}

	protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
	{
		if (m_root != null)
		{
			return m_root._0024lD(_1, _1);
		}
		return EBTStatus.BT_FAILURE;
	}

	protected override void _0024EUc(BehaviorTask _1)
	{
		_1._0024RD(this);
		m_root = _1;
	}
}
