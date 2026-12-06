using System.Collections.Generic;

namespace behaviac;

public class SelectorProbability : BehaviorNode
{
	private class SelectorProbabilityTask : CompositeTask
	{
		private List<int> m_weightingMap = new List<int>();

		private int m_totalSum;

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
			m_weightingMap.Clear();
			m_totalSum = 0;
			for (int i = 0; i < m_children.Count; i++)
			{
				int weight = ((DecoratorWeight.DecoratorWeightTask)m_children.get_Item(i)).GetWeight(pAgent);
				m_weightingMap.Add(weight);
				m_totalSum += weight;
			}
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			m_activeChildIndex = -1;
			base.onexit(pAgent, s);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			SelectorProbability selectorProbability = (SelectorProbability)GetNode();
			if (childStatus != EBTStatus.BT_RUNNING)
			{
				return childStatus;
			}
			if (m_activeChildIndex != -1)
			{
				return m_children.get_Item(m_activeChildIndex).exec(pAgent);
			}
			float num = (float)m_totalSum * CompositeStochastic.CompositeStochasticTask.GetRandomValue(selectorProbability.m_method, pAgent);
			float num2 = 0f;
			for (int i = 0; i < m_children.Count; i++)
			{
				int num3 = m_weightingMap.get_Item(i);
				num2 += (float)num3;
				if (num3 > 0 && num2 >= num)
				{
					EBTStatus eBTStatus = m_children.get_Item(i).exec(pAgent);
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						m_activeChildIndex = i;
						return eBTStatus;
					}
					m_activeChildIndex = -1;
					return eBTStatus;
				}
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected IMethod m_method;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "RandomGenerator")
			{
				m_method = AgentMeta.ParseMethod(property_t2.value);
			}
		}
	}

	public override void AddChild(BehaviorNode pBehavior)
	{
		if ((DecoratorWeight)pBehavior != null)
		{
			base.AddChild(pBehavior);
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is SelectorProbability))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new SelectorProbabilityTask();
	}
}
