namespace BlackJack.UtilityTools;

public class Tuple<T1, T2, T3>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public readonly T3 Item3;

	public static Tuple<T1, T2, T3> NULL;

	public Tuple(T1 p1, T2 p2, T3 p3)
	{
		Item1 = p1;
		Item2 = p2;
		Item3 = p3;
	}
}
