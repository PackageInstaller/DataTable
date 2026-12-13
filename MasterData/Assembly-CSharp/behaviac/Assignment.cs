using System.Collections.Generic;

namespace behaviac;

public class Assignment : BehaviorNode
{
	private class AssignmentTask : LeafTask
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
			Assignment assignment = (Assignment)_0024rD();
			EBTStatus result = EBTStatus.BT_SUCCESS;
			if (assignment.m_opl != null)
			{
				if (assignment.m_bCast)
				{
					assignment.m_opl._0024pyc(_1, assignment.m_opr);
				}
				else
				{
					assignment.m_opl._0024Oyc(_1, assignment.m_opr);
				}
			}
			else
			{
				result = assignment._0024QYc(_1, _1);
			}
			return result;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected bool m_bCast;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "CastRight")
			{
				m_bCast = property_t2.value == "true";
			}
			else if (property_t2.name == "Opl")
			{
				m_opl = AgentMeta._0024vB(property_t2.value);
			}
			else if (property_t2.name == "Opr")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opr = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					m_opr = AgentMeta._0024wB(property_t2.value);
				}
			}
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Assignment))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new AssignmentTask();
	}
}
