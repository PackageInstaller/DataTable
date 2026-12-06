namespace behaviac;

public class CompareValueString : ICompareValue<string>
{
	public override bool Equal(string lhs, string rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(string lhs, string rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(string lhs, string rhs)
	{
		return false;
	}

	public override bool GreaterEqual(string lhs, string rhs)
	{
		return false;
	}

	public override bool Less(string lhs, string rhs)
	{
		return false;
	}

	public override bool LessEqual(string lhs, string rhs)
	{
		return false;
	}
}
