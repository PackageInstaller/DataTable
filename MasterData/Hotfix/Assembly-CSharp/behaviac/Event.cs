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

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Task")
			{
				m_event = AgentMeta.ParseMethod(property_t2.value, ref m_eventName);
			}
			else if (property_t2.name == "ReferenceFilename")
			{
				m_referencedBehaviorPath = property_t2.value;
				if (Config.PreloadBehaviors)
				{
					Workspace.Instance.LoadBehaviorTree(m_referencedBehaviorPath);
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

	public string GetEventName()
	{
		return m_eventName;
	}

	public bool TriggeredOnce()
	{
		return m_bTriggeredOnce;
	}

	public TriggerMode GetTriggerMode()
	{
		return m_triggerMode;
	}

	public void switchTo(Agent pAgent, Dictionary<uint, IInstantiatedVariable> eventParams)
	{
		if (!string.IsNullOrEmpty(m_referencedBehaviorPath) && (object)pAgent != null)
		{
			TriggerMode triggerMode = GetTriggerMode();
			pAgent.bteventtree(pAgent, m_referencedBehaviorPath, triggerMode);
			pAgent.CurrentBT.AddVariables(eventParams);
			pAgent.btexec();
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Event))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return null;
	}
}
