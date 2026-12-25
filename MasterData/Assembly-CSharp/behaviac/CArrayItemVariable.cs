using System.Collections.Generic;

namespace behaviac;

public class CArrayItemVariable<T> : IInstantiatedVariable
{
	private string _0024qb;

	private uint _0024Qb;

	public string Name => _0024qb;

	public CArrayItemVariable(uint p1, string p2)
	{
		_0024Qb = p1;
		_0024qb = p2;
	}

	public T _0024dB(Agent p1, int p2)
	{
		IInstantiatedVariable instantiatedVariable = p1.GetInstantiatedVariable(_0024Qb);
		if (instantiatedVariable != null)
		{
			if (typeof(T).IsValueType)
			{
				CVariable<List<T>> cVariable = (CVariable<List<T>>)instantiatedVariable;
				if (cVariable != null)
				{
					return cVariable._0024cB(p1).get_Item(p2);
				}
			}
			return (T)instantiatedVariable._0024Rzc(p1, p2);
		}
		return default;
	}

	public void _0024szc(Agent p1, string p2)
	{
	}

	public void _0024DB(Agent p1, T p2, int p3)
	{
		CVariable<List<T>> cVariable = (CVariable<List<T>>)p1.GetInstantiatedVariable(_0024Qb);
		if (cVariable != null)
		{
			cVariable._0024cB(p1).set_Item(p3, p2);
		}
	}

	public object _0024rzc(Agent p1)
	{
		return null;
	}

	public object _0024Rzc(Agent p1, int p2)
	{
		return _0024dB(p1, p2);
	}

	public void _0024Szc(Agent p1, object p2)
	{
	}

	public void _0024tzc(Agent p1, object p2, int p3)
	{
		_0024DB(p1, (T)p2, p3);
	}

	public void _0024Tzc(Agent p1)
	{
	}

	public void _0024Uzc(Agent p1)
	{
	}

	public void _0024vzc(ISerializableNode p1)
	{
	}

	public IInstantiatedVariable _0024uzc()
	{
		return new CArrayItemVariable<T>(_0024Qb, _0024qb);
	}
}
