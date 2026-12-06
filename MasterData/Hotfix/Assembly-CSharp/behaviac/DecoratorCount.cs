using System.Collections.Generic;

namespace behaviac;

public abstract class DecoratorCount : DecoratorNode
{
	protected abstract class DecoratorCountTask : DecoratorTask
	{
		protected int m_n;

		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
			((DecoratorCountTask)target).m_n = m_n;
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
			CSerializationID attrId = new CSerializationID("count");
			node.setAttr(attrId, m_n);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override bool onenter(Agent pAgent)
		{
			base.onenter(pAgent);
			int count = GetCount(pAgent);
			if (count == 0)
			{
				return false;
			}
			m_n = count;
			return true;
		}

		public int GetCount(Agent pAgent)
		{
			return ((DecoratorCount)GetNode())?.GetCount(pAgent) ?? 0;
		}
	}

	protected IInstanceMember m_count;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Count")
			{
				m_count = AgentMeta.ParseProperty(property_t2.value);
			}
		}
	}

	protected virtual int GetCount(Agent pAgent)
	{
		if (m_count != null)
		{
			return ((CInstanceMember<int>)m_count).GetValue(pAgent);
		}
		return 0;
	}
}
