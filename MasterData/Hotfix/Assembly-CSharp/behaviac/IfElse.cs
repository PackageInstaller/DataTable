using System.Collections.Generic;

namespace behaviac;

public class IfElse : BehaviorNode
{
	private class IfElseTask : CompositeTask
	{
		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override bool onenter(Agent pAgent)
		{
			m_activeChildIndex = -1;
			if (m_children.Count == 3)
			{
				return true;
			}
			return false;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			base.onexit(pAgent, s);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			if (childStatus == EBTStatus.BT_SUCCESS || childStatus == EBTStatus.BT_FAILURE)
			{
				eBTStatus = childStatus;
			}
			if (m_activeChildIndex == -1)
			{
				BehaviorTask behaviorTask = m_children.get_Item(0);
				if (eBTStatus == EBTStatus.BT_INVALID)
				{
					eBTStatus = behaviorTask.exec(pAgent);
				}
				switch (eBTStatus)
				{
				case EBTStatus.BT_SUCCESS:
					m_activeChildIndex = 1;
					break;
				case EBTStatus.BT_FAILURE:
					m_activeChildIndex = 2;
					break;
				}
				if (m_activeChildIndex != -1)
				{
					return m_children.get_Item(m_activeChildIndex).exec(pAgent);
				}
				return EBTStatus.BT_RUNNING;
			}
			return childStatus;
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is IfElse))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new IfElseTask();
	}
}
