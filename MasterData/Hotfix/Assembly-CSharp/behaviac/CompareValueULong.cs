namespace behaviac;

public class CompareValueULong : ICompareValue<ulong>
{
	public override bool Equal(ulong lhs, ulong rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(ulong lhs, ulong rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(ulong lhs, ulong rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(ulong lhs, ulong rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(ulong lhs, ulong rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(ulong lhs, ulong rhs)
	{
		return lhs <= rhs;
	}
}
