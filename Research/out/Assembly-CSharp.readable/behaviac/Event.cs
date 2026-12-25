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

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public void _0024jd(Agent p1, Dictionary<uint, IInstantiatedVariable> p2)
	{
		if (!string.IsNullOrEmpty(m_referencedBehaviorPath) && p1 != null)
		{
			TriggerMode p3 = _0024Id();
			p1.bteventtree(p1, m_referencedBehaviorPath, p3);
			p1.CurrentTreeTask._0024ae(p2);
			p1.btexec();
		}
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Event))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return null;
	}
}
