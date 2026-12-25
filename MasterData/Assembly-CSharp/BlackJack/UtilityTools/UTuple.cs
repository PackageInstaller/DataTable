namespace BlackJack.UtilityTools;

public class UTuple<T1, T2>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public static UTuple<T1, T2> NULL;

	public UTuple(T1 p1, T2 p2)
	{
		Item1 = p1;
		Item2 = p2;
	}
}
public class UTuple<T1, T2, T3>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public readonly T3 Item3;

	public static UTuple<T1, T2, T3> NULL;

	public UTuple(T1 p1, T2 p2, T3 p3)
	{
		Item1 = p1;
		Item2 = p2;
		Item3 = p3;
	}
}
