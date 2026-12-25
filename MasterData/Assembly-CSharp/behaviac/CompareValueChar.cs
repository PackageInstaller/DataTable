namespace behaviac;

public class CompareValueChar : ICompareValue<char>
{
	public override bool _0024YYc(char p1, char p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(char p1, char p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(char p1, char p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(char p1, char p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(char p1, char p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(char p1, char p2)
	{
		return p1 <= p2;
	}
}
