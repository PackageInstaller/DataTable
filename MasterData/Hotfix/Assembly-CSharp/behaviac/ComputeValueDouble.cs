namespace behaviac;

public class ComputeValueDouble : IComputeValue<double>, IComputeValue
{
	public double Add(double lhs, double rhs)
	{
		return lhs + rhs;
	}

	public double Sub(double lhs, double rhs)
	{
		return lhs - rhs;
	}

	public double Mul(double lhs, double rhs)
	{
		return lhs * rhs;
	}

	public double Div(double lhs, double rhs)
	{
		return lhs / rhs;
	}
}
