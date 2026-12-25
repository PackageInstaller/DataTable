namespace behaviac;

public class CompareValueShort : ICompareValue<short>
{
	public override bool _0024YYc(short p1, short p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(short p1, short p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(short p1, short p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(short p1, short p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(short p1, short p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(short p1, short p2)
	{
		return p1 <= p2;
	}
}
