using System;
using System.Collections.Generic;

namespace behaviac;

public class Precondition : AttachAction
{
	public enum EPhase
	{
		E_ENTER,
		E_UPDATE,
		E_BOTH
	}

	public class PreconditionConfig : ActionConfig
	{
		public EPhase m_phase;

		public bool m_bAnd;

		public override bool load(List<property_t> properties)
		{
			bool result = base.load(properties);
			try
			{
				for (int i = 0; i < properties.Count; i++)
				{
					property_t property_t2 = properties.get_Item(i);
					if (property_t2.name == "BinaryOperator")
					{
						if (property_t2.value == "Or")
						{
							m_bAnd = false;
						}
						else if (property_t2.value == "And")
						{
							m_bAnd = true;
						}
					}
					else if (property_t2.name == "Phase")
					{
						if (property_t2.value == "Enter")
						{
							m_phase = EPhase.E_ENTER;
						}
						else if (property_t2.value == "Update")
						{
							m_phase = EPhase.E_UPDATE;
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
			return ((PreconditionConfig)m_ActionConfig).m_phase;
		}
		set
		{
			((PreconditionConfig)m_ActionConfig).m_phase = value;
		}
	}

	public bool IsAnd
	{
		get
		{
			return ((PreconditionConfig)m_ActionConfig).m_bAnd;
		}
		set
		{
			((PreconditionConfig)m_ActionConfig).m_bAnd = value;
		}
	}

	public Precondition()
	{
		m_ActionConfig = new PreconditionConfig();
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Precondition))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}
}
