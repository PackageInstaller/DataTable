namespace behaviac;

public class ComputeValueUShort : IComputeValue<ushort>, IComputeValue
{
	public ushort Add(ushort lhs, ushort rhs)
	{
		return (ushort)(lhs + rhs);
	}

	public ushort Sub(ushort lhs, ushort rhs)
	{
		return (ushort)(lhs - rhs);
	}

	public ushort Mul(ushort lhs, ushort rhs)
	{
		return (ushort)(lhs * rhs);
	}

	public ushort Div(ushort lhs, ushort rhs)
	{
		return (ushort)(lhs / rhs);
	}
}
