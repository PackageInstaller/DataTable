using System.Collections.Generic;

namespace behaviac;

public class SelectorStochastic : CompositeStochastic
{
	private class SelectorStochasticTask : CompositeStochasticTask
	{
		protected override void addChild(BehaviorTask pBehavior)
		{
			base.addChild(pBehavior);
		}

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
			base.onenter(pAgent);
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			base.onexit(pAgent, s);
			base.onexit(pAgent, s);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			EBTStatus eBTStatus = childStatus;
			SelectorStochastic selectorStochastic = m_node as SelectorStochastic;
			while (true)
			{
				if (eBTStatus == EBTStatus.BT_RUNNING)
				{
					int index = m_set.get_Item(m_activeChildIndex);
					BehaviorTask behaviorTask = m_children.get_Item(index);
					if (selectorStochastic.CheckIfInterrupted(pAgent))
					{
						return EBTStatus.BT_FAILURE;
					}
					eBTStatus = behaviorTask.exec(pAgent);
				}
				if (eBTStatus != EBTStatus.BT_FAILURE)
				{
					return eBTStatus;
				}
				m_activeChildIndex++;
				if (m_activeChildIndex >= m_children.Count)
				{
					break;
				}
				eBTStatus = EBTStatus.BT_RUNNING;
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is SelectorStochastic))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new SelectorStochasticTask();
	}
}
