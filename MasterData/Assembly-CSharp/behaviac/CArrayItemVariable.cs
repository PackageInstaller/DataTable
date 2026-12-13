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
			return (T)instantiatedVariable._0024Wyc(_1, _1);
		}
		return default;
	}

	public void _0024xyc(Agent _1, string _1)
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

	public object _0024wyc(Agent _1)
	{
		return null;
	}

	public object _0024Wyc(Agent _1, int _1)
	{
		return _0024dB(_1, _1);
	}

	public void _0024Xyc(Agent _1, object _1)
	{
	}

	public void _0024yyc(Agent _1, object _1, int _1)
	{
		_0024DB(_1, (T)_1, _1);
	}

	public void _0024Yyc(Agent _1)
	{
	}

	public void _0024Zyc(Agent _1)
	{
	}

	public void _0024aYc(ISerializableNode _1)
	{
	}

	public IInstantiatedVariable _0024zyc()
	{
		return new CArrayItemVariable<T>(_0024Qb, _0024qb);
	}
}
