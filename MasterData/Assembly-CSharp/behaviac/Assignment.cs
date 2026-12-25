using System.Collections.Generic;

namespace behaviac;

public class Assignment : BehaviorNode
{
	private class AssignmentTask : LeafTask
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
			Assignment assignment = (Assignment)_0024rD();
			EBTStatus result = EBTStatus.BT_SUCCESS;
			if (assignment.m_opl != null)
			{
				if (assignment.m_bCast)
				{
					assignment.m_opl._0024kzc(p1, assignment.m_opr);
				}
				else
				{
					assignment.m_opl._0024Jzc(p1, assignment.m_opr);
				}
			}
			else
			{
				result = assignment._0024LZc(p1, p2);
			}
			return result;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected bool m_bCast;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Assignment))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new AssignmentTask();
	}
}
