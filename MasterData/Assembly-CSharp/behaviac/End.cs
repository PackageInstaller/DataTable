using System.Collections.Generic;

namespace behaviac;

public class End : BehaviorNode
{
	private class EndTask : LeafTask
	{
		private EBTStatus _0024ge(Agent _1)
		{
			if (!(_0024rD() is End end))
			{
				return EBTStatus.BT_SUCCESS;
			}
			return end._0024FUc(_1);
		}

		private bool _0024Ge()
		{
			if (!(_0024rD() is End end))
			{
				return false;
			}
			return end._0024Fe();
		}

		protected override bool _0024CUc(Agent _1)
		{
			return true;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			BehaviorTreeTask behaviorTreeTask = null;
			if (!_0024Ge())
			{
				behaviorTreeTask = RootTask;
			}
			else if (_1 != null)
			{
				behaviorTreeTask = _1.CurrentTreeTask;
			}
			behaviorTreeTask?._0024de(_0024ge(_1));
			return EBTStatus.BT_RUNNING;
		}
	}

	protected IInstanceMember m_endStatus;

	protected bool m_endOutside;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "EndStatus")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_endStatus = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					m_endStatus = AgentMeta._0024wB(property_t2.value);
				}
			}
			else if (property_t2.name == "EndOutside")
			{
				m_endOutside = property_t2.value == "true";
			}
		}
	}

	protected virtual EBTStatus _0024FUc(Agent _1)
	{
		if (m_endStatus == null)
		{
			return EBTStatus.BT_SUCCESS;
		}
		return ((CInstanceMember<EBTStatus>)m_endStatus)._0024XTc(_1);
	}

	protected bool _0024Fe()
	{
		return m_endOutside;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new EndTask();
	}
}
