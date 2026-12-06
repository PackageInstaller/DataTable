using System.Collections.Generic;

namespace behaviac;

public class DecoratorRepeat : DecoratorCount
{
	private class DecoratorRepeatTask : DecoratorCountTask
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

		protected override EBTStatus decorate(EBTStatus status)
		{
			return EBTStatus.BT_INVALID;
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			DecoratorNode decoratorNode = (DecoratorNode)m_node;
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			for (int i = 0; i < m_n; i++)
			{
				eBTStatus = m_root.exec(pAgent, childStatus);
				if (decoratorNode.m_bDecorateWhenChildEnds)
				{
					while (eBTStatus == EBTStatus.BT_RUNNING)
					{
						eBTStatus = base.update(pAgent, childStatus);
					}
				}
				if (eBTStatus == EBTStatus.BT_FAILURE)
				{
					return EBTStatus.BT_FAILURE;
				}
			}
			return EBTStatus.BT_SUCCESS;
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public int Count(Agent pAgent)
	{
		return base.GetCount(pAgent);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is DecoratorRepeat))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorRepeatTask();
	}
}
