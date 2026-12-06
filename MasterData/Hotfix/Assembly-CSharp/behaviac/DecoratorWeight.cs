using System.Collections.Generic;

namespace behaviac;

public class DecoratorWeight : DecoratorNode
{
	public class DecoratorWeightTask : DecoratorTask
	{
		public int GetWeight(Agent pAgent)
		{
			return ((DecoratorWeight)GetNode())?.GetWeight(pAgent) ?? 0;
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

		protected override EBTStatus decorate(EBTStatus status)
		{
			return status;
		}
	}

	protected IInstanceMember m_weight;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Weight")
			{
				m_weight = AgentMeta.ParseProperty(property_t2.value);
			}
		}
	}

	protected virtual int GetWeight(Agent pAgent)
	{
		if (m_weight != null)
		{
			return ((CInstanceMember<int>)m_weight).GetValue(pAgent);
		}
		return 0;
	}

	public override bool IsManagingChildrenAsSubTrees()
	{
		return false;
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorWeightTask();
	}
}
