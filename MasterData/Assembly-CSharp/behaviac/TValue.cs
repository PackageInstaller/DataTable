namespace behaviac;

public class TValue<T> : IValue
{
	public T value;

	public TValue(T _1)
	{
		Utils._0024qC(ref value, _1);
	}

	public TValue(TValue<T> _1)
	{
		Utils._0024qC(ref value, _1.value);
	}

	public TValue<T> _0024bB()
	{
		return new TValue<T>(this);
	}

	public void _0024myc(Agent _1, string _1, bool _1)
	{
	}
}
