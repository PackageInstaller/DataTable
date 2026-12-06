namespace behaviac;

public class ComputeValueUInt : IComputeValue<uint>, IComputeValue
{
	public uint Add(uint lhs, uint rhs)
	{
		return lhs + rhs;
	}

	public uint Sub(uint lhs, uint rhs)
	{
		return lhs - rhs;
	}

	public uint Mul(uint lhs, uint rhs)
	{
		return lhs * rhs;
	}

	public uint Div(uint lhs, uint rhs)
	{
		return lhs / rhs;
	}
}
