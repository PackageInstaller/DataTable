namespace behaviac;

public class ComputeValueShort : IComputeValue<short>, IComputeValue
{
	public short Add(short lhs, short rhs)
	{
		return (short)(lhs + rhs);
	}

	public short Sub(short lhs, short rhs)
	{
		return (short)(lhs - rhs);
	}

	public short Mul(short lhs, short rhs)
	{
		return (short)(lhs * rhs);
	}

	public short Div(short lhs, short rhs)
	{
		return (short)(lhs / rhs);
	}
}
