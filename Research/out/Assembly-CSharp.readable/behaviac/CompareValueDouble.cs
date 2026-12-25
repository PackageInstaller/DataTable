namespace behaviac;

public class CompareValueDouble : ICompareValue<double>
{
	public override bool _0024YYc(double p1, double p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(double p1, double p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(double p1, double p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(double p1, double p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(double p1, double p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(double p1, double p2)
	{
		return p1 <= p2;
	}
}
