using System.Collections.Generic;

namespace behaviac;

public class WaitState : State
{
	private class WaitStateTask : StateTask
	{
		private double m_start;

		private double m_time;

		private long m_intStart;

		private int m_intTime;

		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
			WaitStateTask waitStateTask = (WaitStateTask)target;
			waitStateTask.m_start = m_start;
			waitStateTask.m_time = m_time;
			waitStateTask.m_intStart = m_intStart;
			waitStateTask.m_intTime = m_intTime;
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
			CSerializationID attrId = new CSerializationID("start");
			node.setAttr(attrId, m_start);
			CSerializationID attrId2 = new CSerializationID("time");
			node.setAttr(attrId2, m_time);
			CSerializationID attrId3 = new CSerializationID("intstart");
			node.setAttr(attrId3, m_intStart);
			CSerializationID attrId4 = new CSerializationID("inttime");
			node.setAttr(attrId4, m_intTime);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		private double GetTime(Agent pAgent)
		{
			if (!(GetNode() is WaitState waitState))
			{
				return 0.0;
			}
			return waitState.GetTime(pAgent);
		}

		private int GetIntTime(Agent pAgent)
		{
			if (!(GetNode() is WaitState waitState))
			{
				return 0;
			}
			return waitState.GetIntTime(pAgent);
		}

		protected override bool onenter(Agent pAgent)
		{
			m_nextStateId = -1;
			if (Workspace.Instance.UseIntValue)
			{
				m_intStart = Workspace.Instance.IntValueSinceStartup;
				m_intTime = GetIntTime(pAgent);
				return m_intTime >= 0;
			}
			m_start = Workspace.Instance.DoubleValueSinceStartup;
			m_time = GetTime(pAgent);
			return m_time >= 0.0;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			WaitState waitState = (WaitState)m_node;
			if (Workspace.Instance.UseIntValue)
			{
				if (Workspace.Instance.IntValueSinceStartup - m_intStart >= m_intTime)
				{
					waitState.Update(pAgent, out m_nextStateId);
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (Workspace.Instance.DoubleValueSinceStartup - m_start >= m_time)
			{
				waitState.Update(pAgent, out m_nextStateId);
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}
	}

	protected IInstanceMember m_time;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Time")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_time = AgentMeta.ParseProperty(property_t2.value);
				}
				else
				{
					m_time = AgentMeta.ParseMethod(property_t2.value);
				}
			}
		}
	}

	protected virtual double GetTime(Agent pAgent)
	{
		double result = 0.0;
		if (m_time != null)
		{
			if (m_time is CInstanceMember<double>)
			{
				result = ((CInstanceMember<double>)m_time).GetValue(pAgent);
			}
			else if (m_time is CInstanceMember<float>)
			{
				result = ((CInstanceMember<float>)m_time).GetValue(pAgent);
			}
			else if (m_time is CInstanceMember<int>)
			{
				result = ((CInstanceMember<int>)m_time).GetValue(pAgent);
			}
		}
		return result;
	}

	protected virtual int GetIntTime(Agent pAgent)
	{
		int result = 0;
		if (m_time != null && m_time is CInstanceMember<int>)
		{
			result = ((CInstanceMember<int>)m_time).GetValue(pAgent);
		}
		return result;
	}

	protected override BehaviorTask createTask()
	{
		return new WaitStateTask();
	}
}
