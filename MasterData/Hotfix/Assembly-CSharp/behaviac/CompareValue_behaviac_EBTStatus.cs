namespace behaviac;

public class CompareValue_behaviac_EBTStatus : ICompareValue<EBTStatus>
{
	public override bool Equal(EBTStatus lhs, EBTStatus rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(EBTStatus lhs, EBTStatus rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(EBTStatus lhs, EBTStatus rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(EBTStatus lhs, EBTStatus rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(EBTStatus lhs, EBTStatus rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(EBTStatus lhs, EBTStatus rhs)
	{
		return lhs <= rhs;
	}
}
