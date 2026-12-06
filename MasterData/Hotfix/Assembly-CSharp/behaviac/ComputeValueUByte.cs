namespace behaviac;

public class ComputeValueUByte : IComputeValue<byte>, IComputeValue
{
	public byte Add(byte lhs, byte rhs)
	{
		return (byte)(lhs + rhs);
	}

	public byte Sub(byte lhs, byte rhs)
	{
		return (byte)(lhs - rhs);
	}

	public byte Mul(byte lhs, byte rhs)
	{
		return (byte)(lhs * rhs);
	}

	public byte Div(byte lhs, byte rhs)
	{
		return (byte)(lhs / rhs);
	}
}
