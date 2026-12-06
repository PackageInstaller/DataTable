using System.Collections.Generic;

namespace behaviac;

public abstract class CompositeStochastic : BehaviorNode
{
	public class CompositeStochasticTask : CompositeTask
	{
		protected List<int> m_set = new List<int>();

		public static float GetRandomValue(IMethod method, Agent pAgent)
		{
			float num = 0f;
			if (method != null)
			{
				return ((CInstanceMember<float>)method).GetValue(pAgent);
			}
			return RandomGenerator.GetInstance().GetRandom();
		}

		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
			((CompositeStochasticTask)target).m_set = m_set;
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
			CSerializationID attrId = new CSerializationID("set");
			node.setAttr(attrId, m_set);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override bool onenter(Agent pAgent)
		{
			random_child(pAgent);
			m_activeChildIndex = 0;
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			base.onexit(pAgent, s);
		}

		private void random_child(Agent pAgent)
		{
			CompositeStochastic compositeStochastic = (CompositeStochastic)GetNode();
			int count = m_children.Count;
			if (m_set.Count != count)
			{
				m_set.Clear();
				for (int i = 0; i < count; i++)
				{
					m_set.Add(i);
				}
			}
			for (int j = 0; j < count; j++)
			{
				int num = (int)((float)count * GetRandomValue(compositeStochastic?.m_method, pAgent));
				int num2 = (int)((float)count * GetRandomValue(compositeStochastic?.m_method, pAgent));
				if (num != num2)
				{
					int value = m_set.get_Item(num);
					m_set.set_Item(num, m_set.get_Item(num2));
					m_set.set_Item(num2, value);
				}
			}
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

	public bool CheckIfInterrupted(Agent pAgent)
	{
		return EvaluteCustomCondition(pAgent);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is CompositeStochastic))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}
}
