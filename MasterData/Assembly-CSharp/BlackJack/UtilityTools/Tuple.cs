namespace BlackJack.UtilityTools;

public class Tuple<T1, T2, T3>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public readonly T3 Item3;

	public static Tuple<T1, T2, T3> NULL;

	public Tuple(T1 _1, T2 _1, T3 _1)
	{
		Item1 = _1;
		Item2 = _1;
		Item3 = _1;
	}
}
