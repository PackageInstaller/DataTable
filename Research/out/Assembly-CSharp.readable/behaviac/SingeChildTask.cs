namespace behaviac;

public class SingeChildTask : BranchTask
{
	protected BehaviorTask m_root;

	public override void _0024rZc(bool p1, NodeHandler_t p2, Agent p3, object p4)
	{
		if (p1)
		{
			if (m_root != null)
			{
				m_root._0024rZc(p1, p2, p3, p4);
			}
			p2(this, p3, p4);
		}
		else if (p2(this, p3, p4) && m_root != null)
		{
			m_root._0024rZc(p1, p2, p3, p4);
		}
	}

	protected SingeChildTask()
	{
		m_root = null;
	}

	public override void _0024NZc(BehaviorNode p1)
	{
		base._0024NZc(p1);
		if (p1._0024Qd() == 1)
		{
			BehaviorNode behaviorNode = p1._0024rd(0);
			if (behaviorNode != null)
			{
				BehaviorTask p2 = behaviorNode._0024pd();
				_0024VZc(p2);
			}
		}
	}

	public override void _0024OZc(BehaviorTask p1)
	{
		base._0024OZc(p1);
		SingeChildTask singeChildTask = p1 as SingeChildTask;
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
			m_root._0024OZc(singeChildTask.m_root);
		}
	}

	public override void _0024pZc(ISerializableNode p1)
	{
		base._0024pZc(p1);
		_ = m_root;
	}

	public override void _0024PZc(ISerializableNode p1)
	{
		base._0024PZc(p1);
	}

	protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
	{
		if (m_root != null)
		{
			return m_root._0024lD(p1, p2);
		}
		return EBTStatus.BT_FAILURE;
	}

	protected override void _0024VZc(BehaviorTask p1)
	{
		p1._0024RD(this);
		m_root = p1;
	}
}
