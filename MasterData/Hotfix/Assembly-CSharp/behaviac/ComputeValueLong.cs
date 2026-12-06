namespace behaviac;

public class ComputeValueLong : IComputeValue<long>, IComputeValue
{
	public long Add(long lhs, long rhs)
	{
		return lhs + rhs;
	}

	public long Sub(long lhs, long rhs)
	{
		return lhs - rhs;
	}

	public long Mul(long lhs, long rhs)
	{
		return lhs * rhs;
	}

	public long Div(long lhs, long rhs)
	{
		return lhs / rhs;
	}
}
