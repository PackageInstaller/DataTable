using System;
using System.Collections.Generic;

namespace behaviac;

public class Context
{
	public struct HeapItem_t : IComparable<HeapItem_t>
	{
		public int priority;

		public Dictionary<int, Agent> agents;

		public int CompareTo(HeapItem_t other)
		{
			if (priority < other.priority)
			{
				return -1;
			}
			if (priority > other.priority)
			{
				return 1;
			}
			return 0;
		}
	}

	private static Dictionary<int, Context> ms_contexts = new Dictionary<int, Context>();

	private Dictionary<string, Agent> m_namedAgents = new Dictionary<string, Agent>();

	private List<HeapItem_t> m_agents;

	private int m_context_id = -1;

	private bool m_IsExecuting;

	private List<Agent> delayAddedAgents = new List<Agent>();

	private List<Agent> delayRemovedAgents = new List<Agent>();

	public List<HeapItem_t> Agents
	{
		get
		{
			if (m_agents == null)
			{
				m_agents = new List<HeapItem_t>();
			}
			return m_agents;
		}
		set
		{
			m_agents = value;
		}
	}

	private Context(int contextId)
	{
		m_context_id = contextId;
		m_IsExecuting = false;
	}

	private int GetContextId()
	{
		return m_context_id;
	}

	public static Context GetContext(int contextId)
	{
		if (ms_contexts.ContainsKey(contextId))
		{
			return ms_contexts.get_Item(contextId);
		}
		Context context = new Context(contextId);
		ms_contexts.set_Item(contextId, context);
		return context;
	}

	public static void Cleanup(int contextId)
	{
		if (ms_contexts != null)
		{
			if (contextId == -1)
			{
				ms_contexts.Clear();
			}
			else if (ms_contexts.ContainsKey(contextId))
			{
				ms_contexts.Remove(contextId);
			}
		}
	}

	public static void AddAgent(Agent pAgent)
	{
		if ((object)pAgent == null)
		{
			return;
		}
		Context context = GetContext(pAgent.GetContextId());
		if (context != null)
		{
			if (context.m_IsExecuting)
			{
				context.delayAddedAgents.Add(pAgent);
			}
			else
			{
				context.addAgent_(pAgent);
			}
		}
	}

	public static void RemoveAgent(Agent pAgent)
	{
		if ((object)pAgent == null)
		{
			return;
		}
		Context context = GetContext(pAgent.GetContextId());
		if (context != null)
		{
			if (context.m_IsExecuting)
			{
				context.delayRemovedAgents.Add(pAgent);
			}
			else
			{
				context.removeAgent_(pAgent);
			}
		}
	}

	private void DelayProcessingAgents()
	{
		if (delayAddedAgents.Count > 0)
		{
			for (int i = 0; i < delayAddedAgents.Count; i++)
			{
				addAgent_(delayAddedAgents.get_Item(i));
			}
			delayAddedAgents.Clear();
		}
		if (delayRemovedAgents.Count > 0)
		{
			for (int j = 0; j < delayRemovedAgents.Count; j++)
			{
				removeAgent_(delayRemovedAgents.get_Item(j));
			}
			delayRemovedAgents.Clear();
		}
	}

	private void addAgent_(Agent pAgent)
	{
		int id = pAgent.GetId();
		int priority = pAgent.GetPriority();
		int num = Agents.FindIndex((HeapItem_t h) => h.priority == priority);
		if (num == -1)
		{
			HeapItem_t item = default;
			item.agents = new Dictionary<int, Agent>();
			item.priority = priority;
			item.agents.set_Item(id, pAgent);
			Agents.Add(item);
		}
		else
		{
			Agents.get_Item(num).agents.set_Item(id, pAgent);
		}
	}

	private void removeAgent_(Agent pAgent)
	{
		int id = pAgent.GetId();
		int priority = pAgent.GetPriority();
		int num = Agents.FindIndex((HeapItem_t h) => h.priority == priority);
		if (num != -1 && Agents.get_Item(num).agents.ContainsKey(id))
		{
			Agents.get_Item(num).agents.Remove(id);
		}
	}

	public static void execAgents(int contextId)
	{
		if (contextId >= 0)
		{
			GetContext(contextId)?.execAgents_();
			return;
		}
		Dictionary<int, Context>.ValueCollection.Enumerator enumerator = ms_contexts.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current?.execAgents_();
		}
	}

	private void execAgents_()
	{
		if (!Workspace.Instance.IsExecAgents)
		{
			return;
		}
		m_IsExecuting = true;
		Agents.Sort();
		for (int i = 0; i < Agents.Count; i++)
		{
			Dictionary<int, Agent>.ValueCollection.Enumerator enumerator = Agents.get_Item(i).agents.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsActive())
				{
					enumerator.Current.btexec();
					if (!Workspace.Instance.IsExecAgents)
					{
						break;
					}
				}
			}
		}
		m_IsExecuting = false;
		DelayProcessingAgents();
	}

	private void LogCurrentState()
	{
		_ = $"LogCurrentStates {m_context_id} {Agents.Count}";
		for (int i = 0; i < Agents.Count; i++)
		{
			Dictionary<int, Agent>.ValueCollection.Enumerator enumerator = Agents.get_Item(i).agents.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsMasked())
				{
					enumerator.Current.LogVariables(bForce: true);
					enumerator.Current.LogRunningNodes();
				}
			}
		}
	}

	public static void LogCurrentStates(int contextId)
	{
		if (contextId >= 0)
		{
			GetContext(contextId)?.LogCurrentState();
			return;
		}
		Dictionary<int, Context>.ValueCollection.Enumerator enumerator = ms_contexts.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.LogCurrentState();
		}
	}

	private void CleanupInstances()
	{
		m_namedAgents.Clear();
	}

	private static bool GetClassNameString(string variableName, ref string className)
	{
		int num = variableName.LastIndexOf(':');
		if (num > 0)
		{
			className = variableName.Substring(0, num - 1);
			return true;
		}
		className = variableName;
		return true;
	}

	public bool BindInstance(Agent pAgentInstance, string agentInstanceName)
	{
		if (string.IsNullOrEmpty(agentInstanceName))
		{
			agentInstanceName = pAgentInstance.GetType().FullName;
		}
		if (Agent.IsNameRegistered(agentInstanceName))
		{
			string registeredClassName = Agent.GetRegisteredClassName(agentInstanceName);
			if (Agent.IsDerived(pAgentInstance, registeredClassName))
			{
				m_namedAgents.set_Item(agentInstanceName, pAgentInstance);
				return true;
			}
		}
		return false;
	}

	public bool BindInstance(Agent pAgentInstance)
	{
		return BindInstance(pAgentInstance, null);
	}

	public bool UnbindInstance(string agentInstanceName)
	{
		if (Agent.IsNameRegistered(agentInstanceName) && m_namedAgents.ContainsKey(agentInstanceName))
		{
			m_namedAgents.Remove(agentInstanceName);
			return true;
		}
		return false;
	}

	public bool UnbindInstance<T>()
	{
		string fullName = typeof(T).FullName;
		return UnbindInstance(fullName);
	}

	public Agent GetInstance(string agentInstanceName)
	{
		if (!string.IsNullOrEmpty(agentInstanceName))
		{
			string className = null;
			GetClassNameString(agentInstanceName, ref className);
			if (m_namedAgents.ContainsKey(className))
			{
				return m_namedAgents.get_Item(className);
			}
			return null;
		}
		return null;
	}
}
