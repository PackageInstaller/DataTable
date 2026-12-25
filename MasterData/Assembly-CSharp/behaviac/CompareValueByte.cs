namespace behaviac;

public class CompareValueByte : ICompareValue<sbyte>
{
	public override bool _0024YYc(sbyte p1, sbyte p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(sbyte p1, sbyte p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(sbyte p1, sbyte p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(sbyte p1, sbyte p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(sbyte p1, sbyte p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(sbyte p1, sbyte p2)
	{
		return p1 <= p2;
	}
}
