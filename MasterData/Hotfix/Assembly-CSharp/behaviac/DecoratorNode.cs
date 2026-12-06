using System.Collections.Generic;

namespace behaviac;

public abstract class DecoratorNode : BehaviorNode
{
	public bool m_bDecorateWhenChildEnds;

	public DecoratorNode()
	{
		m_bDecorateWhenChildEnds = false;
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "DecorateWhenChildEnds" && property_t2.value == "true")
			{
				m_bDecorateWhenChildEnds = true;
			}
		}
	}

	public override bool IsManagingChildrenAsSubTrees()
	{
		return true;
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is DecoratorNode))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}
}
