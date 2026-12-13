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

		public override bool _0024ruc(List<property_t> _1)
		{
			bool result = base._0024ruc(_1);
			try
			{
				for (int i = 0; i < _1.Count; i++)
				{
					property_t property_t2 = _1.get_Item(i);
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

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Precondition))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}
}
