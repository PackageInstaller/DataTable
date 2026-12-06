using System.Collections.Generic;

namespace behaviac;

public class DecoratorNot : DecoratorNode
{
	private class DecoratorNotTask : DecoratorTask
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
			return status switch
			{
				EBTStatus.BT_FAILURE => EBTStatus.BT_SUCCESS, 
				EBTStatus.BT_SUCCESS => EBTStatus.BT_FAILURE, 
				_ => status, 
			};
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is DecoratorNot))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public override bool Evaluate(Agent pAgent)
	{
		return !m_children.get_Item(0).Evaluate(pAgent);
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorNotTask();
	}
}
