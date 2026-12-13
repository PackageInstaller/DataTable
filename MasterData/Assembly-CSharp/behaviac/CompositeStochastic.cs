using System.Collections.Generic;
using _0024a;

namespace behaviac;

public abstract class CompositeStochastic : BehaviorNode
{
	public class CompositeStochasticTask : CompositeTask
	{
		protected List<int> m_set = new List<int>();

		public static float _0024Je(IMethod _1, Agent _1)
		{
			float num = 0f;
			if (_1 != null)
			{
				return ((CInstanceMember<float>)_1)._0024Tyc(_1);
			}
			return _0024a._0024A._0024uc()._0024Uc();
		}

		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
			((CompositeStochasticTask)_1).m_set = m_set;
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
			CSerializationID cSerializationID = new CSerializationID("set");
			_1._0024gYc(cSerializationID, m_set);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			_0024ke(_1);
			m_activeChildIndex = 0;
			return true;
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
			base._0024zYc(_1, _1);
		}

		private void _0024ke(Agent _1)
		{
			CompositeStochastic compositeStochastic = (CompositeStochastic)_0024rD();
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
				int num = (int)((float)count * _0024Je(compositeStochastic?.m_method, _1));
				int num2 = (int)((float)count * _0024Je(compositeStochastic?.m_method, _1));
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

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "RandomGenerator")
			{
				m_method = AgentMeta._0024wB(property_t2.value);
			}
		}
	}

	public bool _0024je(Agent _1)
	{
		return _0024eD(_1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is CompositeStochastic))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}
}
