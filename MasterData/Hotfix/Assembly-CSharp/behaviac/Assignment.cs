using System.Collections.Generic;

namespace behaviac;

public class Assignment : BehaviorNode
{
	private class AssignmentTask : LeafTask
	{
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

		protected override bool onenter(Agent pAgent)
		{
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			Assignment assignment = (Assignment)GetNode();
			EBTStatus result = EBTStatus.BT_SUCCESS;
			if (assignment.m_opl != null)
			{
				if (assignment.m_bCast)
				{
					assignment.m_opl.SetValueAs(pAgent, assignment.m_opr);
				}
				else
				{
					assignment.m_opl.SetValue(pAgent, assignment.m_opr);
				}
			}
			else
			{
				result = assignment.update_impl(pAgent, childStatus);
			}
			return result;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected bool m_bCast;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "CastRight")
			{
				m_bCast = property_t2.value == "true";
			}
			else if (property_t2.name == "Opl")
			{
				m_opl = AgentMeta.ParseProperty(property_t2.value);
			}
			else if (property_t2.name == "Opr")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opr = AgentMeta.ParseProperty(property_t2.value);
				}
				else
				{
					m_opr = AgentMeta.ParseMethod(property_t2.value);
				}
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Assignment))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new AssignmentTask();
	}
}
