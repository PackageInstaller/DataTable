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

	public override void _0024rYc(Agent _1, Effector.EPhase _1)
	{
		for (int i = 0; i < m_effectors.Count; i++)
		{
			m_effectors.get_Item(i)._0024hd(_1);
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is StartCondition))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	public int _0024Te()
	{
		return m_targetId;
	}

	protected override BehaviorTask _0024MYc()
	{
		return null;
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		if (m_loadAttachment)
		{
			Effector.EffectorConfig effectorConfig = new Effector.EffectorConfig();
			if (effectorConfig._0024nYc(_1))
			{
				m_effectors.Add(effectorConfig);
			}
			return;
		}
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "TargetFSMNodeId")
			{
				m_targetId = Convert.ToInt32(property_t2.value);
			}
		}
	}
}
