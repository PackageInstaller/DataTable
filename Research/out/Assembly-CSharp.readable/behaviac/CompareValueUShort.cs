namespace behaviac;

public class CompareValueUShort : ICompareValue<ushort>
{
	public override bool _0024YYc(ushort p1, ushort p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(ushort p1, ushort p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(ushort p1, ushort p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(ushort p1, ushort p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(ushort p1, ushort p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(ushort p1, ushort p2)
	{
		return p1 <= p2;
	}
}
