namespace behaviac;

public class CompareValueLong : ICompareValue<long>
{
	public override bool _0024YYc(long p1, long p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(long p1, long p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(long p1, long p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(long p1, long p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(long p1, long p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(long p1, long p2)
	{
		return p1 <= p2;
	}
}
