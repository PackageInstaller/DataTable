namespace behaviac;

public class CompareValueFloat : ICompareValue<float>
{
	public override bool Equal(float lhs, float rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(float lhs, float rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(float lhs, float rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(float lhs, float rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(float lhs, float rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(float lhs, float rhs)
	{
		return lhs <= rhs;
	}
}
