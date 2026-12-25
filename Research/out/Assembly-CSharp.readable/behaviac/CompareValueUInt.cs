namespace behaviac;

public class CompareValueUInt : ICompareValue<uint>
{
	public override bool _0024YYc(uint p1, uint p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(uint p1, uint p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(uint p1, uint p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(uint p1, uint p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(uint p1, uint p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(uint p1, uint p2)
	{
		return p1 <= p2;
	}
}
