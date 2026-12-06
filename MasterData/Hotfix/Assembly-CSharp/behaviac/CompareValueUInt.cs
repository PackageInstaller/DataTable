namespace behaviac;

public class CompareValueUInt : ICompareValue<uint>
{
	public override bool Equal(uint lhs, uint rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(uint lhs, uint rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(uint lhs, uint rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(uint lhs, uint rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(uint lhs, uint rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(uint lhs, uint rhs)
	{
		return lhs <= rhs;
	}
}
