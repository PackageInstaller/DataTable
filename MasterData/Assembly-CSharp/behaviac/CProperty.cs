namespace behaviac;

public class CProperty<T> : IProperty
{
	private string _0024Ib;

	public string Name => _0024Ib;

	public CProperty(string _1)
	{
		_0024Ib = _1;
	}

	public IInstanceMember _0024WTc(string _1, IInstanceMember _1)
	{
		return new CInstanceProperty<T>(_1, _1, this);
	}

	public IValue _0024xTc()
	{
		return new TValue<T>(default(T));
	}

	public object _0024VTc(Agent _1)
	{
		return _0024YTc(_1);
	}

	public object _0024wTc(Agent _1, int _1)
	{
		return _0024zTc(_1, _1);
	}

	public void _0024vTc(Agent _1, string _1)
	{
		ValueConverter<T>._0024Sc(_1, out var _2);
		_0024UTc(_1, _2);
	}

	public void _0024UTc(Agent _1, IInstanceMember _1)
	{
		T val = ((CInstanceMember<T>)_1)._0024XTc(_1);
		_0024UTc(_1, val);
	}

	public virtual void _0024UTc(Agent _1, T _1)
	{
	}

	public virtual void _0024yTc(Agent _1, T _1, int _1)
	{
	}

	public virtual T _0024YTc(Agent _1)
	{
		return default;
	}

	public virtual T _0024zTc(Agent _1, int _1)
	{
		return default;
	}
}
