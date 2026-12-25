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

	public override void _0024mZc(Agent p1, Effector.EPhase p2)
	{
		for (int i = 0; i < m_effectors.Count; i++)
		{
			m_effectors.get_Item(i)._0024hd(p1);
		}
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is StartCondition))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public int _0024Te()
	{
		return m_targetId;
	}

	protected override BehaviorTask _0024HZc()
	{
		return null;
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		if (m_loadAttachment)
		{
			Effector.EffectorConfig effectorConfig = new Effector.EffectorConfig();
			if (effectorConfig._0024iZc(p3))
			{
				m_effectors.Add(effectorConfig);
			}
			return;
		}
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "TargetFSMNodeId")
			{
				m_targetId = Convert.ToInt32(property_t2.value);
			}
		}
	}
}
