namespace behaviac;

public class CompareValueDouble : ICompareValue<double>
{
	public override bool Equal(double lhs, double rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(double lhs, double rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(double lhs, double rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(double lhs, double rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(double lhs, double rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(double lhs, double rhs)
	{
		return lhs <= rhs;
	}
}
