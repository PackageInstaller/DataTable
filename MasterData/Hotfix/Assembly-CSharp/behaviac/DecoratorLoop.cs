using System.Collections.Generic;

namespace behaviac;

public class DecoratorLoop : DecoratorCount
{
	private class DecoratorLoopTask : DecoratorCountTask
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
			if (m_n > 0)
			{
				m_n--;
				if (m_n == 0)
				{
					return EBTStatus.BT_SUCCESS;
				}
				return EBTStatus.BT_RUNNING;
			}
			if (m_n == -1)
			{
				return EBTStatus.BT_RUNNING;
			}
			return EBTStatus.BT_SUCCESS;
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			DecoratorLoop decoratorLoop = (DecoratorLoop)m_node;
			if (decoratorLoop.m_bDoneWithinFrame)
			{
				EBTStatus eBTStatus = EBTStatus.BT_INVALID;
				for (int i = 0; i < m_n; i++)
				{
					eBTStatus = m_root.exec(pAgent, childStatus);
					if (decoratorLoop.m_bDecorateWhenChildEnds)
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
			return base.update(pAgent, childStatus);
		}
	}

	protected bool m_bDoneWithinFrame;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "DoneWithinFrame" && property_t2.value == "true")
			{
				m_bDoneWithinFrame = true;
			}
		}
	}

	public int Count(Agent pAgent)
	{
		return base.GetCount(pAgent);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is DecoratorLoop))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorLoopTask();
	}
}
