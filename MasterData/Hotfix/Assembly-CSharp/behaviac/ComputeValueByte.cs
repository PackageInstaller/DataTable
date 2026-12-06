namespace behaviac;

public class ComputeValueByte : IComputeValue<sbyte>, IComputeValue
{
	public sbyte Add(sbyte lhs, sbyte rhs)
	{
		return (sbyte)(lhs + rhs);
	}

	public sbyte Sub(sbyte lhs, sbyte rhs)
	{
		return (sbyte)(lhs - rhs);
	}

	public sbyte Mul(sbyte lhs, sbyte rhs)
	{
		return (sbyte)(lhs * rhs);
	}

	public sbyte Div(sbyte lhs, sbyte rhs)
	{
		return (sbyte)(lhs / rhs);
	}
}
