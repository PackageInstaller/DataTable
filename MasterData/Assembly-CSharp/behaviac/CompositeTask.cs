using System.Collections.Generic;

namespace behaviac;

public class CompositeTask : BranchTask
{
	protected bool m_bIgnoreChildren;

	protected List<BehaviorTask> m_children = new List<BehaviorTask>();

	protected int m_activeChildIndex = -1;

	protected const int InvalidChildIndex = -1;

	public override void _0024rZc(bool p1, NodeHandler_t p2, Agent p3, object p4)
	{
		if (p1)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				m_children.get_Item(i)._0024rZc(p1, p2, p3, p4);
			}
			p2(this, p3, p4);
		}
		else if (p2(this, p3, p4))
		{
			for (int j = 0; j < m_children.Count; j++)
			{
				m_children.get_Item(j)._0024rZc(p1, p2, p3, p4);
			}
		}
	}

	protected CompositeTask()
	{
		m_activeChildIndex = -1;
	}

	public override void _0024NZc(BehaviorNode p1)
	{
		base._0024NZc(p1);
		if (!m_bIgnoreChildren)
		{
			int num = p1._0024Qd();
			for (int i = 0; i < num; i++)
			{
				BehaviorTask p2 = p1._0024rd(i)._0024pd();
				_0024VZc(p2);
			}
		}
	}

	public override void _0024OZc(BehaviorTask p1)
	{
		base._0024OZc(p1);
		CompositeTask compositeTask = p1 as CompositeTask;
		compositeTask.m_activeChildIndex = m_activeChildIndex;
		int count = m_children.Count;
		for (int i = 0; i < count; i++)
		{
			BehaviorTask behaviorTask = m_children.get_Item(i);
			BehaviorTask p2 = compositeTask.m_children.get_Item(i);
			behaviorTask._0024OZc(p2);
		}
	}

	public override void _0024pZc(ISerializableNode p1)
	{
		base._0024pZc(p1);
	}

	public override void _0024PZc(ISerializableNode p1)
	{
		base._0024PZc(p1);
	}

	protected override void _0024VZc(BehaviorTask p1)
	{
		p1._0024RD(this);
		m_children.Add(p1);
	}

	protected BehaviorTask _0024zD(int p1)
	{
		if (m_children != null && m_children.Count > 0)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				BehaviorTask behaviorTask = m_children.get_Item(i);
				if (behaviorTask._0024kD() == p1)
				{
					return behaviorTask;
				}
			}
		}
		return null;
	}
}
