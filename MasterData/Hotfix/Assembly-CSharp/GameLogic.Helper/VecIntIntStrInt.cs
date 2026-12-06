namespace GameLogic.Helper;

public class VecIntIntStrInt
{
	public int a;

	public int b;

	public string c;

	public int d;

	public VecIntIntStrInt(int in_a, int in_b, string in_c, int in_d)
	{
		a = in_a;
		b = in_b;
		c = in_c;
		d = in_d;
	}

	public bool Equals(VecIntIntStrInt other)
	{
		if (a == other.a && b == other.b && c == other.c)
		{
			return d == other.d;
		}
		return false;
	}
}
