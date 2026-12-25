namespace behaviac;

public class CCustomizedProperty<T> : CProperty<T>, ICustomizedProperty, IProperty
{
	private uint _0024Nb;

	private T _0024ob;

	public CCustomizedProperty(uint p1, string p2, string p3)
		: base(p2)
	{
		_0024Nb = p1;
		ValueConverter<T>._0024Sc(p3, out _0024ob);
	}

	public override T _0024Pzc(Agent p1)
	{
		if (p1 != null && p1.GetVarValue<T>(_0024Nb, out var p2))
		{
			return p2;
		}
		return _0024ob;
	}

	public override void _0024Lzc(Agent p1, T p2)
	{
		p1.SetVarValue(_0024Nb, p2);
	}

	public IInstantiatedVariable _0024Qzc()
	{
		T p = default;
		Utils._0024qC(ref p, _0024ob);
		return new CVariable<T>(Name, p);
	}
}
