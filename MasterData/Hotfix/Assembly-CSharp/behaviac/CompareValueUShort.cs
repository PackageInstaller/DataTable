namespace behaviac;

public class CompareValueUShort : ICompareValue<ushort>
{
	public override bool Equal(ushort lhs, ushort rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(ushort lhs, ushort rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(ushort lhs, ushort rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(ushort lhs, ushort rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(ushort lhs, ushort rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(ushort lhs, ushort rhs)
	{
		return lhs <= rhs;
	}
}
