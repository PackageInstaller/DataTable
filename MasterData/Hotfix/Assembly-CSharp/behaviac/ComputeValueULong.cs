namespace behaviac;

public class ComputeValueULong : IComputeValue<ulong>, IComputeValue
{
	public ulong Add(ulong lhs, ulong rhs)
	{
		return lhs + rhs;
	}

	public ulong Sub(ulong lhs, ulong rhs)
	{
		return lhs - rhs;
	}

	public ulong Mul(ulong lhs, ulong rhs)
	{
		return lhs * rhs;
	}

	public ulong Div(ulong lhs, ulong rhs)
	{
		return lhs / rhs;
	}
}
