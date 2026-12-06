namespace behaviac;

public class CompareValueInt : ICompareValue<int>
{
	public override bool Equal(int lhs, int rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(int lhs, int rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(int lhs, int rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(int lhs, int rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(int lhs, int rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(int lhs, int rhs)
	{
		return lhs <= rhs;
	}
}
