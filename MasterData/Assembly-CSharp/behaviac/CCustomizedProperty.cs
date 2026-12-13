namespace behaviac;

public class CCustomizedProperty<T> : CProperty<T>, ICustomizedProperty, IProperty
{
	private uint _0024Nb;

	private T _0024ob;

	public CCustomizedProperty(uint _1, string _1, string _1)
		: base(_1)
	{
		_0024Nb = _1;
		ValueConverter<T>._0024Sc(_1, out _0024ob);
	}

	public override T _0024Uyc(Agent _1)
	{
		if (_1 != null && _1.GetVarValue<T>(_0024Nb, out var _2))
		{
			return _2;
		}
		return _0024ob;
	}

	public override void _0024Qyc(Agent _1, T _1)
	{
		_1.SetVarValue(_0024Nb, _1);
	}

	public IInstantiatedVariable _0024Vyc()
	{
		T  = default;
		Utils._0024qC(ref , _0024ob);
		return new CVariable<T>(Name, );
	}
}
