namespace behaviac;

public class CompareValueInt : ICompareValue<int>
{
	public override bool _0024YYc(int p1, int p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(int p1, int p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(int p1, int p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(int p1, int p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(int p1, int p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(int p1, int p2)
	{
		return p1 <= p2;
	}
}
