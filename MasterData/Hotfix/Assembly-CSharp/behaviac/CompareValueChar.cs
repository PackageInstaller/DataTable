namespace behaviac;

public class CompareValueChar : ICompareValue<char>
{
	public override bool Equal(char lhs, char rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(char lhs, char rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(char lhs, char rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(char lhs, char rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(char lhs, char rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(char lhs, char rhs)
	{
		return lhs <= rhs;
	}
}
