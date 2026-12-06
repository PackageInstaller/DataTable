using System.Collections.Generic;

namespace behaviac;

public class DecoratorLog : DecoratorNode
{
	private class DecoratorLogTask : DecoratorTask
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
			_ = (DecoratorLog)GetNode();
			return status;
		}
	}

	protected string m_message;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Log")
			{
				m_message = property_t2.value;
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is DecoratorLog))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorLogTask();
	}
}
