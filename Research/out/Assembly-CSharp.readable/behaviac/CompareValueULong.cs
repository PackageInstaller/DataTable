namespace behaviac;

public class CompareValueULong : ICompareValue<ulong>
{
	public override bool _0024YYc(ulong p1, ulong p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(ulong p1, ulong p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(ulong p1, ulong p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(ulong p1, ulong p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(ulong p1, ulong p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(ulong p1, ulong p2)
	{
		return p1 <= p2;
	}
}
