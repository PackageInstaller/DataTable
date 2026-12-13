using System.Collections.Generic;

namespace behaviac;

public class CArrayItemVariable<T> : IInstantiatedVariable
{
	private string _0024qb;

	private uint _0024Qb;

	public string Name => _0024qb;

	public CArrayItemVariable(uint _1, string _1)
	{
		_0024Qb = _1;
		_0024qb = _1;
	}

	public T _0024dB(Agent _1, int _1)
	{
		IInstantiatedVariable instantiatedVariable = _1.GetInstantiatedVariable(_0024Qb);
		if (instantiatedVariable != null)
		{
			if (typeof(T).IsValueType)
			{
				CVariable<List<T>> cVariable = (CVariable<List<T>>)instantiatedVariable;
				if (cVariable != null)
				{
					return cVariable._0024cB(_1).get_Item(_1);
				}
			}
			return (T)instantiatedVariable._0024Auc(_1, _1);
		}
		return default;
	}

	public void _0024buc(Agent _1, string _1)
	{
	}

	public void _0024DB(Agent _1, T _1, int _1)
	{
		CVariable<List<T>> cVariable = (CVariable<List<T>>)_1.GetInstantiatedVariable(_0024Qb);
		if (cVariable != null)
		{
			cVariable._0024cB(_1).set_Item(_1, _1);
		}
	}

	public object _0024auc(Agent _1)
	{
		return null;
	}

	public object _0024Auc(Agent _1, int _1)
	{
		return _0024dB(_1, _1);
	}

	public void _0024Buc(Agent _1, object _1)
	{
	}

	public void _0024cuc(Agent _1, object _1, int _1)
	{
		_0024DB(_1, (T)_1, _1);
	}

	public void _0024Cuc(Agent _1)
	{
	}

	public void _0024Duc(Agent _1)
	{
	}

	public void _0024euc(ISerializableNode _1)
	{
	}

	public IInstantiatedVariable _0024duc()
	{
		return new CArrayItemVariable<T>(_0024Qb, _0024qb);
	}
}
