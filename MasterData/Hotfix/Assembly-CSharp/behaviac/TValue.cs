namespace behaviac;

public class TValue<T> : IValue
{
	public T value;

	public TValue(T v)
	{
		Utils.Clone(ref value, v);
	}

	public TValue(TValue<T> rhs)
	{
		Utils.Clone(ref value, rhs.value);
	}

	public TValue<T> Clone()
	{
		return new TValue<T>(this);
	}

	public void Log(Agent agent, string name, bool bForce)
	{
	}
}
