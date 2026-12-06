namespace behaviac;

public class CompareValueShort : ICompareValue<short>
{
	public override bool Equal(short lhs, short rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(short lhs, short rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(short lhs, short rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(short lhs, short rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(short lhs, short rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(short lhs, short rhs)
	{
		return lhs <= rhs;
	}
}
