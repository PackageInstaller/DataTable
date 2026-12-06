namespace behaviac;

public class CompareValueLong : ICompareValue<long>
{
	public override bool Equal(long lhs, long rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(long lhs, long rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(long lhs, long rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(long lhs, long rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(long lhs, long rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(long lhs, long rhs)
	{
		return lhs <= rhs;
	}
}
