namespace behaviac;

public class CompareValueBool : ICompareValue<bool>
{
	public override bool Equal(bool lhs, bool rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(bool lhs, bool rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(bool lhs, bool rhs)
	{
		return false;
	}

	public override bool GreaterEqual(bool lhs, bool rhs)
	{
		return false;
	}

	public override bool Less(bool lhs, bool rhs)
	{
		return false;
	}

	public override bool LessEqual(bool lhs, bool rhs)
	{
		return false;
	}
}
