namespace behaviac;

public class CompareValueByte : ICompareValue<sbyte>
{
	public override bool Equal(sbyte lhs, sbyte rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(sbyte lhs, sbyte rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(sbyte lhs, sbyte rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(sbyte lhs, sbyte rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(sbyte lhs, sbyte rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(sbyte lhs, sbyte rhs)
	{
		return lhs <= rhs;
	}
}
