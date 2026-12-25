using System.Collections.Generic;

namespace behaviac;

public class Variables
{
	protected Dictionary<uint, IInstantiatedVariable> m_variables = new Dictionary<uint, IInstantiatedVariable>();

	public Dictionary<uint, IInstantiatedVariable> Vars => m_variables;

	public Variables(Dictionary<uint, IInstantiatedVariable> p1)
	{
		m_variables = p1;
	}

	public Variables()
	{
		m_variables = new Dictionary<uint, IInstantiatedVariable>();
	}

	public bool _0024xe(uint p1)
	{
		return m_variables.ContainsKey(p1);
	}

	public virtual IInstantiatedVariable _0024daC(uint p1)
	{
		if (m_variables != null && m_variables.ContainsKey(p1))
		{
			return m_variables.get_Item(p1);
		}
		return null;
	}

	public virtual void _0024DaC(uint p1, IInstantiatedVariable p2, int p3)
	{
		m_variables.set_Item(p1, p2);
	}

	public void _0024Xe(Agent p1)
	{
	}

	public void _0024ye(string p1)
	{
		uint key = Utils._0024fC(p1);
		if (m_variables.ContainsKey(key))
		{
			m_variables.Remove(key);
		}
	}

	public void _0024Ye()
	{
	}

	public void _0024ze(Agent p1, Variables p2)
	{
		p2.m_variables.Clear();
		Dictionary<uint, IInstantiatedVariable>.KeyCollection.Enumerator enumerator = m_variables.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			IInstantiatedVariable value = m_variables.get_Item(current)._0024uzc();
			p2.m_variables.set_Item(current, value);
		}
		if (p1 != null)
		{
			enumerator = p2.m_variables.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current2 = enumerator.Current;
				m_variables.get_Item(current2)._0024Uzc(p1);
			}
		}
	}

	private void _0024Ze(ISerializableNode p1)
	{
		CSerializationID p2 = new CSerializationID("vars");
		ISerializableNode p3 = p1._0024AZc(p2);
		Dictionary<uint, IInstantiatedVariable>.ValueCollection.Enumerator enumerator = m_variables.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current._0024vzc(p3);
		}
	}
}
