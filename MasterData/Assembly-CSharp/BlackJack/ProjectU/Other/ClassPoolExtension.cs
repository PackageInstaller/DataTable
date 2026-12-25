namespace BlackJack.ProjectU.Other;

public static class ClassPoolExtension
{
	public static void Release(this IClassPoolObj p1, bool p2 = true)
	{
		if (p1.creater != null)
		{
			p1.creater.Release(p1, p2);
		}
	}

	public static bool IsReleased(this IClassPoolObj p1)
	{
		if (p1.creater != null)
		{
			return p1.creater.IsReleased(p1);
		}
		return false;
	}
}
