namespace behaviac;

public class CompareValueUByte : ICompareValue<byte>
{
	public override bool Equal(byte lhs, byte rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(byte lhs, byte rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(byte lhs, byte rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(byte lhs, byte rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(byte lhs, byte rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(byte lhs, byte rhs)
	{
		return lhs <= rhs;
	}
}
