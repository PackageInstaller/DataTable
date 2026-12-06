using System.Collections.Generic;

namespace behaviac;

public class DecoratorCountLimit : DecoratorCount
{
	private class DecoratorCountLimitTask : DecoratorCountTask
	{
		private bool m_bInited;

		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
			((DecoratorCountLimitTask)target).m_bInited = m_bInited;
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
			CSerializationID attrId = new CSerializationID("inited");
			node.setAttr(attrId, m_bInited);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override bool onenter(Agent pAgent)
		{
			if ((m_node as DecoratorCountLimit).CheckIfReInit(pAgent))
			{
				m_bInited = false;
			}
			if (!m_bInited)
			{
				m_bInited = true;
				int count = GetCount(pAgent);
				m_n = count;
			}
			if (m_n > 0)
			{
				m_n--;
				return true;
			}
			if (m_n == 0)
			{
				return false;
			}
			if (m_n == -1)
			{
				return true;
			}
			return false;
		}

		protected override EBTStatus decorate(EBTStatus status)
		{
			return status;
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is DecoratorCountLimit))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorCountLimitTask();
	}

	public bool CheckIfReInit(Agent pAgent)
	{
		return EvaluteCustomCondition(pAgent);
	}
}
