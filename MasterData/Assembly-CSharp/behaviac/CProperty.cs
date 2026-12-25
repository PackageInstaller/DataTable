namespace behaviac;

public class CProperty<T> : IProperty
{
	private string _0024Ib;

	public string Name => _0024Ib;

	public CProperty(string p1)
	{
		_0024Ib = p1;
	}

	public IInstanceMember _0024Nzc(string p1, IInstanceMember p2)
	{
		return new CInstanceProperty<T>(p1, p2, this);
	}

	public IValue _0024ozc()
	{
		return new TValue<T>(default(T));
	}

	public object _0024Mzc(Agent p1)
	{
		return _0024Pzc(p1);
	}

	public object _0024nzc(Agent p1, int p2)
	{
		return _0024qzc(p1, p2);
	}

	public void _0024mzc(Agent p1, string p2)
	{
		ValueConverter<T>._0024Sc(p2, out var p3);
		_0024Lzc(p1, p3);
	}

	public void _0024Lzc(Agent p1, IInstanceMember p2)
	{
		T p3 = ((CInstanceMember<T>)p2)._0024Ozc(p1);
		_0024Lzc(p1, p3);
	}

	public virtual void _0024Lzc(Agent p1, T p2)
	{
	}

	public virtual void _0024pzc(Agent p1, T p2, int p3)
	{
	}

	public virtual T _0024Pzc(Agent p1)
	{
		return default;
	}

	public virtual T _0024qzc(Agent p1, int p2)
	{
		return default;
	}
}
