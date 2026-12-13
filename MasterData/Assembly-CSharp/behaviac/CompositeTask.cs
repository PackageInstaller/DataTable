using System.Collections.Generic;

namespace behaviac;

public class CompositeTask : BranchTask
{
	protected bool m_bIgnoreChildren;

	protected List<BehaviorTask> m_children = new List<BehaviorTask>();

	protected int m_activeChildIndex = -1;

	protected const int InvalidChildIndex = -1;

	public override void _0024aUc(bool _1, NodeHandler_t _1, Agent _1, object _1)
	{
		if (_1)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				m_children.get_Item(i)._0024aUc(_1, _1, _1, _1);
			}
			_1(this, _1, _1);
		}
		else if (_1(this, _1, _1))
		{
			for (int j = 0; j < m_children.Count; j++)
			{
				m_children.get_Item(j)._0024aUc(_1, _1, _1, _1);
			}
		}
	}

	protected CompositeTask()
	{
		m_activeChildIndex = -1;
	}

	public override void _0024Wuc(BehaviorNode _1)
	{
		base._0024Wuc(_1);
		if (!m_bIgnoreChildren)
		{
			int num = _1._0024Qd();
			for (int i = 0; i < num; i++)
			{
				BehaviorTask behaviorTask = _1._0024rd(i)._0024pd();
				_0024EUc(behaviorTask);
			}
		}
	}

	public override void _0024Xuc(BehaviorTask _1)
	{
		base._0024Xuc(_1);
		CompositeTask compositeTask = _1 as CompositeTask;
		compositeTask.m_activeChildIndex = m_activeChildIndex;
		int count = m_children.Count;
		for (int i = 0; i < count; i++)
		{
			BehaviorTask behaviorTask = m_children.get_Item(i);
			BehaviorTask behaviorTask2 = compositeTask.m_children.get_Item(i);
			behaviorTask._0024Xuc(behaviorTask2);
		}
	}

	public override void _0024yuc(ISerializableNode _1)
	{
		base._0024yuc(_1);
	}

	public override void _0024Yuc(ISerializableNode _1)
	{
		base._0024Yuc(_1);
	}

	protected override void _0024EUc(BehaviorTask _1)
	{
		_1._0024RD(this);
		m_children.Add(_1);
	}

	protected BehaviorTask _0024zD(int _1)
	{
		if (m_children != null && m_children.Count > 0)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				BehaviorTask behaviorTask = m_children.get_Item(i);
				if (behaviorTask._0024kD() == _1)
				{
					return behaviorTask;
				}
			}
		}
		return null;
	}
}
