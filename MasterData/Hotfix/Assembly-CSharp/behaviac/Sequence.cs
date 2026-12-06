using System.Collections.Generic;

namespace behaviac;

public class Sequence : BehaviorNode
{
	public class SequenceTask : CompositeTask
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
			m_activeChildIndex = 0;
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			base.onexit(pAgent, s);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			return (m_node as Sequence).SequenceUpdate(pAgent, childStatus, ref m_activeChildIndex, m_children);
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Sequence))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public override bool Evaluate(Agent pAgent)
	{
		bool flag = true;
		for (int i = 0; i < m_children.Count; i++)
		{
			flag = m_children.get_Item(i).Evaluate(pAgent);
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	public EBTStatus SequenceUpdate(Agent pAgent, EBTStatus childStatus, ref int activeChildIndex, List<BehaviorTask> children)
	{
		EBTStatus eBTStatus = childStatus;
		while (true)
		{
			if (eBTStatus == EBTStatus.BT_RUNNING)
			{
				BehaviorTask behaviorTask = children.get_Item(activeChildIndex);
				if (CheckIfInterrupted(pAgent))
				{
					return EBTStatus.BT_FAILURE;
				}
				eBTStatus = behaviorTask.exec(pAgent);
			}
			if (eBTStatus != EBTStatus.BT_SUCCESS)
			{
				return eBTStatus;
			}
			activeChildIndex++;
			if (activeChildIndex >= children.Count)
			{
				break;
			}
			eBTStatus = EBTStatus.BT_RUNNING;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public bool CheckIfInterrupted(Agent pAgent)
	{
		return EvaluteCustomCondition(pAgent);
	}

	protected override BehaviorTask createTask()
	{
		return new SequenceTask();
	}
}
