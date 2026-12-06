namespace behaviac;

public class ComputeValueFloat : IComputeValue<float>, IComputeValue
{
	public float Add(float lhs, float rhs)
	{
		return lhs + rhs;
	}

	public float Sub(float lhs, float rhs)
	{
		return lhs - rhs;
	}

	public float Mul(float lhs, float rhs)
	{
		return lhs * rhs;
	}

	public float Div(float lhs, float rhs)
	{
		return lhs / rhs;
	}
}
