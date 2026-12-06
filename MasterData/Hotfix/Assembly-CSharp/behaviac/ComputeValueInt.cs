namespace behaviac;

public class ComputeValueInt : IComputeValue<int>, IComputeValue
{
	public int Add(int lhs, int rhs)
	{
		return lhs + rhs;
	}

	public int Sub(int lhs, int rhs)
	{
		return lhs - rhs;
	}

	public int Mul(int lhs, int rhs)
	{
		return lhs * rhs;
	}

	public int Div(int lhs, int rhs)
	{
		return lhs / rhs;
	}
}
