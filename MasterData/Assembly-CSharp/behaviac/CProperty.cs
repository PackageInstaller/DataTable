namespace behaviac;

public class CProperty<T> : IProperty
{
	private string _0024Ib;

	public string Name => _0024Ib;

	public CProperty(string _1)
	{
		_0024Ib = _1;
	}

	public IInstanceMember _0024Syc(string _1, IInstanceMember _1)
	{
		return new CInstanceProperty<T>(_1, _1, this);
	}

	public IValue _0024tyc()
	{
		return new TValue<T>(default(T));
	}

	public object _0024Ryc(Agent _1)
	{
		return _0024Uyc(_1);
	}

	public object _0024syc(Agent _1, int _1)
	{
		return _0024vyc(_1, _1);
	}

	public void _0024ryc(Agent _1, string _1)
	{
		ValueConverter<T>._0024Sc(_1, out var _2);
		_0024Qyc(_1, _2);
	}

	public void _0024Qyc(Agent _1, IInstanceMember _1)
	{
		T val = ((CInstanceMember<T>)_1)._0024Tyc(_1);
		_0024Qyc(_1, val);
	}

	public virtual void _0024Qyc(Agent _1, T _1)
	{
	}

	public virtual void _0024uyc(Agent _1, T _1, int _1)
	{
	}

	public virtual T _0024Uyc(Agent _1)
	{
		return default;
	}

	public virtual T _0024vyc(Agent _1, int _1)
	{
		return default;
	}
}
