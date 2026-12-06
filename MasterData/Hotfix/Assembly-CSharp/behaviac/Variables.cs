using System.Collections.Generic;

namespace behaviac;

public class Variables
{
	protected Dictionary<uint, IInstantiatedVariable> m_variables = new Dictionary<uint, IInstantiatedVariable>();

	public Dictionary<uint, IInstantiatedVariable> Vars => m_variables;

	public Variables(Dictionary<uint, IInstantiatedVariable> vars)
	{
		m_variables = vars;
	}

	public Variables()
	{
		m_variables = new Dictionary<uint, IInstantiatedVariable>();
	}

	public bool IsExisting(uint varId)
	{
		return m_variables.ContainsKey(varId);
	}

	public virtual IInstantiatedVariable GetVariable(uint varId)
	{
		if (m_variables != null && m_variables.ContainsKey(varId))
		{
			return m_variables.get_Item(varId);
		}
		return null;
	}

	public virtual void AddVariable(uint varId, IInstantiatedVariable pVar, int stackIndex)
	{
		m_variables.set_Item(varId, pVar);
	}

	public void Log(Agent agent)
	{
	}

	public void UnLoad(string variableName)
	{
		uint key = Utils.MakeVariableId(variableName);
		if (m_variables.ContainsKey(key))
		{
			m_variables.Remove(key);
		}
	}

	public void Unload()
	{
	}

	public void CopyTo(Agent pAgent, Variables target)
	{
		target.m_variables.Clear();
		Dictionary<uint, IInstantiatedVariable>.KeyCollection.Enumerator enumerator = m_variables.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			IInstantiatedVariable value = m_variables.get_Item(current).clone();
			target.m_variables.set_Item(current, value);
		}
		if ((object)pAgent != null)
		{
			enumerator = target.m_variables.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current2 = enumerator.Current;
				m_variables.get_Item(current2).CopyTo(pAgent);
			}
		}
	}

	private void Save(ISerializableNode node)
	{
		CSerializationID chidlId = new CSerializationID("vars");
		ISerializableNode node2 = node.newChild(chidlId);
		Dictionary<uint, IInstantiatedVariable>.ValueCollection.Enumerator enumerator = m_variables.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Save(node2);
		}
	}
}
