using System.Collections.Generic;

namespace behaviac;

public class Variables
{
	protected Dictionary<uint, IInstantiatedVariable> m_variables = new Dictionary<uint, IInstantiatedVariable>();

	public Dictionary<uint, IInstantiatedVariable> Vars => m_variables;

	public Variables(Dictionary<uint, IInstantiatedVariable> _1)
	{
		m_variables = _1;
	}

	public Variables()
	{
		m_variables = new Dictionary<uint, IInstantiatedVariable>();
	}

	public bool _0024xe(uint _1)
	{
		return m_variables.ContainsKey(_1);
	}

	public virtual IInstantiatedVariable _0024izc(uint _1)
	{
		if (m_variables != null && m_variables.ContainsKey(_1))
		{
			return m_variables.get_Item(_1);
		}
		return null;
	}

	public virtual void _0024Izc(uint _1, IInstantiatedVariable _1, int _1)
	{
		m_variables.set_Item(_1, _1);
	}

	public void _0024Xe(Agent _1)
	{
	}

	public void _0024ye(string _1)
	{
		uint key = Utils._0024fC(_1);
		if (m_variables.ContainsKey(key))
		{
			m_variables.Remove(key);
		}
	}

	public void _0024Ye()
	{
	}

	public void _0024ze(Agent _1, Variables _1)
	{
		_1.m_variables.Clear();
		Dictionary<uint, IInstantiatedVariable>.KeyCollection.Enumerator enumerator = m_variables.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			IInstantiatedVariable value = m_variables.get_Item(current)._0024zyc();
			_1.m_variables.set_Item(current, value);
		}
		if (_1 != null)
		{
			enumerator = _1.m_variables.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current2 = enumerator.Current;
				m_variables.get_Item(current2)._0024Zyc(_1);
			}
		}
	}

	private void _0024Ze(ISerializableNode _1)
	{
		CSerializationID cSerializationID = new CSerializationID("vars");
		ISerializableNode serializableNode = _1._0024FYc(cSerializationID);
		Dictionary<uint, IInstantiatedVariable>.ValueCollection.Enumerator enumerator = m_variables.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current._0024aYc(serializableNode);
		}
	}
}
