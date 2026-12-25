using System.Collections.Generic;

namespace behaviac;

public class Action : BehaviorNode
{
	private class ActionTask : LeafTask
	{
		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			return ((Action)_0024rD())._0024fe(p1, p2);
		}
	}

	protected IMethod m_method;

	protected IMethod m_resultFunctor;

	protected EBTStatus m_resultOption;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Action))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public EBTStatus _0024fe(Agent p1, EBTStatus p2)
	{
		EBTStatus eBTStatus = EBTStatus.BT_SUCCESS;
		if (m_method != null)
		{
			if (m_resultOption != EBTStatus.BT_INVALID)
			{
				m_method._0024Dzc(p1);
				return m_resultOption;
			}
			if (m_resultFunctor != null)
			{
				return ((TValue<EBTStatus>)m_resultFunctor._0024wzc(p1, m_method)).value;
			}
			return ((TValue<EBTStatus>)m_method._0024Vzc(p1)).value;
		}
		return _0024LZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new ActionTask();
	}
}
