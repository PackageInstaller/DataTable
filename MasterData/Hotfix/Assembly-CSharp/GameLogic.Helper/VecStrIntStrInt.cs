namespace GameLogic.Helper;

public class VecStrIntStrInt
{
	public string a;

	public int b;

	public string c;

	public int d;

	public VecStrIntStrInt(string in_a, int in_b, string in_c, int in_d)
	{
		a = in_a;
		b = in_b;
		c = in_c;
		d = in_d;
	}

	public bool Equals(VecStrIntStrInt other)
	{
		if (a == other.a && b == other.b && c == other.c)
		{
			return d == other.d;
		}
		return false;
	}
}
