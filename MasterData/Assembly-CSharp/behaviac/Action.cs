using System.Collections.Generic;

namespace behaviac;

public class Action : BehaviorNode
{
	private class ActionTask : LeafTask
	{
		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			return true;
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			return ((Action)_0024rD())._0024fe(_1, _1);
		}
	}

	protected IMethod m_method;

	protected IMethod m_resultFunctor;

	protected EBTStatus m_resultOption;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Method")
			{
				if (!string.IsNullOrEmpty(property_t2.value))
				{
					m_method = AgentMeta._0024wB(property_t2.value);
				}
			}
			else if (property_t2.name == "ResultOption")
			{
				if (property_t2.value == "BT_INVALID")
				{
					m_resultOption = EBTStatus.BT_INVALID;
				}
				else if (property_t2.value == "BT_FAILURE")
				{
					m_resultOption = EBTStatus.BT_FAILURE;
				}
				else if (property_t2.value == "BT_RUNNING")
				{
					m_resultOption = EBTStatus.BT_RUNNING;
				}
				else
				{
					m_resultOption = EBTStatus.BT_SUCCESS;
				}
			}
			else if (property_t2.name == "ResultFunctor" && !string.IsNullOrEmpty(property_t2.value))
			{
				m_resultFunctor = AgentMeta._0024wB(property_t2.value);
			}
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Action))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	public EBTStatus _0024fe(Agent _1, EBTStatus _1)
	{
		EBTStatus eBTStatus = EBTStatus.BT_SUCCESS;
		if (m_method != null)
		{
			if (m_resultOption != EBTStatus.BT_INVALID)
			{
				m_method._0024Iyc(_1);
				return m_resultOption;
			}
			if (m_resultFunctor != null)
			{
				return ((TValue<EBTStatus>)m_resultFunctor._0024bYc(_1, m_method)).value;
			}
			return ((TValue<EBTStatus>)m_method._0024AYc(_1)).value;
		}
		return _0024QYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new ActionTask();
	}
}
