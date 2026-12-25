namespace behaviac;

public class CompareValueUByte : ICompareValue<byte>
{
	public override bool _0024YYc(byte p1, byte p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(byte p1, byte p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(byte p1, byte p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(byte p1, byte p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(byte p1, byte p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(byte p1, byte p2)
	{
		return p1 <= p2;
	}
}
