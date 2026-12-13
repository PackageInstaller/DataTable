using System.Collections.Generic;

namespace behaviac;

public class CCustomizedArrayItemProperty<T> : CProperty<T>, ICustomizedProperty, IProperty
{
	private uint _0024Ob;

	public CCustomizedArrayItemProperty(uint _1, string _1)
		: base(_1)
	{
		_0024Ob = _1;
	}

	public override T _0024vyc(Agent _1, int _1)
	{
		List<T> variable = _1.GetVariable<List<T>>(_0024Ob);
		if (variable != null)
		{
			return variable.get_Item(_1);
		}
		return default;
	}

	public override void _0024uyc(Agent _1, T _1, int _1)
	{
		List<T> variable = _1.GetVariable<List<T>>(_0024Ob);
		if (variable != null)
		{
			variable.set_Item(_1, _1);
		}
	}

	public IInstantiatedVariable _0024Vyc()
	{
		return new CArrayItemVariable<T>(_0024Ob, Name);
	}
}
