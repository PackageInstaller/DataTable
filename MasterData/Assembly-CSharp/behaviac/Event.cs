using System.Collections.Generic;

namespace behaviac;

public class Event : ConditionBase
{
	protected IMethod m_event;

	protected string m_eventName;

	protected string m_referencedBehaviorPath;

	protected TriggerMode m_triggerMode;

	protected bool m_bTriggeredOnce;

	public Event()
	{
		m_eventName = null;
		m_bTriggeredOnce = false;
		m_triggerMode = TriggerMode.TM_Transfer;
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Task")
			{
				m_event = AgentMeta._0024VB(property_t2.value, ref m_eventName);
			}
			else if (property_t2.name == "ReferenceFilename")
			{
				m_referencedBehaviorPath = property_t2.value;
				if (Config.PreloadBehaviors)
				{
					Workspace.Instance._0024vE(m_referencedBehaviorPath);
				}
			}
			else if (property_t2.name == "TriggeredOnce")
			{
				m_bTriggeredOnce = property_t2.value == "true";
			}
			else if (property_t2.name == "TriggerMode")
			{
				if (property_t2.value == "Transfer")
				{
					m_triggerMode = TriggerMode.TM_Transfer;
				}
				else if (property_t2.value == "Return")
				{
					m_triggerMode = TriggerMode.TM_Return;
				}
			}
		}
	}

	public string _0024Hd()
	{
		return m_eventName;
	}

	public bool _0024id()
	{
		return m_bTriggeredOnce;
	}

	public TriggerMode _0024Id()
	{
		return m_triggerMode;
	}

	public void _0024jd(Agent _1, Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (!string.IsNullOrEmpty(m_referencedBehaviorPath) && _1 != null)
		{
			TriggerMode triggerMode = _0024Id();
			_1.bteventtree(_1, m_referencedBehaviorPath, triggerMode);
			_1.CurrentTreeTask._0024ae(_1);
			_1.btexec();
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Event))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return null;
	}
}
