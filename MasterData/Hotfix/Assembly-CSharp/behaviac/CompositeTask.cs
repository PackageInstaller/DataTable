using System.Collections.Generic;

namespace behaviac;

public class CompositeTask : BranchTask
{
	protected bool m_bIgnoreChildren;

	protected List<BehaviorTask> m_children = new List<BehaviorTask>();

	protected int m_activeChildIndex = -1;

	protected const int InvalidChildIndex = -1;

	public override void traverse(bool childFirst, NodeHandler_t handler, Agent pAgent, object user_data)
	{
		if (childFirst)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				m_children.get_Item(i).traverse(childFirst, handler, pAgent, user_data);
			}
			handler(this, pAgent, user_data);
		}
		else if (handler(this, pAgent, user_data))
		{
			for (int j = 0; j < m_children.Count; j++)
			{
				m_children.get_Item(j).traverse(childFirst, handler, pAgent, user_data);
			}
		}
	}

	protected CompositeTask()
	{
		m_activeChildIndex = -1;
	}

	public override void Init(BehaviorNode node)
	{
		base.Init(node);
		if (!m_bIgnoreChildren)
		{
			int childrenCount = node.GetChildrenCount();
			for (int i = 0; i < childrenCount; i++)
			{
				BehaviorTask pBehavior = node.GetChild(i).CreateAndInitTask();
				addChild(pBehavior);
			}
		}
	}

	public override void copyto(BehaviorTask target)
	{
		base.copyto(target);
		CompositeTask compositeTask = target as CompositeTask;
		compositeTask.m_activeChildIndex = m_activeChildIndex;
		int count = m_children.Count;
		for (int i = 0; i < count; i++)
		{
			BehaviorTask behaviorTask = m_children.get_Item(i);
			BehaviorTask target2 = compositeTask.m_children.get_Item(i);
			behaviorTask.copyto(target2);
		}
	}

	public override void save(ISerializableNode node)
	{
		base.save(node);
	}

	public override void load(ISerializableNode node)
	{
		base.load(node);
	}

	protected override void addChild(BehaviorTask pBehavior)
	{
		pBehavior.SetParent(this);
		m_children.Add(pBehavior);
	}

	protected BehaviorTask GetChildById(int nodeId)
	{
		if (m_children != null && m_children.Count > 0)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				BehaviorTask behaviorTask = m_children.get_Item(i);
				if (behaviorTask.GetId() == nodeId)
				{
					return behaviorTask;
				}
			}
		}
		return null;
	}
}
