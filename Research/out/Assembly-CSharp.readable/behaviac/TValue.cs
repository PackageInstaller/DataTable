namespace behaviac;

public class TValue<T> : IValue
{
	public T value;

	public TValue(T p1)
	{
		Utils._0024qC(ref value, p1);
	}

	public TValue(TValue<T> p1)
	{
		Utils._0024qC(ref value, p1.value);
	}

	public TValue<T> _0024bB()
	{
		return new TValue<T>(this);
	}

	public void _0024hzc(Agent p1, string p2, bool p3)
	{
	}
}
