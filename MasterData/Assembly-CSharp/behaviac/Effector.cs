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

		public override bool _0024nYc(List<property_t> _1)
		{
			bool result = base._0024nYc(_1);
			try
			{
				for (int i = 0; i < _1.Count; i++)
				{
					property_t property_t2 = _1.get_Item(i);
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

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Effector))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}
}
