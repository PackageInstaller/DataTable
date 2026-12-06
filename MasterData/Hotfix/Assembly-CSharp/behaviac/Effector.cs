using System;
using System.Collections.Generic;

namespace behaviac;

public class Effector : AttachAction
{
	public enum EPhase
	{
		E_SUCCESS,
		E_FAILURE,
		E_BOTH
	}

	public class EffectorConfig : ActionConfig
	{
		public EPhase m_phase;

		public override bool load(List<property_t> properties)
		{
			bool result = base.load(properties);
			try
			{
				for (int i = 0; i < properties.Count; i++)
				{
					property_t property_t2 = properties.get_Item(i);
					if (property_t2.name == "Phase")
					{
						if (property_t2.value == "Success")
						{
							m_phase = EPhase.E_SUCCESS;
						}
						else if (property_t2.value == "Failure")
						{
							m_phase = EPhase.E_FAILURE;
						}
						else if (property_t2.value == "Both")
						{
							m_phase = EPhase.E_BOTH;
						}
						break;
					}
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
	}

	public EPhase Phase
	{
		get
		{
			return ((EffectorConfig)m_ActionConfig).m_phase;
		}
		set
		{
			((EffectorConfig)m_ActionConfig).m_phase = value;
		}
	}

	public Effector()
	{
		m_ActionConfig = new EffectorConfig();
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Effector))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}
}
