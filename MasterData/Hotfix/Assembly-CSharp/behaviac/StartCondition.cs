using System;
using System.Collections.Generic;

namespace behaviac;

public class StartCondition : Precondition
{
	protected List<Effector.EffectorConfig> m_effectors = new List<Effector.EffectorConfig>();

	protected int m_targetId = -1;

	public int TargetStateId
	{
		get
		{
			return m_targetId;
		}
		set
		{
			m_targetId = value;
		}
	}

	public override void ApplyEffects(Agent pAgent, Effector.EPhase phase)
	{
		for (int i = 0; i < m_effectors.Count; i++)
		{
			m_effectors.get_Item(i).Execute(pAgent);
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is StartCondition))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public int TargetNodeId()
	{
		return m_targetId;
	}

	protected override BehaviorTask createTask()
	{
		return null;
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		if (m_loadAttachment)
		{
			Effector.EffectorConfig effectorConfig = new Effector.EffectorConfig();
			if (effectorConfig.load(properties))
			{
				m_effectors.Add(effectorConfig);
			}
			return;
		}
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "TargetFSMNodeId")
			{
				m_targetId = Convert.ToInt32(property_t2.value);
			}
		}
	}
}
