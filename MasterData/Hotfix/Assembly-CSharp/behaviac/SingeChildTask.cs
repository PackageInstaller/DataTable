namespace behaviac;

public class SingeChildTask : BranchTask
{
	protected BehaviorTask m_root;

	public override void traverse(bool childFirst, NodeHandler_t handler, Agent pAgent, object user_data)
	{
		if (childFirst)
		{
			if (m_root != null)
			{
				m_root.traverse(childFirst, handler, pAgent, user_data);
			}
			handler(this, pAgent, user_data);
		}
		else if (handler(this, pAgent, user_data) && m_root != null)
		{
			m_root.traverse(childFirst, handler, pAgent, user_data);
		}
	}

	protected SingeChildTask()
	{
		m_root = null;
	}

	public override void Init(BehaviorNode node)
	{
		base.Init(node);
		if (node.GetChildrenCount() == 1)
		{
			BehaviorNode child = node.GetChild(0);
			if (child != null)
			{
				BehaviorTask pBehavior = child.CreateAndInitTask();
				addChild(pBehavior);
			}
		}
	}

	public override void copyto(BehaviorTask target)
	{
		base.copyto(target);
		SingeChildTask singeChildTask = target as SingeChildTask;
		if (m_root == null || singeChildTask == null)
		{
			return;
		}
		if (singeChildTask.m_root == null)
		{
			BehaviorNode node = m_root.GetNode();
			if (node != null)
			{
				singeChildTask.m_root = node.CreateAndInitTask();
			}
		}
		if (singeChildTask.m_root != null)
		{
			m_root.copyto(singeChildTask.m_root);
		}
	}

	public override void save(ISerializableNode node)
	{
		base.save(node);
		_ = m_root;
	}

	public override void load(ISerializableNode node)
	{
		base.load(node);
	}

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		if (m_root != null)
		{
			return m_root.exec(pAgent, childStatus);
		}
		return EBTStatus.BT_FAILURE;
	}

	protected override void addChild(BehaviorTask pBehavior)
	{
		pBehavior.SetParent(this);
		m_root = pBehavior;
	}
}
