using System.Collections.Generic;

namespace behaviac;

public class CCustomizedArrayItemProperty<T> : CProperty<T>, ICustomizedProperty, IProperty
{
	private uint _0024Ob;

	public CCustomizedArrayItemProperty(uint p1, string p2)
		: base(p2)
	{
		_0024Ob = p1;
	}

	public override T _0024qzc(Agent p1, int p2)
	{
		List<T> variable = p1.GetVariable<List<T>>(_0024Ob);
		if (variable != null)
		{
			return variable.get_Item(p2);
		}
		return default;
	}

	public override void _0024pzc(Agent p1, T p2, int p3)
	{
		List<T> variable = p1.GetVariable<List<T>>(_0024Ob);
		if (variable != null)
		{
			variable.set_Item(p3, p2);
		}
	}

	public IInstantiatedVariable _0024Qzc()
	{
		return new CArrayItemVariable<T>(_0024Ob, Name);
	}
}
