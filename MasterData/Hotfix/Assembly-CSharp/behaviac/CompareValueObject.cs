namespace behaviac;

public class CompareValueObject : ICompareValue<object>
{
	public override bool Equal(object lhs, object rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(object lhs, object rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(object lhs, object rhs)
	{
		return false;
	}

	public override bool GreaterEqual(object lhs, object rhs)
	{
		return false;
	}

	public override bool Less(object lhs, object rhs)
	{
		return false;
	}

	public override bool LessEqual(object lhs, object rhs)
	{
		return false;
	}
}
