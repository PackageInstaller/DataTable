using System.Collections.Generic;

namespace behaviac;

public class End : BehaviorNode
{
	private class EndTask : LeafTask
	{
		private EBTStatus _0024ge(Agent p1)
		{
			if (!(_0024rD() is End end))
			{
				return EBTStatus.BT_SUCCESS;
			}
			return end._0024WZc(p1);
		}

		private bool _0024Ge()
		{
			if (!(_0024rD() is End end))
			{
				return false;
			}
			return end._0024Fe();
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
			BehaviorTreeTask behaviorTreeTask = null;
			if (!_0024Ge())
			{
				behaviorTreeTask = RootTask;
			}
			else if (p1 != null)
			{
				behaviorTreeTask = p1.CurrentTreeTask;
			}
			behaviorTreeTask?._0024de(_0024ge(p1));
			return EBTStatus.BT_RUNNING;
		}
	}

	protected IInstanceMember m_endStatus;

	protected bool m_endOutside;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	protected virtual EBTStatus _0024WZc(Agent p1)
	{
		if (m_endStatus == null)
		{
			return EBTStatus.BT_SUCCESS;
		}
		return ((CInstanceMember<EBTStatus>)m_endStatus)._0024Ozc(p1);
	}

	protected bool _0024Fe()
	{
		return m_endOutside;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new EndTask();
	}
}
