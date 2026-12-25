namespace behaviac;

public class CompareValueFloat : ICompareValue<float>
{
	public override bool _0024YYc(float p1, float p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(float p1, float p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(float p1, float p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(float p1, float p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(float p1, float p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(float p1, float p2)
	{
		return p1 <= p2;
	}
}
